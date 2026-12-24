using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.Lead
{
    internal static class DeleteLeadInLeadOutHelper
    {
        public static bool DeleteLeadIn(IList<LeadPoint> list0, LeadPoint leadPoint0)
        {
            if (list0 != null && leadPoint0 != null)
            {
                _ = list0.Remove(leadPoint0);
                return true;
            }
            return false;
        }

        public static bool DeleteLeadIn(ToolPath toolPath0, LeadPoint? leadPoint0)
        {
            if (leadPoint0 == null)
            {
                return false;
            }
            System.ArgumentNullException.ThrowIfNull(toolPath0);
            _ = toolPath0.Remove(leadPoint0);
            return true;
        }

        public static bool DeleteLeadOut(LeadPoint? leadPoint0)
        {
            if (leadPoint0 == null)
            {
                return false;
            }
            leadPoint0.LeadOutLength = 0.0;
            leadPoint0.LeadOutRadius = 0.0;
            if (leadPoint0.IsLiloPointOnShapeDifferent)
            {
                leadPoint0.LeadOutPoint = leadPoint0.LoPointOnShape;
                leadPoint0.LeadOutArcCenterPoint = leadPoint0.LoPointOnShape;
            }
            else
            {
                leadPoint0.LeadOutPoint = leadPoint0.LiloPointOnShape;
                leadPoint0.LeadOutArcCenterPoint = leadPoint0.LiloPointOnShape;
            }
            return true;
        }
    }
}
