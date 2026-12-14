namespace SteelsCAM.CadCam;

public class CenterSnapPoint : SnapPointBase
{
	public CenterSnapPoint(ICanvas icanvas_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
		: base(icanvas_0, idrawObject_0, unitPoint_0)
	{
		Type = CommonEnums.SnapPointType.CenterSnapPoint;
		SetText("CenterSnapPoint");
	}

	public override void DrawGeometry(ICanvas canvas)
	{
		DrawSnapPointGeometry(canvas, Type);
	}
}
