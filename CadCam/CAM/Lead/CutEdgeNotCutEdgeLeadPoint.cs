using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public class CutEdgeNotCutEdgeLeadPoint : LeadPoint
    {
        [CompilerGenerated]
        private sealed class Class237
        {
            private sealed class Class238
            {
                public Class237 class237_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.Id == idrawObject_0.Id;
                }
            }

            public CloseShapeTool closeShapeTool_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                return closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id);
            }
        }

        private static bool isInnerCloseShape;

        private static double cuttingOffset = 0.0;

        private static double mExtraOffsetDistance { get; set; }

        [ProtoMember(1, AsReference = true)]
        private CloseShapeTool targetCloseShape { get; set; }

        [ProtoMember(2, AsReference = true)]
        public CloseShapeTool OriginalSideCloseShape { get; set; }

        public CutEdgeNotCutEdgeLeadPoint()
        {
            CuttingDirection = CommonEnums.eRotationDirection.CW;
        }

        public CutEdgeNotCutEdgeLeadPoint(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0)
            : base(cutEdgeNotCutEdgeLeadPoint_0)
        {
            CuttingDirection = CommonEnums.eRotationDirection.CW;
        }

        public CutEdgeNotCutEdgeLeadPoint(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0, bool bool_0)
            : base(cutEdgeNotCutEdgeLeadPoint_0, bool_0)
        {
            CuttingDirection = CommonEnums.eRotationDirection.CW;
        }

        public CutEdgeNotCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1)
            : base(newLeadPointInput_0.GetLeadSettings(), !(newLeadPointInput_0.TargetShape as CloseShapeTool).IsOuterShape)
        {
            IsLiloPointOnShapeDifferent = true;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            CamShape = targetCamShape;
            OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
            Type = newLeadPointInput_0.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.eOperationMode.Cutting;
            targetCloseShape = newLeadPointInput_0.TargetShape as CloseShapeTool;
            isInnerCloseShape = !targetCloseShape.IsOuterShape;
            DrawObjects = targetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = targetCloseShape;
            IsOuterLead = !isInnerCloseShape;
            cuttingOffset = Class208.smethod_1(newLeadPointInput_0.Configuration, IsOuterLead);
            if (!method_5(newLeadPointInput_0, this, bool_0, bool_1))
            {
                throw new LeadPointFailedException();
            }
            if (newLeadPointInput_0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_70(this);
            }
        }

        public CutEdgeNotCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, bool bool_1)
            : base(newLeadPointInput_0.Configuration.DefaultLeadSettings, !(newLeadPointInput_0.TargetShape as CloseShapeTool).IsOuterShape)
        {
            IsLiloPointOnShapeDifferent = true;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            CamShape = targetCamShape;
            OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
            Type = newLeadPointInput_0.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW;
            OperationMode = CommonEnums.eOperationMode.Cutting;
            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = leadPoint_0 as CutEdgeNotCutEdgeLeadPoint;
            targetCloseShape = cutEdgeNotCutEdgeLeadPoint.OriginalDrawObject as CloseShapeTool;
            isInnerCloseShape = !targetCloseShape.IsOuterShape;
            DrawObjects = bool_1 ? targetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId() : cutEdgeNotCutEdgeLeadPoint.DrawObjects.CloneWithSameId();
            OriginalDrawObject = targetCloseShape;
            IsOuterLead = !isInnerCloseShape;
            cuttingOffset = Class208.smethod_1(newLeadPointInput_0.Configuration, IsOuterLead);
            CuttingDrawingObjects.AddRange(DrawObjects.CloneWithSameId());
            if (leadPoint_0 != null && leadPoint_0.IsModified)
            {
                CopyValuesFromLeadPoint(leadPoint_0);
            }
            SetManualCuttingDirectionSettings(newLeadPointInput_0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
            List<IDrawObject> list_ = CuttingDrawingObjects;
            if (LeadCuttingDirection.ManualCuttingDirection != CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            NewLeadPointInput newLeadPointInput_1 = new(targetCloseShape, newLeadPointInput_0.TargetCamShape, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.Validity, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.Configuration)
            {
                OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape,
                BevelType = Type
            };
            if (!method_6(newLeadPointInput_1, this, bool_0, bool_1))
            {
                CuttingDrawingObjects = null;
                throw new LeadPointFailedException();
            }
            if (newLeadPointInput_0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_70(this);
            }
            CuttingDrawingObjects = null;
        }

        private bool method_5(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, bool bool_1)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            List<IDrawObject> drawObjects2 = drawObjects;
            bool bool_2 = true;
            leadPoint_0.DrawObjects = drawObjects2;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            while (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
            {
                leadPoint_0.DrawObjects.Remove(drawObject);
                drawObject = leadPoint_0.DrawObjects.First();
            }
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.Last();
            while (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
            {
                leadPoint_0.DrawObjects.Remove(drawObject2);
                drawObject2 = leadPoint_0.DrawObjects.Last();
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject2);
            leadPoint_0.LiPointOnShape = startPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                bool bool_3 = newLeadPointInput_0.IsAllowedToValidate;
                if (bool_0)
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        return ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapes, ref bool_3, bool_2: false);
                    }
                    return MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(this, newLeadPointInput_0.NestedShapes, ref bool_3, bool_1: true, OriginalSideCloseShape, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction);
                }
                if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                {
                    return ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapes, ref bool_3, bool_2: false);
                }
                return method_12(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, configuration, newLeadPointInput_0.BevelType, ref bool_2, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.WarnIntersectionAction);
            }
            if (bool_1)
            {
                return smethod_25(leadPoint_0, Class208.smethod_1(newLeadPointInput_0.Configuration, leadPoint_0.IsOuterLead));
            }
            if (bool_0)
            {
                bool bool_4 = newLeadPointInput_0.IsAllowedToValidate;
                if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                {
                    return ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapes, ref bool_4, bool_2: true);
                }
                return MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(this, newLeadPointInput_0.NestedShapes, ref bool_4, bool_1: false, OriginalSideCloseShape, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction);
            }
            return method_7(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_2, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.WarnIntersectionAction);
        }

        private bool method_6(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, bool bool_1)
        {
            List<IDrawObject> cuttingDrawingObjects = leadPoint_0.CuttingDrawingObjects;
            bool bool_2 = true;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject = cuttingDrawingObjects.First();
            while (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
            {
                cuttingDrawingObjects.Remove(drawObject);
                drawObject = leadPoint_0.DrawObjects.First();
            }
            IDrawObject drawObject2 = cuttingDrawingObjects.Last();
            while (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
            {
                cuttingDrawingObjects.Remove(drawObject2);
                drawObject2 = cuttingDrawingObjects.Last();
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject2);
            leadPoint_0.LiPointOnShape = startPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                bool bool_3 = newLeadPointInput_0.IsAllowedToValidate;
                if (bool_0)
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        return ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapes, ref bool_3, bool_2: false);
                    }
                    return MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(this, newLeadPointInput_0.NestedShapes, ref bool_3, bool_1: true, OriginalSideCloseShape, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction);
                }
                if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                {
                    return ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapes, ref bool_3, bool_2: false);
                }
                return method_12(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, configuration, newLeadPointInput_0.BevelType, ref bool_2, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.WarnIntersectionAction);
            }
            if (bool_1)
            {
                return smethod_26(leadPoint_0, Class208.smethod_1(newLeadPointInput_0.Configuration, leadPoint_0.IsOuterLead));
            }
            if (bool_0)
            {
                bool bool_4 = newLeadPointInput_0.IsAllowedToValidate;
                if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                {
                    return ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapes, ref bool_4, bool_2: true);
                }
                return MicroJointLeadPoint.GenerateMicroJointLeadForCutEdgeNotCutEdgeV2(this, newLeadPointInput_0.NestedShapes, ref bool_4, bool_1: false, OriginalSideCloseShape, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction);
            }
            return method_7(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_2, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.WarnIntersectionAction);
        }

        private static void smethod_24(LeadPoint leadPoint_0, Configuration configuration_0)
        {
            if (LeadHelper.smethod_108(leadPoint_0))
            {
                if (configuration_0 == null)
                {
                    configuration_0 = Configuration.GetConfiguration();
                }
                LeadHelper.smethod_110(leadPoint_0, Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead), configuration_0.IsLaserMachine);
            }
        }

        private bool method_7(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool> func_0)
        {
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool)
            {
                method_8(idrawObject_0 as LineTool, leadPoint_0, configuration_0);
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                method_10(idrawObject_0 as CurveTool, leadPoint_0, bool_0, configuration_0);
            }
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool)
            {
                method_9(idrawObject_1 as LineTool, leadPoint_0, configuration_0);
            }
            else
            {
                if (!(idrawObject_1 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                method_11(idrawObject_1 as CurveTool, leadPoint_0, bool_0, configuration_0);
            }
            if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0) && func_0 != null)
            {
                func_0();
                if (!Class206.bool_3)
                {
                    throw new NotImplementedException();
                }
                bool_1 = false;
            }
            if (!LeadStrategyHelper.smethod_69(leadPoint_0))
            {
                return false;
            }
            smethod_24(leadPoint_0, configuration_0);
            return true;
        }

        private void method_8(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            double double_ = leadPoint_0.LeadInLength;
            double double_2 = leadPoint_0.LeadInRadius;
            double leadInAngle = leadPoint_0.LeadInAngle;
            double double_3 = leadPoint_0.LeadInLength;
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_2, ref double_, ref double_3, ref double_4, ref double_5, ref double_6);
            }
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings))
            {
                leadPoint_0.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (double_ != 0.0 && double_2 != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        double_2 = 3.0 * num;
                        double_ = double_2 * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                    }
                    double num2 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool_0: false);
                    double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                    if (double_ != 0.0 && double_2 != 0.0)
                    {
                        double double_7 = num3 - num2;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_7, bool_0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    }
                    else
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                    }
                }
                else
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
                return;
            }
            double num4 = shapeAngle;
            double num5;
            if (!useManualLeadInLeadOutSettings)
            {
                num5 = num4 + 180.0;
                if (!isModified)
                {
                    double_3 = 2.0 * num + mExtraOffsetDistance;
                }
            }
            else
            {
                num5 = shapeAngle + 180.0 - leadInAngle;
            }
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num5, bool_0: true);
            leadPoint_0.LeadInLength = double_3;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void method_9(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_4, ref double_5, ref double_6, ref double_2, ref double_, ref double_3);
            }
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings))
            {
                leadPoint_0.IsLeadOutAsArcSelected = false;
                isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            }
            if (isLeadOutAsArcSelected)
            {
                if (isInnerCloseShape && leadPoint_0.Type != BevelCuttingType.Side)
                {
                    double_ = 0.0;
                    double_2 = 0.0;
                }
                if (double_ != 0.0 && double_2 != 0.0)
                {
                    double num2 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool_0: false);
                    double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
                    double double_7 = num3 + num2;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_7, bool_0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
                return;
            }
            double double_8 = shapeAngle + leadPoint_0.LeadOutAngle;
            if (!useManualLeadInLeadOutSettings)
            {
                shapeAngle += 180.0;
                double_8 = shapeAngle + 180.0;
                if (!isModified)
                {
                    double_3 = num + mExtraOffsetDistance;
                }
            }
            if (isInnerCloseShape && leadPoint_0.Type != BevelCuttingType.Side)
            {
                double_3 = 0.0;
            }
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, double_8, bool_0: true);
            leadPoint_0.LeadOutLength = double_3;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void method_10(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            double double_ = leadPoint_0.LeadInLength;
            double double_2 = leadPoint_0.LeadInRadius;
            double double_3 = leadPoint_0.LeadInLength;
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_2, ref double_, ref double_3, ref double_4, ref double_5, ref double_6);
            }
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
            if (bool_0)
            {
                if (useManualLeadInLeadOutSettings)
                {
                    if (leadPoint_0.IsLeadInAsArcSelected)
                    {
                        if (leadPoint_0.LeadInLength == 0.0 && leadPoint_0.LeadInRadius == 0.0)
                        {
                            leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                            return;
                        }
                        double num2 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num) : ConversionHelper.DegressToRadians(num + 180.0), leadPoint_0.LeadInRadius, bool_0: false);
                        double double_7 = (!bool_0) ? (num - num2 + 180.0) : (num - num2);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadInRadius, double_7, bool_0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    }
                    else if (leadPoint_0.LeadInLength == 0.0)
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                    }
                    else
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double double_8 = (!bool_0) ? (num + 90.0 - leadPoint_0.LeadInAngle) : (num - 90.0 - leadPoint_0.LeadInAngle);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_8, bool_0: true);
                    }
                    return;
                }
                leadPoint_0.IsLeadInAsArcSelected = true;
                double_2 = 3.0 * cuttingOffset;
                double_ = double_2 * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                double double_9 = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_9 = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_9))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_9))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num3 = curveTool_0.CurveParam.Radius * 2.0;
                if (num3.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    double_2 = num3 / 4.0;
                    double_ = 0.79 * num3;
                    leadPoint_0.LeadInRadius = double_2;
                    leadPoint_0.LeadInLength = double_;
                }
                double num4 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_2, bool_0: false);
                double double_10 = num - num4;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_10, bool_0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                return;
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint_0.IsLeadInAsArcSelected)
                {
                    if (leadPoint_0.LeadInLength == 0.0 && leadPoint_0.LeadInRadius == 0.0)
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                        return;
                    }
                    double num5 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num) : ConversionHelper.DegressToRadians(num + 180.0), leadPoint_0.LeadInRadius, bool_0: false);
                    double double_11 = (!bool_0) ? (num - num5 + 180.0) : (num - num5);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadInRadius, double_11, bool_0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint3;
                }
                else if (leadPoint_0.LeadInLength == 0.0)
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
                else
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double double_12 = (!bool_0) ? (num + 90.0 - leadPoint_0.LeadInAngle) : (num - 90.0 - leadPoint_0.LeadInAngle);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_12, bool_0: true);
                }
                return;
            }
            leadPoint_0.IsLeadInAsArcSelected = true;
            if (!isModified)
            {
                double_2 = 3.0 * cuttingOffset;
                double_ = double_2 * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_13 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_13 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as CurveTool, double_13))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_13))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num6 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num), double_2, bool_0: false);
                double num7 = num - num6 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    num7 = num + num6 + 180.0;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, num7, bool_0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint4;
                leadPoint_0.LeadInLength = double_;
                leadPoint_0.LeadInRadius = double_2;
                leadPoint_0.LeadInAngle = num7;
            }
            else
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
            }
        }

        private void method_11(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_4, ref double_5, ref double_6, ref double_2, ref double_, ref double_3);
            }
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
            if (bool_0)
            {
                if (useManualLeadInLeadOutSettings)
                {
                    if (leadPoint_0.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint_0.LeadOutLength == 0.0 && leadPoint_0.LeadOutRadius == 0.0)
                        {
                            leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                            return;
                        }
                        double num3 = leadPoint_0.LeadOutLength / (Math.PI * 2.0 * leadPoint_0.LeadOutRadius) * 360.0;
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadOutRadius, bool_0: false);
                        double double_7 = (!bool_0) ? (num2 + num3 + 180.0) : (num2 + num3);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadOutRadius, double_7, bool_0: true);
                        leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                    }
                    else if (leadPoint_0.LeadOutLength == 0.0)
                    {
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                        leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                    }
                    else
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double double_8 = (!bool_0) ? (num2 - 90.0 + leadPoint_0.LeadOutAngle) : (num2 + 90.0 + leadPoint_0.LeadOutAngle);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_8, bool_0: true);
                    }
                    return;
                }
                leadPoint_0.IsLeadOutAsArcSelected = true;
                if (leadPoint_0.Type != BevelCuttingType.Side)
                {
                    double_ = 0.0;
                    double_2 = 0.0;
                }
                if (double_ != 0.0 && double_2 != 0.0)
                {
                    num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                    IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                    double double_9 = -1.0;
                    if (originalSideObject == curveTool_0)
                    {
                        double_9 = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_9))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_9))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num4 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num2 + 180.0), double_2, bool_0: false);
                    double double_10 = num2 + num4;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_10, bool_0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
                return;
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint_0.IsLeadOutAsArcSelected)
                {
                    if (leadPoint_0.LeadOutLength == 0.0 && leadPoint_0.LeadOutRadius == 0.0)
                    {
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                        leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                        return;
                    }
                    double num5 = leadPoint_0.LeadOutLength / (Math.PI * 2.0 * leadPoint_0.LeadOutRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadOutRadius, bool_0: false);
                    double double_11 = (!bool_0) ? (num2 + num5 + 180.0) : (num2 + num5);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadOutRadius, double_11, bool_0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
                }
                else if (leadPoint_0.LeadOutLength == 0.0)
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
                else
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double double_12 = (!bool_0) ? (num2 - 90.0 + leadPoint_0.LeadOutAngle) : (num2 + 90.0 + leadPoint_0.LeadOutAngle);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_12, bool_0: true);
                }
                return;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            if (!isModified)
            {
                double_2 = 3.0 * num;
                double_ = 1.5 * num + mExtraOffsetDistance;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_13 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_13 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as CurveTool, double_13))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_13))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num6 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num2), double_2, bool_0: false);
                double num7 = num2 + num6 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    num7 = num2 - num6 + 180.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, num7, bool_0: true);
                leadPoint_0.LeadOutArcCenterPoint = unitPoint4;
                leadPoint_0.LeadOutLength = double_;
                leadPoint_0.LeadOutRadius = double_2;
                leadPoint_0.LeadOutAngle = num7;
            }
            else
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
            }
        }

        public IDrawObject GetOriginalSideObject(IDrawObject idrawObject_0)
        {
            if (OriginalSideCloseShape == null)
            {
                return idrawObject_0;
            }
            IDrawObject drawObject = OriginalSideCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id);
            if (drawObject == null)
            {
                return idrawObject_0;
            }
            return drawObject;
        }

        protected override CloseShapeTool GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

        private static bool smethod_25(LeadPoint leadPoint_0, double double_0)
        {
            if (!CommonCutHelper.GetTrimmedShapes(bool_0: true, double_0, leadPoint_0.DrawObjects))
            {
                return false;
            }

            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.Last();
            leadPoint_0.IsLeadOutAsArcSelected = false;
            leadPoint_0.IsLeadInAsArcSelected = false;
            bool flag;
            switch (drawObject.ObjectType)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint_0.LiPointOnShape = lineParameter.StartPoint;
                        leadPoint_0.LeadInPoint = lineParameter.StartPoint;
                        leadPoint_0.LeadOutPoint = drawObject2.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint_0.LoPointOnShape = leadPoint_0.LeadOutPoint;
                        flag = true;
                        break;
                    }
                case CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = (CurveTool)drawObject;
                        leadPoint_0.LiPointOnShape = curveTool.CurveParam.StartPoint;
                        leadPoint_0.LeadInPoint = curveTool.CurveParam.StartPoint;
                        leadPoint_0.LeadOutPoint = drawObject2.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint_0.LoPointOnShape = leadPoint_0.LeadOutPoint;
                        flag = true;
                        break;
                    }
                case CommonEnums.eShape.Circle:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, 0.0, bool_0: true);
                        leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                        leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                        flag = true;
                        break;
                    }
            }
            if (flag)
            {
                smethod_24(leadPoint_0, null);
            }
            return flag;
        }

        private static bool smethod_26(LeadPoint leadPoint_0, double double_0)
        {
            if (!CommonCutHelper.GetTrimmedShapes(bool_0: true, double_0, leadPoint_0.CuttingDrawingObjects))
            {
                return false;
            }

            IDrawObject drawObject = leadPoint_0.CuttingDrawingObjects.First();
            IDrawObject drawObject2 = leadPoint_0.CuttingDrawingObjects.Last();
            leadPoint_0.IsLeadOutAsArcSelected = false;
            leadPoint_0.IsLeadInAsArcSelected = false;
            bool flag;
            switch (drawObject.ObjectType)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint_0.LiPointOnShape = lineParameter.StartPoint;
                        leadPoint_0.LeadInPoint = lineParameter.StartPoint;
                        leadPoint_0.LeadOutPoint = drawObject2.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint_0.LoPointOnShape = leadPoint_0.LeadOutPoint;
                        flag = true;
                        break;
                    }
                case CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = (CurveTool)drawObject;
                        leadPoint_0.LiPointOnShape = curveTool.CurveParam.StartPoint;
                        leadPoint_0.LeadInPoint = curveTool.CurveParam.StartPoint;
                        leadPoint_0.LeadOutPoint = drawObject2.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint_0.LoPointOnShape = leadPoint_0.LeadOutPoint;
                        flag = true;
                        break;
                    }
                case CommonEnums.eShape.Circle:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, 0.0, bool_0: true);
                        leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                        leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                        flag = true;
                        break;
                    }
            }
            if (flag)
            {
                smethod_24(leadPoint_0, null);
            }
            return flag;
        }

        private bool method_12(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool> func_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            leadPoint_0.IsLeadOutAsArcSelected = false;
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool)
            {
                method_13(idrawObject_0 as LineTool, leadPoint_0, configuration_0);
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                method_14(idrawObject_0 as CurveTool, leadPoint_0, configuration_0);
            }
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool)
            {
                method_15(idrawObject_1 as LineTool, leadPoint_0, configuration_0);
            }
            else
            {
                if (!(idrawObject_1 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                method_16(idrawObject_1 as CurveTool, leadPoint_0, configuration_0);
            }
            if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_0, list_0) && func_0 != null)
            {
                func_0();
                if (!Class206.bool_3)
                {
                    throw new NotImplementedException();
                }
                bool_1 = false;
            }
            smethod_24(leadPoint_0, configuration_0);
            return true;
        }

        private void method_13(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            ShapeHelper.GetShapeAngle(idrawObject_0);
            double double_ = leadPoint_0.LeadInLength;
            double double_2 = leadPoint_0.LeadInRadius;
            double double_3 = leadPoint_0.LeadInLength;
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_2, ref double_, ref double_3, ref double_4, ref double_5, ref double_6);
            }
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject drawObject = null;
            LineTool lineTool = null;
            LineTool lineTool_ = null;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                lineTool = idrawObject_0 as LineTool;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
            {
                lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(idrawObject_0 as CurveTool, bool_0: true);
            }
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                {
                    lineTool_ = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    lineTool_ = ShapeHelper.GetLineSegmentFragmentFromCurve(drawObject as CurveTool, bool_0: false);
                }
            }
            double num2 = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num3 = num2 == -1.0 || num2.EqualsInPrecision4(0.0) ? lineTool.LineParam.Angle + 90.0 : lineTool.LineParam.Angle + num2 / 2.0;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                num3 = (num2 == -1.0 || num2.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 90.0) : (lineTool.LineParam.Angle + num2 / 2.0);
            }
            leadPoint_0.IsLeadInAsArcSelected = false;
            if (!isModified)
            {
                double_3 = 2.0 * num + mExtraOffsetDistance;
            }
            if (configuration_0.PipeZeroLeadInOut)
            {
                double_3 = 0.0;
                num3 = 0.0;
            }
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num3, bool_0: true);
            CloseShapeTool originalSideCloseShape = (leadPoint_0 as CutEdgeNotCutEdgeLeadPoint).OriginalSideCloseShape;
            if (!originalSideCloseShape.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
            {
                num3 += 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                {
                    num3 -= 180.0;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num3, bool_0: true);
            }
            leadPoint_0.LeadInLength = double_3;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void method_14(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double double_ = leadPoint_0.LeadInLength;
            double double_2 = leadPoint_0.LeadInRadius;
            double double_3 = leadPoint_0.LeadInLength;
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_2, ref double_, ref double_3, ref double_4, ref double_5, ref double_6);
            }
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            LineTool lineTool_ = null;
            LineTool lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
            double num2 = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num3 = num2 == -1.0 || num2.EqualsInPrecision4(0.0) ? lineTool.LineParam.Angle + 90.0 : lineTool.LineParam.Angle + num2 / 2.0;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                num3 = (num2 == -1.0 || num2.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 90.0) : (lineTool.LineParam.Angle - num2 / 2.0);
            }
            UnitPoint startPoint = curveTool_0.CurveParam.StartPoint;
            _ = LeadHelper.MaterialThickness;
            leadPoint_0.LiPointOnShape = startPoint;
            double_2 = 3.0 * num;
            double_ = double_2 * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            double num4 = curveTool_0.CurveParam.Radius * 2.0;
            if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                double_2 = num4 / 4.0;
                double_ = 0.79 * num4 + mExtraOffsetDistance;
                leadPoint_0.LeadInRadius = double_2;
                leadPoint_0.LeadInLength = double_;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num3, bool_0: true);
                CloseShapeTool originalSideCloseShape = (leadPoint_0 as CutEdgeNotCutEdgeLeadPoint).OriginalSideCloseShape;
                if (!originalSideCloseShape.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
                {
                    num3 += 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num3, bool_0: true);
                }
                leadPoint_0.LeadInLength = double_3;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
            }
            else
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
            }
        }

        private void method_15(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            ShapeHelper.GetShapeAngle(idrawObject_0);
            double double_ = CommonConstants.MMScan;
            double double_2 = CommonConstants.MMScan;
            double double_3 = CommonConstants.MMScan;
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_4, ref double_5, ref double_6, ref double_2, ref double_, ref double_3);
            }
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_3, ref double_, ref double_2);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject drawObject = null;
            LineTool lineTool = null;
            LineTool lineTool_ = null;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                lineTool = idrawObject_0 as LineTool;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
            {
                lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(idrawObject_0 as CurveTool, bool_0: false);
            }
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                {
                    lineTool_ = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    lineTool_ = ShapeHelper.GetLineSegmentFragmentFromCurve(drawObject as CurveTool, bool_0: true);
                }
            }
            double num = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num2;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                num2 = (num == -1.0 || num.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 45.0) : (lineTool.LineParam.Angle - num / 2.0);
            }
            else
            {
                num2 = (num == -1.0 || num.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle + 45.0) : (lineTool.LineParam.Angle + num / 2.0);
            }
            leadPoint_0.IsLeadOutAsArcSelected = false;
            if (configuration_0.PipeZeroLeadInOut)
            {
                double_3 = 0.0;
                num2 = 0.0;
            }
            if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero(configuration_0.MachineId, configuration_0.MaterialId, configuration_0.MaterialTypeId, configuration_0.MaterialThicknessId))
            {
                double_3 = 0.0;
                double_ = 0.0;
                double_2 = 0.0;
                leadPoint_0.LeadOutRadius = double_2;
                leadPoint_0.LeadOutLength = double_;
            }
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, num2, bool_0: true);
            leadPoint_0.LeadOutLength = double_3;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void method_16(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double double_ = CommonConstants.MMScan;
            double double_2 = CommonConstants.MMScan;
            double double_3 = CommonConstants.MMScan;
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_4, ref double_5, ref double_6, ref double_2, ref double_, ref double_3);
            }
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_3, ref double_, ref double_2);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            leadPoint_0.IsLeadOutAsArcSelected = false;
            ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            LineTool lineTool_ = null;
            LineTool lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
            double num = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num2;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                num2 = (num == -1.0 || num.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 45.0) : (lineTool.LineParam.Angle - num / 2.0);
            }
            else
            {
                num2 = (num == -1.0 || num.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle + 45.0) : (lineTool.LineParam.Angle + num / 2.0);
            }
            UnitPoint endPoint = curveTool_0.CurveParam.EndPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero(configuration_0.MachineId, configuration_0.MaterialId, configuration_0.MaterialTypeId, configuration_0.MaterialThicknessId))
            {
                double_3 = 0.0;
                double_ = 0.0;
                double_2 = leadPoint_0.LeadOutRadius = 0.0;
                leadPoint_0.LeadOutLength = double_;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                {
                    num2 += 180.0;
                }
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                {
                    num2 -= 360.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, num2, bool_0: true);
                CloseShapeTool originalSideCloseShape = (leadPoint_0 as CutEdgeNotCutEdgeLeadPoint).OriginalSideCloseShape;
                if (!originalSideCloseShape.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead))
                {
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(double_1: (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? (num2 + 180.0) : (num2 - 180.0), unitPoint_0: leadPoint_0.LoPointOnShape, double_0: double_3, bool_0: true);
                }
                leadPoint_0.LeadOutLength = double_3;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
            }
            else
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
            }
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            return base.Move(offset);
        }

        public override bool Rotate(double degree, UnitPoint refPoint)
        {
            if (targetCloseShape != null)
            {
                targetCloseShape.RotateShape(degree, refPoint);
            }
            return base.Rotate(degree, refPoint);
        }

        public override bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return DrawObjects.Any((IDrawObject idrawObject_0) => ShapeHelper.smethod_105(idrawObject_0, point, halfLineWidth));
        }

        public bool IsLeadOnSameObject(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint_0)
        {
            CloseShapeTool closeShapeTool = targetCloseShape;
            CloseShapeTool closeShapeTool_0 = cutEdgeNotCutEdgeLeadPoint_0.targetCloseShape;
            if (closeShapeTool != null && closeShapeTool_0 != null)
            {
                return closeShapeTool.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id));
            }
            return false;
        }

        protected override LeadPoint CloneMember()
        {
            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = new(this, bool_0: true);
            cutEdgeNotCutEdgeLeadPoint.CuttingDirection = CuttingDirection;
            cutEdgeNotCutEdgeLeadPoint.OriginalSideCloseShape = OriginalSideCloseShape;
            cutEdgeNotCutEdgeLeadPoint.targetCloseShape = targetCloseShape.CloneWithSameId();
            return cutEdgeNotCutEdgeLeadPoint;
        }
    }
}
