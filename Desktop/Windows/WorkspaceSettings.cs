using System;
using System.Threading.Tasks;
using SteelsCAM.CadCam;
using SteelsCAM.CadCam.DrawingDialogs;

namespace SteelsCAM.Desktop;

public partial class MainWorkspace
{
	private async Task OpenOptions(UcOptionDialog options, string titleKey, bool autosave = false)
	{
		if (OwnerWindow is { } owner)
		{
			var dialog = new FrmOptionDialog(options, autosave, options.IsJobPreparation ? titleKey : "Settings");
			DialogHelper.FitToWorkingArea(owner, dialog);
			await dialog.ShowDialog(owner);
			return;
		}

		options.SetLanguangeDictionary();
		options.UseTouchLayout();
		options.PresentOptionMessage = ShowWorkspaceMessage;
		if (options.IsJobPreparation)
		{
			options.SelectJobStock = SelectCamStockSheet;
			options.ImportJobSheet = async import => await ImportCamSheet(options, import);
		}
		options.ConfirmLeadSpacing = async () =>
		{
			var warning = new LeadSpacingWarning();
			await ShowWorkspaceDialog(warning, warning.Title, handler => warning.Finished += handler,
				warning.FocusCancel, width: 450, compact: true);
			return warning.Confirmed;
		};
		Action finish = null;
		void Close() => finish?.Invoke();
		options.CloseWindowHandler += Close;
		try
		{
			await ShowWorkspaceDialog(options, FindText(titleKey), handler => finish = handler,
				null, width: autosave ? 960 : 700, titleResource: titleKey);
			if (!options.FinishAutosaveWorkspace())
				options.RevertLanguageSelection();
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
