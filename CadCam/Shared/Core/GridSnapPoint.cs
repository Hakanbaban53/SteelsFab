namespace SteelsCAM.CadCam;

public class GridSnapPoint : SnapPointBase
{
	public GridSnapPoint(ICanvas icanvas_0, UnitPoint unitPoint_0)
		: base(icanvas_0, null, unitPoint_0)
	{
		Type = CommonEnums.SnapPointType.GridSnapPoint;
	}
}
