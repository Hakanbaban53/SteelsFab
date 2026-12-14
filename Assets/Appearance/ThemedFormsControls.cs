using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SteelsCAM.Appearance;

internal static class FormsControlStyle
{
    internal static ThemeColors Colors => new(WinFormsTheme.IsDark);

    internal static Color Color(uint rgb) => WinFormsTheme.FromRgb(rgb);

    internal static int Scale(Control control, int pixels) => (int)Math.Round(pixels * control.DeviceDpi / 96d);

    internal static GraphicsPath RoundedRectangle(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int diameter = Math.Min(2 * radius, Math.Min(bounds.Width, bounds.Height));
        if (diameter < 2)
        {
            path.AddRectangle(bounds);
            return path;
        }
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    // These controls have their own HWND inside WindowsFormsHost. Round that
    // window too, so native painting cannot leave a rectangle around the frame.
    internal static void ClipRoundedCorners(Control control, int radius)
    {
        void ResizeRegion(object sender, EventArgs args)
        {
            if (control.ClientSize.Width == 0 || control.ClientSize.Height == 0)
            {
                control.Region = null;
                return;
            }
            using var path = RoundedRectangle(control.ClientRectangle, Scale(control, radius));
            control.Region = new Region(path);
        }

        control.ClientSizeChanged += ResizeRegion;
        control.DpiChangedAfterParent += ResizeRegion;
        ResizeRegion(control, EventArgs.Empty);
    }

    internal static void PaintBackground(Control control, Graphics graphics)
    {
        using var back = new SolidBrush(control.Parent?.BackColor ?? Color(Colors.Surface));
        graphics.FillRectangle(back, control.ClientRectangle);
    }

    internal static void PaintFrame(Control control, Graphics graphics, uint background, uint border, int radius = 6)
    {
        PaintBackground(control, graphics);
        if (control.Width < 3 || control.Height < 3)
            return;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = Rectangle.FromLTRB(0, 0, control.Width - 1, control.Height - 1);
        using var path = RoundedRectangle(bounds, Scale(control, radius));
        using var fill = new SolidBrush(Color(background));
        using var outline = new Pen(Color(border));
        graphics.FillPath(fill, path);
        graphics.DrawPath(outline, path);
    }
}

internal sealed class ThemedFormsButton : Button
{
    private readonly int cornerRadius;
    private bool defaultButton;
    private bool hover;
    private bool pressed;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool Primary { get; set; }

    internal ThemedFormsButton(int cornerRadius = 6)
    {
        this.cornerRadius = cornerRadius;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw, true);
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        FormsControlStyle.ClipRoundedCorners(this, cornerRadius - 2);
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        if (Image != null)
            return base.GetPreferredSize(proposedSize);
        var text = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        return new Size(Math.Max(MinimumSize.Width, text.Width + Padding.Horizontal),
            Math.Max(MinimumSize.Height, text.Height + Padding.Vertical));
    }

    public override void NotifyDefault(bool value)
    {
        base.NotifyDefault(value);
        defaultButton = value;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { pressed = e.Button == MouseButtons.Left; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnMouseCaptureChanged(EventArgs e) { pressed = false; Invalidate(); base.OnMouseCaptureChanged(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space) { pressed = true; Invalidate(); }
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space) { pressed = false; Invalidate(); }
        base.OnKeyUp(e);
    }

    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        var colors = FormsControlStyle.Colors;
        uint background = Enabled && pressed ? colors.Selected : Enabled && hover ? colors.Hover : Primary ? colors.Selected : colors.Raised;
        uint border = Enabled && (Focused || defaultButton || Primary) ? colors.Accent : colors.Border;
        uint textColor = Enabled ? colors.Text : colors.Disabled;
        FormsControlStyle.PaintFrame(this, e.Graphics, background, border, cornerRadius);
        var bounds = Rectangle.Inflate(ClientRectangle, -Padding.Horizontal / 2, -Padding.Vertical / 2);
        if (Image != null)
        {
            int textHeight = TextRenderer.MeasureText(e.Graphics, Text, Font).Height;
            int height = Math.Max(1, bounds.Height - textHeight - 4);
            double factor = Math.Min(1, Math.Min((double)height / Image.Height, (double)Math.Max(1, bounds.Width) / Image.Width));
            var size = new Size((int)(Image.Width * factor), (int)(Image.Height * factor));
            int top = bounds.Top + Math.Max(0, (bounds.Height - size.Height - textHeight - 4) / 2);
            var imageBounds = new Rectangle((Width - size.Width) / 2, top, size.Width, size.Height);
            if (imageBounds.Width > 0 && imageBounds.Height > 0)
            {
                using var imageShape = FormsControlStyle.RoundedRectangle(imageBounds, FormsControlStyle.Scale(this, 6));
                var state = e.Graphics.Save();
                e.Graphics.SetClip(imageShape, CombineMode.Intersect);
                e.Graphics.DrawImage(Image, imageBounds);
                e.Graphics.Restore(state);
            }
            bounds = new Rectangle(bounds.Left, top + size.Height + 4, bounds.Width, textHeight);
        }
        TextRenderer.DrawText(e.Graphics, Text, Font, bounds, FormsControlStyle.Color(textColor),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}

internal sealed class ThemedFormsInput : Panel
{
    internal ThemedFormsInput(TextBox field)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        TabStop = false;
        TabIndex = field.TabIndex;
        Margin = field.Margin;
        Padding = new Padding(7, 5, 7, 5);
        Dock = field.Dock;
        Size = new Size(field.Width, 29);
        MinimumSize = new Size(0, 29);
        field.BorderStyle = BorderStyle.None;
        field.AutoSize = false;
        field.Dock = DockStyle.Fill;
        Controls.Add(field);
        field.GotFocus += (_, _) => Invalidate();
        field.LostFocus += (_, _) => Invalidate();
        MouseDown += (_, _) => field.Focus();
        FormsControlStyle.ClipRoundedCorners(this, 4);
    }

    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        var colors = FormsControlStyle.Colors;
        FormsControlStyle.PaintFrame(this, e.Graphics, Enabled ? colors.Input : colors.Raised,
            ContainsFocus ? colors.Accent : colors.Border);
    }
}

internal sealed class ThemedFormsNote(bool error) : Label
{
    protected override void OnPaint(PaintEventArgs e)
    {
        var colors = FormsControlStyle.Colors;
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, FormsControlStyle.Color(error ? colors.Danger : colors.Muted),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
    }
}

internal sealed class ThemedFormsCheckBox : CheckBox
{
    internal ThemedFormsCheckBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw, true);
        AutoSize = true;
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var text = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        return new Size(text.Width + FormsControlStyle.Scale(this, 24), Math.Max(text.Height, FormsControlStyle.Scale(this, 16)));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var colors = FormsControlStyle.Colors;
        FormsControlStyle.PaintBackground(this, e.Graphics);
        int side = FormsControlStyle.Scale(this, 14);
        var mark = new Rectangle(1, (Height - side) / 2, side, side);
        using var box = new SolidBrush(FormsControlStyle.Color(Checked ? colors.AccentFill : colors.Input));
        using var border = new Pen(FormsControlStyle.Color(Focused ? colors.Accent : colors.Border));
        using var shape = FormsControlStyle.RoundedRectangle(mark, FormsControlStyle.Scale(this, 3));
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.FillPath(box, shape);
        e.Graphics.DrawPath(border, shape);
        if (Checked)
        {
            using var check = new Pen(FormsControlStyle.Color(colors.OnAccent), 1.4f);
            e.Graphics.DrawLines(check, new[] { new Point(mark.Left + side / 4, mark.Top + side / 2),
                new Point(mark.Left + side / 2, mark.Top + side * 3 / 4), new Point(mark.Left + side * 4 / 5, mark.Top + side / 4) });
        }
        var text = Rectangle.FromLTRB(mark.Right + FormsControlStyle.Scale(this, 5), 0, Width, Height);
        TextRenderer.DrawText(e.Graphics, Text, Font, text, FormsControlStyle.Color(Enabled ? colors.Text : colors.Disabled),
            TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
    }
}

internal sealed class ThemedFormsComboBox : ComboBox
{
    private bool hover;

    internal ThemedFormsComboBox()
    {
        DropDownStyle = ComboBoxStyle.DropDownList;
        DrawMode = DrawMode.OwnerDrawFixed;
        IntegralHeight = true;
        ItemHeight = 24;
        FormsControlStyle.ClipRoundedCorners(this, 4);
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnDropDown(EventArgs e) { Invalidate(); base.OnDropDown(e); }
    protected override void OnDropDownClosed(EventArgs e) { Invalidate(); base.OnDropDownClosed(e); }
    protected override void OnSelectedIndexChanged(EventArgs e) { Invalidate(); base.OnSelectedIndexChanged(e); }

    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Bounds.IsEmpty || e.Index < 0 || e.Index >= Items.Count)
            return;
        var colors = FormsControlStyle.Colors;
        bool selected = (e.State & DrawItemState.Selected) != 0;
        using var fill = new SolidBrush(FormsControlStyle.Color(selected ? colors.Selected : colors.Surface));
        e.Graphics.FillRectangle(fill, e.Bounds);
        var row = Rectangle.Inflate(e.Bounds, -FormsControlStyle.Scale(this, 7), 0);
        TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, row, FormsControlStyle.Color(colors.Text),
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    protected override void WndProc(ref Message message)
    {
        const int Paint = 0x000F;
        const int Print = 0x0317;
        const int PrintClient = 0x0318;
        base.WndProc(ref message);
        // The list remains a native combo box, including its keyboard and accessibility behavior.
        if (!IsHandleCreated || message.Msg is not (Paint or Print or PrintClient))
            return;
        using var graphics = message.Msg != Paint && message.WParam != IntPtr.Zero
            ? Graphics.FromHdc(message.WParam) : Graphics.FromHwnd(Handle);
        var colors = FormsControlStyle.Colors;
        FormsControlStyle.PaintFrame(this, graphics, !Enabled ? colors.Raised : hover ? colors.Hover : colors.Input,
            Focused || DroppedDown ? colors.Accent : colors.Border);
        var text = new Rectangle(FormsControlStyle.Scale(this, 7), 1, Math.Max(0, Width - FormsControlStyle.Scale(this, 30)), Height - 2);
        TextRenderer.DrawText(graphics, GetItemText(SelectedItem), Font, text,
            FormsControlStyle.Color(Enabled ? colors.Text : colors.Disabled),
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        if (!Enabled)
            return;
        int x = Width - FormsControlStyle.Scale(this, 12);
        int y = Height / 2;
        int arrow = FormsControlStyle.Scale(this, 4);
        using var pen = new Pen(FormsControlStyle.Color(colors.Muted), 1.3f);
        graphics.DrawLines(pen, new[] { new Point(x - arrow, y - 2), new Point(x, y + 2), new Point(x + arrow, y - 2) });
    }
}
