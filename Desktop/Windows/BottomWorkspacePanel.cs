using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Directx2D;
using AvaloniaDragDrop = Avalonia.Input.DragDrop;

namespace SteelsCAM.Desktop;

public partial class MainWindowV5
{
	private static readonly DependencyPropertyKey IsCompactBottomPanelPropertyKey =
		DependencyProperty.RegisterReadOnly(nameof(IsCompactBottomPanel), typeof(bool), typeof(MainWindowV5), new PropertyMetadata(false));

	public static readonly DependencyProperty IsCompactBottomPanelProperty = IsCompactBottomPanelPropertyKey.DependencyProperty;

	public bool IsCompactBottomPanel => (bool)GetValue(IsCompactBottomPanelProperty);

	private static readonly DependencyPropertyKey IsNarrowBottomPanelPropertyKey =
		DependencyProperty.RegisterReadOnly(nameof(IsNarrowBottomPanel), typeof(bool), typeof(MainWindowV5), new PropertyMetadata(false));

	public static readonly DependencyProperty IsNarrowBottomPanelProperty = IsNarrowBottomPanelPropertyKey.DependencyProperty;

	public bool IsNarrowBottomPanel => (bool)GetValue(IsNarrowBottomPanelProperty);

	public static readonly DependencyProperty CamPartsCountProperty =
		DependencyProperty.Register(nameof(CamPartsCount), typeof(int), typeof(MainWindowV5),
			new PropertyMetadata(0, (owner, _) => ((MainWindowV5)owner).OnCamPartsCountChanged()));

	public int CamPartsCount => (int)GetValue(CamPartsCountProperty);

	public static readonly DependencyProperty CamSheetsCountProperty =
		DependencyProperty.Register(nameof(CamSheetsCount), typeof(int), typeof(MainWindowV5),
		new PropertyMetadata(0, (owner, _) => ((MainWindowV5)owner).method_0(nameof(CamSheetsCount))));

	public int CamSheetsCount => (int)GetValue(CamSheetsCountProperty);

	public bool PartSortingAvailable => CamPartsCount > 1;

	private bool wideCamPanelExpanded = true;
	private bool narrowCamPanelExpanded;
	private DrawingStatusBar drawingStatusBar;
	private WpfAvaloniaHost drawingStatusHost;
	private CamWorkspacePanel camWorkspacePanel;
	private CamPartStrip camPartStrip;
	private CamSheetStrip camSheetStrip;
	private Avalonia.Controls.StackPanel pnlMultiSheet;

	private void InitializeCamWorkspacePanel()
	{
		camWorkspacePanel = new CamWorkspacePanel { DataContext = this };
		camPartStrip = camWorkspacePanel.Parts;
		camSheetStrip = camWorkspacePanel.Sheets;
		pnlMultiSheet = camSheetStrip.SheetCards;
		camPartStrip.SetParts(camCanvas.ActivePartsCollection);
		var host = new WpfAvaloniaHost(camWorkspacePanel, sizeToContent: true, acceptsDrop: true);
		camWorkspacePanelHost.Child = host;
		camWorkspacePanel.LayoutChanged += host.InvalidateMeasure;
		camCanvas.ActivePartsCollection.CollectionChanged += (_, _) =>
			camWorkspacePanel.SetPartsEmpty(camCanvas.ActivePartsCollection.Count == 0);
		camWorkspacePanel.SetPartsEmpty(camCanvas.ActivePartsCollection.Count == 0);

		void Run(RoutedEventHandler command) => Dispatcher.BeginInvoke(new Action(() => command(this, new RoutedEventArgs())));
		camWorkspacePanel.AddPartRequested += () => Run(btnAddPart_Click);
		camWorkspacePanel.AddSheetRequested += () => Run(CamAddSheet_Click);
		camWorkspacePanel.DeleteSheetRequested += () => Run(method_69);
		camWorkspacePanel.SheetSizeRequested += () => Run(CamSheetSize_Click);
		camWorkspacePanel.SheetMarginsRequested += () => Run(CamSheetMargins_Click);
		camWorkspacePanel.CuttingStrategyRequested += () => Run(CamCuttingStrategy_Click);
		camWorkspacePanel.CustomPartSortRequested += () => Run(method_221);
		camWorkspacePanel.PartSortRequested += camCanvas.SetPartSort;
		camWorkspacePanel.PartSpacingCommitRequested += CommitCamPartSpacing;

		camPartStrip.PartSelected += method_49;
		camPartStrip.PartDeleted += method_50;
		camPartStrip.EditPartRequested += dialog => DialogHelper.ShowAvaloniaDialog(this, dialog);
		ConnectCamFileDrops(camWorkspacePanel);
		pnlMultiSheet.Children.CollectionChanged += (_, _) => SetValue(CamSheetsCountProperty, pnlMultiSheet.Children.Count);
	}

	private void OnCamPartsCountChanged()
	{
		method_0(nameof(CamPartsCount));
		method_0(nameof(PartSortingAvailable));
	}

	private void ConnectCamFileDrops(Avalonia.Controls.Control strip)
	{
		static void OnDragOver(object sender, Avalonia.Input.DragEventArgs e) =>
			e.DragEffects = e.DataTransfer.Contains(Avalonia.Input.DataFormat.File)
				? Avalonia.Input.DragDropEffects.Copy : Avalonia.Input.DragDropEffects.None;
		AvaloniaDragDrop.SetAllowDrop(strip, true);
		AvaloniaDragDrop.AddDragEnterHandler(strip, OnDragOver);
		AvaloniaDragDrop.AddDragOverHandler(strip, OnDragOver);
		AvaloniaDragDrop.AddDropHandler(strip, (_, e) =>
		{
			if (e.DataTransfer.TryGetFiles() is { Length: > 0 } files && files[0].TryGetLocalPath() is { } path)
			{
				OpenDroppedFile(path);
				e.DragEffects = Avalonia.Input.DragDropEffects.Copy;
				e.Handled = true;
			}
		});
	}

	private void RefreshCamWorkspaceResources()
	{
		DialogHelper.ApplyThemeResources(camWorkspacePanel);
		foreach (string key in new[] {
			"Parts", "Sheets", "CuttingStrategy", "PipeCuttingDirection", "CamPanelShow", "CamPanelHide", "AddPart",
			"CamSortParts", "CamSortShort", "PartSpacing", "CamPartSpacingInvalid", "AddSheet", "CamSheetActions",
			"CamDeleteSelectedSheet", "SortByName", "SortBySize", "SortByQuantity", "SortByRemainingQuantity",
			"Ascending", "Descending", "CustomSort", "CamEmptyParts", "CamPartPlace", "CamPartExcluded", "CamPartPlaced",
			"CamPartRemaining", "NoDataFound", "Edit", "Delete", "CamSelectSheet", "CamSheetWidth", "CamSheetHeight", "CamSheetCopies"
		})
		{
			if (TryFindResource(key) is string label)
				camWorkspacePanel.Resources[key] = label;
		}
		camWorkspacePanel.Resources["CamPanelUnit"] = CamPanelUnit;
		RefreshCamSheetActionCaptions();
	}

	private void RefreshCamSheetActionCaptions()
	{
		if (camWorkspacePanel == null)
			return;
		camWorkspacePanel.Resources["CamSelectedSheetSize"] = TryFindResource(IsPipeCamPanel ? "PipeSheetSize" : "SheetSize");
		camWorkspacePanel.Resources["CamSelectedSheetMargins"] = TryFindResource(IsPipeCamPanel ? "PipeSheetMargins" : "SheetMargins");
	}

	private void InitializeStatusBar()
	{
		drawingStatusBar = new DrawingStatusBar();
		drawingStatusBar.ConnectZoomButtons(
			() => stbtnZoomWindow_Click(this, null), () => stbtnFitToWindow_Click(this, null),
			() => btnZoomWindowZoomOut_Click(this, null), () => btnZoomWindowZoomIn_Click(this, null));
		drawingStatusHost = new WpfAvaloniaHost(drawingStatusBar, sizeToContent: true);
		statusBarHost.Child = drawingStatusHost;
	}

	private void RefreshStatusBarResources()
	{
		DialogHelper.ApplyThemeResources(drawingStatusBar);
		foreach (string key in new[] { "ZoomWindow", "FitToWindow", "ZoomOut", "ZoomIn" })
		{
			if (TryFindResource(key) is string label)
				drawingStatusBar.Resources[key] = label;
		}
	}

	private void UpdateStatusMessage(string text)
	{
		if (drawingStatusBar.SetOperationStatus(text))
			drawingStatusHost.InvalidateMeasure();
	}

	private void InitializeBottomPanel()
	{
		RefreshStatusBarResources();
		SetBinding(CamPartsCountProperty, new Binding("ActivePartsCollection.Count") { Source = camCanvas });
		RefreshCamWorkspaceResources();
		ResetBottomCoordinates();
		UpdateBottomZoom();
	}

	private void ResetBottomCoordinates()
	{
		var drawing = CurrentAppMode == CommonEnums.eApplicationMode.CAD
			? (SteelsCAM.CadCam.WPFCanvas.WPFCommonCanvas)cadCanvas : camCanvas;
		if (drawingStatusBar != null && drawing?.ConfigurationSettings != null)
		{
			method_14(0.0, 0.0, drawing.ConfigurationSettings.MeasurementUnit);
		}
	}

	private void UpdateBottomPanelWidth(double width)
	{
		if (width > 0)
		{
			SetValue(IsCompactBottomPanelPropertyKey, width < 640);
			bool narrow = width < 465;
			if (narrow != IsNarrowBottomPanel && camWorkspacePanel != null)
			{
				if (narrow)
				{
					wideCamPanelExpanded = camWorkspacePanel.IsExpanded;
					camWorkspacePanel.IsExpanded = narrowCamPanelExpanded;
				}
				else
				{
					narrowCamPanelExpanded = camWorkspacePanel.IsExpanded;
					camWorkspacePanel.IsExpanded = wideCamPanelExpanded;
				}
			}
			SetValue(IsNarrowBottomPanelPropertyKey, narrow);
			drawingStatusBar?.SetResponsive(IsCompactBottomPanel, narrow);
			camWorkspacePanel?.SetCompact(IsCompactBottomPanel);
		}
	}

	private void CadViewportPanned(object sender, EventArgs e)
	{
		if (CurrentAppMode != CommonEnums.eApplicationMode.CAD)
		{
			return;
		}

		var point = cadCanvasDx.MousePoint;
		method_14(Math.Round(point.X, 3), Math.Round(point.Y, 3), cadCanvas.ConfigurationSettings.MeasurementUnit);
		RefreshCadRulers();
	}

	private void UpdateBottomZoom()
	{
		if (drawingStatusBar == null)
		{
			return;
		}

		var canvas = CurrentAppMode == CommonEnums.eApplicationMode.CAD
			? (SteelsCAM.CadCam.Directx2D.WPFCanvasDirect2D)cadCanvasDx : camCanvasDx;
		double scale = canvas?.GetZoomValue() ?? 1.0;
		drawingStatusBar.SetZoomText((scale * 100).ToString("0.##", CultureInfo.CurrentUICulture) + "%");
	}
}
