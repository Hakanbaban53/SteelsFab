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

        public MicroJointLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
            OperationMode = CommonEnums.EOperationMode.Cutting;
        }

        public MicroJointLeadPoint(NewLeadPointInput newLeadPointInput0, bool bool0, CloseShapeTool closeShapeTool0, bool bool1)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), bool0)
        {
            IsLiloPointOnShapeDifferent = true;
            CuttingDirection = bool0 ? CommonEnums.ERotationDirection.CCW : CommonEnums.ERotationDirection.CW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            CloseShapeTool closeShapeTool = newLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = newLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = newLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Select(drawObject => drawObject.Clone())];
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !bool0;
            bool useManualLeadInLeadOutSettings = newLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            newLeadPointInput0.IsValid = (!useManualLeadInLeadOutSettings || bool1) ? TryApplyAutomaticLead(this, nestedShapes, ref isAllowedToValidate, bool0, closeShapeTool0, newLeadPointInput0.Configuration, newLeadPointInput0.CanUseAlternativeLeadSettings, newLeadPointInput0.WarnIntersectionAction) : ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(this, closeShapeTool0, nestedShapes, ref isAllowedToValidate, !bool0);
            newLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            if (!newLeadPointInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public MicroJointLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool bool0, CloseShapeTool closeShapeTool0, bool bool1)
            : base((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).Configuration.DefaultLeadSettings, bool0)
        {
            IsLiloPointOnShapeDifferent = true;
            CuttingDirection = (!bool0) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            CloseShapeTool originalDrawObject = updateLeadPointInput0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            List<CAMShapeTool> nestedShapes = updateLeadPointInput0.NestedShapesOrEmpty;
            bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects;
            OriginalDrawObject = originalDrawObject;
            IsOuterLead = !bool0;
            SetManualCuttingDirectionSettings(updateLeadPointInput0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            LeadPoint oldLeadPoint = updateLeadPointInput0.RequireOldLeadPoint();
            if (oldLeadPoint.IsModified)
            {
                CopyValuesFromLeadPoint(oldLeadPoint);
            }
            bool useManualLeadInLeadOutSettings = updateLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            updateLeadPointInput0.IsValid = (!useManualLeadInLeadOutSettings || bool1) ? TryApplyUpdatedLead(this, oldLeadPoint, nestedShapes, ref isAllowedToValidate, bool0, closeShapeTool0, updateLeadPointInput0.Configuration, oldLeadPoint.IsModified, updateLeadPointInput0.WarnIntersectionAction) : ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(this, closeShapeTool0, nestedShapes, ref isAllowedToValidate, !bool0);
            updateLeadPointInput0.IsAllowedToValidate = isAllowedToValidate;
            CuttingDrawingObjects = null;
            if (!updateLeadPointInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public static bool GetMicroJointLeadForCutEdgeNotCutEdge(LeadPoint leadPoint, List<CAMShapeTool> camShapes, ref bool allowValidation, bool bool1, CloseShapeTool? closeShape, Configuration configuration0, bool canUseAlternativeLeadSettings, Func<bool>? func0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(configuration0);
            return TryApplyLeadOnSide(leadPoint, camShapes, ref allowValidation, bool1, closeShape, configuration0, canUseAlternativeLeadSettings, func0);
        }

        internal static bool TryApplyLead(bool bool_0, bool bool_1, NewLeadPointInput newLeadPointInput, LeadPoint leadPoint, CloseShapeTool? closeShape)
        {
            bool isAllowedToValidate = newLeadPointInput.IsAllowedToValidate;
            if (newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings && !bool_1)
            {
                return ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(leadPoint, closeShape, newLeadPointInput.NestedShapesOrEmpty, ref isAllowedToValidate, !bool_0);
            }
            newLeadPointInput.CanUseAlternativeLeadSettings = false;
            return TryApplyAutomaticLead(leadPoint, newLeadPointInput.NestedShapesOrEmpty, ref isAllowedToValidate, bool_0, closeShape, newLeadPointInput.Configuration, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.WarnIntersectionAction);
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

        private static bool TryApplyAutomaticLead(LeadPoint leadPoint, List<CAMShapeTool> camShapes, ref bool isAllowedToValidate, bool bool_1, CloseShapeTool? closeShapeTool_0, Configuration configuration, bool canUseAlternativeLeadSettings, Func<bool>? warnIntersectionAction)
        {
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            _ = leadPoint.DrawObjects.Any(drawObject2 => drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list = [.. drawingObjects];
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(list);
            list = [.. list.Where(idrawObject_2 => !LeadHelper.HasMicroJoint(idrawObject_2))];
            IDrawObject idrawObject_ = list.First();
            IDrawObject drawObject = list.Last();
            UnitPoint unitPoint_ = GetStartPoint(idrawObject_);
            UnitPoint endPoint = GetEndPoint(drawObject);
            bool flag;
            if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShapeTool_0, leadPoint, unitPoint_, endPoint, bool_1, configuration, canUseAlternativeLeadSettings)) && warnIntersectionAction != null)
            {
                _ = warnIntersectionAction();
                if (LeadPartCheckState.bool_3)
                {
                    flag = true;
                }
            }
            if (flag && configuration.UseManualLeadInLeadOutSettings && !bool_1)
            {
                bool flag2 = !IsSideAndBevelTransitionApplicable(idrawObject_);
                bool flag3 = !IsSideAndBevelTransitionApplicable(drawObject);
                bool bool_3 = false;
                if (flag2)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, idrawObject_, closeShapeTool_0, configuration, camShapes, bool0: true, isAllowedToValidate, ref bool_3, canUseAlternativeLeadSettings);
                }
                if (flag3)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, drawObject, closeShapeTool_0, configuration, camShapes, bool0: false, isAllowedToValidate, ref bool_3, canUseAlternativeLeadSettings);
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
                    if (!LeadPartCheckState.bool_3)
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

        private static bool TryApplyUpdatedLead(LeadPoint firstLeadPoint, LeadPoint secondLeadPoint, List<CAMShapeTool> camShapes, ref bool isAllowedToValidate, bool bool_1, CloseShapeTool closeShape, Configuration configuration, bool isModified, Func<bool>? warnIntersectionAction)
        {
            List<IDrawObject> drawObjects = firstLeadPoint.DrawObjects.CloneWithSameId();
            if (firstLeadPoint.LeadCuttingDirection.ManualCuttingDirection != firstLeadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            List<IDrawObject> cuttingObjects = firstLeadPoint.CuttingDrawingObjects ??= [];
            cuttingObjects.Clear();
            cuttingObjects.AddRange(drawObjects);
            drawObjects = [.. drawObjects.Where(idrawObject_2 => !LeadHelper.HasMicroJoint(idrawObject_2))];
            IDrawObject idrawObject_ = drawObjects.First();
            IDrawObject drawObject = drawObjects.Last();
            UnitPoint unitPoint_ = GetStartPoint(idrawObject_);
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
            if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShape, firstLeadPoint, unitPoint_, endPoint, bool_1, configuration, isModified)) && warnIntersectionAction != null)
            {
                _ = warnIntersectionAction();
                if (LeadPartCheckState.bool_3)
                {
                    flag = true;
                }
            }
            if (flag && configuration.UseManualLeadInLeadOutSettings && !bool_1)
            {
                bool flag2 = !IsSideAndBevelTransitionApplicable(idrawObject_);
                bool flag3 = !IsSideAndBevelTransitionApplicable(drawObject);
                bool bool_3 = false;
                if (flag2)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(firstLeadPoint, idrawObject_, closeShape, configuration, camShapes, bool0: true, isAllowedToValidate, ref bool_3, isModified);
                }
                if (flag3)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(firstLeadPoint, drawObject, closeShape, configuration, camShapes, bool0: false, isAllowedToValidate, ref bool_3, isModified);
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
                    if (!LeadPartCheckState.bool_3)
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

        private static bool TryApplyLeadOnSide(LeadPoint leadPoint, List<CAMShapeTool> camShapes, ref bool allowValidation, bool bool_1, CloseShapeTool? closeShapeTool_0, Configuration configuration, bool canUseAlternativeLeadSettings, Func<bool>? func_0)
        {
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            _ = leadPoint.DrawObjects.Any(drawObject2 => drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            leadPoint.IsOuterLead = !bool_1;
            List<IDrawObject> list = [.. drawingObjects];
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(list);
            list = [.. list.Where(idrawObject_2 => !LeadHelper.HasMicroJoint(idrawObject_2))];
            IDrawObject idrawObject_ = list.First();
            IDrawObject drawObject = list.Last();
            UnitPoint unitPoint_ = GetStartPoint(idrawObject_);
            UnitPoint endPoint = GetEndPoint(drawObject);
            bool flag;
            if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShapeTool_0, leadPoint, unitPoint_, endPoint, bool_1, configuration, canUseAlternativeLeadSettings)) && func_0 != null)
            {
                _ = func_0();
                if (LeadPartCheckState.bool_3)
                {
                    flag = true;
                }
            }
            if (!flag)
            {
                LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
            }
            flag = true;
            if (configuration.UseManualLeadInLeadOutSettings && !bool_1)
            {
                bool flag2 = !IsSideAndBevelTransitionApplicable(idrawObject_);
                bool flag3 = !IsSideAndBevelTransitionApplicable(drawObject);
                bool bool_3 = false;
                if (flag2)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, idrawObject_, closeShapeTool_0, configuration, camShapes, bool0: true, allowValidation, ref bool_3, canUseAlternativeLeadSettings);
                }
                if (flag3)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, drawObject, closeShapeTool_0, configuration, camShapes, bool0: false, allowValidation, ref bool_3, canUseAlternativeLeadSettings);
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
                    if (!LeadPartCheckState.bool_3)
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

        public static bool GenerateMicroJointLeadForCutEdgeNotCutEdgeV2(LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> camShapes, ref bool isAllowedToValidate, bool bool1, CloseShapeTool? closeShape, Configuration configuration0, bool canUseAlternativeLeadSettings, Func<bool>? func0)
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
            leadPoint.IsOuterLead = !bool1;
            List<IDrawObject> list = [.. drawingObjects];
            list = [.. list.Where(idrawObject_2 => !LeadHelper.HasMicroJoint(idrawObject_2))];
            IDrawObject idrawObject_ = list.First();
            IDrawObject drawObject = list.Last();
            UnitPoint unitPoint_ = GetStartPoint(idrawObject_);
            UnitPoint endPoint = GetEndPoint(drawObject);
            bool flag;
            if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShape, leadPoint, unitPoint_, endPoint, bool1, configuration0, canUseAlternativeLeadSettings)) && func0 != null)
            {
                _ = func0();
                if (LeadPartCheckState.bool_3)
                {
                    flag = true;
                }
            }
            if (!flag)
            {
                LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
            }
            flag = true;
            ArgumentNullException.ThrowIfNull(configuration0);
            if (configuration0.UseManualLeadInLeadOutSettings && !bool1)
            {
                bool flag2 = !IsSideAndBevelTransitionApplicable(idrawObject_);
                bool flag3 = !IsSideAndBevelTransitionApplicable(drawObject);
                bool bool_3 = false;
                if (flag2)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, idrawObject_, closeShape, configuration0, camShapes, bool0: true, isAllowedToValidate, ref bool_3, canUseAlternativeLeadSettings);
                }
                if (flag3)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint, drawObject, closeShape, configuration0, camShapes, bool0: false, isAllowedToValidate, ref bool_3, canUseAlternativeLeadSettings);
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
                    if (!LeadPartCheckState.bool_3)
                    {
                        throw new NotImplementedException();
                    }
                    isAllowedToValidate = false;
                }
                UpdatePiercingHole(leadPoint, configuration0);
                return true;
            }
            return false;
        }

        public static bool GetLeadInOut(IDrawObject firstDrawObject, IDrawObject secondDrawObject, CloseShapeTool? closeShape, LeadPoint leadPoint, UnitPoint liPointOnShape, UnitPoint loPointOnShape, bool bool0, Configuration configuration0, bool canUseAlternativeLeadSettings)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            leadPoint.LiPointOnShape = liPointOnShape;
            leadPoint.IsOuterLead = !bool0;
            if (firstDrawObject is not LineTool and not CurveTool)
            {
                throw new NotImplementedException();
            }
            PlaceLeadIn(firstDrawObject, leadPoint, bool0, configuration0, canUseAlternativeLeadSettings);
            leadPoint.LoPointOnShape = loPointOnShape;
            if (secondDrawObject is not LineTool and not CurveTool)
            {
                throw new NotImplementedException();
            }
            PlaceLeadOut(secondDrawObject, leadPoint, bool0, configuration0, canUseAlternativeLeadSettings);
            return LeadValidationHelper.IsValidLeadInOutPoints(closeShape, ref leadPoint, bool0);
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
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.Smethod1(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }

        private static void PlaceLeadIn(IDrawObject drawObject, LeadPoint leadPoint, bool bool_0, Configuration configuration, bool canUseAlternativeLeadSettings)
        {
            double num = leadPoint.LeadInLength;
            double num2 = LeadFormulas.Smethod1(configuration, leadPoint.IsOuterLead);
            leadPoint.IsLeadInAsArcSelected = false;
            switch (drawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParam = curve.CurveParam;
                        if (!canUseAlternativeLeadSettings && configuration != null)
                        {
                            if (bool_0)
                            {
                                double num5 = 3.0 * num2;
                                num = num5 * 2.0 * 3.14 / 5.0;
                                double num6 = curveParam.Radius * 2.0;
                                if (!canUseAlternativeLeadSettings && num6.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    _ = num6 / 4.0;
                                    num = 0.79 * num6;
                                }
                            }
                            else
                            {
                                double num7 = 3.0 * num2;
                                num = num7 * 2.0 * 3.14 / 5.0;
                            }
                            leadPoint.LeadInLength = num;
                        }
                        if (num == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                            break;
                        }
                        double num8 = BevelShapeHelper.Smethod11(drawObject);
                        num += num8;
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, bool0: true);
                        double shapeAngle = lineSegmentFragmentFromCurve.LineParam.Angle;
                        double double_2 = shapeAngle + 90.0;
                        if ((leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW && !bool_0) || (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW && bool_0))
                        {
                            double_2 = shapeAngle - 90.0;
                        }
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num, double_2, bool0: true);
                        leadPoint.LeadInLength = num;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        if (!canUseAlternativeLeadSettings && configuration != null)
                        {
                            if (bool_0)
                            {
                                double num3 = 3.0 * num2;
                                num = num3 * 2.0 * 3.14 / 5.0;
                            }
                            else
                            {
                                num = 2.0 * num2;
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
                        double num4 = BevelShapeHelper.Smethod11(drawObject);
                        num += num4;
                        double double_ = shapeAngle + 90.0;
                        if ((leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW && !bool_0) || (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW && bool_0))
                        {
                            double_ = shapeAngle - 90.0;
                        }
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, num, double_, bool0: true);
                        leadPoint.LeadInLength = num;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                        break;
                    }
                default:
                    break;
            }
        }

        private static void PlaceLeadOut(IDrawObject drawObject, LeadPoint leadPoint, bool bool_0, Configuration configuration, bool canUseAlternativeLeadSettings)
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
                        if (!canUseAlternativeLeadSettings && configuration != null && bool_0 && num > 0.0)
                        {
                            CurveParameter curveParam = curve.CurveParam;
                            double num2 = curveParam.Radius * 2.0;
                            if (!canUseAlternativeLeadSettings && num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                num = 0.79 * num2;
                            }
                            leadPoint.LeadOutLength = num;
                        }
                        if (num == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                            break;
                        }
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, bool0: false);
                        double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
                        double double_2 = angle + 180.0 - 90.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, num, double_2, bool0: true);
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
                        double double_ = shapeAngle + 180.0 - 90.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, num, double_, bool0: true);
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
