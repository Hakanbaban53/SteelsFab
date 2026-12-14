namespace SteelsCAM.Printing.ViewModels;

public interface IPrintControlViewModel : IViewModel
{
	bool CanScale { get; set; }

	void ShowPrintPreview();
}
