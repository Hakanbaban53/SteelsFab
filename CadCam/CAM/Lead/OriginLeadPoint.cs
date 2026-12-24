using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    internal class OriginLeadPoint : LeadPoint
    {
        public OriginLeadPoint()
        {
            LiloPointOnShape = new UnitPoint(0.0, 0.0);
        }

        public OriginLeadPoint(UnitPoint unitPoint0)
        {
            ChangeOrigin(unitPoint0);
        }

        public OriginLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        public override bool Move(UnitPoint offset)
        {
            if (!LiloPointOnShape.IsEmpty)
            {
                LiloPointOnShape += offset;
            }
            if (!LiPointOnShape.IsEmpty)
            {
                LiPointOnShape += offset;
            }
            if (!LoPointOnShape.IsEmpty)
            {
                LoPointOnShape += offset;
            }
            if (!LeadInPoint.IsEmpty)
            {
                LeadInPoint += offset;
            }
            if (!LeadOutPoint.IsEmpty)
            {
                LeadOutPoint += offset;
            }
            return true;
        }

        public override bool Rotate(double degree, UnitPoint refPoint)
        {
            if (!LiloPointOnShape.IsEmpty)
            {
                LiloPointOnShape = PointHelper.GetRotatedPoint(LiloPointOnShape, refPoint, degree);
            }
            if (!LiPointOnShape.IsEmpty)
            {
                LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
            }
            if (!LoPointOnShape.IsEmpty)
            {
                LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
            }
            if (!LeadInPoint.IsEmpty)
            {
                LeadInPoint = PointHelper.GetRotatedPoint(LeadInPoint, refPoint, degree);
            }
            if (!LeadOutPoint.IsEmpty)
            {
                LeadOutPoint = PointHelper.GetRotatedPoint(LeadOutPoint, refPoint, degree);
            }
            return true;
        }

        public override bool Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            if (!LiloPointOnShape.IsEmpty)
            {
                LiloPointOnShape = GetMirroredPoint(LiloPointOnShape, axisForFlip, flipType);
            }
            if (!LiPointOnShape.IsEmpty)
            {
                LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            }
            if (!LoPointOnShape.IsEmpty)
            {
                LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            }
            if (!LeadInPoint.IsEmpty)
            {
                LeadInPoint = GetMirroredPoint(LeadInPoint, axisForFlip, flipType);
            }
            if (!LeadOutPoint.IsEmpty)
            {
                LeadOutPoint = GetMirroredPoint(LeadOutPoint, axisForFlip, flipType);
            }
            return true;
        }

        public void ChangeOrigin(UnitPoint unitPoint0)
        {
            LeadInPoint = unitPoint0;
            LeadOutPoint = unitPoint0;
            LiPointOnShape = unitPoint0;
            LoPointOnShape = unitPoint0;
            LiloPointOnShape = unitPoint0;
        }

        protected override LeadPoint CloneMember()
        {
            return new OriginLeadPoint(this);
        }
    }
}
