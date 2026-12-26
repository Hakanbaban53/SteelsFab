namespace SteelsFab.CadCam.Shared.Core
{
    internal class TangentSnapPoint : SnapPointBase
    {
        public TangentSnapPoint(IDrawObject drawObject, UnitPoint tangentSnap)
            : base(drawObject, tangentSnap)
        {
            Type = CommonEnums.SnapPointType.TangentSnapPoint;
            SetText("TangentSnapPoint");
        }

    }
}
