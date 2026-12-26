namespace SteelsFab.CadCam.Shared.Core
{
    internal class TangentSnapPoint : SnapPointBase
    {
        public TangentSnapPoint(IDrawObject idrawObject0, UnitPoint tangentSnap)
            : base(idrawObject0, tangentSnap)
        {
            Type = CommonEnums.SnapPointType.TangentSnapPoint;
            SetText("TangentSnapPoint");
        }

    }
}
