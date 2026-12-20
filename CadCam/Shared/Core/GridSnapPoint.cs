namespace SteelsCAM.CadCam
{
    public class GridSnapPoint : SnapPointBase
    {
        public GridSnapPoint(UnitPoint unitPoint_0)
            : base(null, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.GridSnapPoint;
        }
    }
}
