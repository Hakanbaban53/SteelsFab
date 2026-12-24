namespace SteelsCAM.CadCam.Shared.Core
{
    internal class DivisionSnapPoint : SnapPointBase
    {
        public DivisionSnapPoint(IDrawObject idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.DivisionSnapPoint;
            SetText("DivisionSnapPoint");
        }
    }
}
