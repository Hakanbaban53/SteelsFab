using Avalonia.Controls;
using SteelsCAM.CadCam;

namespace SteelsCAM.Desktop;

public partial class About : Window
{
	public About()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "about");
		var content = new AboutContent();
		FlowDirection = content.FlowDirection;
		Content = content;
		content.Finished += Close;
	}
}
