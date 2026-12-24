namespace SteelsCAM.CadCam.Shared.Core
{
    internal class OriginSnapPoint : SnapPointBase
    {
        public OriginSnapPoint(UnitPoint unitPoint0)
            : base(null, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.OriginSnapPoint;
            SetText("OriginSnapPoint");
        }


    }
}
