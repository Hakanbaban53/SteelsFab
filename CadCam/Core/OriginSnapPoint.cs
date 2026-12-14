namespace SteelsCAM.CadCam;

public class OriginSnapPoint : SnapPointBase
{
	public OriginSnapPoint(ICanvas icanvas_0, UnitPoint unitPoint_0)
		: base(icanvas_0, null, unitPoint_0)
	{
		Type = CommonEnums.SnapPointType.OriginSnapPoint;
		SetText("OriginSnapPoint");
	}

	public override void DrawGeometry(ICanvas canvas)
	{
		DrawSnapPointGeometry(canvas, Type);
	}

	public void DrawGeometry(CommonEnums.eDrawingColorType eDrawingColorType_0, ICanvas icanvas_0, bool bool_1)
	{
		DrawSnapPointGeometry(Type, eDrawingColorType_0, bool_1: true, bool_1, icanvas_0);
	}
}
