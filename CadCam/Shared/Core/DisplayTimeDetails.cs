using SteelsFab.CadCam.CAM.Reports;
using System;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class DisplayTimeDetails
    {
        public TimeSpan TotalPiercingTime { get; set; }

        public TimeSpan TotalLeadInOutTime { get; set; }

        public TimeSpan TotalPartCuttingTime { get; set; }

        public TimeSpan TotalRapidTraverseTime { get; set; }

        public TimeSpan TotalLoopsCuttingTime { get; set; }

        public TimeSpan TotalMicroJointCuttingTime { get; set; }

        public TimeSpan TotalCommoncutLinesCuttingTime { get; set; }

        public TimeSpan TotalMarkingTime { get; set; }

        public TimeSpan TotalCuttingTime { get; set; }

        public DisplayTimeDetails(TimeSpan timeSpan, TimeSpan otherTimeSpan, TimeSpan secondTimeSpan, TimeSpan thirdTimeSpan, TimeSpan fourthTimeSpan, TimeSpan fifthTimeSpan, TimeSpan sixthTimeSpan, TimeSpan seventhTimeSpan)
        {
            TotalPiercingTime = ReportHelper.GetDisplayTime(timeSpan);
            TotalLeadInOutTime = ReportHelper.GetDisplayTime(otherTimeSpan);
            TotalPartCuttingTime = ReportHelper.GetDisplayTime(secondTimeSpan);
            TotalRapidTraverseTime = ReportHelper.GetDisplayTime(thirdTimeSpan);
            TotalLoopsCuttingTime = ReportHelper.GetDisplayTime(fourthTimeSpan);
            TotalMicroJointCuttingTime = ReportHelper.GetDisplayTime(fifthTimeSpan);
            TotalCommoncutLinesCuttingTime = ReportHelper.GetDisplayTime(sixthTimeSpan);
            TotalMarkingTime = ReportHelper.GetDisplayTime(seventhTimeSpan);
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
