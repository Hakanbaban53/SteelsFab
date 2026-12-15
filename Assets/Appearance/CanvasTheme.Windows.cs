using System.Windows.Media;
using DrawingColor = Avalonia.Media.Color;

namespace SteelsCAM.CadCam;

public static partial class CanvasTheme
{
	public static Color Sheet(Color background)
	{
		var drawingColor = ToDrawingColor(background);
		var sheet = Sheet(drawingColor);
		return sheet == drawingColor ? background : ToWpfColor(sheet);
	}

	public static Color Ink(Color configured, Color background)
	{
		var drawingColor = ToDrawingColor(configured);
		var ink = Ink(drawingColor, ToDrawingColor(background));
		return ink == drawingColor ? configured : ToWpfColor(ink);
	}

	internal static DrawingColor ToDrawingColor(Color color) => DrawingColor.FromArgb(color.A, color.R, color.G, color.B);

	internal static Color ToWpfColor(DrawingColor color) => Color.FromArgb(color.A, color.R, color.G, color.B);
}
