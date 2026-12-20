using System.Threading.Tasks;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.CadCam
{
    public partial class DialogHelper
    {
        public static T GetDialogInput<T>(T gparam_0, string string_0 = null) where T : class
        {
            FrmInputDialog frmInputDialog = new();
            frmInputDialog.SelectedObject = gparam_0;
            FrmInputDialog frmInputDialog2 = frmInputDialog;
            if (!string.IsNullOrEmpty(string_0))
            {
                frmInputDialog2.Title = string_0;
            }
            frmInputDialog2.ShowModal();
            if (frmInputDialog2.IsOkClicked)
            {
                return (T)frmInputDialog2.SelectedObject;
            }
            return null;
        }

        public static T GetDialogInputV2<T>(T gparam_0, bool bool_0 = true, string string_0 = null,
            Avalonia.Controls.Window owner = null) where T : class
        {
            DrawingInputWindow frmInputDialogV = new(gparam_0, bool_0, gparam_0 is NewSheetInputParam);
            ApplyDialogResources(frmInputDialogV, "frminputdialogv2");
            if (!string.IsNullOrEmpty(string_0))
            {
                frmInputDialogV.Title = string_0;
            }
            if (owner == null)
            {
                ShowAvaloniaDialog(null, frmInputDialogV);
            }
            else
            {
                ShowOwnedAvaloniaDialog(owner, frmInputDialogV);
            }

            return frmInputDialogV.Accepted ? gparam_0 : null;
        }

        internal static Task<string> SelectDirectoryAsync(Avalonia.Controls.Window owner, string title,
            string initialDirectory, bool allowNewFolder = true)
        {
            FolderSelectionDialog dialog = new(title, initialDirectory, allowNewFolder);
            FitToWorkingArea(owner, dialog);
            return dialog.ShowDialog<string>(owner);
        }
    }
}
