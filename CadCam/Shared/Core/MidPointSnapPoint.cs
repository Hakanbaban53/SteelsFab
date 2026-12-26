namespace SteelsFab.CadCam.Shared.Core
{
    internal class MidPointSnapPoint : SnapPointBase
    {
        public MidPointSnapPoint(IDrawObject idrawObject0, UnitPoint snapPoint)
            : base(idrawObject0, snapPoint)
        {
            Type = CommonEnums.SnapPointType.MidPointSnapPoint;
            SetText("MidPointSnapPoint");
        }

    }
}
