using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public class LastCutEdgeLeadPoint : LeadPoint
    {
        private static bool isInnerCloseShape;

        private static double mExtraOffsetDistance { get; set; }

        private static List<CloseShapeTool> mLastCutCloseShapes { get; set; }

        [ProtoMember(1)]
        private bool mIsNonTransitBevelEdgesCase { get; set; }

        [ProtoMember(2, AsReference = true)]
        private CloseShapeTool targetCloseShape { get; set; }

        public CloseShapeTool OriginalTargetCloseShape => targetCloseShape;

        [ProtoMember(3, AsReference = true)]
        public CloseShapeTool OriginalSideCloseShape { get; set; }

        [ProtoMember(4)]
        public bool HasLastCut { get; set; }

        public LastCutEdgeLeadPoint()
        {
            CuttingDirection = CommonEnums.eRotationDirection.CW;
        }

        public LastCutEdgeLeadPoint(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0)
            : base(lastCutEdgeLeadPoint_0)
        {
            CuttingDirection = CommonEnums.eRotationDirection.CW;
        }

        public LastCutEdgeLeadPoint(LastCutEdgeLeadPoint lastCutEdgeLeadPoint_0, bool bool_0)
            : base(lastCutEdgeLeadPoint_0, bool_0)
        {
            CuttingDirection = CommonEnums.eRotationDirection.CW;
        }

        public LastCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0 = false)
            : base(newLeadPointInput_0.GetLeadSettings(), !(newLeadPointInput_0.TargetShape as CloseShapeTool).IsOuterShape)
        {
            IsLiloPointOnShapeDifferent = true;
            mIsNonTransitBevelEdgesCase = bool_0;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
            Type = newLeadPointInput_0.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.eOperationMode.Cutting;
            targetCloseShape = newLeadPointInput_0.TargetShape as CloseShapeTool;
            isInnerCloseShape = !targetCloseShape.IsOuterShape;
            DrawObjects = targetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            IsOuterLead = !isInnerCloseShape;
            if (!method_5(newLeadPointInput_0, this))
            {
                throw new LeadPointFailedException();
            }
        }

        public LastCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0, LeadPoint leadPoint_0, bool bool_0 = false)
            : base(newLeadPointInput_0.GetLeadSettings(), !(newLeadPointInput_0.TargetShape as CloseShapeTool).IsOuterShape)
        {
            IsLiloPointOnShapeDifferent = true;
            if (newLeadPointInput_0.BevelType != BevelCuttingType.Side)
            {
                mIsNonTransitBevelEdgesCase = bool_0;
            }
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            OriginalSideCloseShape = newLeadPointInput_0.OriginalSideCloseShape;
            Type = newLeadPointInput_0.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW;
            OperationMode = CommonEnums.eOperationMode.Cutting;
            targetCloseShape = newLeadPointInput_0.TargetShape as CloseShapeTool;
            isInnerCloseShape = !targetCloseShape.IsOuterShape;
            DrawObjects = targetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            IsOuterLead = !isInnerCloseShape;
            if (leadPoint_0 != null && leadPoint_0.IsModified)
            {
                CopyValuesFromLeadPoint(leadPoint_0);
            }
            SetManualCuttingDirectionSettings(newLeadPointInput_0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
            if (!method_6(newLeadPointInput_0, this))
            {
                throw new LeadPointFailedException();
            }
        }

        internal static void smethod_24(List<CloseShapeTool> list_0)
        {
            List<CloseShapeTool> list_1 = new();
            list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                list_1.Add(ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true));
            });
            List<CloseShapeTool> list_2 = new();
            list_2 = ShapeHelper.smethod_56(list_1, list_2, bool_0: false, bool_1: true, CommonConstants.MeetTolerance);
            if (list_2 != null && list_2.Count != 0)
            {
                if (list_2.Count == list_0.Count)
                {
                    mLastCutCloseShapes = list_2;
                }
                mLastCutCloseShapes = list_0;
            }
            else
            {
                mLastCutCloseShapes = list_0;
            }
        }

        internal static void smethod_25(List<CloseShapeTool> list_0)
        {
            List<CloseShapeTool> list_1 = new();
            list_0.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                list_1.Add(ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool_0: true));
            });
            List<CloseShapeTool> list_2 = new();
            list_2 = ShapeHelper.smethod_56(list_1, list_2, bool_0: false, bool_1: true, CommonConstants.MeetTolerance);
            if (list_2 != null && list_2.Count != 0)
            {
                if (list_2.Count == list_0.Count)
                {
                    mLastCutCloseShapes = list_2;
                }
                mLastCutCloseShapes = list_0;
            }
            else
            {
                mLastCutCloseShapes = list_0;
            }
        }

        private bool method_5(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            bool bool_ = true;
            List<IDrawObject> drawObjects2 = drawObjects;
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
                leadPoint_0.IsLeadOutAsArcSelected = false;
                leadPoint_0.IsLeadInAsArcSelected = false;
                return method_26(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, configuration, newLeadPointInput_0.BevelType, ref bool_, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.WarnIntersectionAction);
            }
            return method_8(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.WarnIntersectionAction);
        }

        private bool method_6(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0)
        {
            List<IDrawObject> list_ = leadPoint_0.DrawObjects.CloneWithSameId();
            bool bool_ = true;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject = list_.First();
            while (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
            {
                leadPoint_0.DrawObjects.Remove(drawObject);
                drawObject = list_.First();
            }
            IDrawObject drawObject2 = list_.Last();
            while (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
            {
                list_.Remove(drawObject2);
                drawObject2 = list_.Last();
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject2);
            leadPoint_0.LiPointOnShape = startPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                leadPoint_0.IsLeadOutAsArcSelected = false;
                leadPoint_0.IsLeadInAsArcSelected = false;
                return method_27(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.WarnIntersectionAction);
            }
            return method_9(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_, newLeadPointInput_0.NestedShapes, newLeadPointInput_0.WarnIntersectionAction);
        }

        private void method_7(LeadPoint leadPoint_0, Configuration configuration_0)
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

        protected override LeadPoint CloneMember()
        {
            LastCutEdgeLeadPoint lastCutEdgeLeadPoint = new(this, bool_0: true);
            lastCutEdgeLeadPoint.CuttingDirection = CuttingDirection;
            lastCutEdgeLeadPoint.OriginalSideCloseShape = OriginalSideCloseShape;
            lastCutEdgeLeadPoint.HasLastCut = HasLastCut;
            return lastCutEdgeLeadPoint;
        }

        private bool method_8(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool> func_0)
        {
            BevelCuttingType bevelCuttingType = bevelCuttingType_0;
            BevelCuttingType bevelCuttingType2 = bevelCuttingType_0;
            if (!bool_0)
            {
                if (IsSideAndBevelTransitionApplicable(idrawObject_0))
                {
                    bevelCuttingType = GetTransitType(idrawObject_0);
                }
                if (IsSideAndBevelTransitionApplicable(idrawObject_1))
                {
                    bevelCuttingType2 = GetTransitType(idrawObject_1);
                }
            }
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool)
            {
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    method_10(idrawObject_0 as LineTool, leadPoint_0, configuration_0);
                }
                else
                {
                    method_14(idrawObject_0 as LineTool, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    method_18(idrawObject_0 as CurveTool, leadPoint_0, bool_0, configuration_0);
                }
                else
                {
                    method_22(idrawObject_0 as CurveTool, leadPoint_0, configuration_0);
                }
            }
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType2);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool)
            {
                if (bevelCuttingType2 == BevelCuttingType.Side)
                {
                    method_12(idrawObject_1 as LineTool, leadPoint_0, configuration_0);
                }
                else
                {
                    method_16(idrawObject_1 as LineTool, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (!(idrawObject_1 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                if (bevelCuttingType2 == BevelCuttingType.Side)
                {
                    method_20(idrawObject_1 as CurveTool, leadPoint_0, bool_0, configuration_0);
                }
                else
                {
                    method_24(idrawObject_1 as CurveTool, leadPoint_0, configuration_0);
                }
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
            method_7(leadPoint_0, configuration_0);
            return true;
        }

        private bool method_9(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool> func_0)
        {
            BevelCuttingType bevelCuttingType = bevelCuttingType_0;
            BevelCuttingType bevelCuttingType2 = bevelCuttingType_0;
            if (!bool_0)
            {
                if (IsSideAndBevelTransitionApplicable(idrawObject_0))
                {
                    bevelCuttingType = GetTransitType(idrawObject_0);
                }
                if (IsSideAndBevelTransitionApplicable(idrawObject_1))
                {
                    bevelCuttingType2 = GetTransitType(idrawObject_1);
                }
            }
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool)
            {
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    method_11(idrawObject_0 as LineTool, leadPoint_0, configuration_0);
                }
                else
                {
                    method_15(idrawObject_0 as LineTool, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    method_19(idrawObject_0 as CurveTool, leadPoint_0, bool_0, configuration_0);
                }
                else
                {
                    method_23(idrawObject_0 as CurveTool, leadPoint_0, configuration_0);
                }
            }
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType2);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool)
            {
                if (bevelCuttingType2 == BevelCuttingType.Side)
                {
                    method_13(idrawObject_1 as LineTool, leadPoint_0, configuration_0);
                }
                else
                {
                    method_17(idrawObject_1 as LineTool, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (!(idrawObject_1 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                if (bevelCuttingType2 == BevelCuttingType.Side)
                {
                    method_21(idrawObject_1 as CurveTool, leadPoint_0, bool_0, configuration_0);
                }
                else
                {
                    method_25(idrawObject_1 as CurveTool, leadPoint_0, configuration_0);
                }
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
            bool result = true;
            bool bool_2 = !bool_0;
            if (bevelCuttingType_0 != BevelCuttingType.Side)
            {
                result = (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == leadPoint_0.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_0, leadPoint_0.Type, bool_2, bool_3: false, bool_4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint_0, leadPoint_0.Type, bool_2, bool_3: false, bool_4: false);
            }
            method_7(leadPoint_0, configuration_0);
            return result;
        }

        private void method_10(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            double num = leadPoint_0.LeadInLength;
            double num2 = leadPoint_0.LeadInRadius;
            double leadInAngle = leadPoint_0.LeadInAngle;
            double num3 = leadPoint_0.LeadInLength;
            double num4 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings))
            {
                leadPoint_0.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && num2 != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        num2 = 3.0 * num4;
                        num = num2 * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                    }
                    double num5 = num / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool_0: false);
                    double num6 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                    if (num != 0.0 && num2 != 0.0)
                    {
                        double double_ = num6 - num5;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_, bool_0: true);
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
            }
            else
            {
                double num7 = shapeAngle;
                double num8 = leadInAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    num8 = num7 + 180.0;
                    num3 = 2.0 * num4 + mExtraOffsetDistance;
                }
                else
                {
                    num8 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num3, num8, bool_0: true);
                leadPoint_0.LeadInLength = num3;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
            }
        }

        private void method_11(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            double num = leadPoint_0.LeadInLength;
            double num2 = leadPoint_0.LeadInRadius;
            double leadInAngle = leadPoint_0.LeadInAngle;
            double num3 = leadPoint_0.LeadInLength;
            double num4 = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                num3 = (leadPoint_0.LeadInObject.ShapeParam as LineParameter).Length;
            }
            if (!useManualLeadInLeadOutSettings)
            {
                leadPoint_0.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && num2 != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        num2 = 3.0 * num4;
                        num = num2 * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                    }
                    double num5 = num / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool_0: false);
                    double num6 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                    if (num != 0.0 && num2 != 0.0)
                    {
                        double double_ = num6 - num5;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_, bool_0: true);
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
            double num7 = shapeAngle;
            double num8 = leadInAngle;
            if (!useManualLeadInLeadOutSettings)
            {
                num8 = num7 + 180.0;
                if (!leadPoint_0.IsModified)
                {
                    num3 = 2.0 * num4 + mExtraOffsetDistance;
                }
            }
            else
            {
                num8 = shapeAngle + 180.0 - leadInAngle;
            }
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num3, num8, bool_0: true);
            leadPoint_0.LeadInLength = num3;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void method_12(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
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
                    double double_4 = num3 + num2;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_4, bool_0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
            }
            else
            {
                double double_5 = shapeAngle + leadPoint_0.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    double_5 = shapeAngle + 180.0;
                    double_3 = num + mExtraOffsetDistance;
                }
                if (isInnerCloseShape && leadPoint_0.Type != BevelCuttingType.Side)
                {
                    double_3 = 0.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, double_5, bool_0: true);
                leadPoint_0.LeadOutLength = double_3;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
            }
        }

        private void method_13(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutAngle;
            double double_4 = leadPoint_0.LeadOutLength;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            double double_8 = 0.0;
            if (leadPoint_0.IsModified)
            {
                LeadStrategyHelper.GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_0, leadPoint_0.DrawObjects, ref double_5, ref double_6, ref double_7, ref double_8, ref double_2, ref double_, ref double_4, ref double_3);
            }
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_, ref double_2, ref double_4);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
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
                    double double_9 = num3 + num2;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_9, bool_0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
                return;
            }
            double double_10 = shapeAngle + leadPoint_0.LeadOutAngle;
            if (!useManualLeadInLeadOutSettings)
            {
                shapeAngle += 180.0;
                double_10 = shapeAngle + 180.0;
                if (!IsModified)
                {
                    double_4 = num + mExtraOffsetDistance;
                }
            }
            if (isInnerCloseShape && leadPoint_0.Type != BevelCuttingType.Side)
            {
                double_3 = 0.0;
                double_4 = 0.0;
            }
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_4, double_10, bool_0: true);
            leadPoint_0.LeadOutLength = double_4;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void method_14(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            double leadInLength = leadPoint_0.LeadInLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            leadInLength = 2.0 * num + mExtraOffsetDistance;
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            double num2 = shapeAngle;
            double double_ = num2 + 180.0;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_, bool_0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void method_15(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            double leadInLength = leadPoint_0.LeadInLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            leadInLength = 2.0 * num + mExtraOffsetDistance;
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                leadInLength = (leadPoint_0.LeadInObject.ShapeParam as LineParameter).Length;
            }
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            double num2 = shapeAngle;
            double double_ = num2 + 180.0;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_, bool_0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void method_16(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            double leadOutLength = leadPoint_0.LeadOutLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            leadOutLength = num + mExtraOffsetDistance;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_71(ref leadOutLength);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            shapeAngle += 180.0;
            double double_ = shapeAngle + 180.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_, bool_0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void method_17(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            double leadOutLength = leadPoint_0.LeadOutLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            leadOutLength = num + mExtraOffsetDistance;
            if (leadPoint_0.IsModified && leadPoint_0.LeadOutObject is LineTool)
            {
                leadOutLength = (leadPoint_0.LeadOutObject.ShapeParam as LineParameter).Length;
            }
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_71(ref leadOutLength);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            shapeAngle += 180.0;
            double double_ = shapeAngle + 180.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_, bool_0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void method_18(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            double leadInLength = leadPoint_0.LeadInLength;
            double leadInRadius = leadPoint_0.LeadInRadius;
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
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
                        double num3 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadInRadius, bool_0: false);
                        double double_ = (!bool_0) ? (num2 - num3 + 180.0) : (num2 - num3);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadInRadius, double_, bool_0: true);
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
                            num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double double_2 = (!bool_0) ? (num2 + 90.0 - leadPoint_0.LeadInAngle) : (num2 - 90.0 - leadPoint_0.LeadInAngle);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_2, bool_0: true);
                    }
                    return;
                }
                leadPoint_0.IsLeadInAsArcSelected = true;
                leadInRadius = 3.0 * num;
                leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                double double_3 = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_3 = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_3))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_3))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num4 = curveTool_0.CurveParam.Radius * 2.0;
                if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    leadInRadius = num4 / 4.0;
                    leadInLength = 0.79 * num4;
                    leadPoint_0.LeadInRadius = leadInRadius;
                    leadPoint_0.LeadInLength = leadInLength;
                }
                double num5 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num2 + 180.0), leadInRadius, bool_0: false);
                double double_4 = num2 - num5;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadInRadius, double_4, bool_0: true);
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
                    double num6 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadInRadius, bool_0: false);
                    double double_5 = (!bool_0) ? (num2 - num6 + 180.0) : (num2 - num6);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadInRadius, double_5, bool_0: true);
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
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double double_6 = (!bool_0) ? (num2 + 90.0 - leadPoint_0.LeadInAngle) : (num2 - 90.0 - leadPoint_0.LeadInAngle);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_6, bool_0: true);
                }
                return;
            }
            leadPoint_0.IsLeadInAsArcSelected = true;
            leadInRadius = 3.0 * num;
            leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_7 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_7 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as CurveTool, double_7))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_7))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num7 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num2), leadInRadius, bool_0: false);
                double num8 = num2 - num7 + 180.0;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, leadInRadius, num8, bool_0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint4;
                leadPoint_0.LeadInLength = leadInLength;
                leadPoint_0.LeadInRadius = leadInRadius;
                leadPoint_0.LeadInAngle = num8;
            }
            else
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
            }
        }

        private void method_19(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            double double_ = leadPoint_0.LeadInLength;
            double double_2 = leadPoint_0.LeadInRadius;
            double double_3 = leadPoint_0.LeadInAngle;
            double double_4 = leadPoint_0.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            double double_8 = 0.0;
            bool isModified;
            if (isModified = leadPoint_0.IsModified)
            {
                LeadStrategyHelper.GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_0, leadPoint_0.DrawObjects, ref double_2, ref double_, ref double_4, ref double_3, ref double_5, ref double_6, ref double_7, ref double_8);
            }
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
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
                        double num3 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadInRadius, bool_0: false);
                        double double_9 = (!bool_0) ? (num2 - num3 + 180.0) : (num2 - num3);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadInRadius, double_9, bool_0: true);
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
                            num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double double_10 = (!bool_0) ? (num2 + 90.0 - leadPoint_0.LeadInAngle) : (num2 - 90.0 - leadPoint_0.LeadInAngle);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_10, bool_0: true);
                    }
                    return;
                }
                leadPoint_0.IsLeadInAsArcSelected = true;
                double_2 = 3.0 * num;
                double_ = double_2 * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                double double_11 = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_11 = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_11))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_11))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num4 = curveTool_0.CurveParam.Radius * 2.0;
                if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    double_2 = num4 / 4.0;
                    double_ = 0.79 * num4;
                    leadPoint_0.LeadInRadius = double_2;
                    leadPoint_0.LeadInLength = double_;
                }
                double num5 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num2 + 180.0), double_2, bool_0: false);
                double double_12 = num2 - num5;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_12, bool_0: true);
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
                    double num6 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadInRadius, bool_0: false);
                    double double_13 = (!bool_0) ? (num2 - num6 + 180.0) : (num2 - num6);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadInRadius, double_13, bool_0: true);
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
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double double_14 = (!bool_0) ? (num2 + 90.0 - leadPoint_0.LeadInAngle) : (num2 - 90.0 - leadPoint_0.LeadInAngle);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_14, bool_0: true);
                }
                return;
            }
            leadPoint_0.IsLeadInAsArcSelected = true;
            if (!isModified)
            {
                double_2 = 3.0 * num;
                double_ = double_2 * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_15 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_15 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as CurveTool, double_15))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_15))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num7 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num2), double_2, bool_0: false);
                double num8 = num2 - num7 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    num8 = num2 + num7 - 180.0;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, num8, bool_0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint4;
                leadPoint_0.LeadInLength = double_;
                leadPoint_0.LeadInRadius = double_2;
                leadPoint_0.LeadInAngle = num8;
            }
            else
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
            }
        }

        private void method_20(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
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
                        double double_4 = (!bool_0) ? (num2 + num3 + 180.0) : (num2 + num3);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadOutRadius, double_4, bool_0: true);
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
                        double double_5 = (!bool_0) ? (num2 - 90.0 + leadPoint_0.LeadOutAngle) : (num2 + 90.0 + leadPoint_0.LeadOutAngle);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_5, bool_0: true);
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
                    double double_6 = -1.0;
                    if (originalSideObject == curveTool_0)
                    {
                        double_6 = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_6))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_6))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num4 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num2 + 180.0), double_2, bool_0: false);
                    double double_7 = num2 + num4;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_7, bool_0: true);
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
                    double double_8 = (!bool_0) ? (num2 + num5 + 180.0) : (num2 + num5);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadOutRadius, double_8, bool_0: true);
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
                    double double_9 = (!bool_0) ? (num2 - 90.0 + leadPoint_0.LeadOutAngle) : (num2 + 90.0 + leadPoint_0.LeadOutAngle);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_9, bool_0: true);
                }
                return;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            double_2 = 3.0 * num;
            double_ = 1.5 * num + mExtraOffsetDistance;
            if (double_ != 0.0 && double_2 != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_10 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_10 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as CurveTool, double_10))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_10))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num6 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num2), double_2, bool_0: false);
                double num7 = num2 + num6 + 180.0;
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

        private void method_21(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutAngle;
            double double_4 = leadPoint_0.LeadOutLength;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_, ref double_2, ref double_4);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            double double_8 = 0.0;
            if (leadPoint_0.IsModified)
            {
                LeadStrategyHelper.GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_0, leadPoint_0.DrawObjects, ref double_5, ref double_6, ref double_7, ref double_8, ref double_2, ref double_, ref double_4, ref double_3);
            }
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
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
                        double double_9 = (!bool_0) ? (num2 + num3 + 180.0) : (num2 + num3);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadOutRadius, double_9, bool_0: true);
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
                        double double_10 = (!bool_0) ? (num2 - 90.0 + leadPoint_0.LeadOutAngle) : (num2 + 90.0 + leadPoint_0.LeadOutAngle);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_10, bool_0: true);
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
                    double double_11 = -1.0;
                    if (originalSideObject == curveTool_0)
                    {
                        double_11 = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_11))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_11))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num4 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num2 + 180.0), double_2, bool_0: false);
                    double double_12 = num2 + num4;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_12, bool_0: true);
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
                    double double_13 = (!bool_0) ? (num2 + num5 + 180.0) : (num2 + num5);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadOutRadius, double_13, bool_0: true);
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
                    double double_14 = (!bool_0) ? (num2 - 90.0 + leadPoint_0.LeadOutAngle) : (num2 + 90.0 + leadPoint_0.LeadOutAngle);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_14, bool_0: true);
                }
                return;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            if (!IsModified)
            {
                double_2 = 3.0 * num;
                double_ = 1.5 * num + mExtraOffsetDistance;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_15 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_15 = BevelShapeHelper.smethod_10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as CurveTool, double_15))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_15))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num6 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num2), double_2, bool_0: false);
                double num7 = num2 + num6 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    num7 = num2 - num6 - 180.0;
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

        private void method_22(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            double leadInRadius = leadPoint_0.LeadInRadius;
            double leadInLength = leadPoint_0.LeadInLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            leadInRadius = 3.0 * num;
            leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
            double double_ = -1.0;
            if (originalSideObject == curveTool_0)
            {
                double_ = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
            }
            if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
            {
                num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_2 = num2;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_2, bool_0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void method_23(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            double leadInRadius = leadPoint_0.LeadInRadius;
            double leadInLength = leadPoint_0.LeadInLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            leadInRadius = 3.0 * num;
            leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
            if (leadPoint_0.IsModified && leadPoint_0.LeadInObject is LineTool)
            {
                leadInLength = (leadPoint_0.LeadInObject.ShapeParam as LineParameter).Length;
            }
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
            double double_ = -1.0;
            if (originalSideObject == curveTool_0)
            {
                double_ = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
            }
            if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
            {
                num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_2 = num2;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_2, bool_0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void method_24(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double leadOutRadius = leadPoint_0.LeadOutRadius;
            double leadOutLength = leadPoint_0.LeadOutLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            leadOutRadius = 3.0 * num;
            leadOutLength = 1.5 * num + mExtraOffsetDistance;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_72(ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                return;
            }
            CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
            num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
            double double_ = -1.0;
            if (originalSideObject == curveTool_0)
            {
                double_ = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
            }
            if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
            {
                num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_2 = num2 - 45.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_2, bool_0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void method_25(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double leadOutRadius = leadPoint_0.LeadOutRadius;
            double leadOutLength = leadPoint_0.LeadOutLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            leadOutRadius = 3.0 * num;
            leadOutLength = 1.5 * num + mExtraOffsetDistance;
            if (leadPoint_0.IsModified && leadPoint_0.LeadOutObject is LineTool)
            {
                leadOutLength = (leadPoint_0.LeadOutObject.ShapeParam as LineParameter).Length;
            }
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_72(ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                return;
            }
            CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
            num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
            double double_ = -1.0;
            if (originalSideObject == curveTool_0)
            {
                double_ = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
            }
            if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
            {
                num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_2 = num2 - 45.0;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
            {
                double_2 = num2 + 45.0;
            }
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_2, bool_0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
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
            bool result;
            if (result = base.Rotate(degree, refPoint))
            {
                CAxisHelper.ReCalculateCAxis(this);
            }
            return result;
        }

        private bool method_26(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool> func_0)
        {
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool)
            {
                if (mIsNonTransitBevelEdgesCase)
                {
                    method_32(idrawObject_0, leadPoint_0, configuration_0);
                }
                else
                {
                    method_28(idrawObject_0 as LineTool, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                if (mIsNonTransitBevelEdgesCase)
                {
                    method_34(idrawObject_0 as CurveTool, leadPoint_0, configuration_0);
                }
                else
                {
                    method_29(idrawObject_0 as CurveTool, leadPoint_0, configuration_0);
                }
            }
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool)
            {
                if (mIsNonTransitBevelEdgesCase)
                {
                    method_35(idrawObject_1, leadPoint_0, configuration_0);
                }
                else
                {
                    method_30(idrawObject_1 as LineTool, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (!(idrawObject_1 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                if (mIsNonTransitBevelEdgesCase)
                {
                    method_37(idrawObject_1 as CurveTool, leadPoint_0, configuration_0);
                }
                else
                {
                    method_31(idrawObject_1 as CurveTool, leadPoint_0, configuration_0);
                }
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
            method_7(leadPoint_0, configuration_0);
            return true;
        }

        private bool method_27(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool> func_0)
        {
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool)
            {
                if (mIsNonTransitBevelEdgesCase)
                {
                    method_33(idrawObject_0, leadPoint_0, configuration_0);
                }
                else
                {
                    method_28(idrawObject_0 as LineTool, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                if (mIsNonTransitBevelEdgesCase)
                {
                    method_34(idrawObject_0 as CurveTool, leadPoint_0, configuration_0);
                }
                else
                {
                    method_29(idrawObject_0 as CurveTool, leadPoint_0, configuration_0);
                }
            }
            mExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool)
            {
                if (mIsNonTransitBevelEdgesCase)
                {
                    method_35(idrawObject_1, leadPoint_0, configuration_0);
                }
                else
                {
                    method_30(idrawObject_1 as LineTool, leadPoint_0, configuration_0);
                }
            }
            else
            {
                if (!(idrawObject_1 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                if (mIsNonTransitBevelEdgesCase)
                {
                    method_37(idrawObject_1 as CurveTool, leadPoint_0, configuration_0);
                }
                else
                {
                    method_31(idrawObject_1 as CurveTool, leadPoint_0, configuration_0);
                }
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
            bool flag;
            bool bool_2 = !bool_0;
            flag = (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == leadPoint_0.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_0, leadPoint_0.Type, bool_2, bool_3: false, bool_4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint_0, leadPoint_0.Type, bool_2, bool_3: false, bool_4: false);
            method_7(leadPoint_0, configuration_0);
            return flag;
        }

        private void method_28(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            ShapeHelper.GetShapeAngle(idrawObject_0);
            double leadInLength = leadPoint_0.LeadInLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject drawObject = method_38();
            double num2;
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
            num2 = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num3;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CCW)
            {
                num3 = (num2 == -1.0 || num2.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle + 90.0) : (lineTool.LineParam.Angle + num2 / 2.0);
            }
            else
            {
                num3 = (num2 == -1.0 || num2.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 90.0) : (lineTool.LineParam.Angle - num2 / 2.0);
            }
            leadPoint_0.IsLeadInAsArcSelected = false;
            leadInLength = 2.0 * num + mExtraOffsetDistance;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, num3, bool_0: true);
            if (!closeShapeTool.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
            {
                num3 += 180.0;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, num3, bool_0: true);
            }
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void method_29(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double leadInLength = leadPoint_0.LeadInLength;
            double leadInRadius = leadPoint_0.LeadInRadius;
            double leadInLength2 = leadPoint_0.LeadInLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject drawObject = method_38();
            double num2;
            LineTool lineTool;
            LineTool lineTool_ = null;
            lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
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
            num2 = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num3;
            num3 = (num2 == -1.0 || num2.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle + 90.0) : (lineTool.LineParam.Angle + num2 / 2.0);
            UnitPoint startPoint = curveTool_0.CurveParam.StartPoint;
            _ = LeadHelper.MaterialThickness;
            leadPoint_0.LiPointOnShape = startPoint;
            leadInRadius = 3.0 * num;
            leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            double num4 = curveTool_0.CurveParam.Radius * 2.0;
            if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                leadInRadius = num4 / 4.0;
                leadInLength = 0.79 * num4 + mExtraOffsetDistance;
                leadPoint_0.LeadInRadius = leadInRadius;
                leadPoint_0.LeadInLength = leadInLength;
            }
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, num3, bool_0: true);
                if (!closeShapeTool.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
                {
                    num3 += 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, num3, bool_0: true);
                }
                leadPoint_0.LeadInLength = leadInLength2;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
            }
            else
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
            }
        }

        private void method_30(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            ShapeHelper.GetShapeAngle(idrawObject_0);
            double double_ = CommonConstants.MMScan;
            double double_2 = CommonConstants.MMScan;
            double double_3 = CommonConstants.MMScan;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject drawObject = method_39();
            double num;
            LineTool lineTool_ = null;
            LineTool lineTool = null;
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
            {
                lineTool_ = idrawObject_0 as LineTool;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
            {
                lineTool_ = ShapeHelper.GetLineSegmentFragmentFromCurve(idrawObject_0 as CurveTool, bool_0: false);
            }
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                {
                    lineTool = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(drawObject as CurveTool, bool_0: true);
                }
            }
            num = LineHelper.GetAngleBetweenLines(lineTool_, lineTool);
            double num2;
            num2 = (num == -1.0 || num.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle + 45.0) : (lineTool.LineParam.Angle + num / 2.0);
            leadPoint_0.IsLeadOutAsArcSelected = false;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, num2, bool_0: true);
            leadPoint_0.LeadOutLength = double_3;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void method_31(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double double_ = CommonConstants.MMScan;
            double double_2 = CommonConstants.MMScan;
            double double_3 = CommonConstants.MMScan;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            leadPoint_0.IsLeadOutAsArcSelected = false;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject drawObject = method_39();
            double num;
            LineTool lineTool;
            LineTool lineTool2 = null;
            lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                {
                    lineTool2 = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    lineTool2 = ShapeHelper.GetLineSegmentFragmentFromCurve(drawObject as CurveTool, bool_0: true);
                }
            }
            num = LineHelper.GetAngleBetweenLines(lineTool, lineTool2);
            double num2;
            num2 = (num == -1.0 || num.EqualsInPrecision4(0.0)) ? (lineTool2.LineParam.Angle + 45.0) : (lineTool2.LineParam.Angle + num / 2.0);
            UnitPoint endPoint = curveTool_0.CurveParam.EndPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (double_ != 0.0 && double_2 != 0.0)
            {
                if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                {
                    num2 += 180.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, num2, bool_0: true);
                if (!closeShapeTool.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead))
                {
                    num2 += 180.0;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_, num2, bool_0: true);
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

        private void method_32(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            leadPoint_0.IsLeadInAsArcSelected = false;
            double leadInRadius = leadPoint_0.LeadInRadius;
            double leadInLength = leadPoint_0.LeadInLength;
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            leadInRadius = 3.0 * num;
            leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            double double_ = shapeAngle + 90.0;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_, bool_0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
        }

        private void method_33(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            leadPoint_0.IsLeadInAsArcSelected = false;
            double leadInRadius = leadPoint_0.LeadInRadius;
            double leadInLength = leadPoint_0.LeadInLength;
            if (leadInLength == 0.0)
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                return;
            }
            leadInRadius = 3.0 * num;
            leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            double double_ = shapeAngle + 90.0;
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                double_ = shapeAngle - 90.0;
            }
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_, bool_0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
        }

        private void method_34(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            double leadInRadius = leadPoint_0.LeadInRadius;
            double leadInLength = leadPoint_0.LeadInLength;
            double num = Class208.smethod_1(configuration_0, leadPoint_0.IsOuterLead);
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            leadInRadius = 3.0 * num;
            leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
            IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
            double double_ = -1.0;
            if (originalSideObject == curveTool_0)
            {
                double_ = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
            }
            if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_))
            {
                num2 = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double num3 = curveTool_0.CurveParam.Radius * 2.0;
            if (num3.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                leadInRadius = num3 / 4.0;
                leadInLength = leadPoint_0.LeadInLength = 0.79 * num3;
            }
            double double_2 = num2 + 180.0;
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadInLength, double_2, bool_0: true);
            leadPoint_0.LeadInLength = leadInLength;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void method_35(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double leadOutLength = leadPoint_0.LeadOutLength;
            leadOutLength = CommonConstants.MMScan;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_, ref double_2, ref leadOutLength);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                return;
            }
            double double_3 = shapeAngle + 45.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_3, bool_0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void method_37(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            leadPoint_0.IsLeadOutAsArcSelected = false;
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double leadOutLength = leadPoint_0.LeadOutLength;
            double num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            leadOutLength = CommonConstants.MMScan;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_, ref double_2, ref leadOutLength);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                return;
            }
            CloseShapeTool originalSideCloseShape = OriginalSideCloseShape;
            num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
            double double_3 = -1.0;
            if (originalSideObject == curveTool_0)
            {
                double_3 = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
            }
            if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, originalSideObject as CurveTool, double_3))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_3))
            {
                num = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            double double_4 = num + 180.0 - 45.0;
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadOutLength, double_4, bool_0: true);
            leadPoint_0.LeadOutLength = leadOutLength;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private IDrawObject method_38()
        {
            int num = mLastCutCloseShapes.IndexOf(targetCloseShape);
            if (num == -1)
            {
                num = mLastCutCloseShapes.IndexOf(mLastCutCloseShapes.FirstOrDefault((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.FamilyId == targetCloseShape.FamilyId));
                if (num == -1)
                {
                    return null;
                }
            }
            int previousIndex = ShapeHelper.GetPreviousIndex(num, mLastCutCloseShapes.Count);
            if (previousIndex == -1)
            {
                return null;
            }
            if (num == previousIndex)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = mLastCutCloseShapes[previousIndex];
            return closeShapeTool.CloseShapeParam.DrawingObjects.LastOrDefault();
        }

        private IDrawObject method_39()
        {
            int num = mLastCutCloseShapes.IndexOf(targetCloseShape);
            if (num == -1)
            {
                num = mLastCutCloseShapes.IndexOf(mLastCutCloseShapes.FirstOrDefault((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.FamilyId == targetCloseShape.FamilyId));
                if (num == -1)
                {
                    return null;
                }
            }
            int nextIndex = ShapeHelper.GetNextIndex(num, mLastCutCloseShapes.Count);
            if (nextIndex == -1)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = mLastCutCloseShapes[nextIndex];
            return closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault();
        }

        protected override CloseShapeTool GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

    }
}
