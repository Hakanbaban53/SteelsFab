using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace SteelsCAM.Pipe;

internal sealed class PipePreviewControl : Control
{
    internal const float IsometricElevation = PipeCatalogArt.IsometricElevation;
    internal const float IsometricAzimuth = PipeCatalogArt.IsometricAzimuth;
    internal IReadOnlyList<PipePreviewPart> Model { get; private set; } = Array.Empty<PipePreviewPart>();
    private Vector3 center;
    private float radius = 1;
    private float pitch = IsometricElevation;
    private float yaw = IsometricAzimuth;
    private float zoom = 1;
    private Vector2 pan;
    private Point dragFrom;
    private MouseButtons dragButton;
    private bool wireframe;
    private bool showOrientation = true;
    private Bitmap frame;
    private PipeCatalogArt.Raster raster;
    internal int HighlightedPart { get; private set; } = -1;
    internal event Action OrbitChanged;
    internal event Action ViewChanged;

    internal float Elevation => pitch;
    internal float Azimuth => yaw;
    internal bool ShowOrientation => showOrientation;

    internal PipePreviewControl()
    {
        Name = "glControl1";
        AccessibleName = PipeEditorText.PipeText("3DAssemblyView");
        Size = new Size(360, 220);
        Margin = new Padding(0);
        Dock = DockStyle.Fill;
        TabStop = true;
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.UserPaint | ControlStyles.Selectable | ControlStyles.StandardDoubleClick | ControlStyles.StandardClick, true);
    }

    internal void SetModel(params PipePreviewPart[] model)
    {
        bool firstModel = Model.Count == 0;
        Model = model;
        (center, radius) = PipeTemplateModel.GetFrame(model);
        if (firstModel)
            Fit();
        else
            Invalidate();
    }

    internal void SetView(float elevation, float azimuth)
    {
        float nextPitch = (float)Math.IEEERemainder(elevation, 360);
        float nextYaw = (float)Math.IEEERemainder(azimuth, 360);
        if (pitch == nextPitch && yaw == nextYaw)
            return;
        pitch = nextPitch;
        yaw = nextYaw;
        ViewChanged?.Invoke();
        Invalidate();
    }

    internal void SetOrientation(bool value)
    {
        if (showOrientation == value)
            return;
        showOrientation = value;
        Invalidate();
    }

    internal void SetWireframe(bool value)
    {
        wireframe = value;
        Invalidate();
    }

    internal void Highlight(int part)
    {
        if (HighlightedPart == part)
            return;
        HighlightedPart = part;
        Invalidate();
    }

    internal void Fit()
    {
        zoom = 1;
        pan = Vector2.Zero;
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (ClientSize.Width == 0 || ClientSize.Height == 0)
            return;
        using var backdrop = new LinearGradientBrush(ClientRectangle, PipeAppearance.StudioGlow,
            PipeAppearance.Canvas, LinearGradientMode.Vertical);
        e.Graphics.FillRectangle(backdrop, ClientRectangle);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width > 0 && Height > 0 && Model.Count > 0)
        {
            if (frame?.Width != Width || frame.Height != Height)
            {
                frame?.Dispose();
                frame = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb);
                raster = new PipeCatalogArt.Raster(Width, Height);
            }

            var camera = PipeCatalogArt.Camera(pitch, yaw);
            var lines = new PipeCatalogArt.PreviewLines(PipeAppearance.Outline, PipeAppearance.Secondary,
                PipeAppearance.Guide, PipeAppearance.GuideReference, PipeAppearance.GuideOutline, DeviceDpi / 96f);
            var pixels = PipeCatalogArt.Draw(raster, Model, PipeAppearance.IsDark, camera, zoom, pan.X, pan.Y,
                HighlightedPart, wireframe, showOrientation, (center, radius), lines);
            var buffer = frame.LockBits(ClientRectangle, ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
            try
            {
                for (int y = 0; y < Height; y++)
                    Marshal.Copy(pixels, y * Width, buffer.Scan0 + y * buffer.Stride, Width);
            }
            finally
            {
                frame.UnlockBits(buffer);
            }
            e.Graphics.DrawImageUnscaled(frame, 0, 0);
            if (showOrientation)
                DrawOrientationAxes(e.Graphics, camera.Right, camera.Up);
        }
        base.OnPaint(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            frame?.Dispose();
            frame = null;
            raster = null;
        }
        base.Dispose(disposing);
    }

    private void DrawOrientationAxes(Graphics graphics, Vector3 right, Vector3 up)
    {
        float dpi = DeviceDpi / 96f;
        float x = 35 * dpi;
        float y = Height - 35 * dpi;
        float length = 22 * dpi;
        float diskRadius = length * 1.45f;
        var state = graphics.Save();
        try
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var surface = new SolidBrush(PipeAppearance.Surface);
            graphics.FillEllipse(surface, x - diskRadius, y - diskRadius, 2 * diskRadius, 2 * diskRadius);
            DrawAxis(Vector3.UnitX, PipeAppearance.Red, 'X');
            DrawAxis(Vector3.UnitY, PipeAppearance.Green, 'Y');
            DrawAxis(Vector3.UnitZ, PipeAppearance.Blue, 'Z');
        }
        finally
        {
            graphics.Restore(state);
        }

        void DrawAxis(Vector3 axis, Color color, char label)
        {
            var direction = new Vector2(Vector3.Dot(right, axis), Vector3.Dot(up, axis));
            if (direction.LengthSquared() < 0.012f)
                return;
            float tipX = x + direction.X * length;
            float tipY = y - direction.Y * length;
            var labelPosition = Vector2.Normalize(direction) * (7 * dpi);
            float tx = tipX + labelPosition.X;
            float ty = tipY - labelPosition.Y;
            if (Math.Abs(pitch) < 12 && label != 'Y')
                ty -= (label == 'X' ? -6 : 6) * dpi;
            float h = 2.5f * dpi;
            using var pen = new Pen(color, Math.Max(1.25f, dpi));
            graphics.DrawLine(pen, x, y, tipX, tipY);
            switch (label)
            {
                case 'X':
                    Stroke(-h, -h, h, h);
                    Stroke(-h, h, h, -h);
                    break;
                case 'Y':
                    Stroke(-h, h, 0, 0);
                    Stroke(h, h, 0, 0);
                    Stroke(0, 0, 0, -h);
                    break;
                default:
                    Stroke(-h, h, h, h);
                    Stroke(h, h, -h, -h);
                    Stroke(-h, -h, h, -h);
                    break;
            }

            void Stroke(float x0, float y0, float x1, float y1) =>
                graphics.DrawLine(pen, tx + x0, ty - y0, tx + x1, ty - y1);
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (FindForm()?.ActiveControl is not TextBoxBase)
            Focus();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        Focus();
        if (e.Button is not (MouseButtons.Left or MouseButtons.Middle or MouseButtons.Right) || e.Clicks > 1)
            return;
        dragFrom = e.Location;
        dragButton = e.Button;
        Capture = true;
        Cursor = IsOrbit ? Cursors.Hand : Cursors.SizeAll;
    }

    private bool IsOrbit => dragButton == MouseButtons.Left && (ModifierKeys & Keys.Shift) == 0;

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (dragButton == MouseButtons.None || !Capture)
            return;
        float dx = e.X - dragFrom.X;
        float dy = e.Y - dragFrom.Y;
        if (IsOrbit)
        {
            SetView(pitch + dy * 0.55f, yaw + dx * 0.55f);
            OrbitChanged?.Invoke();
        }
        else
        {
            pan += new Vector2(dx, dy);
        }
        dragFrom = e.Location;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (e.Button == dragButton)
            Capture = false;
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        dragButton = MouseButtons.None;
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
        ZoomAt(e.Location, (float)Math.Pow(1.18, e.Delta / 120.0));
    }

    private void ZoomAt(Point point, float factor)
    {
        float next = Math.Max(0.15f, Math.Min(30, zoom * factor));
        var cursor = new Vector2(point.X - Width * 0.5f, point.Y - Height * 0.5f);
        pan = cursor - (cursor - pan) * (next / zoom);
        zoom = next;
        Invalidate();
    }

    internal void ZoomBy(float factor) => ZoomAt(new Point(Width / 2, Height / 2), factor);

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Home: Fit(); return true;
            case Keys.Left: SetView(pitch, yaw - 10); break;
            case Keys.Right: SetView(pitch, yaw + 10); break;
            case Keys.Up: SetView(pitch - 10, yaw); break;
            case Keys.Down: SetView(pitch + 10, yaw); break;
            case Keys.Add:
            case Keys.Oemplus: ZoomAt(new Point(Width / 2, Height / 2), 1.18f); return true;
            case Keys.Subtract:
            case Keys.OemMinus: ZoomAt(new Point(Width / 2, Height / 2), 1 / 1.18f); return true;
            default: return base.ProcessCmdKey(ref msg, keyData);
        }
        OrbitChanged?.Invoke();
        Invalidate();
        return true;
    }
}
