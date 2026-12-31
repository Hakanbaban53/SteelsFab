using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using NetTopologySuite.Geometries.Prepared;
using NetTopologySuite.Index.Strtree;
using Region = NetTopologySuite.Geometries.Geometry;

namespace SteelsFab.CadCam.CAD.Canvases
{
    internal enum DrawingPartKind { Plate, Hole, Cutout }

    /// <summary>
    /// Equal contours at one place of the nesting. Depth is 0 for an outline, 1 for what is cut out of it and 2 for a plate
    /// lying in that hole. Width is the larger side, or the diameter of a circle. Shapes are those of the drawing itself.
    /// </summary>
    internal sealed record DrawingPartGroup(DrawingPartKind Kind, int Depth, int Count, double Width, double Height, bool IsRectangle,
        IReadOnlyList<IDrawObject> Shapes)
    {
        public string SizeText(CultureInfo culture)
        {
            string width = Math.Round(Width, 2).ToString(culture);
            return Kind == DrawingPartKind.Hole ? "Ø" + width : $"{width} × {Math.Round(Height, 2).ToString(culture)}";
        }
    }

    /// <summary>Reads a drawing as plates with their holes, for the list beside the drawing.</summary>
    internal sealed class DrawingParts
    {
        private sealed record Contour(CloseShapeTool Outline, IReadOnlyList<IDrawObject> Shapes);

        private sealed record Part(Contour Contour, DrawingPartKind Kind, double Width, double Height, bool IsRectangle, List<Part> Holes)
        {
            // Two parts are the same when their outlines and everything in them are.
            public string Key { get; } = string.Create(CultureInfo.InvariantCulture, $"{Kind} {Width:0.00} {Height:0.00} {IsRectangle}")
                + "(" + string.Join(",", Holes.Select(hole => hole.Key).Order(StringComparer.Ordinal)) + ")";
        }

        public IReadOnlyList<DrawingPartGroup> Groups { get; private init; } = [];

        /// <summary>Pieces that should be cut but do not close, each a run of connected shapes.</summary>
        public IReadOnlyList<IReadOnlyList<IDrawObject>> OpenContours { get; private init; } = [];

        /// <summary>Reads copies of the shapes on another thread, so that a large drawing can be edited meanwhile.</summary>
        public static async Task<DrawingParts> ReadAsync(IReadOnlyList<IDrawObject> drawing)
        {
            Dictionary<IDrawObject, IDrawObject> originals = new(ReferenceEqualityComparer.Instance);
            foreach (IDrawObject shape in drawing.Where(IsContour))
            {
                originals.Add(shape.Clone(), shape);
            }

            DrawingParts parts = await Task.Run(() => Read(originals.Keys)).ConfigureAwait(false);
            IReadOnlyList<IDrawObject> Originals(IReadOnlyList<IDrawObject> copies)
            {
                return [.. copies.Select(copy => originals[copy])];
            }

            return new DrawingParts
            {
                Groups = [.. parts.Groups.Select(group => group with { Shapes = Originals(group.Shapes) })],
                OpenContours = [.. parts.OpenContours.Select(Originals)]
            };
        }

        public static DrawingParts Read(IEnumerable<IDrawObject> drawing)
        {
            List<Contour> closed = [];
            List<IDrawObject> pieces = [];
            foreach (IDrawObject shape in drawing)
            {
                if (!IsContour(shape))
                {
                    continue;
                }

                if (shape.IsCloseShape)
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
            return CloseShapeTool.GetClosedShape([.. chain.Select(shape => shape.Clone())], CommonConstants.MeetTolerance,
                keepOpenShapes: true, keepOriginals: true) is [{ } outline] ? outline : null;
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
            if (contours.Count == 0)
            {
                return [];
            }

            // From large to small, so the last contour found around another one is the one directly around it.
            (Contour Contour, Region Region, double Area)[] sorted = [.. contours
                .Select(contour => (Contour: contour, Region: contour.Outline.GetContourRegion(CommonConstants.MeetTolerance)))
                .Select(entry => (entry.Contour, entry.Region, entry.Region.Area)).OrderByDescending(entry => entry.Area)];
            IPreparedGeometry?[] prepared = new IPreparedGeometry?[sorted.Length];
            List<int>[] inside = [.. sorted.Select(_ => new List<int>())];
            List<int> outlines = [];
            STRtree<int> places = new();
            for (int index = 0; index < sorted.Length; index++)
            {
                places.Insert(sorted[index].Region.EnvelopeInternal, index);
            }

            for (int inner = 0; inner < sorted.Length; inner++)
            {
                int outer = places.Query(sorted[inner].Region.EnvelopeInternal).Where(index => sorted[index].Area > sorted[inner].Area &&
                        sorted[index].Region.EnvelopeInternal.Contains(sorted[inner].Region.EnvelopeInternal))
                    .OrderDescending().FirstOrDefault(index =>
                        (prepared[index] ??= PreparedGeometryFactory.Prepare(sorted[index].Region)).Contains(sorted[inner].Region), -1);
                (outer < 0 ? outlines : inside[outer]).Add(inner);
            }

            return Describe(outlines, hole: false);

            List<Part> Describe(List<int> level, bool hole)
            {
                return [.. level.Select(index => DrawingParts.Describe(sorted[index].Contour, Describe(inside[index], !hole), hole))];
            }
        }

        private static Part Describe(Contour contour, List<Part> holes, bool hole)
        {
            if (contour.Shapes is [{ ShapeParam: CircleParameter circle }])
            {
                return new Part(contour, DrawingPartKind.Hole, circle.Radius * 2, circle.Radius * 2, false, holes);
            }

            RectangleF bounds = contour.Shapes[0].GetBoundingRectWOThreshold();
            foreach (IDrawObject shape in contour.Shapes.Skip(1))
            {
                bounds = RectangleF.Union(bounds, shape.GetBoundingRectWOThreshold());
            }

            // A plate that leans is as large as it is upright, so that it is listed with its equals.
            SelectionFrame frame = SelectionFrame.Of([contour.Outline], _ => null);
            double width = frame.Angle == 0 ? Math.Abs(bounds.Width) : frame.Width;
            double height = frame.Angle == 0 ? Math.Abs(bounds.Height) : frame.Height;
            bool rectangle = contour.Shapes is [{ ShapeParam: RectangleParameter }] || (contour.Shapes.Count == 4 &&
                contour.Shapes.All(shape => shape.ShapeParam is LineParameter line &&
                    frame.Between(line.StartPoint, line.EndPoint) is var side && (Math.Abs(side.Across) < 0.001 || Math.Abs(side.Up) < 0.001)));
            return new Part(contour, hole ? DrawingPartKind.Cutout : DrawingPartKind.Plate, Math.Max(width, height), Math.Min(width, height),
                rectangle, holes);
        }

        private static void AddGroups(List<DrawingPartGroup> groups, IEnumerable<Part> parts, int depth)
        {
            foreach (List<Part> same in parts.GroupBy(part => part.Key).Select(group => group.ToList())
                .OrderBy(group => group[0].Kind == DrawingPartKind.Hole).ThenByDescending(group => depth == 0 ? group[0].Width : 0)
                .ThenBy(group => group[0].Width))
            {
                Part first = same[0];
                groups.Add(new DrawingPartGroup(first.Kind, depth, same.Count, first.Width, first.Height, first.IsRectangle,
                    [.. same.SelectMany(part => part.Contour.Shapes)]));
                AddGroups(groups, same.SelectMany(part => part.Holes), depth + 1);
            }
        }
    }
}
