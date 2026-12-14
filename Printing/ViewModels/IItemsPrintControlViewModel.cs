using System.Collections.Generic;
using SteelsCAM.Printing.Utils;

namespace SteelsCAM.Printing.ViewModels;

public interface IItemsPrintControlViewModel : IPrintControlViewModel, IViewModel
{
	List<double> ColumnsWidths { get; set; }

	List<double> RowHeights { get; set; }

	PrintTableDefination PrintTableDefination { get; set; }
}
