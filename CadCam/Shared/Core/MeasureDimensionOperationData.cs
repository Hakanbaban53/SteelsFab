namespace SteelsFab.CadCam.Shared.Core
{
    internal class MeasureDimensionOperationData
    {
        private UnitPoint unitPoint;

        private UnitPoint point;

        [LocalizedDisplayName("Point1")]
        public UnitPoint Point1
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        [LocalizedDisplayName("Point2")]
        public UnitPoint Point2
        {
            get => point;
            set => point = value;
        }

        [LocalizedDisplayName("Object1")]
        public IDrawObject? Object1 { get; set; }

        [LocalizedDisplayName("Object2")]
        public IDrawObject? Object2 { get; set; }

        public CommonEnums.DimensionType DimensionType { get; set; }
    }
}
