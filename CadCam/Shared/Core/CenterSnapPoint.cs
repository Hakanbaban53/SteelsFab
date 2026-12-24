namespace SteelsCAM.CadCam.Shared.Core
{
    internal class CenterSnapPoint : SnapPointBase
    {
        public CenterSnapPoint(IDrawObject idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.CenterSnapPoint;
            SetText("CenterSnapPoint");
        }

    }
}
