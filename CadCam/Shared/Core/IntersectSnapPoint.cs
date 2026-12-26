namespace SteelsFab.CadCam.Shared.Core
{
    internal class IntersectSnapPoint : SnapPointBase
    {
        public IntersectSnapPoint(IDrawObject? drawObject, UnitPoint unitPoint)
            : base(drawObject, unitPoint)
        {
            Type = CommonEnums.SnapPointType.IntersectSnapPoint;
            SetText("IntersectSnapPoint");
        }

    }
}
