using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using SteelsCAM.CadCam.Command;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcOptionDialog
{
    private readonly List<Action> translateWorkspaceLabels = new();
    private TextBlock numberingPreview;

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
            tabSheetPositionType.SetResourceReference(HeaderedContentControl.HeaderProperty, "Simulation");
            tabTolerances.SetResourceReference(HeaderedContentControl.HeaderProperty, "Tolerances");
        }
    }

    private void BuildWorkspaceExcel()
    {
        var calculations = WorkspaceChecks(chbExPartCuttingTime, chbExLeadInOutTime, chbExRapidTraverseTime,
            chbExShowExtraCutting, chbExShowCost, chbExShowOnlyLeadGeneratedObjects);
        var presentation = WorkspaceChecks(chbExIsAddNumbersAllowed, chbExIsFillColorAllowed, chbExIsDrawToolPathAllowed,
            chbSaveExcelSeparately, chbExShowPartBarcode, chbExShowTotalJobList, chbExTotalCutList);

        AddWorkspaceRow(presentation, "FontColor", cpExcelNumberColor);
        cpExcelNumberColor.Width = 54;
        cpExcelNumberColor.ButtonStyle = (Style)grpPdfExportOptions.Resources["PdfColorButton"];
        cpExcelNumberColor.SetResourceReference(Xceed.Wpf.Toolkit.ColorPicker.DropDownBackgroundProperty, "ThemeSurface");

        var notes = new StackPanel();
        MoveWorkspaceControl(dgvExShapeDetails);
        dgvExShapeDetails.HorizontalAlignment = HorizontalAlignment.Stretch;
        dgvExShapeDetails.Height = 236;
        dgvExShapeDetails.MinRowHeight = 58;
        dgvExShapeDetails.HeadersVisibility = DataGridHeadersVisibility.Column;
        dgvExShapeDetails.GridLinesVisibility = DataGridGridLinesVisibility.Horizontal;
        dgvExShapeDetails.ColumnHeaderStyle = (Style)grpPdfExportOptions.Resources["PdfColumnHeader"];
        dgvExShapeDetails.Columns[0].Width = new DataGridLength(104);
        dgvExShapeDetails.Columns[1].Width = new DataGridLength(104);
        dgvExShapeDetails.Columns[1].HeaderStyle = (Style)grpPdfExportOptions.Resources["PdfShapeNameHeader"];
        dgvExShapeDetails.Columns[2].HeaderStyle = (Style)grpPdfExportOptions.Resources["PdfNoteHeader"];
        dgvExShapeDetails.Columns[3].HeaderStyle = (Style)grpPdfExportOptions.Resources["PdfNote1Header"];
        foreach (var column in dgvExShapeDetails.Columns.OfType<DataGridTextColumn>().Skip(1))
        {
            column.MinWidth = 125;
        }
        notes.Children.Add(dgvExShapeDetails);
        var notesCard = WorkspaceCard("UserData", notes);
        RegisterName("workspaceExcelNotes", notesCard);
        notesCard.SetBinding(VisibilityProperty, new System.Windows.Data.Binding(nameof(ItemsControl.HasItems))
        {
            Source = dgvExShapeDetails,
            Converter = new BooleanToVisibilityConverter()
        });

        var page = new StackPanel();
        page.Children.Add(WorkspaceColumns(WorkspaceCard(WorkspaceNote("Settings.Calculations"), calculations),
            WorkspaceCard(WorkspaceNote("Settings.ReportLayout"), presentation)));
        page.Children.Add(notesCard);
        SetWorkspacePage(tabExcelSettings, page);
    }

    private void BuildWorkspaceLeads()
    {
        var kerf = WorkspaceChecks(chkUseOffsetFromDatabase);
        if (chkAllowLeadInOutPointOutsideCanvas.Visibility == Visibility.Visible)
        {
            AddWorkspaceCheck(kerf, chkAllowLeadInOutPointOutsideCanvas);
        }
        AddWorkspaceRow(kerf, "CuttingOffset", txtCuttingOffset);
        SetWorkspaceToggleLabel(chkUseOffsetFromDatabase, "Settings.EnterKerfManually");

        var settings = WorkspaceChecks(chkManualLeadInput);
        if (chkZeroLeadInOut.Visibility == Visibility.Visible)
        {
            AddWorkspaceCheck(settings, chkZeroLeadInOut);
        }
        AddWorkspaceRow(settings, "LeadInLineThickness", udLeadThickness);
        SetWorkspaceToggleLabel(chkManualLeadInput, "Settings.EditLeadValuesManually");

        MoveWorkspaceControl(leadSettings);
        leadSettings.IsLineArcSelectionVisible = false;
        var geometry = new StackPanel();
        var automaticHint = WorkspaceNote("Settings.AutomaticValuesHint");
        void ShowAutomaticHint() => automaticHint.Visibility = chkManualLeadInput.IsChecked == true ? Visibility.Collapsed : Visibility.Visible;
        ShowAutomaticHint();
        chkManualLeadInput.Checked += (sender, args) => ShowAutomaticHint();
        chkManualLeadInput.Unchecked += (sender, args) => ShowAutomaticHint();
        geometry.Children.Add(automaticHint);
        geometry.Children.Add(leadSettings);

        var page = new StackPanel();
        page.Children.Add(WorkspaceColumns(WorkspaceCard("CuttingOffset", kerf), WorkspaceCard(WorkspaceNote("Settings.EditingMode"), settings)));
        page.Children.Add(geometry);
        SetWorkspacePage(tabLeadInLeadOut, page);
    }

    private void BuildWorkspaceBevel()
    {
        var visibility = WorkspaceChecks(chkShowTopBevelObjects, chkShowSideBevelObjects, chkShowBottomBevelObjects, chkFillPartsWithColor);
        var torch = new StackPanel();
        foreach (var option in new[] { chkNewTorchType, chkOldTorchType })
        {
            MoveWorkspaceControl(option);
            option.Margin = new Thickness(0);
            option.MinHeight = 30;
            torch.Children.Add(option);
        }
        SetWorkspaceToggleLabel(chkNewTorchType, "Settings.NewTorch");
        SetWorkspaceToggleLabel(chkOldTorchType, "Settings.LegacyTorch");

        var page = new StackPanel();
        page.Children.Add(WorkspaceColumns(WorkspaceCard(WorkspaceNote("Settings.CutDisplay"), visibility),
            WorkspaceCard(WorkspaceNote("Settings.TorchType"), torch)));
        SetWorkspacePage(tabBevelCut, page);
    }

    private void BuildWorkspaceSimulation()
    {
        var simulation = new StackPanel();
        AddWorkspaceRow(simulation, "KerfWidtInSimulation", cmbSimulationKurf, wrapLabel: true);
        simulation.Children.Add(WorkspaceNote("Settings.KerfHint"));

        var essi = new StackPanel();
        AddWorkspaceRow(essi, "EssiCodeTolerance", txtEssiTolerance, wrapLabel: true);
        var page = new StackPanel();
        page.Children.Add(WorkspaceColumns(WorkspaceCard(WorkspaceNote("Settings.CutWidth"), simulation),
            WorkspaceCard(WorkspaceNote("Settings.ESSIOutput"), essi)));
        if (CurrentApplicationMode == CommonEnums.eApplicationMode.PipeCam &&
            new FrameworkElement[] { lblCAxis, lblDAxisMinValue, lblDAxisMaxValue, lblSegmentLength, lblDAIBValue, chkMergeLinesHavingSameDangle }
                .Any(field => field.Visibility == Visibility.Visible))
        {
            MoveWorkspaceControl(grdPipeFields);
            page.Children.Add(grdPipeFields);
        }
        SetWorkspacePage(tabSheetPositionType, page);
    }

    private void BuildWorkspaceTolerances()
    {
        var fields = new StackPanel();
        AddWorkspaceRow(fields, "ConvertToArcs", txtConvertToArcsTolerance);
        AddWorkspaceRow(fields, "DetectErrorAndPartTolerance", txtDetectErrorTolerance, wrapLabel: true);
        AddWorkspaceRow(fields, "ReduceNodes", txtReduceNodesTolerance);
        fields.Children.Add(WorkspaceNote("Settings.MeasurementUnitHint"));
        var page = new StackPanel();
        page.Children.Add(WorkspaceCard(WorkspaceNote("Settings.ToleranceValues"), fields));
        SetWorkspacePage(tabTolerances, page, 660);
    }

    private void BuildWorkspaceFilenames()
    {
        var controls = WorkspaceChecks(chkAddNumberCounterForFileName, chkExcludeFirstfileFromCounting);
        SetWorkspaceToggleLabel(chkAddNumberCounterForFileName, "Settings.NumberFilesWhenExportingMultipleSheets");
        SetWorkspaceToggleLabel(chkExcludeFirstfileFromCounting, "Settings.LeaveTheFirstFileUnnumbered");
        AddWorkspaceRow(controls, "StartCountingFileNameFromNumber", txtFileCounter, wrapLabel: true);
        AddWorkspaceRow(controls, "AddSymbolBetweenFileNameandNumbers", txtSymbolBetweenFileNameAndNumber, wrapLabel: true);
        numberingPreview = new TextBlock
        {
            Name = "workspaceFilenamePreview",
            FontFamily = new FontFamily("Consolas"),
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 25
        };
        RegisterName(numberingPreview.Name, numberingPreview);
        AutomationProperties.SetLiveSetting(numberingPreview, AutomationLiveSetting.Polite);
        var example = new StackPanel();
        example.Children.Add(numberingPreview);
        var page = new StackPanel();
        page.Children.Add(WorkspaceColumns(WorkspaceCard(WorkspaceNote("Settings.Numbering"), controls),
            WorkspaceCard(WorkspaceNote("Settings.ExampleFilenames"), example), 1.35));
        SetWorkspacePage(tabFileManagement, page);
        UpdateFilenamePreview();
    }

    private void UpdateFilenamePreview()
    {
        var options = Configuration.GetConfiguration().PdfExportSettings;
        bool numbered = options.IsAddNumberCounterForFileName;
        chkExcludeFirstfileFromCounting.IsEnabled = txtFileCounter.IsEnabled = txtSymbolBetweenFileNameAndNumber.IsEnabled = numbered;
        string stem = SettingsText("Settings.Part");
        numberingPreview.Text = numbered
            ? string.Join(Environment.NewLine, Enumerable.Range(0, 3).Select(index =>
                GenerateFileBaseCommand.FormatExportStem(options, stem, index, multipleSheets: true) + ".mpg"))
            : stem + ".mpg";
    }

    private void SetWorkspaceToggleLabel(ContentControl control, string key)
    {
        control.Content = WorkspaceNote(key, muted: false);
    }

    private TextBlock WorkspaceNote(string key, bool muted = true)
    {
        var label = new TextBlock { TextWrapping = TextWrapping.Wrap, Text = SettingsText(key) };
        label.SetResourceReference(TextBlock.ForegroundProperty, muted ? "ThemeMuted" : "ThemeText");
        translateWorkspaceLabels.Add(() => label.Text = SettingsText(key));
        return label;
    }

    private static StackPanel WorkspaceChecks(params CheckBox[] checks)
    {
        var panel = new StackPanel();
        foreach (var check in checks) AddWorkspaceCheck(panel, check);
        return panel;
    }

    private static Grid WorkspaceColumns(FrameworkElement left, FrameworkElement right, double leftWeight = 1)
    {
        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(leftWeight, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(14) });
        grid.ColumnDefinitions.Add(new ColumnDefinition());
        Grid.SetColumn(right, 2);
        grid.Children.Add(left);
        grid.Children.Add(right);
        return grid;
    }

    private static void SetWorkspacePage(TabItem tab, FrameworkElement page, double maxWidth = double.PositiveInfinity)
    {
        page.MaxWidth = maxWidth;
        var scroll = new ScrollViewer { Content = page, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        if (!double.IsPositiveInfinity(maxWidth))
        {
            page.HorizontalAlignment = HorizontalAlignment.Left;
            page.SetBinding(WidthProperty, new System.Windows.Data.Binding(nameof(ScrollViewer.ViewportWidth)) { Source = scroll });
        }
        tab.Content = scroll;
    }
}
