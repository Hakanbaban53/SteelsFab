using Avalonia;
using Avalonia.Controls;

namespace SteelsCAM.Simulator;

public partial class SimulationHeader : UserControl
{
	private bool compact;

	public SimulationHeader() => InitializeComponent();

	internal void SetCompact(bool value)
	{
		if (compact == value)
			return;
		compact = value;
		DockPanel.SetDock(HeaderMetadata, compact ? Dock.Bottom : Dock.Right);
		HeaderMetadata.Margin = compact ? new Thickness(0, 5, 0, 0) : default;
	}
}
