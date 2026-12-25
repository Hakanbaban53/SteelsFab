using SteelsFab.CadCam.Shared.Core;
using Avalonia.Controls;
using SteelsFab.Data;

namespace SteelsFab.Desktop.Windows
{
    internal partial class UpdateWindow : Window
    {
        internal UpdateWindow(UpdateClient client, string target, AvailableUpdate? availableUpdate = null)
        {
            InitializeComponent();
            DialogHelper.ApplyDialogResources(this);
            UpdateContent content = new(client, target, availableUpdate);
            Content = content;
            Title = content.Title;
            FlowDirection = content.FlowDirection;
            content.Finished += Close;
            content.InstallRequested += UpdateInstalled;
            Closed += (_, _) =>
            {
                content.Finished -= Close;
                content.InstallRequested -= UpdateInstalled;
            };
        }

        private static void UpdateInstalled()
        {
            if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.Shutdown(0);
            }
        }
    }
}
