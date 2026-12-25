namespace SteelsFab.CadCam.Shared.Core
{
    internal class MidPointSnapPoint : SnapPointBase
    {
        public MidPointSnapPoint(IDrawObject idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.MidPointSnapPoint;
            SetText("MidPointSnapPoint");
        }

    }
}
