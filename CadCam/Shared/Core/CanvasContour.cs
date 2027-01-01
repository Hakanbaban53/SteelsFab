using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Linq;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using Avalonia.Skia;
using SkiaSharp;

namespace SteelsFab.CadCam.Shared.Core
{
    internal sealed class CanvasContour(Point start, IReadOnlyList<CanvasContour.Segment> segments,
        Size? ellipseRadii = null, bool isClosed = false, Matrix? transform = null)
    {
        internal readonly record struct Segment(Point End, double? Radius = null, bool IsLargeArc = false, bool Clockwise = false, double? RadiusY = null);

        internal Point Start { get; } = start;
        internal Size? EllipseRadii { get; } = ellipseRadii;
        internal bool IsClosed { get; } = isClosed;
        internal Matrix? Transform { get; } = transform;
        internal IReadOnlyList<Segment> Segments { get; } = segments;

        internal Geometry CreateGeometry(bool retainFigures = false)
        {
            Geometry geometry = EllipseRadii is Size radii
                ? new EllipseGeometry(new Rect(Start.X - radii.Width, Start.Y - radii.Height, radii.Width * 2, radii.Height * 2))
                : retainFigures ? CreateFigurePath() : CreatePath();
            if (Transform is Matrix matrix)
            {
                geometry.Transform = new MatrixTransform(matrix);
            }

            return geometry;
        }

        private PathGeometry CreateFigurePath()
        {
            PathSegments segments = [];
            PathFigure figure = new() { StartPoint = Start, IsFilled = true, IsClosed = IsClosed, Segments = segments };
            foreach (Segment segment in Segments)
            {
                if (segment.Radius is double radius)
                {
                    segments.Add(new ArcSegment
                    {
                        Point = segment.End,
                        Size = new Size(radius, segment.RadiusY ?? radius),
                        IsLargeArc = segment.IsLargeArc,
                        SweepDirection = segment.Clockwise ? SweepDirection.Clockwise : SweepDirection.CounterClockwise
                    });
                }
                else
                {
                    segments.Add(new LineSegment { Point = segment.End });
                }
            }
            return new PathGeometry { Figures = [figure] };
        }

        private StreamGeometry CreatePath()
        {
            StreamGeometry path = new();
            using StreamGeometryContext context = path.Open();
            context.BeginFigure(Start, isFilled: true);
            foreach (Segment segment in Segments)
            {
                if (segment.Radius is double arcRadius)
                {
                    context.ArcTo(segment.End, new Size(arcRadius, segment.RadiusY ?? arcRadius), 0, segment.IsLargeArc,
                        segment.Clockwise ? SweepDirection.Clockwise : SweepDirection.CounterClockwise);
                }
                else
                {
                    context.LineTo(segment.End);
                }
            }
            context.EndFigure(IsClosed);
            return path;
        }

        internal void AppendFilledPath(SKPath path, Point origin = default)
        {
            using SKPath contour = new();
            Point start = Start - origin;
            if (EllipseRadii is Size radii)
            {
                contour.AddOval(new SKRect((float)(start.X - radii.Width), (float)(start.Y - radii.Height),
                    (float)(start.X + radii.Width), (float)(start.Y + radii.Height)));
            }
            else
            {
                contour.MoveTo((float)start.X, (float)start.Y);
                foreach (Segment segment in Segments)
                {
                    float x = (float)(segment.End.X - origin.X);
                    float y = (float)(segment.End.Y - origin.Y);
                    if (segment.Radius is double radius)
                    {
                        contour.ArcTo((float)radius, (float)(segment.RadiusY ?? radius), 0, segment.IsLargeArc ? SKPathArcSize.Large : SKPathArcSize.Small,
                            segment.Clockwise ? SKPathDirection.Clockwise : SKPathDirection.CounterClockwise, x, y);
                    }
                    else
                    {
                        contour.LineTo(x, y);
                    }
                }
                contour.Close();
            }
            if (Transform is Matrix transform)
            {
                SKMatrix matrix = (Matrix.CreateTranslation(origin.X, origin.Y) * transform *
                    Matrix.CreateTranslation(-origin.X, -origin.Y)).ToSKMatrix();
                contour.Transform(in matrix);
            }

            path.AddPath(contour);
        }

        /// <returns>
        /// Whether the filled contour contains the point, or null when the point is too near an edge to tell from the chords of its arcs.
        /// </returns>
        internal bool? ContainsAwayFromEdges(Point point, double margin)
        {
            if (EllipseRadii is Size radii)
            {
                double fromCenter = Point.Distance(point, Start);
                return Transform == null && radii.Width == radii.Height && Math.Abs(fromCenter - radii.Width) > margin ? fromCenter < radii.Width : null;
            }
            if (Transform != null)
            {
                return null;
            }

            bool inside = false;
            Point from = Start;
            foreach (Segment segment in Segments.Append(new Segment(Start)))
            {
                Point to = segment.End;
                Vector chord = to - from;
                double lengthSquared = chord.SquaredLength;
                double reach = margin;
                if (segment.Radius is double arcRadius)
                {
                    double radius = Math.Max(Math.Max(arcRadius, segment.RadiusY ?? 0), Math.Sqrt(lengthSquared) / 2);
                    reach += segment.IsLargeArc || segment.RadiusY != null ? radius * 2 : radius - Math.Sqrt(Math.Max(0, (radius * radius) - (lengthSquared / 4)));
                }

                double along = lengthSquared > 0 ? Math.Clamp(Vector.Dot(point - from, chord) / lengthSquared, 0, 1) : 0;
                Vector distance = point - (from + (chord * along));
                // The negated comparison also leaves contours with invalid numbers to the region.
                if (!(distance.SquaredLength > reach * reach))
                {
                    return null;
                }

                if ((from.Y > point.Y) != (to.Y > point.Y) && point.X < from.X + (chord.X * (point.Y - from.Y) / chord.Y))
                {
                    inside = !inside;
                }

                from = to;
            }

            return inside;
        }

        internal static Geometry? CreateGeometry(IDrawObject item, bool retainFigures = false)
        {
            return CreateGeometry(DescribeCadContours(item), retainFigures);
        }

        internal static Geometry? CreateGeometry(IEnumerable<IDrawObject> objects, bool retainFigures = false)
        {
            return CreateGeometry(objects.Where(item => item != null).SelectMany(DescribeCadContours), retainFigures);
        }

        private static Geometry? CreateGeometry(IEnumerable<CanvasContour> contours, bool retainFigures)
        {
            using IEnumerator<CanvasContour> enumerator = contours.GetEnumerator();
            if (!enumerator.MoveNext())
            {
                return null;
            }

            Geometry first = enumerator.Current.CreateGeometry(retainFigures);
            if (!enumerator.MoveNext())
            {
                return first;
            }

            GeometryGroup group = new() { FillRule = FillRule.EvenOdd };
            group.Children.Add(first);
            do
            {
                group.Children.Add(enumerator.Current.CreateGeometry(retainFigures));
            }
            while (enumerator.MoveNext());
            return group;
        }

        internal static IEnumerable<CanvasContour> DescribeCadContours(IDrawObject item)
        {
            CanvasContour? contour;
            switch (item.ObjectType)
            {
                case CommonEnums.EShape.ErrorTool:
                    return [];
                case CommonEnums.EShape.JoinTool when item.IsDxfHatch:
                    return ((JointToolParameter)item.ShapeParam).DrawingObjects.OfType<JoinTool>().Select(DescribeHatchLoop).OfType<CanvasContour>();
                case CommonEnums.EShape.JoinTool:
                    return ((JointToolParameter)item.ShapeParam).DrawingObjects.SelectMany(DescribeCadContours);
                case CommonEnums.EShape.Insert:
                    return ((InsertParameter)item.ShapeParam).InsertObjects.SelectMany(DescribeCadContours);
                case CommonEnums.EShape.ClosedShape:
                    contour = PrepareContour(((CloseShapeTool)item).GetCloseShapeDrawingObjectsToRender());
                    break;
                case CommonEnums.EShape.CAMShape:
                    return DescribeCamContours((CAMShapeTool)item);
                case CommonEnums.EShape.Point:
                    return DescribeCadContours(((PointTool)item).GetIDrawForCAM());
                case CommonEnums.EShape.Image:
                    contour = DescribePoints(item.ShapeParam.Points, isClosed: true);
                    break;
                case CommonEnums.EShape.Line:
                    contour = DescribePoints(item.ShapeParam.Points);
                    break;
                case CommonEnums.EShape.Circle:
                    CircleParameter circle = ((CircleTool)item).CircleParam;
                    contour = DescribeCircle(circle);
                    break;
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                    contour = DescribeArc(((ArcTool)item).ArcParam);
                    break;
                case CommonEnums.EShape.Arc3:
                    contour = DescribeArc3(((Arc3Tool)item).Arc3Param);
                    break;
                case CommonEnums.EShape.Curve:
                    contour = DescribeCurve(((CurveTool)item).CurveParam);
                    break;
                case CommonEnums.EShape.Ellipse:
                    contour = DescribeEllipse((EllipseParameter)item.ShapeParam);
                    break;
                case CommonEnums.EShape.Rectangle:
                    UnitPoint[] corners = item.ShapeParam.Points;
                    contour = corners.Length == 0 ? null : DescribePoints(corners.Append(corners[0]));
                    break;
                case CommonEnums.EShape.Polygon:
                    UnitPoint[] polygon = [.. ((PolygonTool)item).PolygonParam.PolygonPoints];
                    if (polygon.Length != 0)
                    {
                        polygon[^1] = polygon[0];
                    }

                    contour = DescribePoints(polygon);
                    break;
                case CommonEnums.EShape.PolyLine:
                    contour = DescribePoints(((PolyLineParameter)item.ShapeParam).PolylinePoints, repeatSinglePoint: true);
                    break;
                case CommonEnums.EShape.Spline:
                    contour = DescribePoints(((SplineParameter)item.ShapeParam).SplinePoints);
                    break;
                case CommonEnums.EShape.Text:
                    List<IDrawObject>? text = ((TextTool)item).TextParam?.lstShapePolyLines;
                    if (text is { Count: > 0 })
                    {
                        return DescribeTextContours(text);
                    }

                    contour = DescribePoints(item.ShapeParam.Points);
                    break;
                case CommonEnums.EShape.MText:
                    List<IDrawObject>? mtext = ((MTextTool)item).MTextParam?.lstShapePolyLines;
                    if (mtext is { Count: > 0 })
                    {
                        return DescribeTextContours(mtext);
                    }

                    contour = DescribePoints(item.ShapeParam.Points);
                    break;
                default:
                    contour = DescribePoints(item.ShapeParam.Points);
                    break;
            }
            return contour == null ? [] : [contour];
        }

        private static CanvasContour? DescribeHatchLoop(JoinTool loop)
        {
            List<IDrawObject> edges = loop.JointToolParameter.DrawingObjects;
            return edges is [EllipseTool ellipse] && ellipse.EllipseParam.IsFullEllipse
                ? DescribeEllipse(ellipse.EllipseParam)
                : PrepareContour(edges);
        }

        private static IEnumerable<CanvasContour> DescribeTextContours(IEnumerable<IDrawObject> textPaths)
        {
            foreach (IDrawObject item in textPaths)
            {
                if (item != null && DescribePoints(item.ShapeParam.Points, repeatSinglePoint: true) is { } contour)
                {
                    yield return contour;
                }
            }
        }

        internal static IEnumerable<CanvasContour> DescribeCamContours(CAMShapeTool item)
        {
            CanvasContour? outerContour = PrepareContour(item.CAMShapeParam.RequireClosedShapeOuterLayer().GetCloseShapeDrawingObjectsToRender());
            if (outerContour != null)
            {
                yield return outerContour;
            }

            foreach (CloseShapeTool shape in item.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (PrepareContour(shape.GetCloseShapeDrawingObjectsToRender()) is { } innerContour)
                {
                    yield return innerContour;
                }
            }
        }

        internal static CanvasContour? DescribePoints(IEnumerable<UnitPoint> points, bool isClosed = false, bool repeatSinglePoint = false)
        {
            using IEnumerator<UnitPoint> enumerator = points.GetEnumerator();
            if (!enumerator.MoveNext())
            {
                return null;
            }

            Point start = ToContourPoint(enumerator.Current);
            List<Segment> segments = [];
            while (enumerator.MoveNext())
            {
                segments.Add(new Segment(ToContourPoint(enumerator.Current)));
            }

            if (repeatSinglePoint && segments.Count == 0)
            {
                segments.Add(new Segment(start));
            }

            return new CanvasContour(start, segments, isClosed: isClosed);
        }

        private static CanvasContour? DescribeArc3(Arc3Parameter arc)
        {
            return arc.IsPointsInLine() || !(arc.Radius > 0.0 && arc.Radius < 100000000.0)
                ? null
                : new CanvasContour(ToContourPoint(arc.P3),
                [new(ToContourPoint(arc.P1), (float)arc.Radius, Math.Abs(arc.SweepAngle) > 180.0,
                    arc.Direction == CommonEnums.EArc3PDirection.kCCW)]);
        }

        private static CanvasContour DescribeCurve(CurveParameter curve, bool useFullPrecision = false)
        {
            CurveParameter end = (CurveParameter)curve.CloneParameter();
            bool clockwise = curve.Direction == CommonEnums.EArc3PDirection.kCW;
            if (clockwise)
            {
                end.SwapDirection();
            }

            return new CanvasContour(ToContourPoint(curve.StartPoint, useFullPrecision),
                [new(ToContourPoint(end.EndPoint, useFullPrecision), useFullPrecision ? end.Radius : (float)end.Radius,
                    Math.Abs(curve.SweepAngle) > 180.0, clockwise)]);
        }

        internal static CanvasContour DescribeCircle(CircleParameter circle)
        {
            float radius = (float)circle.Radius;
            return new CanvasContour(ToContourPoint(circle.CenterPoint), [], new Size(radius, radius));
        }

        private static CanvasContour DescribeEllipse(EllipseParameter ellipse)
        {
            Point center = ToContourPoint(ellipse.CenterPoint);
            Matrix rotation = Matrix.CreateRotation(-(float)ConversionHelper.DegressToRadians(ellipse.Angle), center);
            float radiusX = (float)ellipse.XRadius;
            float radiusY = (float)ellipse.YRadius;
            return ellipse.IsFullEllipse
                ? new CanvasContour(center, [], new Size(radiusX, radiusY), transform: rotation)
                : new CanvasContour(ToContourPoint(ellipse.EndPoint),
                [new(ToContourPoint(ellipse.StartPoint), radiusX, Math.Abs(ellipse.SweepAngleR * (180.0 / Math.PI)) > 180.0,
                    Clockwise: true, RadiusY: radiusY)], transform: rotation);
        }

        internal static CanvasContour? PrepareContour(List<IDrawObject> objects, bool useFullPrecision = false)
        {
            if (objects == null || objects.Count == 0)
            {
                return null;
            }

            if (objects.Count == 1 && objects[0] is CircleTool circle)
            {
                return useFullPrecision
                    ? new CanvasContour(ToContourPoint(circle.CircleParam.CenterPoint, true), [],
                        new Size(circle.CircleParam.Radius, circle.CircleParam.Radius))
                    : DescribeCircle(circle.CircleParam);
            }

            List<IDrawObject> shapes = ShapeHelper.ConvertShapesToLinesAndCurvesToDraw(objects.CloneWithSameId());
            ShapeHelper.ConnectShapes(ref shapes);
            if (shapes.Count == 0)
            {
                return null;
            }

            List<Segment> segments = new(shapes.Count);
            foreach (IDrawObject shape in shapes)
            {
                switch (shape)
                {
                    case LineTool line:
                        segments.Add(new Segment(ToContourPoint(line.LineParam.EndPoint, useFullPrecision)));
                        break;
                    case CurveTool curve:
                        CurveParameter arc = curve.CurveParam;
                        if (useFullPrecision)
                        {
                            segments.Add(DescribeCurve(arc, true).Segments[0]);
                        }
                        else
                        {
                            segments.Add(new Segment(ToContourPoint(arc.EndPoint), (float)arc.Radius,
                                Math.Abs(arc.SweepAngle) > 180.0, arc.Direction != CommonEnums.EArc3PDirection.kCCW));
                        }

                        break;
                    default:
                        break;
                }
            }
            return new CanvasContour(ToContourPoint(ShapeHelper.GetStartPoint(shapes[0]), useFullPrecision), segments);
        }

        internal static Point ToContourPoint(UnitPoint point)
        {
            return new((float)point.XWhole, (float)-point.YWhole);
        }

        private static Point ToContourPoint(UnitPoint point, bool useFullPrecision)
        {
            return useFullPrecision
            ? new Point(Math.Round(point.XWhole, 6), Math.Round(-point.YWhole, 6))
            : ToContourPoint(point);
        }

        internal static CanvasContour DescribeArc(ArcParameter arc)
        {
            return new(ToContourPoint(arc.EndPoint),
                [new Segment(ToContourPoint(arc.StartPoint), (float)arc.Radius,
                    Math.Abs(arc.SweepAngle) > 180.0, arc.Direction == CommonEnums.EArc3PDirection.kCCW)]);
        }
    }

    internal sealed class CanvasOperationPaths
    {
        private readonly GeometryGroup cutting = new();
        private readonly GeometryGroup marking = new();
        private readonly GeometryGroup open = new();

        internal GeometryGroup? GetGroup(CommonEnums.EOperationMode mode)
        {
            return mode switch
            {
                CommonEnums.EOperationMode.Cutting => cutting,
                CommonEnums.EOperationMode.Marking => marking,
                CommonEnums.EOperationMode.OpenShape => open,
                _ => null
            };
        }

        internal void Clear()
        {
            cutting.Children.Clear();
            marking.Children.Clear();
            open.Children.Clear();
        }

        internal Rect? GetBounds(double strokeWidth)
        {
            Rect? bounds = null;
            AddBounds(cutting);
            AddBounds(marking);
            AddBounds(open);
            return bounds;

            void AddBounds(GeometryGroup group)
            {
                if (group.Children.Count != 0)
                {
                    bounds = IncludeStrokeBounds(bounds, group, strokeWidth);
                }
            }
        }

        internal void Draw(DrawingContext context, double strokeWidth, IBrush cuttingBrush, IBrush markingBrush, IBrush openBrush)
        {
            DrawStroke(cutting, cuttingBrush);
            DrawStroke(marking, markingBrush);
            DrawStroke(open, openBrush);

            void DrawStroke(GeometryGroup group, IBrush brush)
            {
                if (group.Children.Count != 0)
                {
                    context.DrawGeometry(null, new Pen(brush, strokeWidth), group);
                }
            }
        }

        internal void DrawScreen(CanvasRenderTarget target, float strokeWidth, DisplayColors colors)
        {
            DrawStroke(cutting, colors.DrawingColor);
            DrawStroke(marking, colors.MarkingColor);
            DrawStroke(open, colors.OpenShapeColor);

            void DrawStroke(GeometryGroup group, Color color)
            {
                if (group.Children.Count == 0)
                {
                    return;
                }

                Rect bounds = IncludeStrokeBounds(null, group, strokeWidth);
                target.DrawAvaloniaLayer(bounds,
                    context => context.DrawGeometry(null, new Pen(colors.GetBrush(color), strokeWidth), group), EdgeMode.Antialias);
            }
        }

        internal static Rect IncludeStrokeBounds(Rect? bounds, Geometry geometry, double strokeWidth)
        {
            const double miterLimit = 10;
            Rect padded = geometry.Bounds.Inflate(strokeWidth * miterLimit / 2);
            return bounds?.Union(padded) ?? padded;
        }
    }
}
