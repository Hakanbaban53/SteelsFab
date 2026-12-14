using System.Windows;
using System.Windows.Controls;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class PropertyGridHelper
{
	internal static void SetLabelHighlighted(FrameworkElement element, bool highlighted)
	{
		if (element is not TextBlock label)
		{
			return;
		}
		if (highlighted)
		{
			label.SetResourceReference(TextBlock.BackgroundProperty, "ThemeSelected");
			label.SetResourceReference(TextBlock.ForegroundProperty, "ThemeText");
		}
		else
		{
			label.ClearValue(TextBlock.BackgroundProperty);
			label.ClearValue(TextBlock.ForegroundProperty);
		}
	}
}
