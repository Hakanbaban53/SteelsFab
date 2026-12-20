namespace SteelsCAM.CadCam
{
    public class IntersectSnapPoint : SnapPointBase
    {
        public IntersectSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.IntersectSnapPoint;
            SetText("IntersectSnapPoint");
        }

    }
}
