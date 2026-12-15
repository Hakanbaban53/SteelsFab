using System;
using System.Windows.Media;
using SteelsCAM.Printing.ViewModels;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.Printing.Utils;

public static class PrintControlFactory
{
	public static PrintControlViewModel Create(DrawingVisual drawingVisual, IntPtr ownerHandle)
	{
		return new PrintControlViewModel(new PrintControlView())
		{
			DrawingVisual = drawingVisual,
			PreviewOwnerHandle = ownerHandle
		};
	}
}
