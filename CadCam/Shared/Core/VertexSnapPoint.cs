namespace SteelsFab.CadCam.Shared.Core
{
    internal class VertexSnapPoint : SnapPointBase
    {
        public VertexSnapPoint(IDrawObject? drawObject, UnitPoint snapPoint)
            : base(drawObject, snapPoint)
        {
            Type = CommonEnums.SnapPointType.VertexSnapPoint;
            SetText("VertexSnapPoint");
        }

    }
}
