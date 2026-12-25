namespace SteelsFab.CadCam.Shared.Core
{
    internal class IntersectSnapPoint : SnapPointBase
    {
        public IntersectSnapPoint(IDrawObject? idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.IntersectSnapPoint;
            SetText("IntersectSnapPoint");
        }

    }
}
