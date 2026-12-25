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
    internal abstract class CloseShapeLeadPoint : LeadPoint
    {
        protected CloseShapeLeadPoint()
        {
        }

        protected CloseShapeLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        protected CloseShapeLeadPoint(LeadSettings leadSettings0, bool bool0)
            : base(leadSettings0, bool0)
        {
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = (!bool0) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
        }

        protected CloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool bool0, double double0)
            : this((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).RequireOldLeadPoint())
        {
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = updateLeadPointInput0.RequireTargetCloseShape();
            UnitPoint unitPoint_ = updateLeadPointInput0.MousePoint;
            List<CAMShapeTool> nestedShapes = updateLeadPointInput0.NestedShapesOrEmpty;
            CamShape = targetCamShape;
            IsOuterLead = !bool0;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            if (TryPlaceValidManualLead(this, closeShapeTool, ref unitPoint_, bool0, double0, null, updateLeadPointInput0))
            {
                if ((updateLeadPointInput0.IsValid.HasValue && updateLeadPointInput0.IsValid.Value) || !updateLeadPointInput0.IsAllowedToValidate)
                {
                    return;
                }
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(this, nestedShapes) && updateLeadPointInput0.WarnIntersectionAction != null)
                {
                    _ = updateLeadPointInput0.WarnIntersectionAction();
                    if (!LeadPartCheckState.bool_3)
                    {
                        updateLeadPointInput0.IsValid = false;
                        return;
                    }
                }
                updateLeadPointInput0.IsValid = true;
            }
            else
            {
                updateLeadPointInput0.IsValid = false;
            }
        }

        protected CloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput0, bool bool0, double double0)
            : this((newLeadPointManuallyInput0 ?? throw new ArgumentNullException(nameof(newLeadPointManuallyInput0))).GetLeadSettings(), bool0)
        {
            CAMShapeTool targetCamShape = newLeadPointManuallyInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointManuallyInput0.RequireTargetCloseShape();
            UnitPoint unitPoint_ = newLeadPointManuallyInput0.MousePoint;
            List<CAMShapeTool> nestedShapes = newLeadPointManuallyInput0.NestedShapesOrEmpty;
            CamShape = targetCamShape;
            IsOuterLead = !bool0;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            if (TryPlaceValidManualLead(this, closeShapeTool, ref unitPoint_, bool0, double0, newLeadPointManuallyInput0))
            {
                if ((newLeadPointManuallyInput0.IsValid.HasValue && newLeadPointManuallyInput0.IsValid.Value) || !newLeadPointManuallyInput0.IsAllowedToValidate)
                {
                    return;
                }
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(this, nestedShapes) && newLeadPointManuallyInput0.WarnIntersectionAction != null)
                {
                    _ = newLeadPointManuallyInput0.WarnIntersectionAction();
                    if (!LeadPartCheckState.bool_3)
                    {
                        newLeadPointManuallyInput0.IsValid = false;
                        return;
                    }
                }
                newLeadPointManuallyInput0.IsValid = true;
            }
            else
            {
                newLeadPointManuallyInput0.IsValid = false;
            }
        }

        private static bool TryPlaceValidManualLead(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0, ref UnitPoint unitPoint_0, bool bool_0, double double_0, NewLeadPointManuallyInput? newLeadPointManuallyInput_0 = null, UpdateLeadPointInput? updateLeadPointInput_0 = null)
        {
            bool flag = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            bool flag2 = true;
            Func<bool>? func = null;
            if (newLeadPointManuallyInput_0 != null)
            {
                flag2 = newLeadPointManuallyInput_0.IsAllowedToValidate;
                func = newLeadPointManuallyInput_0.WarnIntersectionAction;
            }
            else if (updateLeadPointInput_0 != null)
            {
                flag2 = updateLeadPointInput_0.IsAllowedToValidate;
                func = updateLeadPointInput_0.WarnIntersectionAction;
            }
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            bool flag3 = leadPoint_0.DrawObjects.Any(drawObject8 => drawObject8.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> list = [];
            bool flag4 = false;
            bool flag5 = false;
            if (bool_0 && updateLeadPointInput_0 != null && updateLeadPointInput_0.OldLeadPoint != null)
            {
                flag5 = LastCutEdgeHelper.IsLastCutApplied(updateLeadPointInput_0.RequireOldLeadPoint().DrawObjects);
            }
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list_, [CommonEnums.EOperationMode.Loop]);
            bool flag6 = false;
            if (bool_0 && direction == CommonEnums.EArc3PDirection.kCW)
            {
                flag6 = true;
            }
            else if (!bool_0 && direction == CommonEnums.EArc3PDirection.kCCW)
            {
                flag6 = true;
            }
            if (flag6)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
            closeShapeTool.Id = closeShapeTool_0.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_);
            double num2 = leadPoint_0.LeadInAngle;
            double num3 = leadPoint_0.LeadOutAngle;
            double double_1 = leadPoint_0.LeadInLength;
            double num4 = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadInRadius;
            double double_3 = leadPoint_0.LeadOutRadius;
            double double_4 = leadPoint_0.LeadInLength;
            double double_5 = leadPoint_0.LeadOutLength;
            bool flag7 = leadPoint_0.IsLeadInAsArcSelected;
            bool flag8 = leadPoint_0.IsLeadOutAsArcSelected;
            bool flag9 = leadPoint_0.IsLeadInAsArcSelected;
            bool flag10 = leadPoint_0.IsLeadOutAsArcSelected;
            leadPoint_0.CuttingDirection = CommonEnums.ERotationDirection.CCW;
            if (!bool_0)
            {
                leadPoint_0.CuttingDirection = CommonEnums.ERotationDirection.CW;
            }
            if (leadPoint_0.IsModified)
            {
                if (leadPoint_0.LeadInObject != null)
                {
                    switch (leadPoint_0.RequireLeadInObject().ObjectType)
                    {
                        case CommonEnums.EShape.Line:
                            {
                                LineParameter? lineParameter = leadPoint_0.RequireLeadInObject().ShapeParam as LineParameter;
                                double_1 = (lineParameter ?? throw new UnreachableException("lineParameter has no value.")).Length;
                                IDrawObject? drawObject = null;
                                for (int num5 = 0; num5 < list_.Count; num5++)
                                {
                                    bool flag11 = false;
                                    IDrawObject drawObject2 = list_[num5];
                                    UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                                    for (int num6 = 0; num6 < polylinePoints.Length - 1; num6++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints[num6], polylinePoints[num6 + 1], leadPoint_0.LiloPointOnShape, double_0))
                                        {
                                            drawObject = drawObject2;
                                            flag11 = true;
                                            break;
                                        }
                                    }
                                    if (flag11)
                                    {
                                        break;
                                    }
                                }
                                if (drawObject != null && drawObject.ObjectType == CommonEnums.EShape.Line)
                                {
                                    double angle = ((LineParameter)drawObject.ShapeParam).Angle;
                                    double num7 = angle - lineParameter.Angle;
                                    num2 = num7;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter arcParameter = (ArcParameter)leadPoint_0.RequireLeadInObject().ShapeParam;
                                double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                                double_2 = arcParameter.Radius;
                                double_4 = arcLenght;
                                break;
                            }
                        case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                            CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                            CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                            CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                            CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                            CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                            CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                            CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                            CommonEnums.EShape.RectangleUsingHeightWidth or
                            CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                            CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                            CommonEnums.EShape.PolygonUsingInputDialog or
                            CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                            CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                            CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                            CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                            CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                            CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                            CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                        default:
                            break;
                    }
                }
                if (leadPoint_0.LeadOutObject != null)
                {
                    switch (leadPoint_0.RequireLeadOutObject().ObjectType)
                    {
                        case CommonEnums.EShape.Line:
                            {
                                LineParameter? lineParameter2 = leadPoint_0.RequireLeadOutObject().ShapeParam as LineParameter;
                                num4 = (lineParameter2 ?? throw new UnreachableException("lineParameter2 has no value.")).Length;
                                IDrawObject? drawObject3 = null;
                                for (int num8 = 0; num8 < list_.Count; num8++)
                                {
                                    bool flag12 = false;
                                    IDrawObject drawObject4 = list_[num8];
                                    UnitPoint[] polylinePoints2 = drawObject4.GetPolylinePoints(isAllPoints: true);
                                    for (int num9 = 0; num9 < polylinePoints2.Length - 1; num9++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints2[num9], polylinePoints2[num9 + 1], leadPoint_0.LiloPointOnShape, double_0))
                                        {
                                            drawObject3 = drawObject4;
                                            flag12 = true;
                                            break;
                                        }
                                    }
                                    if (flag12)
                                    {
                                        break;
                                    }
                                }
                                if (drawObject3 != null && drawObject3.ObjectType == CommonEnums.EShape.Line)
                                {
                                    double angle2 = ((LineParameter)drawObject3.ShapeParam).Angle;
                                    double num10 = 0.0 - angle2 + lineParameter2.Angle;
                                    num3 = num10;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter arcParameter2 = (ArcParameter)leadPoint_0.RequireLeadOutObject().ShapeParam;
                                double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                                double_3 = arcParameter2.Radius;
                                double_5 = arcLenght2;
                                break;
                            }
                        case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                            CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                            CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                            CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                            CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                            CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                            CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                            CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                            CommonEnums.EShape.RectangleUsingHeightWidth or
                            CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                            CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                            CommonEnums.EShape.PolygonUsingInputDialog or
                            CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                            CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                            CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                            CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                            CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                            CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                            CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                        default:
                            break;
                    }
                }
            }
            IDrawObject? drawObject5 = null;
            int num11 = -1;
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(list_, unitPoint_0, double_0);
            if (tuple == null)
            {
                return false;
            }
            num11 = tuple.Item1;
            drawObject5 = tuple.Item2;
            if (drawObject5 == null)
            {
                return false;
            }
            Configuration configuration = updateLeadPointInput_0?.Configuration
                ?? newLeadPointManuallyInput_0?.Configuration
                ?? throw new InvalidOperationException("The lead input has no configuration.");
            double num12 = LeadFormulas.Smethod1(configuration, !bool_0);
            CommonEnums.EShape eShape_ = ShapeHelper.DetectShapeType(list_);
            _ = ShapeHelper.GetShapeReferencePoint(eShape_, list_);
            bool flag13 = false;
            while (true)
            {
                if (!bool_0)
                {
                    bool flag14 = false;
                    if (flag3)
                    {
                        OuterCloseShapeLeadPoint.HitWidth = double_0;
                        OuterCloseShapeLeadPoint.IsClickedOnLoop = false;
                        LoopDetails? loopDetails = null;
                        List<LoopDetails> loopDetails2 = LeadHelper.GetLoopDetails(closeShapeTool);
                        if (drawObject5.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnLoopObject(drawObject5, loopDetails2);
                            if (loopDetails != null)
                            {
                                flag14 = true;
                            }
                        }
                        else
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(unitPoint_0, loopDetails2, double_0);
                            if (loopDetails != null)
                            {
                                flag14 = true;
                            }
                        }
                        if (flag14)
                        {
                            OuterCloseShapeLeadPoint.IsClickedOnLoop = true;
                        }
                    }
                    if (newLeadPointManuallyInput_0 != null)
                    {
                        UnitPoint unitPoint_1 = UnitPoint.Empty;
                        if (!flag && (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_0, ref unitPoint_1) || flag14))
                        {
                            if (unitPoint_1 == UnitPoint.Empty && flag14)
                            {
                                unitPoint_1 = unitPoint_0;
                            }
                            LeadPoint? leadPoint = LeadPointFactory.CreateOuterCloseShapeLeadAt(newLeadPointManuallyInput_0, num11, unitPoint_1);
                            if (leadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint_0, leadPoint);
                                return true;
                            }
                        }
                    }
                    if (updateLeadPointInput_0 != null)
                    {
                        UnitPoint unitPoint_2 = UnitPoint.Empty;
                        if (!flag && (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_0, ref unitPoint_2) || flag14))
                        {
                            if (unitPoint_2 == UnitPoint.Empty && flag14)
                            {
                                unitPoint_2 = unitPoint_0;
                            }
                            LeadPoint? leadPoint2 = LeadPointFactory.RecreateOuterCloseShapeLeadAt(updateLeadPointInput_0, num11, unitPoint_2, double_0);
                            if (leadPoint2 != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint_0, leadPoint2);
                                return true;
                            }
                        }
                    }
                    if (updateLeadPointInput_0 != null && updateLeadPointInput_0.RequireOldLeadPoint().IsGeneratedBasedOnNewStrategy)
                    {
                        if (!leadPoint_0.IsModified || updateLeadPointInput_0.RequireOldLeadPoint().IsGeneratedBasedOnNewStrategy)
                        {
                            if (!flag13)
                            {
                                LeadHelper.ApplyLeadSettings(ref leadPoint_0, updateLeadPointInput_0.Configuration.DefaultLeadSettings);
                            }
                            else
                            {
                                LeadHelper.ApplyLeadSettings(ref leadPoint_0, updateLeadPointInput_0.Configuration.AlternativeLeadSettings);
                            }
                        }
                        leadPoint_0.CuttingDirection = CommonEnums.ERotationDirection.CW;
                        num2 = leadPoint_0.LeadInAngle;
                        num3 = leadPoint_0.LeadOutAngle;
                        double_1 = leadPoint_0.LeadInLength;
                        num4 = leadPoint_0.LeadOutLength;
                        double_2 = leadPoint_0.LeadInRadius;
                        double_3 = leadPoint_0.LeadOutRadius;
                        double_4 = leadPoint_0.LeadInLength;
                        double_5 = leadPoint_0.LeadOutLength;
                        flag7 = leadPoint_0.IsLeadInAsArcSelected;
                        flag8 = leadPoint_0.IsLeadOutAsArcSelected;
                        flag9 = leadPoint_0.IsLeadInAsArcSelected;
                        flag10 = leadPoint_0.IsLeadOutAsArcSelected;
                    }
                }
                if (!bool_0)
                {
                    if (drawObject5.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                    if ((!leadPoint_0.IsModified || (updateLeadPointInput_0 ?? throw new UnreachableException("updateLeadPointInput_0 has no value.")).OldLeadPoint?.IsGeneratedBasedOnNewStrategy == true) && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                    {
                        flag9 = true;
                        flag10 = true;
                        leadPoint_0.IsLeadInAsArcSelected = true;
                        leadPoint_0.IsLeadOutAsArcSelected = true;
                        if (!flag13)
                        {
                            if (drawObject5.ObjectType == CommonEnums.EShape.Circle)
                            {
                                double_2 = 2.0 * num12;
                                double_4 = double_2 * 2.0 * 3.14 / 2.0;
                                double_3 = 2.0 * num12;
                                double_5 = double_3 * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                double_2 = 3.0 * num12;
                                double_4 = double_2 * 2.0 * 3.14 / 5.0;
                                double_3 = 3.0 * num12;
                                double_5 = 1.5 * num12;
                            }
                            leadPoint_0.LeadInRadius = double_2;
                            leadPoint_0.LeadOutRadius = double_3;
                            leadPoint_0.LeadInLength = double_4;
                            leadPoint_0.LeadOutLength = double_5;
                        }
                    }
                }
                if (bool_0 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings && ShapeHelper.GetCollectionType(list_, bool_0: true) == CommonEnums.DrawingObjectCollectionType.OnlyLines)
                {
                    UnitPoint unitPoint_3 = UnitPoint.Empty;
                    if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_0, ref unitPoint_3))
                    {
                        if (unitPoint_3 == UnitPoint.Empty)
                        {
                            unitPoint_3 = unitPoint_0;
                        }
                        if (newLeadPointManuallyInput_0 != null)
                        {
                            LeadPoint? leadPoint3 = LeadPointFactory.CreateInnerCloseShapeLeadAt(newLeadPointManuallyInput_0, num11, unitPoint_3);
                            if (leadPoint3 != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint_0, leadPoint3);
                                leadPoint_0.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                        if (updateLeadPointInput_0 != null)
                        {
                            LeadPoint? leadPoint4 = LeadPointFactory.RecreateInnerCloseShapeLeadAt(updateLeadPointInput_0, num11, unitPoint_3);
                            if (leadPoint4 != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint_0, leadPoint4);
                                leadPoint_0.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                    }
                }
                if (bool_0 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                {
                    flag7 = true;
                    flag8 = true;
                    leadPoint_0.IsLeadInAsArcSelected = true;
                    leadPoint_0.IsLeadOutAsArcSelected = true;
                    flag8 = false;
                    leadPoint_0.IsLeadOutAsArcSelected = false;
                    if (!leadPoint_0.IsModified && !flag13)
                    {
                        double_2 = 3.0 * num12;
                        double_4 = double_2 * 2.0 * 3.14 / 5.0;
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Side;
                        if (newLeadPointManuallyInput_0 != null)
                        {
                            bevelCuttingType = newLeadPointManuallyInput_0.BevelType;
                        }
                        if (updateLeadPointInput_0 != null)
                        {
                            bevelCuttingType = updateLeadPointInput_0.BevelType;
                        }
                        if (bevelCuttingType != BevelCuttingType.Side)
                        {
                            double_5 = 0.0;
                            double_3 = 0.0;
                        }
                        else
                        {
                            flag8 = false;
                            leadPoint_0.IsLeadOutAsArcSelected = false;
                            double_5 = CommonConstants.MMScan;
                            double_3 = double_5;
                            num4 = double_5;
                        }
                        leadPoint_0.LeadInRadius = double_2;
                        leadPoint_0.LeadOutRadius = double_3;
                        leadPoint_0.LeadInLength = double_4;
                        leadPoint_0.LeadOutLength = double_5;
                        if (configuration.IsLaserMachine)
                        {
                            LeadStrategyHelper.ResetValues(ref double_5, ref double_3);
                            LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                        }
                        if (drawObject5.ObjectType == CommonEnums.EShape.Circle)
                        {
                            if (!configuration.UseManualLeadInLeadOutSettings && !leadPoint_0.IsModified)
                            {
                                CircleParameter circleParameter = (CircleParameter)drawObject5.ShapeParam;
                                double radius = circleParameter.Radius;
                                double num13 = radius * 2.0;
                                if (configuration.IsLaserMachine)
                                {
                                    if (num13 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        double_2 = radius / 2.0;
                                        double_4 = Math.PI * 2.0 * double_2 / 2.0;
                                        leadPoint_0.LeadInRadius = double_2;
                                        leadPoint_0.LeadInLength = double_4;
                                    }
                                }
                                else if (num13.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    double_2 = num13 / 4.0;
                                    double_4 = 0.79 * num13;
                                    leadPoint_0.LeadInRadius = double_2;
                                    leadPoint_0.LeadInLength = double_4;
                                }
                            }
                        }
                        else if (drawObject5.ObjectType == CommonEnums.EShape.Curve && !configuration.UseManualLeadInLeadOutSettings && !leadPoint_0.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject5.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double num14 = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (num14 <= 3.0 * CommonConstants.MMScan)
                                {
                                    double_2 = radius2 / 2.0;
                                    double_4 = Math.PI * 2.0 * double_2 / 2.0;
                                    leadPoint_0.LeadInRadius = double_2;
                                    leadPoint_0.LeadInLength = double_4;
                                }
                            }
                            else if (num14.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                double_2 = num14 / 4.0;
                                double_4 = 0.79 * num14;
                                leadPoint_0.LeadInRadius = double_2;
                                leadPoint_0.LeadInLength = double_4;
                            }
                        }
                        Configuration configuration2 = Configuration.GetConfiguration();
                        if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero(configuration2.MachineId, configuration2.MaterialId, configuration2.MaterialTypeId, configuration2.MaterialThicknessId))
                        {
                            double_5 = 0.0;
                            double_3 = 0.0;
                            num4 = 0.0;
                            leadPoint_0.LeadOutRadius = double_3;
                            leadPoint_0.LeadOutLength = double_5;
                        }
                    }
                }
                if (flag5)
                {
                    break;
                }
                bool flag15 = false;
                bool flag16 = false;
                if (!bool_0)
                {
                    flag16 = HasSideAndBevelTransition(closeShapeTool_0);
                }
                if (flag16)
                {
                    flag15 = IsSideAndBevelTransitionApplicable(drawObject5);
                }
                if (flag15)
                {
                    if (bool_0)
                    {
                        flag7 = false;
                        flag8 = false;
                        leadPoint_0.IsLeadInAsArcSelected = false;
                        leadPoint_0.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        flag9 = false;
                        flag10 = false;
                        leadPoint_0.IsLeadInAsArcSelected = false;
                        leadPoint_0.IsLeadOutAsArcSelected = false;
                        num2 = 90.0;
                        num3 = 45.0;
                    }
                }
                while (true)
                {
                    bool flag17;
                    switch (drawObject5)
                    {
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                UnitPoint unitPoint_6 = drawObject5.ShapeParam.Points[0];
                                UnitPoint unitPoint_7 = drawObject5.ShapeParam.Points[1];
                                unitPoint = LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref unitPoint_6, ref unitPoint_7, ref unitPoint_0, bool0: false);
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_7.X, 0.01) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_7.Y, 0.01))
                                {
                                    if (num11 == list_.Count - 1)
                                    {
                                        num11 = 0;
                                        drawObject5 = list_[0];
                                    }
                                    else
                                    {
                                        num11++;
                                        drawObject5 = list_[num11];
                                    }
                                    break;
                                }
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_6.X, 0.01) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_6.Y, 0.01))
                                {
                                    int count = list_.Count;
                                    IDrawObject drawObject7 = list_[num11];
                                    IDrawObject idrawObject_ = list_[(count + num11 - 1) % count];
                                    LineParameter lineParameter3 = (LineParameter)drawObject7.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject7);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                                    leadPoint_0.LiloPointOnShape = lineParameter3.StartPoint;
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_4 != 0.0 && double_2 != 0.0)
                                        {
                                            double num35 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                            UnitPoint unitPoint14 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool0: false);
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
                                            {
                                                unitPoint14 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), double_2, bool0: false);
                                            }
                                            double num36 = LineHelper.LineAngle(unitPoint14, leadPoint_0.LiloPointOnShape);
                                            double double_6 = num36 - num35;
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
                                            {
                                                double_6 = num36 + num35;
                                            }
                                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint14, double_2, double_6, bool0: true);
                                            leadPoint_0.LeadInArcCenterPoint = unitPoint14;
                                        }
                                        else
                                        {
                                            leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num37 = shapeAngle + 180.0 - num2;
                                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, double_1, num37, bool0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
                                        {
                                            num37 += 180.0;
                                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, double_1, num37, bool0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_3 == 0.0 || double_5 == 0.0))
                                        {
                                            leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_3 == 0.0 || double_5 == 0.0))
                                        {
                                            leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num38 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                            UnitPoint unitPoint15 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), double_3, bool0: false);
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
                                            {
                                                unitPoint15 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 - 90.0), double_3, bool0: false);
                                            }
                                            double num39 = LineHelper.LineAngle(unitPoint15, leadPoint_0.LiloPointOnShape);
                                            double double_7 = num39 + num38;
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
                                            {
                                                double_7 = num39 - num38;
                                            }
                                            if (num4 == 0.0)
                                            {
                                                double_7 = 0.0;
                                            }
                                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint15, double_3, double_7, bool0: true);
                                            leadPoint_0.LeadOutArcCenterPoint = unitPoint15;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_0.IsModified && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                        }
                                        double num40 = shapeAngle2 + num3;
                                        if (num4 == 0.0)
                                        {
                                            num40 = 0.0;
                                        }
                                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num4, num40, bool0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead))
                                        {
                                            num40 += 180.0;
                                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num4, num40, bool0: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                                    }
                                    flag17 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0);
                                    if (!flag17 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag17 = true;
                                        }
                                    }
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(unitPoint_6, unitPoint_7);
                                    leadPoint_0.LiloPointOnShape = unitPoint;
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_4 != 0.0 && double_2 != 0.0)
                                        {
                                            double num41 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                            UnitPoint unitPoint16 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_2, bool0: false);
                                            double num42 = LineHelper.LineAngle(unitPoint16, leadPoint_0.LiloPointOnShape);
                                            double double_6 = num42 - num41;
                                            if ((!bool_0 && leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW) || (bool_0 && leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW))
                                            {
                                                double_6 = num42 + num41;
                                            }
                                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint16, double_2, double_6, bool0: true);
                                            leadPoint_0.LeadInArcCenterPoint = unitPoint16;
                                        }
                                        else
                                        {
                                            leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double double_6 = num + 180.0 - num2;
                                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, double_1, double_6, bool0: true);
                                        CloseShapeTool closeShapeTool4 = closeShapeTool_0;
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool? closeShapeTool5 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_0.DrawObjects]);
                                            if (closeShapeTool5 != null)
                                            {
                                                closeShapeTool5.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool4 = closeShapeTool5;
                                            }
                                        }
                                        if (!closeShapeTool4.IsLeadPointValid(leadPoint_0.LeadInPoint, leadPoint_0.IsOuterLead))
                                        {
                                            double_6 += 180.0;
                                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, double_1, double_6, bool0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_3 == 0.0 || double_5 == 0.0))
                                        {
                                            leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_3 == 0.0 || double_5 == 0.0))
                                        {
                                            leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num43 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                            UnitPoint unitPoint17 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_3, bool0: false);
                                            double num44 = LineHelper.LineAngle(unitPoint17, leadPoint_0.LiloPointOnShape);
                                            double double_7 = num44 + num43;
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
                                            {
                                                double_7 = num44 - num43;
                                            }
                                            if (double_3 == 0.0)
                                            {
                                                double_7 = 0.0;
                                            }
                                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint17, double_3, double_7, bool0: true);
                                            leadPoint_0.LeadOutArcCenterPoint = unitPoint17;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_0.IsModified && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                        }
                                        double double_7 = num + num3;
                                        if (!leadPoint_0.IsModified && leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
                                        {
                                            double_7 = num - num3;
                                        }
                                        if (num4 == 0.0)
                                        {
                                            double_7 = 0.0;
                                        }
                                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num4, double_7, bool0: true);
                                        CloseShapeTool closeShapeTool6 = closeShapeTool_0;
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool? closeShapeTool7 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_0.DrawObjects]);
                                            if (closeShapeTool7 != null)
                                            {
                                                closeShapeTool7.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool6 = closeShapeTool7;
                                            }
                                        }
                                        if (!closeShapeTool6.IsLeadPointValid(leadPoint_0.LeadOutPoint, leadPoint_0.IsOuterLead))
                                        {
                                            double_7 += 180.0;
                                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num4, double_7, bool0: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                                    }
                                    flag17 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0);
                                    if (!flag17 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag17 = true;
                                        }
                                    }
                                    if (flag17)
                                    {
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, unitPoint_7)
                                        {
                                            IsGenerated = drawObject5.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject5.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject5.ShapeParam.Bevel),
                                            IsLastCut = drawObject5.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint_6, unitPoint)
                                        {
                                            IsGenerated = drawObject5.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject5.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject5.ShapeParam.Bevel),
                                            IsLastCut = drawObject5.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        flag4 = true;
                                    }
                                }
                                goto IL_2ba0;
                            }
                        case { ObjectType: CommonEnums.EShape.Curve }:
                            {
                                bool flag18 = false;
                                CurveTool curveTool = (CurveTool)drawObject5;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, unitPoint_0, 0.0001);
                                bool flag19;
                                if (!(flag19 = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, double_0)))
                                {
                                    flag19 = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, 0.01) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, 0.01);
                                }
                                if (flag19)
                                {
                                    if (num11 == list_.Count - 1)
                                    {
                                        num11 = 0;
                                        drawObject5 = list_[0];
                                    }
                                    else
                                    {
                                        num11++;
                                        drawObject5 = list_[num11];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, 0.01) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, 0.01))
                                {
                                    unitPoint = curveParam.StartPoint;
                                    num = curveParam.StartAngle;
                                    flag18 = true;
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(curveParam.CenterPoint, unitPoint);
                                }
                                leadPoint_0.LiloPointOnShape = unitPoint;
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_0.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            LeadStrategyHelper.GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref double_2, ref double_4);
                                            leadPoint_0.LeadInRadius = double_2;
                                            leadPoint_0.LeadInLength = double_4;
                                        }
                                        bool flag20 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (double_4 != 0.0 && double_2 != 0.0)
                                        {
                                            double num31 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                            UnitPoint unitPoint10 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag20 ? (num + 180.0) : num), double_2, bool0: false);
                                            double double_6 = flag20 ? (num - num31) : (num + 180.0 - num31);
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                double_6 = flag20 ? (num + num31) : (num + 180.0 + num31);
                                            }
                                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint10, double_2, double_6, bool0: true);
                                            leadPoint_0.LeadInArcCenterPoint = unitPoint10;
                                        }
                                        else
                                        {
                                            leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool? closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_0.DrawObjects]);
                                            if (closeShapeTool2 != null)
                                            {
                                                closeShapeTool2.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_0.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                        }
                                        double double_6 = num - 90.0 - num2;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            double_6 += 180.0;
                                        }
                                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, double_1, double_6, bool0: true);
                                    }
                                    if (flag8)
                                    {
                                        if (double_3 != 0.0 && double_5 != 0.0)
                                        {
                                            CloseShapeTool closeShapeTool_1 = closeShapeTool;
                                            if (flag16 && flag15)
                                            {
                                                CloseShapeTool? closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_0.DrawObjects]);
                                                if (closeShapeTool3 != null)
                                                {
                                                    closeShapeTool3.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                    closeShapeTool_1 = closeShapeTool3;
                                                }
                                            }
                                            bool flag21 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_1, curveTool);
                                            double num32 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                            UnitPoint unitPoint11 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag21 ? (num + 180.0) : num), double_3, bool0: false);
                                            double double_7 = flag21 ? (num + num32) : (num + 180.0 + num32);
                                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint11, double_3, double_7, bool0: true);
                                            leadPoint_0.LeadOutArcCenterPoint = unitPoint11;
                                        }
                                        else
                                        {
                                            leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_0.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                        }
                                        double double_7 = num + 90.0 + num3;
                                        if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            double_7 = num - 90.0 - num3;
                                        }
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            double_7 += 180.0;
                                        }
                                        if (num4 == 0.0)
                                        {
                                            double_7 = 0.0;
                                        }
                                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num4, double_7, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        bool flag22 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (double_4 != 0.0 && double_2 != 0.0)
                                        {
                                            double num33 = double_4 * 360.0 / (Math.PI * 2.0 * double_2);
                                            UnitPoint unitPoint12 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag22 ? num : (num + 180.0)), double_2, bool0: false);
                                            double double_6 = flag22 ? (num + 180.0 - num33) : (num - num33);
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                double_6 = flag22 ? (num + num33 + 180.0) : (num + num33);
                                            }
                                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint12, double_2, double_6, bool0: true);
                                            leadPoint_0.LeadInArcCenterPoint = unitPoint12;
                                        }
                                        else
                                        {
                                            leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_0.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_4 * 360.0 / (Math.PI * 2.0 * double_2);
                                        }
                                        double double_6 = num + 90.0 - num2;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            double_6 += 180.0;
                                        }
                                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, double_1, double_6, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_3 != 0.0 && double_5 != 0.0)
                                        {
                                            bool flag23 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                            double num34 = double_5 * 360.0 / (Math.PI * 2.0 * double_3);
                                            UnitPoint unitPoint13 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag23 ? num : (num + 180.0)), double_3, bool0: false);
                                            double double_7 = flag23 ? (num + 180.0 + num34) : (num + num34);
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                double_7 = flag23 ? (num - num34 + 180.0) : (num - num34);
                                            }
                                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint13, double_3, double_7, bool0: true);
                                            leadPoint_0.LeadOutArcCenterPoint = unitPoint13;
                                        }
                                        else
                                        {
                                            leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_0.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_5 * 360.0 / (Math.PI * 2.0 * double_3);
                                        }
                                        double double_7 = num - 90.0 + num3;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            double_7 += 180.0;
                                        }
                                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num4, double_7, bool0: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                                }
                                flag17 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0);
                                if (!flag17 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag17 = true;
                                    }
                                }
                                if (flag17 && !flag18)
                                {
                                    CurveParameter curveParameter4 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, leadPoint_0.LiloPointOnShape, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter curveParameter5 = curveParameter4;
                                    CurveParameter curveParameter6 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, leadPoint_0.LiloPointOnShape, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter curveParameter7 = curveParameter6;
                                    if (Math.Abs(curveParameter5.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle) || Math.Abs(curveParameter7.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle))
                                    {
                                        if (num11 == list_.Count - 1)
                                        {
                                            num11 = 0;
                                            drawObject5 = list_[0];
                                        }
                                        else
                                        {
                                            num11++;
                                            drawObject5 = list_[num11];
                                        }
                                        break;
                                    }
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter5));
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter7));
                                    flag4 = true;
                                }
                                goto IL_2ba0;
                            }
                        case { ObjectType: CommonEnums.EShape.Circle }:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject5.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, unitPoint_0, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, bool0: true);
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_0.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            LeadStrategyHelper.GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref double_2, ref double_4);
                                            leadPoint_0.LeadInRadius = double_2;
                                            leadPoint_0.LeadInLength = double_4;
                                        }
                                        if (double_4 != 0.0 && double_2 != 0.0)
                                        {
                                            double num26 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                            UnitPoint unitPoint6 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_2, bool0: false);
                                            double double_6 = num - num26;
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                double_6 = num + num26;
                                            }
                                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint6, double_2, double_6, bool0: true);
                                            leadPoint_0.LeadInArcCenterPoint = unitPoint6;
                                        }
                                        else
                                        {
                                            leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_0.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                        }
                                        double double_6 = num - 90.0 - num2;
                                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, double_1, double_6, bool0: true);
                                    }
                                    if (leadPoint_0.IsLeadOutAsArcSelected)
                                    {
                                        if (double_3 != 0.0 && double_5 != 0.0)
                                        {
                                            double num27 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                            UnitPoint unitPoint7 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_3, bool0: false);
                                            double double_7 = num + num27;
                                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint7, double_3, double_7, bool0: true);
                                            leadPoint_0.LeadOutArcCenterPoint = unitPoint7;
                                        }
                                        else
                                        {
                                            leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_0.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                        }
                                        double double_7 = num + 90.0 + num3;
                                        if (num4 == 0.0)
                                        {
                                            double_7 = 0.0;
                                        }
                                        if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            double_7 = num - 90.0 - num3;
                                        }
                                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num4, double_7, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        if (double_4 != 0.0 && double_2 != 0.0)
                                        {
                                            double num28 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                            UnitPoint unitPoint8 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_2, bool0: false);
                                            double double_6 = num - num28 + 180.0;
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                double_6 = num - 180.0 + num28;
                                            }
                                            leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint8, double_2, double_6, bool0: true);
                                            leadPoint_0.LeadInArcCenterPoint = unitPoint8;
                                        }
                                        else
                                        {
                                            leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double double_6 = num + 90.0 - num2;
                                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, double_1, double_6, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_3 != 0.0 && double_5 != 0.0)
                                        {
                                            double num29 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                            UnitPoint unitPoint9 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_3, bool0: false);
                                            double double_7 = num + num29 + 180.0;
                                            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                double_7 = num + 180.0 - num29;
                                            }
                                            if (num4 == 0.0)
                                            {
                                                double_7 = 0.0;
                                            }
                                            leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint9, double_3, double_7, bool0: true);
                                            leadPoint_0.LeadOutArcCenterPoint = unitPoint9;
                                        }
                                        else
                                        {
                                            leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                                            leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double double_7 = num - 90.0 + num3;
                                        if (num4 == 0.0)
                                        {
                                            double_7 = 0.0;
                                        }
                                        leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, num4, double_7, bool0: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                                }
                                flag17 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0);
                                if (!flag17 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag17 = true;
                                    }
                                }
                                if (flag17)
                                {
                                    double num30 = num + 180.0;
                                    CommonEnums.EArc3PDirection direction2 = bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                    CurveParameter curveParameter2 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num, num30)
                                    {
                                        Direction = direction2,
                                        IsGenerated = circleParameter2.IsGenerated,
                                        IsConvertedToNormal = circleParameter2.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel),
                                        IsLastCut = circleParameter2.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam = curveParameter2;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                    CurveParameter curveParameter3 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num30, num)
                                    {
                                        Direction = direction2,
                                        IsGenerated = circleParameter2.IsGenerated,
                                        IsConvertedToNormal = circleParameter2.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel),
                                        IsLastCut = circleParameter2.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam2 = curveParameter3;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                                    flag4 = true;
                                }
                                goto IL_2ba0;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints3 = drawObject5.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int num45 = 0; num45 < polylinePoints3.Length - 1; num45++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints3[num45], polylinePoints3[num45 + 1], unitPoint_0, double_0))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints3[num45], polylinePoints3[num45 + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints3[num45], polylinePoints3[num45 + 1], unitPoint_0, bool0: false);
                                        count2 = num45;
                                        break;
                                    }
                                }
                                double double_6;
                                double double_7;
                                if (bool_0)
                                {
                                    double_6 = 180.0 + num - num2;
                                    double_7 = num + num3;
                                }
                                else
                                {
                                    double_6 = 180.0 + num - num2;
                                    double_7 = num + num3;
                                }
                                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_4, double_6, bool0: true);
                                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_5, double_7, bool0: true);
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                                }
                                flag17 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0);
                                if (!flag17)
                                {
                                    leadPoint_0.LeadInPoint = PointAtOppositeAngle(unitPoint, double_4, double_6);
                                    leadPoint_0.LeadOutPoint = PointAtOppositeAngle(unitPoint, double_5, double_7);
                                    flag17 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0);
                                }
                                if (!flag17 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag17 = true;
                                    }
                                }
                                if (flag17)
                                {
                                    List<UnitPoint> list4 = [unitPoint, .. polylinePoints3.Skip(count2)];
                                    UnitPoint[] P = [.. list4];
                                    PolyLineParameter shapeParam3 = new(ref P);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, shapeParam3));
                                    list4.Clear();
                                    list4.AddRange(polylinePoints3.Take(count2));
                                    list4.Add(unitPoint);
                                    P = [.. list4];
                                    shapeParam3 = new PolyLineParameter(ref P);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, shapeParam3));
                                    flag4 = true;
                                }
                                goto IL_2ba0;
                            }
                        case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                            {
                                EllipseTool? ellipseTool = ellipse;
                                CommonEnums.EArc3PDirection eArc3PDirection_ = bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint_0);
                                double num15 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                                num15 += CommonConstants.MMScan;
                                List<IDrawObject> list2 = [];
                                list2 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                                list2 = ShapeHelper.ArrangeShapesInContinuousOrder(list2, eArc3PDirection_);
                                LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list2, num15, ellipseTool.EllipseParam.CenterPoint, num);
                                if (ellipsePolyLineAtAngle != null)
                                {
                                    IDrawObject drawObject6 = ellipsePolyLineAtAngle;
                                    int num16 = list2.IndexOf(ellipsePolyLineAtAngle);
                                    if (num16 != -1)
                                    {
                                        num16 = (num16 == 0) ? (list2.Count - 1) : (num16 - 1);
                                        drawObject6 = list2[num16];
                                    }
                                    leadPoint_0.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                    UnitPoint unitPoint_4 = drawObject6.ShapeParam.Points[0];
                                    UnitPoint unitPoint_5 = drawObject6.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(unitPoint_4, unitPoint_5);
                                    if (bool_0)
                                    {
                                        if (flag7)
                                        {
                                            if (double_4 != 0.0 && double_2 != 0.0)
                                            {
                                                double num17 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_2, bool0: false);
                                                double num18 = LineHelper.LineAngle(unitPoint2, leadPoint_0.LiloPointOnShape);
                                                double double_6 = num18 - num17;
                                                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, double_6, bool0: true);
                                                leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                                            }
                                            else
                                            {
                                                leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                                                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                            }
                                        }
                                        if (leadPoint_0.IsLeadOutAsArcSelected)
                                        {
                                            if (double_3 != 0.0 && double_5 != 0.0)
                                            {
                                                double num19 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_3, bool0: false);
                                                double num20 = LineHelper.LineAngle(unitPoint3, leadPoint_0.LiloPointOnShape);
                                                double double_7 = num20 + num19;
                                                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_3, double_7, bool0: true);
                                                leadPoint_0.LeadOutArcCenterPoint = unitPoint3;
                                            }
                                            else
                                            {
                                                leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                                                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (flag9)
                                        {
                                            if (double_4 != 0.0 && double_2 != 0.0)
                                            {
                                                double num21 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_2, bool0: false);
                                                double num22 = LineHelper.LineAngle(unitPoint4, leadPoint_0.LiloPointOnShape);
                                                double double_6 = num22 - num21;
                                                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, double_6, bool0: true);
                                                leadPoint_0.LeadInArcCenterPoint = unitPoint4;
                                            }
                                            else
                                            {
                                                leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                                                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                            }
                                        }
                                        if (flag10)
                                        {
                                            if (double_3 != 0.0 && double_5 != 0.0)
                                            {
                                                double num23 = double_5 / (Math.PI * 2.0 * double_3) * 360.0;
                                                UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_3, bool0: false);
                                                double num24 = LineHelper.LineAngle(unitPoint5, leadPoint_0.LiloPointOnShape);
                                                double double_7 = num24 + num23;
                                                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint5, double_3, double_7, bool0: true);
                                                leadPoint_0.LeadOutArcCenterPoint = unitPoint5;
                                            }
                                            else
                                            {
                                                leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                                                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                                    }
                                    flag17 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_0, bool_0);
                                    if (!flag17 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag17 = true;
                                        }
                                    }
                                    if (flag17)
                                    {
                                        int num25 = list2.IndexOf(ellipsePolyLineAtAngle);
                                        list.Add(ellipsePolyLineAtAngle);
                                        if (num25 != list2.Count - 1)
                                        {
                                            list.AddRange(list2.Skip(num25 + 1));
                                        }
                                        if (num25 > 0)
                                        {
                                            list.AddRange(list2.Take(num25));
                                        }
                                    }
                                    goto IL_2ba0;
                                }
                                return false;
                            }
                        IL_2ba0:
                            if (flag17)
                            {
                                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                                switch (drawObject5.ObjectType)
                                {
                                    case CommonEnums.EShape.Line or CommonEnums.EShape.Arc or
                                        CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or
                                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                                        CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                                        CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or
                                        CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                                        CommonEnums.EShape.RectangleUsingHeightWidth or
                                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                                        CommonEnums.EShape.LineUsingInputDialog or
                                        CommonEnums.EShape.CircleUsingInputDialog or
                                        CommonEnums.EShape.PolygonUsingInputDialog or
                                        CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                                        CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                                        CommonEnums.EShape.CommonCutLeadGuide or
                                        CommonEnums.EShape.CommonCutLeadDirectionGuide or
                                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                                        CommonEnums.EShape.TextMark:
                                    default:
                                        if (flag4)
                                        {
                                            closeShapeTool.CloseShapeParam.DrawingObjects.Add(list[0]);
                                            if (num11 != list_.Count - 1)
                                            {
                                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Skip(num11 + 1));
                                            }
                                            if (num11 > 0)
                                            {
                                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Take(num11));
                                            }
                                            closeShapeTool.CloseShapeParam.DrawingObjects.Add(list[1]);
                                        }
                                        else
                                        {
                                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Skip(num11));
                                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Take(num11));
                                        }
                                        break;
                                    case CommonEnums.EShape.Ellipse:
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                        break;
                                    case CommonEnums.EShape.Circle:
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                        break;
                                }
                                leadPoint_0.DrawObjects.Clear();
                                leadPoint_0.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                                if (flag16)
                                {
                                    List<IDrawObject>? list3 = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint_0.DrawObjects, leadPoint_0.CuttingDirection, bool2: true, bool3: false);
                                    if (list3 == null)
                                    {
                                        flag17 = false;
                                    }
                                    if (flag17 && list3 != null)
                                    {
                                        leadPoint_0.DrawObjects.Clear();
                                        leadPoint_0.DrawObjects.AddRange(list3);
                                        flag17 = LeadStrategyHelper.TryApplyLeadBevels(leadPoint_0);
                                    }
                                    if (!flag17)
                                    {
                                        return false;
                                    }
                                }
                                if (LeadHelper.HasLeadInPoint(leadPoint_0))
                                {
                                    LeadHelper.SetPiercingHoleForLead(leadPoint_0, num12, configuration.IsLaserMachine);
                                }
                                if (leadPoint_0.IsGeneratedBasedOnNewStrategy)
                                {
                                    leadPoint_0.IsGeneratedBasedOnNewStrategy = false;
                                }
                            }
                            if (bool_0 || updateLeadPointInput_0 == null || !updateLeadPointInput_0.RequireOldLeadPoint().IsGeneratedBasedOnNewStrategy || flag17 || flag13)
                            {
                                if (flag17 && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(leadPoint_0);
                                }
                                return flag17;
                            }
                            goto end_IL_14ae;
                    }
                    continue;
                end_IL_14ae:
                    break;
                }
                flag13 = true;
            }
            if (updateLeadPointInput_0 is null)
            {
                return false;
            }
            LeadPoint? leadPoint5 = LeadPointFactory.RecreateInnerCloseShapeLead(updateLeadPointInput_0);
            if (leadPoint5 == null)
            {
                return false;
            }
            LeadHelper.CopyLeadValues(ref leadPoint_0, leadPoint5);
            return true;
        }

        private static UnitPoint PointAtOppositeAngle(UnitPoint unitPoint_0, double double_0, double double_1)
        {
            return CircleHelper.PointOnCircle(unitPoint_0, double_0, 180.0 + double_1, bool0: true);
        }

    }
}
