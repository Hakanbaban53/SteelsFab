using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public class GroupedCommonCutLeadPoint : OpenShapeLeadPoint
    {
        public GroupedCommonCutLeadPoint()
        {
        }

        public GroupedCommonCutLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
        }

        public GroupedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0)
            : base(newLeadPointInput_0)
        {
            OriginalDrawObject = idrawObject_0;
        }

        protected override LeadPoint CloneMember()
        {
            return new GroupedCommonCutLeadPoint(this);
        }
    }
}
