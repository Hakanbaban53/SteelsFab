using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class DeleteLeadInLeadOutHelper
    {
        public static bool DeleteLeadIn(List<LeadPoint> list_0, LeadPoint leadPoint_0)
        {
            if (list_0 != null && leadPoint_0 != null)
            {
                _ = list_0.Remove(leadPoint_0);
                return true;
            }
            return false;
        }

        public static bool DeleteLeadIn(ToolPath toolPath_0, LeadPoint leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return false;
            }
            _ = toolPath_0.Remove(leadPoint_0);
            return true;
        }

        public static bool DeleteLeadOut(LeadPoint leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return false;
            }
            leadPoint_0.LeadOutLength = 0.0;
            leadPoint_0.LeadOutRadius = 0.0;
            if (leadPoint_0.IsLiloPointOnShapeDifferent)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
            }
            else
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
            }
            return true;
        }
    }
}
