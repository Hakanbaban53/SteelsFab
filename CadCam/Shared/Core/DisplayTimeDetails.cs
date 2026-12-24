using SteelsCAM.CadCam.CAM.Reports;
using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class DisplayTimeDetails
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

        public DisplayTimeDetails(TimeSpan timeSpan9, TimeSpan timeSpan10, TimeSpan timeSpan11, TimeSpan timeSpan12, TimeSpan timeSpan13, TimeSpan timeSpan14, TimeSpan timeSpan15, TimeSpan timeSpan16)
        {
            TotalPiercingTime = ReportHelper.GetDisplayTime(timeSpan9);
            TotalLeadInOutTime = ReportHelper.GetDisplayTime(timeSpan10);
            TotalPartCuttingTime = ReportHelper.GetDisplayTime(timeSpan11);
            TotalRapidTraverseTime = ReportHelper.GetDisplayTime(timeSpan12);
            TotalLoopsCuttingTime = ReportHelper.GetDisplayTime(timeSpan13);
            TotalMicroJointCuttingTime = ReportHelper.GetDisplayTime(timeSpan14);
            TotalCommoncutLinesCuttingTime = ReportHelper.GetDisplayTime(timeSpan15);
            TotalMarkingTime = ReportHelper.GetDisplayTime(timeSpan16);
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
