using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using SteelsCAM.CadCam.Command;
using Av = Avalonia.Controls;
using AvMedia = Avalonia.Media;
using AvLayout = Avalonia.Layout;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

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
        var kerf = WorkspaceChecks(chkUseOffsetFromDatabase, chkAllowLeadInOutPointOutsideCanvas);
        AddWorkspaceRow(kerf, "CuttingOffset", txtCuttingOffset);
        chkUseOffsetFromDatabase.Content = AvaloniaWorkspaceLabel("Settings.EnterKerfManually", wrap: true);

        var settings = WorkspaceChecks(chkManualLeadInput, chkZeroLeadInOut);
        AddWorkspaceRow(settings, "LeadInLineThickness", udLeadThickness);
        chkManualLeadInput.Content = AvaloniaWorkspaceLabel("Settings.EditLeadValuesManually", wrap: true);

        MoveWorkspaceControl(leadSettings);
        leadSettings.IsLineArcSelectionVisible = false;
        var geometry = new Av.StackPanel();
        var automaticHint = AvaloniaWorkspaceLabel("Settings.AutomaticValuesHint", wrap: true, muted: true);
        void ShowAutomaticHint() => automaticHint.IsVisible = chkManualLeadInput.IsChecked != true;
        ShowAutomaticHint();
        chkManualLeadInput.IsCheckedChanged += (_, _) => ShowAutomaticHint();
        geometry.Children.Add(automaticHint);
        geometry.Children.Add(leadSettings);

        var page = new Av.StackPanel();
        page.Children.Add(WorkspaceColumns(WorkspaceCard(AvaloniaWorkspaceLabel("CuttingOffset"), kerf),
            WorkspaceCard(AvaloniaWorkspaceLabel("Settings.EditingMode"), settings)));
        page.Children.Add(geometry);
        SetWorkspacePage(leadInOutSettings, page);
    }

    private void BuildWorkspaceBevel()
    {
        var visibility = WorkspaceChecks(chkShowTopBevelObjects, chkShowSideBevelObjects, chkShowBottomBevelObjects, chkFillPartsWithColor);
        var torch = new Av.StackPanel();
        foreach (var option in new[] { chkNewTorchType, chkOldTorchType })
        {
            MoveWorkspaceControl(option);
            option.Margin = new Avalonia.Thickness(0);
            option.MinHeight = 30;
            torch.Children.Add(option);
        }
        chkNewTorchType.Content = AvaloniaWorkspaceLabel("Settings.NewTorch");
        chkOldTorchType.Content = AvaloniaWorkspaceLabel("Settings.LegacyTorch");

        var page = WorkspaceColumns(
            WorkspaceCard(AvaloniaWorkspaceLabel("Settings.CutDisplay"), visibility),
            WorkspaceCard(AvaloniaWorkspaceLabel("Settings.TorchType"), torch));
        SetWorkspacePage(bevelSettings, page);
    }

    private void BuildWorkspaceSimulation()
    {
        var simulation = new Av.StackPanel();
        AddWorkspaceRow(simulation, "KerfWidtInSimulation", cmbSimulationKurf, wrapLabel: true);
        simulation.Children.Add(AvaloniaWorkspaceLabel("Settings.KerfHint", wrap: true, muted: true));

        var essi = new Av.StackPanel();
        AddWorkspaceRow(essi, "EssiCodeTolerance", txtEssiTolerance, wrapLabel: true);
        var page = new Av.StackPanel();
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
        var fields = new Av.StackPanel();
        AddWorkspaceRow(fields, "ConvertToArcs", txtConvertToArcsTolerance);
        AddWorkspaceRow(fields, "DetectErrorAndPartTolerance", txtDetectErrorTolerance, wrapLabel: true);
        AddWorkspaceRow(fields, "ReduceNodes", txtReduceNodesTolerance);
        fields.Children.Add(AvaloniaWorkspaceLabel("Settings.MeasurementUnitHint", wrap: true, muted: true));
        var card = WorkspaceCard(AvaloniaWorkspaceLabel("Settings.ToleranceValues"), fields);
        var page = new Av.Grid { MaxWidth = 660, HorizontalAlignment = AvLayout.HorizontalAlignment.Left };
        page.Children.Add(card);
        SetWorkspacePage(toleranceSettings, page, fitWidth: true);
    }

    private void BuildWorkspaceFilenames()
    {
        var controls = WorkspaceChecks(chkAddNumberCounterForFileName, chkExcludeFirstfileFromCounting);
        chkAddNumberCounterForFileName.Content = AvaloniaWorkspaceLabel("Settings.NumberFilesWhenExportingMultipleSheets", wrap: true);
        chkExcludeFirstfileFromCounting.Content = AvaloniaWorkspaceLabel("Settings.LeaveTheFirstFileUnnumbered", wrap: true);
        AddWorkspaceRow(controls, "StartCountingFileNameFromNumber", txtFileCounter, wrapLabel: true);
        AddWorkspaceRow(controls, "AddSymbolBetweenFileNameandNumbers", txtSymbolBetweenFileNameAndNumber, wrapLabel: true);
        numberingPreview = new Av.TextBlock
        {
            Name = "workspaceFilenamePreview",
            FontFamily = new AvMedia.FontFamily("Consolas, monospace"),
            TextWrapping = AvMedia.TextWrapping.Wrap,
            LineHeight = 25
        };
        Avalonia.Automation.AutomationProperties.SetAutomationId(numberingPreview, numberingPreview.Name);
        Avalonia.Automation.AutomationProperties.SetLiveSetting(numberingPreview, Avalonia.Automation.AutomationLiveSetting.Polite);
        var page = WorkspaceColumns(
            WorkspaceCard(AvaloniaWorkspaceLabel("Settings.Numbering"), controls),
            WorkspaceCard(AvaloniaWorkspaceLabel("Settings.ExampleFilenames"), numberingPreview), 1.35);
        SetWorkspacePage(fileNamingSettings, page);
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

    private Av.TextBlock AvaloniaWorkspaceLabel(string key, bool wrap = false, bool muted = false)
    {
        string Text() => key.StartsWith("Settings.", StringComparison.Ordinal)
            ? SettingsText(key)
            : SteelsCAM.Localization.LocalizedText.Get("Wpf.ucoptiondialog." + key);
        var label = new Av.TextBlock
        {
            Text = Text(),
            VerticalAlignment = AvLayout.VerticalAlignment.Center,
            TextWrapping = wrap ? AvMedia.TextWrapping.Wrap : AvMedia.TextWrapping.NoWrap,
            TextTrimming = wrap ? AvMedia.TextTrimming.None : AvMedia.TextTrimming.CharacterEllipsis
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
        var layout = new Av.DockPanel();
        Av.DockPanel.SetDock(heading, Av.Dock.Top);
        layout.Children.Add(heading);
        layout.Children.Add(body);
        var card = new Av.Border { Child = layout };
        card.Classes.Add("settings-card");
        return card;
    }

    private void AddWorkspaceRow(Av.Panel panel, string key, Av.Control editor, bool wrapLabel = false)
    {
        MoveWorkspaceControl(editor);
        editor.Width = 114;
        editor.MinHeight = 27;
        editor.Margin = new Avalonia.Thickness(8, 0, 0, 0);
        var label = AvaloniaWorkspaceLabel(key, wrapLabel);
        Avalonia.Automation.AutomationProperties.SetLabeledBy(editor, label);
        var row = new Av.DockPanel { MinHeight = 32 };
        Av.DockPanel.SetDock(editor, Av.Dock.Right);
        row.Children.Add(editor);
        row.Children.Add(label);
        panel.Children.Add(row);
    }

    private static Av.StackPanel WorkspaceChecks(params Av.CheckBox[] checks)
    {
        var panel = new Av.StackPanel();
        foreach (var check in checks)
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
        var grid = new Av.Grid();
        grid.ColumnDefinitions.Add(new Av.ColumnDefinition(new Av.GridLength(leftWeight, Av.GridUnitType.Star)));
        grid.ColumnDefinitions.Add(new Av.ColumnDefinition(new Av.GridLength(14)));
        grid.ColumnDefinitions.Add(new Av.ColumnDefinition(new Av.GridLength(1, Av.GridUnitType.Star)));
        Av.Grid.SetColumn(right, 2);
        grid.Children.Add(left);
        grid.Children.Add(right);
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
        var scroll = new Av.ScrollViewer
        {
            Content = page,
            HorizontalScrollBarVisibility = Av.Primitives.ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = Av.Primitives.ScrollBarVisibility.Auto
        };
        if (fitWidth)
            page.Bind(Av.Control.WidthProperty, new Avalonia.Data.Binding("Viewport.Width") { Source = scroll });
        view.Content = scroll;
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
