using System;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class ExtraTime
    {
        public TimeSpan NotCutEdgesCuttingTime { get; set; }

        public TimeSpan LoopsCuttingTime { get; set; }

        public TimeSpan MicroJointCuttingTime { get; set; }

        public TimeSpan CommonIgnoreLinesCuttingTime { get; set; }

        public TimeSpan CommonConsiderLinesCuttingTime { get; set; }

        public TimeSpan CutEdgeCommonConsiderLinesCuttingTime { get; set; }
    }
}
