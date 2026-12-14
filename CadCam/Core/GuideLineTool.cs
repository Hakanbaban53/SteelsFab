using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam;

public class GuideLineTool : LineTool
{
	public GuideLineTool()
	{
	}

	private GuideLineTool(LineParameter lineParameter_0)
	{
		ShapeParam = new LineParameter(lineParameter_0);
	}

	private GuideLineTool(UnitPoint unitPoint_0)
	{
		ShapeParam = new LineParameter(unitPoint_0, UnitPoint.Empty);
	}

	public static GuideLineTool GetGuideLine(LineParameter lineParameter_0)
	{
		GuideLineTool guideLineTool = new GuideLineTool(lineParameter_0);
		lineParameter_0.CloneExtraPropertiesTo(guideLineTool.LineParam);
		return guideLineTool;
	}

	public override void Draw(ICanvas canvas)
	{
		if (!ShapeParam.HasEmptyPoint)
		{
			DrawShape(CommonEnums.eDrawingColorType.GuideLineColor, canvas);
		}
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		SteelsCAM.CadCam.WPFCanvas.Display.DrawLine(LineParam.StartPoint.DrawingPoint, LineParam.EndPoint.DrawingPoint, colorType);
	}

	public override void DrawDx(RenderTargetD2D target, ICanvas canvas)
	{
		if (!ShapeParam.HasEmptyPoint)
		{
			DrawShapeDx(target, canvas, target.DisplayBrush.GuideLineBrush, null, target.StrokeWidth);
		}
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		SteelsCAM.CadCam.Directx2D.Display.Instance.DrawLine(target, lineBrush, strokeStyle, strokeWidth, LineParam.StartPoint, LineParam.EndPoint);
	}

	public override bool IsGuideObject()
	{
		return true;
	}
}
