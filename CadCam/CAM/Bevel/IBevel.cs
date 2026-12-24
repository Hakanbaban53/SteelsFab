using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Bevel
{
    [Serializable]
    [ProtoContract]
    internal abstract class IBevel
    {
        [LocCategory("Top Bevel")]
        [ProtoMember(1)]
        public double TopAngle { get; set; }

        [LocCategory("Top Bevel")]
        [ProtoMember(2)]
        public double TopHeight { get; set; }

        [LocCategory("Bottom Bevel")]
        [ProtoMember(3)]
        public double BottomAngle { get; set; }

        [ProtoMember(4)]
        [LocCategory("Bottom Bevel")]
        public double BottomHeight { get; set; }

        [LocCategory("Side Bevel")]
        [ProtoMember(5)]
        public double SideHeight { get; set; }

        [ProtoMember(6)]
        public bool OffsetFailed { get; set; }

        [ProtoMember(7)]
        public bool OffsetTopBevel { get; set; }

        [ProtoMember(8)]
        public bool OffsetBottomBevel { get; set; }

        [ProtoMember(9)]
        public double CAxisStartAngle { get; set; }

        [ProtoMember(10)]
        public double CAxisEndAngle { get; set; }

        [ProtoMember(11)]
        public double FeedRate { get; set; }

        [ProtoMember(12)]
        public int AppliedOn { get; set; }

        [ProtoMember(13)]
        public double TopOffsetValue { get; set; }

        [ProtoMember(14)]
        public double BottomOffsetValue { get; set; }

        [ProtoMember(15)]
        public bool IsTemp { get; set; }

        public abstract BevelType Type { get; }

        public abstract double GetKerf(BevelCuttingType bevelCuttingType, double cuttingOffset, double cuttingAmperage, double workDistance, Configuration config, out double cuttingSpeed);

        public abstract double GetKerf(BevelCuttingType bevelCuttingType, double cuttingOffset, double cuttingAmperage, double workDistance, Configuration config, out double cuttingSpeed, out double calculatedOffset);

        public abstract IBevel Clone();
    }
}
