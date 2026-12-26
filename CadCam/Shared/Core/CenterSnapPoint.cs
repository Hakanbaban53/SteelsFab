namespace SteelsFab.CadCam.Shared.Core
{
    internal class CenterSnapPoint : SnapPointBase
    {
        public CenterSnapPoint(IDrawObject drawObject, UnitPoint centerPoint)
            : base(drawObject, centerPoint)
        {
            Type = CommonEnums.SnapPointType.CenterSnapPoint;
            SetText("CenterSnapPoint");
        }

    }
}
