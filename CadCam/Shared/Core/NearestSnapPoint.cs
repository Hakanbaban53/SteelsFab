namespace SteelsFab.CadCam.Shared.Core
{
    internal class NearestSnapPoint : SnapPointBase
    {
        public NearestSnapPoint(IDrawObject idrawObject0, UnitPoint directionalSnap)
            : base(idrawObject0, directionalSnap)
        {
            Type = CommonEnums.SnapPointType.NearestSnapPoint;
            SetText("NearestSnapPoint");
        }

    }
}
