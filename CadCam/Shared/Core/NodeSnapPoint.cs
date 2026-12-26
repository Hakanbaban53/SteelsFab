using SteelsFab.CadCam.Shared.Core;


internal class NodeSnapPoint : SnapPointBase
{
    public NodeSnapPoint(IDrawObject drawObject, UnitPoint point4)
        : base(drawObject, point4)
    {
        Type = CommonEnums.SnapPointType.NodeSnapPoint;
        SetText("NodeSnapPoint");
    }

}
