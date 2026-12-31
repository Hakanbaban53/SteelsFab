using System.Threading.Tasks;
using System.Globalization;
using System.IO;
using Avalonia.Controls;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Commands;
using SteelsFab.Localization;

namespace SteelsFab.Desktop.Windows
{
    internal partial class MainWindow
    {
        internal async Task OpenAssociatedNestFile(string path)
        {
            if (WindowState == WindowState.Minimized)
            {
                WindowState = WindowState.Normal;
            }
            Activate();
            await workspace.OpenAssociatedNestFile(path).ConfigureAwait(true);
        }
    }

    internal sealed partial class MainWorkspace
    {
        internal async Task OpenAssociatedNestFile(string path)
        {
            await InitialDrawingOpened.ConfigureAwait(true);
            if (!NestFileActivation.IsNestFile(path))
            {
                return;
            }
            if (IsCamBusy || busyIndicatorManager?.IsBusy == true || cadBeforeCorrection != null)
            {
                await ShowCamJobMessage(string.Format(CultureInfo.CurrentCulture,
                    LocalizedText.Get("Drawing.NestingOpenFailed")!, Path.GetFileName(path)),
                    CommonFunction.GetUIMessage("OPEN_NESTING_CAPTION"),
                    CommonEnums.MessageBoxIcon.Warning).ConfigureAwait(true);
                return;
            }

            // Opening a sheet can change the shared CAM configuration. Use the same
            // save/cancel guard as New/Open before doing anything to the current job.
            if (!await ConfirmNewCamJob().ConfigureAwait(true))
            {
                return;
            }
            await OpenStartupFile(path).ConfigureAwait(true);
        }
    }
}
