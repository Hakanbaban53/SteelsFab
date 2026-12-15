using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using DisplayColors = SteelsCAM.CadCam.Directx2D.DisplayColors;

namespace SteelsCAM.CadCam;

public class DrawUtils
{
	public static void DrawNode(ICanvas icanvas_0, UnitPoint unitPoint_0)
	{
		RectangleF rectangleF = new RectangleF(new PointF(unitPoint_0.Point), new SizeF(0.0, 0.0));
		rectangleF.Inflate(5.0, 5.0);
		Display.DrawFixedSizeRect(rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height, CanvasTheme.ToWpfColor(DisplayColors.DefaultNodePointBorderColor));
	}

	public static void QuickDrawNode(ICanvas icanvas_0, UnitPoint unitPoint_0)
	{
		RectangleF rectangleF = new RectangleF(new PointF(unitPoint_0.Point), new SizeF(0.0, 0.0));
		rectangleF.Inflate(5.0, 5.0);
		Display.DrawFixedSizeRect(rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height, CanvasTheme.ToWpfColor(DisplayColors.DefaultNodePointBorderColor));
	}
}
