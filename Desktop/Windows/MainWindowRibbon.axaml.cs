using System;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace SteelsCAM.Desktop;

internal sealed partial class MainWindowRibbon : UserControl
{
	private readonly Action welcome;
	private readonly Action tutorial;
	private readonly Action reportError;
	private readonly Action about;

	internal MainWindowRibbon(Action welcome, Action tutorial, Action reportError, Action about)
	{
		this.welcome = welcome;
		this.tutorial = tutorial;
		this.reportError = reportError;
		this.about = about;
		InitializeComponent();
		ModeTabs.SelectionChanged += (_, _) =>
		{
			RibbonVisibilityButton.IsVisible = !IsPipeSelected;
			SelectedTabChanged?.Invoke(this, EventArgs.Empty);
		};
	}

	internal event EventHandler SelectedTabChanged;
	internal event EventHandler VisibilityChanged;
	internal event Action<string> ThemeSelected;

	internal int SelectedTabIndex
	{
		get => ModeTabs.SelectedIndex;
		set => ModeTabs.SelectedIndex = value;
	}

	internal bool IsPipeSelected => tabPipe.IsSelected;
	internal bool IsMinimized => RibbonVisibilityButton.IsChecked == true;

	private void btnWelcomeDialog_Click(object sender, RoutedEventArgs e) => welcome();
	private void btnTutoruial_Click(object sender, RoutedEventArgs e) => tutorial();
	private void btnReportError_Click(object sender, RoutedEventArgs e) => reportError();
	private void btnAbout_Click(object sender, RoutedEventArgs e) => about();

	private void ThemeMenu_Click(object sender, RoutedEventArgs e) =>
		ThemeSelected?.Invoke((string)((MenuItem)sender).Tag);

	internal void UpdateThemeMenu(string mode)
	{
		themeSystem.IsChecked = mode == "System";
		themeLight.IsChecked = mode == "Light";
		themeDark.IsChecked = mode == "Dark";
		var labelKey = "Appearance" + mode;
		themeGlyph.Data = (Geometry)Resources[labelKey + "Glyph"];
		var label = Resources[labelKey] as string;
		ToolTip.SetTip(themeMenu, $"{Resources["Appearance"]} · {label}");
		AutomationProperties.SetItemStatus(themeMenu, label);
	}

	internal void UpdateVisibilityTooltip()
	{
		var label = Resources[IsMinimized ? "ShowRibbonToolTip" : "HideRibbonToolTip"] as string;
		RibbonChevron.Data = (Geometry)Resources[IsMinimized ? "ShowRibbonGlyph" : "HideRibbonGlyph"];
		ToolTip.SetTip(RibbonVisibilityButton, label);
		AutomationProperties.SetName(RibbonVisibilityButton, label);
	}

	private void RibbonVisibilityChanged(object sender, RoutedEventArgs e)
	{
		UpdateVisibilityTooltip();
		VisibilityChanged?.Invoke(this, EventArgs.Empty);
	}

	internal void SetCompact(bool compact)
	{
		foreach (var tab in new[] { tabCAD, tabNewCam, tabPipe })
		{
			if (compact)
				tab.MinWidth = 64;
			else
				tab.ClearValue(MinWidthProperty);
		}
	}
}
