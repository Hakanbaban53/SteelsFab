namespace SteelsFab.CadCam.Shared.Core
{
    internal class DivisionSnapPoint : SnapPointBase
    {
        public DivisionSnapPoint(IDrawObject idrawObject0, UnitPoint snapPoint)
            : base(idrawObject0, snapPoint)
        {
            Type = CommonEnums.SnapPointType.DivisionSnapPoint;
            SetText("DivisionSnapPoint");
        }
    }
}
