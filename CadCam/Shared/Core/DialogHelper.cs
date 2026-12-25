using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System.Threading.Tasks;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class DialogHelper
    {
        public static T? GetDialogInput<T>(T gparam0, string? string0 = null) where T : class
        {
            FrmInputDialog frmInputDialog = new()
            {
                SelectedObject = gparam0
            };
            FrmInputDialog frmInputDialog2 = frmInputDialog;
            if (!string.IsNullOrEmpty(string0))
            {
                frmInputDialog2.Title = string0;
            }
            _ = frmInputDialog2.ShowModal();
            return frmInputDialog2.IsOkClicked ? (T)frmInputDialog2.SelectedObject : null;
        }

        public static T? GetDialogInputV2<T>(T gparam0, bool bool0 = true, string? string0 = null,
            Avalonia.Controls.Window? owner = null) where T : class
        {
            DrawingInputWindow frmInputDialogV = new(gparam0, bool0, gparam0 is NewSheetInputParam);
            ApplyDialogResources(frmInputDialogV, "frminputdialogv2");
            if (!string.IsNullOrEmpty(string0))
            {
                frmInputDialogV.Title = string0;
            }
            if (owner == null)
            {
                ShowAvaloniaDialog(null, frmInputDialogV);
            }
            else
            {
                ShowOwnedAvaloniaDialog(owner, frmInputDialogV);
            }

            return frmInputDialogV.Accepted ? gparam0 : null;
        }

        internal static Task<string?> SelectDirectoryAsync(Avalonia.Controls.Window owner, string title,
            string? initialDirectory, bool allowNewFolder = true)
        {
            FolderSelectionDialog dialog = new(title, initialDirectory, allowNewFolder);
            FitToWorkingArea(owner, dialog);
            return dialog.ShowDialog<string?>(owner);
        }
    }
}
