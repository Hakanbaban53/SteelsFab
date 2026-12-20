namespace SteelsCAM.CadCam
{
    public class InsertionSnapPoint : SnapPointBase
    {
        public InsertionSnapPoint(ICanvas icanvas_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.InsertionSnapPoint;
        }

    }
}
