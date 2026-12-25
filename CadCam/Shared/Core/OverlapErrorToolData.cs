namespace SteelsFab.CadCam.Shared.Core
{
    internal class OverlapErrorToolData : ErrorToolData
    {
        private UnitPoint unitPoint_0;

        public bool IsFullOverlap { get; set; }

        public UnitPoint TargetPoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        public OverlapErrorToolData(bool bool1, UnitPoint unitPoint1, IDrawObject idrawObject0, IDrawObject idrawObject1)
            : base(ErrorToolType.Overlapping)
        {
            IsFullOverlap = bool1;
            TargetPoint = unitPoint1;
            ShapesToCheck.Add(idrawObject0);
            ShapesToCheck.Add(idrawObject1);
        }
    }
}
