namespace SteelsFab.CadCam.Shared.Core
{
    internal class PerpendicularSnapPoint : SnapPointBase
    {
        public PerpendicularSnapPoint(IDrawObject drawObject, UnitPoint unitPoint)
            : base(drawObject, unitPoint)
        {
            Type = CommonEnums.SnapPointType.PerpendicularSnapPoint;
            SetText("PerpendicularSnapPoint");
        }

    }
}
