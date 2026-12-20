using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.Desktop
{
    public partial class MainWorkspace
    {
        private async Task OpenMaterialManagement()
        {
            MaterialManagement form = new();
            form.PresentConsumableCosts = () => OpenConsumableCosts(TopLevel.GetTopLevel(form) as Window);
            try
            {
                if (OwnerWindow is { } owner)
                {
                    MaterialManagementWindow window = new(form);
                    DialogHelper.FitToWorkingArea(owner, window);
                    await window.ShowDialog(owner).ConfigureAwait(false);
                }
                else
                {
                    form.PresentMessage = ShowWorkspaceMessage;
                    form.UseTouchLayout();
                    await ShowWorkspaceDialog(form, form.Title, handler => form.Finished += handler,
                        focus: null, width: 1120).ConfigureAwait(false);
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
                FrmConsumableCostManagment window = new(form);
                DialogHelper.FitToWorkingArea(owner, window);
                await window.ShowDialog(owner).ConfigureAwait(false);
                return;
            }

            form.Classes.Add("touch");
            await ShowWorkspaceDialog(form, form.Title, handler => form.Finished += handler,
                form.FocusCurrency, width: 430, compact: true).ConfigureAwait(false);
        }

        private async Task OpenOptions(UcOptionDialog options, string titleKey, bool autosave = false)
        {
            if (OwnerWindow is { } owner)
            {
                FrmOptionDialog dialog = new(options, autosave, options.IsJobPreparation ? titleKey : "Settings");
                DialogHelper.FitToWorkingArea(owner, dialog);
                await dialog.ShowDialog(owner).ConfigureAwait(false);
                return;
            }

            options.SetLanguangeDictionary();
            options.UseTouchLayout();
            options.PresentOptionMessage = ShowWorkspaceMessage;
            if (options.IsJobPreparation)
            {
                options.SelectJobStock = SelectCamStockSheet;
                options.ImportJobSheet = async import => await ImportCamSheet(options, import).ConfigureAwait(false);
            }
            options.ConfirmLeadSpacing = async () =>
            {
                LeadSpacingWarning warning = new();
                await ShowWorkspaceDialog(warning, warning.Title, handler => warning.Finished += handler,
                    warning.FocusCancel, width: 450, compact: true).ConfigureAwait(false);
                return warning.Confirmed;
            };
            Action finish = null;
            void Close()
            {
                finish?.Invoke();
            }

            options.CloseWindowHandler += Close;
            try
            {
                await ShowWorkspaceDialog(options, FindText(titleKey), handler => finish = handler,
                    null, width: autosave ? 960 : 700, titleResource: titleKey).ConfigureAwait(false);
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
