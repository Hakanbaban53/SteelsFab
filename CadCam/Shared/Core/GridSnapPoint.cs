namespace SteelsFab.CadCam.Shared.Core
{
    internal class GridSnapPoint : SnapPointBase
    {
        public GridSnapPoint(UnitPoint unitPoint)
            : base(null, unitPoint)
        {
            Type = CommonEnums.SnapPointType.GridSnapPoint;
        }
    }
}
