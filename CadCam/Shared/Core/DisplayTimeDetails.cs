using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class DisplayTimeDetails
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

        [CompilerGenerated]
        private TimeSpan timeSpan_6;

        [CompilerGenerated]
        private TimeSpan timeSpan_7;

        [CompilerGenerated]
        private TimeSpan timeSpan_8;

        public TimeSpan TotalPiercingTime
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

        public TimeSpan TotalLeadInOutTime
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

        public TimeSpan TotalPartCuttingTime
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

        public TimeSpan TotalRapidTraverseTime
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

        public TimeSpan TotalLoopsCuttingTime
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

        public TimeSpan TotalMicroJointCuttingTime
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

        public TimeSpan TotalCommoncutLinesCuttingTime
        {
            [CompilerGenerated]
            get
            {
                return timeSpan_6;
            }
            [CompilerGenerated]
            set
            {
                timeSpan_6 = value;
            }
        }

        public TimeSpan TotalMarkingTime
        {
            [CompilerGenerated]
            get
            {
                return timeSpan_7;
            }
            [CompilerGenerated]
            set
            {
                timeSpan_7 = value;
            }
        }

        public TimeSpan TotalCuttingTime
        {
            [CompilerGenerated]
            get
            {
                return timeSpan_8;
            }
            [CompilerGenerated]
            set
            {
                timeSpan_8 = value;
            }
        }

        public DisplayTimeDetails(TimeSpan timeSpan_9, TimeSpan timeSpan_10, TimeSpan timeSpan_11, TimeSpan timeSpan_12, TimeSpan timeSpan_13, TimeSpan timeSpan_14, TimeSpan timeSpan_15, TimeSpan timeSpan_16)
        {
            TotalPiercingTime = ReportHelper.GetDisplayTime(timeSpan_9);
            TotalLeadInOutTime = ReportHelper.GetDisplayTime(timeSpan_10);
            TotalPartCuttingTime = ReportHelper.GetDisplayTime(timeSpan_11);
            TotalRapidTraverseTime = ReportHelper.GetDisplayTime(timeSpan_12);
            TotalLoopsCuttingTime = ReportHelper.GetDisplayTime(timeSpan_13);
            TotalMicroJointCuttingTime = ReportHelper.GetDisplayTime(timeSpan_14);
            TotalCommoncutLinesCuttingTime = ReportHelper.GetDisplayTime(timeSpan_15);
            TotalMarkingTime = ReportHelper.GetDisplayTime(timeSpan_16);
            TotalCuttingTime = default;
            TotalCuttingTime = TotalCuttingTime.Add(TotalPiercingTime);
            TotalCuttingTime = TotalCuttingTime.Add(TotalLeadInOutTime);
            TotalCuttingTime = TotalCuttingTime.Add(TotalPartCuttingTime);
            TotalCuttingTime = TotalCuttingTime.Add(TotalRapidTraverseTime);
            TotalCuttingTime = TotalCuttingTime.Add(TotalLoopsCuttingTime);
            TotalCuttingTime = TotalCuttingTime.Add(TotalMicroJointCuttingTime);
            TotalCuttingTime = TotalCuttingTime.Add(TotalCommoncutLinesCuttingTime);
            TotalCuttingTime = TotalCuttingTime.Add(TotalMarkingTime);
        }
    }
}
