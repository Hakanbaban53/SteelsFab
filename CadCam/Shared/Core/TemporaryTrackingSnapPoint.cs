namespace SteelsCAM.CadCam.Shared.Core
{
    internal class TemporaryTrackingSnapPoint : SnapPointBase
    {
        public TemporaryTrackingSnapPoint(IDrawObject? idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.TemporaryTrackSnapPoint;
        }

        public TemporaryTrackingSnapPoint(IDrawObject? idrawObject0, UnitPoint unitPoint0, CommonEnums.SnapPointType snapPointType1)
            : base(idrawObject0, unitPoint0)
        {
            Type = snapPointType1;
        }

    }
}
