using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Xceed.Wpf.Toolkit;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcOptionDialog
{
    private UniformGrid workspaceColors;

    private void BuildWorkspaceAppearance()
    {
        var page = new Grid();
        page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0.9, GridUnitType.Star), MinWidth = 244 });
        page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
        page.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.5, GridUnitType.Star), MinWidth = 245 });
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var viewOptions = new StackPanel();
        AddWorkspaceRow(viewOptions, "Language", cmbLanguage);
        AddWorkspaceRow(viewOptions, "Unit", cmbMeasurementUnit);
        AddWorkspaceRow(viewOptions, "ZoomFactor", txtZoomFactor);
        AddWorkspaceRow(viewOptions, "PointRadius", txtPointRadius);
        AddWorkspaceRow(viewOptions, "RulerStyle", cmbRulerStyle);
        AddWorkspaceCheck(viewOptions, chkShowRuler);
        AddWorkspaceCheck(viewOptions, chkShowCrossHairLines);
        AddWorkspaceCheck(viewOptions, chkIsFillPartsDisplay);
        AddWorkspaceCheck(viewOptions, chkReverseZoom);

        page.Children.Add(WorkspaceCard("DisplaySettings", viewOptions));

        workspaceColors = new UniformGrid { Columns = 2 };
        var colorsCard = WorkspaceCard("ColorSettings", workspaceColors);
        Grid.SetColumn(colorsCard, 2);
        page.Children.Add(colorsCard);

        var paths = new StackPanel();
        txtExportDirectoryPath.IsEnabled = true;
        txtExportDirectoryPath.IsReadOnly = true;
        AddDirectoryRow(paths, "ExportDirectory", txtExportDirectoryPath, btnExportDirctoryBrowse);
        AddDirectoryRow(paths, "NestFileLocation", txtNestFileLocation, btnNestFileLocation);
        var pathsCard = WorkspaceCard("ExportSettings", paths);
        Grid.SetRow(pathsCard, 1);
        Grid.SetColumnSpan(pathsCard, 3);
        page.Children.Add(pathsCard);

        tabDisplay.Content = new ScrollViewer
        {
            Content = page,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
        };
    }

    private void CanvasColor(Fluent.DropDownButton previousEditor, string label, Func<Configuration, Color> read,
        Action<Configuration, Color> write)
    {
        if (previousEditor.Visibility == Visibility.Collapsed)
        {
            return;
        }
        var picker = new ColorPicker
        {
            Name = previousEditor.Name + "Picker",
            Width = 50,
            Height = 24,
            Margin = new Thickness(6, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center,
            ShowRecentColors = false,
            ShowStandardColors = false,
            ShowTabHeaders = false,
            AvailableColorsHeader = string.Empty,
            ButtonStyle = (Style)grpPdfExportOptions.Resources["PdfColorButton"],
            SelectedColor = read(Configuration.GetConfiguration()),
            IsEnabled = previousEditor.IsEnabled && previousEditor.IsHitTestVisible
        };
        picker.SetResourceReference(ColorPicker.DropDownBackgroundProperty, "ThemeSurface");
        RegisterName(picker.Name, picker);
        AddWorkspaceColorRow(picker, label);
        if (ReferenceEquals(previousEditor, cpBGColor))
            picker.SelectedColorChanged += (_, _) => cpBGColorGallery.SelectedColor = picker.SelectedColor;
        previousEditor.Visibility = Visibility.Collapsed;

        Connect(picker, () => picker.SelectedColor.GetValueOrDefault(), value => picker.SelectedColor = value,
            save => picker.SelectedColorChanged += (sender, args) => save(), read, write);
    }

    private void CanvasColor(Avalonia.Controls.ColorPicker picker, string label, Func<Configuration, Color> read,
        Action<Configuration, Color> write)
    {
        objectSnapSettings.snapColorPickers.Children.Remove(picker);
        var content = (Avalonia.Controls.StackPanel)picker.Content;
        content.Children.RemoveAt(1);
        picker.Margin = default;
        picker.MinWidth = 0;
        picker.Width = 54;
        picker.Height = 27;
        DialogHelper.ApplyThemeResources(picker, TryFindResource);
        DialogHelper.ApplyLocalizedResources(picker, "ucoptiondialog");
        var host = new SteelsCAM.CadCam.Directx2D.WpfAvaloniaHost(picker, focusableContent: true)
        {
            Width = 54,
            Height = 27,
            Margin = new Thickness(6, 0, 0, 0),
            VerticalAlignment = VerticalAlignment.Center
        };
        AddWorkspaceColorRow(host, label);

        Connect(picker, () => ReadPickerColor(picker), value => picker.Color = ToPickerColor(value),
            save => picker.ColorChanged += (_, _) => save(), read, write);
    }

    private void AddWorkspaceColorRow(FrameworkElement editor, string label)
    {
        var labelText = WorkspaceLabel(label);
        labelText.SetBinding(ToolTipProperty, new System.Windows.Data.Binding(nameof(TextBlock.Text)) { Source = labelText });
        AutomationProperties.SetLabeledBy(editor, labelText);
        var row = new DockPanel { Margin = new Thickness(0, 2, 12, 2), MinHeight = 29 };
        DockPanel.SetDock(editor, Dock.Right);
        row.Children.Add(editor);
        row.Children.Add(labelText);
        workspaceColors.Children.Add(row);
    }

    private static Border WorkspaceCard(string key, Panel body) => WorkspaceCard(WorkspaceLabel(key), body);

    private static Border WorkspaceCard(TextBlock heading, Panel body)
    {
        heading.FontSize = 14;
        heading.FontWeight = FontWeights.SemiBold;
        heading.Margin = new Thickness(0, 0, 0, 9);
        heading.SetResourceReference(TextBlock.ForegroundProperty, "ThemeText");
        var layout = new DockPanel();
        DockPanel.SetDock(heading, Dock.Top);
        layout.Children.Add(heading);
        layout.Children.Add(body);
        var card = new Border
        {
            Child = layout,
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(13, 11, 13, 10),
            Margin = new Thickness(0, 0, 0, 12),
            VerticalAlignment = VerticalAlignment.Top
        };
        card.SetResourceReference(BorderBrushProperty, "ThemeBorder");
        card.SetResourceReference(BackgroundProperty, "ThemeSurface");
        return card;
    }

    private static TextBlock WorkspaceLabel(string key)
    {
        var label = new TextBlock { VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
        label.SetResourceReference(TextBlock.TextProperty, key);
        label.SetResourceReference(TextBlock.ForegroundProperty, "ThemeText");
        return label;
    }

    private static void AddWorkspaceRow(Panel panel, string key, Control editor, bool wrapLabel = false)
    {
        MoveWorkspaceControl(editor);
        editor.Width = 114;
        editor.MinHeight = 27;
        editor.VerticalContentAlignment = VerticalAlignment.Center;
        editor.Margin = new Thickness(8, 0, 0, 0);
        var label = WorkspaceLabel(key);
        if (wrapLabel)
        {
            label.TextWrapping = TextWrapping.Wrap;
            label.TextTrimming = TextTrimming.None;
        }
        AutomationProperties.SetLabeledBy(editor, label);
        var row = new DockPanel { MinHeight = 32 };
        DockPanel.SetDock(editor, Dock.Right);
        row.Children.Add(editor);
        row.Children.Add(label);
        panel.Children.Add(row);
    }

    private static void AddWorkspaceCheck(Panel panel, CheckBox check)
    {
        MoveWorkspaceControl(check);
        check.MinHeight = 28;
        check.Margin = new Thickness(0);
        panel.Children.Add(check);
    }

    private static void AddDirectoryRow(Panel panel, string key, TextBox editor, Button browse = null)
    {
        MoveWorkspaceControl(editor);
        editor.MinHeight = 27;
        editor.VerticalContentAlignment = VerticalAlignment.Center;
        editor.Margin = new Thickness(0);
        var label = WorkspaceLabel(key);
        label.Margin = new Thickness(0, 1, 0, 4);
        AutomationProperties.SetLabeledBy(editor, label);
        var row = new DockPanel { Margin = new Thickness(0, 0, 0, 6) };
        if (browse != null)
        {
            MoveWorkspaceControl(browse);
            browse.MinWidth = 82;
            browse.Margin = new Thickness(8, 0, 0, 0);
            DockPanel.SetDock(browse, Dock.Right);
            row.Children.Add(browse);
        }
        row.Children.Add(editor);
        panel.Children.Add(label);
        panel.Children.Add(row);
    }

    private static void MoveWorkspaceControl(FrameworkElement editor)
    {
        ((Panel)editor.Parent).Children.Remove(editor);
        editor.HorizontalAlignment = HorizontalAlignment.Stretch;
        editor.VerticalAlignment = VerticalAlignment.Center;
    }
}
