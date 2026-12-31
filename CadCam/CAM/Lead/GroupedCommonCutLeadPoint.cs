using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class GroupedCommonCutLeadPoint : OpenShapeLeadPoint
    {
        public GroupedCommonCutLeadPoint()
        {
        }

        public GroupedCommonCutLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
        }

        public GroupedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput, IDrawObject drawObject)
            : base(newLeadPointInput)
        {
            OriginalDrawObject = drawObject;
        }

        protected override LeadPoint CloneMember()
        {
            return new GroupedCommonCutLeadPoint(this);
        }
    }
}
