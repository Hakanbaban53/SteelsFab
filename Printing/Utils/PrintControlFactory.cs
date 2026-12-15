using Avalonia.Controls;
using Avalonia.Media;
using SteelsCAM.Printing.ViewModels;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.Printing.Utils;

public static class PrintControlFactory
{
	public static Window Create(Drawing drawing)
	{
		return new PrintControlViewModel(new PrintControlView())
		{
			Drawing = drawing
		}.CreatePrintPreviewWindow();
	}
}
