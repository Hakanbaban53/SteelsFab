namespace SteelsFab.CadCam.Shared.Core
{
    internal class NearestSnapPoint : SnapPointBase
    {
        public NearestSnapPoint(IDrawObject drawObject, UnitPoint directionalSnap)
            : base(drawObject, directionalSnap)
        {
            Type = CommonEnums.SnapPointType.NearestSnapPoint;
            SetText("NearestSnapPoint");
        }

    }
}
