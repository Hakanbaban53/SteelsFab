using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class DeleteLeadInLeadOutHelper
    {
        public static bool DeleteLeadIn(IList<LeadPoint> leadPoints, LeadPoint leadPoint)
        {
            if (leadPoints != null && leadPoint != null)
            {
                _ = leadPoints.Remove(leadPoint);
                return true;
            }
            return false;
        }

        public static bool DeleteLeadIn(ToolPath toolPath0, LeadPoint? leadPoint)
        {
            if (leadPoint == null)
            {
                return false;
            }
            System.ArgumentNullException.ThrowIfNull(toolPath0);
            _ = toolPath0.Remove(leadPoint);
            return true;
        }

        public static bool DeleteLeadOut(LeadPoint? leadPoint)
        {
            if (leadPoint == null)
            {
                return false;
            }
            leadPoint.LeadOutLength = 0.0;
            leadPoint.LeadOutRadius = 0.0;
            if (leadPoint.IsLiloPointOnShapeDifferent)
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
            }
            else
            {
                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            return true;
        }
    }
}
