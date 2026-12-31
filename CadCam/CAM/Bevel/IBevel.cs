using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Bevel
{
    internal abstract class IBevel
    {
        [LocCategory("Top Bevel")]
        public double TopAngle { get; set; }

        [LocCategory("Top Bevel")]
        public double TopHeight { get; set; }

        [LocCategory("Bottom Bevel")]
        public double BottomAngle { get; set; }

        [LocCategory("Bottom Bevel")]
        public double BottomHeight { get; set; }

        [LocCategory("Side Bevel")]
        public double SideHeight { get; set; }

        public bool OffsetFailed { get; set; }

        public bool OffsetTopBevel { get; set; }

        public bool OffsetBottomBevel { get; set; }

        public double CAxisStartAngle { get; set; }

        public double CAxisEndAngle { get; set; }

        public double FeedRate { get; set; }

        public int AppliedOn { get; set; }

        public double TopOffsetValue { get; set; }

        public double BottomOffsetValue { get; set; }

        public bool IsTemp { get; set; }

        public abstract BevelType Type { get; }

        public abstract double GetKerf(BevelCuttingType bevelCuttingType, double cuttingOffset, double cuttingAmperage, double workDistance, Configuration config, out double cuttingSpeed);

        public abstract double GetKerf(BevelCuttingType bevelCuttingType, double cuttingOffset, double cuttingAmperage, double workDistance, Configuration config, out double cuttingSpeed, out double calculatedOffset);

        public abstract IBevel Clone();
    }
}
