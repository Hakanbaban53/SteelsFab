namespace SteelsCAM.CadCam
{
    public class OriginSnapPoint : SnapPointBase
    {
        public OriginSnapPoint(UnitPoint unitPoint_0)
            : base(null, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.OriginSnapPoint;
            SetText("OriginSnapPoint");
        }


    }
}
