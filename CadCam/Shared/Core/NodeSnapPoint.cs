using SteelsFab.CadCam.Shared.Core;


internal class NodeSnapPoint : SnapPointBase
{
    public NodeSnapPoint(IDrawObject drawObject, UnitPoint point)
        : base(drawObject, point)
    {
        Type = CommonEnums.SnapPointType.NodeSnapPoint;
        SetText("NodeSnapPoint");
    }

}
