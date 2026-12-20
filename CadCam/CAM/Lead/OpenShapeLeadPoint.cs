using System;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public class OpenShapeLeadPoint : MarkingShapeLeadPoint
    {
        public OpenShapeLeadPoint()
        {
        }

        public OpenShapeLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
        }

        public OpenShapeLeadPoint(NewLeadPointInput newLeadPointInput_0)
            : base(newLeadPointInput_0)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.eOperationMode.OpenShape;
            method_13(newLeadPointInput_0.Configuration);
        }

        public OpenShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0)
            : base(updateLeadPointInput_0)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.eOperationMode.OpenShape;
            method_13(updateLeadPointInput_0.Configuration);
        }

        public OpenShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0)
            : base(updateLeadPointInput_0, bool_0)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.eOperationMode.OpenShape;
            method_13(updateLeadPointInput_0.Configuration);
        }

        private void method_13(Configuration configuration_0)
        {
            if (LeadHelper.smethod_108(this))
            {
                LeadHelper.smethod_110(this, Class208.smethod_1(configuration_0, IsOuterLead), configuration_0.IsLaserMachine);
            }
        }

        protected override LeadPoint CloneMember()
        {
            return new OpenShapeLeadPoint(this);
        }

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(camCanvas.ToolPath, this);
        }
    }
}
