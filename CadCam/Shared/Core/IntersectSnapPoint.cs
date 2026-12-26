namespace SteelsFab.CadCam.Shared.Core
{
    internal class IntersectSnapPoint : SnapPointBase
    {
        public IntersectSnapPoint(IDrawObject? idrawObject0, UnitPoint unitPoint)
            : base(idrawObject0, unitPoint)
        {
            Type = CommonEnums.SnapPointType.IntersectSnapPoint;
            SetText("IntersectSnapPoint");
        }

    }
}
