namespace SteelsFab.CadCam.Shared.Core
{
    internal class NearestSnapPoint : SnapPointBase
    {
        public NearestSnapPoint(IDrawObject idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.NearestSnapPoint;
            SetText("NearestSnapPoint");
        }

    }
}
