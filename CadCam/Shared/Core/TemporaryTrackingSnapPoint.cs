namespace SteelsCAM.CadCam
{
    public class TemporaryTrackingSnapPoint : SnapPointBase
    {
        public TemporaryTrackingSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.TemporaryTrackSnapPoint;
        }

        public TemporaryTrackingSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0, CommonEnums.SnapPointType snapPointType_1)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = snapPointType_1;
        }

    }
}
