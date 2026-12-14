using SteelsCAM.Printing.ViewModels;

namespace SteelsCAM.Printing.Views;

public interface IView
{
	IViewModel ViewModel { set; }
}
