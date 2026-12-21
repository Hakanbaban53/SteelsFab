using RectangleF = System.Drawing.RectangleF;
using Matrix3x2 = System.Numerics.Matrix3x2;
using System;
using Avalonia;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using AvaloniaGeometry = Avalonia.Media.Geometry;
using SnapPointType = SteelsCAM.CadCam.CommonEnums.SnapPointType;

namespace SteelsCAM.CadCam.Rendering
{
    public class CanvasRenderTarget(bool screen = false)
    {
        private DrawingContext frame;

        internal bool UsesScreenColors { get; } = screen;
        internal PixelSize Size { get; private set; }
        internal bool IsReady => Size.Width > 0 && Size.Height > 0;
        internal float StrokeWidth => CanvasViewport.IsValidScale(Transform.M11) ? 1f / Transform.M11 : 1f;
        public Matrix3x2 Transform { get; set; } = Matrix3x2.Identity;
        public DisplayBrushes DisplayBrush { get; private set; }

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
            DisplayBrush = new DisplayBrushes(colors);
        }

        internal void RenderFrame(RenderTargetBitmap target, Action draw)
        {
            using DrawingContext context = target.CreateDrawingContext();
            RenderFrame(context, draw);
        }

        internal void RenderFrame(DrawingContext context, Action draw)
        {
            DrawingContext previous = frame;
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
            frame.FillRectangle(DisplayBrush.DisplayColor.GetBrush(color), new Rect(Size.ToSize(1)));
        }

        internal void DrawBitmap(Bitmap bitmap, RectangleF rectangle, float opacity = 1f)
        {
            if (bitmap == null || rectangle.Width <= 0 || rectangle.Height <= 0)
            {
                return;
            }

            DrawingContext context = frame;
            using DrawingContext.PushedState transform = context.PushTransform(ViewTransform);
            using DrawingContext.PushedState blend = context.PushOpacity(opacity);
            context.DrawImage(bitmap, new Rect(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height));
        }


        internal void DrawSnapPoint(SnapPointType type, float x, float y)
        {
            AvaloniaGeometry geometry = global::SteelsCAM.CadCam.Shared.Core.CanvasMarkerGeometry.GetSnapPoint(type);
            if (geometry == null)
            {
                return;
            }

            DisplayColors colors = DisplayBrush.DisplayColor;
            Color color = type switch
            {
                SnapPointType.OriginSnapPoint => colors.OriginPointColor,
                SnapPointType.AcquiredSnapPoint => colors.AcquiredSnapPointColor,
                SnapPointType.GridSnapPoint => throw new NotImplementedException(),
                SnapPointType.CenterSnapPoint => throw new NotImplementedException(),
                SnapPointType.DivisionSnapPoint => throw new NotImplementedException(),
                SnapPointType.FromSnapPoint => throw new NotImplementedException(),
                SnapPointType.IntersectSnapPoint => throw new NotImplementedException(),
                SnapPointType.InsertionSnapPoint => throw new NotImplementedException(),
                SnapPointType.MidPointSnapPoint => throw new NotImplementedException(),
                SnapPointType.NearestSnapPoint => throw new NotImplementedException(),
                SnapPointType.NodeSnapPoint => throw new NotImplementedException(),
                SnapPointType.PerpendicularSnapPoint => throw new NotImplementedException(),
                SnapPointType.QuadrantSnapPoint => throw new NotImplementedException(),
                SnapPointType.TangentSnapPoint => throw new NotImplementedException(),
                SnapPointType.VertexSnapPoint => throw new NotImplementedException(),
                SnapPointType.TemporaryTrackSnapPoint => throw new NotImplementedException(),
                SnapPointType.ExtensionSnapPoint => throw new NotImplementedException(),
                _ => colors.SnapPointColor,
            };
            DrawMarker(geometry, color, global::SteelsCAM.CadCam.Shared.Core.CanvasMarkerGeometry.IsSnapPointFilled(type), x, y);
        }

        internal void DrawMarker(AvaloniaGeometry geometry, Color color, bool fill, float x, float y)
        {
            using DrawingContext.PushedState transform = frame.PushTransform(Matrix.CreateTranslation(x, y));
            IBrush brush = DisplayBrush.DisplayColor.GetBrush(color);
            frame.DrawGeometry(fill ? brush : null, new Pen(brush), geometry);
        }

        internal void DrawGrid()
        {
            DisplayColors? colors = DisplayBrush?.DisplayColor;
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
            double minUnits = 20d / scale;
            double decade = Math.Pow(10, Math.Floor(Math.Log10(minUnits)));
            double interval = (minUnits <= decade ? 1 : minUnits <= 2 * decade ? 2 : minUnits <= 5 * decade ? 5 : 10) * decade * scale;
            PixelSize size = Size;
            Rect viewport = new(0, 0, size.Width, size.Height);
            if (viewport.Width <= 0 || viewport.Height <= 0)
            {
                return;
            }

            DrawAvaloniaLayer(viewport, DrawLines, EdgeMode.Aliased, Matrix.Identity);

            void DrawLines(DrawingContext context)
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
                context.DrawGeometry(null, new Pen(colors.GetBrush(colors.GridColor)), grid);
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

            using DrawingContext.PushedState renderOptions = frame.PushRenderOptions(new RenderOptions { EdgeMode = edgeMode });
            using DrawingContext.PushedState blend = frame.PushOpacity(opacity);
            using DrawingContext.PushedState transform = frame.PushTransform(view);
            draw(frame);
        }

        private static double FirstGridLine(float origin, double interval)
        {
            double offset = origin % interval;
            return offset < 0 ? offset + interval : offset;
        }

    }
}
