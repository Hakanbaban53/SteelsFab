namespace SteelsFab.CadCam.Shared.Core
{
    internal class VertexSnapPoint : SnapPointBase
    {
        public VertexSnapPoint(IDrawObject? idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.VertexSnapPoint;
            SetText("VertexSnapPoint");
        }

    }
}
