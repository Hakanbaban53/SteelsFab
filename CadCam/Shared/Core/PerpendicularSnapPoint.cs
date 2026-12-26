namespace SteelsFab.CadCam.Shared.Core
{
    internal class PerpendicularSnapPoint : SnapPointBase
    {
        public PerpendicularSnapPoint(IDrawObject idrawObject0, UnitPoint unitPoint)
            : base(idrawObject0, unitPoint)
        {
            Type = CommonEnums.SnapPointType.PerpendicularSnapPoint;
            SetText("PerpendicularSnapPoint");
        }

    }
}
