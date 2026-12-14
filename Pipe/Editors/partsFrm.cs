using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Linq;
using System.Windows.Forms;
using SteelsCAM.Appearance;
using static SteelsCAM.Pipe.PipeEditorText;

namespace SteelsCAM.Pipe;

internal sealed class partsFrm : Form
{
    private readonly TableLayoutPanel catalog;
    private readonly TableLayoutPanel header;
    private readonly TableLayoutPanel filters;
    private readonly Panel scroller;
    private readonly Panel catalogContent;
    private readonly Label empty;
    private readonly Label count;
    private readonly TextBox search;
    private readonly ComboBox filter;
    private readonly List<PipeCatalogCard> cards = new();
    private readonly Action<Form, string, Action> openEditor;
    private PipeCatalogCard[] results;
    private int displayedColumns;
    private int displayedDpi;

    internal partsFrm(Action<Form, string, Action> openEditor)
    {
        this.openEditor = openEditor;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1040, 610);
        Font = SystemFonts.MessageBoxFont;

        header = new TableLayoutPanel
        {
            Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, RowCount = 2, Padding = new Padding(16, 12, 16, 8)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        var title = PipeEditorLayout.Heading(PipeText("PipeTemplates"), 19);
        title.Anchor = AnchorStyles.Left;
        header.Controls.Add(title, 0, 0);

        filters = new TableLayoutPanel { AutoSize = true, ColumnCount = 3, RowCount = 2, Margin = new Padding(0) };
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        search = new TextBox
        {
            Name = "PipeTemplateSearch", AccessibleName = PipeText("SearchTemplates"),
            Dock = DockStyle.Fill, Margin = new Padding(0, 4, 8, 0)
        };
        filters.Controls.Add(PipeEditorLayout.Note(search.AccessibleName, muted: true), 0, 0);
        filters.Controls.Add(PipeEditorLayout.InputFrame(search), 0, 1);
        filter = new ThemedFormsComboBox
        {
            Name = "PipeTemplateFilter", AccessibleName = PipeText("TemplateCategory"),
            Width = 128, Margin = new Padding(0, 4, 0, 0)
        };
        filter.Items.AddRange(new object[] { PipeText("AllTemplates"), PipeText("Bodies"), PipeText("Connections") });
        filter.SelectedIndex = 0;
        filters.Controls.Add(filter, 1, 1);
        count = PipeEditorLayout.Note(string.Empty, muted: true);
        count.Name = "PipeTemplateCount";
        count.Anchor = AnchorStyles.Right;
        count.Dock = DockStyle.None;
        count.Margin = new Padding(10, 4, 0, 0);
        filters.Controls.Add(count, 2, 1);
        header.Controls.Add(filters, 1, 0);
        Resize += (_, _) => ReflowHeader();
        DpiChangedAfterParent += (_, _) => ReflowHeader();

        scroller = new Panel { Dock = DockStyle.Fill, AutoScroll = true, TabIndex = 1 };
        catalogContent = new Panel { Dock = DockStyle.Top, Margin = new Padding(0) };
        catalog = new TableLayoutPanel { Name = "PipeTemplateGrid", GrowStyle = TableLayoutPanelGrowStyle.FixedSize };
        empty = PipeEditorLayout.Note(PipeText("NoTemplatesMatchYourSearch"), muted: true);
        empty.Dock = DockStyle.None;
        catalogContent.Controls.Add(catalog);
        catalogContent.Controls.Add(empty);
        scroller.Controls.Add(catalogContent);
        Controls.Add(scroller);
        Controls.Add(header);

        foreach (var template in PipeCatalogTemplate.All)
        {
            if (template.ConnectionTemplate is { } connection)
            {
                AddTile(template, () => connection switch
                {
                    PipeConnection.Template.Axial => new differentpipecs(),
                    PipeConnection.Template.Radial => new vesselpipe(),
                    PipeConnection.Template.Expert => new expertduz(),
                    _ => new planepipe()
                });
            }
            else
            {
                AddTile(template, () => new cizimFrm(), editor => ((cizimFrm)editor).setSecim(template.Drawing));
            }
        }

        search.TextChanged += (_, _) => FilterCards();
        search.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape && search.TextLength > 0)
                search.Clear();
            else if (e.KeyCode == Keys.Enter && results.Length == 1)
                results[0].PerformClick();
            else
                return;
            e.SuppressKeyPress = true;
        };
        filter.SelectedIndexChanged += (_, _) => FilterCards();
        scroller.ClientSizeChanged += (_, _) => Reflow();
        DpiChangedAfterParent += (_, _) => Reflow();
        ReflowHeader();
        FilterCards();
    }

    private void ReflowHeader()
    {
        if (filters == null)
            return;

        bool stacked = Width < FormsControlStyle.Scale(this, 720);
        header.SuspendLayout();
        filters.Dock = stacked ? DockStyle.Fill : DockStyle.Right;
        filters.MinimumSize = new Size(stacked ? 0 : FormsControlStyle.Scale(this, 438), 0);
        header.SetCellPosition(filters, new TableLayoutPanelCellPosition(stacked ? 0 : 1, stacked ? 1 : 0));
        header.SetColumnSpan(filters, stacked ? 2 : 1);
        header.ResumeLayout();
    }

    private void FilterCards()
    {
        string query = search.Text.Trim();
        results = cards.Where(card => PipeCatalogTemplate.Matches(card.Text, card.Connection, query, filter.SelectedIndex)).ToArray();
        count.Text = $"{results.Length} / {cards.Count}";
        count.AccessibleName = $"{results.Length} / {cards.Count} " + PipeText("Templates");
        catalog.SuspendLayout();
        catalog.Controls.Clear();
        displayedColumns = 0;
        scroller.AutoScrollPosition = Point.Empty;
        empty.Visible = results.Length == 0;
        Reflow();
        catalog.ResumeLayout();
    }

    private void Reflow()
    {
        if (results == null || scroller.ClientSize.Width <= 0)
            return;

        int gutter = FormsControlStyle.Scale(this, 14);
        int available = Math.Max(1, scroller.ClientSize.Width - 2 * gutter -
            (scroller.VerticalScroll.Visible ? 0 : SystemInformation.VerticalScrollBarWidth));
        int width = Math.Min(available, FormsControlStyle.Scale(this, 1440));
        int columns = Math.Max(1, Math.Min(5, width / FormsControlStyle.Scale(this, 222)));
        int rows = (results.Length + columns - 1) / columns;
        int rowHeight = FormsControlStyle.Scale(this, columns == 1 ? 206 : 184);
        if (columns != displayedColumns || DeviceDpi != displayedDpi)
        {
            displayedColumns = columns;
            displayedDpi = DeviceDpi;
            catalog.SuspendLayout();
            catalog.ColumnCount = columns;
            catalog.RowCount = rows;
            catalog.ColumnStyles.Clear();
            catalog.RowStyles.Clear();
            for (int column = 0; column < columns; column++)
                catalog.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
            for (int row = 0; row < rows; row++)
                catalog.RowStyles.Add(new RowStyle(SizeType.Absolute, rowHeight));
            for (int i = 0; i < results.Length; i++)
            {
                var position = new TableLayoutPanelCellPosition(i % columns, i / columns);
                if (results[i].Parent == catalog)
                    catalog.SetCellPosition(results[i], position);
                else
                    catalog.Controls.Add(results[i], position.Column, position.Row);
            }
            catalog.ResumeLayout();
        }
        int left = gutter + (available - width) / 2;
        catalog.Bounds = new Rectangle(left, gutter, width, rows * rowHeight);
        empty.Location = new Point(left + gutter, 2 * gutter);
        catalogContent.Height = rows == 0 ? 4 * gutter : rows * rowHeight + 2 * gutter;
    }

    internal void ApplyCatalogTheme()
    {
        scroller.BackColor = catalogContent.BackColor = catalog.BackColor = empty.BackColor = PipeAppearance.Canvas;
        foreach (var card in cards)
        {
            if (card.Parent == null)
                WinFormsTheme.Apply(card, PipeAppearance.IsDark);
            card.Invalidate();
        }
    }

    private void AddTile(PipeCatalogTemplate template, Func<Form> createEditor, Action<Form> initialize = null)
    {
        string title = template.Title;
        var card = new PipeCatalogCard(template.IsConnection, template.BuildModel)
        {
            Name = template.Name, AccessibleName = title, Text = title, TabIndex = cards.Count
        };
        cards.Add(card);
        card.Click += (_, _) =>
        {
            Form editor = createEditor();
            openEditor(editor, title, () => initialize?.Invoke(editor));
        };
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            foreach (var card in cards.Where(card => card.Parent == null))
                card.Dispose();
        base.Dispose(disposing);
    }
}

internal sealed class PipeCatalogCard : Button
{
    private PipePreviewPart[] previewModel;
    private Bitmap light;
    private Bitmap dark;
    private bool hover;

    internal PipeCatalogCard(bool connection, Func<PipePreviewPart[]> model)
    {
        Connection = connection;
        CreateModel = model;
        Dock = DockStyle.Fill;
        Margin = new Padding(6);
        Cursor = Cursors.Hand;
        UseMnemonic = false;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw, true);
        FormsControlStyle.ClipRoundedCorners(this, 9);
    }

    internal bool Connection { get; }
    internal Func<PipePreviewPart[]> CreateModel { get; }

    internal Bitmap GetArtwork(bool darkTheme)
    {
        previewModel ??= CreateModel();
        return darkTheme
            ? dark ??= RenderArtwork(previewModel, true)
            : light ??= RenderArtwork(previewModel, false);
    }

    private static Bitmap RenderArtwork(PipePreviewPart[] model, bool darkTheme)
    {
        var pixels = PipeCatalogArt.Render(model, darkTheme);
        var image = new Bitmap(PipeCatalogArt.Width, PipeCatalogArt.Height, PixelFormat.Format32bppArgb);
        var data = image.LockBits(new Rectangle(Point.Empty, image.Size), ImageLockMode.WriteOnly, image.PixelFormat);
        try
        {
            for (int y = 0; y < image.Height; y++)
                Marshal.Copy(pixels, y * image.Width, IntPtr.Add(data.Scan0, y * data.Stride), image.Width);
        }
        finally
        {
            image.UnlockBits(data);
        }
        return image;
    }

    protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        var graphics = e.Graphics;
        var colors = FormsControlStyle.Colors;
        FormsControlStyle.PaintFrame(this, graphics, hover ? colors.Hover : colors.Surface,
            Focused || hover ? colors.Accent : colors.Border, 11);
        int inset = FormsControlStyle.Scale(this, 7);
        int footer = FormsControlStyle.Scale(this, 39);
        var studio = Rectangle.FromLTRB(inset, inset, Width - inset, Height - footer);
        if (studio.Width < 2 || studio.Height < 2)
            return;
        using var shape = FormsControlStyle.RoundedRectangle(studio, FormsControlStyle.Scale(this, 7));
        using var gradient = new LinearGradientBrush(studio, PipeAppearance.StudioGlow, PipeAppearance.Canvas, 75f);
        graphics.FillPath(gradient, shape);
        var state = graphics.Save();
        graphics.SetClip(shape);
        using (var grid = new Pen(Color.FromArgb(PipeAppearance.IsDark ? 88 : 126, PipeAppearance.Grid)))
        {
            int step = FormsControlStyle.Scale(this, 20);
            for (int x = studio.Left + studio.Width / 2 % step; x < studio.Right; x += step)
                graphics.DrawLine(grid, x, studio.Top, x, studio.Bottom);
            for (int y = studio.Top + studio.Height / 2 % step; y < studio.Bottom; y += step)
                graphics.DrawLine(grid, studio.Left, y, studio.Right, y);
        }
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        var art = GetArtwork(PipeAppearance.IsDark);
        float ratio = Math.Min((float)studio.Width / art.Width, (float)studio.Height / art.Height);
        var image = new RectangleF(0, 0, art.Width * ratio, art.Height * ratio);
        image.Offset(studio.X + (studio.Width - image.Width) / 2, studio.Y + (studio.Height - image.Height) / 2);
        graphics.DrawImage(art, image);
        graphics.Restore(state);
        int left = 2 * inset;
        int arrow = FormsControlStyle.Scale(this, 16);
        var label = Rectangle.FromLTRB(left, studio.Bottom, Width - left - arrow, Height);
        TextRenderer.DrawText(graphics, Text, Font, label, PipeAppearance.Outline, TextFormatFlags.VerticalCenter
            | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        var arrowBounds = new Rectangle(label.Right, studio.Bottom, arrow, footer);
        TextRenderer.DrawText(graphics, "›", Font, arrowBounds, PipeAppearance.Blue,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            light?.Dispose();
            dark?.Dispose();
        }
        base.Dispose(disposing);
    }
}
