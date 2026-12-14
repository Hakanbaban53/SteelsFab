using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SteelsCAM.Pipe;

internal sealed class PipeDevelopmentView : Control
{
    private PipeDevelopment drawing;
    private PointF pan;
    private double zoom = 1;
    private Point dragFrom;
    private GraphicsPath[] paths = Array.Empty<GraphicsPath>();

    internal PipeDevelopmentView()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        Dock = DockStyle.Fill;
        TabStop = true;
        Name = "DevelopmentView";
        AccessibleName = PipeEditorText.PipeText("2DDevelopment");
    }

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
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
        pan = PointF.Empty;
        zoom = 1;
        Invalidate();
    }

    internal PointF Project(double x, double y)
    {
        return Project(x, y, DrawingScale());
    }

    private double DrawingScale()
    {
        double padding = Math.Min(32 * DeviceDpi / 96.0, Math.Min(Width, Height) * 0.2);
        double scaleX = drawing.Width > 0 ? Math.Max(1, Width - padding * 2) / drawing.Width : double.PositiveInfinity;
        double scaleY = drawing.Height > 0 ? Math.Max(1, Height - padding * 2) / drawing.Height : double.PositiveInfinity;
        return Math.Min(scaleX, scaleY) * zoom;
    }

    private PointF Project(double x, double y, double scale)
    {
        return new PointF((float)(Width * 0.5 + pan.X + (x - drawing.MinX - drawing.Width * 0.5) * scale),
            (float)(Height * 0.5 + pan.Y - (y - drawing.MinY - drawing.Height * 0.5) * scale));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var graphics = e.Graphics;
        graphics.Clear(PipeAppearance.Canvas);
        if (drawing == null)
        {
            TextRenderer.DrawText(graphics, PipeEditorText.PipeText("SelectCalculateToPreviewTheDevelopment"), Font, ClientRectangle, PipeAppearance.Secondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        double scale = DrawingScale();
        using var grid = new Pen(Color.FromArgb(PipeAppearance.IsDark ? 102 : 120, PipeAppearance.Grid));
        int step = Math.Max(1, 24 * DeviceDpi / 96);
        for (int x = Width / 2 % step; x < Width; x += step)
            graphics.DrawLine(grid, x, 0, x, Height);
        for (int y = Height / 2 % step; y < Height; y += step)
            graphics.DrawLine(grid, 0, y, Width, y);
        grid.Color = PipeAppearance.Grid;
        grid.DashStyle = DashStyle.Dash;
        var origin = Project(0, 0, scale);
        if (origin.X >= 0 && origin.X <= Width)
            graphics.DrawLine(grid, origin.X, 0, origin.X, Height);
        if (origin.Y >= 0 && origin.Y <= Height)
            graphics.DrawLine(grid, 0, origin.Y, Width, origin.Y);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var state = graphics.Save();
        graphics.TranslateTransform(Width * 0.5f + pan.X, Height * 0.5f + pan.Y);
        graphics.ScaleTransform((float)scale, (float)scale);
        using var stroke = new Pen(PipeAppearance.Outline, (float)(Math.Max(1.3, DeviceDpi / 80.0) / scale));
        for (int color = 0; color < paths.Length; color++)
        {
            if (paths[color] is not { } path)
                continue;
            stroke.Color = color switch
            {
                1 => PipeAppearance.Secondary,
                2 => PipeAppearance.Blue,
                3 => PipeAppearance.Green,
                4 => PipeAppearance.Yellow,
                _ => PipeAppearance.Outline
            };
            stroke.DashStyle = color == 1 ? DashStyle.Dash : DashStyle.Solid;
            graphics.DrawPath(stroke, path);
        }
        graphics.Restore(state);
    }

    private void CachePaths()
    {
        foreach (var path in paths)
            path?.Dispose();
        paths = drawing == null ? Array.Empty<GraphicsPath>() : new GraphicsPath[5];
        if (drawing == null)
            return;

        double centerX = drawing.MinX + drawing.Width * 0.5;
        double centerY = drawing.MinY + drawing.Height * 0.5;
        foreach (var line in drawing.Lines)
        {
            int color = line.GetRenk is >= 1 and <= 4 ? line.GetRenk : 0;
            var path = paths[color] ??= new GraphicsPath();
            path.StartFigure();
            path.AddLine((float)(line.GetStartPointX - centerX), (float)(centerY - line.GetStartPointY),
                (float)(line.GetEndPointX - centerX), (float)(centerY - line.GetEndPointY));
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            foreach (var path in paths)
                path?.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        // WinForms routes wheel input to the focused control. Avoid taking focus from a parameter field.
        if (FindForm()?.ActiveControl is not TextBoxBase)
            Focus();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (drawing == null || e.Button is not (MouseButtons.Left or MouseButtons.Middle) || e.Clicks > 1)
            return;
        dragFrom = e.Location;
        Capture = true;
        Cursor = Cursors.SizeAll;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!Capture)
            return;
        pan = new PointF(pan.X + e.X - dragFrom.X, pan.Y + e.Y - dragFrom.Y);
        dragFrom = e.Location;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        Capture = false;
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        Cursor = Cursors.Default;
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        if (e.Button == MouseButtons.Left)
            Fit();
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        if (drawing != null)
            ZoomAt(e.Location, Math.Pow(1.18, e.Delta / 120.0));
    }

    internal void ZoomAt(Point point, double factor)
    {
        if (drawing == null)
            return;
        double nextZoom = Math.Max(0.1, Math.Min(80, zoom * factor));
        double ratio = nextZoom / zoom;
        double dx = point.X - Width * 0.5;
        double dy = point.Y - Height * 0.5;
        pan = new PointF((float)(dx - (dx - pan.X) * ratio), (float)(dy - (dy - pan.Y) * ratio));
        zoom = nextZoom;
        Invalidate();
    }

    internal void ZoomBy(double factor) => ZoomAt(new Point(Width / 2, Height / 2), factor);

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Home: Fit(); return true;
            case Keys.Left: Shift(18, 0); return true;
            case Keys.Right: Shift(-18, 0); return true;
            case Keys.Up: Shift(0, 18); return true;
            case Keys.Down: Shift(0, -18); return true;
            case Keys.Add:
            case Keys.Oemplus: ZoomAt(new Point(Width / 2, Height / 2), 1.18); return true;
            case Keys.Subtract:
            case Keys.OemMinus: ZoomAt(new Point(Width / 2, Height / 2), 1 / 1.18); return true;
            default: return base.ProcessCmdKey(ref msg, keyData);
        }
    }
    private void Shift(float x, float y)
    {
        if (drawing == null)
            return;
        pan = new PointF(pan.X + x, pan.Y + y);
        Invalidate();
    }

}
