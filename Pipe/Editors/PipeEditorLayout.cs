using System;
using System.Drawing;
using System.Windows.Forms;
using SteelsCAM.Appearance;

namespace SteelsCAM.Pipe;

internal sealed class PipePartLabel : Label
{
    internal PipePartLabel(string name, int material)
    {
        Text = AccessibleName = name;
        Material = material;
        AutoSize = true;
        Padding = new Padding(10, 0, 0, 0);
        SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
    }

    internal int Material { get; }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool WrapText { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        int width = FormsControlStyle.Scale(this, 4);
        int height = Math.Min(Font.Height, Height);
        using var swatch = new SolidBrush(PipeAppearance.Metal(Material, PipeAppearance.IsDark));
        e.Graphics.FillRectangle(swatch, 0, (Height - height) / 2, width, height);
        var bounds = Rectangle.FromLTRB(Padding.Left, 0, Width, Height);
        var format = WrapText ? TextFormatFlags.WordBreak :
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
        TextRenderer.DrawText(e.Graphics, Text, Font, bounds, PipeAppearance.Outline, format | TextFormatFlags.NoPrefix);
    }
}

internal static class PipeEditorLayout
{
    private const int ActionHeight = 32;

    internal static void Mount(Form form, Control parameters, PipeModelPane model, PipeDevelopmentPane development)
    {
        form.AutoScaleDimensions = new SizeF(96, 96);
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.Font = SystemFonts.MessageBoxFont;
        form.AutoScroll = false;
        development.DraftStateChanged += model.SetOutdated;
        form.Controls.Add(new PipeEditorPanels(parameters, model, development) { Dock = DockStyle.Fill });
    }

    internal static FlowLayoutPanel Toolbar() => new()
    {
        Dock = DockStyle.Fill, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
        WrapContents = true, Margin = new Padding(0)
    };

    internal static Control SectionHeader(string title, Action showDiagram = null)
    {
        var heading = Heading(title);
        if (showDiagram == null)
            return heading;

        var header = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 0, 0, 5) };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        heading.Anchor = AnchorStyles.Left;
        heading.Margin = new Padding(0, 0, 6, 0);
        string caption = PipeEditorText.PipeText("DimensionDiagram");
        var button = Button(PipeEditorText.PipeText("Diagram"), (_, _) => showDiagram());
        button.AccessibleName = caption;
        button.Margin = new Padding(0);
        button.Anchor = AnchorStyles.Right;
        header.Controls.Add(heading, 0, 0);
        header.Controls.Add(button, 1, 0);
        return header;
    }

    internal static Label Heading(string title, float size = 11)
    {
        var label = new Label { Text = title, AutoSize = true, Margin = new Padding(0, 2, 0, 7) };
        var font = new Font(SystemFonts.MessageBoxFont.FontFamily, size, FontStyle.Bold);
        label.Font = font;
        label.Disposed += (_, _) => font.Dispose();
        return label;
    }

    internal static Label Note(string text, bool muted = false, bool error = false)
    {
        var label = muted || error ? new ThemedFormsNote(error) : new Label();
        label.Text = text;
        label.AutoSize = true;
        label.Dock = DockStyle.Fill;
        label.Margin = new Padding(0, 7, 0, 0);
        if (error)
        {
            label.Visible = text.Length > 0;
            label.TextChanged += (_, _) => label.Visible = label.Text.Length > 0;
        }
        return label;
    }

    internal static Control InputFrame(TextBox field) => new ThemedFormsInput(field);

    internal static ThemedFormsButton Button(string text, EventHandler click, bool primary = false)
    {
        var button = new ThemedFormsButton
        {
            Text = text, Primary = primary, AutoSize = true, MinimumSize = new Size(0, ActionHeight), Padding = new Padding(10, 2, 10, 2),
            Margin = new Padding(0, 3, 4, 3), Cursor = Cursors.Hand, UseMnemonic = false
        };
        button.Click += click;
        return button;
    }

    internal static void ShowDiagram(Form owner, params Image[] diagrams)
    {
        int width = Math.Max(310, Math.Min(660, owner.Width));
        int height = Math.Max(260, Math.Min(500, owner.Height));
        using var dialog = new Form
        {
            Text = PipeEditorText.PipeText("DimensionDiagram"), ClientSize = new Size(width, height),
            MinimumSize = new Size(300, 245), FormBorderStyle = FormBorderStyle.SizableToolWindow,
            StartPosition = FormStartPosition.CenterParent, ShowInTaskbar = false, KeyPreview = true
        };
        dialog.KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) dialog.Close(); };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        for (int i = 0; i < diagrams.Length; i++)
        {
            layout.Controls.Add(new PictureBox
            {
                Image = diagrams[i], SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Fill,
                AccessibleName = $"{dialog.Text} {i + 1}", Margin = new Padding(4)
            });
        }
        dialog.ClientSizeChanged += (_, _) => ArrangeDiagrams();
        dialog.Controls.Add(layout);
        ArrangeDiagrams();
        WinFormsTheme.Apply(dialog, PipeAppearance.IsDark);
        dialog.ShowDialog(owner);

        void ArrangeDiagrams()
        {
            bool stacked = dialog.ClientSize.Width < FormsControlStyle.Scale(dialog, 500);
            int columns = stacked ? 1 : diagrams.Length;
            if (columns == layout.ColumnCount && layout.RowCount != 0)
                return;
            layout.SuspendLayout();
            layout.ColumnCount = columns;
            layout.RowCount = (diagrams.Length + columns - 1) / columns;
            layout.ColumnStyles.Clear();
            layout.RowStyles.Clear();
            for (int column = 0; column < columns; column++)
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
            for (int row = 0; row < layout.RowCount; row++)
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / layout.RowCount));
            for (int i = 0; i < diagrams.Length; i++)
                layout.SetCellPosition(layout.Controls[i], new TableLayoutPanelCellPosition(i % columns, i / columns));
            layout.ResumeLayout();
        }
    }
}
