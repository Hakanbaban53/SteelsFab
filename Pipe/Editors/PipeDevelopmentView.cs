using SteelsFab.Pipe.Geometry;
using SteelsFab.CadCam.Shared.Core;
using System;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Styling;
using SteelsFab.Appearance;

namespace SteelsFab.Pipe.Editors
{
    internal sealed class PipeDevelopmentView : Control
    {
        private static readonly Cursor PanCursor = new(StandardCursorType.SizeAll);
        private PipeDevelopment? drawing;
        private Vector pan;
        private double zoom = 1;
        private readonly TwoFingerGesture touchGesture = new();
        private Point dragFrom;
        private IPointer? dragPointer;
        private StreamGeometry[] paths = [];
        private Pen[] strokes = [];
        private double strokeScale;
        private bool strokeDark;
        private Size gridSize;
        private StreamGeometry? verticalGrid;
        private StreamGeometry? horizontalGrid;

        public PipeDevelopmentView()
        {
            ClipToBounds = true;
            Focusable = true;
            AutomationProperties.SetAutomationId(this, "DevelopmentView");
            AutomationProperties.SetName(this, PipeEditorText.PipeText("2DDevelopment"));
            ActualThemeVariantChanged += (_, _) => InvalidateVisual();
        }

        internal PipeDevelopment? Drawing
        {
            get => drawing;
            set
            {
                if (ReferenceEquals(drawing, value))
                {
                    return;
                }

                drawing = value is { IsValid: true } ? value : null;
                CachePaths();
                Fit();
            }
        }

        internal void Fit()
        {
            pan = default;
            zoom = 1;
            InvalidateVisual();
        }

        private static double Padding(Size size)
        {
            // Leaves room for the dimension lines below and beside the pattern.
            return Math.Min(48, Math.Min(size.Width, size.Height) * 0.2);
        }

        // The pattern also stays below the zoom buttons, which float over the top edge.
        private static double TopInset(Size size)
        {
            return Math.Clamp(52 - Padding(size), 0, size.Height * 0.1);
        }

        private Point Center => new(Bounds.Width / 2, (Bounds.Height + TopInset(Bounds.Size)) / 2);

        private double DrawingScale(Size size)
        {
            PipeDevelopment shown = drawing ?? throw new InvalidOperationException("There is no development to scale.");
            double padding = Padding(size);
            double scaleX = shown.Width > 0 ? Math.Max(1, size.Width - (padding * 2)) / shown.Width : double.PositiveInfinity;
            double scaleY = shown.Height > 0 ? Math.Max(1, size.Height - (padding * 2) - TopInset(size)) / shown.Height : double.PositiveInfinity;
            return Math.Min(scaleX, scaleY) * zoom;
        }

        public override void Render(DrawingContext context)
        {
            Rect bounds = new(Bounds.Size);
            bool dark = ActualThemeVariant == ThemeVariant.Dark;
            ThemeColors colors = new(dark);
            context.FillRectangle(new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Canvas)), bounds);
            if (drawing == null)
            {
                using TextLayout text = new(PipeEditorText.PipeText("NoDevelopmentYet"),
                    Typeface.Default, 12, new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Muted)),
                    TextAlignment.Center, TextWrapping.Wrap, maxWidth: bounds.Width);
                text.Draw(context, new Point(0, (bounds.Height - text.Height) / 2));
                return;
            }

            Color gridColor = PipeCatalogCard.ColorFromRgb(colors.Grid);
            Pen grid = new(new SolidColorBrush(gridColor, (dark ? 102 : 120) / 255.0));
            if (gridSize != bounds.Size)
            {
                gridSize = bounds.Size;
                verticalGrid = BuildGrid(gridSize.Width, gridSize.Height, vertical: true);
                horizontalGrid = BuildGrid(gridSize.Height, gridSize.Width, vertical: false);
            }
            if (verticalGrid != null)
            {
                context.DrawGeometry(null, grid, verticalGrid);
            }

            if (horizontalGrid != null)
            {
                context.DrawGeometry(null, grid, horizontalGrid);
            }

            double scale = DrawingScale(bounds.Size);
            Point translation = Center + pan;
            Point origin = translation + new Vector(-(drawing.MinX + (drawing.Width * 0.5)) * scale,
                (drawing.MinY + (drawing.Height * 0.5)) * scale);
            Pen axis = new(new SolidColorBrush(gridColor), dashStyle: DashStyle.Dash);
            if (origin.X >= 0 && origin.X <= bounds.Width)
            {
                context.DrawLine(axis, new Point(origin.X, 0), new Point(origin.X, bounds.Height));
            }

            if (origin.Y >= 0 && origin.Y <= bounds.Height)
            {
                context.DrawLine(axis, new Point(0, origin.Y), new Point(bounds.Width, origin.Y));
            }

            DrawDimensions(context, colors, new Rect(translation.X - (drawing.Width * scale / 2),
                translation.Y - (drawing.Height * scale / 2), drawing.Width * scale, drawing.Height * scale));
            using DrawingContext.PushedState transform = context.PushTransform(Matrix.CreateScale(scale, scale) *
                Matrix.CreateTranslation(translation.X, translation.Y));
            if (strokes.Length != paths.Length || strokeScale != scale || strokeDark != dark)
            {
                strokeScale = scale;
                strokeDark = dark;
                strokes = new Pen[paths.Length];
                for (int color = 0; color < paths.Length; color++)
                {
                    uint rgb = color switch
                    {
                        1 => colors.Muted,
                        2 => colors.Accent,
                        3 => colors.Success,
                        4 => colors.Warning,
                        _ => colors.Text
                    };
                    strokes[color] = new Pen(new SolidColorBrush(PipeCatalogCard.ColorFromRgb(rgb)), 1.3 / scale,
                        color == 1 ? DashStyle.Dash : null);
                }
            }
            for (int color = 0; color < paths.Length; color++)
            {
                if (paths[color] is { } path)
                {
                    context.DrawGeometry(null, strokes[color], path);
                }
            }
        }

        // The overall width below the pattern and the height to its right.
        private void DrawDimensions(DrawingContext context, ThemeColors colors, Rect pattern)
        {
            const double offset = 18, tick = 5;
            SolidColorBrush ink = new(PipeCatalogCard.ColorFromRgb(colors.Muted));
            SolidColorBrush paper = new(PipeCatalogCard.ColorFromRgb(colors.Canvas));
            Pen pen = new(ink);
            if (pattern.Width > 0)
            {
                double y = pattern.Bottom + offset;
                context.DrawLine(pen, new Point(pattern.Left, y), new Point(pattern.Right, y));
                context.DrawLine(pen, new Point(pattern.Left, y - tick), new Point(pattern.Left, y + tick));
                context.DrawLine(pen, new Point(pattern.Right, y - tick), new Point(pattern.Right, y + tick));
                Label(drawing!.Width, new Point(pattern.Center.X, y));
            }

            if (pattern.Height > 0)
            {
                double x = pattern.Right + offset;
                context.DrawLine(pen, new Point(x, pattern.Top), new Point(x, pattern.Bottom));
                context.DrawLine(pen, new Point(x - tick, pattern.Top), new Point(x + tick, pattern.Top));
                context.DrawLine(pen, new Point(x - tick, pattern.Bottom), new Point(x + tick, pattern.Bottom));
                Point middle = new(x, pattern.Center.Y);
                using DrawingContext.PushedState turned = context.PushTransform(Matrix.CreateTranslation(-middle.X, -middle.Y) *
                    Matrix.CreateRotation(Math.PI / 2) * Matrix.CreateTranslation(middle.X, middle.Y));
                Label(drawing!.Height, middle);
            }

            void Label(double length, Point centre)
            {
                using TextLayout text = new($"{PipeEditorText.Format(length)} mm", Typeface.Default, 11, ink);
                Rect box = new(centre.X - (text.Width / 2) - 4, centre.Y - (text.Height / 2), text.Width + 8, text.Height);
                context.FillRectangle(paper, box);
                text.Draw(context, new Point(box.X + 4, box.Y));
            }
        }

        private static StreamGeometry BuildGrid(double span, double length, bool vertical)
        {
            const int step = 24;
            StreamGeometry grid = new();
            using StreamGeometryContext lines = grid.Open();
            for (double position = span / 2 % step; position < span; position += step)
            {
                lines.BeginFigure(vertical ? new Point(position, 0) : new Point(0, position), isFilled: false);
                lines.LineTo(vertical ? new Point(position, length) : new Point(length, position));
                lines.EndFigure(isClosed: false);
            }
            return grid;
        }

        private void CachePaths()
        {
            paths = drawing == null ? [] : new StreamGeometry[5];
            if (drawing == null)
            {
                return;
            }

            double centerX = drawing.MinX + (drawing.Width * 0.5);
            double centerY = drawing.MinY + (drawing.Height * 0.5);
            StreamGeometryContext[] figures = new StreamGeometryContext[paths.Length];
            try
            {
                foreach (Line line in drawing.Lines)
                {
                    int color = line.GetRenk is >= 1 and <= 4 ? line.GetRenk : 0;
                    if (figures[color] == null)
                    {
                        paths[color] = new StreamGeometry();
                        figures[color] = paths[color].Open();
                    }
                    StreamGeometryContext geometry = figures[color];
                    geometry.BeginFigure(new Point(line.GetStartPointX - centerX, centerY - line.GetStartPointY), isFilled: false);
                    geometry.LineTo(new Point(line.GetEndPointX - centerX, centerY - line.GetEndPointY));
                    geometry.EndFigure(isClosed: false);
                }
            }
            finally
            {
                foreach (StreamGeometryContext figure in figures)
                {
                    figure?.Dispose();
                }
            }
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            if (e.Pointer.Type == PointerType.Touch)
            {
                touchGesture.Press(this, e);
                if (touchGesture.IsClaimed)
                {
                    // Giving up the first finger's capture would take it out of the gesture.
                    dragPointer = null;
                    e.Handled = true;
                    return;
                }
            }
            _ = Focus(NavigationMethod.Pointer);
            PointerUpdateKind button = e.GetCurrentPoint(this).Properties.PointerUpdateKind;
            if (button == PointerUpdateKind.LeftButtonPressed && e.ClickCount == 2)
            {
                Fit();
                e.Handled = true;
                return;
            }
            if (drawing == null || button is not (PointerUpdateKind.LeftButtonPressed or PointerUpdateKind.MiddleButtonPressed) || e.ClickCount != 1)
            {
                return;
            }

            dragFrom = e.GetPosition(this);
            dragPointer = e.Pointer;
            dragPointer.Capture(this);
            Cursor = PanCursor;
            e.Handled = true;
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            if (e.Pointer.Type == PointerType.Touch && touchGesture.Move(this, e, MoveTwoFingers))
            {
                e.Handled = true;
                return;
            }
            if (dragPointer != e.Pointer)
            {
                return;
            }

            Point position = e.GetPosition(this);
            pan += position - dragFrom;
            dragFrom = position;
            InvalidateVisual();
            e.Handled = true;
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            if (e.Pointer.Type == PointerType.Touch)
            {
                bool claimed = touchGesture.IsClaimed;
                touchGesture.Release(e.Pointer);
                if (claimed)
                {
                    e.Handled = true;
                    return;
                }
            }
            if (dragPointer != e.Pointer || e.InitialPressMouseButton is not (MouseButton.Left or MouseButton.Middle))
            {
                return;
            }

            dragPointer.Capture(null);
            e.Handled = true;
        }

        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
        {
            base.OnPointerCaptureLost(e);
            if (e.Pointer.Type == PointerType.Touch)
            {
                touchGesture.Release(e.Pointer);
            }

            dragPointer = null;
            Cursor = null;
        }

        protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
        {
            base.OnPointerWheelChanged(e);
            if (drawing == null)
            {
                return;
            }

            double delta = Configuration.GetConfiguration().IsReverseZoom ? -e.Delta.Y : e.Delta.Y;
            ZoomAt(e.GetPosition(this), Math.Pow(1.18, delta));
            e.Handled = true;
        }

        private void MoveTwoFingers(Point from, Point to, double factor)
        {
            pan += to - from;
            ZoomAt(to, factor);
        }

        private void ZoomAt(Point point, double factor)
        {
            if (drawing == null)
            {
                return;
            }

            double nextZoom = Math.Clamp(zoom * factor, 0.1, 80);
            double ratio = nextZoom / zoom;
            Vector offset = point - Center;
            pan = offset - ((offset - pan) * ratio);
            zoom = nextZoom;
            InvalidateVisual();
        }

        internal void ZoomBy(double factor)
        {
            ZoomAt(Center, factor);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyModifiers != KeyModifiers.None)
            {
                return;
            }

            if (e.Key == Key.Home)
            {
                Fit();
            }
            else if (e.Key == Key.Left)
            {
                Shift(18, 0);
            }
            else if (e.Key == Key.Right)
            {
                Shift(-18, 0);
            }
            else if (e.Key == Key.Up)
            {
                Shift(0, 18);
            }
            else if (e.Key == Key.Down)
            {
                Shift(0, -18);
            }
            else if (e.Key is Key.Add or Key.OemPlus)
            {
                ZoomBy(1.18);
            }
            else if (e.Key is Key.Subtract or Key.OemMinus)
            {
                ZoomBy(1 / 1.18);
            }
            else
            {
                return;
            }
            e.Handled = true;
        }

        private void Shift(double x, double y)
        {
            if (drawing == null)
            {
                return;
            }

            pan += new Vector(x, y);
            InvalidateVisual();
        }

        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new DevelopmentPeer(this);
        }

        private sealed class DevelopmentPeer(PipeDevelopmentView view) : ControlAutomationPeer(view)
        {
            protected override AutomationControlType GetAutomationControlTypeCore()
            {
                return AutomationControlType.Pane;
            }
        }
    }
}
