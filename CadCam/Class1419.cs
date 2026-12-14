using SteelsCAM.CadCam;

internal class Class1419 : SnapPointBase
{
	public Class1419(ICanvas icanvas_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
		: base(icanvas_0, idrawObject_0, unitPoint_0)
	{
		Type = CommonEnums.SnapPointType.NodeSnapPoint;
		SetText("NodeSnapPoint");
	}

	public override void DrawGeometry(ICanvas canvas)
	{
		DrawSnapPointGeometry(canvas, Type);
	}
}
