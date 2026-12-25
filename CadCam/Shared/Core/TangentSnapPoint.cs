namespace SteelsFab.CadCam.Shared.Core
{
    internal class TangentSnapPoint : SnapPointBase
    {
        public TangentSnapPoint(IDrawObject idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.TangentSnapPoint;
            SetText("TangentSnapPoint");
        }

    }
}
