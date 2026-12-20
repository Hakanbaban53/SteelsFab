namespace SteelsCAM.CadCam
{
    public class PerpendicularSnapPoint : SnapPointBase
    {
        public PerpendicularSnapPoint(IDrawObject idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.PerpendicularSnapPoint;
            SetText("PerpendicularSnapPoint");
        }

    }
}
