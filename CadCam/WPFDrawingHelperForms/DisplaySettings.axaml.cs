using System.Linq;
using Avalonia.Controls;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class DisplaySettings : UserControl
{
	public DisplaySettings()
	{
		InitializeComponent();

		var pickers = canvasColors.Children.OfType<CanvasColorPicker>().ToArray();
		void RefreshColorPreviews()
		{
			foreach (var picker in pickers)
				picker.CanvasBackground = cpBGColor.Color;
		}

		cpBGColor.ColorChanged += (_, _) => RefreshColorPreviews();
		RefreshColorPreviews();
	}
}
