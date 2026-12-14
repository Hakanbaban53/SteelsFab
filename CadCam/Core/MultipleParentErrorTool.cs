using SteelsCAM.CadCam.Directx2D;

namespace SteelsCAM.CadCam;

public class MultipleParentErrorTool : ErrorToolV7
{
	public MultipleParentErrorParameter MultipleParentErrorParameter => (MultipleParentErrorParameter)ShapeParam;

	private MultipleParentErrorTool(MultipleParentErrorParameter multipleParentErrorParameter_0)
		: base(ErrorToolType.MultipleParent, multipleParentErrorParameter_0)
	{
	}

	public static MultipleParentErrorTool GetErrorTool(MultipleParentErrorParameter multipleParentErrorParameter_0)
	{
		return new MultipleParentErrorTool(multipleParentErrorParameter_0);
	}

	public override void DrawShape(CommonEnums.eDrawingColorType colorType, ICanvas canvas)
	{
		if (MultipleParentErrorParameter == null || MultipleParentErrorParameter.ErrorDrawingObjects.IsNullOrEmpty())
		{
			return;
		}
		foreach (IDrawObject errorDrawingObject in MultipleParentErrorParameter.ErrorDrawingObjects)
		{
			errorDrawingObject.DrawShape(CommonEnums.eDrawingColorType.ErrorColor, canvas);
		}
	}

	public override void DrawShapeDx(RenderTargetD2D target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
	{
		if (MultipleParentErrorParameter == null || MultipleParentErrorParameter.ErrorDrawingObjects.IsNullOrEmpty())
		{
			return;
		}
		foreach (IDrawObject errorDrawingObject in MultipleParentErrorParameter.ErrorDrawingObjects)
		{
			errorDrawingObject.DrawShapeDx(target, canvas, target.DisplayBrush.ErrorBrush, strokeStyle, strokeWidth);
		}
	}

	protected override IDrawObject CloneMembers()
	{
		return new MultipleParentErrorTool(MultipleParentErrorParameter.CloneParameter() as MultipleParentErrorParameter);
	}
}
