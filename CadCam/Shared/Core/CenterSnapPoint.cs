namespace SteelsFab.CadCam.Shared.Core
{
    internal class CenterSnapPoint : SnapPointBase
    {
        public CenterSnapPoint(IDrawObject idrawObject0, UnitPoint centerPoint)
            : base(idrawObject0, centerPoint)
        {
            Type = CommonEnums.SnapPointType.CenterSnapPoint;
            SetText("CenterSnapPoint");
        }

    }
}
