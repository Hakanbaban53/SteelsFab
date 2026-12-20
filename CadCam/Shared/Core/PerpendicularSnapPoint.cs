namespace SteelsCAM.CadCam
{
    public class PerpendicularSnapPoint : SnapPointBase
    {
        public PerpendicularSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.PerpendicularSnapPoint;
            SetText("PerpendicularSnapPoint");
        }

    }
}
