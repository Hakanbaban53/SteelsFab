namespace SteelsCAM.CadCam
{
    public class InsertionSnapPoint : SnapPointBase
    {
        public InsertionSnapPoint(ICanvas icanvas0, IDrawObject idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.InsertionSnapPoint;
        }

    }
}
