namespace SteelsCAM.CadCam
{
    public class NearestSnapPoint : SnapPointBase
    {
        public NearestSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.NearestSnapPoint;
            SetText("NearestSnapPoint");
        }

    }
}
