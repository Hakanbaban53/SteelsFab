using System.Windows;
using System.Windows.Media;
using SteelsCAM.Printing.Utils;

namespace SteelsCAM.Printing.Paginators;

public class DataTablePaginator : ItemsPaginator
{
	public DataTablePaginator(DrawingVisual source, Size printSize, Thickness pageMargins, PrintTableDefination printTableDefination)
		: base(source, printSize, pageMargins, printTableDefination)
	{
	}

	protected override int GetHorizontalPageCount()
	{
		int num = 0;
		double num2 = 0.0;
		double item = 0.0;
		int num3 = 0;
		for (int i = 0; i < PrintTableDefination.ColumnWidths.Count; i++)
		{
			item = num2 + PrintTableDefination.ColumnWidths[i];
			if (num2 + PrintTableDefination.ColumnWidths[i] <= PrintablePageWidth)
			{
				num2 += PrintTableDefination.ColumnWidths[i];
				num3++;
				continue;
			}
			num++;
			ColumnCount.Add(num3);
			AdjustedPageWidths.Add(num2);
			num3 = 0;
			num2 = 0.0;
			i--;
		}
		ColumnCount.Add(num3);
		AdjustedPageWidths.Add(item);
		return num + 1;
	}

	protected override double GetPageWidth(int pageNumber)
	{
		return AdjustedPageWidths[pageNumber];
	}
}
