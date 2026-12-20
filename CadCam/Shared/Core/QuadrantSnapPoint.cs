namespace SteelsCAM.CadCam
{
    public class QuadrantSnapPoint : SnapPointBase
    {
        public QuadrantSnapPoint(IDrawObject idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.QuadrantSnapPoint;
            SetText("QuadrantSnapPoint");
        }

    }
}
