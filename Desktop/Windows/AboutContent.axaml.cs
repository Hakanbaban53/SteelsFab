using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using SteelsCAM.CadCam;
using SteelsCAM.Data;

namespace SteelsCAM.Desktop
{
    internal partial class AboutContent : UserControl
    {
        internal event Action Finished;
        internal string Title => (string)Resources["AboutSteelsCAM"];

        public AboutContent()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "about");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            CopyrightText.IsVisible = !string.IsNullOrWhiteSpace(ProductIdentity.Copyright);

            if (Uri.TryCreate(ProductIdentity.RepositoryUrl, UriKind.Absolute, out Uri repository)
                && repository.Scheme == Uri.UriSchemeHttps)
            {
                RepositoryLink.NavigateUri = repository;
                RepositoryLink.IsVisible = true;
            }
        }

        internal void FocusCloseButton()
        {
            _ = CloseButton.Focus();
        }

        private void CloseDialog(object sender, RoutedEventArgs e)
        {
            Finished?.Invoke();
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
}
