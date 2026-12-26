namespace SteelsFab.CadCam.Shared.Core
{
    internal class OriginSnapPoint : SnapPointBase
    {
        public OriginSnapPoint(UnitPoint snapPoint)
            : base(null, snapPoint)
        {
            Type = CommonEnums.SnapPointType.OriginSnapPoint;
            SetText("OriginSnapPoint");
        }


    }
}
