using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class DisplayTimeDetails
    {
        [field: CompilerGenerated]
        public TimeSpan TotalPiercingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan TotalLeadInOutTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan TotalPartCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan TotalRapidTraverseTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan TotalLoopsCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan TotalMicroJointCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan TotalCommoncutLinesCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan TotalMarkingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public TimeSpan TotalCuttingTime
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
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
