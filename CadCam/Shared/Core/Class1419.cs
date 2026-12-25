using SteelsFab.CadCam.Shared.Core;


internal class Class1419 : SnapPointBase
{
    public Class1419(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
        : base(idrawObject_0, unitPoint_0)
    {
        Type = CommonEnums.SnapPointType.NodeSnapPoint;
        SetText("NodeSnapPoint");
    }

}
