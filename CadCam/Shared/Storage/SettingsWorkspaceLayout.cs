using System;
using Avalonia.Media;
using Av = Avalonia.Controls;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class UcOptionDialog
{
    private Av.Primitives.UniformGrid workspaceColors;

    private void BuildWorkspaceAppearance()
    {
        var page = new Av.Grid
        {
            ColumnDefinitions = new Av.ColumnDefinitions("0.9*,14,1.5*"),
            RowDefinitions = new Av.RowDefinitions("Auto,Auto")
        };
        page.ColumnDefinitions[0].MinWidth = 244;
        page.ColumnDefinitions[2].MinWidth = 245;

        var viewOptions = new Av.StackPanel();
        AddWorkspaceRow(viewOptions, "Language", cmbLanguage);
        AddWorkspaceRow(viewOptions, "Unit", cmbMeasurementUnit);
        AddWorkspaceRow(viewOptions, "ZoomFactor", txtZoomFactor);
        AddWorkspaceRow(viewOptions, "PointRadius", txtPointRadius);
        AddWorkspaceRow(viewOptions, "RulerStyle", cmbRulerStyle);
        foreach (var check in new[] { chkShowRuler, chkShowCrossHairLines, chkIsFillPartsDisplay, chkReverseZoom })
        {
            MoveWorkspaceControl(check);
            check.MinHeight = 28;
            check.Margin = default;
            viewOptions.Children.Add(check);
        }
        MoveWorkspaceControl(displaySettings.rendering3dSettings);
        viewOptions.Children.Add(displaySettings.rendering3dSettings);
        page.Children.Add(WorkspaceCard(AvaloniaWorkspaceLabel("DisplaySettings"), viewOptions));

        workspaceColors = new Av.Primitives.UniformGrid { Columns = 2 };
        var colorsCard = WorkspaceCard(AvaloniaWorkspaceLabel("ColorSettings"), workspaceColors);
        Av.Grid.SetColumn(colorsCard, 2);
        page.Children.Add(colorsCard);

        var paths = new Av.StackPanel();
        txtExportDirectoryPath.IsEnabled = true;
        txtExportDirectoryPath.IsReadOnly = true;
        AddDirectoryRow(paths, "ExportDirectory", txtExportDirectoryPath, displaySettings.btnExportDirctoryBrowse);
        AddDirectoryRow(paths, "NestFileLocation", txtNestFileLocation, displaySettings.btnNestFileLocation);
        var pathsCard = WorkspaceCard(AvaloniaWorkspaceLabel("ExportSettings"), paths);
        Av.Grid.SetRow(pathsCard, 1);
        Av.Grid.SetColumnSpan(pathsCard, 3);
        page.Children.Add(pathsCard);
        SetWorkspacePage(displaySettings, page);
    }

    private void CanvasColor(CanvasColorPicker picker, string label, Func<Configuration, Color> read,
        Action<Configuration, Color> write)
    {
        if (!picker.IsVisible)
            return;

        MoveWorkspaceControl(picker);
        ((Av.StackPanel)picker.Content).Children.RemoveAt(1);
        picker.Margin = new Avalonia.Thickness(6, 0, 0, 0);
        picker.MinWidth = 0;
        picker.Width = 54;
        picker.Height = 27;

        var labelText = AvaloniaWorkspaceLabel(label);
        labelText.Bind(Av.ToolTip.TipProperty, new Avalonia.Data.Binding(nameof(Av.TextBlock.Text)) { Source = labelText });
        Avalonia.Automation.AutomationProperties.SetLabeledBy(picker, labelText);
        var row = new Av.DockPanel { Margin = new Avalonia.Thickness(0, 2, 12, 2), MinHeight = 29 };
        Av.DockPanel.SetDock(picker, Av.Dock.Right);
        row.Children.Add(picker);
        row.Children.Add(labelText);
        workspaceColors.Children.Add(row);

        Connect(picker, () => picker.Color, value => picker.Color = value,
            save => picker.ColorChanged += (_, _) => save(), read, write);
    }

    private void AddDirectoryRow(Av.Panel panel, string key, Av.TextBox editor, Av.Button browse)
    {
        MoveWorkspaceControl(editor);
        MoveWorkspaceControl(browse);
        editor.MinHeight = 27;
        editor.Margin = default;
        editor.Classes.Add("application-dialog");
        browse.MinWidth = 82;
        browse.Margin = new Avalonia.Thickness(8, 0, 0, 0);
        var label = AvaloniaWorkspaceLabel(key);
        label.Margin = new Avalonia.Thickness(0, 1, 0, 4);
        Avalonia.Automation.AutomationProperties.SetLabeledBy(editor, label);
        var row = new Av.DockPanel { Margin = new Avalonia.Thickness(0, 0, 0, 6) };
        Av.DockPanel.SetDock(browse, Av.Dock.Right);
        row.Children.Add(browse);
        row.Children.Add(editor);
        panel.Children.Add(label);
        panel.Children.Add(row);
    }
}
