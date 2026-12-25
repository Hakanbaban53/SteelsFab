using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.CommonCut;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class CutEdgeNotCutEdgeLeadPoint : LeadPoint
    {

        private static bool isInnerCloseShape;

        private static double cuttingOffset;

        private static double MExtraOffsetDistance { get; set; }

        [ProtoMember(1, AsReference = true)]
        [LegacyName("targetCloseShape")]
        private CloseShapeTool? TargetCloseShape { get; set; }

        [ProtoMember(2, AsReference = true)]
        public CloseShapeTool? OriginalSideCloseShape { get; set; }

        internal CloseShapeTool RequireOriginalSideCloseShape()
        {
            return OriginalSideCloseShape
                ?? throw new InvalidOperationException("The lead point has no original side shape.");
        }

        public CutEdgeNotCutEdgeLeadPoint()
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public CutEdgeNotCutEdgeLeadPoint(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint0)
            : base(cutEdgeNotCutEdgeLeadPoint0)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public CutEdgeNotCutEdgeLeadPoint(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint0, bool bool0)
            : base(cutEdgeNotCutEdgeLeadPoint0, bool0)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public CutEdgeNotCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput0, bool bool0, bool bool1)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), !newLeadPointInput0.RequireTargetCloseShape().IsOuterShape)
        {
            IsLiloPointOnShapeDifferent = true;
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            CamShape = targetCamShape;
            OriginalSideCloseShape = newLeadPointInput0.OriginalSideCloseShape;
            Type = newLeadPointInput0.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.EOperationMode.Cutting;
            TargetCloseShape = newLeadPointInput0.TargetShape as CloseShapeTool;
            isInnerCloseShape = !(TargetCloseShape ?? throw new UnreachableException("TargetCloseShape has no value.")).IsOuterShape;
            DrawObjects = TargetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = TargetCloseShape;
            IsOuterLead = !isInnerCloseShape;
            cuttingOffset = LeadFormulas.Smethod1(newLeadPointInput0.Configuration, IsOuterLead);
            if (!TryPlaceLeads(newLeadPointInput0, this, bool0, bool1))
            {
                throw new LeadPointFailedException();
            }
            if (newLeadPointInput0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
        }

        public CutEdgeNotCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput0, LeadPoint leadPoint0, bool bool0, bool bool1)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).Configuration.DefaultLeadSettings, !newLeadPointInput0.RequireTargetCloseShape().IsOuterShape)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            IsLiloPointOnShapeDifferent = true;
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            CamShape = targetCamShape;
            OriginalSideCloseShape = newLeadPointInput0.OriginalSideCloseShape;
            Type = newLeadPointInput0.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = (CutEdgeNotCutEdgeLeadPoint)leadPoint0;
            TargetCloseShape = cutEdgeNotCutEdgeLeadPoint.OriginalDrawObject as CloseShapeTool;
            isInnerCloseShape = !(TargetCloseShape ?? throw new UnreachableException("TargetCloseShape has no value.")).IsOuterShape;
            DrawObjects = bool1 ? TargetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId() : cutEdgeNotCutEdgeLeadPoint.DrawObjects.CloneWithSameId();
            OriginalDrawObject = TargetCloseShape;
            IsOuterLead = !isInnerCloseShape;
            cuttingOffset = LeadFormulas.Smethod1(newLeadPointInput0.Configuration, IsOuterLead);
            List<IDrawObject> cuttingObjects = CuttingDrawingObjects ??= [];
            cuttingObjects.AddRange(DrawObjects.CloneWithSameId());
            if (leadPoint0 != null && leadPoint0.IsModified)
            {
                CopyValuesFromLeadPoint(leadPoint0);
            }
            SetManualCuttingDirectionSettings(newLeadPointInput0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            List<IDrawObject> list_ = cuttingObjects;
            if (LeadCuttingDirection.ManualCuttingDirection != CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            NewLeadPointInput newLeadPointInput_1 = new(TargetCloseShape, newLeadPointInput0.TargetCamShape, newLeadPointInput0.NestedShapesOrEmpty, newLeadPointInput0.Validity, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.Configuration)
            {
                OriginalSideCloseShape = newLeadPointInput0.OriginalSideCloseShape,
                BevelType = Type
            };
            if (!TryPlaceReversedLeads(newLeadPointInput_1, this, bool0, bool1))
            {
                CuttingDrawingObjects = null;
                throw new LeadPointFailedException();
            }
            if (newLeadPointInput0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
            CuttingDrawingObjects = null;
        }

        private bool TryPlaceLeads(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, bool bool_1)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            List<IDrawObject> drawObjects2 = drawObjects;
            bool bool_2 = true;
            leadPoint_0.DrawObjects = drawObjects2;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = leadPoint_0.DrawObjects.Remove(drawObject);
                drawObject = leadPoint_0.DrawObjects.First();
            }
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.Last();
            while (drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = leadPoint_0.DrawObjects.Remove(drawObject2);
                drawObject2 = leadPoint_0.DrawObjects.Last();
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject2);
            leadPoint_0.LiPointOnShape = startPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                bool bool_3 = newLeadPointInput_0.IsAllowedToValidate;
                return bool_0
                    ? newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings
                        ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_3, bool2: false)
                        : MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(this, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_3, bool1: true, OriginalSideCloseShape, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction)
                    : newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings
                    ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_3, bool2: false)
                    : TryRestoreCornerLeads(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, configuration, newLeadPointInput_0.BevelType, ref bool_2, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.WarnIntersectionAction);
            }
            if (bool_1)
            {
                return TryTrimLeadOut(leadPoint_0, LeadFormulas.Smethod1(newLeadPointInput_0.Configuration, leadPoint_0.IsOuterLead));
            }
            if (bool_0)
            {
                bool bool_4 = newLeadPointInput_0.IsAllowedToValidate;
                return newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings
                    ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_4, bool2: true)
                    : MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(this, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_4, bool1: false, OriginalSideCloseShape, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction);
            }
            return TryPlaceCornerLeads(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_2, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.WarnIntersectionAction);
        }

        private bool TryPlaceReversedLeads(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, bool bool_1)
        {
            if (leadPoint_0.CuttingDrawingObjects is not { Count: > 0 } cuttingDrawingObjects)
            {
                return false;
            }
            bool bool_2 = true;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject = cuttingDrawingObjects.First();
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = cuttingDrawingObjects.Remove(drawObject);
                drawObject = leadPoint_0.DrawObjects.First();
            }
            IDrawObject drawObject2 = cuttingDrawingObjects.Last();
            while (drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = cuttingDrawingObjects.Remove(drawObject2);
                drawObject2 = cuttingDrawingObjects.Last();
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject2);
            leadPoint_0.LiPointOnShape = startPoint;
            leadPoint_0.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                bool bool_3 = newLeadPointInput_0.IsAllowedToValidate;
                return bool_0
                    ? newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings
                        ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_3, bool2: false)
                        : MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(this, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_3, bool1: true, OriginalSideCloseShape, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction)
                    : newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings
                    ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_3, bool2: false)
                    : TryRestoreCornerLeads(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, configuration, newLeadPointInput_0.BevelType, ref bool_2, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.WarnIntersectionAction);
            }
            if (bool_1)
            {
                return TryTrimReversedLeadOut(leadPoint_0, LeadFormulas.Smethod1(newLeadPointInput_0.Configuration, leadPoint_0.IsOuterLead));
            }
            if (bool_0)
            {
                bool bool_4 = newLeadPointInput_0.IsAllowedToValidate;
                return newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings
                    ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_4, bool2: true)
                    : MicroJointLeadPoint.GenerateMicroJointLeadForCutEdgeNotCutEdgeV2(this, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_4, bool1: false, OriginalSideCloseShape, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction);
            }
            return TryPlaceCornerLeads(drawObject, drawObject2, leadPoint_0, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput_0.BevelType, ref bool_2, newLeadPointInput_0.NestedShapesOrEmpty, newLeadPointInput_0.WarnIntersectionAction);
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint_0, Configuration? configuration_0)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint_0))
            {
                configuration_0 ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint_0, LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead), configuration_0.IsLaserMachine);
            }
        }

        private bool TryPlaceCornerLeads(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_0, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool>? func_0)
        {
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool line)
            {
                PlaceLeadInOnLine(line, leadPoint_0, configuration_0);
            }
            else
            {
                if (idrawObject_0 is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadInOnCurve(curveTool, leadPoint_0, bool_0, configuration_0);
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool line2)
            {
                PlaceLeadOutOnLine(line2, leadPoint_0, configuration_0);
            }
            else
            {
                if (idrawObject_1 is not CurveTool curveTool2)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curveTool2, leadPoint_0, bool_0, configuration_0);
            }
            if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0) && func_0 != null)
            {
                _ = func_0();
                if (!LeadPartCheckState.bool_3)
                {
                    throw new NotImplementedException();
                }
                bool_1 = false;
            }
            if (!LeadStrategyHelper.TryApplyLeadBevels(leadPoint_0))
            {
                return false;
            }
            UpdatePiercingHole(leadPoint_0, configuration_0);
            return true;
        }

        private static void PlaceLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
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
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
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
                        double_ = (double_2 * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                    }
                    double num2 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool0: false);
                    double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                    if (double_ != 0.0 && double_2 != 0.0)
                    {
                        double double_7 = num3 - num2;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_7, bool0: true);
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
                    double_3 = (2.0 * num) + MExtraOffsetDistance;
                }
            }
            else
            {
                num5 = shapeAngle + 180.0 - leadInAngle;
            }
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num5, bool0: true);
            leadPoint_0.LeadInLength = double_3;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private static void PlaceLeadOutOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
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
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool0: false);
                    double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
                    double double_7 = num3 + num2;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_7, bool0: true);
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
                    double_3 = num + MExtraOffsetDistance;
                }
            }
            if (isInnerCloseShape && leadPoint_0.Type != BevelCuttingType.Side)
            {
                double_3 = 0.0;
            }
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, double_8, bool0: true);
            leadPoint_0.LeadOutLength = double_3;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void PlaceLeadInOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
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
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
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
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num) : ConversionHelper.DegressToRadians(num + 180.0), leadPoint_0.LeadInRadius, bool0: false);
                        double double_7 = (!bool_0) ? (num - num2 + 180.0) : (num - num2);
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadInRadius, double_7, bool0: true);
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
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_8, bool0: true);
                    }
                    return;
                }
                leadPoint_0.IsLeadInAsArcSelected = true;
                double_2 = 3.0 * cuttingOffset;
                double_ = (double_2 * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0);
                double double_9 = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_9 = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_9))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_9))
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
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_2, bool0: false);
                double double_10 = num - num4;
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_10, bool0: true);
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
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num) : ConversionHelper.DegressToRadians(num + 180.0), leadPoint_0.LeadInRadius, bool0: false);
                    double double_11 = (!bool_0) ? (num - num5 + 180.0) : (num - num5);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadInRadius, double_11, bool0: true);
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
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_12, bool0: true);
                }
                return;
            }
            leadPoint_0.IsLeadInAsArcSelected = true;
            if (!isModified)
            {
                double_2 = 3.0 * cuttingOffset;
                double_ = (double_2 * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_13 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_13 = BevelShapeHelper.Smethod10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject2, double_13))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_13))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num6 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num), double_2, bool0: false);
                double num7 = num - num6 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    num7 = num + num6 + 180.0;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, num7, bool0: true);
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

        private void PlaceLeadOutOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0)
        {
            double double_ = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_, ref double_2, ref double_3);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_4, ref double_5, ref double_6, ref double_2, ref double_, ref double_3);
            }
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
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
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadOutRadius, bool0: false);
                        double double_7 = (!bool_0) ? (num2 + num3 + 180.0) : (num2 + num3);
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadOutRadius, double_7, bool0: true);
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
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_8, bool0: true);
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
                        double_9 = BevelShapeHelper.Smethod10(originalSideObject, leadPoint_0.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, double_9))
                        {
                            num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, double_9))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num4 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num2 + 180.0), double_2, bool0: false);
                    double double_10 = num2 + num4;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_10, bool0: true);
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
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, (!bool_0) ? ConversionHelper.DegressToRadians(num2) : ConversionHelper.DegressToRadians(num2 + 180.0), leadPoint_0.LeadOutRadius, bool0: false);
                    double double_11 = (!bool_0) ? (num2 + num5 + 180.0) : (num2 + num5);
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_0.LeadOutRadius, double_11, bool0: true);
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
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_12, bool0: true);
                }
                return;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            if (!isModified)
            {
                double_2 = 3.0 * num;
                double_ = (1.5 * num) + MExtraOffsetDistance;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject2 = GetOriginalSideObject(curveTool_0);
                double double_13 = -1.0;
                if (originalSideObject2 == curveTool_0)
                {
                    double_13 = BevelShapeHelper.Smethod10(originalSideObject2, leadPoint_0.Type);
                }
                if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject2, double_13))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject2 as ArcTool, double_13))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num6 = double_ / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num2), double_2, bool0: false);
                double num7 = num2 + num6 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    num7 = num2 - num6 + 180.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, num7, bool0: true);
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

        public IDrawObject GetOriginalSideObject(IDrawObject idrawObject0)
        {
            if (OriginalSideCloseShape == null)
            {
                return idrawObject0;
            }
            IDrawObject? drawObject = OriginalSideCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject2 => drawObject2.Id == idrawObject0.Id);
            return drawObject ?? idrawObject0;
        }

        protected override CloseShapeTool? GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

        private static bool TryTrimLeadOut(LeadPoint leadPoint_0, double double_0)
        {
            if (!CommonCutHelper.GetTrimmedShapes(bool0: true, double_0, leadPoint_0.DrawObjects))
            {
                return false;
            }

            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.Last();
            leadPoint_0.IsLeadOutAsArcSelected = false;
            leadPoint_0.IsLeadInAsArcSelected = false;
            bool flag;
            switch (drawObject)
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
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        leadPoint_0.LiPointOnShape = curveTool.CurveParam.StartPoint;
                        leadPoint_0.LeadInPoint = curveTool.CurveParam.StartPoint;
                        leadPoint_0.LeadOutPoint = drawObject2.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint_0.LoPointOnShape = leadPoint_0.LeadOutPoint;
                        flag = true;
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, 0.0, bool0: true);
                        leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                        leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                        flag = true;
                        break;
                    }
            }
            if (flag)
            {
                UpdatePiercingHole(leadPoint_0, null);
            }
            return flag;
        }

        private static bool TryTrimReversedLeadOut(LeadPoint leadPoint_0, double double_0)
        {
            if (leadPoint_0.CuttingDrawingObjects is not { Count: > 0 } cuttingObjects
                || !CommonCutHelper.GetTrimmedShapes(bool0: true, double_0, cuttingObjects) || cuttingObjects.Count == 0)
            {
                return false;
            }

            IDrawObject drawObject = cuttingObjects.First();
            IDrawObject drawObject2 = cuttingObjects.Last();
            leadPoint_0.IsLeadOutAsArcSelected = false;
            leadPoint_0.IsLeadInAsArcSelected = false;
            bool flag;
            switch (drawObject)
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
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        leadPoint_0.LiPointOnShape = curveTool.CurveParam.StartPoint;
                        leadPoint_0.LeadInPoint = curveTool.CurveParam.StartPoint;
                        leadPoint_0.LeadOutPoint = drawObject2.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint_0.LoPointOnShape = leadPoint_0.LeadOutPoint;
                        flag = true;
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, 0.0, bool0: true);
                        leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                        leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                        flag = true;
                        break;
                    }
            }
            if (flag)
            {
                UpdatePiercingHole(leadPoint_0, null);
            }
            return flag;
        }

        private bool TryRestoreCornerLeads(IDrawObject idrawObject_0, IDrawObject idrawObject_1, LeadPoint leadPoint_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, Configuration configuration_0, BevelCuttingType bevelCuttingType_0, ref bool bool_1, List<CAMShapeTool> list_0, Func<bool>? func_0)
        {
            leadPoint_0.IsLeadInAsArcSelected = false;
            leadPoint_0.IsLeadOutAsArcSelected = false;
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = unitPoint_0;
            if (idrawObject_0 is LineTool line3)
            {
                RestoreLeadInOnLine(line3, leadPoint_0, configuration_0);
            }
            else
            {
                if (idrawObject_0 is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                RestoreLeadInOnCurve(curveTool, leadPoint_0, configuration_0);
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_1, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = unitPoint_1;
            if (idrawObject_1 is LineTool line4)
            {
                RestoreLeadOutOnLine(line4, leadPoint_0, configuration_0);
            }
            else
            {
                if (idrawObject_1 is not CurveTool curveTool2)
                {
                    throw new NotImplementedException();
                }
                RestoreLeadOutOnCurve(curveTool2, leadPoint_0, configuration_0);
            }
            if (bool_1 && LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_0, list_0) && func_0 != null)
            {
                _ = func_0();
                if (!LeadPartCheckState.bool_3)
                {
                    throw new NotImplementedException();
                }
                bool_1 = false;
            }
            UpdatePiercingHole(leadPoint_0, configuration_0);
            return true;
        }

        private void RestoreLeadInOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            _ = ShapeHelper.GetShapeAngle(idrawObject_0);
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
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            _ = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            LineTool? lineTool = null;
            LineTool? lineTool_ = null;
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                lineTool = idrawObject_0 as LineTool;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
            {
                lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)idrawObject_0, bool0: true);
            }
            double num2 = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num3 = num2 == -1.0 || num2.EqualsInPrecision4(0.0) ? (lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + 90.0 : (lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + (num2 / 2.0);
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                num3 = (num2 == -1.0 || num2.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 90.0) : (lineTool.LineParam.Angle + (num2 / 2.0));
            }
            leadPoint_0.IsLeadInAsArcSelected = false;
            if (!isModified)
            {
                double_3 = (2.0 * num) + MExtraOffsetDistance;
            }
            if (configuration_0.PipeZeroLeadInOut)
            {
                double_3 = 0.0;
                num3 = 0.0;
            }
            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num3, bool0: true);
            CloseShapeTool originalSideCloseShape = ((CutEdgeNotCutEdgeLeadPoint)leadPoint_0).RequireOriginalSideCloseShape();
            if (!originalSideCloseShape.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
            {
                num3 += 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    num3 -= 180.0;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num3, bool0: true);
            }
            leadPoint_0.LeadInLength = double_3;
            leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
        }

        private void RestoreLeadInOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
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
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            _ = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            LineTool? lineTool_ = null;
            LineTool lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
            double num2 = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num3 = num2 == -1.0 || num2.EqualsInPrecision4(0.0) ? lineTool.LineParam.Angle + 90.0 : lineTool.LineParam.Angle + (num2 / 2.0);
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                num3 = (num2 == -1.0 || num2.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 90.0) : (lineTool.LineParam.Angle - (num2 / 2.0));
            }
            UnitPoint startPoint = curveTool_0.CurveParam.StartPoint;
            _ = LeadHelper.MaterialThickness;
            leadPoint_0.LiPointOnShape = startPoint;
            double_2 = 3.0 * num;
            double_ = (double_2 * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            double num4 = curveTool_0.CurveParam.Radius * 2.0;
            if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                double_2 = num4 / 4.0;
                double_ = (0.79 * num4) + MExtraOffsetDistance;
                leadPoint_0.LeadInRadius = double_2;
                leadPoint_0.LeadInLength = double_;
            }
            if (double_ != 0.0 && double_2 != 0.0)
            {
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num3, bool0: true);
                CloseShapeTool originalSideCloseShape = ((CutEdgeNotCutEdgeLeadPoint)leadPoint_0).RequireOriginalSideCloseShape();
                if (!originalSideCloseShape.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
                {
                    num3 += 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num3, bool0: true);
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

        private void RestoreLeadOutOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            _ = ShapeHelper.GetShapeAngle(idrawObject_0);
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
                LeadStrategyHelper.ResetValues(ref double_3, ref double_, ref double_2);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            _ = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            LineTool? lineTool = null;
            LineTool? lineTool_ = null;
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
            {
                lineTool = idrawObject_0 as LineTool;
            }
            else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
            {
                lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)idrawObject_0, bool0: false);
            }
            double num = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num2 = leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW
                ? (num == -1.0 || num.EqualsInPrecision4(0.0)) ? ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle - 45.0) : ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle - (num / 2.0))
                : (num == -1.0 || num.EqualsInPrecision4(0.0)) ? ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + 45.0) : ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + (num / 2.0));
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
            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, num2, bool0: true);
            leadPoint_0.LeadOutLength = double_3;
            leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
        }

        private void RestoreLeadOutOnCurve(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0)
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
                LeadStrategyHelper.ResetValues(ref double_3, ref double_, ref double_2);
                LeadStrategyHelper.ResetLeadOut(leadPoint_0);
            }
            leadPoint_0.IsLeadOutAsArcSelected = false;
            _ = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            LineTool? lineTool_ = null;
            LineTool lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: false);
            double num = LineHelper.GetAngleBetweenLines(lineTool, lineTool_);
            double num2 = leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW
                ? (num == -1.0 || num.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 45.0) : (lineTool.LineParam.Angle - (num / 2.0))
                : (num == -1.0 || num.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle + 45.0) : (lineTool.LineParam.Angle + (num / 2.0));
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
                if (curveTool_0.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    num2 += 180.0;
                }
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    num2 -= 360.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, num2, bool0: true);
                CloseShapeTool originalSideCloseShape = ((CutEdgeNotCutEdgeLeadPoint)leadPoint_0).RequireOriginalSideCloseShape();
                if (!originalSideCloseShape.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead))
                {
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(double1: (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? (num2 + 180.0) : (num2 - 180.0), unitPoint0: leadPoint_0.LoPointOnShape, double0: double_3, bool0: true);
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
            TargetCloseShape?.RotateShape(degree, refPoint);
            return base.Rotate(degree, refPoint);
        }

        public override bool IsPointOnLeadPointDrawingObjects(UnitPoint point, double halfLineWidth = 0.1)
        {
            return DrawObjects.Any(idrawObject_0 => ShapeHelper.IsPointOnGeometry(idrawObject_0, point, halfLineWidth));
        }

        public bool IsLeadOnSameObject(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint0)
        {
            CloseShapeTool? closeShapeTool = TargetCloseShape;
            ArgumentNullException.ThrowIfNull(cutEdgeNotCutEdgeLeadPoint0);
            CloseShapeTool? closeShapeTool_0 = cutEdgeNotCutEdgeLeadPoint0.TargetCloseShape;
            return closeShapeTool != null && closeShapeTool_0 != null && closeShapeTool.CloseShapeParam.DrawingObjects.Any(idrawObject_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.Id == idrawObject_0.Id));
        }

        protected override LeadPoint CloneMember()
        {
            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = new(this, bool0: true)
            {
                CuttingDirection = CuttingDirection,
                OriginalSideCloseShape = OriginalSideCloseShape,
                TargetCloseShape = TargetCloseShape.CloneWithSameId()
            };
            return cutEdgeNotCutEdgeLeadPoint;
        }
    }
}
