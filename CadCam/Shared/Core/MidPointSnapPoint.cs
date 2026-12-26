namespace SteelsFab.CadCam.Shared.Core
{
    internal class MidPointSnapPoint : SnapPointBase
    {
        public MidPointSnapPoint(IDrawObject drawObject, UnitPoint snapPoint)
            : base(drawObject, snapPoint)
        {
            Type = CommonEnums.SnapPointType.MidPointSnapPoint;
            SetText("MidPointSnapPoint");
        }

    }
}
