using System;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using SteelsCAM.Pipe;

namespace SteelsCAM.Desktop;

internal sealed partial class PipeWorkspaceHeader : UserControl
{
	internal PipeWorkspaceHeader(PipeWorkspace workspace, string moduleTitle, string closeEditor, string draftPending)
	{
		InitializeComponent();
		DataContext = workspace;
		AutomationProperties.SetName(PipePageTabs, moduleTitle);
		AutomationProperties.SetName(PipeCloseButton, closeEditor);
		ToolTip.SetTip(PipeCloseButton, closeEditor);
		Resources["PipeDraftPending"] = draftPending;
	}

	internal void SetButtonSize(double size)
	{
		PipeCatalogButton.Height = PipeCloseButton.Height = size;
		PipeCloseButton.Width = size;
	}

	private void PipePageTabs_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
		BringPipeTabIntoView();

	private void PipePageTabs_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.WidthChanged)
			BringPipeTabIntoView();
	}

	private void BringPipeTabIntoView() =>
		Dispatcher.UIThread.Post(() =>
		{
			if (PipePageTabs.SelectedItem is { } selected)
				PipePageTabs.ContainerFromItem(selected)?.BringIntoView();
		}, DispatcherPriority.Loaded);

	private void PipeCloseEditor_Click(object sender, RoutedEventArgs e)
	{
		((PipeWorkspace)DataContext).CloseSelectedPage();
		if (PipePageTabs.SelectedItem is { } page && PipePageTabs.ContainerFromItem(page) is TabItem selected)
			selected.Focus();
		else
			PipeCatalogButton.Focus();
	}

	private void PipeCatalogButton_Click(object sender, RoutedEventArgs e) =>
		((PipeWorkspace)DataContext).ShowCatalog();
}

internal sealed class WorkspaceTabs : TabControl
{
	public WorkspaceTabs()
	{
		SelectionMode = SelectionMode.Single;
		AddHandler(KeyDownEvent, NavigateTabs, RoutingStrategies.Tunnel);
	}

	private void NavigateTabs(object sender, KeyEventArgs e)
	{
		if (e.Source is not TabItem || e.KeyModifiers != KeyModifiers.None || ItemCount == 0)
			return;
		int index = e.Key switch
		{
			Key.Left => Math.Max(0, SelectedIndex - 1),
			Key.Right => Math.Min(ItemCount - 1, SelectedIndex + 1),
			Key.Home => 0,
			Key.End => ItemCount - 1,
			_ => -1
		};
		if (index < 0)
			return;
		SelectedIndex = index;
		ContainerFromIndex(index)?.Focus(NavigationMethod.Directional);
		e.Handled = true;
	}
}
