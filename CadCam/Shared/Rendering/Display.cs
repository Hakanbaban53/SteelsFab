using RectangleF = System.Drawing.RectangleF;
using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;
using static SteelsCAM.CadCam.CanvasContour;
using AvMedia = Avalonia.Media;
using Avalonia.Media;
using Avalonia;
using System.Numerics;

namespace SteelsCAM.CadCam.Rendering
{
    public class Display
    {
        private static volatile Display display_0;

        private static object object_0 = new();


        public static Display Instance
        {
            get
            {
                if (display_0 == null)
                {
                    lock (object_0)
                    {
                        if (display_0 == null)
                        {
                            display_0 = new Display();
                        }
                    }
                }
                return display_0;
            }
        }

        private Display()
        {
        }

        public void DrawLine(CanvasRenderTarget target, AvMedia.IBrush brush, AvMedia.IDashStyle style, float width, UnitPoint start, UnitPoint end) =>
            DrawStroke(target, brush, style, width, new AvMedia.LineGeometry(ToContourPoint(start), ToContourPoint(end)));

        public void DrawArc(CanvasRenderTarget target, AvMedia.IBrush brush, AvMedia.IDashStyle style, float width, UnitPoint start, UnitPoint end,
            float radius, float sweep) =>
            DrawArcByDirection(target, brush, style, width, start, end, radius, sweep, CommonEnums.eArc3PDirection.kCCW);

        public void DrawArcByDirection(CanvasRenderTarget target, AvMedia.IBrush brush, AvMedia.IDashStyle style, float width, UnitPoint start,
            UnitPoint end, float radius, float sweep, CommonEnums.eArc3PDirection direction)
        {
            CanvasContour contour = new(ToContourPoint(end),
                [new Segment(ToContourPoint(start), radius, Math.Abs(sweep) > 180, direction == CommonEnums.eArc3PDirection.kCCW)]);
            DrawStroke(target, brush, style, width, contour.CreateGeometry());
        }

        public void DrawCircle(CanvasRenderTarget target, AvMedia.IBrush brush, AvMedia.IDashStyle style, float width, UnitPoint center, float radius) =>
            DrawEllipse(target, brush, style, width, center, radius, radius, 0);

        public void DrawEllipse(CanvasRenderTarget target, AvMedia.IBrush brush, AvMedia.IDashStyle style, float width,
            UnitPoint center, float radiusX, float radiusY, float angle)
        {
            Point origin = ToContourPoint(center);
            Matrix? rotation = angle == 0 ? (Avalonia.Matrix?)null : EllipseRotation(origin, angle);
            CanvasContour contour = new(origin, [], new Avalonia.Size(radiusX, radiusY), transform: rotation);
            DrawStroke(target, brush, style, width, contour.CreateGeometry());
        }

        public void DrawEllipticalArc(CanvasRenderTarget target, AvMedia.IBrush brush, AvMedia.IDashStyle style, float width, UnitPoint center,
            UnitPoint start, UnitPoint end, float radiusX, float radiusY, float angle, float sweepRadians, CommonEnums.eArc3PDirection direction)
        {
            CanvasContour contour = new(ToContourPoint(end),
                [new Segment(ToContourPoint(start), radiusX, Math.Abs(sweepRadians * (180 / Math.PI)) > 180,
                    direction == CommonEnums.eArc3PDirection.kCCW, radiusY)],
                transform: EllipseRotation(ToContourPoint(center), angle));
            DrawStroke(target, brush, style, width, contour.CreateGeometry());
        }

        private static Avalonia.Matrix EllipseRotation(Avalonia.Point center, float angle) =>
            Avalonia.Matrix.CreateRotation(-ConversionHelper.DegressToRadians(angle), center);

        public void DrawConnectedPoints(CanvasRenderTarget target, AvMedia.IBrush brush, AvMedia.IDashStyle style, float width, List<UnitPoint> points, bool closed)
        {
            if (points is { Count: >= 2 })
            {
                DrawStroke(target, brush, style, width, DescribePoints(points, isClosed: closed).CreateGeometry());
            }
        }

        private static void DrawStroke(CanvasRenderTarget target, AvMedia.IBrush brush, AvMedia.IDashStyle style, float width, AvMedia.Geometry geometry)
        {
            Pen pen = new(brush, width, style);
            target.DrawAvaloniaLayer(CanvasOperationPaths.IncludeStrokeBounds(null, geometry, width),
                context => context.DrawGeometry(null, pen, geometry), AvMedia.EdgeMode.Antialias);
        }

        internal static void DrawTrackingPath(CanvasRenderTarget target, AvMedia.Geometry geometry, CommonEnums.eDrawingColorType colorType)
        {
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            bool crossHair = colorType == CommonEnums.eDrawingColorType.CrossHairLinesColor;
            IBrush brush = colors.GetBrush(crossHair ? colors.CrossHairLinesColor : colors.TrackLineColor);
            DrawStroke(target, brush, crossHair ? null : AvMedia.DashStyle.Dash, target.StrokeWidth, geometry);
        }

        internal static void DrawSnapPoint(CanvasRenderTarget target, ISnapPoint snapPoint)
        {
            if (snapPoint.Type == CommonEnums.SnapPointType.GridSnapPoint || snapPoint.SnapPoint.IsNullOrEmpty())
            {
                return;
            }

            CommonEnums.SnapPointType type = snapPoint.IsAcquired ? CommonEnums.SnapPointType.AcquiredSnapPoint : snapPoint.Type;
            Vector2 point = target.ToScreenPoint(snapPoint.SnapPoint.X, snapPoint.SnapPoint.Y);
            target.DrawSnapPoint(type, point.X, point.Y);
        }

        public void DrawImage(CanvasRenderTarget target, AvMedia.Imaging.Bitmap bitmap, RectangleF rectangle, float opacity) =>
            target.DrawBitmap(bitmap, rectangle, opacity);

        public void DrawRectangle(CanvasRenderTarget target, float x, float y, float width, float height, AvMedia.IBrush brush, float strokeWidth)
        {
            RectangleGeometry geometry = new(new Avalonia.Rect(x, y, width, height));
            DrawStroke(target, brush, null, strokeWidth, geometry);
        }

        internal void DrawCamSheet(CanvasRenderTarget target, RectangleF sheet, List<UsedPortionTool> usedPortions, float strokeWidth)
        {
            Rect bounds = new(sheet.X, sheet.Y, sheet.Width, sheet.Height);
            Geometry geometry = CreateCamSheetGeometry(bounds, usedPortions);
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            target.DrawAvaloniaLayer(bounds.Inflate(strokeWidth), context => DrawCamSheet(context, geometry, colors, strokeWidth));
        }

        internal static void DrawCamSheet(AvMedia.DrawingContext context, AvMedia.Geometry geometry,
            DisplayColors colors, float strokeWidth)
        {
            IBrush fill = colors.GetBrush(colors.SheetColor);
            Pen pen = new(colors.GetBrush(colors.DrawingColor), strokeWidth);
            context.DrawGeometry(fill, pen, geometry);
        }

        internal static AvMedia.Geometry CreateCamSheetGeometry(Avalonia.Rect bounds, List<UsedPortionTool> usedPortions)
        {
            RectangleGeometry sheetGeometry = new(bounds);
            AvMedia.Geometry remaining = sheetGeometry;
            if (usedPortions.Count != 0)
            {
                try
                {
                    foreach (UsedPortionTool used in usedPortions)
                    {
                        GeometryGroup group = new() { FillRule = AvMedia.FillRule.EvenOdd };
                        AddContour(used.CAMShapeParam.ClosedShapeOuterLayer);
                        foreach (CloseShapeTool inner in used.CAMShapeParam.ClosedShapeInnerObjects)
                        {
                            AddContour(inner);
                        }

                        if (group.Children.Count != 0)
                        {
                            remaining = new AvMedia.CombinedGeometry(AvMedia.GeometryCombineMode.Exclude, remaining, group);
                        }

                        void AddContour(CloseShapeTool shape)
                        {
                            CanvasContour contour = PrepareContour(shape.GetCloseShapeDrawingObjectsToRender());
                            if (contour != null)
                            {
                                group.Children.Add(contour.CreateGeometry());
                            }
                        }
                    }
                    _ = remaining.Bounds;
                }
                catch (Exception exception)
                {
                    ExceptionHelper.LogError(exception);
                    remaining = sheetGeometry;
                }
            }
            return remaining;
        }
    }
}
