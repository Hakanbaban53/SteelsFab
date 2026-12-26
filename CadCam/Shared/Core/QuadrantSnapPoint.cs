namespace SteelsFab.CadCam.Shared.Core
{
    internal class QuadrantSnapPoint : SnapPointBase
    {
        public QuadrantSnapPoint(IDrawObject idrawObject0, UnitPoint snapPoint)
            : base(idrawObject0, snapPoint)
        {
            Type = CommonEnums.SnapPointType.QuadrantSnapPoint;
            SetText("QuadrantSnapPoint");
        }

    }
}
