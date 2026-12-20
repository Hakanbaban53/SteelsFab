namespace SteelsCAM.CadCam
{
    public class QuadrantSnapPoint : SnapPointBase
    {
        public QuadrantSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.QuadrantSnapPoint;
            SetText("QuadrantSnapPoint");
        }

    }
}
