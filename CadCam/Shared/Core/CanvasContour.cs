using System;
using System.Linq;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Media;
using Avalonia.Skia;
using SkiaSharp;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Rendering;

namespace SteelsCAM.CadCam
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
                case CommonEnums.eShape.ErrorTool:
                    return [];
                case CommonEnums.eShape.JoinTool when item.IsDxfHatch:
                    return ((JointToolParameter)item.ShapeParam).DrawingObjects.OfType<JoinTool>().Select(DescribeHatchLoop).OfType<CanvasContour>();
                case CommonEnums.eShape.JoinTool:
                    return ((JointToolParameter)item.ShapeParam).DrawingObjects.SelectMany(DescribeCadContours);
                case CommonEnums.eShape.Insert:
                    return ((InsertParameter)item.ShapeParam).InsertObjects.SelectMany(DescribeCadContours);
                case CommonEnums.eShape.ClosedShape:
                    contour = PrepareContour(((CloseShapeTool)item).GetCloseShapeDrawingObjectsToRender());
                    break;
                case CommonEnums.eShape.CAMShape:
                    return DescribeCamContours((CAMShapeTool)item);
                case CommonEnums.eShape.Point:
                    return DescribeCadContours(((PointTool)item).GetIDrawForCAM());
                case CommonEnums.eShape.Image:
                    contour = DescribePoints(item.ShapeParam.Points, isClosed: true);
                    break;
                case CommonEnums.eShape.Line:
                    contour = DescribePoints(item.ShapeParam.Points);
                    break;
                case CommonEnums.eShape.Circle:
                    CircleParameter circle = ((CircleTool)item).CircleParam;
                    contour = DescribeCircle(circle);
                    break;
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Arc2:
                    contour = DescribeArc(((ArcTool)item).ArcParam);
                    break;
                case CommonEnums.eShape.Arc3:
                    contour = DescribeArc3(((Arc3Tool)item).Arc3Param);
                    break;
                case CommonEnums.eShape.Curve:
                    contour = DescribeCurve(((CurveTool)item).CurveParam);
                    break;
                case CommonEnums.eShape.Ellipse:
                    contour = DescribeEllipse((EllipseParameter)item.ShapeParam);
                    break;
                case CommonEnums.eShape.Rectangle:
                    UnitPoint[] corners = item.ShapeParam.Points;
                    contour = corners.Length == 0 ? null : DescribePoints(corners.Append(corners[0]));
                    break;
                case CommonEnums.eShape.Polygon:
                    UnitPoint[] polygon = [.. ((PolygonTool)item).PolygonParam.PolygonPoints];
                    if (polygon.Length != 0)
                    {
                        polygon[^1] = polygon[0];
                    }

                    contour = DescribePoints(polygon);
                    break;
                case CommonEnums.eShape.PolyLine:
                    contour = DescribePoints(((PolyLineParameter)item.ShapeParam).PolylinePoints, repeatSinglePoint: true);
                    break;
                case CommonEnums.eShape.Spline:
                    contour = DescribePoints(((SplineParameter)item.ShapeParam).SplinePoints);
                    break;
                case CommonEnums.eShape.Text:
                    List<IDrawObject>? text = ((TextTool)item).TextParam?.lstShapePolyLines;
                    if (text is { Count: > 0 })
                    {
                        return DescribeTextContours(text);
                    }

                    goto default;
                case CommonEnums.eShape.MText:
                    List<IDrawObject>? mtext = ((MTextTool)item).MTextParam?.lstShapePolyLines;
                    if (mtext is { Count: > 0 })
                    {
                        return DescribeTextContours(mtext);
                    }

                    goto default;
                case CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CuttingTool or CommonEnums.eShape.BezierCurve or
                    CommonEnums.eShape.PolyBezierCurve or CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or
                    CommonEnums.eShape.RectangleUsingHeightWidth or CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                    CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                    CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                    CommonEnums.eShape.Oval or CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                    CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                    CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                    CommonEnums.eShape.IrregularShape or CommonEnums.eShape.TextMark:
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
                    arc.Direction == CommonEnums.eArc3PDirection.kCCW)]);
        }

        private static CanvasContour DescribeCurve(CurveParameter curve, bool useFullPrecision = false)
        {
            CurveParameter end = (CurveParameter)curve.CloneParameter();
            bool clockwise = curve.Direction == CommonEnums.eArc3PDirection.kCW;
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

            List<IDrawObject> shapes = ShapeHelper.ConvertShapesToLinesAndCurvesToDraw(objects.CloneWithSameId());
            ShapeHelper.ConnectShapes(ref shapes);
            if (objects.Count == 1 && objects[0] is CircleTool circle)
            {
                return useFullPrecision
                    ? new CanvasContour(ToContourPoint(circle.CircleParam.CenterPoint, true), [],
                        new Size(circle.CircleParam.Radius, circle.CircleParam.Radius))
                    : DescribeCircle(circle.CircleParam);
            }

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
                                Math.Abs(arc.SweepAngle) > 180.0, arc.Direction != CommonEnums.eArc3PDirection.kCCW));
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
                    Math.Abs(arc.SweepAngle) > 180.0, arc.Direction == CommonEnums.eArc3PDirection.kCCW)]);
        }
    }

    internal sealed class CanvasOperationPaths
    {
        private readonly GeometryGroup cutting = new();
        private readonly GeometryGroup marking = new();
        private readonly GeometryGroup open = new();

        internal GeometryGroup? GetGroup(CommonEnums.eOperationMode mode)
        {
            return mode switch
            {
                CommonEnums.eOperationMode.Cutting => cutting,
                CommonEnums.eOperationMode.Marking => marking,
                CommonEnums.eOperationMode.OpenShape => open,
                CommonEnums.eOperationMode.Loop => throw new NotImplementedException(),
                CommonEnums.eOperationMode.MicroJoint => throw new NotImplementedException(),
                CommonEnums.eOperationMode.CommonCutConsider => throw new NotImplementedException(),
                CommonEnums.eOperationMode.CommoncutIgnore => throw new NotImplementedException(),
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
