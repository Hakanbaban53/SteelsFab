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
		bool belowViewport = compactWorkspace && !(height < 480 && width >= 600);
		Inspector.IsVisible = isOpen;
		mainGrid.ColumnDefinitions[1].Width = new GridLength(!belowViewport && isOpen ? (compactWorkspace ? 236 : width < 920 ? 260 : 310) : 0);
		mainGrid.RowDefinitions[3].Height = new GridLength(belowViewport && isOpen ? Math.Min(235, Math.Max(128, height * 0.34)) : 0);
		Grid.SetRow(Inspector, belowViewport ? 3 : 1);
		Grid.SetColumn(Inspector, belowViewport ? 0 : 1);
		Grid.SetColumnSpan(Inspector, belowViewport ? 2 : 1);
		Inspector.InspectorFrame.BorderThickness = belowViewport ? new Thickness(0, 1, 0, 0) : new Thickness(1, 0, 0, 0);
		PlaybackControls.Classes.Set("compact", compactWorkspace);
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
