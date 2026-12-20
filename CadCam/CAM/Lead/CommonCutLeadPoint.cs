using System;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public abstract class CommonCutLeadPoint : LeadPoint
    {
        public CommonCutLeadPoint(LeadPoint leadPoint_0)
            : base(leadPoint_0)
        {
        }

        public CommonCutLeadPoint(LeadSettings leadSettings_0)
            : base(leadSettings_0, bool_0: false)
        {
            CuttingDirection = CommonEnums.eRotationDirection.CW;
            OperationMode = CommonEnums.eOperationMode.Cutting;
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

        public override bool Mirror(double axisForFlip, CommonEnums.eFlipType flipType)
        {
            LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            UnitPoint liPointOnShape = LiPointOnShape;
            LiPointOnShape = LoPointOnShape;
            LoPointOnShape = liPointOnShape;
            return base.Mirror(axisForFlip, flipType);
        }

        public override void SetLeadObject()
        {
            bool isLeadInAsArcSelected = IsLeadInAsArcSelected;
            bool isLeadOutAsArcSelected = IsLeadOutAsArcSelected;
            if (isLeadInAsArcSelected)
            {
                double num = LineHelper.LineAngle(LoPointOnShape, LiPointOnShape);
                double num2 = LeadInLength / (Math.PI * 2.0 * LeadInRadius) * 360.0;
                UnitPoint unitPoint = HitUtil.LineEndpoint(LiPointOnShape, ConversionHelper.DegressToRadians(num), LeadInRadius, bool_0: false);
                double double_ = num - num2 + 180.0;
                LeadInPoint = CircleHelper.PointOnCircle(unitPoint, LeadInRadius, double_, bool_0: true);
                LeadInArcCenterPoint = unitPoint;
            }
            else
            {
                double double_2 = LineHelper.LineAngle(LoPointOnShape, LiPointOnShape);
                LeadInPoint = CircleHelper.PointOnCircle(LiPointOnShape, LeadInLength, double_2, bool_0: true);
            }
            if (isLeadOutAsArcSelected)
            {
                if (LeadOutLength != 0.0 && LeadOutRadius != 0.0)
                {
                    double num3 = LineHelper.LineAngle(LiPointOnShape, LoPointOnShape);
                    double num4 = LeadOutLength / (Math.PI * 2.0 * LeadOutRadius) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(LoPointOnShape, ConversionHelper.DegressToRadians(num3), LeadOutRadius, bool_0: false);
                    double double_3 = num3 + num4 + 180.0;
                    LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, LeadOutRadius, double_3, bool_0: true);
                    LeadOutArcCenterPoint = unitPoint2;
                }
                else
                {
                    LeadOutArcCenterPoint = LeadOutPoint = LiloPointOnShape.IsNaN ? LoPointOnShape : LiloPointOnShape;
                }
            }
            else
            {
                double double_4 = LineHelper.LineAngle(LiPointOnShape, LoPointOnShape);
                LeadOutPoint = CircleHelper.PointOnCircle(LoPointOnShape, LeadInLength, double_4, bool_0: true);
            }
            base.SetLeadObject();
        }
    }
}
