namespace SteelsCAM.CadCam
{
    public class CenterSnapPoint : SnapPointBase
    {
        public CenterSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.CenterSnapPoint;
            SetText("CenterSnapPoint");
        }

    }
}
