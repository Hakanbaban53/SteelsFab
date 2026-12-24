using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class ExtraTime
    {
        [field: CompilerGenerated]
        public TimeSpan NotCutEdgesCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan LoopsCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan MicroJointCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan CommonIgnoreLinesCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan CommonConsiderLinesCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan CutEdgeCommonConsiderLinesCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
