using System;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Avalonia.Styling;
using SteelsCAM.Appearance;

namespace SteelsCAM.Pipe;

internal sealed class PipeDevelopmentView : Control
{
    private static readonly Cursor PanCursor = new(StandardCursorType.SizeAll);
    private PipeDevelopment drawing;
    private Vector pan;
    private double zoom = 1;
    private Point dragFrom;
    private IPointer dragPointer;
    private StreamGeometry[] paths = [];

    public PipeDevelopmentView()
    {
        ClipToBounds = true;
        Focusable = true;
        AutomationProperties.SetAutomationId(this, "DevelopmentView");
        AutomationProperties.SetName(this, PipeEditorText.PipeText("2DDevelopment"));
        ActualThemeVariantChanged += (_, _) => InvalidateVisual();
    }

    internal PipeDevelopment Drawing
    {
        get => drawing;
        set
        {
            if (ReferenceEquals(drawing, value))
                return;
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

    private double DrawingScale(Size size)
    {
        double padding = Math.Min(32, Math.Min(size.Width, size.Height) * 0.2);
        double scaleX = drawing.Width > 0 ? Math.Max(1, size.Width - padding * 2) / drawing.Width : double.PositiveInfinity;
        double scaleY = drawing.Height > 0 ? Math.Max(1, size.Height - padding * 2) / drawing.Height : double.PositiveInfinity;
        return Math.Min(scaleX, scaleY) * zoom;
    }

    public override void Render(DrawingContext context)
    {
        var bounds = new Rect(Bounds.Size);
        bool dark = ActualThemeVariant == ThemeVariant.Dark;
        var colors = new ThemeColors(dark);
        context.FillRectangle(new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Canvas)), bounds);
        if (drawing == null)
        {
            using var text = new TextLayout(PipeEditorText.PipeText("SelectCalculateToPreviewTheDevelopment"),
                Typeface.Default, 12, new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Muted)),
                TextAlignment.Center, TextWrapping.Wrap, maxWidth: bounds.Width);
            text.Draw(context, new Point(0, (bounds.Height - text.Height) / 2));
            return;
        }

        var gridColor = PipeCatalogCard.ColorFromRgb(colors.Grid);
        var grid = new Pen(new SolidColorBrush(gridColor, (dark ? 102 : 120) / 255.0));
        const int step = 24;
        for (double x = bounds.Width / 2 % step; x < bounds.Width; x += step)
            context.DrawLine(grid, new Point(x, 0), new Point(x, bounds.Height));
        for (double y = bounds.Height / 2 % step; y < bounds.Height; y += step)
            context.DrawLine(grid, new Point(0, y), new Point(bounds.Width, y));

        double scale = DrawingScale(bounds.Size);
        Point translation = bounds.Center + pan;
        var origin = translation + new Vector(-(drawing.MinX + drawing.Width * 0.5) * scale,
            (drawing.MinY + drawing.Height * 0.5) * scale);
        var axis = new Pen(new SolidColorBrush(gridColor), dashStyle: DashStyle.Dash);
        if (origin.X >= 0 && origin.X <= bounds.Width)
            context.DrawLine(axis, new Point(origin.X, 0), new Point(origin.X, bounds.Height));
        if (origin.Y >= 0 && origin.Y <= bounds.Height)
            context.DrawLine(axis, new Point(0, origin.Y), new Point(bounds.Width, origin.Y));

        using var transform = context.PushTransform(Matrix.CreateScale(scale, scale) *
            Matrix.CreateTranslation(translation.X, translation.Y));
        for (int color = 0; color < paths.Length; color++)
        {
            if (paths[color] is not { } path)
                continue;
            uint rgb = color switch
            {
                1 => colors.Muted,
                2 => colors.Accent,
                3 => colors.Success,
                4 => colors.Warning,
                _ => colors.Text
            };
            var stroke = new Pen(new SolidColorBrush(PipeCatalogCard.ColorFromRgb(rgb)), 1.3 / scale,
                color == 1 ? DashStyle.Dash : null);
            context.DrawGeometry(null, stroke, path);
        }
    }

    private void CachePaths()
    {
        paths = drawing == null ? [] : new StreamGeometry[5];
        if (drawing == null)
            return;

        double centerX = drawing.MinX + drawing.Width * 0.5;
        double centerY = drawing.MinY + drawing.Height * 0.5;
        for (int color = 0; color < paths.Length; color++)
        {
            var path = new StreamGeometry();
            using (var geometry = path.Open())
            {
                foreach (var line in drawing.Lines)
                {
                    int lineColor = line.GetRenk is >= 1 and <= 4 ? line.GetRenk : 0;
                    if (lineColor != color)
                        continue;
                    geometry.BeginFigure(new Point(line.GetStartPointX - centerX, centerY - line.GetStartPointY), isFilled: false);
                    geometry.LineTo(new Point(line.GetEndPointX - centerX, centerY - line.GetEndPointY));
                    geometry.EndFigure(isClosed: false);
                }
            }
            paths[color] = path;
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        Focus(NavigationMethod.Pointer);
        var button = e.GetCurrentPoint(this).Properties.PointerUpdateKind;
        if (button == PointerUpdateKind.LeftButtonPressed && e.ClickCount == 2)
        {
            Fit();
            e.Handled = true;
            return;
        }
        if (drawing == null || button is not (PointerUpdateKind.LeftButtonPressed or PointerUpdateKind.MiddleButtonPressed) || e.ClickCount != 1)
            return;

        dragFrom = e.GetPosition(this);
        dragPointer = e.Pointer;
        dragPointer.Capture(this);
        Cursor = PanCursor;
        e.Handled = true;
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (dragPointer != e.Pointer)
            return;
        var position = e.GetPosition(this);
        pan += position - dragFrom;
        dragFrom = position;
        InvalidateVisual();
        e.Handled = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        if (dragPointer != e.Pointer || e.InitialPressMouseButton is not (MouseButton.Left or MouseButton.Middle))
            return;
        dragPointer.Capture(null);
        e.Handled = true;
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        dragPointer = null;
        Cursor = null;
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        base.OnPointerWheelChanged(e);
        if (drawing == null)
            return;
        ZoomAt(e.GetPosition(this), Math.Pow(1.18, e.Delta.Y));
        e.Handled = true;
    }

    private void ZoomAt(Point point, double factor)
    {
        if (drawing == null)
            return;
        double nextZoom = Math.Clamp(zoom * factor, 0.1, 80);
        double ratio = nextZoom / zoom;
        Vector offset = point - new Rect(Bounds.Size).Center;
        pan = offset - (offset - pan) * ratio;
        zoom = nextZoom;
        InvalidateVisual();
    }

    internal void ZoomBy(double factor) => ZoomAt(new Rect(Bounds.Size).Center, factor);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyModifiers != KeyModifiers.None)
            return;
        switch (e.Key)
        {
            case Key.Home: Fit(); break;
            case Key.Left: Shift(18, 0); break;
            case Key.Right: Shift(-18, 0); break;
            case Key.Up: Shift(0, 18); break;
            case Key.Down: Shift(0, -18); break;
            case Key.Add:
            case Key.OemPlus: ZoomBy(1.18); break;
            case Key.Subtract:
            case Key.OemMinus: ZoomBy(1 / 1.18); break;
            default: return;
        }
        e.Handled = true;
    }

    private void Shift(double x, double y)
    {
        if (drawing == null)
            return;
        pan += new Vector(x, y);
        InvalidateVisual();
    }

    protected override AutomationPeer OnCreateAutomationPeer() => new DevelopmentPeer(this);

    private sealed class DevelopmentPeer(PipeDevelopmentView view) : ControlAutomationPeer(view)
    {
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Pane;
    }
}
