using System.Windows;
using System.Windows.Input;
using SteelsCAM.Printing.Controls.WaitScreen;
using SteelsCAM.Printing.ViewModels;

namespace SteelsCAM.Printing.Controls.ProgressDialog;

public interface IProgressDialogViewModel : IWaitScreenViewModel, IViewModel
{
	string DialogTitle { get; set; }

	string CancelButtonCaption { get; set; }

	double MaxProgressValue { get; set; }

	double CurrentProgressValue { get; set; }

	Visibility CancelButtonVisibility { get; set; }

	ICommand CancelCommand { get; set; }

	void Initialize(ICommand cancelCommand, int maxProgressValue);
}
