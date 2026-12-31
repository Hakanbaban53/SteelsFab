using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using NetTopologySuite.Algorithm;
using NetTopologySuite.Geometries;
using NetTopologySuite.Geometries.Prepared;
using NetTopologySuite.Index.Strtree;
using NetTopologySuite.Operation.Distance;
using Envelope = NetTopologySuite.Geometries.Envelope;
using Region = NetTopologySuite.Geometries.Geometry;

namespace SteelsFab.CadCam.CAD.Canvases
{
    internal enum DrawingPartKind { Plate, Hole, Cutout }

    /// <summary>
    /// Equal contours at one place of the nesting. Depth is 0 for an outline, 1 for what is cut out of it and 2 for a plate
    /// lying in that hole. Width is the larger side, or the diameter of a circle. Shapes are those of the drawing itself.
    /// </summary>
    internal sealed record DrawingPartGroup(DrawingPartKind Kind, int Depth, int Count, double Width, double Height, bool IsRectangle,
        bool IsCircle, IReadOnlyList<IDrawObject> Shapes)
    {
        public string SizeText(CultureInfo culture)
        {
            string width = Math.Round(Width, 2).ToString(culture);
            return IsCircle ? "Ø" + width : $"{width} × {Math.Round(Height, 2).ToString(culture)}";
        }
    }

    /// <summary>Reads a drawing as plates with their holes, for the list beside the drawing.</summary>
    internal sealed class DrawingParts
    {
        /// <summary>Shapes that close. Most are holes, so a circle is only its middle and radius; everything else has an outline.</summary>
        private sealed record Contour(CloseShapeTool? Outline, UnitPoint Center, double Radius, IReadOnlyList<IDrawObject> Shapes)
        {
            public Contour(CloseShapeTool? outline, IReadOnlyList<IDrawObject> shapes) : this(outline, default, 0, shapes)
            {
            }

            public Contour(IDrawObject shape, CircleParameter circle) : this(null, circle.CenterPoint, circle.Radius, [shape])
            {
            }
        }

        private sealed record Part(Contour Contour, Region? Region, SelectionFrame Frame, DrawingPartKind Kind, double Width, double Height,
            bool IsRectangle, List<Part> Holes)
        {
            /// <summary>
            /// Parts with another key are different. A plain one is the same as all with its key, also turned or turned over;
            /// of the others only size and contents stand here, and <see cref="Matches"/> decides.
            /// </summary>
            public string Key { get; } = string.Create(CultureInfo.InvariantCulture, $"{Kind} {Width:0.00} {Height:0.00} {(Region == null ? "circle" : IsRectangle ? "rectangle" : "outline")}")
                + "(" + (IsRectangle && Holes.TrueForAll(hole => hole.IsPlain) ? Places(Frame, Holes) : Join(Holes.Select(hole => hole.Key))) + ")";

            /// <summary>Whether the key alone says everything: circles without holes, and rectangles that hold nothing else than plain parts.</summary>
            public bool IsPlain { get; } = Region == null ? Holes.Count == 0 : IsRectangle && Holes.TrueForAll(hole => hole.IsPlain);

            /// <summary>Turned over along either side; the last four only fit a square, whose sides can change places.</summary>
            private static readonly (bool Swap, int Along, int Up)[] Ways =
                [(false, 1, 1), (false, -1, 1), (false, 1, -1), (false, -1, -1), (true, 1, 1), (true, -1, 1), (true, 1, -1), (true, -1, -1)];

            private static string Places(SelectionFrame frame, List<Part> holes)
            {
                if (holes.Count == 0)
                {
                    return string.Empty;
                }

                bool wide = frame.Width >= frame.Height;
                (string Key, double Along, double Up, double Length, double Rise)[] places = [.. holes.Select(hole =>
                {
                    (double across, double up) = frame.Between(frame.Center, hole.Frame.Center);
                    (double length, double rise) = Extent(hole, frame);
                    return wide ? (hole.Key, across, up, length, rise) : (hole.Key, up, across, rise, length);
                })];
                bool square = Math.Abs(frame.Width - frame.Height) < 0.005;
                // Of all the ways the plate can lie, the one that reads first stands for it.
                return Ways.Take(square ? 8 : 4).Select(way => Join(places.Select(place => way.Swap
                    ? $"{place.Key}@{Twice(way.Up * place.Up)} {Twice(way.Along * place.Along)} {Twice(place.Rise)} {Twice(place.Length)}"
                    : $"{place.Key}@{Twice(way.Along * place.Along)} {Twice(way.Up * place.Up)} {Twice(place.Length)} {Twice(place.Rise)}")))
                    .Min(StringComparer.Ordinal)!;
            }

            /// <summary>The room a cutout takes along the sides of its plate, which tells a lying slot from a standing one.</summary>
            private static (double Length, double Rise) Extent(Part hole, SelectionFrame frame)
            {
                if (hole.Region == null)
                {
                    return (hole.Width, hole.Width);
                }

                (double Across, double Up)[] points = [.. hole.Region.Coordinates.Select(point => frame.Between(frame.Center, new UnitPoint(point.X, -point.Y)))];
                return (points.Max(point => point.Across) - points.Min(point => point.Across), points.Max(point => point.Up) - points.Min(point => point.Up));
            }

            private static string Join(IEnumerable<string> places)
            {
                return string.Join(",", places.Order(StringComparer.Ordinal));
            }

            /// <summary>Twice a distance from the middle, which is as round a number as the sizes it comes from.</summary>
            private static string Twice(double value)
            {
                return (Math.Round(2 * value, 2) + 0.0).ToString("0.00", CultureInfo.InvariantCulture);
            }

            /// <summary>Whether it looks the same however it is turned.</summary>
            public bool IsRound => Region == null && Holes.Count == 0;

            private Layout? lying;

            /// <summary>Only needed to compare parts that are not plain.</summary>
            public Layout Lying => lying ??= new Layout(this);

            /// <summary>Whether this part can be laid on another one with the same key, also turned or turned over.</summary>
            public bool Matches(Part other)
            {
                return IsPlain || Lying.Matches(other.Lying);
            }
        }

        /// <summary>Outline and holes of a part as seen from its middle.</summary>
        private sealed class Layout
        {
            private readonly Coordinate[] corners;
            private readonly (Coordinate Place, Part Hole)[] holes;
            private readonly double[] reaches;
            private readonly double area;

            /// <summary>Whether nothing in the part is a curve drawn in short pieces, which fall a little differently once it is turned.</summary>
            private readonly bool exact;

            /// <summary>How far apart two places may be and still be the same one.</summary>
            private readonly double near;

            /// <summary>What is laid on what: the straight edges, or on a round plate, which has none, the holes.</summary>
            private readonly Coordinate[] marks;

            public Layout(Part part)
            {
                Coordinate middle = Center(part);
                corners = [.. part.Region?.Coordinates.Select(point => From(middle, point)) ?? []];
                holes = [.. part.Holes.Select(hole => (From(middle, Center(hole)), hole)).OrderByDescending(hole => Length(hole.Item1))];
                reaches = [.. holes.Select(hole => Length(hole.Place))];
                area = part.Region?.Area ?? 0;
                exact = (part.Region == null || part.Contour.Shapes.All(shape => shape.ShapeParam is LineParameter or RectangleParameter))
                    && part.Holes.TrueForAll(hole => hole.IsRound || hole.Lying.exact);
                near = CommonConstants.MeetTolerance / (exact ? 10 : 2);
                marks = part.Region == null
                    ? [.. holes.Select(hole => hole.Place)]
                    : [.. corners.Zip(corners.Skip(1), From).Where(edge => Length(edge) >= 0.05 * part.Width).OrderByDescending(Length)];
                if (part.Region != null && (marks.Length == 0 || Length(marks[0]) < 0.2 * part.Width))
                {
                    // Pieces of a curve say nothing about how the part lies.
                    marks = [];
                }
            }

            public bool Matches(Layout other)
            {
                if (Math.Abs(area - other.area) > near * Math.Sqrt(area) * 4 || reaches.Zip(other.reaches).Any(pair => Math.Abs(pair.First - pair.Second) > near))
                {
                    return false;
                }

                // Without a mark, as on an ellipse or with only a hole in the middle, there is nothing more to tell.
                return marks.Length == 0 || Length(marks[0]) < near || other.marks.Any(to =>
                    (corners.Length > 0 || Math.Abs(Length(to) - Length(marks[0])) < near) && Turn.Between(marks[0], to).Any(turn => Fits(other, turn)));
            }

            private bool Fits(Layout other, Turn turn)
            {
                double slack = exact ? near : 1.5 * CommonConstants.MeetTolerance;
                return Array.TrueForAll(holes, own =>
                {
                    Coordinate place = turn.Of(own.Place);
                    return Array.Exists(other.holes, hole => hole.Place.Distance(place) < near && hole.Hole.Key == own.Hole.Key &&
                        (own.Hole.IsRound || own.Hole.Lying.Fits(hole.Hole.Lying, turn)));
                }) && Lies(corners, other.corners, turn, slack) && Lies(other.corners, corners, turn.Back, slack);
            }

            /// <summary>Whether all corners lie on the other outline, once they are turned.</summary>
            private static bool Lies(Coordinate[] corners, Coordinate[] outline, Turn turn, double slack)
            {
                // Neighbours usually lie on neighbouring edges.
                int at = 0;
                return Array.TrueForAll(corners, corner =>
                {
                    Coordinate point = turn.Of(corner);
                    for (int step = 0; step < outline.Length - 1; step++)
                    {
                        int edge = (at + step) % (outline.Length - 1);
                        if (DistanceComputer.PointToSegment(point, outline[edge], outline[edge + 1]) < slack)
                        {
                            at = edge;
                            return true;
                        }
                    }
                    return false;
                });
            }

            private static Coordinate Center(Part part)
            {
                return part.Region?.Centroid.Coordinate ?? new Coordinate(part.Frame.Center.XWhole, -part.Frame.Center.YWhole);
            }

            private static Coordinate From(Coordinate from, Coordinate to)
            {
                return new Coordinate(to.X - from.X, to.Y - from.Y);
            }

            private static double Length(Coordinate way)
            {
                return Math.Sqrt((way.X * way.X) + (way.Y * way.Y));
            }
        }

        /// <summary>Turns around the middle, and turns over first if asked.</summary>
        private readonly record struct Turn(double Sin, double Cos, bool Over)
        {
            public Turn Back => Over ? this : this with { Sin = -Sin };

            /// <summary>All turns that lay one direction along another.</summary>
            public static IEnumerable<Turn> Between(Coordinate from, Coordinate to)
            {
                double start = Math.Atan2(from.Y, from.X), end = Math.Atan2(to.Y, to.X);
                foreach (bool over in new[] { false, true })
                {
                    (double sin, double cos) = Math.SinCos(end + (over ? start : -start));
                    yield return new Turn(sin, cos, over);
                    yield return new Turn(-sin, -cos, over);
                }
            }

            public Coordinate Of(Coordinate point)
            {
                double y = Over ? -point.Y : point.Y;
                return new Coordinate((point.X * Cos) - (y * Sin), (point.X * Sin) + (y * Cos));
            }
        }

        public IReadOnlyList<DrawingPartGroup> Groups { get; private init; } = [];

        /// <summary>Pieces that should be cut but do not close, each a run of connected shapes.</summary>
        public IReadOnlyList<IReadOnlyList<IDrawObject>> OpenContours { get; private init; } = [];

        /// <summary>Reads copies of the shapes on another thread, so that a large drawing can be edited meanwhile.</summary>
        public static async Task<DrawingParts> ReadAsync(IReadOnlyList<IDrawObject> drawing)
        {
            Dictionary<IDrawObject, IDrawObject> originals = new(ReferenceEqualityComparer.Instance);
            List<Contour> circles = [];
            foreach (IDrawObject shape in drawing.Where(IsContour))
            {
                if (shape.ShapeParam is CircleParameter circle)
                {
                    circles.Add(new Contour(shape, circle));
                }
                else
                {
                    originals.Add(shape.Clone(), shape);
                }
            }

            DrawingParts parts = await Task.Run(() => Read(originals.Keys, circles)).ConfigureAwait(false);
            IReadOnlyList<IDrawObject> Originals(IReadOnlyList<IDrawObject> copies)
            {
                return [.. copies.Select(copy => originals.GetValueOrDefault(copy, copy))];
            }

            return new DrawingParts
            {
                Groups = [.. parts.Groups.Select(group => group with { Shapes = Originals(group.Shapes) })],
                OpenContours = [.. parts.OpenContours.Select(Originals)]
            };
        }

        public static DrawingParts Read(IEnumerable<IDrawObject> drawing)
        {
            return Read(drawing, []);
        }

        private static DrawingParts Read(IEnumerable<IDrawObject> drawing, List<Contour> closed)
        {
            List<IDrawObject> pieces = [];
            foreach (IDrawObject shape in drawing)
            {
                if (!IsContour(shape))
                {
                    continue;
                }

                if (shape.ShapeParam is CircleParameter circle)
                {
                    closed.Add(new Contour(shape, circle));
                }
                else if (shape.IsCloseShape)
                {
                    closed.Add(new Contour(CloseShapeTool.CreateCloseShapeFromDrawObject(shape.Clone()), [shape]));
                }
                else
                {
                    pieces.Add(shape);
                }
            }

            List<IReadOnlyList<IDrawObject>> open = [];
            foreach ((List<IDrawObject> chain, bool closes) in Chains(pieces))
            {
                if (closes && Close(chain) is { } outline)
                {
                    closed.Add(new Contour(outline, chain));
                }
                else if (chain.Any(shape => shape.OperationMode.Mode == CommonEnums.EOperationMode.Cutting))
                {
                    // Marking lines and cuts that are meant to stay open are no mistake.
                    open.Add(chain);
                }
            }

            List<DrawingPartGroup> groups = [];
            AddGroups(groups, Nest(closed), depth: 0);
            return new DrawingParts { Groups = groups, OpenContours = open };
        }

        /// <summary>The shapes as the pieces they make up: each closed shape, and each run of shapes that touch.</summary>
        internal static List<IReadOnlyList<IDrawObject>> Pieces(IEnumerable<IDrawObject> shapes)
        {
            ILookup<bool, IDrawObject> open = shapes.ToLookup(shape => IsContour(shape) && !shape.IsCloseShape);
            return [.. open[false].Select(shape => new[] { shape }), .. Chains([.. open[true]]).Select(chain => chain.Shapes)];
        }

        private static bool IsContour(IDrawObject shape)
        {
            return shape is not (GuideTool or ContourErrorTool or DimensionTool or CompositeDimensionTool) && shape.ObjectType is
                CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2
                or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine
                or CommonEnums.EShape.Polygon or CommonEnums.EShape.Curve or CommonEnums.EShape.BezierCurve
                or CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Spline or CommonEnums.EShape.Oval
                or CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.JoinTool;
        }

        private static CloseShapeTool? Close(List<IDrawObject> chain)
        {
            return Outlines(chain, keepOpenShapes: true) is [{ } outline] ? outline : null;
        }

        /// <summary>The outlines that a run of connected shapes makes up, as copies.</summary>
        internal static List<CloseShapeTool> Outlines(IEnumerable<IDrawObject> chain, bool keepOpenShapes)
        {
            return CloseShapeTool.GetClosedShape([.. chain.SelectMany(Edges).Select(shape => shape.Clone())], CommonConstants.MeetTolerance,
                keepOpenShapes, keepOriginals: true);

            // A joined shape as a whole is read as a line of many short pieces, which is slow and loses its arcs.
            static IEnumerable<IDrawObject> Edges(IDrawObject shape)
            {
                return shape is JoinTool { ShapeParam: JointToolParameter joined } ? joined.DrawingObjects.SelectMany(Edges) : [shape];
            }
        }

        /// <summary>Shapes that touch at their ends, and whether every end meets exactly one other.</summary>
        private static List<(List<IDrawObject> Shapes, bool Closes)> Chains(List<IDrawObject> pieces)
        {
            double tolerance = CommonConstants.MeetTolerance;
            List<UnitPoint> joints = [];
            List<int> ends = [];
            Dictionary<(long, long), List<int>> cells = [];
            int[] parents = [.. Enumerable.Range(0, pieces.Count)];
            List<int> firstPiece = [];

            int Root(int piece)
            {
                while (parents[piece] != piece)
                {
                    piece = parents[piece] = parents[parents[piece]];
                }

                return piece;
            }

            int JointAt(UnitPoint point, int piece)
            {
                long column = (long)Math.Floor(point.X / tolerance);
                long row = (long)Math.Floor(point.Y / tolerance);
                for (long x = column - 1; x <= column + 1; x++)
                {
                    for (long y = row - 1; y <= row + 1; y++)
                    {
                        int index = cells.TryGetValue((x, y), out List<int>? near)
                            ? near.FindIndex(joint => PointHelper.Distance(joints[joint], point) <= tolerance) : -1;
                        if (index >= 0)
                        {
                            parents[Root(piece)] = Root(firstPiece[near![index]]);
                            return near[index];
                        }
                    }
                }

                joints.Add(point);
                ends.Add(0);
                firstPiece.Add(piece);
                if (!cells.TryGetValue((column, row), out List<int>? cell))
                {
                    cells[(column, row)] = cell = [];
                }

                cell.Add(joints.Count - 1);
                return joints.Count - 1;
            }

            for (int piece = 0; piece < pieces.Count; piece++)
            {
                ends[JointAt(ShapeHelper.GetStartPoint(pieces[piece]), piece)]++;
                ends[JointAt(ShapeHelper.GetEndPoint(pieces[piece]), piece)]++;
            }

            HashSet<int> loose = [];
            for (int joint = 0; joint < joints.Count; joint++)
            {
                if (ends[joint] != 2)
                {
                    _ = loose.Add(Root(firstPiece[joint]));
                }
            }

            return [.. pieces.Select((shape, index) => (Shape: shape, Root: Root(index))).GroupBy(entry => entry.Root)
                .Select(chain => (chain.Select(entry => entry.Shape).ToList(), !loose.Contains(chain.Key)))];
        }

        private static List<Part> Nest(List<Contour> contours)
        {
            // From large to small, so the last contour found around another one is the one directly around it.
            Place[] sorted = [.. contours.Select(contour => new Place(contour)).OrderByDescending(place => place.Area)];
            List<int>[] inside = [.. sorted.Select(_ => new List<int>())];
            List<int> outlines = [];
            STRtree<int> places = new();
            for (int index = 0; index < sorted.Length; index++)
            {
                places.Insert(sorted[index].Bounds, index);
            }

            for (int inner = 0; inner < sorted.Length; inner++)
            {
                int outer = places.Query(sorted[inner].Bounds).Where(index => sorted[index].Area > sorted[inner].Area)
                    .OrderDescending().FirstOrDefault(index => sorted[index].Holds(sorted[inner]), -1);
                (outer < 0 ? outlines : inside[outer]).Add(inner);
            }

            return Describe(outlines, hole: false);

            List<Part> Describe(List<int> level, bool hole)
            {
                return [.. level.Select(index => DrawingParts.Describe(sorted[index].Contour, sorted[index].Region, Describe(inside[index], !hole), hole))];
            }
        }

        /// <summary>
        /// Where a contour lies, in contour coordinates. Circles are compared by their middle and radius, which is exact and needs
        /// no outline of many corners for each hole.
        /// </summary>
        private sealed class Place
        {
            /// <summary>How far a hole may reach over an edge it touches and still count as lying inside.</summary>
            private static double Slack => CommonConstants.MeetTolerance / 10;

            private readonly Coordinate center;
            private readonly double radius;
            private IPreparedGeometry? prepared;
            private IndexedFacetDistance? edges;

            public Place(Contour contour)
            {
                Contour = contour;
                Region = contour.Outline?.GetContourRegion(CommonConstants.MeetTolerance);
                center = new Coordinate(contour.Center.XWhole, -contour.Center.YWhole);
                radius = contour.Radius;
                Area = Region?.Area ?? (Math.PI * radius * radius);
                Bounds = Region?.EnvelopeInternal ?? new Envelope(center.X - radius, center.X + radius, center.Y - radius, center.Y + radius);
            }

            public Contour Contour { get; }

            /// <summary>Null for a circle.</summary>
            public Region? Region { get; }
            public double Area { get; }
            public Envelope Bounds { get; }

            public bool Holds(Place inner)
            {
                if (inner.Region != null)
                {
                    return Bounds.Contains(inner.Bounds) && (Region == null
                        ? Array.TrueForAll(inner.Region.Coordinates, corner => corner.Distance(center) <= radius + Slack)
                        : (prepared ??= PreparedGeometryFactory.Prepare(Region)).Contains(inner.Region));
                }

                double room = inner.radius - Slack;
                if (Region == null)
                {
                    return center.Distance(inner.center) + room <= radius;
                }

                if (!Bounds.Contains(inner.center))
                {
                    return false;
                }

                Point middle = Region.Factory.CreatePoint(inner.center);
                return (prepared ??= PreparedGeometryFactory.Prepare(Region)).Contains(middle)
                    && (edges ??= new IndexedFacetDistance(Region)).Distance(middle) >= room;
            }
        }

        private static Part Describe(Contour contour, Region? region, List<Part> holes, bool hole)
        {
            if (contour.Outline is not { } outline)
            {
                double diameter = contour.Radius * 2;
                // A circle that nothing is cut out of may be a hole of its own; one with holes is a round plate.
                DrawingPartKind kind = hole || holes.Count == 0 ? DrawingPartKind.Hole : DrawingPartKind.Plate;
                return new Part(contour, region, new SelectionFrame(contour.Center, diameter, diameter, 0), kind, diameter, diameter, false, holes);
            }

            RectangleF bounds = contour.Shapes[0].GetBoundingRectWOThreshold();
            foreach (IDrawObject shape in contour.Shapes.Skip(1))
            {
                bounds = RectangleF.Union(bounds, shape.GetBoundingRectWOThreshold());
            }

            // A plate that leans is as large as it is upright, so that it is listed with its equals.
            SelectionFrame frame = SelectionFrame.Of([outline], _ => null);
            double width = frame.Angle == 0 ? Math.Abs(bounds.Width) : frame.Width;
            double height = frame.Angle == 0 ? Math.Abs(bounds.Height) : frame.Height;
            bool rectangle = contour.Shapes is [{ ShapeParam: RectangleParameter }] || (contour.Shapes.Count == 4 &&
                contour.Shapes.All(shape => shape.ShapeParam is LineParameter line &&
                    frame.Between(line.StartPoint, line.EndPoint) is var side && (Math.Abs(side.Across) < 0.001 || Math.Abs(side.Up) < 0.001)));
            return new Part(contour, region, frame, hole ? DrawingPartKind.Cutout : DrawingPartKind.Plate, Math.Max(width, height), Math.Min(width, height),
                rectangle, holes);
        }

        /// <summary>Parts with the same key, apart where their outlines or holes do not lie on each other.</summary>
        private static List<List<Part>> Split(IEnumerable<Part> alike)
        {
            List<List<Part>> groups = [];
            foreach (Part part in alike)
            {
                if (groups.Find(group => group[0].Matches(part)) is { } same)
                {
                    same.Add(part);
                }
                else
                {
                    groups.Add([part]);
                }
            }
            return groups;
        }

        private static void AddGroups(List<DrawingPartGroup> groups, IEnumerable<Part> parts, int depth)
        {
            foreach (List<Part> same in parts.GroupBy(part => part.Key).SelectMany(Split)
                .OrderBy(group => group[0].Kind == DrawingPartKind.Hole).ThenByDescending(group => depth == 0 ? group[0].Width : 0)
                .ThenBy(group => group[0].Width))
            {
                Part first = same[0];
                groups.Add(new DrawingPartGroup(first.Kind, depth, same.Count, first.Width, first.Height, first.IsRectangle,
                    first.Contour.Outline == null, [.. same.SelectMany(part => part.Contour.Shapes)]));
                AddGroups(groups, same.SelectMany(part => part.Holes), depth + 1);
            }
        }
    }
}
