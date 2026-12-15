using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam;
using SteelsCAM.Data;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.Desktop;

public partial class WelcomeDialog : Window
{
	public WelcomeDialog()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "newfeaturesdialog");
		tblkTitle.Text = ProductIdentity.DisplayVersion;
	}

	private void method_1(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void OpenReleaseNotes(object sender, RoutedEventArgs e)
	{
		string releaseNotesUrl = ProductIdentity.RepositoryUrl;
		Process.Start(new ProcessStartInfo(releaseNotesUrl) { UseShellExecute = true });
		e.Handled = true;
	}

	private void method_3(object sender, RoutedEventArgs e)
	{
		string helpFilePath = Common.GetHelpFilePath();
		if (System.IO.File.Exists(helpFilePath))
		{
			Process.Start(new ProcessStartInfo(helpFilePath) { UseShellExecute = true });
		}
		else
		{
			DialogHelper.ShowMessage(null, SteelsCAM.Localization.LocalizedText.Get("MainWindow.TutorialsUnavailable"), "Not Available", MessageBoxButtons.Ok, MessageBoxIcon.Information);
		}
	}
}
