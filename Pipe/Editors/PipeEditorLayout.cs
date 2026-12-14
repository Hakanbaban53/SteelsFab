using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SteelsCAM.Appearance;

namespace SteelsCAM.Pipe;

internal sealed class PipeDevelopmentPane : TableLayoutPanel
{
    private readonly ComboBox pieces;
    private readonly Button fit;
    private readonly Button export;
    private readonly Button zoomIn;
    private readonly Button zoomOut;
    private readonly Label status;
    private IReadOnlyList<PipeDevelopment> drawings = Array.Empty<PipeDevelopment>();
    private string detail;
    private string unavailablePart;
    private bool updatingPieces;
    private bool outdated;

    internal PipeDevelopmentPane(Action<PipeDevelopment> exportDrawing)
    {
        Dock = DockStyle.Fill;
        ColumnCount = 1;
        RowCount = 4;
        Margin = new Padding(0);
        Padding = new Padding(10);
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(PipeEditorLayout.Heading(PipeEditorText.PipeText("2DDevelopment")), 0, 0);

        var toolbar = PipeEditorLayout.Toolbar();
        pieces = new ThemedFormsComboBox
        {
            Name = "DevelopmentPart",
            AccessibleName = PipeEditorText.PipeText("DevelopmentPart"),
            Width = 158,
            DropDownWidth = 215,
            ItemHeight = 27,
            DisplayMember = nameof(PipeDevelopment.Name),
            Margin = new Padding(0, 3, 7, 3)
        };
        pieces.SelectedIndexChanged += (_, _) => SelectDrawing();
        View = new PipeDevelopmentView { Margin = new Padding(0) };
        fit = PipeEditorLayout.Button(PipeEditorText.PipeText("Fit"), (_, _) => View.Fit());
        zoomOut = PipeEditorLayout.ZoomButton(false, () => View.ZoomBy(1 / 1.18));
        zoomIn = PipeEditorLayout.ZoomButton(true, () => View.ZoomBy(1.18));
        export = PipeEditorLayout.Button(PipeEditorText.PipeText("ExportDXF"), (_, _) =>
        {
            if (!outdated && View.Drawing is { IsValid: true } drawing)
                exportDrawing(drawing);
        });
        export.Name = "ExportDevelopment";
        toolbar.Controls.AddRange(new Control[] { pieces, PipeEditorLayout.ZoomGroup(zoomOut, zoomIn, fit), export });
        Controls.Add(toolbar, 0, 1);

        Controls.Add(new PipeViewportFrame(View), 0, 2);
        status = PipeEditorLayout.Note(string.Empty, muted: true);
        Controls.Add(status, 0, 3);
        SetDrawings(Array.Empty<PipeDevelopment>());
    }

    internal PipeDevelopmentView View { get; }
    internal event Action<int> SelectedPartChanged;

    internal bool IsOutdated => outdated;

    internal void SelectPart(int key, string unavailableName = null)
    {
        for (int i = 0; i < pieces.Items.Count; i++)
        {
            if (((PipeDevelopment)pieces.Items[i]).ModelPartIndex == key)
            {
                unavailablePart = null;
                pieces.SelectedIndex = i;
                return;
            }
        }

        if (unavailableName != null)
        {
            unavailablePart = unavailableName;
            pieces.SelectedIndex = -1;
            SelectDrawing();
        }
    }

    internal void SetDrawings(IReadOnlyList<PipeDevelopment> next, string description = null)
    {
        int previous = View.Drawing?.ModelPartIndex ?? -1;
        drawings = next;
        detail = description;
        unavailablePart = null;
        updatingPieces = true;
        pieces.BeginUpdate();
        try
        {
            pieces.Items.Clear();
            pieces.Items.AddRange(next.ToArray());
            if (next.Count > 0)
                pieces.SelectedItem = next.FirstOrDefault(drawing => drawing.ModelPartIndex == previous) ?? next[0];
        }
        finally
        {
            pieces.EndUpdate();
            updatingPieces = false;
        }
        SetOutdated(false);
        SelectDrawing();
    }

    private void MarkOutdated()
    {
        export.Enabled = false;
        status.Text = PipeEditorText.PipeText("ParametersChangedSelectCalculateToUpdate");
    }

    private void SelectDrawing()
    {
        if (updatingPieces)
            return;

        View.Drawing = pieces.SelectedItem as PipeDevelopment;
        if (View.Drawing != null)
        {
            unavailablePart = null;
            SelectedPartChanged?.Invoke(View.Drawing.ModelPartIndex);
        }
        fit.Enabled = zoomIn.Enabled = zoomOut.Enabled = View.Drawing != null;
        pieces.Enabled = drawings.Count > 1 || (drawings.Count == 1 && View.Drawing == null);
        export.Enabled = View.Drawing != null && !outdated;
        if (outdated)
        {
            MarkOutdated();
            return;
        }
        status.Text = View.Drawing != null
            ? $"{PipeEditorText.Format(View.Drawing.Width)} × {PipeEditorText.Format(View.Drawing.Height)} mm{detail}"
            : unavailablePart == null ? string.Empty : $"{unavailablePart} · " +
                PipeEditorText.PipeText("NoDevelopmentForThisPart");
    }

    internal event Action<bool> DraftStateChanged;
    internal void SetOutdated(bool value)
    {
        if (outdated == value)
            return;
        outdated = value;
        if (value)
            MarkOutdated();
        DraftStateChanged?.Invoke(value);
    }
}

internal sealed class PipeModelPane : TableLayoutPanel
{
    private readonly FlowLayoutPanel legend;
    private readonly Label status;
    private readonly Label orientation;
    private readonly string instructions = PipeEditorText.PipeText("DragToOrbitShiftDragTo");

    internal PipeModelPane(PipePreviewControl preview)
    {
        Dock = DockStyle.Fill;
        ColumnCount = 1;
        RowCount = 5;
        Margin = new Padding(0);
        Padding = new Padding(10);
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(PipeEditorLayout.Heading(PipeEditorText.PipeText("3DAssembly")), 0, 0);
        var toolbar = PipeEditorLayout.Toolbar();
        var views = new ThemedFormsComboBox
        {
            Name = "AssemblyView",
            AccessibleName = PipeEditorText.PipeText("3DViewDirection"),
            Width = 116,
            ItemHeight = 27,
            DisplayMember = nameof(ViewPreset.Name),
            Margin = new Padding(0, 3, 7, 3)
        };
        views.Items.AddRange(new object[]
        {
            new ViewPreset(PipeEditorText.PipeText("FreeView"), 0, 0),
            new ViewPreset(PipeEditorText.PipeText("Isometric"), PipePreviewControl.IsometricElevation, PipePreviewControl.IsometricAzimuth),
            new ViewPreset(PipeEditorText.PipeText("Front"), 0, 0),
            new ViewPreset(PipeEditorText.PipeText("Rear"), 0, 180),
            new ViewPreset(PipeEditorText.PipeText("Top"), 90, 0),
            new ViewPreset(PipeEditorText.PipeText("Side"), 0, 90)
        });
        views.SelectedIndex = 1;
        views.SelectedIndexChanged += (_, _) =>
        {
            if (views.SelectedIndex > 0 && views.SelectedItem is ViewPreset preset)
                preview.SetView(preset.Elevation, preset.Azimuth);
        };
        preview.OrbitChanged += () => views.SelectedIndex = 0;
        toolbar.Controls.Add(views);
        toolbar.Controls.Add(PipeEditorLayout.ZoomGroup(
            PipeEditorLayout.ZoomButton(false, () => preview.ZoomBy(1 / 1.18f)),
            PipeEditorLayout.ZoomButton(true, () => preview.ZoomBy(1.18f)),
            PipeEditorLayout.Button(PipeEditorText.PipeText("Fit"), (_, _) => preview.Fit())));
        var wire = new ThemedFormsCheckBox { Text = PipeEditorText.PipeText("Wireframe"), Margin = new Padding(4, 11, 3, 5) };
        wire.CheckedChanged += (_, _) => preview.SetWireframe(wire.Checked);
        toolbar.Controls.Add(wire);

        var reference = PipeEditorLayout.Button(PipeEditorText.PipeText("OrientationGuides"), null);
        reference.Name = "ToggleAssemblyGuides";
        reference.Primary = preview.ShowOrientation;
        reference.AccessibleDescription = PipeEditorText.PipeText("ShowsTheDashedRotationReferenceOn");
        reference.Click += (_, _) =>
        {
            preview.SetOrientation(!preview.ShowOrientation);
            reference.Primary = preview.ShowOrientation;
            reference.Invalidate();
        };
        toolbar.Controls.Add(reference);
        Controls.Add(toolbar, 0, 1);
        legend = PipeEditorLayout.Toolbar();
        legend.Name = "AssemblyPartLegend";
        Controls.Add(new PipeViewportFrame(preview), 0, 2);
        Controls.Add(legend, 0, 3);
        var footer = PipeEditorLayout.Toolbar();
        status = PipeEditorLayout.Note(instructions, muted: true);
        status.Dock = DockStyle.None;
        status.Margin = new Padding(0, 5, 12, 0);
        orientation = PipeEditorLayout.Note(string.Empty, muted: true);
        orientation.Name = "AssemblyCameraAngles";
        orientation.Dock = DockStyle.None;
        orientation.Margin = new Padding(0, 5, 0, 0);
        preview.ViewChanged += UpdateOrientation;
        UpdateOrientation();
        footer.Controls.AddRange(new Control[] { status, orientation });
        Controls.Add(footer, 0, 4);

        void UpdateOrientation() => orientation.Text =
            $"{PipeEditorText.PipeText("Azimuth")} {preview.Azimuth:0}°  ·  {PipeEditorText.PipeText("Elevation")} {preview.Elevation:0}°";
    }

    internal void SetPartLegend(IEnumerable<(string Name, int Material)> parts)
    {
        legend.SuspendLayout();
        foreach (var marker in legend.Controls.Cast<Control>().ToArray())
            marker.Dispose();
        foreach (var (name, material) in parts)
            legend.Controls.Add(new PipePartLabel(name, material) { Margin = new Padding(0, 5, 8, 0) });
        legend.ResumeLayout();
    }

    internal void SetOutdated(bool value) => status.Text = value
        ? PipeEditorText.PipeText("ShowingTheLastCalculatedAssembly")
        : instructions;

    private sealed class ViewPreset(string name, float elevation, float azimuth)
    {
        public string Name { get; } = name;
        internal float Elevation { get; } = elevation;
        internal float Azimuth { get; } = azimuth;
    }
}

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

internal sealed class PipeViewportFrame : Panel
{
    private const int CornerRadius = 8;
    private const int ViewInset = 3;

    internal PipeViewportFrame(Control view)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
        Dock = DockStyle.Fill;
        Margin = new Padding(0, 5, 0, 0);
        Padding = new Padding(ViewInset);
        view.Dock = DockStyle.Fill;
        Controls.Add(view);
        FormsControlStyle.ClipRoundedCorners(this, CornerRadius - 2);
        FormsControlStyle.ClipRoundedCorners(view, CornerRadius - ViewInset);
    }

    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        var colors = FormsControlStyle.Colors;
        FormsControlStyle.PaintFrame(this, e.Graphics, colors.Canvas, colors.Border, CornerRadius);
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

    internal static FlowLayoutPanel ZoomGroup(params Control[] buttons)
    {
        var group = Toolbar();
        group.Dock = DockStyle.None;
        group.WrapContents = false;
        group.Controls.AddRange(buttons);
        return group;
    }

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

    internal static Button ZoomButton(bool increase, Action zoom)
    {
        var button = Button(increase ? "+" : "−", (_, _) => zoom());
        button.Padding = new Padding(0);
        button.MinimumSize = new Size(ActionHeight, ActionHeight);
        button.AccessibleName = increase ? PipeEditorText.PipeText("ZoomIn") : PipeEditorText.PipeText("ZoomOut");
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
