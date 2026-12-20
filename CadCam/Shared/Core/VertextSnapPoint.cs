namespace SteelsCAM.CadCam
{
    public class VertextSnapPoint : SnapPointBase
    {
        public VertextSnapPoint(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
            : base(idrawObject_0, unitPoint_0)
        {
            Type = CommonEnums.SnapPointType.VertexSnapPoint;
            SetText("VertexSnapPoint");
        }

    }
}
