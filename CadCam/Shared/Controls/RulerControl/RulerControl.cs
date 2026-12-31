using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Rendering;
using System;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Vector2 = System.Numerics.Vector2;

namespace SteelsFab.CadCam.Shared.Controls.RulerControl
{
    internal sealed class RulerControl(DrawingCanvasSurface canvas, RulerOrientation orientation, FontFamily fontFamily) : Control
    {
        private readonly record struct Layout(Size Size, double Origin, double Scale, int Major, Color Background, Color Foreground, double FontSize);
        private static readonly CultureInfo LabelCulture = CultureInfo.GetCultureInfo("en-US");
        private Layout previousLayout;
        private DrawingGroup? ticks;
        private Geometry? outline;
        private Color background;
        private Color foreground;
        private Color trackColor;
        private Color negativeTrackColor;
        private double fontSize = 12;

        internal void SetPalette(Color background, Color foreground, Color trackColor, Color negativeTrackColor)
        {
            this.background = background;
            this.foreground = foreground;
            this.trackColor = trackColor;
            this.negativeTrackColor = negativeTrackColor;
            InvalidateVisual();
        }

        internal void SetFontSize(CommonEnums.RulerStyle style)
        {
            fontSize = style == CommonEnums.RulerStyle.Thick ? 12 : 11;
            InvalidateVisual();
        }

        public override void Render(DrawingContext context)
        {
            base.Render(context);
            Size size = Bounds.Size;
            double scale = canvas.ViewScale;
            if (!canvas.CanvasRenderTarget.IsReady || size.Width < 1 || size.Height < 1)
            {
                return;
            }

            Vector2 translation = canvas.GetScreenPointFromCanvasPoint(Vector2.Zero);
            double dpi = TopLevel.GetTopLevel(this)?.RenderScaling ?? 1;
            bool horizontal = orientation == RulerOrientation.orHorizontal;
            double origin = horizontal ? (translation.X / dpi) + size.Height : translation.Y / dpi;
            int major = LabelInterval(scale / dpi);
            Layout layout = new(size, origin, scale / dpi, major, background, foreground, fontSize);
            if (ticks == null || outline == null || previousLayout != layout)
            {
                outline = CreateOutline(size, horizontal);
                ticks = new DrawingGroup();
                using DrawingContext drawing = ticks.Open();
                DrawRuler(drawing, layout, outline, horizontal);
                previousLayout = layout;
            }
            ticks.Draw(context);

            double pointer = horizontal ? canvas.MousePoint.X : canvas.MousePoint.Y;
            double position = origin + ((horizontal ? pointer : -pointer) * layout.Scale);
            Rect band = RulerTracking.GetBand(outline.Bounds, orientation, origin, position);
            if (band.Width <= 0 || band.Height <= 0)
            {
                return;
            }

            Color ink = pointer < 0 ? negativeTrackColor : trackColor;
            using DrawingContext.PushedState clip = context.PushGeometryClip(outline);
            context.DrawRectangle(new SolidColorBrush(ink, .1), new Pen(new SolidColorBrush(ink)), band);
        }

        /// <summary>How far apart the numbers stand: 1, 2 or 5 times a power of ten, with room for a long number at every zoom.</summary>
        internal static int LabelInterval(double scale)
        {
            return (int)Math.Clamp(CoOrdinateHelper.GridInterval(60 / scale), 1, 1_000_000_000);
        }

        private static StreamGeometry CreateOutline(Size size, bool horizontal)
        {
            StreamGeometry geometry = new();
            using StreamGeometryContext path = geometry.Open();
            path.BeginFigure(new Point(horizontal ? size.Height : 0, 0), isFilled: true);
            path.LineTo(new Point(size.Width, 0));
            path.LineTo(new Point(size.Width, horizontal ? size.Height : size.Height - size.Width));
            path.LineTo(new Point(0, size.Height));
            path.EndFigure(isClosed: true);
            return geometry;
        }

        private void DrawRuler(DrawingContext context, Layout layout, Geometry outline, bool horizontal)
        {
            SolidColorBrush brush = new(layout.Foreground);
            context.DrawGeometry(new SolidColorBrush(layout.Background), new Pen(brush), outline);
            using DrawingContext.PushedState clip = context.PushGeometryClip(outline);
            Pen minorMark = new(brush, .6);
            Pen majorMark = new(Brushes.Gray, .6);
            Typeface typeface = new(fontFamily);
            double extent = horizontal ? layout.Size.Width : layout.Size.Height;
            int divisions = layout.Major == 1 ? 1 : 10;
            double step = (double)layout.Major / divisions;
            double start = (horizontal ? -layout.Origin : layout.Origin - extent) / layout.Scale;
            double end = (horizontal ? extent - layout.Origin : layout.Origin) / layout.Scale;
            long first = (long)Math.Floor(start / step);
            long last = (long)Math.Ceiling(end / step);
            // Long numbers do not fit across the upright ruler and are written along it, all of them, so that they read alike.
            bool turned = !horizontal && Math.Max(Label(first * step).Width, Label(last * step).Width) + 4 > layout.Size.Width;
            Rect? previousLabel = null;
            for (long index = first; index <= last; index++)
            {
                double value = index * step;
                double position = layout.Origin + ((horizontal ? value : -value) * layout.Scale);
                if (index % divisions != 0)
                {
                    double thickness = horizontal ? layout.Size.Height : layout.Size.Width;
                    double markSize = thickness / (index % 5 == 0 ? 3 : 5);
                    if (horizontal)
                    {
                        context.DrawLine(minorMark, new Point(position, 0), new Point(position, markSize));
                    }
                    else
                    {
                        context.DrawLine(minorMark, new Point(thickness - markSize, position), new Point(thickness, position));
                    }

                    continue;
                }

                FormattedText text = Label(value);
                Size room = turned ? new Size(text.Height, text.Width) : new Size(text.Width, text.Height);
                Point label = horizontal
                    ? new Point(position - (room.Width / 2), layout.Size.Height - room.Height)
                    : new Point(2, position - (room.Height / 2));
                Rect labelBounds = new(label, room);
                bool fits = outline.FillContains(labelBounds.TopLeft) && outline.FillContains(labelBounds.BottomRight);
                if (fits && (!horizontal || previousLabel?.Intersects(labelBounds) != true))
                {
                    using DrawingContext.PushedState place = context.PushTransform(turned
                        ? Matrix.CreateRotation(-Math.PI / 2) * Matrix.CreateTranslation(label.X, label.Y + room.Height)
                        : Matrix.CreateTranslation(label.X, label.Y));
                    context.DrawText(text, default);
                    previousLabel = labelBounds.Inflate(4);
                }
                if (horizontal)
                {
                    context.DrawLine(majorMark, new Point(position, 0), new Point(position, label.Y));
                }
                else
                {
                    context.DrawLine(majorMark, new Point(layout.Size.Width, position),
                        new Point(fits ? room.Width + 6 : text.Height, position));
                }
            }

            FormattedText Label(double value)
            {
                return new(value.ToString("0", LabelCulture), LabelCulture, FlowDirection.LeftToRight, typeface, layout.FontSize, brush);
            }
        }
    }
}
