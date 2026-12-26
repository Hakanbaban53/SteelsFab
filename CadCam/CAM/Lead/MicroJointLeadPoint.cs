using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class MicroJointLeadPoint : LeadPoint
    {
        public MicroJointLeadPoint()
        {
        }

        public MicroJointLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
            OperationMode = CommonEnums.EOperationMode.Cutting;
        }

        public MicroJointLeadPoint(NewLeadPointInput newLeadPointInput, bool isInner, CloseShapeTool otherCloseShapeTool, bool forceApply)
            : base((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), isInner)
        {
            IsLiloPointOnShapeDifferent = true;
            CuttingDirection = isInner ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Select(drawObject => drawObject.Clone())];
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !isInner;
            bool useManualLeadInLeadOutSettings = newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings;
            newLeadPointInput.IsValid = (!useManualLeadInLeadOutSettings || forceApply) ? TryApplyAutomaticLead(this, nestedShapes, ref isAllowedToValidate, isInner, otherCloseShapeTool, newLeadPointInput.Configuration, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.WarnIntersectionAction) : ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(this, otherCloseShapeTool, nestedShapes, ref isAllowedToValidate, !isInner);
            newLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public MicroJointLeadPoint(UpdateLeadPointInput updateLeadPointInput, bool isInner, CloseShapeTool closeShapeTool, bool forceApply)
            : base((updateLeadPointInput ?? throw new ArgumentNullException(nameof(updateLeadPointInput))).Configuration.DefaultLeadSettings, isInner)
        {
            IsLiloPointOnShapeDifferent = true;
            CuttingDirection = (!isInner) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            CloseShapeTool originalDrawObject = updateLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = updateLeadPointInput.RequireOldLeadPoint().DrawObjects;
            OriginalDrawObject = originalDrawObject;
            IsOuterLead = !isInner;
            SetManualCuttingDirectionSettings(updateLeadPointInput);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            LeadPoint oldLeadPoint = updateLeadPointInput.RequireOldLeadPoint();
            if (oldLeadPoint.IsModified)
            {
                CopyValuesFromLeadPoint(oldLeadPoint);
            }
            bool useManualLeadInLeadOutSettings = updateLeadPointInput.Configuration.UseManualLeadInLeadOutSettings;
            updateLeadPointInput.IsValid = (!useManualLeadInLeadOutSettings || forceApply) ? TryApplyUpdatedLead(this, oldLeadPoint, nestedShapes, ref isAllowedToValidate, isInner, closeShapeTool, updateLeadPointInput.Configuration, oldLeadPoint.IsModified, updateLeadPointInput.WarnIntersectionAction) : ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(this, closeShapeTool, nestedShapes, ref isAllowedToValidate, !isInner);
            updateLeadPointInput.IsAllowedToValidate = isAllowedToValidate;
            CuttingDrawingObjects = null;
            if (!updateLeadPointInput.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public static bool GetMicroJointLeadForCutEdgeNotCutEdge(LeadPoint leadPoint, List<CAMShapeTool> camShapes, ref bool allowValidation, bool isInner, CloseShapeTool? closeShape, Configuration configuration, bool canUseAlternativeLeadSettings, Func<bool>? func)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(configuration);
            return TryApplyLeadOnSide(leadPoint, camShapes, ref allowValidation, isInner, closeShape, configuration, canUseAlternativeLeadSettings, func);
        }

        internal static bool TryApplyLead(bool isAutomatic, bool skipManual, NewLeadPointInput newLeadPointInput, LeadPoint leadPoint, CloseShapeTool? closeShape)
        {
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            if (newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings && !skipManual)
            {
                return ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(leadPoint, closeShape, newLeadPointInput.NestedShapesOrEmpty, ref isAllowedToValidate, !isAutomatic);
            }
            newLeadPointInput.CanUseAlternativeLeadSettings = false;
            return TryApplyAutomaticLead(leadPoint, newLeadPointInput.NestedShapesOrEmpty, ref isAllowedToValidate, isAutomatic, closeShape, newLeadPointInput.Configuration, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.WarnIntersectionAction);
        }

        protected override LeadPoint CloneMember()
        {
            MicroJointLeadPoint microJointLeadPoint = new(this)
            {
                CuttingDirection = CuttingDirection
            };
            return microJointLeadPoint;
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            return base.Move(offset);
        }

        public override bool Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            LiPointOnShape = GetMirroredPoint(LiPointOnShape, axisForFlip, flipType);
            LoPointOnShape = GetMirroredPoint(LoPointOnShape, axisForFlip, flipType);
            (LoPointOnShape, LiPointOnShape) = (LiPointOnShape, LoPointOnShape);
            return base.Mirror(axisForFlip, flipType);
        }

        private static bool TryApplyAutomaticLead(LeadPoint leadPoint, List<CAMShapeTool> camShapes, ref bool isAllowedToValidate, bool keepResult, CloseShapeTool? closeShape, Configuration configuration, bool canUseAlternativeLeadSettings, Func<bool>? warnIntersectionAction)
        {
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            _ = leadPoint.DrawObjects.Any(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list = [.. drawingObjects];
            CloseShapeTool otherCloseShape = (CloseShapeTool)closeShapeTool.Clone();
            otherCloseShape.Id = id;
            otherCloseShape.CloseShapeParam.DrawingObjects.Clear();
            otherCloseShape.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(list);
            list = [.. list.Where(secondDrawObject => !LeadHelper.HasMicroJoint(secondDrawObject))];
            IDrawObject thirdDrawObject = list.First();
            IDrawObject drawObject = list.Last();
            UnitPoint startPoint = GetStartPoint(thirdDrawObject);
            UnitPoint endPoint = GetEndPoint(drawObject);
            bool flag;
            if (!(flag = GetLeadInOut(thirdDrawObject, drawObject, closeShape, leadPoint, startPoint, endPoint, keepResult, configuration, canUseAlternativeLeadSettings)) && warnIntersectionAction != null)
            {
                _ = warnIntersectionAction();
                if (LeadPartCheckState.AllowPiercingOverlap)
                {
                    flag = true;
                }
            }
            if (flag && configuration.UseManualLeadInLeadOutSettings && !keepResult)
            {
                bool skipFirstTransition = !IsSideAndBevelTransitionApplicable(thirdDrawObject);
                bool skipSecondTransition = !IsSideAndBevelTransitionApplicable(drawObject);
                bool updated = false;
                if (skipFirstTransition)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, thirdDrawObject, closeShape, configuration, camShapes, isLeadOut: true, isAllowedToValidate, ref updated, canUseAlternativeLeadSettings);
                }
                if (skipSecondTransition)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, drawObject, closeShape, configuration, camShapes, isLeadOut: false, isAllowedToValidate, ref updated, canUseAlternativeLeadSettings);
                }
            }
            if (flag)
            {
                if (!LeadStrategyHelper.TryApplyLeadBevels(leadPoint))
                {
                    return false;
                }
                if (isAllowedToValidate && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes) && warnIntersectionAction != null)
                {
                    _ = warnIntersectionAction();
                    if (!LeadPartCheckState.AllowPiercingOverlap)
                    {
                        return false;
                    }
                    flag = true;
                    isAllowedToValidate = false;
                }
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            return false;
        }

        private static bool TryApplyUpdatedLead(LeadPoint firstLeadPoint, LeadPoint secondLeadPoint, List<CAMShapeTool> camShapes, ref bool isAllowedToValidate, bool keepResult, CloseShapeTool closeShape, Configuration configuration, bool isModified, Func<bool>? warnIntersectionAction)
        {
            List<IDrawObject> drawObjects = firstLeadPoint.DrawObjects.CloneWithSameId();
            if (firstLeadPoint.LeadCuttingDirection.ManualCuttingDirection != firstLeadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            List<IDrawObject> cuttingObjects = firstLeadPoint.CuttingDrawingObjects ??= [];
            cuttingObjects.Clear();
            cuttingObjects.AddRange(drawObjects);
            drawObjects = [.. drawObjects.Where(otherDrawObject => !LeadHelper.HasMicroJoint(otherDrawObject))];
            IDrawObject secondDrawObject = drawObjects.First();
            IDrawObject drawObject = drawObjects.Last();
            UnitPoint startPoint = GetStartPoint(secondDrawObject);
            UnitPoint endPoint = GetEndPoint(drawObject);
            if (isModified)
            {
                if (secondLeadPoint.LeadInObject?.ShapeParam is LineParameter oldLineParameter)
                {
                    firstLeadPoint.LeadInLength = oldLineParameter.Length;
                }
                if (secondLeadPoint.LeadInObject?.ShapeParam is ArcParameter oldArcParameter)
                {
                    firstLeadPoint.LeadInRadius = oldArcParameter.Radius;
                }
            }
            bool flag;
            if (!(flag = GetLeadInOut(secondDrawObject, drawObject, closeShape, firstLeadPoint, startPoint, endPoint, keepResult, configuration, isModified)) && warnIntersectionAction != null)
            {
                _ = warnIntersectionAction();
                if (LeadPartCheckState.AllowPiercingOverlap)
                {
                    flag = true;
                }
            }
            if (flag && configuration.UseManualLeadInLeadOutSettings && !keepResult)
            {
                bool skipFirstTransition = !IsSideAndBevelTransitionApplicable(secondDrawObject);
                bool skipSecondTransition = !IsSideAndBevelTransitionApplicable(drawObject);
                bool updated = false;
                if (skipFirstTransition)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(firstLeadPoint, secondDrawObject, closeShape, configuration, camShapes, isLeadOut: true, isAllowedToValidate, ref updated, isModified);
                }
                if (skipSecondTransition)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(firstLeadPoint, drawObject, closeShape, configuration, camShapes, isLeadOut: false, isAllowedToValidate, ref updated, isModified);
                }
            }
            if (flag)
            {
                if (!LeadStrategyHelper.TryApplyLeadBevels(firstLeadPoint))
                {
                    return false;
                }
                if (isAllowedToValidate && LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(firstLeadPoint, camShapes) && warnIntersectionAction != null)
                {
                    _ = warnIntersectionAction();
                    if (!LeadPartCheckState.AllowPiercingOverlap)
                    {
                        return false;
                    }
                    flag = true;
                    isAllowedToValidate = false;
                }
                UpdatePiercingHole(firstLeadPoint, configuration);
                return true;
            }
            return false;
        }

        private static bool TryApplyLeadOnSide(LeadPoint leadPoint, List<CAMShapeTool> camShapes, ref bool allowValidation, bool isInner, CloseShapeTool? closeShape, Configuration configuration, bool canUseAlternativeLeadSettings, Func<bool>? callback)
        {
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            _ = leadPoint.DrawObjects.Any(otherDrawObject => otherDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            leadPoint.IsOuterLead = !isInner;
            List<IDrawObject> list = [.. drawingObjects];
            CloseShapeTool otherCloseShape = (CloseShapeTool)closeShapeTool.Clone();
            otherCloseShape.Id = id;
            otherCloseShape.CloseShapeParam.DrawingObjects.Clear();
            otherCloseShape.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(list);
            list = [.. list.Where(secondDrawObject => !LeadHelper.HasMicroJoint(secondDrawObject))];
            IDrawObject thirdDrawObject = list.First();
            IDrawObject drawObject = list.Last();
            UnitPoint startPoint = GetStartPoint(thirdDrawObject);
            UnitPoint endPoint = GetEndPoint(drawObject);
            bool flag;
            if (!(flag = GetLeadInOut(thirdDrawObject, drawObject, closeShape, leadPoint, startPoint, endPoint, isInner, configuration, canUseAlternativeLeadSettings)) && callback != null)
            {
                _ = callback();
                if (LeadPartCheckState.AllowPiercingOverlap)
                {
                    flag = true;
                }
            }
            if (!flag)
            {
                LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
            }
            flag = true;
            if (configuration.UseManualLeadInLeadOutSettings && !isInner)
            {
                bool skipFirstTransition = !IsSideAndBevelTransitionApplicable(thirdDrawObject);
                bool skipSecondTransition = !IsSideAndBevelTransitionApplicable(drawObject);
                bool updated = false;
                if (skipFirstTransition)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, thirdDrawObject, closeShape, configuration, camShapes, isLeadOut: true, allowValidation, ref updated, canUseAlternativeLeadSettings);
                }
                if (skipSecondTransition)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, drawObject, closeShape, configuration, camShapes, isLeadOut: false, allowValidation, ref updated, canUseAlternativeLeadSettings);
                }
            }
            if (flag)
            {
                if (!LeadStrategyHelper.TryApplyLeadBevels(leadPoint))
                {
                    return false;
                }
                if (allowValidation && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                {
                    _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    if (!LeadPartCheckState.AllowPiercingOverlap)
                    {
                        throw new NotImplementedException();
                    }
                    allowValidation = false;
                }
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            return false;
        }

        public static bool GenerateMicroJointLeadForCutEdgeNotCutEdgeV2(LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> camShapes, ref bool isAllowedToValidate, bool isInner, CloseShapeTool? closeShape, Configuration configuration, bool canUseAlternativeLeadSettings, Func<bool>? func)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            if (leadPoint.CuttingDrawingObjects is not { Count: > 0 } cuttingObjects)
            {
                return false;
            }
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(cuttingObjects)
                ?? throw new InvalidOperationException("Cutting objects must not be empty.");
            _ = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            leadPoint.IsOuterLead = !isInner;
            List<IDrawObject> list = [.. drawingObjects];
            list = [.. list.Where(otherDrawObject => !LeadHelper.HasMicroJoint(otherDrawObject))];
            IDrawObject secondDrawObject = list.First();
            IDrawObject drawObject = list.Last();
            UnitPoint startPoint = GetStartPoint(secondDrawObject);
            UnitPoint endPoint = GetEndPoint(drawObject);
            bool flag;
            if (!(flag = GetLeadInOut(secondDrawObject, drawObject, closeShape, leadPoint, startPoint, endPoint, isInner, configuration, canUseAlternativeLeadSettings)) && func != null)
            {
                _ = func();
                if (LeadPartCheckState.AllowPiercingOverlap)
                {
                    flag = true;
                }
            }
            if (!flag)
            {
                LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
            }
            flag = true;
            ArgumentNullException.ThrowIfNull(configuration);
            if (configuration.UseManualLeadInLeadOutSettings && !isInner)
            {
                bool skipFirstTransition = !IsSideAndBevelTransitionApplicable(secondDrawObject);
                bool skipSecondTransition = !IsSideAndBevelTransitionApplicable(drawObject);
                bool updated = false;
                if (skipFirstTransition)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, secondDrawObject, closeShape, configuration, camShapes, isLeadOut: true, isAllowedToValidate, ref updated, canUseAlternativeLeadSettings);
                }
                if (skipSecondTransition)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, drawObject, closeShape, configuration, camShapes, isLeadOut: false, isAllowedToValidate, ref updated, canUseAlternativeLeadSettings);
                }
            }
            if (flag)
            {
                if (!LeadStrategyHelper.TryApplyLeadBevels(leadPoint))
                {
                    return false;
                }
                if (isAllowedToValidate && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                {
                    _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    if (!LeadPartCheckState.AllowPiercingOverlap)
                    {
                        throw new NotImplementedException();
                    }
                    isAllowedToValidate = false;
                }
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            return false;
        }

        public static bool GetLeadInOut(IDrawObject firstDrawObject, IDrawObject secondDrawObject, CloseShapeTool? closeShape, LeadPoint leadPoint, UnitPoint liPointOnShape, UnitPoint loPointOnShape, bool isInner, Configuration configuration, bool canUseAlternativeLeadSettings)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            leadPoint.LiPointOnShape = liPointOnShape;
            leadPoint.IsOuterLead = !isInner;
            if (firstDrawObject is not LineTool and not CurveTool)
            {
                throw new NotImplementedException();
            }
            PlaceLeadIn(firstDrawObject, leadPoint, isInner, configuration, canUseAlternativeLeadSettings);
            leadPoint.LoPointOnShape = loPointOnShape;
            if (secondDrawObject is not LineTool and not CurveTool)
            {
                throw new NotImplementedException();
            }
            PlaceLeadOut(secondDrawObject, leadPoint, isInner, configuration, canUseAlternativeLeadSettings);
            return LeadValidationHelper.IsValidLeadInOutPoints(closeShape, ref leadPoint, isInner);
        }

        private static UnitPoint GetStartPoint(IDrawObject drawObject)
        {
            return drawObject is LineTool lineTool
                ? lineTool.LineParam.StartPoint
                : drawObject is CurveTool curveTool
                ? curveTool.CurveParam.StartPoint
                : drawObject is ArcTool arcTool
                ? arcTool.ArcParam.StartPoint
                : drawObject is CircleTool circleTool ? circleTool.CircleParam.CenterPoint : UnitPoint.Null;
        }

        private static UnitPoint GetEndPoint(IDrawObject drawObject)
        {
            return drawObject is LineTool lineTool
                ? lineTool.LineParam.EndPoint
                : drawObject is CurveTool curveTool
                ? curveTool.CurveParam.EndPoint
                : drawObject is ArcTool arcTool
                ? arcTool.ArcParam.EndPoint
                : drawObject is CircleTool circleTool ? circleTool.CircleParam.CenterPoint : UnitPoint.Null;
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint, Configuration configuration)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                configuration ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }

        private static void PlaceLeadIn(IDrawObject drawObject, LeadPoint leadPoint, bool isInner, Configuration configuration, bool canUseAlternativeLeadSettings)
        {
            double num = leadPoint.LeadInLength;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            leadPoint.IsLeadInAsArcSelected = false;
            switch (drawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParam = curve.CurveParam;
                        if (!canUseAlternativeLeadSettings && configuration != null)
                        {
                            if (isInner)
                            {
                                double lineLength = 3.0 * cuttingOffset;
                                num = lineLength * 2.0 * 3.14 / 5.0;
                                double diameter = curveParam.Radius * 2.0;
                                if (!canUseAlternativeLeadSettings && diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    _ = diameter / 4.0;
                                    num = 0.79 * diameter;
                                }
                            }
                            else
                            {
                                double curveLength = 3.0 * cuttingOffset;
                                num = curveLength * 2.0 * 3.14 / 5.0;
                            }
                            leadPoint.LeadInLength = num;
                        }
                        if (num == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                            break;
                        }
                        double transitionBevelOffset = BevelShapeHelper.GetTransitionBevelOffset(drawObject);
                        num += transitionBevelOffset;
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: true);
                        double shapeAngle = lineSegmentFragmentFromCurve.LineParam.Angle;
                        double normalAngle = shapeAngle + 90.0;
                        if ((leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW && !isInner) || (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW && isInner))
                        {
                            normalAngle = shapeAngle - 90.0;
                        }
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num, normalAngle, isDegrees: true);
                        leadPoint.LeadInLength = num;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        if (!canUseAlternativeLeadSettings && configuration != null)
                        {
                            if (isInner)
                            {
                                double arcLength = 3.0 * cuttingOffset;
                                num = arcLength * 2.0 * 3.14 / 5.0;
                            }
                            else
                            {
                                num = 2.0 * cuttingOffset;
                            }
                            leadPoint.LeadInLength = num;
                        }
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        if (num == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                            break;
                        }
                        double bevelOffset = BevelShapeHelper.GetTransitionBevelOffset(drawObject);
                        num += bevelOffset;
                        double bevelNormalAngle = shapeAngle + 90.0;
                        if ((leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW && !isInner) || (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW && isInner))
                        {
                            bevelNormalAngle = shapeAngle - 90.0;
                        }
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num, bevelNormalAngle, isDegrees: true);
                        leadPoint.LeadInLength = num;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                        break;
                    }
                default:
                    break;
            }
        }

        private static void PlaceLeadOut(IDrawObject drawObject, LeadPoint leadPoint, bool isInner, Configuration configuration, bool canUseAlternativeLeadSettings)
        {
            double num = leadPoint.LeadOutLength;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (!canUseAlternativeLeadSettings && configuration != null)
            {
                num = 0.0;
            }
            leadPoint.LeadOutLength = num;
            switch (drawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (!canUseAlternativeLeadSettings && configuration != null && isInner && num > 0.0)
                        {
                            CurveParameter curveParam = curve.CurveParam;
                            double diameter = curveParam.Radius * 2.0;
                            if (!canUseAlternativeLeadSettings && diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                num = 0.79 * diameter;
                            }
                            leadPoint.LeadOutLength = num;
                        }
                        if (num == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                            break;
                        }
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, atStart: false);
                        double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
                        double normalAngle = angle + 180.0 - 90.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, num, normalAngle, isDegrees: true);
                        leadPoint.LeadOutLength = num;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        if (num == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                            break;
                        }
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        double lineNormalAngle = shapeAngle + 180.0 - 90.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, num, lineNormalAngle, isDegrees: true);
                        leadPoint.LeadOutLength = num;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                        break;
                    }
                default:
                    break;
            }
        }

    }
}
