using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal abstract class CommonCutLeadPoint : LeadPoint
    {
        protected CommonCutLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        protected CommonCutLeadPoint(LeadSettings leadSettings0)
            : base(leadSettings0, isInner: false)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            IsLiloPointOnShapeDifferent = true;
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            return base.Move(offset);
        }

        public override bool Rotate(double degree, UnitPoint refPoint)
        {
            LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
            LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
            return base.Rotate(degree, refPoint);
        }

        public override bool Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            (LoPointOnShape, LiPointOnShape) = (LiPointOnShape, LoPointOnShape);
            return base.Mirror(axisForFlip, flipType);
        }

        public override void SetLeadObject()
        {
            bool isLeadInAsArcSelected = IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected = IsLeadOutAsArcSelected;
            if (isLeadInAsArcSelected)
            {
                double num = LineHelper.LineAngle(LoPointOnShape, LiPointOnShape);
                double sweepAngle = LeadInLength / (Math.PI * 2.0 * LeadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(LiPointOnShape, ConversionHelper.DegressToRadians(num), LeadInRadius, isRounded: false);
                double startAngle = num - sweepAngle + 180.0;
                LeadInPoint = CircleHelper.PointOnCircle(unitPoint, LeadInRadius, startAngle, isDegrees: true);
                LeadInArcCenterPoint = unitPoint;
            }
            else
            {
                double lineAngle = LineHelper.LineAngle(LoPointOnShape, LiPointOnShape);
                LeadInPoint = CircleHelper.PointOnCircle(LiPointOnShape, LeadInLength, lineAngle, isDegrees: true);
            }
            if (isLeadOutAsArcSelected)
            {
                if (LeadOutLength != 0.0 && LeadOutRadius != 0.0)
                {
                    double outLineAngle = LineHelper.LineAngle(LiPointOnShape, LoPointOnShape);
                    double outSweepAngle = LeadOutLength / (Math.PI * 2.0 * LeadOutRadius) * 360.0;
                    UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(LoPointOnShape, ConversionHelper.DegressToRadians(outLineAngle), LeadOutRadius, isRounded: false);
                    double endAngle = outLineAngle + outSweepAngle + 180.0;
                    LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, LeadOutRadius, endAngle, isDegrees: true);
                    LeadOutArcCenterPoint = leadOutArcCenterPoint;
                }
                else
                {
                    LeadOutArcCenterPoint = LeadOutPoint = LiloPointOnShape.IsNaN ? LoPointOnShape : LiloPointOnShape;
                }
            }
            else
            {
                double outDirectionAngle = LineHelper.LineAngle(LiPointOnShape, LoPointOnShape);
                LeadOutPoint = CircleHelper.PointOnCircle(LoPointOnShape, LeadInLength, outDirectionAngle, isDegrees: true);
            }
            base.SetLeadObject();
        }
    }
}
