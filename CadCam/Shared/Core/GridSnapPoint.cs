namespace SteelsCAM.CadCam.Shared.Core
{
    internal class GridSnapPoint : SnapPointBase
    {
        public GridSnapPoint(UnitPoint unitPoint0)
            : base(null, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.GridSnapPoint;
        }
    }
}
