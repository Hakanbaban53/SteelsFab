using System;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using SteelsCAM.Appearance;
using static SteelsCAM.Pipe.PipeEditorText;

namespace SteelsCAM.Pipe;

internal sealed class PipeEditorPanels : Grid
{
    private const int TabletWidth = 730;
    private const int DesktopWidth = 1240;
    private readonly ScrollViewer dimensions;
    private readonly PipeModelPane model;
    private readonly PipeDevelopmentPane development;
    private readonly Grid previews;
    private readonly WrapPanel navigation;
    private readonly ToggleButton dimensionsButton;
    private readonly ToggleButton modelButton;
    private readonly ToggleButton developmentButton;
    private bool showDimensions = true;
    private bool showModel = true;

    internal PipeEditorPanels(Control parameters, PipeModelPane model, PipeDevelopmentPane development)
    {
        this.model = model;
        this.development = development;
        Name = "PipeEditorPanels";
        ColumnDefinitions = new ColumnDefinitions("0,*");
        RowDefinitions = new RowDefinitions("Auto,*");
        dimensions = new ScrollViewer { Name = "PipeDimensions", HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            Content = parameters, Padding = new Thickness(0, 0, 0, 3), TabIndex = 1 };
        navigation = new WrapPanel { Name = "PipeViewSelector", MinHeight = 44 };
        dimensionsButton = ModeButton("ShowPipeDimensions", PipeText("Dimensions"), () => showDimensions = true);
        modelButton = ModeButton("ShowPipeAssembly", PipeText("3DAssembly"), () => { showDimensions = false; showModel = true; });
        developmentButton = ModeButton("ShowPipeDevelopment", PipeText("2DPattern"), () => { showDimensions = false; showModel = false; });
        navigation.Children.Add(dimensionsButton);
        navigation.Children.Add(modelButton);
        navigation.Children.Add(developmentButton);

        previews = new Grid { ColumnDefinitions = new ColumnDefinitions("*,*") };
        AutomationProperties.SetAutomationId(model, "PipeModelHost");
        AutomationProperties.SetAutomationId(development, "PipeDevelopmentHost");
        PipeEditorLayout.Add(previews, model, 0, 0);
        PipeEditorLayout.Add(previews, development, 1, 0);
        PipeEditorLayout.Add(this, navigation, 1, 0);
        PipeEditorLayout.Add(this, dimensions, 0, 1);
        PipeEditorLayout.Add(this, previews, 1, 1);

        SizeChanged += (_, args) => { if (args.WidthChanged) Reflow(); };
        ActualThemeVariantChanged += (_, _) => ApplyPalette();
        development.DraftStateChanged += model.SetOutdated;
        ApplyPalette();
        Reflow();
    }

    private ToggleButton ModeButton(string name, string title, Action select)
    {
        var button = new ToggleButton { Name = name, Content = title, MinHeight = 32, Padding = new Thickness(8, 3),
            Margin = new Thickness(0, 3, 4, 3), CornerRadius = new CornerRadius(6) };
        AutomationProperties.SetAutomationId(button, name);
        button.Click += (_, _) =>
        {
            select();
            Reflow();
        };
        return button;
    }

    internal bool IsOutdated => development.IsOutdated;

    internal event Action<bool> DraftStateChanged
    {
        add => development.DraftStateChanged += value;
        remove => development.DraftStateChanged -= value;
    }

    private void ApplyPalette()
    {
        var colors = new ThemeColors(ActualThemeVariant == ThemeVariant.Dark);
        Background = new SolidColorBrush(PipeCatalogCard.ColorFromRgb(colors.Canvas));
    }

    private void Reflow()
    {
        double width = Bounds.Width + Margin.Left + Margin.Right;
        bool narrow = width < TabletWidth;
        bool wide = width >= DesktopWidth;
        int gutter = narrow ? 8 : 12;
        double sidebarWidth = narrow ? 0 : Math.Clamp((width - 2 * gutter) * 0.28, 310, 368);

        Margin = new Thickness(gutter);
        ColumnDefinitions[0].Width = new GridLength(narrow ? 0 : sidebarWidth + gutter);
        Grid.SetColumn(dimensions, narrow ? 1 : 0);
        Grid.SetRow(dimensions, narrow ? 1 : 0);
        Grid.SetRowSpan(dimensions, narrow ? 1 : 2);
        dimensions.Margin = narrow ? default : new Thickness(0, 0, gutter, 0);
        navigation.IsVisible = !wide;
        dimensionsButton.IsVisible = narrow;
        dimensions.IsVisible = !narrow || showDimensions;
        model.IsVisible = wide || ((!narrow || !showDimensions) && showModel);
        development.IsVisible = wide || ((!narrow || !showDimensions) && !showModel);
        Grid.SetColumn(development, wide ? 1 : 0);
        Grid.SetColumnSpan(model, wide ? 1 : 2);
        Grid.SetColumnSpan(development, wide ? 1 : 2);
        model.Margin = wide ? new Thickness(0, 0, gutter / 2.0, 0) : default;
        development.Margin = wide ? new Thickness(gutter / 2.0, 0, 0, 0) : default;
        dimensionsButton.IsChecked = narrow && showDimensions;
        modelButton.IsChecked = (!narrow || !showDimensions) && showModel;
        developmentButton.IsChecked = (!narrow || !showDimensions) && !showModel;
    }
}
