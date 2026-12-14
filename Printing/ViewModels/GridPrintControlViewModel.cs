using System.Windows;
using System.Windows.Media;
using SteelsCAM.Printing.Paginators;
using SteelsCAM.Printing.Views;
using Unity;

namespace SteelsCAM.Printing.ViewModels;

public class GridPrintControlViewModel : ItemsPrintControlViewModel, IGridPrintControlViewModel, IItemsPrintControlViewModel, IPrintControlViewModel, IViewModel
{
	public GridPrintControlViewModel(PrintControlView view, IUnityContainer unityContainer)
		: base(view, unityContainer)
	{
	}

	protected override void CreatePaginator(DrawingVisual visual, Thickness margin, Size printSize)
	{
		Paginator = new DataGridPaginator(visual, printSize, margin, PrintTableDefination);
	}
}
