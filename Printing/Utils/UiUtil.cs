using System.Windows;
using System.Windows.Controls;

namespace SteelsCAM.Printing.Utils;

public class UiUtil
{
	public static void UpdateSize(FrameworkElement element, double availableWidth)
	{
		Viewbox viewbox = new Viewbox();
		viewbox.Child = element;
		Viewbox viewbox2 = viewbox;
		viewbox2.Measure(new Size(availableWidth, 2000.0));
		viewbox2.Arrange(new Rect(0.0, 0.0, availableWidth, 2000.0));
		viewbox2.UpdateLayout();
	}
}
