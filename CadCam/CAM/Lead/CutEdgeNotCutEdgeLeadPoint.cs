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

        public CutEdgeNotCutEdgeLeadPoint(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint)
            : base(cutEdgeNotCutEdgeLeadPoint)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public CutEdgeNotCutEdgeLeadPoint(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint, bool isCopy)
            : base(cutEdgeNotCutEdgeLeadPoint, isCopy)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public CutEdgeNotCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput, bool hasMicroJoint, bool isInner)
            : base((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), !newLeadPointInput.RequireTargetCloseShape().IsOuterShape)
        {
            IsLiloPointOnShapeDifferent = true;
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            CamShape = targetCamShape;
            OriginalSideCloseShape = newLeadPointInput.OriginalSideCloseShape;
            Type = newLeadPointInput.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.EOperationMode.Cutting;
            TargetCloseShape = newLeadPointInput.TargetShape as CloseShapeTool;
            isInnerCloseShape = !(TargetCloseShape ?? throw new UnreachableException("TargetCloseShape has no value.")).IsOuterShape;
            DrawObjects = TargetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            OriginalDrawObject = TargetCloseShape;
            IsOuterLead = !isInnerCloseShape;
            cuttingOffset = LeadFormulas.GetCuttingOffset(newLeadPointInput.Configuration, IsOuterLead);
            if (!TryPlaceLeads(newLeadPointInput, this, hasMicroJoint, isInner))
            {
                throw new LeadPointFailedException();
            }
            if (newLeadPointInput.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
        }

        public CutEdgeNotCutEdgeLeadPoint(NewLeadPointInput otherNewLeadPointInput, LeadPoint leadPoint, bool hasMicroJoint, bool hasCommonCut)
            : base((otherNewLeadPointInput ?? throw new ArgumentNullException(nameof(otherNewLeadPointInput))).Configuration.DefaultLeadSettings, !otherNewLeadPointInput.RequireTargetCloseShape().IsOuterShape)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            IsLiloPointOnShapeDifferent = true;
            CAMShapeTool targetCamShape = otherNewLeadPointInput.RequireTargetCamShape();
            CamShape = targetCamShape;
            OriginalSideCloseShape = otherNewLeadPointInput.OriginalSideCloseShape;
            Type = otherNewLeadPointInput.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = (CutEdgeNotCutEdgeLeadPoint)leadPoint;
            TargetCloseShape = cutEdgeNotCutEdgeLeadPoint.OriginalDrawObject as CloseShapeTool;
            isInnerCloseShape = !(TargetCloseShape ?? throw new UnreachableException("TargetCloseShape has no value.")).IsOuterShape;
            DrawObjects = hasCommonCut ? TargetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId() : cutEdgeNotCutEdgeLeadPoint.DrawObjects.CloneWithSameId();
            OriginalDrawObject = TargetCloseShape;
            IsOuterLead = !isInnerCloseShape;
            cuttingOffset = LeadFormulas.GetCuttingOffset(otherNewLeadPointInput.Configuration, IsOuterLead);
            List<IDrawObject> cuttingObjects = CuttingDrawingObjects ??= [];
            cuttingObjects.AddRange(DrawObjects.CloneWithSameId());
            if (leadPoint != null && leadPoint.IsModified)
            {
                CopyValuesFromLeadPoint(leadPoint);
            }
            SetManualCuttingDirectionSettings(otherNewLeadPointInput);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            List<IDrawObject> drawObjects = cuttingObjects;
            if (LeadCuttingDirection.ManualCuttingDirection != CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            NewLeadPointInput newLeadPointInput = new(TargetCloseShape, otherNewLeadPointInput.TargetCamShape, otherNewLeadPointInput.NestedShapesOrEmpty, otherNewLeadPointInput.Validity, otherNewLeadPointInput.WarnIntersectionAction, otherNewLeadPointInput.Configuration)
            {
                OriginalSideCloseShape = otherNewLeadPointInput.OriginalSideCloseShape,
                BevelType = Type
            };
            if (!TryPlaceReversedLeads(newLeadPointInput, this, hasMicroJoint, hasCommonCut))
            {
                CuttingDrawingObjects = null;
                throw new LeadPointFailedException();
            }
            if (otherNewLeadPointInput.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
            CuttingDrawingObjects = null;
        }

        private bool TryPlaceLeads(NewLeadPointInput newLeadPointInput, LeadPoint leadPoint, bool hasMicroJoint, bool isRestore)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = drawObjects;
            bool checkIntersection = true;
            leadPoint.DrawObjects = otherDrawObjects;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = leadPoint.DrawObjects.Remove(drawObject);
                drawObject = leadPoint.DrawObjects.First();
            }
            IDrawObject secondDrawObject = leadPoint.DrawObjects.Last();
            while (secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = leadPoint.DrawObjects.Remove(secondDrawObject);
                secondDrawObject = leadPoint.DrawObjects.Last();
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(secondDrawObject);
            leadPoint.LiPointOnShape = startPoint;
            leadPoint.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
                return hasMicroJoint
                    ? newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings
                        ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput.NestedShapesOrEmpty, ref isAllowedToValidate, isEndPlacement: false)
                        : MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(this, newLeadPointInput.NestedShapesOrEmpty, ref isAllowedToValidate, isInner: true, OriginalSideCloseShape, newLeadPointInput.Configuration, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.WarnIntersectionAction)
                    : newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings
                    ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput.NestedShapesOrEmpty, ref isAllowedToValidate, isEndPlacement: false)
                    : TryRestoreCornerLeads(drawObject, secondDrawObject, leadPoint, startPoint, endPoint, configuration, newLeadPointInput.BevelType, ref checkIntersection, newLeadPointInput.NestedShapesOrEmpty, newLeadPointInput.WarnIntersectionAction);
            }
            if (isRestore)
            {
                return TryTrimLeadOut(leadPoint, LeadFormulas.GetCuttingOffset(newLeadPointInput.Configuration, leadPoint.IsOuterLead));
            }
            if (hasMicroJoint)
            {
                bool otherIsAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
                return newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings
                    ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput.NestedShapesOrEmpty, ref otherIsAllowedToValidate, isEndPlacement: true)
                    : MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(this, newLeadPointInput.NestedShapesOrEmpty, ref otherIsAllowedToValidate, isInner: false, OriginalSideCloseShape, newLeadPointInput.Configuration, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.WarnIntersectionAction);
            }
            return TryPlaceCornerLeads(drawObject, secondDrawObject, leadPoint, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput.BevelType, ref checkIntersection, newLeadPointInput.NestedShapesOrEmpty, newLeadPointInput.WarnIntersectionAction);
        }

        private bool TryPlaceReversedLeads(NewLeadPointInput newLeadPointInput, LeadPoint leadPoint, bool hasMicroJoint, bool hasCommonCut)
        {
            if (leadPoint.CuttingDrawingObjects is not { Count: > 0 } cuttingDrawingObjects)
            {
                return false;
            }
            bool checkIntersection = true;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject = cuttingDrawingObjects.First();
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = cuttingDrawingObjects.Remove(drawObject);
                drawObject = leadPoint.DrawObjects.First();
            }
            IDrawObject secondDrawObject = cuttingDrawingObjects.Last();
            while (secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = cuttingDrawingObjects.Remove(secondDrawObject);
                secondDrawObject = cuttingDrawingObjects.Last();
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(secondDrawObject);
            leadPoint.LiPointOnShape = startPoint;
            leadPoint.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                bool allowValidation = newLeadPointInput.IsAllowedToValidate;
                return hasMicroJoint
                    ? newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings
                        ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput.NestedShapesOrEmpty, ref allowValidation, isEndPlacement: false)
                        : MicroJointLeadPoint.GetMicroJointLeadForCutEdgeNotCutEdge(this, newLeadPointInput.NestedShapesOrEmpty, ref allowValidation, isInner: true, OriginalSideCloseShape, newLeadPointInput.Configuration, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.WarnIntersectionAction)
                    : newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings
                    ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput.NestedShapesOrEmpty, ref allowValidation, isEndPlacement: false)
                    : TryRestoreCornerLeads(drawObject, secondDrawObject, leadPoint, startPoint, endPoint, configuration, newLeadPointInput.BevelType, ref checkIntersection, newLeadPointInput.NestedShapesOrEmpty, newLeadPointInput.WarnIntersectionAction);
            }
            if (hasCommonCut)
            {
                return TryTrimReversedLeadOut(leadPoint, LeadFormulas.GetCuttingOffset(newLeadPointInput.Configuration, leadPoint.IsOuterLead));
            }
            if (hasMicroJoint)
            {
                bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
                return newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings
                    ? ManualLeadStrategyHelper.GetMicroJointLeadForCutEdgeNotCutEdge(this, OriginalSideCloseShape, newLeadPointInput.NestedShapesOrEmpty, ref isAllowedToValidate, isEndPlacement: true)
                    : MicroJointLeadPoint.GenerateMicroJointLeadForCutEdgeNotCutEdgeV2(this, newLeadPointInput.NestedShapesOrEmpty, ref isAllowedToValidate, isInner: false, OriginalSideCloseShape, newLeadPointInput.Configuration, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.WarnIntersectionAction);
            }
            return TryPlaceCornerLeads(drawObject, secondDrawObject, leadPoint, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput.BevelType, ref checkIntersection, newLeadPointInput.NestedShapesOrEmpty, newLeadPointInput.WarnIntersectionAction);
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint, Configuration? configuration)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                configuration ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }

        private bool TryPlaceCornerLeads(IDrawObject firstDrawObject, IDrawObject secondDrawObject, LeadPoint leadPoint, UnitPoint liPointOnShape, UnitPoint loPointOnShape, bool isInnerCloseShape, Configuration configuration, BevelCuttingType bevelCuttingType, ref bool canRetry, List<CAMShapeTool> camShapes, Func<bool>? warnIntersectionAction)
        {
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(firstDrawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = liPointOnShape;
            if (firstDrawObject is LineTool line)
            {
                PlaceLeadInOnLine(line, leadPoint, configuration);
            }
            else
            {
                if (firstDrawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadInOnCurve(curveTool, leadPoint, isInnerCloseShape, configuration);
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = loPointOnShape;
            if (secondDrawObject is LineTool otherLine)
            {
                PlaceLeadOutOnLine(otherLine, leadPoint, configuration);
            }
            else
            {
                if (secondDrawObject is not CurveTool curve)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curve, leadPoint, isInnerCloseShape, configuration);
            }
            if (canRetry && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes) && warnIntersectionAction != null)
            {
                _ = warnIntersectionAction();
                if (!LeadPartCheckState.AllowPiercingOverlap)
                {
                    throw new NotImplementedException();
                }
                canRetry = false;
            }
            if (!LeadStrategyHelper.TryApplyLeadBevels(leadPoint))
            {
                return false;
            }
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        private static void PlaceLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double otherLeadInLength = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double leadInLength = leadPoint.LeadInLength;
            bool isModified = leadPoint.IsModified;
            double leadOutRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadOutLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref otherLeadInLength, ref leadInLength, ref leadOutRadius, ref secondLeadOutLength, ref leadOutLength);
            }
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings))
            {
                leadPoint.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        leadInRadius = 3.0 * num;
                        otherLeadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                    }
                    double sweepAngle = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
                    {
                        double startAngle = lineAngle - sweepAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, startAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                    }
                    else
                    {
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                    }
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                }
                return;
            }
            double baseAngle = shapeAngle;
            double leadAngle;
            if (!useManualLeadInLeadOutSettings)
            {
                leadAngle = baseAngle + 180.0;
                if (!isModified)
                {
                    leadInLength = (2.0 * num) + MExtraOffsetDistance;
                }
            }
            else
            {
                leadAngle = shapeAngle + 180.0 - leadInAngle;
            }
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadAngle, isDegrees: true);
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
        }

        private static void PlaceLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadOutLength = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            bool isModified = leadPoint.IsModified;
            double leadInRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadInLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref secondLeadOutLength, ref leadInLength, ref leadOutRadius, ref otherLeadOutLength, ref leadOutLength);
            }
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings))
            {
                leadPoint.IsLeadOutAsArcSelected = false;
                isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            }
            if (isLeadOutAsArcSelected)
            {
                if (isInnerCloseShape && leadPoint.Type != BevelCuttingType.Side)
                {
                    otherLeadOutLength = 0.0;
                    leadOutRadius = 0.0;
                }
                if (otherLeadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double sweepAngle = otherLeadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, isRounded: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                    double endAngle = lineAngle + sweepAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, endAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                }
                return;
            }
            double leadAngle = shapeAngle + leadPoint.LeadOutAngle;
            if (!useManualLeadInLeadOutSettings)
            {
                shapeAngle += 180.0;
                leadAngle = shapeAngle + 180.0;
                if (!isModified)
                {
                    leadOutLength = num + MExtraOffsetDistance;
                }
            }
            if (isInnerCloseShape && leadPoint.Type != BevelCuttingType.Side)
            {
                leadOutLength = 0.0;
            }
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadAngle, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
        }

        private void PlaceLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, bool isInnerCloseShape, Configuration configuration)
        {
            double otherLeadInLength = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInLength = leadPoint.LeadInLength;
            bool isModified = leadPoint.IsModified;
            double leadOutRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadOutLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref otherLeadInLength, ref leadInLength, ref leadOutRadius, ref secondLeadOutLength, ref leadOutLength);
            }
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            if (isInnerCloseShape)
            {
                if (useManualLeadInLeadOutSettings)
                {
                    if (leadPoint.IsLeadInAsArcSelected)
                    {
                        if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                            return;
                        }
                        double sweepAngle = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curve))
                        {
                            num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, (!isInnerCloseShape) ? ConversionHelper.DegressToRadians(num) : ConversionHelper.DegressToRadians(num + 180.0), leadPoint.LeadInRadius, isRounded: false);
                        double startAngle = (!isInnerCloseShape) ? (num - sweepAngle + 180.0) : (num - sweepAngle);
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, startAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                    }
                    else if (leadPoint.LeadInLength == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                    }
                    else
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curve))
                        {
                            num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                        double lineLeadAngle = (!isInnerCloseShape) ? (num + 90.0 - leadPoint.LeadInAngle) : (num - 90.0 - leadPoint.LeadInAngle);
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, lineLeadAngle, isDegrees: true);
                    }
                    return;
                }
                leadPoint.IsLeadInAsArcSelected = true;
                leadInRadius = 3.0 * cuttingOffset;
                otherLeadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                IDrawObject originalSideObject = GetOriginalSideObject(curve);
                double bevelOffset = -1.0;
                if (originalSideObject == curve)
                {
                    bevelOffset = BevelShapeHelper.GetBevelOffset(originalSideObject, leadPoint.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, bevelOffset))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, bevelOffset))
                {
                    num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double diameter = curve.CurveParam.Radius * 2.0;
                if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    leadInRadius = diameter / 4.0;
                    otherLeadInLength = 0.79 * diameter;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInLength = otherLeadInLength;
                }
                double smallHoleSweep = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadInRadius, isRounded: false);
                double smallHoleAngle = num - smallHoleSweep;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, smallHoleAngle, isDegrees: true);
                leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                return;
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint.IsLeadInAsArcSelected)
                {
                    if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                        return;
                    }
                    double arcSweep = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curve))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, (!isInnerCloseShape) ? ConversionHelper.DegressToRadians(num) : ConversionHelper.DegressToRadians(num + 180.0), leadPoint.LeadInRadius, isRounded: false);
                    double arcStartAngle = (!isInnerCloseShape) ? (num - arcSweep + 180.0) : (num - arcSweep);
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadPoint.LeadInRadius, arcStartAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                }
                else if (leadPoint.LeadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                }
                else
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curve))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double arcLineAngle = (!isInnerCloseShape) ? (num + 90.0 - leadPoint.LeadInAngle) : (num - 90.0 - leadPoint.LeadInAngle);
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, arcLineAngle, isDegrees: true);
                }
                return;
            }
            leadPoint.IsLeadInAsArcSelected = true;
            if (!isModified)
            {
                leadInRadius = 3.0 * cuttingOffset;
                otherLeadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            }
            if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
            {
                num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
                IDrawObject otherOriginalSideObject = GetOriginalSideObject(curve);
                double arcBevelOffset = -1.0;
                if (otherOriginalSideObject == curve)
                {
                    arcBevelOffset = BevelShapeHelper.GetBevelOffset(otherOriginalSideObject, leadPoint.Type);
                }
                if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)otherOriginalSideObject, arcBevelOffset))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, otherOriginalSideObject as ArcTool, arcBevelOffset))
                {
                    num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double curveSweep = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, isRounded: false);
                double leadInAngle = num - curveSweep + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadInAngle = num + curveSweep + 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, leadInAngle, isDegrees: true);
                leadPoint.LeadInArcCenterPoint = thirdLeadInArcCenterPoint;
                leadPoint.LeadInLength = otherLeadInLength;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
            }
            else
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
            }
        }

        private void PlaceLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, bool isInnerCloseShape, Configuration configuration)
        {
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadOutLength = leadPoint.LeadOutLength;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            bool isModified = leadPoint.IsModified;
            double leadInRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadInLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref secondLeadOutLength, ref leadInLength, ref leadOutRadius, ref otherLeadOutLength, ref leadOutLength);
            }
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            if (isInnerCloseShape)
            {
                if (useManualLeadInLeadOutSettings)
                {
                    if (leadPoint.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                            return;
                        }
                        double sweepAngle = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curve))
                        {
                            lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, (!isInnerCloseShape) ? ConversionHelper.DegressToRadians(lineAngle) : ConversionHelper.DegressToRadians(lineAngle + 180.0), leadPoint.LeadOutRadius, isRounded: false);
                        double endAngle = (!isInnerCloseShape) ? (lineAngle + sweepAngle + 180.0) : (lineAngle + sweepAngle);
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadOutRadius, endAngle, isDegrees: true);
                        leadPoint.LeadOutArcCenterPoint = unitPoint;
                    }
                    else if (leadPoint.LeadOutLength == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                    }
                    else
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curve))
                        {
                            lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                        }
                        double lineLeadAngle = (!isInnerCloseShape) ? (lineAngle - 90.0 + leadPoint.LeadOutAngle) : (lineAngle + 90.0 + leadPoint.LeadOutAngle);
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadPoint.LeadOutLength, lineLeadAngle, isDegrees: true);
                    }
                    return;
                }
                leadPoint.IsLeadOutAsArcSelected = true;
                if (leadPoint.Type != BevelCuttingType.Side)
                {
                    otherLeadOutLength = 0.0;
                    leadOutRadius = 0.0;
                }
                if (otherLeadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                    IDrawObject originalSideObject = GetOriginalSideObject(curve);
                    double bevelOffset = -1.0;
                    if (originalSideObject == curve)
                    {
                        bevelOffset = BevelShapeHelper.GetBevelOffset(originalSideObject, leadPoint.Type);
                    }
                    if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)originalSideObject, bevelOffset))
                        {
                            lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                        }
                    }
                    else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, bevelOffset))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double smallHoleSweep = otherLeadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 180.0), leadOutRadius, isRounded: false);
                    double smallHoleAngle = lineAngle + smallHoleSweep;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, smallHoleAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                }
                return;
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint.IsLeadOutAsArcSelected)
                {
                    if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                        return;
                    }
                    double arcSweep = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, (!isInnerCloseShape) ? ConversionHelper.DegressToRadians(lineAngle) : ConversionHelper.DegressToRadians(lineAngle + 180.0), leadPoint.LeadOutRadius, isRounded: false);
                    double arcEndAngle = (!isInnerCloseShape) ? (lineAngle + arcSweep + 180.0) : (lineAngle + arcSweep);
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadPoint.LeadOutRadius, arcEndAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                }
                else if (leadPoint.LeadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                }
                else
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, curve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double arcLineAngle = (!isInnerCloseShape) ? (lineAngle - 90.0 + leadPoint.LeadOutAngle) : (lineAngle + 90.0 + leadPoint.LeadOutAngle);
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadPoint.LeadOutLength, arcLineAngle, isDegrees: true);
                }
                return;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            if (!isModified)
            {
                leadOutRadius = 3.0 * num;
                otherLeadOutLength = (1.5 * num) + MExtraOffsetDistance;
            }
            if (otherLeadOutLength != 0.0 && leadOutRadius != 0.0)
            {
                lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                IDrawObject otherOriginalSideObject = GetOriginalSideObject(curve);
                double arcBevelOffset = -1.0;
                if (otherOriginalSideObject == curve)
                {
                    arcBevelOffset = BevelShapeHelper.GetBevelOffset(otherOriginalSideObject, leadPoint.Type);
                }
                if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape, (CurveTool)otherOriginalSideObject, arcBevelOffset))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, otherOriginalSideObject as ArcTool, arcBevelOffset))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double curveSweep = otherLeadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                UnitPoint thirdLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, isRounded: false);
                double leadOutAngle = lineAngle + curveSweep + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadOutAngle = lineAngle - curveSweep + 180.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(thirdLeadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                leadPoint.LeadOutArcCenterPoint = thirdLeadOutArcCenterPoint;
                leadPoint.LeadOutLength = otherLeadOutLength;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutAngle = leadOutAngle;
            }
            else
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
            }
        }

        public IDrawObject GetOriginalSideObject(IDrawObject curve)
        {
            if (OriginalSideCloseShape == null)
            {
                return curve;
            }
            IDrawObject? drawObject = OriginalSideCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(otherDrawObject => otherDrawObject.Id == curve.Id);
            return drawObject ?? curve;
        }

        protected override CloseShapeTool? GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

        private static bool TryTrimLeadOut(LeadPoint leadPoint, double cuttingOffset)
        {
            if (!CommonCutHelper.GetTrimmedShapes(fromStart: true, cuttingOffset, leadPoint.DrawObjects))
            {
                return false;
            }

            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject otherDrawObject = leadPoint.DrawObjects.Last();
            leadPoint.IsLeadOutAsArcSelected = false;
            leadPoint.IsLeadInAsArcSelected = false;
            bool flag;
            switch (drawObject)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint.LiPointOnShape = lineParameter.StartPoint;
                        leadPoint.LeadInPoint = lineParameter.StartPoint;
                        leadPoint.LeadOutPoint = otherDrawObject.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint.LoPointOnShape = leadPoint.LeadOutPoint;
                        flag = true;
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        leadPoint.LiPointOnShape = curveTool.CurveParam.StartPoint;
                        leadPoint.LeadInPoint = curveTool.CurveParam.StartPoint;
                        leadPoint.LeadOutPoint = otherDrawObject.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint.LoPointOnShape = leadPoint.LeadOutPoint;
                        flag = true;
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, 0.0, isDegrees: true);
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        flag = true;
                        break;
                    }
            }
            if (flag)
            {
                UpdatePiercingHole(leadPoint, null);
            }
            return flag;
        }

        private static bool TryTrimReversedLeadOut(LeadPoint leadPoint, double cuttingOffset)
        {
            if (leadPoint.CuttingDrawingObjects is not { Count: > 0 } cuttingObjects
                || !CommonCutHelper.GetTrimmedShapes(fromStart: true, cuttingOffset, cuttingObjects) || cuttingObjects.Count == 0)
            {
                return false;
            }

            IDrawObject drawObject = cuttingObjects.First();
            IDrawObject otherDrawObject = cuttingObjects.Last();
            leadPoint.IsLeadOutAsArcSelected = false;
            leadPoint.IsLeadInAsArcSelected = false;
            bool flag;
            switch (drawObject)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint.LiPointOnShape = lineParameter.StartPoint;
                        leadPoint.LeadInPoint = lineParameter.StartPoint;
                        leadPoint.LeadOutPoint = otherDrawObject.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint.LoPointOnShape = leadPoint.LeadOutPoint;
                        flag = true;
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        leadPoint.LiPointOnShape = curveTool.CurveParam.StartPoint;
                        leadPoint.LeadInPoint = curveTool.CurveParam.StartPoint;
                        leadPoint.LeadOutPoint = otherDrawObject.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint.LoPointOnShape = leadPoint.LeadOutPoint;
                        flag = true;
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, 0.0, isDegrees: true);
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        flag = true;
                        break;
                    }
            }
            if (flag)
            {
                UpdatePiercingHole(leadPoint, null);
            }
            return flag;
        }

        private bool TryRestoreCornerLeads(IDrawObject firstDrawObject, IDrawObject secondDrawObject, LeadPoint leadPoint, UnitPoint liPointOnShape, UnitPoint loPointOnShape, Configuration configuration, BevelCuttingType bevelCuttingType, ref bool canRetry, List<CAMShapeTool> camShapes, Func<bool>? warnIntersectionAction)
        {
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(firstDrawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = liPointOnShape;
            if (firstDrawObject is LineTool line)
            {
                RestoreLeadInOnLine(line, leadPoint, configuration);
            }
            else
            {
                if (firstDrawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                RestoreLeadInOnCurve(curveTool, leadPoint, configuration);
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = loPointOnShape;
            if (secondDrawObject is LineTool otherLine)
            {
                RestoreLeadOutOnLine(otherLine, leadPoint, configuration);
            }
            else
            {
                if (secondDrawObject is not CurveTool curve)
                {
                    throw new NotImplementedException();
                }
                RestoreLeadOutOnCurve(curve, leadPoint, configuration);
            }
            if (canRetry && LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, camShapes) && warnIntersectionAction != null)
            {
                _ = warnIntersectionAction();
                if (!LeadPartCheckState.AllowPiercingOverlap)
                {
                    throw new NotImplementedException();
                }
                canRetry = false;
            }
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        private void RestoreLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            _ = ShapeHelper.GetShapeAngle(drawObject);
            double otherLeadInLength = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInLength = leadPoint.LeadInLength;
            bool isModified = leadPoint.IsModified;
            double leadOutRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadOutLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref otherLeadInLength, ref leadInLength, ref leadOutRadius, ref secondLeadOutLength, ref leadOutLength);
            }
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            _ = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            LineTool? lineTool = null;
            LineTool? otherLineTool = null;
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                lineTool = drawObject as LineTool;
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)drawObject, atStart: true);
            }
            double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool, otherLineTool);
            double leadInDirection = angleBetweenLines == -1.0 || angleBetweenLines.EqualsInPrecision4(0.0) ? (lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + 90.0 : (lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + (angleBetweenLines / 2.0);
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                leadInDirection = (angleBetweenLines == -1.0 || angleBetweenLines.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 90.0) : (lineTool.LineParam.Angle + (angleBetweenLines / 2.0));
            }
            leadPoint.IsLeadInAsArcSelected = false;
            if (!isModified)
            {
                leadInLength = (2.0 * num) + MExtraOffsetDistance;
            }
            if (configuration.PipeZeroLeadInOut)
            {
                leadInLength = 0.0;
                leadInDirection = 0.0;
            }
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadInDirection, isDegrees: true);
            CloseShapeTool originalSideCloseShape = ((CutEdgeNotCutEdgeLeadPoint)leadPoint).RequireOriginalSideCloseShape();
            if (!originalSideCloseShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead))
            {
                leadInDirection += 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    leadInDirection -= 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadInDirection, isDegrees: true);
            }
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
        }

        private void RestoreLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            double otherLeadInLength = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInLength = leadPoint.LeadInLength;
            bool isModified = leadPoint.IsModified;
            double leadOutRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadOutLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref otherLeadInLength, ref leadInLength, ref leadOutRadius, ref secondLeadOutLength, ref leadOutLength);
            }
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            _ = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            LineTool? otherLineTool = null;
            LineTool lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: true);
            double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool, otherLineTool);
            double leadInDirection = angleBetweenLines == -1.0 || angleBetweenLines.EqualsInPrecision4(0.0) ? lineTool.LineParam.Angle + 90.0 : lineTool.LineParam.Angle + (angleBetweenLines / 2.0);
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                leadInDirection = (angleBetweenLines == -1.0 || angleBetweenLines.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 90.0) : (lineTool.LineParam.Angle - (angleBetweenLines / 2.0));
            }
            UnitPoint startPoint = curve.CurveParam.StartPoint;
            _ = LeadHelper.MaterialThickness;
            leadPoint.LiPointOnShape = startPoint;
            leadInRadius = 3.0 * num;
            otherLeadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            double diameter = curve.CurveParam.Radius * 2.0;
            if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                leadInRadius = diameter / 4.0;
                otherLeadInLength = (0.79 * diameter) + MExtraOffsetDistance;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInLength = otherLeadInLength;
            }
            if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
            {
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                CloseShapeTool originalSideCloseShape = ((CutEdgeNotCutEdgeLeadPoint)leadPoint).RequireOriginalSideCloseShape();
                if (!originalSideCloseShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead))
                {
                    leadInDirection += 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                }
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
            }
            else
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
            }
        }

        private void RestoreLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            _ = ShapeHelper.GetShapeAngle(drawObject);
            double mmScan = CommonConstants.MMScan;
            double leadOutRadius = CommonConstants.MMScan;
            double leadOutLength = CommonConstants.MMScan;
            bool isModified = leadPoint.IsModified;
            double leadInRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadInLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref secondLeadOutLength, ref leadInLength, ref leadOutRadius, ref mmScan, ref leadOutLength);
            }
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutLength, ref mmScan, ref leadOutRadius);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            _ = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            LineTool? lineTool = null;
            LineTool? otherLineTool = null;
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                lineTool = drawObject as LineTool;
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)drawObject, atStart: false);
            }
            double num = LineHelper.GetAngleBetweenLines(lineTool, otherLineTool);
            double leadOutDirection = leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW
                ? (num == -1.0 || num.EqualsInPrecision4(0.0)) ? ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle - 45.0) : ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle - (num / 2.0))
                : (num == -1.0 || num.EqualsInPrecision4(0.0)) ? ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + 45.0) : ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + (num / 2.0));
            leadPoint.IsLeadOutAsArcSelected = false;
            if (configuration.PipeZeroLeadInOut)
            {
                leadOutLength = 0.0;
                leadOutDirection = 0.0;
            }
            if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero(configuration.MachineId, configuration.MaterialId, configuration.MaterialTypeId, configuration.MaterialThicknessId))
            {
                leadOutLength = 0.0;
                mmScan = 0.0;
                leadOutRadius = 0.0;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutLength = mmScan;
            }
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
        }

        private void RestoreLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            double otherMmScan = CommonConstants.MMScan;
            double mmScan = CommonConstants.MMScan;
            double leadOutLength = CommonConstants.MMScan;
            bool isModified = leadPoint.IsModified;
            double leadInRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadInLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref secondLeadOutLength, ref leadInLength, ref mmScan, ref otherMmScan, ref leadOutLength);
            }
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutLength, ref otherMmScan, ref mmScan);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            leadPoint.IsLeadOutAsArcSelected = false;
            _ = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            LineTool? otherLineTool = null;
            LineTool lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: false);
            double num = LineHelper.GetAngleBetweenLines(lineTool, otherLineTool);
            double leadOutDirection = leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW
                ? (num == -1.0 || num.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle - 45.0) : (lineTool.LineParam.Angle - (num / 2.0))
                : (num == -1.0 || num.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle + 45.0) : (lineTool.LineParam.Angle + (num / 2.0));
            UnitPoint endPoint = curve.CurveParam.EndPoint;
            leadPoint.LoPointOnShape = endPoint;
            if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero(configuration.MachineId, configuration.MaterialId, configuration.MaterialTypeId, configuration.MaterialThicknessId))
            {
                leadOutLength = 0.0;
                otherMmScan = 0.0;
                mmScan = leadPoint.LeadOutRadius = 0.0;
                leadPoint.LeadOutLength = otherMmScan;
            }
            if (otherMmScan != 0.0 && mmScan != 0.0)
            {
                if (curve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    leadOutDirection += 180.0;
                }
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    leadOutDirection -= 360.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                CloseShapeTool originalSideCloseShape = ((CutEdgeNotCutEdgeLeadPoint)leadPoint).RequireOriginalSideCloseShape();
                if (!originalSideCloseShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead))
                {
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(angle: (leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? (leadOutDirection + 180.0) : (leadOutDirection - 180.0), unitPoint: leadPoint.LoPointOnShape, radius: leadOutLength, isDegrees: true);
                }
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
            }
            else
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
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
            return DrawObjects.Any(drawObject => ShapeHelper.IsPointOnGeometry(drawObject, point, halfLineWidth));
        }

        public bool IsLeadOnSameObject(CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint)
        {
            CloseShapeTool? closeShapeTool = TargetCloseShape;
            ArgumentNullException.ThrowIfNull(cutEdgeNotCutEdgeLeadPoint);
            CloseShapeTool? closeShape = cutEdgeNotCutEdgeLeadPoint.TargetCloseShape;
            return closeShapeTool != null && closeShape != null && closeShapeTool.CloseShapeParam.DrawingObjects.Any(otherDrawObject => closeShape.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.Id == otherDrawObject.Id));
        }

        protected override LeadPoint CloneMember()
        {
            CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint = new(this, isCopy: true)
            {
                CuttingDirection = CuttingDirection,
                OriginalSideCloseShape = OriginalSideCloseShape,
                TargetCloseShape = TargetCloseShape.CloneWithSameId()
            };
            return cutEdgeNotCutEdgeLeadPoint;
        }
    }
}
