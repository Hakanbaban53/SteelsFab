namespace SteelsFab.CadCam.Shared.Core
{
    internal class TemporaryTrackingSnapPoint : SnapPointBase
    {
        public TemporaryTrackingSnapPoint(IDrawObject? owner, UnitPoint point)
            : base(owner, point)
        {
            Type = CommonEnums.SnapPointType.TemporaryTrackSnapPoint;
        }

        public TemporaryTrackingSnapPoint(IDrawObject? owner, UnitPoint point, CommonEnums.SnapPointType type)
            : base(owner, point)
        {
            Type = type;
        }

    }
}
