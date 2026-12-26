namespace SteelsFab.CadCam.Shared.Core
{
    internal class InsertionSnapPoint : SnapPointBase
    {
        public InsertionSnapPoint(IDrawObject drawObject, UnitPoint snapPoint)
            : base(drawObject, snapPoint)
        {
            Type = CommonEnums.SnapPointType.InsertionSnapPoint;
        }

    }
}
