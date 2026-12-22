namespace SteelsCAM.CadCam
{
    public class VertextSnapPoint : SnapPointBase
    {
        public VertextSnapPoint(IDrawObject? idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.VertexSnapPoint;
            SetText("VertexSnapPoint");
        }

    }
}
