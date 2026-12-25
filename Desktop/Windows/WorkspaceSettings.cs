using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace SteelsFab.Desktop.Windows
{
    internal sealed partial class MainWorkspace
    {
        private async Task OpenMaterialManagement()
        {
            MaterialManagement form = new();
            form.PresentConsumableCosts = () => OpenConsumableCosts((TopLevel.GetTopLevel(form) as Window)!);
            try
            {
                if (OwnerWindow is { } owner)
                {
                    MaterialManagementWindow window = new(form);
                    DialogHelper.FitToWorkingArea(owner, window);
                    await window.ShowDialog(owner).ConfigureAwait(true);
                }
                else
                {
                    form.PresentMessage = ShowWorkspaceMessage;
                    form.UseTouchLayout();
                    await ShowWorkspaceDialog(form, form.Title, handler => form.Finished += handler,
                        focus: null!, width: 1120).ConfigureAwait(true);
                }
            }
            finally
            {
                MaterialManagement.FinishSession();
            }
        }

        private async Task OpenConsumableCosts(Window owner)
        {
            ConsumableCostForm form = new();
            if (owner != null)
            {
                FrmConsumableCostManagement window = new(form);
                DialogHelper.FitToWorkingArea(owner, window);
                await window.ShowDialog(owner).ConfigureAwait(true);
                return;
            }

            form.Classes.Add("touch");
            await ShowWorkspaceDialog(form, form.Title, handler => form.Finished += handler,
                form.FocusCurrency, width: 430, compact: true).ConfigureAwait(true);
        }

        private async Task OpenOptions(UcOptionDialog options, string titleKey, bool autosave = false)
        {
            if (OwnerWindow is { } owner)
            {
                FrmOptionDialog dialog = new(options, autosave, options.IsJobPreparation ? titleKey : "Settings");
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(true);
                return;
            }

            options.SetLanguangeDictionary();
            options.UseTouchLayout();
            options.PresentOptionMessage = ShowWorkspaceMessage;
            if (options.IsJobPreparation)
            {
                options.SelectJobStock = SelectCamStockSheet;
                options.ImportJobSheet = async import => await ImportCamSheet(options, import).ConfigureAwait(true);
            }
            options.ConfirmLeadSpacing = async () =>
            {
                LeadSpacingWarning warning = new();
                await ShowWorkspaceDialog(warning, warning.Title, handler => warning.Finished += handler,
                    warning.FocusCancel, width: 450, compact: true).ConfigureAwait(true);
                return warning.Confirmed;
            };
            Action? finish = null;
            void Close()
            {
                finish?.Invoke();
            }

            options.CloseWindowHandler += Close;
            try
            {
                await ShowWorkspaceDialog(options, FindText(titleKey), handler => finish = handler,
                    null!, width: autosave ? 960 : 700, titleResource: titleKey).ConfigureAwait(true);
                if (!options.FinishAutosaveWorkspace())
                {
                    options.RevertLanguageSelection();
                }
            }
            finally
            {
                options.CloseWindowHandler -= Close;
                options.SelectJobStock = null;
                options.ImportJobSheet = null;
                options.PresentOptionMessage = null;
                options.ConfirmLeadSpacing = null;
                options.Dispose();
            }
        }
    }
}
