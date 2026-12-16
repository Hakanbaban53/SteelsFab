using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using SteelsCAM.CadCam;
using SteelsCAM.Data;

namespace SteelsCAM.Desktop;

public partial class About : Window
{
	private Uri repositoryUri;

	public About()
	{
		InitializeComponent();
		DialogHelper.ApplyDialogResources(this, "about");
		CopyrightText.IsVisible = !string.IsNullOrWhiteSpace(ProductIdentity.Copyright);

		if (Uri.TryCreate(ProductIdentity.RepositoryUrl, UriKind.Absolute, out Uri repository)
			&& repository.Scheme == Uri.UriSchemeHttps)
		{
			repositoryUri = repository;
			RepositoryLink.IsVisible = true;
		}
	}

	private void CloseDialog(object sender, RoutedEventArgs e) => Close();

	private void OpenRepository(object sender, RoutedEventArgs e)
	{
		e.Handled = true;
		Process.Start(new ProcessStartInfo(repositoryUri.AbsoluteUri) { UseShellExecute = true });
	}

	private void ShowHardwareInformation(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrEmpty(HardwareInformationText.Text))
		{
			return;
		}

		HardwareInformationText.Text = string.Join(Environment.NewLine,
			$"{RuntimeInformation.OSDescription} · {RuntimeInformation.OSArchitecture}",
			"",
			RuntimeInformation.FrameworkDescription,
			"",
			"CAD/CAM  Avalonia / Skia");
	}
}
