namespace SteelsCAM.CadCam
{
    public class MidPointSnapPoint : SnapPointBase
    {
        public MidPointSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.MidPointSnapPoint;
            SetText("MidPointSnapPoint");
        }

    }
}
