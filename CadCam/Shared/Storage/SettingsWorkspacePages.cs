using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.Command;
using Av = Avalonia.Controls;
using AvMedia = Avalonia.Media;
using AvLayout = Avalonia.Layout;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class UcOptionDialog
    {
        private readonly List<Action> translateWorkspaceLabels = new();
        private Av.TextBlock numberingPreview;

        private void BuildWorkspacePages()
        {
            translateWorkspaceLabels.Add(UpdateWorkspacePageTitles);
            UpdateWorkspacePageTitles();
            BuildWorkspaceExcel();
            BuildWorkspaceLeads();
            BuildWorkspaceBevel();
            BuildWorkspaceSimulation();
            BuildWorkspaceTolerances();
            BuildWorkspaceFilenames();
        }

        private void UpdateWorkspacePageTitles()
        {
            if (SettingsInTurkish)
            {
                tabSheetPositionType.Header = SettingsText("Settings.Simulation");
                tabTolerances.Header = SettingsText("Settings.Tolerances");
            }
            else
            {
                tabSheetPositionType.Header = OptionText("Simulation");
                tabTolerances.Header = OptionText("Tolerances");
            }
        }

        private void BuildWorkspaceExcel()
        {
            StackPanel calculations = WorkspaceChecks(chbExPartCuttingTime, chbExLeadInOutTime, chbExRapidTraverseTime,
                chbExShowExtraCutting, chbExShowCost, chbExShowOnlyLeadGeneratedObjects);
            StackPanel presentation = WorkspaceChecks(chbExIsAddNumbersAllowed, chbExIsFillColorAllowed, chbExIsDrawToolPathAllowed,
                chbSaveExcelSeparately, chbExShowPartBarcode, chbExShowTotalJobList, chbExTotalCutList);

            AddWorkspaceRow(presentation, "FontColor", cpExcelNumberColor);
            cpExcelNumberColor.Width = 54;

            MoveWorkspaceControl(dgvExShapeDetails);
            dgvExShapeDetails.Height = 236;
            dgvExShapeDetails.HeadersVisibility = Av.DataGridHeadersVisibility.Column;
            dgvExShapeDetails.GridLinesVisibility = Av.DataGridGridLinesVisibility.Horizontal;
            Border notesCard = WorkspaceCard(AvaloniaWorkspaceLabel("UserData"), dgvExShapeDetails);
            notesCard.IsVisible = mPartInfosList is { Count: > 0 };

            StackPanel page = new();
            page.Children.Add(WorkspaceColumns(WorkspaceCard(AvaloniaWorkspaceLabel("Settings.Calculations"), calculations),
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.ReportLayout"), presentation)));
            page.Children.Add(notesCard);
            SetWorkspacePage(excelReportSettings, page);
        }

        private void BuildWorkspaceLeads()
        {
            StackPanel kerf = WorkspaceChecks(chkUseOffsetFromDatabase, chkAllowLeadInOutPointOutsideCanvas);
            AddWorkspaceRow(kerf, "CuttingOffset", txtCuttingOffset);
            chkUseOffsetFromDatabase.Content = AvaloniaWorkspaceLabel("Settings.EnterKerfManually");

            StackPanel settings = WorkspaceChecks(chkManualLeadInput, chkZeroLeadInOut);
            AddWorkspaceRow(settings, "LeadInLineThickness", udLeadThickness);
            chkManualLeadInput.Content = AvaloniaWorkspaceLabel("Settings.EditLeadValuesManually");

            MoveWorkspaceControl(leadSettings);
            leadSettings.IsLineArcSelectionVisible = false;
            StackPanel geometry = new();
            TextBlock automaticHint = AvaloniaWorkspaceLabel("Settings.AutomaticValuesHint", muted: true);
            void ShowAutomaticHint() => automaticHint.IsVisible = chkManualLeadInput.IsChecked != true;
            ShowAutomaticHint();
            chkManualLeadInput.IsCheckedChanged += (_, _) => ShowAutomaticHint();
            geometry.Children.Add(automaticHint);
            geometry.Children.Add(leadSettings);

            StackPanel page = new();
            page.Children.Add(WorkspaceColumns(WorkspaceCard(AvaloniaWorkspaceLabel("CuttingOffset"), kerf),
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.EditingMode"), settings)));
            page.Children.Add(geometry);
            SetWorkspacePage(leadInOutSettings, page);
        }

        private void BuildWorkspaceBevel()
        {
            StackPanel visibility = WorkspaceChecks(chkShowTopBevelObjects, chkShowSideBevelObjects, chkShowBottomBevelObjects, chkFillPartsWithColor);
            StackPanel torch = new();
            foreach (RadioButton option in new[] { chkNewTorchType, chkOldTorchType })
            {
                MoveWorkspaceControl(option);
                option.Margin = new Avalonia.Thickness(0);
                option.MinHeight = 30;
                torch.Children.Add(option);
            }
            chkNewTorchType.Content = AvaloniaWorkspaceLabel("Settings.NewTorch");
            chkOldTorchType.Content = AvaloniaWorkspaceLabel("Settings.LegacyTorch");

            Grid page = WorkspaceColumns(
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.CutDisplay"), visibility),
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.TorchType"), torch));
            SetWorkspacePage(bevelSettings, page);
        }

        private void BuildWorkspaceSimulation()
        {
            StackPanel simulation = new();
            AddWorkspaceRow(simulation, "KerfWidtInSimulation", cmbSimulationKurf);
            simulation.Children.Add(AvaloniaWorkspaceLabel("Settings.KerfHint", muted: true));

            StackPanel essi = new();
            AddWorkspaceRow(essi, "EssiCodeTolerance", txtEssiTolerance);
            StackPanel page = new();
            page.Children.Add(WorkspaceColumns(
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.CutWidth"), simulation),
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.ESSIOutput"), essi)));
            if (CurrentApplicationMode == CommonEnums.eApplicationMode.PipeCam &&
                new Av.Control[] { simulationSettings.lblCAxis, simulationSettings.lblDAxisMinValue,
                    simulationSettings.lblDAxisMaxValue, simulationSettings.lblSegmentLength, simulationSettings.lblDAIBValue,
                    chkMergeLinesHavingSameDangle }.Any(field => field.IsVisible))
            {
                MoveWorkspaceControl(grdPipeFields);
                page.Children.Add(grdPipeFields);
            }
            SetWorkspacePage(simulationSettings, page);
        }

        private void BuildWorkspaceTolerances()
        {
            StackPanel fields = new();
            AddWorkspaceRow(fields, "ConvertToArcs", txtConvertToArcsTolerance);
            AddWorkspaceRow(fields, "DetectErrorAndPartTolerance", txtDetectErrorTolerance);
            AddWorkspaceRow(fields, "ReduceNodes", txtReduceNodesTolerance);
            fields.Children.Add(AvaloniaWorkspaceLabel("Settings.MeasurementUnitHint", muted: true));
            Border card = WorkspaceCard(AvaloniaWorkspaceLabel("Settings.ToleranceValues"), fields);
            Grid page = new() { MaxWidth = 660, HorizontalAlignment = AvLayout.HorizontalAlignment.Left };
            page.Children.Add(card);
            SetWorkspacePage(toleranceSettings, page, fitWidth: true);
        }

        private void BuildWorkspaceFilenames()
        {
            StackPanel controls = WorkspaceChecks(chkAddNumberCounterForFileName, chkExcludeFirstfileFromCounting);
            chkAddNumberCounterForFileName.Content = AvaloniaWorkspaceLabel("Settings.NumberFilesWhenExportingMultipleSheets");
            chkExcludeFirstfileFromCounting.Content = AvaloniaWorkspaceLabel("Settings.LeaveTheFirstFileUnnumbered");
            AddWorkspaceRow(controls, "StartCountingFileNameFromNumber", txtFileCounter);
            AddWorkspaceRow(controls, "AddSymbolBetweenFileNameandNumbers", txtSymbolBetweenFileNameAndNumber);
            numberingPreview = new Av.TextBlock
            {
                Name = "workspaceFilenamePreview",
                FontFamily = new AvMedia.FontFamily("Consolas, monospace"),
                TextWrapping = AvMedia.TextWrapping.Wrap,
                LineHeight = 25
            };
            Avalonia.Automation.AutomationProperties.SetAutomationId(numberingPreview, numberingPreview.Name);
            Avalonia.Automation.AutomationProperties.SetLiveSetting(numberingPreview, Avalonia.Automation.AutomationLiveSetting.Polite);
            Grid page = WorkspaceColumns(
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.Numbering"), controls),
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.ExampleFilenames"), numberingPreview), 1.35);
            SetWorkspacePage(fileNamingSettings, page);
            UpdateFilenamePreview();
        }

        private void UpdateFilenamePreview()
        {
            PdfExportSettings options = Configuration.GetConfiguration().PdfExportSettings;
            bool numbered = options.IsAddNumberCounterForFileName;
            chkExcludeFirstfileFromCounting.IsEnabled = txtFileCounter.IsEnabled = txtSymbolBetweenFileNameAndNumber.IsEnabled = numbered;
            string stem = SettingsText("Settings.Part");
            numberingPreview.Text = numbered
                ? string.Join(Environment.NewLine, Enumerable.Range(0, 3).Select(index =>
                    GenerateFileBaseCommand.FormatExportStem(options, stem, index, multipleSheets: true) + ".mpg"))
                : stem + ".mpg";
        }

        private Av.TextBlock AvaloniaWorkspaceLabel(string key, bool muted = false)
        {
            string Text() => key.StartsWith("Settings.", StringComparison.Ordinal)
                ? SettingsText(key)
                : Localization.LocalizedText.Get("Wpf.ucoptiondialog." + key);
            TextBlock label = new()
            {
                Text = Text(),
                VerticalAlignment = AvLayout.VerticalAlignment.Center,
                TextWrapping = AvMedia.TextWrapping.Wrap
            };
            label.Classes.Add(muted ? "settings-note" : "settings-label");
            translateWorkspaceLabels.Add(() => label.Text = Text());
            return label;
        }

        private static Av.Border WorkspaceCard(Av.TextBlock heading, Av.Control body)
        {
            heading.FontSize = 14;
            heading.FontWeight = AvMedia.FontWeight.SemiBold;
            heading.Margin = new Avalonia.Thickness(0, 0, 0, 9);
            DockPanel layout = new();
            Av.DockPanel.SetDock(heading, Av.Dock.Top);
            layout.Children.Add(heading);
            layout.Children.Add(body);
            Border card = new() { Child = layout };
            card.Classes.Add("settings-card");
            return card;
        }

        private void AddWorkspaceRow(Av.Panel panel, string key, Av.Control editor)
        {
            MoveWorkspaceControl(editor);
            editor.Width = 114;
            editor.MinHeight = 27;
            editor.Margin = new Avalonia.Thickness(8, 0, 0, 0);
            TextBlock label = AvaloniaWorkspaceLabel(key);
            Avalonia.Automation.AutomationProperties.SetLabeledBy(editor, label);
            DockPanel row = new() { MinHeight = 32 };
            Av.DockPanel.SetDock(editor, Av.Dock.Right);
            row.Children.Add(editor);
            row.Children.Add(label);
            panel.Children.Add(row);
        }

        private static Av.StackPanel WorkspaceChecks(params Av.CheckBox[] checks)
        {
            StackPanel panel = new();
            foreach (CheckBox check in checks)
            {
                MoveWorkspaceControl(check);
                check.MinHeight = 28;
                check.Margin = new Avalonia.Thickness(0);
                panel.Children.Add(check);
            }
            return panel;
        }

        private static Av.Grid WorkspaceColumns(Av.Control left, Av.Control right, double leftWeight = 1)
        {
            Grid grid = new();
            grid.ColumnDefinitions.Add(new Av.ColumnDefinition(new Av.GridLength(leftWeight, Av.GridUnitType.Star)));
            grid.ColumnDefinitions.Add(new Av.ColumnDefinition(new Av.GridLength(14)));
            grid.ColumnDefinitions.Add(new Av.ColumnDefinition(new Av.GridLength(1, Av.GridUnitType.Star)));
            Av.Grid.SetColumn(right, 2);
            grid.Children.Add(left);
            grid.Children.Add(right);
            grid.RowDefinitions = new Av.RowDefinitions("Auto,Auto");
            grid.SizeChanged += (_, e) =>
            {
                if (!e.WidthChanged)
                {
                    return;
                }

                bool stack = e.NewSize.Width < 560;
                grid.ColumnDefinitions[0].Width = new Av.GridLength(stack ? 1 : leftWeight, Av.GridUnitType.Star);
                grid.ColumnDefinitions[1].Width = new Av.GridLength(stack ? 0 : 14);
                grid.ColumnDefinitions[2].Width = stack ? new Av.GridLength(0) : Av.GridLength.Star;
                Av.Grid.SetRow(right, stack ? 1 : 0);
                Av.Grid.SetColumn(right, stack ? 0 : 2);
            };
            return grid;
        }

        private static void MoveWorkspaceControl(Av.Control editor)
        {
            ((Av.Panel)editor.Parent).Children.Remove(editor);
            editor.HorizontalAlignment = AvLayout.HorizontalAlignment.Stretch;
            editor.VerticalAlignment = AvLayout.VerticalAlignment.Center;
        }

        private static void SetWorkspacePage(Av.UserControl view, Av.Control page, bool fitWidth = false)
        {
            ScrollViewer scroll = new()
            {
                Content = page,
                HorizontalScrollBarVisibility = Av.Primitives.ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = Av.Primitives.ScrollBarVisibility.Auto
            };
            if (fitWidth)
            {
                page.Bind(WidthProperty, new Avalonia.Data.Binding("Viewport.Width") { Source = scroll });
            }

            view.Content = scroll;
        }

    }
}
