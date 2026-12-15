using Avalonia.Controls;
using System.Windows.Media;
using SteelsCAM.Printing.ViewModels;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.Printing.Utils;

public static class PrintControlFactory
{
	public static Window Create(DrawingVisual drawingVisual)
	{
		return new PrintControlViewModel(new PrintControlView())
		{
			DrawingVisual = drawingVisual
		}.CreatePrintPreviewWindow();
	}
}
