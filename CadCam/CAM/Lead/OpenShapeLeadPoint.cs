using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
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
            UpdatePiercingHole(newLeadPointInput0.Configuration);
        }

        public OpenShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0)
            : base(updateLeadPointInput0)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            UpdatePiercingHole(updateLeadPointInput0.Configuration);
        }

        public OpenShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool isInner)
            : base(updateLeadPointInput0, isInner)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            UpdatePiercingHole(updateLeadPointInput0.Configuration);
        }

        private void UpdatePiercingHole(Configuration configuration)
        {
            if (LeadHelper.HasLeadInPoint(this))
            {
                LeadHelper.SetPiercingHoleForLead(this, LeadFormulas.GetCuttingOffset(configuration, IsOuterLead), configuration.IsLaserMachine);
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
