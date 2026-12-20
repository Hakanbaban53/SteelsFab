using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class ExtraTime
    {
        [CompilerGenerated]
        private TimeSpan timeSpan_0;

        [CompilerGenerated]
        private TimeSpan timeSpan_1;

        [CompilerGenerated]
        private TimeSpan timeSpan_2;

        [CompilerGenerated]
        private TimeSpan timeSpan_3;

        [CompilerGenerated]
        private TimeSpan timeSpan_4;

        [CompilerGenerated]
        private TimeSpan timeSpan_5;

        public TimeSpan NotCutEdgesCuttingTime
        {
            [CompilerGenerated]
            get
            {
                return timeSpan_0;
            }
            [CompilerGenerated]
            set
            {
                timeSpan_0 = value;
            }
        }

        public TimeSpan LoopsCuttingTime
        {
            [CompilerGenerated]
            get
            {
                return timeSpan_1;
            }
            [CompilerGenerated]
            set
            {
                timeSpan_1 = value;
            }
        }

        public TimeSpan MicroJointCuttingTime
        {
            [CompilerGenerated]
            get
            {
                return timeSpan_2;
            }
            [CompilerGenerated]
            set
            {
                timeSpan_2 = value;
            }
        }

        public TimeSpan CommonIgnoreLinesCuttingTime
        {
            [CompilerGenerated]
            get
            {
                return timeSpan_3;
            }
            [CompilerGenerated]
            set
            {
                timeSpan_3 = value;
            }
        }

        public TimeSpan CommonConsiderLinesCuttingTime
        {
            [CompilerGenerated]
            get
            {
                return timeSpan_4;
            }
            [CompilerGenerated]
            set
            {
                timeSpan_4 = value;
            }
        }

        public TimeSpan CutEdgeCommonConsiderLinesCuttingTime
        {
            [CompilerGenerated]
            get
            {
                return timeSpan_5;
            }
            [CompilerGenerated]
            set
            {
                timeSpan_5 = value;
            }
        }
    }
}
