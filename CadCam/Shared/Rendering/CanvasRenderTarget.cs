using RectangleF = System.Drawing.RectangleF;
using Matrix3x2 = System.Numerics.Matrix3x2;
using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SteelsFab.CadCam.Shared.Core;
using AvaloniaGeometry = Avalonia.Media.Geometry;
using SnapPointType = SteelsFab.CadCam.Shared.Core.CommonEnums.SnapPointType;

namespace SteelsFab.CadCam.Shared.Rendering
{
    internal class CanvasRenderTarget(bool screen = false)
    {
        private DrawingContext? frame;
        private DisplayBrushes? displayBrush;

        private DrawingContext Frame => frame ?? throw new UnreachableException("frame has no value.");

        internal bool UsesScreenColors { get; } = screen;
        internal PixelSize Size { get; private set; }
        internal bool IsReady => Size.Width > 0 && Size.Height > 0;
        /// <summary>Device pixels in one screen unit: 1 on most monitors, about 3 on a phone.</summary>
        internal float Density { get; set; } = 1;

        internal float StrokeWidth => CanvasViewport.IsValidScale(Transform.M11) ? Density / Transform.M11 : 1f;
        public Matrix3x2 Transform { get; set; } = Matrix3x2.Identity;
        internal bool HasDisplayBrush => displayBrush != null;
        public DisplayBrushes DisplayBrush => displayBrush ?? throw new UnreachableException("DisplayBrush has no value.");

        internal System.Numerics.Vector2 ToScreenPoint(double x, double y)
        {
            return CanvasViewport.ToScreenPoint(Transform, new System.Numerics.Vector2((float)x, (float)y));
        }

        internal void Resize(PixelSize size)
        {
            Size = size;
        }

        public void InitializeDisplayBrushes(DisplayColors colors)
        {
            displayBrush = new DisplayBrushes(colors);
        }

        internal void RenderFrame(RenderTargetBitmap target, Action draw)
        {
            using DrawingContext context = target.CreateDrawingContext();
            RenderFrame(context, draw);
        }

        internal void RenderFrame(DrawingContext context, Action draw)
        {
            DrawingContext? previous = frame;
            frame = context;
            try
            {
                draw();
            }
            finally
            {
                frame = previous;
            }
        }

        internal RenderTargetBitmap Capture(Action draw)
        {
            RenderTargetBitmap bitmap = new(Size, new Vector(96, 96));
            try
            {
                RenderFrame(bitmap, draw);
                return bitmap;
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
        }

        internal void Clear(Color color)
        {
            Frame.FillRectangle(DisplayBrush.DisplayColor.GetBrush(color), new Rect(Size.ToSize(1)));
        }

        internal void DrawBitmap(Bitmap? bitmap, RectangleF rectangle, float opacity = 1f)
        {
            if (bitmap == null || rectangle.Width <= 0 || rectangle.Height <= 0)
            {
                return;
            }

            DrawingContext context = Frame;
            Matrix view = ViewTransform;
            Rect destination = new(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height);
            Rect pixels = destination.TransformToAABB(view);
            // A bitmap drawn at its own size is put on whole pixels, or panning and dragging blur its lines.
            if (view is { M12: 0, M21: 0 } && Math.Abs(pixels.Width - bitmap.PixelSize.Width) < 1.5 &&
                Math.Abs(pixels.Height - bitmap.PixelSize.Height) < 1.5)
            {
                view = Matrix.Identity;
                destination = new Rect(Math.Round(pixels.X), Math.Round(pixels.Y), bitmap.PixelSize.Width, bitmap.PixelSize.Height);
            }

            using DrawingContext.PushedState transform = context.PushTransform(view);
            using DrawingContext.PushedState blend = context.PushOpacity(opacity);
            context.DrawImage(bitmap, destination);
        }


        internal void DrawSnapPoint(SnapPointType type, float x, float y)
        {
            AvaloniaGeometry? geometry = CanvasMarkerGeometry.GetSnapPoint(type);
            if (geometry == null)
            {
                return;
            }

            DisplayColors colors = DisplayBrush.DisplayColor;
            Color color = type switch
            {
                SnapPointType.OriginSnapPoint => colors.OriginPointColor,
                SnapPointType.AcquiredSnapPoint => colors.AcquiredSnapPointColor,
                SnapPointType.GridSnapPoint
                    or SnapPointType.CenterSnapPoint
                    or SnapPointType.DivisionSnapPoint
                    or SnapPointType.FromSnapPoint
                    or SnapPointType.IntersectSnapPoint
                    or SnapPointType.InsertionSnapPoint
                    or SnapPointType.MidPointSnapPoint
                    or SnapPointType.NearestSnapPoint
                    or SnapPointType.NodeSnapPoint
                    or SnapPointType.PerpendicularSnapPoint
                    or SnapPointType.QuadrantSnapPoint
                    or SnapPointType.TangentSnapPoint
                    or SnapPointType.VertexSnapPoint
                    or SnapPointType.TemporaryTrackSnapPoint
                    or SnapPointType.ExtensionSnapPoint => colors.SnapPointColor,
                _ => colors.SnapPointColor,
            };
            DrawMarker(geometry, color, CanvasMarkerGeometry.IsSnapPointFilled(type), x, y);
        }

        internal void DrawNode(SnapPointType type, float x, float y)
        {
            if (CanvasMarkerGeometry.GetSnapPoint(type) is { } geometry)
            {
                DrawMarker(geometry, Brushes.White, new Pen(DisplayBrush.SelectedObjectBrush, 1.5), x, y);
            }
        }

        internal void DrawMarker(AvaloniaGeometry geometry, Color color, bool fill, float x, float y)
        {
            IBrush brush = DisplayBrush.DisplayColor.GetBrush(color);
            DrawMarker(geometry, fill ? brush : null, new Pen(brush), x, y);
        }

        private void DrawMarker(AvaloniaGeometry geometry, IBrush? fill, Pen pen, float x, float y)
        {
            using DrawingContext.PushedState transform = Frame.PushTransform(Matrix.CreateScale(Density, Density) * Matrix.CreateTranslation(x, y));
            Frame.DrawGeometry(fill, pen, geometry);
        }

        internal void DrawGrid()
        {
            DisplayColors? colors = displayBrush?.DisplayColor;
            if (colors == null || !colors.UsesScreenColors)
            {
                return;
            }

            Matrix3x2 transform = Transform;
            float scale = transform.M11;
            if (!CanvasViewport.IsValidScale(scale))
            {
                return;
            }
            // Advance through 1, 2 and 5 drawing units per decade, with a minimum visible cell size.
            double cell = CoOrdinateHelper.GridInterval(20d * Density / scale);
            double interval = cell * scale;
            // Every fifth line stands out, or every second one when the cells are 5, 50 and so on, which keeps those lines on 10, 100.
            double wide = interval * (CoOrdinateHelper.GridInterval(5 * cell) > 5.5 * cell ? 2 : 5);
            double width = Math.Max(1, Math.Round(Density / 2));
            PixelSize size = Size;
            Rect viewport = new(0, 0, size.Width, size.Height);
            if (viewport.Width <= 0 || viewport.Height <= 0)
            {
                return;
            }

            DrawAvaloniaLayer(viewport, DrawLines, EdgeMode.Aliased, Matrix.Identity);

            void DrawLines(DrawingContext context)
            {
                DrawLinesEvery(context, interval, colors.GridColor);
                DrawLinesEvery(context, wide, colors.WideGridColor);
            }

            void DrawLinesEvery(DrawingContext context, double interval, Color color)
            {
                System.Numerics.Vector2 origin = transform.Translation;
                StreamGeometry grid = new();
                using (StreamGeometryContext path = grid.Open())
                {
                    for (double x = FirstGridLine(origin.X, interval); x < size.Width; x += interval)
                    {
                        double pixel = Math.Floor(x) + 0.5;
                        path.BeginFigure(new Point(pixel, 0), false);
                        path.LineTo(new Point(pixel, size.Height));
                        path.EndFigure(false);
                    }
                    for (double y = FirstGridLine(origin.Y, interval); y < size.Height; y += interval)
                    {
                        double pixel = Math.Floor(y) + 0.5;
                        path.BeginFigure(new Point(0, pixel), false);
                        path.LineTo(new Point(size.Width, pixel));
                        path.EndFigure(false);
                    }
                }
                context.DrawGeometry(null, new Pen(colors.GetBrush(color), width), grid);
            }
        }

        internal Matrix ViewTransform
        {
            get
            {
                Matrix3x2 view = Transform;
                return new Matrix(view.M11, view.M12, view.M21, view.M22, view.M31, view.M32);
            }
        }

        internal void DrawAvaloniaLayer(Drawing drawing, float margin,
            EdgeMode edgeMode = EdgeMode.Aliased)
        {
            if (drawing is DrawingGroup { Children.Count: 0 })
            {
                return;
            }

            DrawAvaloniaLayer(drawing.GetBounds().Inflate(margin), drawing.Draw, edgeMode);
        }

        internal bool IntersectsViewport(Rect bounds, Matrix view)
        {
            Rect visible = bounds.TransformToAABB(view).Intersect(new Rect(Size.ToSize(1)));
            return visible.Width > 0 && visible.Height > 0;
        }

        internal void DrawAvaloniaLayer(Rect bounds, Action<DrawingContext> draw,
            EdgeMode edgeMode = EdgeMode.Aliased, Matrix? viewTransform = null, float opacity = 1f)
        {
            Matrix view = viewTransform ?? ViewTransform;
            if (!IntersectsViewport(bounds, view))
            {
                return;
            }

            using DrawingContext.PushedState renderOptions = Frame.PushRenderOptions(new RenderOptions { EdgeMode = edgeMode });
            using DrawingContext.PushedState blend = Frame.PushOpacity(opacity);
            using DrawingContext.PushedState transform = Frame.PushTransform(view);
            draw(Frame);
        }

        private static double FirstGridLine(float origin, double interval)
        {
            double offset = origin % interval;
            return offset < 0 ? offset + interval : offset;
        }

    }
}
