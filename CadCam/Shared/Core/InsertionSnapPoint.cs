namespace SteelsCAM.CadCam.Shared.Core
{
    internal class InsertionSnapPoint : SnapPointBase
    {
        public InsertionSnapPoint(IDrawObject idrawObject0, UnitPoint unitPoint0)
            : base(idrawObject0, unitPoint0)
        {
            Type = CommonEnums.SnapPointType.InsertionSnapPoint;
        }

    }
}
