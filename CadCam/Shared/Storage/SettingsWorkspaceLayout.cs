using System;
using Avalonia.Controls;
using Avalonia.Media;
using Av = Avalonia.Controls;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcOptionDialog
    {
        private Av.Primitives.UniformGrid workspaceColors;

        private void BuildWorkspaceAppearance()
        {
            StackPanel viewOptions = new();
            AddWorkspaceRow(viewOptions, "Language", cmbLanguage);
            AddWorkspaceRow(viewOptions, "Unit", cmbMeasurementUnit);
            AddWorkspaceRow(viewOptions, "ZoomFactor", txtZoomFactor);
            AddWorkspaceRow(viewOptions, "PointRadius", txtPointRadius);
            AddWorkspaceRow(viewOptions, "RulerStyle", cmbRulerStyle);
            foreach (CheckBox check in new[] { chkShowRuler, chkShowCrossHairLines, chkIsFillPartsDisplay, chkReverseZoom })
            {
                MoveWorkspaceControl(check);
                check.MinHeight = 28;
                check.Margin = default;
                viewOptions.Children.Add(check);
            }
            MoveWorkspaceControl(displaySettings.rendering3dSettings);
            viewOptions.Children.Add(displaySettings.rendering3dSettings);
            Border displayCard = WorkspaceCard(AvaloniaWorkspaceLabel("DisplaySettings"), viewOptions);
            workspaceColors = new Av.Primitives.UniformGrid { Columns = 2 };
            Border colorsCard = WorkspaceCard(AvaloniaWorkspaceLabel("ColorSettings"), workspaceColors);
            colorsCard.SizeChanged += (_, e) =>
            {
                if (e.WidthChanged)
                {
                    workspaceColors.Columns = e.NewSize.Width < 370 ? 1 : 2;
                }
            };
            StackPanel page = new();
            page.Children.Add(WorkspaceColumns(displayCard, colorsCard, 0.75));

            StackPanel paths = new();
            txtExportDirectoryPath.IsEnabled = true;
            txtExportDirectoryPath.IsReadOnly = true;
            AddDirectoryRow(paths, "ExportDirectory", txtExportDirectoryPath, displaySettings.btnExportDirctoryBrowse);
            AddDirectoryRow(paths, "NestFileLocation", txtNestFileLocation, displaySettings.btnNestFileLocation);
            Border pathsCard = WorkspaceCard(AvaloniaWorkspaceLabel("ExportSettings"), paths);
            page.Children.Add(pathsCard);
            SetWorkspacePage(displaySettings, page);
        }

        private void CanvasColor(CanvasColorPicker picker, string label, Func<Configuration, Color> read,
            Action<Configuration, Color> write)
        {
            if (!picker.IsVisible)
            {
                return;
            }

            MoveWorkspaceControl(picker);
            ((Av.Panel)picker.Content).Children.RemoveAt(1);
            picker.Margin = new Avalonia.Thickness(6, 0, 0, 0);
            picker.MinWidth = 0;
            picker.Width = 54;
            picker.Height = 27;

            TextBlock labelText = AvaloniaWorkspaceLabel(label);
            labelText.Bind(Av.ToolTip.TipProperty, new Avalonia.Data.Binding(nameof(Av.TextBlock.Text)) { Source = labelText });
            Avalonia.Automation.AutomationProperties.SetLabeledBy(picker, labelText);
            DockPanel row = new() { Margin = new Avalonia.Thickness(0, 2, 12, 2), MinHeight = 29 };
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
            editor.FlowDirection = FlowDirection.LeftToRight;
            editor.Classes.Add("application-dialog");
            browse.MinWidth = 82;
            browse.Margin = new Avalonia.Thickness(8, 0, 0, 0);
            TextBlock label = AvaloniaWorkspaceLabel(key);
            label.Margin = new Avalonia.Thickness(0, 1, 0, 4);
            Avalonia.Automation.AutomationProperties.SetLabeledBy(editor, label);
            DockPanel row = new() { Margin = new Avalonia.Thickness(0, 0, 0, 6) };
            Av.DockPanel.SetDock(browse, Av.Dock.Right);
            row.Children.Add(browse);
            row.Children.Add(editor);
            panel.Children.Add(label);
            panel.Children.Add(row);
        }
    }
}
