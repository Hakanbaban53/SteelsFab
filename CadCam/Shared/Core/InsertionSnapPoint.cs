namespace SteelsFab.CadCam.Shared.Core
{
    internal class InsertionSnapPoint : SnapPointBase
    {
        public InsertionSnapPoint(IDrawObject idrawObject0, UnitPoint snapPoint)
            : base(idrawObject0, snapPoint)
        {
            Type = CommonEnums.SnapPointType.InsertionSnapPoint;
        }

    }
}
