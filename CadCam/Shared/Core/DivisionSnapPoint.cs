namespace SteelsFab.CadCam.Shared.Core
{
    internal class DivisionSnapPoint : SnapPointBase
    {
        public DivisionSnapPoint(IDrawObject drawObject, UnitPoint snapPoint)
            : base(drawObject, snapPoint)
        {
            Type = CommonEnums.SnapPointType.DivisionSnapPoint;
            SetText("DivisionSnapPoint");
        }
    }
}
