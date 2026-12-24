using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System;
using System.Globalization;
using Avalonia;
using Avalonia.Media;

namespace SteelsCAM.CadCam.Shared.Controls.RulerControl
{
    internal sealed class SheetRulerDrawing(Size size, RulerOrientation orientation, RulerAlignment alignment,
        double zoom, double originOffset, int divisionMarkFactor, Typeface typeface, double fontSize, Color background, Color foreground)
    {
        private const int MidMarkFactor = 3;
        private static readonly CultureInfo LabelCulture = CultureInfo.GetCultureInfo("en-US");
        private readonly SolidColorBrush ink = new(foreground);
        private readonly Pen majorMark = new(Brushes.Gray, 0.6);
        private readonly Pen minorMark = new(new SolidColorBrush(foreground), 0.6);

        internal static int MajorIntervalAtZoom(double zoom)
        {
            return zoom switch
            {
                < 0.1 => 5000,
                < 0.4 => 500,
                > 40.0 => 1,
                > 3.0 => 10,
                > 1.0 => 50,
                _ => 100,
            };
        }

        internal void Draw(DrawingContext context, RectangleF viewport)
        {
            bool horizontal = orientation == RulerOrientation.orHorizontal;
            Rect bounds = new(0, 0, horizontal ? size.Width * zoom : size.Width, horizontal ? size.Height : size.Height * zoom);
            Pen border = new(ink);
            context.DrawRectangle(new SolidColorBrush(background), border, bounds);
            context.DrawRectangle(null, border, bounds);

            int interval = MajorIntervalAtZoom(zoom);
            int major = interval == 1 ? 10 : interval;
            int middle = major / 2;
            int minor = major / 10;
            if (horizontal && viewport.Top <= 0)
            {
                DrawHorizontalMarks(context, viewport, major, middle, minor);
            }
            else if (!horizontal && viewport.Left <= 0)
            {
                DrawVerticalMarks(context, viewport, major, middle, minor);
            }
        }

        private void DrawHorizontalMarks(DrawingContext context, RectangleF viewport, int major, int middle, int minor)
        {
            int origin = Convert.ToInt32(originOffset);
            int left = Convert.ToInt32(Math.Max(viewport.Left, 0)) - origin;
            int right = Convert.ToInt32(Math.Min(viewport.Right, size.Width)) - origin;
            int start = left - (left % minor);
            int end = right + minor + (right % minor);
            for (int tick = start; tick <= end; tick += minor)
            {
                double x = (tick + originOffset) * zoom;
                if (tick % major == 0)
                {
                    DrawHorizontalLabel(context, tick, x.ConvertToInt32Safe());
                }
                else
                {
                    context.DrawLine(minorMark, new Point(x, 0), new Point(x, size.Height / (tick % middle == 0 ? MidMarkFactor : divisionMarkFactor)));
                }
            }
        }

        private void DrawVerticalMarks(DrawingContext context, RectangleF viewport, int major, int middle, int minor)
        {
            int origin = Convert.ToInt32(originOffset);
            int bottom = Convert.ToInt32(-Math.Min(viewport.Bottom, size.Height)) - origin;
            int top = Convert.ToInt32(-Math.Max(viewport.Top, 0)) - origin;
            int start = top - (top % minor);
            int end = -(bottom + (bottom % minor));
            for (int tick = start; tick <= end; tick += minor)
            {
                double y = (size.Height - tick - originOffset) * zoom;
                if (tick % major == 0)
                {
                    DrawVerticalLabel(context, tick, y.ConvertToInt32Safe());
                }
                else
                {
                    context.DrawLine(minorMark, new Point(size.Width, y), new Point(size.Width - (size.Width / (tick % middle == 0 ? MidMarkFactor : divisionMarkFactor)), y));
                }
            }
        }

        private void DrawHorizontalLabel(DrawingContext context, int tick, int x)
        {
            FormattedText text = FormatLabel(tick);
            double labelX = tick == size.Width ? x - text.Width : x - (text.Width / 2);
            double labelY = 0;
            double markTop = 0;
            double markBottom = size.Height;
            switch (alignment)
            {
                case RulerAlignment.raTopOrLeft:
                    labelY = size.Height - text.Height;
                    markBottom = labelY;
                    break;
                case RulerAlignment.raMiddle:
                    markTop = text.Height;
                    markBottom = size.Height - 2;
                    break;
                case RulerAlignment.raBottomOrRight:
                    markTop = text.Height;
                    break;
                default:
                    break;
            }
            if (tick != 0 || originOffset != 0 || tick == size.Width)
            {
                context.DrawText(text, new Point(labelX, labelY));
            }

            context.DrawLine(majorMark, new Point(x, (int)markTop), new Point(x, (int)markBottom));
        }

        private void DrawVerticalLabel(DrawingContext context, int tick, int y)
        {
            const int inset = 2;
            FormattedText text = FormatLabel(tick);
            double labelX = inset;
            double labelY = tick == size.Height ? y : y - (text.Height / 2);
            double markLeft = 0;
            double markRight = size.Width;
            switch (alignment)
            {
                case RulerAlignment.raTopOrLeft:
                    labelX = (int)(size.Width - text.Width - inset);
                    markRight = labelX - inset;
                    break;
                case RulerAlignment.raMiddle:
                    labelX = (int)((size.Width / 2) - (text.Width / 2));
                    markLeft = labelX + text.Width + inset;
                    markRight = text.Width - inset;
                    break;
                case RulerAlignment.raBottomOrRight:
                    markLeft = size.Width;
                    markRight = text.Width + (inset * 3);
                    break;
                default:
                    break;
            }
            if (tick != 0 || originOffset != 0 || tick == size.Height)
            {
                context.DrawText(text, new Point(labelX, labelY));
            }

            context.DrawLine(majorMark, new Point((int)markLeft, y), new Point((int)markRight, y));
        }

        private FormattedText FormatLabel(int tick)
        {
            return new(tick.ToString(CultureInfo.CurrentCulture), LabelCulture, FlowDirection.LeftToRight, typeface, fontSize, ink);
        }
    }
}
