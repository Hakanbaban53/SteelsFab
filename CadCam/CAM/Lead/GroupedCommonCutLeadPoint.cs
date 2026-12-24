using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    internal class GroupedCommonCutLeadPoint : OpenShapeLeadPoint
    {
        public GroupedCommonCutLeadPoint()
        {
        }

        public GroupedCommonCutLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        public GroupedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput0, IDrawObject idrawObject0)
            : base(newLeadPointInput0)
        {
            OriginalDrawObject = idrawObject0;
        }

        protected override LeadPoint CloneMember()
        {
            return new GroupedCommonCutLeadPoint(this);
        }
    }
}
