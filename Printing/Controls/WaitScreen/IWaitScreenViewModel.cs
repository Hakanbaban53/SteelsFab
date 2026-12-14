using SteelsCAM.Printing.ViewModels;

namespace SteelsCAM.Printing.Controls.WaitScreen;

public interface IWaitScreenViewModel : IViewModel
{
	string Message { get; set; }

	bool Hide();

	bool Show();

	bool Show(string message);

	bool Show(string message, bool disableParent);

	void HideNow();
}
