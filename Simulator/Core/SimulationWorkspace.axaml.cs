using System;
using Avalonia;
using Avalonia.Controls;

namespace SteelsCAM.Simulator;

public partial class SimulationWorkspace : UserControl
{
	private bool compactWorkspace;
	private bool compactInspectorOpen;
	private bool wideInspectorOpen = true;

	public SimulationWorkspace()
	{
		InitializeComponent();
		SizeChanged += (_, _) => UpdateLayoutForSize();
		PlaybackControls.PanelToggle.Click += (_, _) => ToggleInspector();
	}

	internal bool IsCompact => compactWorkspace;
	internal event Action<bool> LayoutModeChanged;

	private void UpdateLayoutForSize()
	{
		double width = Bounds.Width;
		double height = Bounds.Height;
		bool wasCompact = compactWorkspace;
		compactWorkspace = width < 660;
		bool isOpen = compactWorkspace ? compactInspectorOpen : wideInspectorOpen;
		Inspector.IsVisible = isOpen;
		mainGrid.ColumnDefinitions[1].Width = new GridLength(!compactWorkspace && isOpen ? (width < 920 ? 260 : 310) : 0);
		mainGrid.RowDefinitions[3].Height = new GridLength(compactWorkspace && isOpen ? Math.Min(235, Math.Max(128, height * 0.34)) : 0);
		Grid.SetRow(Inspector, compactWorkspace ? 3 : 1);
		Grid.SetColumn(Inspector, compactWorkspace ? 0 : 1);
		Grid.SetColumnSpan(Inspector, compactWorkspace ? 2 : 1);
		Inspector.InspectorFrame.BorderThickness = compactWorkspace ? new Thickness(0, 1, 0, 0) : new Thickness(1, 0, 0, 0);
		PlaybackControls.PlaybackStatus.IsVisible = !compactWorkspace;
		Viewport.PlannedTraceLegend.Margin = new Thickness(0, 0, compactWorkspace ? 12 : 76, 13);
		Header.SetCompact(width < 700);
		PlaybackControls.PanelToggle.Content = this.FindResource(isOpen ? "SimHideInspector" : "SimInspector");
		if (wasCompact != compactWorkspace)
			LayoutModeChanged?.Invoke(compactWorkspace);
	}

	private void ToggleInspector()
	{
		if (compactWorkspace)
			compactInspectorOpen = !compactInspectorOpen;
		else
			wideInspectorOpen = !wideInspectorOpen;
		UpdateLayoutForSize();
	}
}
