using System.Windows;
using System.Windows.Media;
using SteelsCAM.Printing.Paginators;
using SteelsCAM.Printing.Views;
using Unity;

namespace SteelsCAM.Printing.ViewModels;

public class DataTablePrintControlViewModel : ItemsPrintControlViewModel, IDataTablePrintControlViewModel, IItemsPrintControlViewModel, IPrintControlViewModel, IViewModel
{
	public DataTablePrintControlViewModel(PrintControlView view, IUnityContainer unityContainer)
		: base(view, unityContainer)
	{
	}

	protected override void CreatePaginator(DrawingVisual visual, Thickness margin, Size printSize)
	{
		Paginator = new DataTablePaginator(visual, printSize, margin, PrintTableDefination);
	}
}
