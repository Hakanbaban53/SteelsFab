using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class BevelLeadPoint : LeadPoint
    {
        [ProtoMember(1, AsReference = true)]
        public CloseShapeTool? OriginalSideCloseShape;

        internal CloseShapeTool RequireOriginalSideCloseShape()
        {
            return OriginalSideCloseShape
                ?? throw new InvalidOperationException("The lead point has no original side shape.");
        }

        [ProtoMember(2)]
        private readonly bool isInnerCloseShape;

        private readonly double cuttingOffset;

        private double MExtraOffsetDistance { get; set; }

        public BevelLeadPoint()
        {
        }

        public BevelLeadPoint(BevelLeadPoint bevelLeadPoint0)
            : base(bevelLeadPoint0)
        {
            ArgumentNullException.ThrowIfNull(bevelLeadPoint0);
            OriginalSideCloseShape = bevelLeadPoint0.OriginalSideCloseShape;
        }

        public BevelLeadPoint(BevelLeadPoint bevelLeadPoint0, bool isCopy)
            : base(bevelLeadPoint0, isCopy)
        {
            ArgumentNullException.ThrowIfNull(bevelLeadPoint0);
            OriginalSideCloseShape = bevelLeadPoint0.OriginalSideCloseShape;
        }

        public BevelLeadPoint(NewLeadPointInput newLeadPointInput0, IDrawObject idrawObject0)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), !GetTargetCloseShape(newLeadPointInput0).IsOuterShape)
        {
            ArgumentNullException.ThrowIfNull(newLeadPointInput0.OriginalSideCloseShape);
            CloseShapeTool closeShapeTool = GetTargetCloseShape(newLeadPointInput0);
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(newLeadPointInput0.OriginalSideCloseShape)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(newLeadPointInput0.OriginalSideCloseShape, newLeadPointInput0.BevelType);
            }
            if (BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnObjectsConnection(newLeadPointInput0.OriginalSideCloseShape, newLeadPointInput0.BevelType))
            {
                flag = false;
            }
            OriginalSideCloseShape = newLeadPointInput0.OriginalSideCloseShape;
            IsLiloPointOnShapeDifferent = false;
            if (flag)
            {
                IsLiloPointOnShapeDifferent = true;
            }
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            Type = newLeadPointInput0.BevelType;
            isInnerCloseShape = !closeShapeTool.IsOuterShape;
            IsOuterLead = !isInnerCloseShape;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.EOperationMode.Cutting;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject0;
            cuttingOffset = LeadFormulas.GetCuttingOffset(newLeadPointInput0.Configuration, IsOuterLead);
            if (flag)
            {
                if (!TryPlaceLeads(newLeadPointInput0, this))
                {
                    throw new LeadPointFailedException();
                }
            }
            else
            {
                bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
                BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = BevelCloseShapeLeadPoint.GetOldLeadPoint();
                if (bevelCloseShapeLeadPoint != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count == 1)
                {
                    BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
                    if (bevelLeadPoint != null)
                    {
                        _ = LastCutEdgeHelper.CopyLastCutParameter(bevelLeadPoint.DrawObjects, DrawObjects);
                    }
                }
                bool isValid = TryPlaceOuterContourLead(newLeadPointInput0, closeShapeTool, this, newLeadPointInput0.NestedShapesOrEmpty, ref isAllowedToValidate, newLeadPointInput0.WarnIntersectionAction, newLeadPointInput0.CanUseAlternativeLeadSettings);
                newLeadPointInput0.IsValid = isValid;
                newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
                IsGeneratedBasedOnNewStrategy = true;
                if (!isValid)
                {
                    throw new LeadPointFailedException();
                }
            }
            if (newLeadPointInput0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
        }

        public BevelLeadPoint(UpdateLeadPointInput updateLeadPointInput0, IDrawObject idrawObject0, bool isInner)
        {
            bool flag = false;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            OriginalSideCloseShape = updateLeadPointInput0.OriginalSideCloseShape;
            IsLiloPointOnShapeDifferent = false;
            CloseShapeTool closeShapeTool = GetTargetCloseShape(updateLeadPointInput0.RequireTargetShape());
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            Type = updateLeadPointInput0.BevelType;
            isInnerCloseShape = !closeShapeTool.IsOuterShape;
            IsOuterLead = !isInnerCloseShape;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject0;
            cuttingOffset = LeadFormulas.GetCuttingOffset(updateLeadPointInput0.Configuration, IsOuterLead);
            if (!flag)
            {
                bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
                BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = BevelCloseShapeLeadPoint.GetOldLeadPoint();
                if (bevelCloseShapeLeadPoint != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count == 1)
                {
                    BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
                    if (bevelLeadPoint != null)
                    {
                        _ = LastCutEdgeHelper.CopyLastCutParameter(bevelLeadPoint.DrawObjects, DrawObjects);
                    }
                }
                bool isValid = TryUpdateOuterContourLead(updateLeadPointInput0, closeShapeTool, this, updateLeadPointInput0.NestedShapesOrEmpty, ref isAllowedToValidate, canUseAlternativeLeadSettings: false, isInner);
                updateLeadPointInput0.IsValid = isValid;
                updateLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
                IsGeneratedBasedOnNewStrategy = true;
                if (!isValid)
                {
                    throw new LeadPointFailedException();
                }
            }
            if (updateLeadPointInput0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
        }

        public BevelLeadPoint(UpdateLeadPointInput updateLeadPointInput0, IDrawObject idrawObject0, bool _, bool keepDrawObjects)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            OriginalSideCloseShape = updateLeadPointInput0.OriginalSideCloseShape;
            IsLiloPointOnShapeDifferent = false;
            CloseShapeTool closeShapeTool = GetTargetCloseShape(updateLeadPointInput0.RequireTargetShape());
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            Type = updateLeadPointInput0.BevelType;
            isInnerCloseShape = !closeShapeTool.IsOuterShape;
            IsOuterLead = !isInnerCloseShape;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            bool flag = closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
            DrawObjects = (!keepDrawObjects) ? updateLeadPointInput0.RequireOldLeadPoint().DrawObjects : closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            if (flag)
            {
                DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject0;
            cuttingOffset = LeadFormulas.GetCuttingOffset(updateLeadPointInput0.Configuration, IsOuterLead);
            if (updateLeadPointInput0.RequireOldLeadPoint().IsModified)
            {
                CopyValuesFromLeadPoint(updateLeadPointInput0.RequireOldLeadPoint());
            }
            LiloPointOnShape = updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape;
            SetManualCuttingDirectionSettings(updateLeadPointInput0);
            bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = BevelCloseShapeLeadPoint.GetOldLeadPoint();
            if (bevelCloseShapeLeadPoint != null && bevelCloseShapeLeadPoint.BevelLeadPoints.Count == 1)
            {
                BevelLeadPoint bevelLeadPoint = bevelCloseShapeLeadPoint.BevelLeadPoints[0];
                if (bevelLeadPoint != null)
                {
                    _ = LastCutEdgeHelper.CopyLastCutParameter(bevelLeadPoint.DrawObjects, DrawObjects);
                }
            }
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            bool isValid = TryMoveOuterContourLead(updateLeadPointInput0, closeShapeTool, this, ref isAllowedToValidate);
            updateLeadPointInput0.IsValid = isValid;
            updateLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            IsGeneratedBasedOnNewStrategy = true;
            if (!isValid)
            {
                throw new LeadPointFailedException();
            }
            if (updateLeadPointInput0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
        }

        public BevelLeadPoint(UpdateLeadPointInput updateLeadPointInput0, IDrawObject idrawObject0, bool onEdgesOnly, bool _, bool isInnerShape)
            : base((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).Configuration.DefaultLeadSettings, isInnerShape)
        {
            OriginalSideCloseShape = updateLeadPointInput0.OriginalSideCloseShape;
            IsLiloPointOnShapeDifferent = false;
            if (onEdgesOnly)
            {
                IsLiloPointOnShapeDifferent = true;
                CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(updateLeadPointInput0.RequireOldLeadPoint().DrawObjects, isSilent: true)
                    ?? throw new LeadPointFailedException();
                closeShapeTool.IsOuterShape = !isInnerShape;
                updateLeadPointInput0.TargetShape = closeShapeTool;
            }
            CloseShapeTool targetCloseShape = GetTargetCloseShape(updateLeadPointInput0.RequireTargetShape());
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            Type = updateLeadPointInput0.BevelType;
            isInnerCloseShape = !targetCloseShape.IsOuterShape;
            IsOuterLead = !isInnerCloseShape;
            CuttingDirection = (!isInnerCloseShape) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.Cutting;
            DrawObjects = targetCloseShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject0;
            cuttingOffset = LeadFormulas.GetCuttingOffset(updateLeadPointInput0.Configuration, IsOuterLead);
            if (updateLeadPointInput0.RequireOldLeadPoint().IsModified)
            {
                CopyValuesFromLeadPoint(updateLeadPointInput0.RequireOldLeadPoint());
            }
            SetManualCuttingDirectionSettings(updateLeadPointInput0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            if (onEdgesOnly && !TryUpdateLeads(updateLeadPointInput0, this))
            {
                throw new LeadPointFailedException();
            }
            if (updateLeadPointInput0.Configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetLeadOut(this);
            }
            updateLeadPointInput0.IsValid = true;
            updateLeadPointInput0.IsAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            IsGeneratedBasedOnNewStrategy = true;
        }

        private bool TryPlaceLeads(NewLeadPointInput newLeadPointInput, LeadPoint leadPoint)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            bool canRetry = true;
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            leadPoint.DrawObjects = shapesToLinesAndCurves;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject drawObject2 = leadPoint.DrawObjects.First();
            IDrawObject drawObject = leadPoint.DrawObjects.Last();
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
            leadPoint.LiPointOnShape = startPoint;
            leadPoint.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                leadPoint.IsLeadOutAsArcSelected = true;
            }
            return TryPlaceCornerLeads(drawObject2, drawObject, leadPoint, startPoint, endPoint, configuration, newLeadPointInput.BevelType, ref canRetry, newLeadPointInput.NestedShapesOrEmpty, newLeadPointInput.WarnIntersectionAction);
        }

        private bool TryUpdateLeads(UpdateLeadPointInput updateLeadPointInput, LeadPoint leadPoint)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects.CloneWithSameId();
            bool canRetry = true;
            List<IDrawObject> cuttingDrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref cuttingDrawingObjects);
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref cuttingDrawingObjects);
            }
            Configuration configuration = Configuration.GetConfiguration();
            leadPoint.CuttingDrawingObjects = cuttingDrawingObjects;
            IDrawObject drawObject2 = cuttingDrawingObjects.First();
            IDrawObject drawObject = cuttingDrawingObjects.Last();
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
            leadPoint.LiPointOnShape = startPoint;
            leadPoint.LoPointOnShape = endPoint;
            if (isInnerCloseShape)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                leadPoint.IsLeadOutAsArcSelected = true;
            }
            return TryUpdateCornerLeads(drawObject2, drawObject, leadPoint, startPoint, endPoint, isInnerCloseShape, configuration, updateLeadPointInput.BevelType, ref canRetry, updateLeadPointInput.NestedShapesOrEmpty, updateLeadPointInput.WarnIntersectionAction);
        }

        protected override LeadPoint CloneMember()
        {
            BevelLeadPoint bevelLeadPoint = new(this, isCopy: true)
            {
                CuttingDirection = CuttingDirection,
                OriginalSideCloseShape = OriginalSideCloseShape
            };
            return bevelLeadPoint;
        }

        private bool TryPlaceCornerLeads(IDrawObject firstDrawObject, IDrawObject secondDrawObject, LeadPoint leadPoint, UnitPoint liPointOnShape, UnitPoint loPointOnShape, Configuration configuration, BevelCuttingType bevelCuttingType, ref bool canRetry, List<CAMShapeTool> camShapes, Func<bool>? warnIntersectionAction)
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
                PlaceLeadInOnCurve(curveTool, leadPoint, configuration);
            }
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(secondDrawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = loPointOnShape;
            if (secondDrawObject is LineTool line2)
            {
                PlaceLeadOutOnLine(line2, leadPoint, configuration);
            }
            else
            {
                if (secondDrawObject is not CurveTool curve)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curve, leadPoint, configuration);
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
            CAxisHelper.SetCAxisStatus(isEnabled: true);
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                LeadHelper.SetPiercingHoleForLead(leadPoint, cuttingOffset, configuration.IsLaserMachine);
            }
            return true;
        }

        private bool TryUpdateCornerLeads(IDrawObject firstDrawObject, IDrawObject secondDrawObject, LeadPoint leadPoint, UnitPoint liPointOnShape, UnitPoint loPointOnShape, bool isInnerCloseShape, Configuration configuration, BevelCuttingType bevelCuttingType, ref bool canRetry, List<CAMShapeTool> camShapes, Func<bool>? warnIntersectionAction)
        {
            MExtraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(firstDrawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = liPointOnShape;
            if (firstDrawObject is LineTool line3)
            {
                RestoreLeadInOnLine(line3, leadPoint, configuration);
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
            if (secondDrawObject is LineTool line4)
            {
                RestoreLeadOutOnLine(line4, leadPoint, configuration);
            }
            else
            {
                if (secondDrawObject is not CurveTool curve)
                {
                    throw new NotImplementedException();
                }
                RestoreLeadOutOnCurve(curve, leadPoint, configuration);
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
            CAxisHelper.SetCAxisStatus(flag);
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                LeadHelper.SetPiercingHoleForLead(leadPoint, cuttingOffset, configuration.IsLaserMachine);
            }
            return flag;
        }

        public IDrawObject GetOriginalSideObject(IDrawObject curve)
        {
            if (OriginalSideCloseShape == null)
            {
                return curve;
            }
            IDrawObject? drawObject = OriginalSideCloseShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject2 => drawObject2.Id == curve.Id || drawObject2.FamilyId == curve.FamilyId);
            return drawObject ?? curve;
        }

        private void PlaceLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            leadPoint.IsLeadInAsArcSelected = false;
            _ = leadPoint.LeadInRadius;
            double leadInLength = leadPoint.LeadInLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            if (isInnerCloseShape)
            {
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
            else
            {
                double lineAngle = shapeAngle;
                leadInLength = (2.0 * num) + MExtraOffsetDistance;
                double oppositeAngle = lineAngle + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
            }
        }

        private void RestoreLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            leadPoint.IsLeadInAsArcSelected = false;
            _ = leadPoint.LeadInRadius;
            double num = leadPoint.LeadInLength;
            double offset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            if (leadPoint.IsModified && leadPoint.LeadInObject is LineTool)
            {
                num = GetLineLength(leadPoint.LeadInObject);
            }
            if (isInnerCloseShape)
            {
                if (num == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                    return;
                }
                if (!leadPoint.IsModified)
                {
                    double leadInRadius = 3.0 * offset;
                    num = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                }
                double normalAngle = shapeAngle + 90.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    normalAngle = shapeAngle - 90.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num, normalAngle, isDegrees: true);
                leadPoint.LeadInLength = num;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
            }
            else
            {
                double lineAngle = shapeAngle;
                if (!leadPoint.IsModified)
                {
                    num = (2.0 * offset) + MExtraOffsetDistance;
                }
                double oppositeAngle = lineAngle + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num, oppositeAngle, isDegrees: true);
                leadPoint.LeadInLength = num;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
            }
        }

        private void PlaceLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadInAsArcSelected = false;
            _ = leadPoint.LeadInRadius;
            _ = leadPoint.LeadInLength;
            double num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            double offset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double leadInLength;
            if (isInnerCloseShape)
            {
                double leadInRadius = 3.0 * offset;
                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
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
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape, originalSideObject as ArcTool, bevelOffset))
                {
                    num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double diameter = curve.CurveParam.Radius * 2.0;
                if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan) && !leadPoint.IsModified)
                {
                    _ = diameter / 4.0;
                    leadInLength = leadPoint.LeadInLength = 0.79 * diameter;
                }
                double oppositeAngle = num + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, oppositeAngle, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                return;
            }
            leadInLength = (2.0 * offset) + MExtraOffsetDistance;
            CloseShapeTool? originalSideCloseShape2 = OriginalSideCloseShape;
            if (leadInLength == 0.0)
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                return;
            }
            num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            IDrawObject originalSideObject2 = GetOriginalSideObject(curve);
            double arcBevelOffset = -1.0;
            if (originalSideObject2 == curve)
            {
                arcBevelOffset = BevelShapeHelper.GetBevelOffset(originalSideObject2, leadPoint.Type);
            }
            if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, arcBevelOffset))
                {
                    num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, arcBevelOffset))
            {
                num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
            }
            double tangentAngle = num;
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, tangentAngle, isDegrees: true);
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
        }

        private void RestoreLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadInAsArcSelected = false;
            _ = leadPoint.LeadInRadius;
            double num = leadPoint.LeadInLength;
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            double offset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            if (leadPoint.IsModified && leadPoint.LeadInObject is LineTool)
            {
                num = GetLineLength(leadPoint.LeadInObject);
            }
            if (isInnerCloseShape)
            {
                if (!leadPoint.IsModified)
                {
                    double leadInRadius = 3.0 * offset;
                    num = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                }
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
                if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan) && !leadPoint.IsModified)
                {
                    _ = diameter / 4.0;
                    num = leadPoint.LeadInLength = 0.79 * diameter;
                }
                double oppositeAngle = lineAngle + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    oppositeAngle = lineAngle - 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num, oppositeAngle, isDegrees: true);
                leadPoint.LeadInLength = num;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                return;
            }
            if (!leadPoint.IsModified)
            {
                num = (2.0 * offset) + MExtraOffsetDistance;
            }
            CloseShapeTool? originalSideCloseShape2 = OriginalSideCloseShape;
            if (num == 0.0)
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                return;
            }
            lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            IDrawObject originalSideObject2 = GetOriginalSideObject(curve);
            double arcBevelOffset = -1.0;
            if (originalSideObject2 == curve)
            {
                arcBevelOffset = BevelShapeHelper.GetBevelOffset(originalSideObject2, leadPoint.Type);
            }
            if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, arcBevelOffset))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, arcBevelOffset))
            {
                lineAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
            }
            double tangentAngle = lineAngle;
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
            {
                tangentAngle = lineAngle - 45.0;
            }
            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num, tangentAngle, isDegrees: true);
            leadPoint.LeadInLength = num;
            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
        }

        private void PlaceLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            leadPoint.IsLeadOutAsArcSelected = false;
            double leadOutLength = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            if (leadPoint.IsModified && leadPoint.LeadInObject is LineTool)
            {
                leadOutLength = GetLineLength(leadPoint.LeadInObject);
            }
            if (isInnerCloseShape)
            {
                leadOutLength = CommonConstants.MMScan;
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                    return;
                }
                double leadOutDirection = shapeAngle + 45.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
            }
            else
            {
                shapeAngle += 180.0;
                double oppositeAngle = shapeAngle + 180.0;
                leadOutLength = num + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, oppositeAngle, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
            }
        }

        private void RestoreLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            leadPoint.IsLeadOutAsArcSelected = false;
            double leadOutLength = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            if (leadPoint.IsModified && leadPoint.LeadInObject is LineTool)
            {
                leadOutLength = GetLineLength(leadPoint.LeadOutObject);
            }
            if (isInnerCloseShape)
            {
                if (!leadPoint.IsModified)
                {
                    leadOutLength = CommonConstants.MMScan;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                    return;
                }
                double leadOutDirection = shapeAngle + 45.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    leadOutDirection = shapeAngle - 45.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
            }
            else
            {
                shapeAngle += 180.0;
                double oppositeAngle = shapeAngle + 180.0;
                if (!leadPoint.IsModified)
                {
                    leadOutLength = num + MExtraOffsetDistance;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, oppositeAngle, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
            }
        }

        private void PlaceLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadOutAsArcSelected = false;
            double leadOutLength = leadPoint.LeadOutLength;
            _ = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            double offset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double num;
            if (isInnerCloseShape)
            {
                leadOutLength = CommonConstants.MMScan;
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                    return;
                }
                CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
                num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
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
                double offsetOppositeAngle = num + 180.0 - 45.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, offsetOppositeAngle, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                return;
            }
            leadOutLength = offset + MExtraOffsetDistance;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                return;
            }
            CloseShapeTool? originalSideCloseShape2 = OriginalSideCloseShape;
            num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            IDrawObject originalSideObject2 = GetOriginalSideObject(curve);
            double arcBevelOffset = -1.0;
            if (originalSideObject2 == curve)
            {
                arcBevelOffset = BevelShapeHelper.GetBevelOffset(originalSideObject2, leadPoint.Type);
            }
            if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, arcBevelOffset))
                {
                    num = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, arcBevelOffset))
            {
                num = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
            }
            double offsetAngle = num - 45.0;
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, offsetAngle, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
        }

        private void RestoreLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration)
        {
            leadPoint.IsLeadOutAsArcSelected = false;
            double leadOutLength = leadPoint.LeadOutLength;
            _ = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            double offset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            if (leadPoint.IsModified && leadPoint.LeadInObject is LineTool)
            {
                leadOutLength = GetLineLength(leadPoint.LeadOutObject);
            }

            double num;
            if (isInnerCloseShape)
            {
                if (!leadPoint.IsModified)
                {
                    leadOutLength = CommonConstants.MMScan;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                    return;
                }
                CloseShapeTool? originalSideCloseShape = OriginalSideCloseShape;
                num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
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
                double offsetOppositeAngle = num + 180.0 - 45.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    offsetOppositeAngle = num + 180.0 + 45.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, offsetOppositeAngle, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                return;
            }
            if (!leadPoint.IsModified)
            {
                leadOutLength = offset + MExtraOffsetDistance;
            }
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                return;
            }
            CloseShapeTool? originalSideCloseShape2 = OriginalSideCloseShape;
            num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            IDrawObject originalSideObject2 = GetOriginalSideObject(curve);
            double arcBevelOffset = -1.0;
            if (originalSideObject2 == curve)
            {
                arcBevelOffset = BevelShapeHelper.GetBevelOffset(originalSideObject2, leadPoint.Type);
            }
            if (originalSideObject2.ObjectType == CommonEnums.EShape.Curve)
            {
                if (!ArcHelper.IsCurveCenterPointInsideShape(originalSideCloseShape2, (CurveTool)originalSideObject2, arcBevelOffset))
                {
                    num = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
            }
            else if (originalSideObject2.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(originalSideCloseShape2, originalSideObject2 as ArcTool, arcBevelOffset))
            {
                num = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
            }
            double offsetAngle = num - 45.0;
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
            {
                offsetAngle = num;
            }
            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength, offsetAngle, isDegrees: true);
            leadPoint.LeadOutLength = leadOutLength;
            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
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

        public override bool Rotate(double degree, UnitPoint refPoint, bool validateCAxis)
        {
            LiPointOnShape = PointHelper.GetRotatedPoint(LiPointOnShape, refPoint, degree);
            LoPointOnShape = PointHelper.GetRotatedPoint(LoPointOnShape, refPoint, degree);
            bool result;
            if ((result = base.Rotate(degree, refPoint)) && validateCAxis)
            {
                CAxisHelper.ReCalculateCAxis(this);
            }
            return result;
        }

        protected override CloseShapeTool? GetSideCloseShape()
        {
            return OriginalSideCloseShape;
        }

        private bool TryPlaceOuterContourLead(NewLeadPointInput newLeadPointInput, CloseShapeTool closeShape, LeadPoint leadPoint, List<CAMShapeTool> camShapes, ref bool checkIntersections, Func<bool>? warnIntersectionAction, bool canUseAlternativeLeadSettings)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            CloseShapeTool? closeShapeTool = CreateContourWithShapes(closeShape, ref otherDrawObjects);
            CloseShapeTool? contourWithShapes = CreateContourWithShapes(closeShape, ref otherDrawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(otherDrawObjects);
            bool leadRejected = false;
            Configuration configuration = Configuration.GetConfiguration();
            bool flag = false;
            List<IDrawObject> list = [];
            if (!isInnerCloseShape)
            {
                if (newLeadPointInput.LeadLocationStrategy != CuttingOrderHelper.GetDefaultLeadLocation())
                {
                    list = CuttingOrderHelper.ArrangeObjectsByLeadLocation(newLeadPointInput.LeadLocationStrategy, otherDrawObjects);
                }
                else
                {
                    list = CuttingOrderHelper.GetRightBottomObjects(otherDrawObjects);
                    list = [.. list.Where(drawObject2 => !LeadHelper.HasMicroJoint(drawObject2))];
                }
            }
            if (list.Count == 0)
            {
                list = otherDrawObjects;
            }
            if (isInnerCloseShape)
            {
                for (int num = 0; num < list.Count; num++)
                {
                    IDrawObject item = list[num];
                    int thirdDrawObjectIndex = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(item);
                    bool bevelInnerCloseShapeLeadPointUsingFormulas;
                    if (!(bevelInnerCloseShapeLeadPointUsingFormulas = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPointUsingFormulas(newLeadPointInput.BevelType, otherDrawObjects, thirdDrawObjectIndex, contourWithShapes, closeShapeTool, camShapes, configuration, ref leadPoint, ref checkIntersections, ref leadRejected)))
                    {
                        if (leadRejected && num == list.Count - 1 && warnIntersectionAction != null)
                        {
                            _ = warnIntersectionAction();
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                num = -1;
                                checkIntersections = false;
                            }
                        }
                        continue;
                    }
                    return bevelInnerCloseShapeLeadPointUsingFormulas;
                }
                for (int index = 0; index < list.Count; index++)
                {
                    IDrawObject otherDrawObject = list[index];
                    int otherDrawObjectIndex = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                    bool bevelInnerCloseShapeLeadPoint;
                    if (!(bevelInnerCloseShapeLeadPoint = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPoint(newLeadPointInput.BevelType, otherDrawObjects, otherDrawObjectIndex, contourWithShapes, closeShapeTool, camShapes, configuration, ref leadPoint, ref checkIntersections, ref leadRejected, canUseAlternativeLeadSettings, UnitPoint.Empty)))
                    {
                        if (leadRejected && index == list.Count - 1 && warnIntersectionAction != null)
                        {
                            _ = warnIntersectionAction();
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                index = -1;
                                checkIntersections = false;
                            }
                        }
                        continue;
                    }
                    return bevelInnerCloseShapeLeadPoint;
                }
            }
            else
            {
                for (int objectIndex = 0; objectIndex < list.Count; objectIndex++)
                {
                    IDrawObject drawObject = list[objectIndex];
                    int drawObjectIndex = closeShapeTool.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                    bool bevelOuterCloseShapeLeadPoint;
                    if (!(bevelOuterCloseShapeLeadPoint = LeadStrategyHelper.GetBevelOuterCloseShapeLeadPoint(newLeadPointInput.BevelType, otherDrawObjects, drawObjectIndex, contourWithShapes, closeShapeTool, camShapes, ref leadPoint, ref checkIntersections, ref leadRejected, canUseAlternativeLeadSettings, flag)) && !LeadPartCheckState.AllowPiercingOverlap)
                    {
                        if (drawObject.ObjectType == CommonEnums.EShape.Curve && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop && !drawObject.ShapeParam.IsGeneratedObject())
                        {
                            if (!flag)
                            {
                                flag = true;
                                objectIndex--;
                                continue;
                            }
                            flag = false;
                        }
                        if (leadRejected && objectIndex == list.Count - 1 && warnIntersectionAction != null)
                        {
                            _ = warnIntersectionAction();
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                objectIndex = -1;
                                checkIntersections = false;
                            }
                        }
                        continue;
                    }
                    return bevelOuterCloseShapeLeadPoint;
                }
            }
            return false;
        }

        private bool TryUpdateOuterContourLead(UpdateLeadPointInput updateLeadPointInput, CloseShapeTool closeShape, LeadPoint leadPoint, List<CAMShapeTool> camShapes, ref bool isAllowedToValidate, bool canUseAlternativeLeadSettings, bool validate)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            CloseShapeTool? contourWithShapes = CreateContourWithShapes(closeShape, ref otherDrawObjects);
            CloseShapeTool? otherContourWithShapes = CreateContourWithShapes(closeShape, ref otherDrawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(otherDrawObjects);
            bool leadRejected = false;
            Configuration configuration = Configuration.GetConfiguration();
            bool secondValidate = false;
            int thirdDrawObjectIndex = 0;
            if (isInnerCloseShape)
            {
                bool flag;
                bool tryFallback = true;
                if (!updateLeadPointInput.MousePoint.IsEmpty && closeShape.CloseShapeParam.DrawingObjects.Count == 1)
                {
                    CommonEnums.EShape objectType = closeShape.CloseShapeParam.DrawingObjects[0].ObjectType;
                    if (objectType is CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse)
                    {
                        tryFallback = false;
                    }
                }
                if (tryFallback && (flag = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPointUsingFormulas(updateLeadPointInput.BevelType, otherDrawObjects, thirdDrawObjectIndex, otherContourWithShapes, contourWithShapes, camShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected)))
                {
                    return flag;
                }
                if (flag = LeadStrategyHelper.GetBevelInnerCloseShapeLeadPoint(updateLeadPointInput.BevelType, otherDrawObjects, thirdDrawObjectIndex, otherContourWithShapes, contourWithShapes, camShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, updateLeadPointInput.MousePoint))
                {
                    return flag;
                }
            }
            else
            {
                bool bevelOuterCloseShapeLeadPoint;
                bevelOuterCloseShapeLeadPoint = LeadStrategyHelper.GetBevelOuterCloseShapeLeadPoint(updateLeadPointInput.BevelType, otherDrawObjects, thirdDrawObjectIndex, otherContourWithShapes, contourWithShapes, camShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, secondValidate, onMove: validate);
                if (bevelOuterCloseShapeLeadPoint)
                {
                    return bevelOuterCloseShapeLeadPoint;
                }
            }
            return false;
        }

        private bool TryMoveOuterContourLead(UpdateLeadPointInput updateLeadPointInput, CloseShapeTool closeShape, LeadPoint leadPoint, ref bool isAllowedToValidate)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects.CloneWithSameId();
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            CloseShapeTool? contourWithShapes = CreateContourWithShapes(closeShape, ref otherDrawObjects);
            CloseShapeTool? otherContourWithShapes = CreateContourWithShapes(closeShape, ref otherDrawObjects);
            bool useAlternativeSettings = false;
            bool leadRejected = false;
            bool isBisectPoint = false;
            int thirdDrawObjectIndex = 0;
            return isInnerCloseShape
                ? LeadStrategyHelper.GetBevelInnerCloseShapeLeadPoint(updateLeadPointInput, otherDrawObjects, contourWithShapes, otherContourWithShapes, ref useAlternativeSettings, ref leadPoint, ref isAllowedToValidate)
                : LeadStrategyHelper.GetBevelOuterCloseShapeLeadPoint(updateLeadPointInput, otherDrawObjects, thirdDrawObjectIndex, contourWithShapes, otherContourWithShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isBisectPoint);
        }

        private static CloseShapeTool CreateContourWithShapes(CloseShapeTool closeShape, ref List<IDrawObject> drawObjects)
        {
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShape.Clone();
            closeShapeTool.Id = closeShape.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            return closeShapeTool;
        }

        private static CloseShapeTool GetTargetCloseShape(NewLeadPointInput? newLeadPointInput)
        {
            ArgumentNullException.ThrowIfNull(newLeadPointInput);
            return GetTargetCloseShape(newLeadPointInput.RequireTargetShape());
        }

        private static CloseShapeTool GetTargetCloseShape(IDrawObject targetShape)
        {
            return targetShape as CloseShapeTool
                ?? throw new ArgumentException("TargetShape must be a close-shape tool.", nameof(targetShape));
        }

        private static double GetLineLength(IDrawObject? drawObject)
        {
            return drawObject is not LineTool lineTool || lineTool.ShapeParam is not LineParameter lineParameter
                ? throw new InvalidOperationException("Expected a line with a line parameter.")
                : lineParameter.Length;
        }

        public override List<IDrawObject> GetLeadPointDrawingBasedOnCuttingDirection(LeadPoint currentLeadPoint)
        {
            ArgumentNullException.ThrowIfNull(currentLeadPoint);
            List<IDrawObject> list = currentLeadPoint.DrawObjects.CloneWithSameId();
            if (list != null && currentLeadPoint.LeadCuttingDirection != null && currentLeadPoint.LeadCuttingDirection.ManualCuttingDirection != currentLeadPoint.CuttingDirection)
            {
                bool isOuterShape = currentLeadPoint.CuttingDirection == CommonEnums.ERotationDirection.CW;
                if (!CAxisHelper.CalculateCAxisForLeadPointV2(currentLeadPoint, currentLeadPoint.Type, isOuterShape, hasPartialBevel: false, isPreview: false, isSilent: true))
                {
                    return [];
                }
                list = currentLeadPoint.CuttingDrawingObjects ?? throw new LeadPointFailedException();
                currentLeadPoint.CuttingDrawingObjects = null;
            }
            return list ?? throw new LeadPointFailedException();
        }

    }
}
