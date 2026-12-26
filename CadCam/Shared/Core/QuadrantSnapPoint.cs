namespace SteelsFab.CadCam.Shared.Core
{
    internal class QuadrantSnapPoint : SnapPointBase
    {
        public QuadrantSnapPoint(IDrawObject drawObject, UnitPoint snapPoint)
            : base(drawObject, snapPoint)
        {
            Type = CommonEnums.SnapPointType.QuadrantSnapPoint;
            SetText("QuadrantSnapPoint");
        }

    }
}
