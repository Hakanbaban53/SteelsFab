namespace SteelsCAM.CadCam;

public class PerpendicularSnapPoint : SnapPointBase
{
	public PerpendicularSnapPoint(ICanvas icanvas_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
		: base(icanvas_0, idrawObject_0, unitPoint_0)
	{
		Type = CommonEnums.SnapPointType.PerpendicularSnapPoint;
		SetText("PerpendicularSnapPoint");
	}

	public override void DrawGeometry(ICanvas canvas)
	{
		DrawSnapPointGeometry(canvas, Type);
	}
}
