using System.Linq;
using Avalonia.Controls;
using SteelsCAM.Data.Storage;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam.DrawingDialogs;

public partial class DisplaySettings : UserControl
{
	public DisplaySettings()
	{
		InitializeComponent();
		RenderingMode = SceneRenderingPreference.Read();
		RefreshRenderingText();

		var pickers = canvasColors.Children.OfType<CanvasColorPicker>().ToArray();
		void RefreshColorPreviews()
		{
			foreach (var picker in pickers)
				picker.CanvasBackground = cpBGColor.Color;
		}

		cpBGColor.ColorChanged += (_, _) => RefreshColorPreviews();
		RefreshColorPreviews();
	}

	internal SceneRenderingMode RenderingMode
	{
		get => (SceneRenderingMode)cmbRendering3d.SelectedIndex;
		set => cmbRendering3d.SelectedIndex = (int)value;
	}

	internal void RefreshRenderingText()
	{
		rendering3dLabel.Text = LocalizedText.Get("Rendering3D.Mode");
		rendering3dRestart.Text = LocalizedText.Get("Rendering3D.Restart");
		foreach (var mode in System.Enum.GetValues<SceneRenderingMode>())
			((ComboBoxItem)cmbRendering3d.Items[(int)mode]).Content = LocalizedText.Get($"Rendering3D.{mode}");
	}
}
