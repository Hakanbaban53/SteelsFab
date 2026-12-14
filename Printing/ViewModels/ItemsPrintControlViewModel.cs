using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.Printing.Paginators;
using SteelsCAM.Printing.Utils;
using SteelsCAM.Printing.Views;
using Unity;

namespace SteelsCAM.Printing.ViewModels;

public class ItemsPrintControlViewModel : PrintControlViewModel, IItemsPrintControlViewModel, IPrintControlViewModel, IViewModel
{
	public List<double> ColumnsWidths { get; set; }

	public List<double> RowHeights { get; set; }

	public PrintTableDefination PrintTableDefination { get; set; }

	public ItemsPrintControlViewModel(PrintControlView view, IUnityContainer unityContainer)
		: base(view, unityContainer)
	{
	}

	protected override void CreatePaginator(DrawingVisual visual, Thickness margin, Size printSize)
	{
		Paginator = new ItemsPaginator(visual, printSize, margin, PrintTableDefination);
	}
}
