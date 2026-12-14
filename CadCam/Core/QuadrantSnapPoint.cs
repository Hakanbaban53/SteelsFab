namespace SteelsCAM.CadCam;

public class QuadrantSnapPoint : SnapPointBase
{
	public QuadrantSnapPoint(ICanvas icanvas_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
		: base(icanvas_0, idrawObject_0, unitPoint_0)
	{
		Type = CommonEnums.SnapPointType.QuadrantSnapPoint;
		SetText("QuadrantSnapPoint");
	}

	public override void DrawGeometry(ICanvas canvas)
	{
		DrawSnapPointGeometry(canvas, Type);
	}
}
