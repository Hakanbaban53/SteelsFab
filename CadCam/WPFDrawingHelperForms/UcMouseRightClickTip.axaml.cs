using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcMouseRightClickTip : Window
{
	public UcMouseRightClickTip()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "ucmouserightclicktip");
	}

	public UcMouseRightClickTip(WPFCommonCanvas canvas) : this()
	{
		Closed += (_, _) => SavePreference(canvas);
	}

	private void btnClose_Click(object sender, RoutedEventArgs e) => Close();

	private void SavePreference(WPFCommonCanvas canvas)
	{
		var configuration = canvas.ConfigurationSettings;
		var showTip = chkDontShow.IsChecked != true;
		if (canvas is WPFCamCanvas)
		{
			if (configuration.CAMMouseRightClickTipShow == showTip)
			{
				return;
			}
			configuration.CAMMouseRightClickTipShow = showTip;
		}
		else
		{
			if (configuration.CADMouseRightClickTipShow == showTip)
			{
				return;
			}
			configuration.CADMouseRightClickTipShow = showTip;
		}
		Configuration.Save(configuration);
		Configuration.ReadAndUpdateLastJobConfig();
	}
}
