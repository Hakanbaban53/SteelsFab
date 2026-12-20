namespace SteelsCAM.CadCam
{
    public class DivisionSnapPoint : SnapPointBase
    {
        public DivisionSnapPoint(ICanvas icanvas_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.DivisionSnapPoint;
            SetText("DivisionSnapPoint");
        }
    }
}
