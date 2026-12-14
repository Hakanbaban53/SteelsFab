using System.Windows.Media;
using DrawingColor = Avalonia.Media.Color;

namespace SteelsCAM.CadCam;

public static partial class CanvasTheme
{
	public static Color Background(Configuration configuration) => Background(configuration.BackgroundColor, AppTheme.IsDark);

	public static Color Background(Color configured, bool dark)
	{
		var drawingColor = ToDrawingColor(configured);
		var background = Background(drawingColor, dark);
		return background == drawingColor ? configured : ToWpfColor(background);
	}

	public static SolidColorBrush BackgroundBrush(Configuration configuration) => new(Background(configuration));

	public static Color Sheet(Color background)
	{
		var drawingColor = ToDrawingColor(background);
		var sheet = Sheet(drawingColor);
		return sheet == drawingColor ? background : ToWpfColor(sheet);
	}

	public static SolidColorBrush SheetBrush(Configuration configuration) => new(Sheet(Background(configuration)));

	public static Color Ink(Color configured, Configuration configuration) => Ink(configured, Background(configuration));

	public static Color Ink(Color configured, Color background)
	{
		var drawingColor = ToDrawingColor(configured);
		var ink = Ink(drawingColor, ToDrawingColor(background));
		return ink == drawingColor ? configured : ToWpfColor(ink);
	}

	public static double Contrast(Color first, Color second) => Contrast(ToDrawingColor(first), ToDrawingColor(second));

	internal static DrawingColor ToDrawingColor(Color color) => DrawingColor.FromArgb(color.A, color.R, color.G, color.B);

	private static Color ToWpfColor(DrawingColor color) => Color.FromArgb(color.A, color.R, color.G, color.B);
}
