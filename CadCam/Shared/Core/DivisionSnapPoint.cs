namespace SteelsCAM.CadCam
{
    public class DivisionSnapPoint : SnapPointBase
    {
        public DivisionSnapPoint(ICanvas icanvas0, IDrawObject idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.DivisionSnapPoint;
            SetText("DivisionSnapPoint");
        }
    }
}
