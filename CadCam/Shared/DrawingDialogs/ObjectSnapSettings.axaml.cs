using Avalonia.Controls;
using Avalonia.Media;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class ObjectSnapSettings : UserControl
{
	public ObjectSnapSettings() => InitializeComponent();

	internal Color CanvasBackground
	{
		set
		{
			cpSnapPointColor.CanvasBackground = value;
			cpAcquiredSnapPointColor.CanvasBackground = value;
			cpTrackLineColor.CanvasBackground = value;
		}
	}
}
