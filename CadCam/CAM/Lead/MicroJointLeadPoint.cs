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
            bool bool_2 = newLeadPointInput0.IsAllowedToValidate;
            CamShape = targetCamShape;
            DrawObjects = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Select(idrawObject_0 => idrawObject_0.Clone())];
            OriginalDrawObject = closeShapeTool;
            IsOuterLead = !bool0;
            bool useManualLeadInLeadOutSettings = newLeadPointInput0.Configuration.UseManualLeadInLeadOutSettings;
            newLeadPointInput0.IsValid = (!useManualLeadInLeadOutSettings || bool1) ? TryApplyAutomaticLead(this, nestedShapes, ref bool_2, bool0, closeShapeTool0, newLeadPointInput0.Configuration, newLeadPointInput0.CanUseAlternativeLeadSettings, newLeadPointInput0.WarnIntersectionAction) : ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(this, closeShapeTool0, nestedShapes, ref bool_2, !bool0);
            newLeadPointInput0.IsAllowedToValidate = bool_2;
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
            bool bool_2 = updateLeadPointInput0.IsAllowedToValidate;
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
            updateLeadPointInput0.IsValid = (!useManualLeadInLeadOutSettings || bool1) ? TryApplyUpdatedLead(this, oldLeadPoint, nestedShapes, ref bool_2, bool0, closeShapeTool0, updateLeadPointInput0.Configuration, oldLeadPoint.IsModified, updateLeadPointInput0.WarnIntersectionAction) : ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(this, closeShapeTool0, nestedShapes, ref bool_2, !bool0);
            updateLeadPointInput0.IsAllowedToValidate = bool_2;
            CuttingDrawingObjects = null;
            if (!updateLeadPointInput0.IsValid.Value)
            {
                throw new LeadPointFailedException();
            }
        }

        public static bool GetMicroJointLeadForCutEdgeNotCutEdge(LeadPoint leadPoint0, List<CAMShapeTool> list0, ref bool bool0, bool bool1, CloseShapeTool? closeShapeTool0, Configuration configuration0, bool bool2, Func<bool>? func0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            ArgumentNullException.ThrowIfNull(configuration0);
            return TryApplyLeadOnSide(leadPoint0, list0, ref bool0, bool1, closeShapeTool0, configuration0, bool2, func0);
        }

        internal static bool TryApplyLead(bool bool_0, bool bool_1, NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, CloseShapeTool? closeShapeTool_0)
        {
            bool bool_2 = newLeadPointInput_0.IsAllowedToValidate;
            if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings && !bool_1)
            {
                return ManualLeadStrategyHelper.GetMicroJointCloseShapeLeadPoint(leadPoint_0, closeShapeTool_0, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_2, !bool_0);
            }
            newLeadPointInput_0.CanUseAlternativeLeadSettings = false;
            return TryApplyAutomaticLead(leadPoint_0, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_2, bool_0, closeShapeTool_0, newLeadPointInput_0.Configuration, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction);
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

        private static bool TryApplyAutomaticLead(LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, bool bool_1, CloseShapeTool? closeShapeTool_0, Configuration configuration_0, bool bool_2, Func<bool>? func_0)
        {
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            _ = leadPoint_0.DrawObjects.Any(drawObject2 => drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list = [.. drawingObjects];
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list);
            list = [.. list.Where(idrawObject_2 => !LeadHelper.HasMicroJoint(idrawObject_2))];
            IDrawObject idrawObject_ = list.First();
            IDrawObject drawObject = list.Last();
            UnitPoint unitPoint_ = GetStartPoint(idrawObject_);
            UnitPoint unitPoint_2 = GetEndPoint(drawObject);
            bool flag;
            if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShapeTool_0, leadPoint_0, unitPoint_, unitPoint_2, bool_1, configuration_0, bool_2)) && func_0 != null)
            {
                _ = func_0();
                if (LeadPartCheckState.bool_3)
                {
                    flag = true;
                }
            }
            if (flag && configuration_0.UseManualLeadInLeadOutSettings && !bool_1)
            {
                bool flag2 = !IsSideAndBevelTransitionApplicable(idrawObject_);
                bool flag3 = !IsSideAndBevelTransitionApplicable(drawObject);
                bool bool_3 = false;
                if (flag2)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, idrawObject_, closeShapeTool_0, configuration_0, list_0, bool0: true, bool_0, ref bool_3, bool_2);
                }
                if (flag3)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, drawObject, closeShapeTool_0, configuration_0, list_0, bool0: false, bool_0, ref bool_3, bool_2);
                }
            }
            if (flag)
            {
                if (!LeadStrategyHelper.TryApplyLeadBevels(leadPoint_0))
                {
                    return false;
                }
                if (bool_0 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0) && func_0 != null)
                {
                    _ = func_0();
                    if (!LeadPartCheckState.bool_3)
                    {
                        return false;
                    }
                    flag = true;
                    bool_0 = false;
                }
                UpdatePiercingHole(leadPoint_0, configuration_0);
                return true;
            }
            return false;
        }

        private static bool TryApplyUpdatedLead(LeadPoint leadPoint_0, LeadPoint leadPoint_1, List<CAMShapeTool> list_0, ref bool bool_0, bool bool_1, CloseShapeTool closeShapeTool_0, Configuration configuration_0, bool bool_2, Func<bool>? func_0)
        {
            List<IDrawObject> list_1 = leadPoint_0.DrawObjects.CloneWithSameId();
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            List<IDrawObject> cuttingObjects = leadPoint_0.CuttingDrawingObjects ??= [];
            cuttingObjects.Clear();
            cuttingObjects.AddRange(list_1);
            list_1 = [.. list_1.Where(idrawObject_2 => !LeadHelper.HasMicroJoint(idrawObject_2))];
            IDrawObject idrawObject_ = list_1.First();
            IDrawObject drawObject = list_1.Last();
            UnitPoint unitPoint_ = GetStartPoint(idrawObject_);
            UnitPoint unitPoint_2 = GetEndPoint(drawObject);
            if (bool_2)
            {
                if (leadPoint_1.LeadInObject?.ShapeParam is LineParameter oldLineParameter)
                {
                    leadPoint_0.LeadInLength = oldLineParameter.Length;
                }
                if (leadPoint_1.LeadInObject?.ShapeParam is ArcParameter oldArcParameter)
                {
                    leadPoint_0.LeadInRadius = oldArcParameter.Radius;
                }
            }
            bool flag;
            if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShapeTool_0, leadPoint_0, unitPoint_, unitPoint_2, bool_1, configuration_0, bool_2)) && func_0 != null)
            {
                _ = func_0();
                if (LeadPartCheckState.bool_3)
                {
                    flag = true;
                }
            }
            if (flag && configuration_0.UseManualLeadInLeadOutSettings && !bool_1)
            {
                bool flag2 = !IsSideAndBevelTransitionApplicable(idrawObject_);
                bool flag3 = !IsSideAndBevelTransitionApplicable(drawObject);
                bool bool_3 = false;
                if (flag2)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, idrawObject_, closeShapeTool_0, configuration_0, list_0, bool0: true, bool_0, ref bool_3, bool_2);
                }
                if (flag3)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, drawObject, closeShapeTool_0, configuration_0, list_0, bool0: false, bool_0, ref bool_3, bool_2);
                }
            }
            if (flag)
            {
                if (!LeadStrategyHelper.TryApplyLeadBevels(leadPoint_0))
                {
                    return false;
                }
                if (bool_0 && LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_0, list_0) && func_0 != null)
                {
                    _ = func_0();
                    if (!LeadPartCheckState.bool_3)
                    {
                        return false;
                    }
                    flag = true;
                    bool_0 = false;
                }
                UpdatePiercingHole(leadPoint_0, configuration_0);
                return true;
            }
            return false;
        }

        private static bool TryApplyLeadOnSide(LeadPoint leadPoint_0, List<CAMShapeTool> list_0, ref bool bool_0, bool bool_1, CloseShapeTool? closeShapeTool_0, Configuration configuration_0, bool bool_2, Func<bool>? func_0)
        {
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            _ = leadPoint_0.DrawObjects.Any(drawObject2 => drawObject2.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            leadPoint_0.IsOuterLead = !bool_1;
            List<IDrawObject> list = [.. drawingObjects];
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list);
            list = [.. list.Where(idrawObject_2 => !LeadHelper.HasMicroJoint(idrawObject_2))];
            IDrawObject idrawObject_ = list.First();
            IDrawObject drawObject = list.Last();
            UnitPoint unitPoint_ = GetStartPoint(idrawObject_);
            UnitPoint unitPoint_2 = GetEndPoint(drawObject);
            bool flag;
            if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShapeTool_0, leadPoint_0, unitPoint_, unitPoint_2, bool_1, configuration_0, bool_2)) && func_0 != null)
            {
                _ = func_0();
                if (LeadPartCheckState.bool_3)
                {
                    flag = true;
                }
            }
            if (!flag)
            {
                LeadHelper.SetLeadDistortionWarning(bool_2: true);
            }
            flag = true;
            if (configuration_0.UseManualLeadInLeadOutSettings && !bool_1)
            {
                bool flag2 = !IsSideAndBevelTransitionApplicable(idrawObject_);
                bool flag3 = !IsSideAndBevelTransitionApplicable(drawObject);
                bool bool_3 = false;
                if (flag2)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, idrawObject_, closeShapeTool_0, configuration_0, list_0, bool0: true, bool_0, ref bool_3, bool_2);
                }
                if (flag3)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint_0, drawObject, closeShapeTool_0, configuration_0, list_0, bool0: false, bool_0, ref bool_3, bool_2);
                }
            }
            if (flag)
            {
                if (!LeadStrategyHelper.TryApplyLeadBevels(leadPoint_0))
                {
                    return false;
                }
                if (bool_0 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, list_0))
                {
                    _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    if (!LeadPartCheckState.bool_3)
                    {
                        throw new NotImplementedException();
                    }
                    bool_0 = false;
                }
                UpdatePiercingHole(leadPoint_0, configuration_0);
                return true;
            }
            return false;
        }

        public static bool GenerateMicroJointLeadForCutEdgeNotCutEdgeV2(LeadPoint leadPoint0, IReadOnlyList<CAMShapeTool> list0, ref bool bool0, bool bool1, CloseShapeTool? closeShapeTool0, Configuration configuration0, bool bool2, Func<bool>? func0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            if (leadPoint0.CuttingDrawingObjects is not { Count: > 0 } cuttingObjects)
            {
                return false;
            }
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(cuttingObjects)
                ?? throw new InvalidOperationException("Cutting objects must not be empty.");
            _ = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            leadPoint0.IsOuterLead = !bool1;
            List<IDrawObject> list = [.. drawingObjects];
            list = [.. list.Where(idrawObject_2 => !LeadHelper.HasMicroJoint(idrawObject_2))];
            IDrawObject idrawObject_ = list.First();
            IDrawObject drawObject = list.Last();
            UnitPoint unitPoint_ = GetStartPoint(idrawObject_);
            UnitPoint unitPoint_2 = GetEndPoint(drawObject);
            bool flag;
            if (!(flag = GetLeadInOut(idrawObject_, drawObject, closeShapeTool0, leadPoint0, unitPoint_, unitPoint_2, bool1, configuration0, bool2)) && func0 != null)
            {
                _ = func0();
                if (LeadPartCheckState.bool_3)
                {
                    flag = true;
                }
            }
            if (!flag)
            {
                LeadHelper.SetLeadDistortionWarning(bool_2: true);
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
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint0, idrawObject_, closeShapeTool0, configuration0, list0, bool0: true, bool0, ref bool_3, bool2);
                }
                if (flag3)
                {
                    flag = ManualLeadStrategyHelper.UpdateMicroJointCloseShapeLeadInOrLeadOut(leadPoint0, drawObject, closeShapeTool0, configuration0, list0, bool0: false, bool0, ref bool_3, bool2);
                }
            }
            if (flag)
            {
                if (!LeadStrategyHelper.TryApplyLeadBevels(leadPoint0))
                {
                    return false;
                }
                if (bool0 && LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint0, list0))
                {
                    _ = LeadHelper.WarnLeadIntersectsWithNestedShapes();
                    if (!LeadPartCheckState.bool_3)
                    {
                        throw new NotImplementedException();
                    }
                    bool0 = false;
                }
                UpdatePiercingHole(leadPoint0, configuration0);
                return true;
            }
            return false;
        }

        public static bool GetLeadInOut(IDrawObject idrawObject0, IDrawObject idrawObject1, CloseShapeTool? closeShapeTool0, LeadPoint leadPoint0, UnitPoint unitPoint0, UnitPoint unitPoint1, bool bool0, Configuration configuration0, bool bool1)
        {
            ArgumentNullException.ThrowIfNull(leadPoint0);
            leadPoint0.LiPointOnShape = unitPoint0;
            leadPoint0.IsOuterLead = !bool0;
            if (idrawObject0 is not LineTool and not CurveTool)
            {
                throw new NotImplementedException();
            }
            PlaceLeadIn(idrawObject0, leadPoint0, bool0, configuration0, bool1);
            leadPoint0.LoPointOnShape = unitPoint1;
            if (idrawObject1 is not LineTool and not CurveTool)
            {
                throw new NotImplementedException();
            }
            PlaceLeadOut(idrawObject1, leadPoint0, bool0, configuration0, bool1);
            return LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool0, ref leadPoint0, bool0);
        }

        private static UnitPoint GetStartPoint(IDrawObject idrawObject_0)
        {
            return idrawObject_0 is LineTool lineTool
                ? lineTool.LineParam.StartPoint
                : idrawObject_0 is CurveTool curveTool
                ? curveTool.CurveParam.StartPoint
                : idrawObject_0 is ArcTool arcTool
                ? arcTool.ArcParam.StartPoint
                : idrawObject_0 is CircleTool circleTool ? circleTool.CircleParam.CenterPoint : UnitPoint.Null;
        }

        private static UnitPoint GetEndPoint(IDrawObject idrawObject_0)
        {
            return idrawObject_0 is LineTool lineTool
                ? lineTool.LineParam.EndPoint
                : idrawObject_0 is CurveTool curveTool
                ? curveTool.CurveParam.EndPoint
                : idrawObject_0 is ArcTool arcTool
                ? arcTool.ArcParam.EndPoint
                : idrawObject_0 is CircleTool circleTool ? circleTool.CircleParam.CenterPoint : UnitPoint.Null;
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint_0, Configuration configuration_0)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint_0))
            {
                configuration_0 ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint_0, LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead), configuration_0.IsLaserMachine);
            }
        }

        private static void PlaceLeadIn(IDrawObject idrawObject_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0, bool bool_1)
        {
            double num = leadPoint_0.LeadInLength;
            double num2 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            leadPoint_0.IsLeadInAsArcSelected = false;
            switch (idrawObject_0)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParam = curve.CurveParam;
                        if (!bool_1 && configuration_0 != null)
                        {
                            if (bool_0)
                            {
                                double num5 = 3.0 * num2;
                                num = num5 * 2.0 * 3.14 / 5.0;
                                double num6 = curveParam.Radius * 2.0;
                                if (!bool_1 && num6.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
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
                            leadPoint_0.LeadInLength = num;
                        }
                        if (num == 0.0)
                        {
                            leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                            break;
                        }
                        double num8 = BevelShapeHelper.Smethod11(idrawObject_0);
                        num += num8;
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, bool0: true);
                        double shapeAngle = lineSegmentFragmentFromCurve.LineParam.Angle;
                        double double_2 = shapeAngle + 90.0;
                        if ((leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW && !bool_0) || (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW && bool_0))
                        {
                            double_2 = shapeAngle - 90.0;
                        }
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_2, bool0: true);
                        leadPoint_0.LeadInLength = num;
                        leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        if (!bool_1 && configuration_0 != null)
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
                            leadPoint_0.LeadInLength = num;
                        }
                        double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
                        if (num == 0.0)
                        {
                            leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                            break;
                        }
                        double num4 = BevelShapeHelper.Smethod11(idrawObject_0);
                        num += num4;
                        double double_ = shapeAngle + 90.0;
                        if ((leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW && !bool_0) || (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW && bool_0))
                        {
                            double_ = shapeAngle - 90.0;
                        }
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num, double_, bool0: true);
                        leadPoint_0.LeadInLength = num;
                        leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                        break;
                    }
                default:
                    break;
            }
        }

        private static void PlaceLeadOut(IDrawObject idrawObject_0, LeadPoint leadPoint_0, bool bool_0, Configuration configuration_0, bool bool_1)
        {
            double num = leadPoint_0.LeadOutLength;
            leadPoint_0.IsLeadOutAsArcSelected = false;
            if (!bool_1 && configuration_0 != null)
            {
                num = 0.0;
            }
            leadPoint_0.LeadOutLength = num;
            switch (idrawObject_0)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        if (!bool_1 && configuration_0 != null && bool_0 && num > 0.0)
                        {
                            CurveParameter curveParam = curve.CurveParam;
                            double num2 = curveParam.Radius * 2.0;
                            if (!bool_1 && num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                num = 0.79 * num2;
                            }
                            leadPoint_0.LeadOutLength = num;
                        }
                        if (num == 0.0)
                        {
                            leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                            break;
                        }
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curve, bool0: false);
                        double angle = lineSegmentFragmentFromCurve.LineParam.Angle;
                        double double_2 = angle + 180.0 - 90.0;
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num, double_2, bool0: true);
                        leadPoint_0.LeadOutLength = num;
                        leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        if (num == 0.0)
                        {
                            leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                            break;
                        }
                        double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
                        double double_ = shapeAngle + 180.0 - 90.0;
                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, num, double_, bool0: true);
                        leadPoint_0.LeadOutLength = num;
                        leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
                        break;
                    }
                default:
                    break;
            }
        }

    }
}
