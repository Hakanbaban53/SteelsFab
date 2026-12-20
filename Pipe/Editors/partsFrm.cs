using System;
using System.Linq;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using SteelsCAM.Appearance;
using static SteelsCAM.Pipe.PipeEditorText;

namespace SteelsCAM.Pipe;

public sealed partial class PipeTemplateCatalog : UserControl
{
    private readonly PipeCatalogCard[] cards;
    private PipeCatalogCard[] results = [];
    private int displayedColumns;

    internal event Action<PipeCatalogTemplate> OpenEditor;

    public PipeTemplateCatalog()
    {
        InitializeComponent();
        title.Text = PipeText("PipeTemplates");
        searchLabel.Text = PipeText("SearchTemplates");
        empty.Text = PipeText("NoTemplatesMatchYourSearch");
        AutomationProperties.SetName(PipeTemplateSearch, searchLabel.Text);
        AutomationProperties.SetName(PipeTemplateFilter, PipeText("TemplateCategory"));
        PipeTemplateFilter.ItemsSource = new[] { PipeText("AllTemplates"), PipeText("Bodies"), PipeText("Connections") };
        PipeTemplateFilter.SelectedIndex = 0;

        cards = PipeCatalogTemplate.All.Select(AddTile).ToArray();
        PipeTemplateSearch.TextChanged += (_, _) => FilterCards();
        PipeTemplateSearch.KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape && PipeTemplateSearch.Text?.Length > 0)
                PipeTemplateSearch.Clear();
            else if (e.Key == Key.Enter && results.Length == 1)
                OpenEditor?.Invoke(results[0].CatalogTemplate);
            else
                return;
            e.Handled = true;
        };
        PipeTemplateFilter.SelectionChanged += (_, _) => FilterCards();
        SizeChanged += (_, _) => ReflowHeader();
        scroller.SizeChanged += (_, _) => Reflow();
        Loaded += (_, _) => { ReflowHeader(); Reflow(); };
        ActualThemeVariantChanged += (_, _) => ApplyCatalogTheme(ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark);
        ApplyCatalogTheme(ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark);
        FilterCards();
    }

    private PipeCatalogCard AddTile(PipeCatalogTemplate template)
    {
        var card = new PipeCatalogCard(template);
        card.Click += (_, _) => OpenEditor?.Invoke(template);
        return card;
    }

    private void ReflowHeader()
    {
        bool stacked = Bounds.Width < 720;
        Grid.SetColumn(filters, stacked ? 0 : 1);
        Grid.SetRow(filters, stacked ? 1 : 0);
        Grid.SetColumnSpan(filters, stacked ? 2 : 1);
        filters.MinWidth = stacked ? 0 : 438;
    }

    private void FilterCards()
    {
        string query = (PipeTemplateSearch.Text ?? string.Empty).Trim();
        results = cards.Where(card => PipeCatalogTemplate.Matches(card.CatalogTemplate.Title, card.CatalogTemplate.IsConnection,
            query, PipeTemplateFilter.SelectedIndex)).ToArray();
        PipeTemplateCount.Text = $"{results.Length} / {cards.Length}";
        AutomationProperties.SetName(PipeTemplateCount, PipeTemplateCount.Text + " " + PipeText("Templates"));
        displayedColumns = 0;
        scroller.Offset = default;
        empty.IsVisible = results.Length == 0;
        Reflow();
    }

    private void Reflow()
    {
        double width = Math.Min(1440, scroller.Bounds.Width - 28);
        if (width <= 0)
            return;
        int columns = Math.Clamp((int)(width / 222), 1, 5);
        if (columns == displayedColumns)
            return;

        displayedColumns = columns;
        var grid = PipeTemplateGrid;
        grid.Children.Clear();
        grid.ColumnDefinitions.Clear();
        grid.RowDefinitions.Clear();
        for (int i = 0; i < columns; i++)
            grid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        int rows = (results.Length + columns - 1) / columns;
        for (int i = 0; i < rows; i++)
            grid.RowDefinitions.Add(new RowDefinition(columns == 1 ? 206 : 184, GridUnitType.Pixel));
        for (int i = 0; i < results.Length; i++)
        {
            Grid.SetColumn(results[i], i % columns);
            Grid.SetRow(results[i], i / columns);
            grid.Children.Add(results[i]);
        }
    }

    internal void ReleaseArtwork()
    {
        foreach (var card in cards)
            card.ReleaseArtwork();
    }

    private void ApplyCatalogTheme(bool dark)
    {
        var colors = new ThemeColors(dark);
        Resources["PipeCatalogCanvas"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Canvas));
        Resources["PipeCatalogSurface"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Surface));
        Resources["PipeCatalogInput"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Input));
        Resources["PipeCatalogBorder"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Border));
        Resources["PipeCatalogInk"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Text));
        Resources["PipeCatalogMuted"] = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Muted));
        foreach (var card in cards ?? [])
            card.InvalidateVisual();
    }
}

internal sealed class PipeCatalogCard : Button
{
    private WriteableBitmap light;
    private WriteableBitmap dark;

    internal PipeCatalogTemplate CatalogTemplate { get; }

    internal PipeCatalogCard(PipeCatalogTemplate template)
    {
        CatalogTemplate = template;
        Name = template.Name;
        AutomationProperties.SetAutomationId(this, template.Name);
        AutomationProperties.SetName(this, template.Title);
        Margin = new Thickness(6);
        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
        Cursor = new Cursor(StandardCursorType.Hand);
        ClipToBounds = true;
    }

    internal static Color ColorFromRgb(uint rgb) => Color.FromUInt32(0xff000000 | rgb);

    internal void ReleaseArtwork()
    {
        light?.Dispose();
        dark?.Dispose();
        light = dark = null;
    }
}
