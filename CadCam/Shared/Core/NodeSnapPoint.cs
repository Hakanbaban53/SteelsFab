using SteelsFab.CadCam.Shared.Core;


internal class NodeSnapPoint : SnapPointBase
{
    public NodeSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
        : base(idrawObject_0, unitPoint_0)
    {
        Type = CommonEnums.SnapPointType.NodeSnapPoint;
        SetText("NodeSnapPoint");
    }

}
