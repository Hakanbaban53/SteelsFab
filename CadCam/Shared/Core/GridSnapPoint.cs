namespace SteelsCAM.CadCam
{
    public class GridSnapPoint : SnapPointBase
    {
        public GridSnapPoint(UnitPoint unitPoint0)
            : base(null, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.GridSnapPoint;
        }
    }
}
