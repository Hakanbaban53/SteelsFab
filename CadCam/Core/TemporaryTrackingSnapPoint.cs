namespace SteelsCAM.CadCam;

public class TemporaryTrackingSnapPoint : SnapPointBase
{
	public TemporaryTrackingSnapPoint(ICanvas icanvas_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
		: base(icanvas_0, idrawObject_0, unitPoint_0)
	{
		Type = CommonEnums.SnapPointType.TemporaryTrackSnapPoint;
	}

	public TemporaryTrackingSnapPoint(ICanvas icanvas_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0, CommonEnums.SnapPointType snapPointType_1)
		: base(icanvas_0, idrawObject_0, unitPoint_0)
	{
		Type = snapPointType_1;
	}

	public override void DrawGeometry(ICanvas canvas)
	{
		DrawSnapPointGeometry(canvas, Type);
	}
}
