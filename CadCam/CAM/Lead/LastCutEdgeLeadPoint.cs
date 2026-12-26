using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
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
    internal class LastCutEdgeLeadPoint : LeadPoint
    {
        private static bool isInnerCloseShape;

        private static double MExtraOffsetDistance { get; set; }

        private static List<CloseShapeTool> MLastCutCloseShapes { get; set; } = [];

        [ProtoMember(1)]
        [LegacyName("mIsNonTransitBevelEdgesCase")]
        private bool IsNonTransitBevelEdgesCase { get; set; }

        [ProtoMember(2, AsReference = true)]
        [LegacyName("targetCloseShape")]
        private CloseShapeTool? TargetCloseShape { get; set; }

        public CloseShapeTool? OriginalTargetCloseShape => TargetCloseShape;

        [ProtoMember(3, AsReference = true)]
        public CloseShapeTool? OriginalSideCloseShape { get; set; }

        internal CloseShapeTool RequireOriginalSideCloseShape()
        {
            return OriginalSideCloseShape
                ?? throw new InvalidOperationException("The lead point has no original side shape.");
        }

        [ProtoMember(4)]
        public bool HasLastCut { get; set; }

        public LastCutEdgeLeadPoint()
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public LastCutEdgeLeadPoint(LastCutEdgeLeadPoint lastCutEdgeLeadPoint)
            : base(lastCutEdgeLeadPoint)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public LastCutEdgeLeadPoint(LastCutEdgeLeadPoint lastCutEdgeLeadPoint, bool isCopy)
            : base(lastCutEdgeLeadPoint, isCopy)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public LastCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput, IDrawObject drawObject, bool isNonTransitBevelEdgesCase = false)
            : base((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), !newLeadPointInput.RequireTargetCloseShape().IsOuterShape)
        {
            IsLiloPointOnShapeDifferent = true;
            IsNonTransitBevelEdgesCase = isNonTransitBevelEdgesCase;
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            CamShape = targetCamShape;
            OriginalDrawObject = drawObject;
            OriginalSideCloseShape = newLeadPointInput.OriginalSideCloseShape;
            Type = newLeadPointInput.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.EOperationMode.Cutting;
            TargetCloseShape = newLeadPointInput.TargetShape as CloseShapeTool ?? throw new UnreachableException("TargetCloseShape has no value.");
            isInnerCloseShape = !TargetCloseShape.IsOuterShape;
            DrawObjects = TargetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            IsOuterLead = !isInnerCloseShape;
            if (!TryPlaceLeads(newLeadPointInput, this))
            {
                throw new LeadPointFailedException();
            }
        }

        public LastCutEdgeLeadPoint(NewLeadPointInput newLeadPointInput, IDrawObject drawObject, LeadPoint leadPoint, bool isNonTransitBevelEdgesCase = false)
            : base((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), !newLeadPointInput.RequireTargetCloseShape().IsOuterShape)
        {
            IsLiloPointOnShapeDifferent = true;
            if (newLeadPointInput.BevelType != BevelCuttingType.Side)
            {
                IsNonTransitBevelEdgesCase = isNonTransitBevelEdgesCase;
            }
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            CamShape = targetCamShape;
            OriginalDrawObject = drawObject;
            OriginalSideCloseShape = newLeadPointInput.OriginalSideCloseShape;
            Type = newLeadPointInput.BevelType;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            TargetCloseShape = newLeadPointInput.TargetShape as CloseShapeTool ?? throw new UnreachableException("TargetCloseShape has no value.");
            isInnerCloseShape = !TargetCloseShape.IsOuterShape;
            DrawObjects = TargetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            IsOuterLead = !isInnerCloseShape;
            if (leadPoint != null && leadPoint.IsModified)
            {
                CopyValuesFromLeadPoint(leadPoint);
            }
            SetManualCuttingDirectionSettings(newLeadPointInput);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            if (!TryPlaceLeadsInManualDirection(newLeadPointInput, this))
            {
                throw new LeadPointFailedException();
            }
        }

        internal static void SetLastCutCloseShapes(List<CloseShapeTool> mLastCutCloseShapes)
        {
            List<CloseShapeTool> closeShapes = [];
            mLastCutCloseShapes.ForEach(closeShape =>
            {
                closeShapes.Add(ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true));
            });
            List<CloseShapeTool> otherMLastCutCloseShapes = [];
            otherMLastCutCloseShapes = ShapeHelper.ChainContours(closeShapes, otherMLastCutCloseShapes, useFirstStart: false, useSecondStart: true, CommonConstants.MeetTolerance);
            if (otherMLastCutCloseShapes != null && otherMLastCutCloseShapes.Count != 0)
            {
                if (otherMLastCutCloseShapes.Count == mLastCutCloseShapes.Count)
                {
                    MLastCutCloseShapes = otherMLastCutCloseShapes;
                }
                MLastCutCloseShapes = mLastCutCloseShapes;
            }
            else
            {
                MLastCutCloseShapes = mLastCutCloseShapes;
            }
        }

        private bool TryPlaceLeads(NewLeadPointInput newLeadPointInput, LeadPoint leadPoint)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            bool canRetry = true;
            List<IDrawObject> otherDrawObjects = drawObjects;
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
                leadPoint.IsLeadOutAsArcSelected = false;
                leadPoint.IsLeadInAsArcSelected = false;
                return TryPlaceBevelCornerLeads(drawObject, secondDrawObject, leadPoint, startPoint, endPoint, configuration, newLeadPointInput.BevelType, ref canRetry, newLeadPointInput.NestedShapesOrEmpty, newLeadPointInput.WarnIntersectionAction);
            }
            return TryPlaceCornerLeads(drawObject, secondDrawObject, leadPoint, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput.BevelType, ref canRetry, newLeadPointInput.NestedShapesOrEmpty, newLeadPointInput.WarnIntersectionAction);
        }

        private bool TryPlaceLeadsInManualDirection(NewLeadPointInput newLeadPointInput, LeadPoint leadPoint)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects.CloneWithSameId();
            bool canRetry = true;
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject = drawObjects.First();
            while (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = leadPoint.DrawObjects.Remove(drawObject);
                drawObject = drawObjects.First();
            }
            IDrawObject secondDrawObject = drawObjects.Last();
            while (secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
            {
                _ = drawObjects.Remove(secondDrawObject);
                secondDrawObject = drawObjects.Last();
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(secondDrawObject);
            leadPoint.LiPointOnShape = startPoint;
            leadPoint.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                leadPoint.IsLeadOutAsArcSelected = false;
                leadPoint.IsLeadInAsArcSelected = false;
                return TryPlaceBevelCornerLeadsKeepingEdits(drawObject, secondDrawObject, leadPoint, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput.BevelType, ref canRetry, newLeadPointInput.NestedShapesOrEmpty, newLeadPointInput.WarnIntersectionAction);
            }
            return TryPlaceCornerLeadsKeepingEdits(drawObject, secondDrawObject, leadPoint, startPoint, endPoint, isInnerCloseShape, configuration, newLeadPointInput.BevelType, ref canRetry, newLeadPointInput.NestedShapesOrEmpty, newLeadPointInput.WarnIntersectionAction);
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint, Configuration configuration)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                configuration ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }

        protected override LeadPoint CloneMember()
        {
            LastCutEdgeLeadPoint lastCutEdgeLeadPoint = new(this, isCopy: true)
            {
                CuttingDirection = CuttingDirection,
                OriginalSideCloseShape = OriginalSideCloseShape,
                HasLastCut = HasLastCut
            };
            return lastCutEdgeLeadPoint;
        }

        private bool TryPlaceCornerLeads(IDrawObject firstDrawObject, IDrawObject secondDrawObject, LeadPoint leadPoint, UnitPoint liPointOnShape, UnitPoint loPointOnShape, bool isInnerCloseShape, Configuration configuration, BevelCuttingType bevelType, ref bool canRetry, List<CAMShapeTool> camShapes, Func<bool>? warnIntersectionAction)
        {
            BevelCuttingType bevelCuttingType = bevelType;
            BevelCuttingType otherBevelCuttingType = bevelType;
            if (!isInnerCloseShape)
            {
                if (IsSideAndBevelTransitionApplicable(firstDrawObject))
                {
                    bevelCuttingType = GetTransitType(firstDrawObject);
                }
                if (IsSideAndBevelTransitionApplicable(secondDrawObject))
                {
                    otherBevelCuttingType = GetTransitType(secondDrawObject);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(firstDrawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = liPointOnShape;
            if (firstDrawObject is LineTool line)
            {
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    PlaceArcLeadInOnLine(line, leadPoint, configuration);
                }
                else
                {
                    PlaceLineLeadInOnLine(line, leadPoint, configuration);
                }
            }
            else
            {
                if (firstDrawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    PlaceArcLeadInOnCurve(curveTool, leadPoint, isInnerCloseShape, configuration);
                }
                else
                {
                    PlaceLineLeadInOnCurve(curveTool, leadPoint, configuration);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, otherBevelCuttingType);
            leadPoint.LoPointOnShape = loPointOnShape;
            if (secondDrawObject is LineTool otherLine)
            {
                if (otherBevelCuttingType == BevelCuttingType.Side)
                {
                    PlaceArcLeadOutOnLine(otherLine, leadPoint, configuration);
                }
                else
                {
                    PlaceLineLeadOutOnLine(otherLine, leadPoint, configuration);
                }
            }
            else
            {
                if (secondDrawObject is not CurveTool curve)
                {
                    throw new NotImplementedException();
                }
                if (otherBevelCuttingType == BevelCuttingType.Side)
                {
                    PlaceArcLeadOutOnCurve(curve, leadPoint, isInnerCloseShape, configuration);
                }
                else
                {
                    PlaceLineLeadOutOnCurve(curve, leadPoint, configuration);
                }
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

        private bool TryPlaceCornerLeadsKeepingEdits(IDrawObject firstDrawObject, IDrawObject secondDrawObject, LeadPoint leadPoint, UnitPoint liPointOnShape, UnitPoint loPointOnShape, bool isInnerCloseShape, Configuration configuration, BevelCuttingType bevelType, ref bool canRetry, List<CAMShapeTool> camShapes, Func<bool>? warnIntersectionAction)
        {
            BevelCuttingType bevelCuttingType = bevelType;
            BevelCuttingType otherBevelCuttingType = bevelType;
            if (!isInnerCloseShape)
            {
                if (IsSideAndBevelTransitionApplicable(firstDrawObject))
                {
                    bevelCuttingType = GetTransitType(firstDrawObject);
                }
                if (IsSideAndBevelTransitionApplicable(secondDrawObject))
                {
                    otherBevelCuttingType = GetTransitType(secondDrawObject);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(firstDrawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = liPointOnShape;
            if (firstDrawObject is LineTool line)
            {
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    RestoreArcLeadInOnLine(line, leadPoint, configuration);
                }
                else
                {
                    RestoreLineLeadInOnLine(line, leadPoint, configuration);
                }
            }
            else
            {
                if (firstDrawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                if (bevelCuttingType == BevelCuttingType.Side)
                {
                    RestoreArcLeadInOnCurve(curveTool, leadPoint, isInnerCloseShape, configuration);
                }
                else
                {
                    RestoreLineLeadInOnCurve(curveTool, leadPoint, configuration);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, otherBevelCuttingType);
            leadPoint.LoPointOnShape = loPointOnShape;
            if (secondDrawObject is LineTool otherLine)
            {
                if (otherBevelCuttingType == BevelCuttingType.Side)
                {
                    RestoreArcLeadOutOnLine(otherLine, leadPoint, configuration);
                }
                else
                {
                    RestoreLineLeadOutOnLine(otherLine, leadPoint, configuration);
                }
            }
            else
            {
                if (secondDrawObject is not CurveTool curve)
                {
                    throw new NotImplementedException();
                }
                if (otherBevelCuttingType == BevelCuttingType.Side)
                {
                    RestoreArcLeadOutOnCurve(curve, leadPoint, isInnerCloseShape, configuration);
                }
                else
                {
                    RestoreLineLeadOutOnCurve(curve, leadPoint, configuration);
                }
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
            bool result = true;
            bool isOuterShape = !isInnerCloseShape;
            if (bevelType != BevelCuttingType.Side)
            {
                result = (leadPoint.LeadCuttingDirection.ManualCuttingDirection == leadPoint.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, leadPoint.Type, isOuterShape, hasPartialBevel: false, isPreview: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint, leadPoint.Type, isOuterShape, hasPartialBevel: false, isPreview: false);
            }
            UpdatePiercingHole(leadPoint, configuration);
            return result;
        }

        private static void PlaceArcLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double num = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double leadInLength = leadPoint.LeadInLength;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings))
            {
                leadPoint.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        leadInRadius = 3.0 * cuttingOffset;
                        num = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                    }
                    double sweepAngle = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (num != 0.0 && leadInRadius != 0.0)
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
            }
            else
            {
                double baseAngle = shapeAngle;
                double leadAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    leadAngle = baseAngle + 180.0;
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                }
                else
                {
                    leadAngle = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadAngle, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
            }
        }

        private static void RestoreArcLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double num = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double leadInLength = leadPoint.LeadInLength;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            if (leadPoint.IsModified && leadPoint.LeadInObject is LineTool)
            {
                leadInLength = ((LineParameter)leadPoint.RequireLeadInObject().ShapeParam).Length;
            }
            if (!useManualLeadInLeadOutSettings)
            {
                leadPoint.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        leadInRadius = 3.0 * cuttingOffset;
                        num = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                    }
                    double sweepAngle = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (num != 0.0 && leadInRadius != 0.0)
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
                if (!leadPoint.IsModified)
                {
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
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

        private static void PlaceArcLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadOutLength = leadPoint.LeadOutLength;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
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
            }
            else
            {
                double leadAngle = shapeAngle + leadPoint.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    leadAngle = shapeAngle + 180.0;
                    leadOutLength = num + MExtraOffsetDistance;
                }
                if (isInnerCloseShape && leadPoint.Type != BevelCuttingType.Side)
                {
                    leadOutLength = 0.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadAngle, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
            }
        }

        private void RestoreArcLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadOutAngle = leadPoint.LeadOutAngle;
            double leadOutLength = leadPoint.LeadOutLength;
            double leadInRadius = 0.0;
            double leadInLength = 0.0;
            double secondLeadOutLength = 0.0;
            double leadInAngle = 0.0;
            if (leadPoint.IsModified)
            {
                LeadStrategyHelper.GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint, leadPoint.DrawObjects, ref leadInRadius, ref leadInLength, ref secondLeadOutLength, ref leadInAngle, ref leadOutRadius, ref otherLeadOutLength, ref leadOutLength, ref leadOutAngle);
            }
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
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
                if (!IsModified)
                {
                    leadOutLength = num + MExtraOffsetDistance;
                }
            }
            if (isInnerCloseShape && leadPoint.Type != BevelCuttingType.Side)
            {
                leadOutAngle = 0.0;
                leadOutLength = 0.0;
            }
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadAngle, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
        }

        private static void PlaceLineLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadInAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            _ = leadPoint.LeadInLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double leadInLength = (2.0 * num) + MExtraOffsetDistance;
            if (leadInLength == 0.0)
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                return;
            }
            double baseAngle = shapeAngle;
            double oppositeAngle = baseAngle + 180.0;
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
        }

        private static void RestoreLineLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadInAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            _ = leadPoint.LeadInLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double leadInLength = (2.0 * num) + MExtraOffsetDistance;
            if (leadPoint.IsModified && leadPoint.LeadInObject is LineTool)
            {
                leadInLength = ((LineParameter)leadPoint.RequireLeadInObject().ShapeParam).Length;
            }
            if (leadInLength == 0.0)
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                return;
            }
            double baseAngle = shapeAngle;
            double oppositeAngle = baseAngle + 180.0;
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
        }

        private static void PlaceLineLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadOutAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            _ = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double leadOutLength = num + MExtraOffsetDistance;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            shapeAngle += 180.0;
            double oppositeAngle = shapeAngle + 180.0;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, oppositeAngle, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
        }

        private static void RestoreLineLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadOutAsArcSelected = false;
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            _ = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double leadOutLength = num + MExtraOffsetDistance;
            if (leadPoint.IsModified && leadPoint.LeadOutObject is LineTool)
            {
                leadOutLength = ((LineParameter)leadPoint.RequireLeadOutObject().ShapeParam).Length;
            }
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            shapeAngle += 180.0;
            double oppositeAngle = shapeAngle + 180.0;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, oppositeAngle, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
        }

        private void PlaceArcLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, bool isInnerCloseShape, Configuration configuration)
        {
            _ = leadPoint.LeadInLength;
            _ = leadPoint.LeadInRadius;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            double leadInLength;
            double leadInRadius;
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
                            lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, (!isInnerCloseShape) ? ConversionHelper.DegressToRadians(lineAngle) : ConversionHelper.DegressToRadians(lineAngle + 180.0), leadPoint.LeadInRadius, isRounded: false);
                        double startAngle = (!isInnerCloseShape) ? (lineAngle - sweepAngle + 180.0) : (lineAngle - sweepAngle);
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
                            lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                        double lineLeadAngle = (!isInnerCloseShape) ? (lineAngle + 90.0 - leadPoint.LeadInAngle) : (lineAngle - 90.0 - leadPoint.LeadInAngle);
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, lineLeadAngle, isDegrees: true);
                    }
                    return;
                }
                leadPoint.IsLeadInAsArcSelected = true;
                leadInRadius = 3.0 * num;
                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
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
                        lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, bevelOffset))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double diameter = curve.CurveParam.Radius * 2.0;
                if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    leadInRadius = diameter / 4.0;
                    leadInLength = 0.79 * diameter;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInLength = leadInLength;
                }
                double smallHoleSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 180.0), leadInRadius, isRounded: false);
                double smallHoleAngle = lineAngle - smallHoleSweep;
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
                        lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, (!isInnerCloseShape) ? ConversionHelper.DegressToRadians(lineAngle) : ConversionHelper.DegressToRadians(lineAngle + 180.0), leadPoint.LeadInRadius, isRounded: false);
                    double arcStartAngle = (!isInnerCloseShape) ? (lineAngle - arcSweep + 180.0) : (lineAngle - arcSweep);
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
                        lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double arcLineAngle = (!isInnerCloseShape) ? (lineAngle + 90.0 - leadPoint.LeadInAngle) : (lineAngle - 90.0 - leadPoint.LeadInAngle);
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, arcLineAngle, isDegrees: true);
                }
                return;
            }
            leadPoint.IsLeadInAsArcSelected = true;
            leadInRadius = 3.0 * num;
            leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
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
                        lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, otherOriginalSideObject as ArcTool, arcBevelOffset))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double curveSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, isRounded: false);
                double leadInAngle = lineAngle - curveSweep + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, leadInAngle, isDegrees: true);
                leadPoint.LeadInArcCenterPoint = thirdLeadInArcCenterPoint;
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
            }
            else
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
            }
        }

        private void RestoreArcLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, bool isInnerCloseShape, Configuration configuration)
        {
            double otherLeadInLength = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double leadInLength = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double leadOutRadius = 0.0;
            double firstLeadOutLength = 0.0;
            double secondLeadOutLength = 0.0;
            double leadOutAngle = 0.0;
            bool isModified;
            if (isModified = leadPoint.IsModified)
            {
                LeadStrategyHelper.GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint, leadPoint.DrawObjects, ref leadInRadius, ref otherLeadInLength, ref leadInLength, ref leadInAngle, ref leadOutRadius, ref firstLeadOutLength, ref secondLeadOutLength, ref leadOutAngle);
            }
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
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
                            lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, (!isInnerCloseShape) ? ConversionHelper.DegressToRadians(lineAngle) : ConversionHelper.DegressToRadians(lineAngle + 180.0), leadPoint.LeadInRadius, isRounded: false);
                        double startAngle = (!isInnerCloseShape) ? (lineAngle - sweepAngle + 180.0) : (lineAngle - sweepAngle);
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
                            lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                        }
                        double lineLeadAngle = (!isInnerCloseShape) ? (lineAngle + 90.0 - leadPoint.LeadInAngle) : (lineAngle - 90.0 - leadPoint.LeadInAngle);
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, lineLeadAngle, isDegrees: true);
                    }
                    return;
                }
                leadPoint.IsLeadInAsArcSelected = true;
                leadInRadius = 3.0 * num;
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
                        lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, bevelOffset))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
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
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 180.0), leadInRadius, isRounded: false);
                double smallHoleAngle = lineAngle - smallHoleSweep;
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
                        lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, (!isInnerCloseShape) ? ConversionHelper.DegressToRadians(lineAngle) : ConversionHelper.DegressToRadians(lineAngle + 180.0), leadPoint.LeadInRadius, isRounded: false);
                    double arcStartAngle = (!isInnerCloseShape) ? (lineAngle - arcSweep + 180.0) : (lineAngle - arcSweep);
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
                        lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double arcLineAngle = (!isInnerCloseShape) ? (lineAngle + 90.0 - leadPoint.LeadInAngle) : (lineAngle - 90.0 - leadPoint.LeadInAngle);
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, arcLineAngle, isDegrees: true);
                }
                return;
            }
            leadPoint.IsLeadInAsArcSelected = true;
            if (!isModified)
            {
                leadInRadius = 3.0 * num;
                otherLeadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            }
            if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
            {
                lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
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
                        lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (otherOriginalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, otherOriginalSideObject as ArcTool, arcBevelOffset))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double curveSweep = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, isRounded: false);
                double curveStartAngle = lineAngle - curveSweep + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    curveStartAngle = lineAngle + curveSweep - 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, curveStartAngle, isDegrees: true);
                leadPoint.LeadInArcCenterPoint = thirdLeadInArcCenterPoint;
                leadPoint.LeadInLength = otherLeadInLength;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = curveStartAngle;
            }
            else
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
            }
        }

        private void PlaceArcLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, bool isInnerCloseShape, Configuration configuration)
        {
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadOutLength = leadPoint.LeadOutLength;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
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
            leadOutRadius = 3.0 * num;
            otherLeadOutLength = (1.5 * num) + MExtraOffsetDistance;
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

        private void RestoreArcLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, bool isInnerCloseShape, Configuration configuration)
        {
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadOutAngle = leadPoint.LeadOutAngle;
            double leadOutLength = leadPoint.LeadOutLength;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            double leadInRadius = 0.0;
            double leadInLength = 0.0;
            double secondLeadOutLength = 0.0;
            double leadInAngle = 0.0;
            if (leadPoint.IsModified)
            {
                LeadStrategyHelper.GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint, leadPoint.DrawObjects, ref leadInRadius, ref leadInLength, ref secondLeadOutLength, ref leadInAngle, ref leadOutRadius, ref otherLeadOutLength, ref leadOutLength, ref leadOutAngle);
            }
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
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
            if (!IsModified)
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
                double curveEndAngle = lineAngle + curveSweep + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    curveEndAngle = lineAngle - curveSweep - 180.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(thirdLeadOutArcCenterPoint, leadOutRadius, curveEndAngle, isDegrees: true);
                leadPoint.LeadOutArcCenterPoint = thirdLeadOutArcCenterPoint;
                leadPoint.LeadOutLength = otherLeadOutLength;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutAngle = curveEndAngle;
            }
            else
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
            }
        }

        private void PlaceLineLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadInAsArcSelected = false;
            _ = leadPoint.LeadInRadius;
            _ = leadPoint.LeadInLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double leadInRadius = 3.0 * num;
            double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            if (leadInLength == 0.0)
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                return;
            }
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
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
                    lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, bevelOffset))
            {
                lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
            }
            double leadDirection = lineAngle;
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadDirection, isDegrees: true);
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
        }

        private void RestoreLineLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadInAsArcSelected = false;
            _ = leadPoint.LeadInRadius;
            _ = leadPoint.LeadInLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double leadInRadius = 3.0 * num;
            double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            if (leadPoint.IsModified && leadPoint.LeadInObject is LineTool)
            {
                leadInLength = ((LineParameter)leadPoint.RequireLeadInObject().ShapeParam).Length;
            }
            if (leadInLength == 0.0)
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                return;
            }
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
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
                    lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, bevelOffset))
            {
                lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
            }
            double leadDirection = lineAngle;
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadDirection, isDegrees: true);
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
        }

        private void PlaceLineLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadOutAsArcSelected = false;
            _ = leadPoint.LeadOutRadius;
            _ = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            _ = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            double leadOutRadius = 3.0 * num;
            double leadOutLength = (1.5 * num) + MExtraOffsetDistance;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                return;
            }
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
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
            double leadDirection = lineAngle - 45.0;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadDirection, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
        }

        private void RestoreLineLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadOutAsArcSelected = false;
            _ = leadPoint.LeadOutRadius;
            _ = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            _ = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            double leadOutRadius = 3.0 * num;
            double leadOutLength = (1.5 * num) + MExtraOffsetDistance;
            if (leadPoint.IsModified && leadPoint.LeadOutObject is LineTool)
            {
                leadOutLength = ((LineParameter)leadPoint.RequireLeadOutObject().ShapeParam).Length;
            }
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                return;
            }
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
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
            double leadDirection = lineAngle - 45.0;
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
            {
                leadDirection = lineAngle + 45.0;
            }
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadDirection, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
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

        private bool TryPlaceBevelCornerLeads(IDrawObject firstDrawObject, IDrawObject secondDrawObject, LeadPoint leadPoint, UnitPoint liPointOnShape, UnitPoint loPointOnShape, Configuration configuration, BevelCuttingType bevelCuttingType, ref bool canRetry, List<CAMShapeTool> camShapes, Func<bool>? warnIntersectionAction)
        {
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(firstDrawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = liPointOnShape;
            if (firstDrawObject is LineTool line)
            {
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadInOnLine(firstDrawObject, leadPoint, configuration);
                }
                else
                {
                    PlaceBevelArcLeadInOnLine(line, leadPoint, configuration);
                }
            }
            else
            {
                if (firstDrawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadInOnCurve(curveTool, leadPoint, configuration);
                }
                else
                {
                    PlaceBevelArcLeadInOnCurve(curveTool, leadPoint, configuration);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = loPointOnShape;
            if (secondDrawObject is LineTool otherLine)
            {
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadOutOnLine(secondDrawObject, leadPoint, configuration);
                }
                else
                {
                    PlaceBevelArcLeadOutOnLine(otherLine, leadPoint, configuration);
                }
            }
            else
            {
                if (secondDrawObject is not CurveTool curve)
                {
                    throw new NotImplementedException();
                }
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadOutOnCurve(curve, leadPoint, configuration);
                }
                else
                {
                    PlaceBevelArcLeadOutOnCurve(curve, leadPoint, configuration);
                }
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

        private bool TryPlaceBevelCornerLeadsKeepingEdits(IDrawObject firstDrawObject, IDrawObject secondDrawObject, LeadPoint leadPoint, UnitPoint liPointOnShape, UnitPoint loPointOnShape, bool isInnerCloseShape, Configuration configuration, BevelCuttingType bevelCuttingType, ref bool canRetry, List<CAMShapeTool> camShapes, Func<bool>? warnIntersectionAction)
        {
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(firstDrawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = liPointOnShape;
            if (firstDrawObject is LineTool line)
            {
                if (IsNonTransitBevelEdgesCase)
                {
                    RestoreBevelLineLeadInOnLine(firstDrawObject, leadPoint, configuration);
                }
                else
                {
                    PlaceBevelArcLeadInOnLine(line, leadPoint, configuration);
                }
            }
            else
            {
                if (firstDrawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadInOnCurve(curveTool, leadPoint, configuration);
                }
                else
                {
                    PlaceBevelArcLeadInOnCurve(curveTool, leadPoint, configuration);
                }
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = loPointOnShape;
            if (secondDrawObject is LineTool otherLine)
            {
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadOutOnLine(secondDrawObject, leadPoint, configuration);
                }
                else
                {
                    PlaceBevelArcLeadOutOnLine(otherLine, leadPoint, configuration);
                }
            }
            else
            {
                if (secondDrawObject is not CurveTool curve)
                {
                    throw new NotImplementedException();
                }
                if (IsNonTransitBevelEdgesCase)
                {
                    PlaceBevelLineLeadOutOnCurve(curve, leadPoint, configuration);
                }
                else
                {
                    PlaceBevelArcLeadOutOnCurve(curve, leadPoint, configuration);
                }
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
            bool flag;
            bool isOuterShape = !isInnerCloseShape;
            flag = (leadPoint.LeadCuttingDirection.ManualCuttingDirection == leadPoint.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, leadPoint.Type, isOuterShape, hasPartialBevel: false, isPreview: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint, leadPoint.Type, isOuterShape, hasPartialBevel: false, isPreview: false);
            UpdatePiercingHole(leadPoint, configuration);
            return flag;
        }

        private void PlaceBevelArcLeadInOnLine(IDrawObject otherDrawObject, LeadPoint leadPoint, Configuration configuration)
        {
            _ = ShapeHelper.GetShapeAngle(otherDrawObject);
            _ = leadPoint.LeadInLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject? drawObject = GetPreviousCloseShapeLastObject();
            double angleBetweenLines;
            LineTool? lineTool = null;
            LineTool? otherLineTool = null;
            if (otherDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                lineTool = otherDrawObject as LineTool;
            }
            else if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)otherDrawObject, atStart: true);
            }
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    otherLineTool = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    otherLineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)drawObject, atStart: false);
                }
            }
            angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool, otherLineTool);
            double leadDirection = leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CCW
                ? (angleBetweenLines == -1.0 || angleBetweenLines.EqualsInPrecision4(0.0)) ? ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + 90.0) : ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + (angleBetweenLines / 2.0))
                : (angleBetweenLines == -1.0 || angleBetweenLines.EqualsInPrecision4(0.0)) ? ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle - 90.0) : ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle - (angleBetweenLines / 2.0));
            leadPoint.IsLeadInAsArcSelected = false;
            double leadInLength = (2.0 * num) + MExtraOffsetDistance;
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadDirection, isDegrees: true);
            if (!(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead))
            {
                leadDirection += 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadDirection, isDegrees: true);
            }
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
        }

        private void PlaceBevelArcLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            _ = leadPoint.LeadInLength;
            _ = leadPoint.LeadInRadius;
            double otherLeadInLength = leadPoint.LeadInLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject? drawObject = GetPreviousCloseShapeLastObject();
            double angleBetweenLines;
            LineTool lineTool;
            LineTool? otherLineTool = null;
            lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: true);
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    otherLineTool = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    otherLineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)drawObject, atStart: false);
                }
            }
            angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool, otherLineTool);
            double leadDirection;
            leadDirection = (angleBetweenLines == -1.0 || angleBetweenLines.EqualsInPrecision4(0.0)) ? (lineTool.LineParam.Angle + 90.0) : (lineTool.LineParam.Angle + (angleBetweenLines / 2.0));
            UnitPoint startPoint = curve.CurveParam.StartPoint;
            _ = LeadHelper.MaterialThickness;
            leadPoint.LiPointOnShape = startPoint;
            double leadInRadius = 3.0 * num;
            double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            double diameter = curve.CurveParam.Radius * 2.0;
            if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                leadInRadius = diameter / 4.0;
                leadInLength = (0.79 * diameter) + MExtraOffsetDistance;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInLength = leadInLength;
            }
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadDirection, isDegrees: true);
                if (!(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead))
                {
                    leadDirection += 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadDirection, isDegrees: true);
                }
                leadPoint.LeadInLength = otherLeadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
            }
            else
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
            }
        }

        private void PlaceBevelArcLeadOutOnLine(IDrawObject otherDrawObject, LeadPoint leadPoint, Configuration configuration)
        {
            _ = ShapeHelper.GetShapeAngle(otherDrawObject);
            double otherMmScan = CommonConstants.MMScan;
            double mmScan = CommonConstants.MMScan;
            double leadOutLength = CommonConstants.MMScan;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherMmScan, ref mmScan, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            _ = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject? drawObject = GetNextCloseShapeFirstObject();
            double num;
            LineTool? otherLineTool = null;
            LineTool? lineTool = null;
            if (otherDrawObject.ObjectType == CommonEnums.EShape.Line)
            {
                otherLineTool = otherDrawObject as LineTool;
            }
            else if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                otherLineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)otherDrawObject, atStart: false);
            }
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    lineTool = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)drawObject, atStart: true);
                }
            }
            num = LineHelper.GetAngleBetweenLines(otherLineTool, lineTool);
            double leadDirection;
            leadDirection = (num == -1.0 || num.EqualsInPrecision4(0.0)) ? ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + 45.0) : ((lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.Angle + (num / 2.0));
            leadPoint.IsLeadOutAsArcSelected = false;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadDirection, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
        }

        private void PlaceBevelArcLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            double otherMmScan = CommonConstants.MMScan;
            double mmScan = CommonConstants.MMScan;
            double leadOutLength = CommonConstants.MMScan;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherMmScan, ref mmScan, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            leadPoint.IsLeadOutAsArcSelected = false;
            CloseShapeTool? closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(OriginalDrawObject as CloseShapeTool);
            IDrawObject? drawObject = GetNextCloseShapeFirstObject();
            double num;
            LineTool lineTool;
            LineTool? line = null;
            lineTool = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: false);
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    line = drawObject as LineTool;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    line = ShapeHelper.GetLineSegmentFragmentFromCurve((CurveTool)drawObject, atStart: true);
                }
            }
            num = LineHelper.GetAngleBetweenLines(lineTool, line);
            double leadDirection;
            leadDirection = (num == -1.0 || num.EqualsInPrecision4(0.0)) ? ((line ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.Angle + 45.0) : ((line ?? throw new UnreachableException("lineTool2 has no value.")).LineParam.Angle + (num / 2.0));
            UnitPoint endPoint = curve.CurveParam.EndPoint;
            leadPoint.LoPointOnShape = endPoint;
            if (otherMmScan != 0.0 && mmScan != 0.0)
            {
                if (curve.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                {
                    leadDirection += 180.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, otherMmScan, leadDirection, isDegrees: true);
                if (!(closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead))
                {
                    leadDirection += 180.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, otherMmScan, leadDirection, isDegrees: true);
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

        private static void PlaceBevelLineLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            leadPoint.IsLeadInAsArcSelected = false;
            _ = leadPoint.LeadInRadius;
            double leadInLength = leadPoint.LeadInLength;
            if (leadInLength == 0.0)
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                return;
            }
            double leadInRadius = 3.0 * num;
            leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            double normalAngle = shapeAngle + 90.0;
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, normalAngle, isDegrees: true);
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
        }

        private static void RestoreBevelLineLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            leadPoint.IsLeadInAsArcSelected = false;
            _ = leadPoint.LeadInRadius;
            double leadInLength = leadPoint.LeadInLength;
            if (leadInLength == 0.0)
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                return;
            }
            double leadInRadius = 3.0 * num;
            leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            double normalAngle = shapeAngle + 90.0;
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                normalAngle = shapeAngle - 90.0;
            }
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, normalAngle, isDegrees: true);
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
        }

        private void PlaceBevelLineLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadInAsArcSelected = false;
            _ = leadPoint.LeadInRadius;
            _ = leadPoint.LeadInLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            double leadInRadius = 3.0 * num;
            double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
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
                    lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, bevelOffset))
            {
                lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
            }
            double diameter = curve.CurveParam.Radius * 2.0;
            if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
            {
                _ = diameter / 4.0;
                leadInLength = leadPoint.LeadInLength = 0.79 * diameter;
            }
            double oppositeAngle = lineAngle + 180.0;
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
        }

        private static void PlaceBevelLineLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            leadPoint.IsLeadOutAsArcSelected = false;
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            _ = leadPoint.LeadOutLength;
            double leadOutLength = CommonConstants.MMScan;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                return;
            }
            double leadDirection = shapeAngle + 45.0;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadDirection, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
        }

        private void PlaceBevelLineLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadOutAsArcSelected = false;
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            _ = leadPoint.LeadOutLength;
            _ = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            double leadOutLength = CommonConstants.MMScan;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                return;
            }
            CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
            double num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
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
                    num = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, bevelOffset))
            {
                num = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
            }
            double leadDirection = num + 180.0 - 45.0;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadDirection, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
        }

        private IDrawObject? GetPreviousCloseShapeLastObject()
        {
            if (TargetCloseShape == null)
            {
                return null;
            }

            int num = MLastCutCloseShapes.IndexOf(TargetCloseShape);
            if (num == -1)
            {
                num = MLastCutCloseShapes.FindIndex(closeShape => closeShape.FamilyId == TargetCloseShape.FamilyId);
                if (num == -1)
                {
                    return null;
                }
            }
            int previousIndex = ShapeHelper.GetPreviousIndex(num, MLastCutCloseShapes.Count);
            if (previousIndex == -1)
            {
                return null;
            }
            if (num == previousIndex)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = MLastCutCloseShapes[previousIndex];
            return closeShapeTool.CloseShapeParam.DrawingObjects.LastOrDefault();
        }

        private IDrawObject? GetNextCloseShapeFirstObject()
        {
            if (TargetCloseShape == null)
            {
                return null;
            }

            int num = MLastCutCloseShapes.IndexOf(TargetCloseShape);
            if (num == -1)
            {
                num = MLastCutCloseShapes.FindIndex(closeShape => closeShape.FamilyId == TargetCloseShape.FamilyId);
                if (num == -1)
                {
                    return null;
                }
            }
            int nextIndex = ShapeHelper.GetNextIndex(num, MLastCutCloseShapes.Count);
            if (nextIndex == -1)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = MLastCutCloseShapes[nextIndex];
            return closeShapeTool.CloseShapeParam.DrawingObjects.FirstOrDefault();
        }

        protected override CloseShapeTool? GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

    }
}
