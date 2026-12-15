using System;
using System.Globalization;
using Avalonia.Interactivity;
using Avalonia;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.Directx2D;
using AvaloniaDragDrop = Avalonia.Input.DragDrop;

namespace SteelsCAM.Desktop;

public partial class MainWindowV5
{
	public bool IsCompactBottomPanel { get; private set; }
	public bool IsNarrowBottomPanel { get; private set; }
	public int CamPartsCount => camCanvas.ActivePartsCollection.Count;
	public int CamSheetsCount => pnlMultiSheet?.Children.Count ?? 0;

	public bool PartSortingAvailable => CamPartsCount > 1;

	private bool wideCamPanelExpanded = true;
	private bool narrowCamPanelExpanded;
	private DrawingStatusBar drawingStatusBar;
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
		drawingSurface.CamTools.Content = camWorkspacePanel;
		camCanvas.ActivePartsCollection.CollectionChanged += (_, _) => Dispatcher.UIThread.EnsureUIThread(() =>
		{
			camWorkspacePanel.SetPartsEmpty(camCanvas.ActivePartsCollection.Count == 0);
			OnCamPartsCountChanged();
		});
		camWorkspacePanel.SetPartsEmpty(camCanvas.ActivePartsCollection.Count == 0);

		void Run(EventHandler<RoutedEventArgs> command) => Dispatcher.UIThread.Post(() => command(this, new RoutedEventArgs()), DispatcherPriority.Normal);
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
		camPartStrip.EditPartRequested += dialog => DialogHelper.ShowOwnedAvaloniaDialog(this, dialog);
		pnlMultiSheet.Children.CollectionChanged += (_, _) => method_0(nameof(CamSheetsCount));
	}

	private void OnCamPartsCountChanged()
	{
		method_0(nameof(CamPartsCount));
		method_0(nameof(PartSortingAvailable));
	}

	private void ConnectWorkspaceFileDrops(Avalonia.Controls.Control workspace)
	{
		void OnDragOver(object sender, Avalonia.Input.DragEventArgs e) =>
			e.DragEffects = !IsPipeWorkspaceSelected && e.DataTransfer.Contains(Avalonia.Input.DataFormat.File)
				? Avalonia.Input.DragDropEffects.Copy : Avalonia.Input.DragDropEffects.None;
		AvaloniaDragDrop.SetAllowDrop(workspace, true);
		AvaloniaDragDrop.AddDragEnterHandler(workspace, OnDragOver);
		AvaloniaDragDrop.AddDragOverHandler(workspace, OnDragOver);
		AvaloniaDragDrop.AddDropHandler(workspace, (_, e) =>
		{
			if (!IsPipeWorkspaceSelected && e.DataTransfer.TryGetFiles() is { Length: > 0 } files && files[0].TryGetLocalPath() is { } path)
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
			if (TryFindText(key) is string label)
				camWorkspacePanel.Resources[key] = label;
		}
		camWorkspacePanel.Resources["CamPanelUnit"] = CamPanelUnit;
		RefreshCamSheetActionCaptions();
	}

	private void RefreshCamSheetActionCaptions()
	{
		if (camWorkspacePanel == null)
			return;
		camWorkspacePanel.Resources["CamSelectedSheetSize"] = TryFindText(IsPipeCamPanel ? "PipeSheetSize" : "SheetSize");
		camWorkspacePanel.Resources["CamSelectedSheetMargins"] = TryFindText(IsPipeCamPanel ? "PipeSheetMargins" : "SheetMargins");
	}

	private void InitializeStatusBar()
	{
		drawingStatusBar = new DrawingStatusBar();
		drawingStatusBar.ConnectZoomButtons(
			() => stbtnZoomWindow_Click(this, null), () => stbtnFitToWindow_Click(this, null),
			() => btnZoomWindowZoomOut_Click(this, null), () => btnZoomWindowZoomIn_Click(this, null));
		workspace.StatusBarHost.Child = drawingStatusBar;
	}

	private void RefreshStatusBarResources()
	{
		DialogHelper.ApplyThemeResources(drawingStatusBar);
		foreach (string key in new[] { "ZoomWindow", "FitToWindow", "ZoomOut", "ZoomIn" })
		{
			if (TryFindText(key) is string label)
				drawingStatusBar.Resources[key] = label;
		}
	}

	private void UpdateStatusMessage(string text)
	{
		drawingStatusBar.SetOperationStatus(text);
	}

	private void InitializeBottomPanel()
	{
		RefreshStatusBarResources();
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
			IsCompactBottomPanel = width < 640;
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
			IsNarrowBottomPanel = narrow;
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
