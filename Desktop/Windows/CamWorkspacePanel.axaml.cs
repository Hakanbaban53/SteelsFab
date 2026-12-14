using System;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.VisualTree;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.Desktop;

public partial class CamWorkspacePanel : UserControl
{
	private readonly ContextMenu partSortMenu;
	private bool partsEmpty = true;

	public CamWorkspacePanel()
	{
		InitializeComponent();
		partSortMenu = (ContextMenu)Resources["CamPartSortMenu"];
		tabCam.SelectionChanged += tabCam_SelectionChanged;
		CamPanelDisclosure.IsCheckedChanged += (_, _) =>
		{
			Classes.Set("collapsed", !IsExpanded);
			LayoutChanged?.Invoke();
		};
		foreach (var tab in new[] { tabParts, tabSheets })
		{
			tab.AddHandler(PointerPressedEvent, CamPanelTab_PointerPressed, RoutingStrategies.Tunnel);
			tab.AddHandler(KeyDownEvent, CamPanelTab_KeyDown, RoutingStrategies.Tunnel);
		}
		UpdateSelectedTab();
		camPartStrip.SortRequested += () => OpenPartSortMenu(camPartStrip, PlacementMode.Pointer);
	}

	internal event Action LayoutChanged;
	internal event Action AddPartRequested;
	internal event Action AddSheetRequested;
	internal event Action DeleteSheetRequested;
	internal event Action SheetSizeRequested;
	internal event Action SheetMarginsRequested;
	internal event Action CuttingStrategyRequested;
	internal event Action CustomPartSortRequested;
	internal event Action<WPFCamCanvas.PartSort, bool> PartSortRequested;
	internal event Action<TextBox> PartSpacingCommitRequested;

	internal CamPartStrip Parts => camPartStrip;
	internal CamSheetStrip Sheets => camSheetStrip;
	internal bool IsExpanded
	{
		get => CamPanelDisclosure.IsChecked == true;
		set => CamPanelDisclosure.IsChecked = value;
	}

	internal void ShowParts()
	{
		tabCam.SelectedIndex = 0;
		IsExpanded = true;
	}

	internal void SetCompact(bool compact)
	{
		if (Classes.Contains("compact") == compact)
			return;
		Classes.Set("compact", compact);
		LayoutChanged?.Invoke();
	}

	internal void SetPartsEmpty(bool empty)
	{
		if (partsEmpty == empty)
			return;
		partsEmpty = empty;
		UpdateSelectedTab();
	}

	private void tabCam_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!ReferenceEquals(e.Source, tabCam))
			return;
		IsExpanded = true;
		UpdateSelectedTab();
	}

	private void UpdateSelectedTab()
	{
		bool showParts = tabCam.SelectedIndex == 0;
		CamPartsTools.IsVisible = showParts;
		CamSheetsTools.IsVisible = !showParts;
		PART_SelectedContentHost.Height = showParts && partsEmpty ? 68 : 112;
		// The WPF host can measure this panel before Avalonia finishes its layout pass.
		for (Layoutable ancestor = PART_SelectedContentHost; ancestor != null; ancestor = ancestor.GetVisualParent() as Layoutable)
		{
			ancestor.InvalidateMeasure();
			if (ReferenceEquals(ancestor, this))
				break;
		}
		LayoutChanged?.Invoke();
	}

	private void CamPanelTab_PointerPressed(object sender, PointerPressedEventArgs e)
	{
		if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
			IsExpanded = true;
	}

	private void CamPanelTab_KeyDown(object sender, KeyEventArgs e)
	{
		if (!IsExpanded && e.Key is Key.Enter or Key.Space)
		{
			IsExpanded = true;
			e.Handled = true;
		}
	}

	private void CamPartSpacing_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Enter)
		{
			e.Handled = true;
			PartSpacingCommitRequested?.Invoke(CamPartSpacing);
		}
	}

	private void CamPartSpacing_LostFocus(object sender, RoutedEventArgs e)
		=> PartSpacingCommitRequested?.Invoke(CamPartSpacing);

	private void CamAddPart_Click(object sender, RoutedEventArgs e) => AddPartRequested?.Invoke();
	private void CamAddSheet_Click(object sender, RoutedEventArgs e) => AddSheetRequested?.Invoke();
	private void CamCuttingStrategy_Click(object sender, RoutedEventArgs e) => CuttingStrategyRequested?.Invoke();
	private void CamSheetSize_Click(object sender, RoutedEventArgs e) => SheetSizeRequested?.Invoke();
	private void CamSheetMargins_Click(object sender, RoutedEventArgs e) => SheetMarginsRequested?.Invoke();
	private void DeleteSheet_Click(object sender, RoutedEventArgs e) => DeleteSheetRequested?.Invoke();
	private void CustomPartSort_Click(object sender, RoutedEventArgs e) => CustomPartSortRequested?.Invoke();

	private void CamSheetActions_Click(object sender, RoutedEventArgs e) => CamSheetActions.ContextMenu.Open(CamSheetActions);

	private void CamSortParts_Click(object sender, RoutedEventArgs e) => OpenPartSortMenu(CamSortParts, PlacementMode.Bottom);

	private void OpenPartSortMenu(Control anchor, PlacementMode placement)
	{
		if (DataContext is not MainWindowV5 { CamPartsCount: > 0, IsCamBusy: false })
			return;
		partSortMenu.Placement = placement;
		partSortMenu.Open(anchor);
	}

	private void PartSortAscending_Click(object sender, RoutedEventArgs e) => SortPartClick((MenuItem)sender, true);
	private void PartSortDescending_Click(object sender, RoutedEventArgs e) => SortPartClick((MenuItem)sender, false);

	private void SortPartClick(MenuItem item, bool ascending)
	{
		if (item.Parent is MenuItem { Tag: string key } && Enum.TryParse<WPFCamCanvas.PartSort>(key, out var criterion))
			PartSortRequested?.Invoke(criterion, ascending);
	}
}
