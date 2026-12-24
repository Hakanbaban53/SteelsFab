using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    internal class OpenShapeLeadPoint : MarkingShapeLeadPoint
    {
        public OpenShapeLeadPoint()
        {
        }

        public OpenShapeLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        public OpenShapeLeadPoint(NewLeadPointInput newLeadPointInput0)
            : base(newLeadPointInput0)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            ArgumentNullException.ThrowIfNull(newLeadPointInput0);
            Method13(newLeadPointInput0.Configuration);
        }

        public OpenShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0)
            : base(updateLeadPointInput0)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            Method13(updateLeadPointInput0.Configuration);
        }

        public OpenShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool bool0)
            : base(updateLeadPointInput0, bool0)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            Method13(updateLeadPointInput0.Configuration);
        }

        private void Method13(Configuration configuration_0)
        {
            if (LeadHelper.Smethod108(this))
            {
                LeadHelper.Smethod110(this, Class208.Smethod1(configuration_0, IsOuterLead), configuration_0.IsLaserMachine);
            }
        }

        protected override LeadPoint CloneMember()
        {
            return new OpenShapeLeadPoint(this);
        }

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(camCanvas.ToolPath, this);
        }
    }
}
