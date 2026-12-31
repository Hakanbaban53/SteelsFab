using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using Av = Avalonia.Controls;
using AvMedia = Avalonia.Media;
using AvLayout = Avalonia.Layout;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class UcOptionDialog
    {
        private readonly List<Action> translateWorkspaceLabels = [];
        private readonly Dictionary<TabItem, Action> pageLayouts = [];
        private TextBlock? numberingPreview;

        private void BuildWorkspacePages()
        {
            translateWorkspaceLabels.Add(UpdateWorkspacePageTitles);
            UpdateWorkspacePageTitles();
            LayOutWhenOpened(tabExcelSettings, BuildWorkspaceExcel);
            LayOutWhenOpened(tabLeadInLeadOut, BuildWorkspaceLeads);
            LayOutWhenOpened(tabBevelCut, BuildWorkspaceBevel);
            LayOutWhenOpened(tabSheetPositionType, BuildWorkspaceSimulation);
            LayOutWhenOpened(tabTolerances, BuildWorkspaceTolerances);
            LayOutWhenOpened(tabFileManagement, BuildWorkspaceFilenames);
        }

        /// <summary>
        /// Keeps every page out of the window until its tab is chosen. Its fields keep working, but only the page
        /// on screen is styled, which is most of the time it takes to open the settings.
        /// </summary>
        private void DetachHiddenPages()
        {
            foreach (TabItem tab in tabControl.Items.OfType<TabItem>())
            {
                UserControl page = (UserControl)tab.Content!;
                page.DataContext = this;
                tab.PropertyChanged += (_, e) =>
                {
                    if (e.Property == TabItem.IsSelectedProperty && tab.IsSelected)
                    {
                        if (pageLayouts.Remove(tab, out Action? layOut))
                        {
                            page.Content = null;
                            layOut();
                        }

                        tab.Content = page;
                    }
                };
                if (!tab.IsSelected)
                {
                    tab.Content = null;
                }
            }
        }

        /// <summary>Arranges a page before it is first shown; the settings themselves work without it.</summary>
        private void LayOutWhenOpened(TabItem tab, Action layOut)
        {
            if (tab.IsSelected)
            {
                // Off screen the fields move without every one of them restyling the page.
                ((UserControl)tab.Content!).Content = null;
                layOut();
            }
            else
            {
                pageLayouts[tab] = layOut;
            }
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
            StackPanel calculations = WorkspaceChecks(ChbExPartCuttingTime, ChbExLeadInOutTime, ChbExRapidTraverseTime,
                ChbExShowExtraCutting, ChbExShowCost, ChbExShowOnlyLeadGeneratedObjects);
            StackPanel presentation = WorkspaceChecks(ChbExIsAddNumbersAllowed, ChbExIsFillColorAllowed, ChbExIsDrawToolPathAllowed,
                ChbSaveExcelSeparately, ChbExShowPartBarcode, ChbExShowTotalJobList, ChbExTotalCutList);

            AddWorkspaceRow(presentation, "FontColor", CpExcelNumberColor);
            CpExcelNumberColor.Width = 54;

            MoveWorkspaceControl(DgvExShapeDetails);
            DgvExShapeDetails.Height = 236;
            DgvExShapeDetails.HeadersVisibility = DataGridHeadersVisibility.Column;
            DgvExShapeDetails.GridLinesVisibility = DataGridGridLinesVisibility.Horizontal;
            Border notesCard = WorkspaceCard(AvaloniaWorkspaceLabel("UserData"), DgvExShapeDetails);
            notesCard.IsVisible = MPartInfosList is { Count: > 0 };

            StackPanel page = new();
            page.Children.Add(WorkspaceColumns(WorkspaceCard(AvaloniaWorkspaceLabel("Settings.Calculations"), calculations),
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.ReportLayout"), presentation)));
            page.Children.Add(notesCard);
            SetWorkspacePage(excelReportSettings, page);
        }

        private void BuildWorkspaceLeads()
        {
            StackPanel kerf = WorkspaceChecks(ChkUseOffsetFromDatabase, ChkAllowLeadInOutPointOutsideCanvas);
            AddWorkspaceRow(kerf, "CuttingOffset", TxtCuttingOffset);
            ChkUseOffsetFromDatabase.Content = AvaloniaWorkspaceLabel("Settings.EnterKerfManually");

            StackPanel settings = WorkspaceChecks(ChkManualLeadInput, ChkZeroLeadInOut);
            AddWorkspaceRow(settings, "LeadInLineThickness", UdLeadThickness);
            ChkManualLeadInput.Content = AvaloniaWorkspaceLabel("Settings.EditLeadValuesManually");

            MoveWorkspaceControl(LeadSettings);
            LeadSettings.IsLineArcSelectionVisible = false;
            StackPanel geometry = new();
            TextBlock automaticHint = AvaloniaWorkspaceLabel("Settings.AutomaticValuesHint", muted: true);
            void ShowAutomaticHint()
            {
                automaticHint.IsVisible = ChkManualLeadInput.IsChecked != true;
            }

            ShowAutomaticHint();
            ChkManualLeadInput.IsCheckedChanged += (_, _) => ShowAutomaticHint();
            geometry.Children.Add(automaticHint);
            geometry.Children.Add(LeadSettings);

            StackPanel page = new();
            page.Children.Add(WorkspaceColumns(WorkspaceCard(AvaloniaWorkspaceLabel("CuttingOffset"), kerf),
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.EditingMode"), settings)));
            page.Children.Add(geometry);
            SetWorkspacePage(leadInOutSettings, page);
        }

        private void BuildWorkspaceBevel()
        {
            StackPanel visibility = WorkspaceChecks(ChkShowTopBevelObjects, ChkShowSideBevelObjects, ChkShowBottomBevelObjects, ChkFillPartsWithColor);
            StackPanel torch = new();
            foreach (RadioButton option in new[] { ChkNewTorchType, ChkOldTorchType })
            {
                MoveWorkspaceControl(option);
                option.Margin = new Avalonia.Thickness(0);
                option.MinHeight = 30;
                torch.Children.Add(option);
            }
            ChkNewTorchType.Content = AvaloniaWorkspaceLabel("Settings.NewTorch");
            ChkOldTorchType.Content = AvaloniaWorkspaceLabel("Settings.LegacyTorch");

            Grid page = WorkspaceColumns(
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.CutDisplay"), visibility),
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.TorchType"), torch));
            SetWorkspacePage(bevelSettings, page);
        }

        private void BuildWorkspaceSimulation()
        {
            StackPanel simulation = new();
            AddWorkspaceRow(simulation, "KerfWidtInSimulation", CmbSimulationKurf);
            simulation.Children.Add(AvaloniaWorkspaceLabel("Settings.KerfHint", muted: true));

            StackPanel essi = new();
            AddWorkspaceRow(essi, "EssiCodeTolerance", TxtEssiTolerance);
            StackPanel page = new();
            page.Children.Add(WorkspaceColumns(
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.CutWidth"), simulation),
                WorkspaceCard(AvaloniaWorkspaceLabel("Settings.ESSIOutput"), essi)));
            if (CurrentApplicationMode == CommonEnums.EApplicationMode.PipeCam &&
                new Control[] { simulationSettings.lblCAxis, simulationSettings.lblDAxisMinValue,
                    simulationSettings.lblDAxisMaxValue, simulationSettings.lblSegmentLength, simulationSettings.lblDAIBValue,
                    ChkMergeLinesHavingSameDangle }.Any(field => field.IsVisible))
            {
                MoveWorkspaceControl(GrdPipeFields);
                page.Children.Add(GrdPipeFields);
            }
            SetWorkspacePage(simulationSettings, page);
        }

        private void BuildWorkspaceTolerances()
        {
            StackPanel fields = new();
            AddWorkspaceRow(fields, "ConvertToArcs", TxtConvertToArcsTolerance);
            AddWorkspaceRow(fields, "DetectErrorAndPartTolerance", TxtDetectErrorTolerance);
            AddWorkspaceRow(fields, "ReduceNodes", TxtReduceNodesTolerance);
            fields.Children.Add(AvaloniaWorkspaceLabel("Settings.MeasurementUnitHint", muted: true));
            Border card = WorkspaceCard(AvaloniaWorkspaceLabel("Settings.ToleranceValues"), fields);
            Grid page = new() { MaxWidth = 660, HorizontalAlignment = AvLayout.HorizontalAlignment.Left };
            page.Children.Add(card);
            SetWorkspacePage(toleranceSettings, page, fitWidth: true);
        }

        private void BuildWorkspaceFilenames()
        {
            StackPanel controls = WorkspaceChecks(ChkAddNumberCounterForFileName, ChkExcludeFirstfileFromCounting);
            ChkAddNumberCounterForFileName.Content = AvaloniaWorkspaceLabel("Settings.NumberFilesWhenExportingMultipleSheets");
            ChkExcludeFirstfileFromCounting.Content = AvaloniaWorkspaceLabel("Settings.LeaveTheFirstFileUnnumbered");
            AddWorkspaceRow(controls, "StartCountingFileNameFromNumber", TxtFileCounter);
            AddWorkspaceRow(controls, "AddSymbolBetweenFileNameandNumbers", TxtSymbolBetweenFileNameAndNumber);
            numberingPreview = new TextBlock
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
            ChkExcludeFirstfileFromCounting.IsEnabled = TxtFileCounter.IsEnabled = TxtSymbolBetweenFileNameAndNumber.IsEnabled = numbered;
            string? stem = SettingsText("Settings.Part");
            if (numberingPreview == null)
            {
                return;
            }

            numberingPreview.Text = numbered
                ? string.Join(Environment.NewLine, Enumerable.Range(0, 3).Select(index =>
                    GenerateFileBaseCommand.FormatExportStem(options, stem, index, multipleSheets: true) + ".mpg"))
                : stem + ".mpg";
        }

        private TextBlock AvaloniaWorkspaceLabel(string key, bool muted = false)
        {
            string? Text()
            {
                return key.StartsWith("Settings.", StringComparison.Ordinal)
                ? SettingsText(key)
                : Localization.LocalizedText.Get("Wpf.ucoptiondialog." + key);
            }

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

        private static Border WorkspaceCard(TextBlock heading, Control body)
        {
            heading.FontSize = 14;
            heading.FontWeight = AvMedia.FontWeight.SemiBold;
            heading.Margin = new Avalonia.Thickness(0, 0, 0, 9);
            DockPanel layout = new();
            DockPanel.SetDock(heading, Dock.Top);
            layout.Children.Add(heading);
            layout.Children.Add(body);
            Border card = new() { Child = layout };
            card.Classes.Add("settings-card");
            return card;
        }

        private void AddWorkspaceRow(Panel panel, string key, Control editor)
        {
            MoveWorkspaceControl(editor);
            editor.Width = 114;
            editor.MinHeight = 27;
            editor.Margin = new Avalonia.Thickness(8, 0, 0, 0);
            TextBlock label = AvaloniaWorkspaceLabel(key);
            Avalonia.Automation.AutomationProperties.SetLabeledBy(editor, label);
            DockPanel row = new() { MinHeight = 32 };
            DockPanel.SetDock(editor, Dock.Right);
            row.Children.Add(editor);
            row.Children.Add(label);
            panel.Children.Add(row);
        }

        private static StackPanel WorkspaceChecks(params CheckBox[] checks)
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

        private static Grid WorkspaceColumns(Control left, Control right, double leftWeight = 1)
        {
            Grid grid = new();
            grid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(leftWeight, GridUnitType.Star)));
            grid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(14)));
            grid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
            Grid.SetColumn(right, 2);
            grid.Children.Add(left);
            grid.Children.Add(right);
            grid.RowDefinitions = new RowDefinitions("Auto,Auto");
            grid.SizeChanged += (_, e) =>
            {
                if (!e.WidthChanged)
                {
                    return;
                }

                bool stack = e.NewSize.Width < 560;
                grid.ColumnDefinitions[0].Width = new GridLength(stack ? 1 : leftWeight, GridUnitType.Star);
                grid.ColumnDefinitions[1].Width = new GridLength(stack ? 0 : 14);
                grid.ColumnDefinitions[2].Width = stack ? new GridLength(0) : GridLength.Star;
                Grid.SetRow(right, stack ? 1 : 0);
                Grid.SetColumn(right, stack ? 0 : 2);
            };
            return grid;
        }

        private static void MoveWorkspaceControl(Control editor)
        {
            _ = ((Panel?)editor.Parent ?? throw new UnreachableException("Parent has no value.")).Children.Remove(editor);
            editor.HorizontalAlignment = AvLayout.HorizontalAlignment.Stretch;
            editor.VerticalAlignment = AvLayout.VerticalAlignment.Center;
        }

        private static void SetWorkspacePage(UserControl view, Control page, bool fitWidth = false)
        {
            ScrollViewer scroll = new()
            {
                Content = page,
                HorizontalScrollBarVisibility = Av.Primitives.ScrollBarVisibility.Disabled,
                VerticalScrollBarVisibility = Av.Primitives.ScrollBarVisibility.Auto
            };
            if (fitWidth)
            {
                page.Width = scroll.Viewport.Width;
                scroll.PropertyChanged += (_, change) =>
                {
                    if (change.Property == ScrollViewer.ViewportProperty)
                    {
                        page.Width = scroll.Viewport.Width;
                    }
                };
            }

            view.Content = scroll;
        }

    }
}
