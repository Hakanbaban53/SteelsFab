using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System.Threading.Tasks;
using System.Diagnostics.CodeAnalysis;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class DialogHelper
    {
        public static T? GetDialogInput<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] T>(T input, string? title = null) where T : class
        {
            EditorMetadata.Register<T>();
            FrmInputDialog frmInputDialog = new()
            {
                SelectedObject = input
            };
            FrmInputDialog dialog = frmInputDialog;
            if (!string.IsNullOrEmpty(title))
            {
                dialog.Title = title;
            }
            _ = dialog.ShowModal();
            return dialog.IsOkClicked ? (T)dialog.SelectedObject : null;
        }

        public static T? GetDialogInputV2<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] T>(T input, bool showDescription = true, string? title = null,
            Avalonia.Controls.Window? owner = null) where T : class
        {
            EditorMetadata.Register<T>();
            DrawingInputWindow frmInputDialogV = new(input, showDescription, input is NewSheetInputParam);
            ApplyDialogResources(frmInputDialogV, "frminputdialogv2");
            if (!string.IsNullOrEmpty(title))
            {
                frmInputDialogV.Title = title;
            }
            if (owner == null)
            {
                ShowAvaloniaDialog(null, frmInputDialogV);
            }
            else
            {
                ShowOwnedAvaloniaDialog(owner, frmInputDialogV);
            }

            return frmInputDialogV.Accepted ? input : null;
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
