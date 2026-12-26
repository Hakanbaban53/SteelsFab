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

        public OpenShapeLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
        }

        public OpenShapeLeadPoint(NewLeadPointInput newLeadPointInput)
            : base(newLeadPointInput)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            ArgumentNullException.ThrowIfNull(newLeadPointInput);
            UpdatePiercingHole(newLeadPointInput.Configuration);
        }

        public OpenShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput)
            : base(updateLeadPointInput)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput);
            UpdatePiercingHole(updateLeadPointInput.Configuration);
        }

        public OpenShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput, bool isInner)
            : base(updateLeadPointInput, isInner)
        {
            IsOuterLead = true;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput);
            UpdatePiercingHole(updateLeadPointInput.Configuration);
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
