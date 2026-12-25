namespace SteelsFab.CadCam.Shared.Core
{
    internal class OverlapErrorToolData : ErrorToolData
    {
        private UnitPoint targetPoint;

        public bool IsFullOverlap { get; set; }

        public UnitPoint TargetPoint
        {
            get => targetPoint;
            set => targetPoint = value;
        }

        public OverlapErrorToolData(bool isFullOverlap, UnitPoint targetPoint, IDrawObject first, IDrawObject second)
            : base(ErrorToolType.Overlapping)
        {
            IsFullOverlap = isFullOverlap;
            TargetPoint = targetPoint;
            ShapesToCheck.Add(first);
            ShapesToCheck.Add(second);
        }
    }
}
