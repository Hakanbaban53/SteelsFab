namespace SteelsCAM.CadCam
{
    public class TangentSnapPoint : SnapPointBase
    {
        public TangentSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.TangentSnapPoint;
            SetText("TangentSnapPoint");
        }

    }
}
