namespace SteelsFab.CadCam.Shared.Core
{
    internal class VertexSnapPoint : SnapPointBase
    {
        public VertexSnapPoint(IDrawObject? idrawObject0, UnitPoint snapPoint)
            : base(idrawObject0, snapPoint)
        {
            Type = CommonEnums.SnapPointType.VertexSnapPoint;
            SetText("VertexSnapPoint");
        }

    }
}
