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

        protected CloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool bool0, double hitWidth)
            : this((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).RequireOldLeadPoint())
        {
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = updateLeadPointInput0.RequireTargetCloseShape();
            UnitPoint mousePoint = updateLeadPointInput0.MousePoint;
            List<CAMShapeTool> nestedShapes = updateLeadPointInput0.NestedShapesOrEmpty;
            CamShape = targetCamShape;
            IsOuterLead = !bool0;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            if (TryPlaceValidManualLead(this, closeShapeTool, ref mousePoint, bool0, hitWidth, null, updateLeadPointInput0))
            {
                if ((updateLeadPointInput0.IsValid.HasValue && updateLeadPointInput0.IsValid.Value) || !updateLeadPointInput0.IsAllowedToValidate)
                {
                    return;
                }
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(this, nestedShapes) && updateLeadPointInput0.WarnIntersectionAction != null)
                {
                    _ = updateLeadPointInput0.WarnIntersectionAction();
                    if (!LeadPartCheckState.AllowPiercingOverlap)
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

        protected CloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput0, bool bool0, double hitWidth)
            : this((newLeadPointManuallyInput0 ?? throw new ArgumentNullException(nameof(newLeadPointManuallyInput0))).GetLeadSettings(), bool0)
        {
            CAMShapeTool targetCamShape = newLeadPointManuallyInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointManuallyInput0.RequireTargetCloseShape();
            UnitPoint mousePoint = newLeadPointManuallyInput0.MousePoint;
            List<CAMShapeTool> nestedShapes = newLeadPointManuallyInput0.NestedShapesOrEmpty;
            CamShape = targetCamShape;
            IsOuterLead = !bool0;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            if (TryPlaceValidManualLead(this, closeShapeTool, ref mousePoint, bool0, hitWidth, newLeadPointManuallyInput0))
            {
                if ((newLeadPointManuallyInput0.IsValid.HasValue && newLeadPointManuallyInput0.IsValid.Value) || !newLeadPointManuallyInput0.IsAllowedToValidate)
                {
                    return;
                }
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(this, nestedShapes) && newLeadPointManuallyInput0.WarnIntersectionAction != null)
                {
                    _ = newLeadPointManuallyInput0.WarnIntersectionAction();
                    if (!LeadPartCheckState.AllowPiercingOverlap)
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

        private static bool TryPlaceValidManualLead(LeadPoint leadPoint4, CloseShapeTool contour, ref UnitPoint liloPointOnShape, bool flag15, double hitWidth, NewLeadPointManuallyInput? newLeadPointManuallyInput = null, UpdateLeadPointInput? updateLeadPointInput = null)
        {
            bool flag = contour.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            bool isAllowedToValidate = true;
            Func<bool>? func = null;
            if (newLeadPointManuallyInput != null)
            {
                isAllowedToValidate = newLeadPointManuallyInput.IsAllowedToValidate;
                func = newLeadPointManuallyInput.WarnIntersectionAction;
            }
            else if (updateLeadPointInput != null)
            {
                isAllowedToValidate = updateLeadPointInput.IsAllowedToValidate;
                func = updateLeadPointInput.WarnIntersectionAction;
            }
            List<IDrawObject> drawObjects = leadPoint4.DrawObjects;
            bool flag3 = leadPoint4.DrawObjects.Any(drawObject8 => drawObject8.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> list = [];
            bool flag4 = false;
            bool isLastCutApplied = false;
            if (flag15 && updateLeadPointInput != null && updateLeadPointInput.OldLeadPoint != null)
            {
                isLastCutApplied = LastCutEdgeHelper.IsLastCutApplied(updateLeadPointInput.RequireOldLeadPoint().DrawObjects);
            }
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(shapesToLinesAndCurves, [CommonEnums.EOperationMode.Loop]);
            bool flag6 = false;
            if (flag15 && direction == CommonEnums.EArc3PDirection.kCW)
            {
                flag6 = true;
            }
            else if (!flag15 && direction == CommonEnums.EArc3PDirection.kCCW)
            {
                flag6 = true;
            }
            if (flag6)
            {
                ShapeHelper.ReverseShapes(ref shapesToLinesAndCurves);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)contour.Clone();
            closeShapeTool.Id = contour.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(shapesToLinesAndCurves);
            double leadInAngle = leadPoint4.LeadInAngle;
            double leadOutAngle = leadPoint4.LeadOutAngle;
            double leadInLength = leadPoint4.LeadInLength;
            double num4 = leadPoint4.LeadOutLength;
            double leadInRadius = leadPoint4.LeadInRadius;
            double leadOutRadius = leadPoint4.LeadOutRadius;
            double leadInLength2 = leadPoint4.LeadInLength;
            double leadOutLength = leadPoint4.LeadOutLength;
            bool flag7 = leadPoint4.IsLeadInAsArcSelected;
            bool flag8 = leadPoint4.IsLeadOutAsArcSelected;
            bool flag9 = leadPoint4.IsLeadInAsArcSelected;
            bool flag10 = leadPoint4.IsLeadOutAsArcSelected;
            leadPoint4.CuttingDirection = CommonEnums.ERotationDirection.CCW;
            if (!flag15)
            {
                leadPoint4.CuttingDirection = CommonEnums.ERotationDirection.CW;
            }
            if (leadPoint4.IsModified)
            {
                if (leadPoint4.LeadInObject != null)
                {
                    switch (leadPoint4.RequireLeadInObject().ObjectType)
                    {
                        case CommonEnums.EShape.Line:
                            {
                                LineParameter? lineParameter = leadPoint4.RequireLeadInObject().ShapeParam as LineParameter;
                                leadInLength = (lineParameter ?? throw new UnreachableException("lineParameter has no value.")).Length;
                                IDrawObject? drawObject = null;
                                for (int index = 0; index < shapesToLinesAndCurves.Count; index++)
                                {
                                    bool flag11 = false;
                                    IDrawObject otherDrawObject = shapesToLinesAndCurves[index];
                                    UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                                    for (int num6 = 0; num6 < polylinePoints.Length - 1; num6++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints[num6], polylinePoints[num6 + 1], leadPoint4.LiloPointOnShape, hitWidth))
                                        {
                                            drawObject = otherDrawObject;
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
                                    leadInAngle = num7;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter arcParameter = (ArcParameter)leadPoint4.RequireLeadInObject().ShapeParam;
                                double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                                leadInRadius = arcParameter.Radius;
                                leadInLength2 = arcLenght;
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
                if (leadPoint4.LeadOutObject != null)
                {
                    switch (leadPoint4.RequireLeadOutObject().ObjectType)
                    {
                        case CommonEnums.EShape.Line:
                            {
                                LineParameter? otherLineParameter = leadPoint4.RequireLeadOutObject().ShapeParam as LineParameter;
                                num4 = (otherLineParameter ?? throw new UnreachableException("lineParameter2 has no value.")).Length;
                                IDrawObject? thirdDrawObject = null;
                                for (int num8 = 0; num8 < shapesToLinesAndCurves.Count; num8++)
                                {
                                    bool flag12 = false;
                                    IDrawObject fourthDrawObject = shapesToLinesAndCurves[num8];
                                    UnitPoint[] polylinePoints2 = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                                    for (int num9 = 0; num9 < polylinePoints2.Length - 1; num9++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints2[num9], polylinePoints2[num9 + 1], leadPoint4.LiloPointOnShape, hitWidth))
                                        {
                                            thirdDrawObject = fourthDrawObject;
                                            flag12 = true;
                                            break;
                                        }
                                    }
                                    if (flag12)
                                    {
                                        break;
                                    }
                                }
                                if (thirdDrawObject != null && thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                                {
                                    double angle2 = ((LineParameter)thirdDrawObject.ShapeParam).Angle;
                                    double num10 = 0.0 - angle2 + otherLineParameter.Angle;
                                    leadOutAngle = num10;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter arcParameter2 = (ArcParameter)leadPoint4.RequireLeadOutObject().ShapeParam;
                                double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                                leadOutRadius = arcParameter2.Radius;
                                leadOutLength = arcLenght2;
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
            int shapeIndexAtPoint = -1;
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(shapesToLinesAndCurves, liloPointOnShape, hitWidth);
            if (tuple == null)
            {
                return false;
            }
            shapeIndexAtPoint = tuple.Item1;
            drawObject5 = tuple.Item2;
            if (drawObject5 == null)
            {
                return false;
            }
            Configuration configuration = updateLeadPointInput?.Configuration
                ?? newLeadPointManuallyInput?.Configuration
                ?? throw new InvalidOperationException("The lead input has no configuration.");
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, !flag15);
            CommonEnums.EShape eShape = ShapeHelper.DetectShapeType(shapesToLinesAndCurves);
            _ = ShapeHelper.GetShapeReferencePoint(eShape, shapesToLinesAndCurves);
            bool flag13 = false;
            while (true)
            {
                if (!flag15)
                {
                    bool flag14 = false;
                    if (flag3)
                    {
                        OuterCloseShapeLeadPoint.HitWidth = hitWidth;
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
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(liloPointOnShape, loopDetails2, hitWidth);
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
                    if (newLeadPointManuallyInput != null)
                    {
                        UnitPoint otherUnitPoint = UnitPoint.Empty;
                        if (!flag && (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, liloPointOnShape, hitWidth, ref otherUnitPoint) || flag14))
                        {
                            if (otherUnitPoint == UnitPoint.Empty && flag14)
                            {
                                otherUnitPoint = liloPointOnShape;
                            }
                            LeadPoint? leadPoint = LeadPointFactory.CreateOuterCloseShapeLeadAt(newLeadPointManuallyInput, shapeIndexAtPoint, otherUnitPoint);
                            if (leadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint4, leadPoint);
                                return true;
                            }
                        }
                    }
                    if (updateLeadPointInput != null)
                    {
                        UnitPoint thirdUnitPoint = UnitPoint.Empty;
                        if (!flag && (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, liloPointOnShape, hitWidth, ref thirdUnitPoint) || flag14))
                        {
                            if (thirdUnitPoint == UnitPoint.Empty && flag14)
                            {
                                thirdUnitPoint = liloPointOnShape;
                            }
                            LeadPoint? secondLeadPoint = LeadPointFactory.RecreateOuterCloseShapeLeadAt(updateLeadPointInput, shapeIndexAtPoint, thirdUnitPoint, hitWidth);
                            if (secondLeadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint4, secondLeadPoint);
                                return true;
                            }
                        }
                    }
                    if (updateLeadPointInput != null && updateLeadPointInput.RequireOldLeadPoint().IsGeneratedBasedOnNewStrategy)
                    {
                        if (!leadPoint4.IsModified || updateLeadPointInput.RequireOldLeadPoint().IsGeneratedBasedOnNewStrategy)
                        {
                            if (!flag13)
                            {
                                LeadHelper.ApplyLeadSettings(ref leadPoint4, updateLeadPointInput.Configuration.DefaultLeadSettings);
                            }
                            else
                            {
                                LeadHelper.ApplyLeadSettings(ref leadPoint4, updateLeadPointInput.Configuration.AlternativeLeadSettings);
                            }
                        }
                        leadPoint4.CuttingDirection = CommonEnums.ERotationDirection.CW;
                        leadInAngle = leadPoint4.LeadInAngle;
                        leadOutAngle = leadPoint4.LeadOutAngle;
                        leadInLength = leadPoint4.LeadInLength;
                        num4 = leadPoint4.LeadOutLength;
                        leadInRadius = leadPoint4.LeadInRadius;
                        leadOutRadius = leadPoint4.LeadOutRadius;
                        leadInLength2 = leadPoint4.LeadInLength;
                        leadOutLength = leadPoint4.LeadOutLength;
                        flag7 = leadPoint4.IsLeadInAsArcSelected;
                        flag8 = leadPoint4.IsLeadOutAsArcSelected;
                        flag9 = leadPoint4.IsLeadInAsArcSelected;
                        flag10 = leadPoint4.IsLeadOutAsArcSelected;
                    }
                }
                if (!flag15)
                {
                    if (drawObject5.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                    if ((!leadPoint4.IsModified || (updateLeadPointInput ?? throw new UnreachableException("updateLeadPointInput has no value.")).OldLeadPoint?.IsGeneratedBasedOnNewStrategy == true) && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                    {
                        flag9 = true;
                        flag10 = true;
                        leadPoint4.IsLeadInAsArcSelected = true;
                        leadPoint4.IsLeadOutAsArcSelected = true;
                        if (!flag13)
                        {
                            if (drawObject5.ObjectType == CommonEnums.EShape.Circle)
                            {
                                leadInRadius = 2.0 * cuttingOffset;
                                leadInLength2 = leadInRadius * 2.0 * 3.14 / 2.0;
                                leadOutRadius = 2.0 * cuttingOffset;
                                leadOutLength = leadOutRadius * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                leadInRadius = 3.0 * cuttingOffset;
                                leadInLength2 = leadInRadius * 2.0 * 3.14 / 5.0;
                                leadOutRadius = 3.0 * cuttingOffset;
                                leadOutLength = 1.5 * cuttingOffset;
                            }
                            leadPoint4.LeadInRadius = leadInRadius;
                            leadPoint4.LeadOutRadius = leadOutRadius;
                            leadPoint4.LeadInLength = leadInLength2;
                            leadPoint4.LeadOutLength = leadOutLength;
                        }
                    }
                }
                if (flag15 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings && ShapeHelper.GetCollectionType(shapesToLinesAndCurves, flag9: true) == CommonEnums.DrawingObjectCollectionType.OnlyLines)
                {
                    UnitPoint fourthUnitPoint = UnitPoint.Empty;
                    if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, liloPointOnShape, hitWidth, ref fourthUnitPoint))
                    {
                        if (fourthUnitPoint == UnitPoint.Empty)
                        {
                            fourthUnitPoint = liloPointOnShape;
                        }
                        if (newLeadPointManuallyInput != null)
                        {
                            LeadPoint? innerCloseShapeLeadAt = LeadPointFactory.CreateInnerCloseShapeLeadAt(newLeadPointManuallyInput, shapeIndexAtPoint, fourthUnitPoint);
                            if (innerCloseShapeLeadAt != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint4, innerCloseShapeLeadAt);
                                leadPoint4.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                        if (updateLeadPointInput != null)
                        {
                            LeadPoint? otherSecondLeadPoint = LeadPointFactory.RecreateInnerCloseShapeLeadAt(updateLeadPointInput, shapeIndexAtPoint, fourthUnitPoint);
                            if (otherSecondLeadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint4, otherSecondLeadPoint);
                                leadPoint4.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                    }
                }
                if (flag15 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                {
                    flag7 = true;
                    flag8 = true;
                    leadPoint4.IsLeadInAsArcSelected = true;
                    leadPoint4.IsLeadOutAsArcSelected = true;
                    flag8 = false;
                    leadPoint4.IsLeadOutAsArcSelected = false;
                    if (!leadPoint4.IsModified && !flag13)
                    {
                        leadInRadius = 3.0 * cuttingOffset;
                        leadInLength2 = leadInRadius * 2.0 * 3.14 / 5.0;
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Side;
                        if (newLeadPointManuallyInput != null)
                        {
                            bevelCuttingType = newLeadPointManuallyInput.BevelType;
                        }
                        if (updateLeadPointInput != null)
                        {
                            bevelCuttingType = updateLeadPointInput.BevelType;
                        }
                        if (bevelCuttingType != BevelCuttingType.Side)
                        {
                            leadOutLength = 0.0;
                            leadOutRadius = 0.0;
                        }
                        else
                        {
                            flag8 = false;
                            leadPoint4.IsLeadOutAsArcSelected = false;
                            leadOutLength = CommonConstants.MMScan;
                            leadOutRadius = leadOutLength;
                            num4 = leadOutLength;
                        }
                        leadPoint4.LeadInRadius = leadInRadius;
                        leadPoint4.LeadOutRadius = leadOutRadius;
                        leadPoint4.LeadInLength = leadInLength2;
                        leadPoint4.LeadOutLength = leadOutLength;
                        if (configuration.IsLaserMachine)
                        {
                            LeadStrategyHelper.ResetValues(ref leadOutLength, ref leadOutRadius);
                            LeadStrategyHelper.ResetLeadOut(leadPoint4);
                        }
                        if (drawObject5.ObjectType == CommonEnums.EShape.Circle)
                        {
                            if (!configuration.UseManualLeadInLeadOutSettings && !leadPoint4.IsModified)
                            {
                                CircleParameter circleParameter = (CircleParameter)drawObject5.ShapeParam;
                                double radius = circleParameter.Radius;
                                double num13 = radius * 2.0;
                                if (configuration.IsLaserMachine)
                                {
                                    if (num13 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        leadInRadius = radius / 2.0;
                                        leadInLength2 = Math.PI * 2.0 * leadInRadius / 2.0;
                                        leadPoint4.LeadInRadius = leadInRadius;
                                        leadPoint4.LeadInLength = leadInLength2;
                                    }
                                }
                                else if (num13.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    leadInRadius = num13 / 4.0;
                                    leadInLength2 = 0.79 * num13;
                                    leadPoint4.LeadInRadius = leadInRadius;
                                    leadPoint4.LeadInLength = leadInLength2;
                                }
                            }
                        }
                        else if (drawObject5.ObjectType == CommonEnums.EShape.Curve && !configuration.UseManualLeadInLeadOutSettings && !leadPoint4.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject5.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double num14 = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (num14 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength2 = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint4.LeadInRadius = leadInRadius;
                                    leadPoint4.LeadInLength = leadInLength2;
                                }
                            }
                            else if (num14.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num14 / 4.0;
                                leadInLength2 = 0.79 * num14;
                                leadPoint4.LeadInRadius = leadInRadius;
                                leadPoint4.LeadInLength = leadInLength2;
                            }
                        }
                        Configuration configuration2 = Configuration.GetConfiguration();
                        if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero(configuration2.MachineId, configuration2.MaterialId, configuration2.MaterialTypeId, configuration2.MaterialThicknessId))
                        {
                            leadOutLength = 0.0;
                            leadOutRadius = 0.0;
                            num4 = 0.0;
                            leadPoint4.LeadOutRadius = leadOutRadius;
                            leadPoint4.LeadOutLength = leadOutLength;
                        }
                    }
                }
                if (isLastCutApplied)
                {
                    break;
                }
                bool isSideAndBevelTransitionApplicable = false;
                bool hasSideAndBevelTransition = false;
                if (!flag15)
                {
                    hasSideAndBevelTransition = HasSideAndBevelTransition(contour);
                }
                if (hasSideAndBevelTransition)
                {
                    isSideAndBevelTransitionApplicable = IsSideAndBevelTransitionApplicable(drawObject5);
                }
                if (isSideAndBevelTransitionApplicable)
                {
                    if (flag15)
                    {
                        flag7 = false;
                        flag8 = false;
                        leadPoint4.IsLeadInAsArcSelected = false;
                        leadPoint4.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        flag9 = false;
                        flag10 = false;
                        leadPoint4.IsLeadInAsArcSelected = false;
                        leadPoint4.IsLeadOutAsArcSelected = false;
                        leadInAngle = 90.0;
                        leadOutAngle = 45.0;
                    }
                }
                while (true)
                {
                    bool isValidLeadInOutPoints;
                    switch (drawObject5)
                    {
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                UnitPoint firstSecondUnitPoint = drawObject5.ShapeParam.Points[0];
                                UnitPoint secondSecondUnitPoint = drawObject5.ShapeParam.Points[1];
                                unitPoint = LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref firstSecondUnitPoint, ref secondSecondUnitPoint, ref liloPointOnShape, bool0: false);
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(secondSecondUnitPoint.X, 0.01) && unitPoint.Y.AbsoluteEqualsInPrecision(secondSecondUnitPoint.Y, 0.01))
                                {
                                    if (shapeIndexAtPoint == shapesToLinesAndCurves.Count - 1)
                                    {
                                        shapeIndexAtPoint = 0;
                                        drawObject5 = shapesToLinesAndCurves[0];
                                    }
                                    else
                                    {
                                        shapeIndexAtPoint++;
                                        drawObject5 = shapesToLinesAndCurves[shapeIndexAtPoint];
                                    }
                                    continue;
                                }
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(firstSecondUnitPoint.X, 0.01) && unitPoint.Y.AbsoluteEqualsInPrecision(firstSecondUnitPoint.Y, 0.01))
                                {
                                    int count = shapesToLinesAndCurves.Count;
                                    IDrawObject drawObject7 = shapesToLinesAndCurves[shapeIndexAtPoint];
                                    IDrawObject drawObject2 = shapesToLinesAndCurves[(count + shapeIndexAtPoint - 1) % count];
                                    LineParameter thirdLineParameter = (LineParameter)drawObject7.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject7);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject2);
                                    leadPoint4.LiloPointOnShape = thirdLineParameter.StartPoint;
                                    if ((flag9 && !flag15) || (flag7 && flag15))
                                    {
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num35 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                            {
                                                leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), leadInRadius, bool0: false);
                                            }
                                            double num36 = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double value6 = num36 - num35;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                            {
                                                value6 = num36 + num35;
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, value6, bool0: true);
                                            leadPoint4.LeadInArcCenterPoint = leadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num37 = shapeAngle + 180.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, num37, bool0: true);
                                        if (!contour.IsLeadPointValid(leadPoint4.LeadInPoint, leadPoint4.IsOuterLead))
                                        {
                                            num37 += 180.0;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, num37, bool0: true);
                                        }
                                    }
                                    if ((flag10 && !flag15) || (flag8 && flag15))
                                    {
                                        if (flag10 && !flag15 && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                        else if (flag8 && flag15 && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num38 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadOutRadius, bool0: false);
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                            {
                                                leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 - 90.0), leadOutRadius, bool0: false);
                                            }
                                            double num39 = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double value7 = num39 + num38;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                            {
                                                value7 = num39 - num38;
                                            }
                                            if (num4 == 0.0)
                                            {
                                                value7 = 0.0;
                                            }
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, value7, bool0: true);
                                            leadPoint4.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double num40 = shapeAngle2 + leadOutAngle;
                                        if (num4 == 0.0)
                                        {
                                            num40 = 0.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, num40, bool0: true);
                                        if (!contour.IsLeadPointValid(leadPoint4.LeadOutPoint, leadPoint4.IsOuterLead))
                                        {
                                            num40 += 180.0;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, num40, bool0: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
                                    if (!isValidLeadInOutPoints && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.AllowPiercingOverlap)
                                        {
                                            isValidLeadInOutPoints = true;
                                        }
                                    }
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(firstSecondUnitPoint, secondSecondUnitPoint);
                                    leadPoint4.LiloPointOnShape = unitPoint;
                                    if ((flag9 && !flag15) || (flag7 && flag15))
                                    {
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num41 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, bool0: false);
                                            double num42 = LineHelper.LineAngle(otherLeadInArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double value8 = num42 - num41;
                                            if ((!flag15 && leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW) || (flag15 && leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW))
                                            {
                                                value8 = num42 + num41;
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, value8, bool0: true);
                                            leadPoint4.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double value9 = num + 180.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, value9, bool0: true);
                                        CloseShapeTool closeShape = contour;
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint4.DrawObjects]);
                                            if (closeShapeFromShapes != null)
                                            {
                                                closeShapeFromShapes.IsOuterShape = contour.IsOuterShape;
                                                closeShape = closeShapeFromShapes;
                                            }
                                        }
                                        if (!closeShape.IsLeadPointValid(leadPoint4.LeadInPoint, leadPoint4.IsOuterLead))
                                        {
                                            value9 += 180.0;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, value9, bool0: true);
                                        }
                                    }
                                    if ((flag10 && !flag15) || (flag8 && flag15))
                                    {
                                        if (flag10 && !flag15 && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                        else if (flag8 && flag15 && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num43 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, bool0: false);
                                            double num44 = LineHelper.LineAngle(otherLeadOutArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double value10 = num44 + num43;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                            {
                                                value10 = num44 - num43;
                                            }
                                            if (leadOutRadius == 0.0)
                                            {
                                                value10 = 0.0;
                                            }
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, value10, bool0: true);
                                            leadPoint4.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double value11 = num + leadOutAngle;
                                        if (!leadPoint4.IsModified && leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                        {
                                            value11 = num - leadOutAngle;
                                        }
                                        if (num4 == 0.0)
                                        {
                                            value11 = 0.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, value11, bool0: true);
                                        CloseShapeTool otherCloseShape = contour;
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool? otherCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint4.DrawObjects]);
                                            if (otherCloseShapeFromShapes != null)
                                            {
                                                otherCloseShapeFromShapes.IsOuterShape = contour.IsOuterShape;
                                                otherCloseShape = otherCloseShapeFromShapes;
                                            }
                                        }
                                        if (!otherCloseShape.IsLeadPointValid(leadPoint4.LeadOutPoint, leadPoint4.IsOuterLead))
                                        {
                                            value11 += 180.0;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, value11, bool0: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
                                    if (!isValidLeadInOutPoints && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.AllowPiercingOverlap)
                                        {
                                            isValidLeadInOutPoints = true;
                                        }
                                    }
                                    if (isValidLeadInOutPoints)
                                    {
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, secondSecondUnitPoint)
                                        {
                                            IsGenerated = drawObject5.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject5.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject5.ShapeParam.Bevel),
                                            IsLastCut = drawObject5.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstSecondUnitPoint, unitPoint)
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
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Curve }:
                            {
                                bool flag18 = false;
                                CurveTool curveTool = (CurveTool)drawObject5;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, liloPointOnShape, 0.0001);
                                bool flag19;
                                if (!(flag19 = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, hitWidth)))
                                {
                                    flag19 = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, 0.01) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, 0.01);
                                }
                                if (flag19)
                                {
                                    if (shapeIndexAtPoint == shapesToLinesAndCurves.Count - 1)
                                    {
                                        shapeIndexAtPoint = 0;
                                        drawObject5 = shapesToLinesAndCurves[0];
                                    }
                                    else
                                    {
                                        shapeIndexAtPoint++;
                                        drawObject5 = shapesToLinesAndCurves[shapeIndexAtPoint];
                                    }
                                    continue;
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
                                leadPoint4.LiloPointOnShape = unitPoint;
                                if (flag15)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint4.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            LeadStrategyHelper.GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref leadInRadius, ref leadInLength2);
                                            leadPoint4.LeadInRadius = leadInRadius;
                                            leadPoint4.LeadInLength = leadInLength2;
                                        }
                                        bool isCurveCenterPointInsideShape = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num31 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCurveCenterPointInsideShape ? (num + 180.0) : num), leadInRadius, bool0: false);
                                            double value12 = isCurveCenterPointInsideShape ? (num - num31) : (num + 180.0 - num31);
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                value12 = isCurveCenterPointInsideShape ? (num + num31) : (num + 180.0 + num31);
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, value12, bool0: true);
                                            leadPoint4.LeadInArcCenterPoint = thirdLeadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool? thirdCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint4.DrawObjects]);
                                            if (thirdCloseShapeFromShapes != null)
                                            {
                                                thirdCloseShapeFromShapes.IsOuterShape = contour.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double value13 = num - 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            value13 += 180.0;
                                        }
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, value13, bool0: true);
                                    }
                                    if (flag8)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            CloseShapeTool thirdCloseShape = closeShapeTool;
                                            if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                            {
                                                CloseShapeTool? fourthCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint4.DrawObjects]);
                                                if (fourthCloseShapeFromShapes != null)
                                                {
                                                    fourthCloseShapeFromShapes.IsOuterShape = contour.IsOuterShape;
                                                    thirdCloseShape = fourthCloseShapeFromShapes;
                                                }
                                            }
                                            bool flag21 = ArcHelper.IsCurveCenterPointInsideShape(thirdCloseShape, curveTool);
                                            double num32 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint thirdLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag21 ? (num + 180.0) : num), leadOutRadius, bool0: false);
                                            double value14 = flag21 ? (num + num32) : (num + 180.0 + num32);
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(thirdLeadOutArcCenterPoint, leadOutRadius, value14, bool0: true);
                                            leadPoint4.LeadOutArcCenterPoint = thirdLeadOutArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double value15 = num + 90.0 + leadOutAngle;
                                        if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            value15 = num - 90.0 - leadOutAngle;
                                        }
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            value15 += 180.0;
                                        }
                                        if (num4 == 0.0)
                                        {
                                            value15 = 0.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, value15, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        bool flag22 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num33 = leadInLength2 * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                            UnitPoint fourthLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag22 ? num : (num + 180.0)), leadInRadius, bool0: false);
                                            double value16 = flag22 ? (num + 180.0 - num33) : (num - num33);
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                value16 = flag22 ? (num + num33 + 180.0) : (num + num33);
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(fourthLeadInArcCenterPoint, leadInRadius, value16, bool0: true);
                                            leadPoint4.LeadInArcCenterPoint = fourthLeadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength2 * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                        }
                                        double value17 = num + 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            value17 += 180.0;
                                        }
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, value17, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            bool flag23 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                            double num34 = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                            UnitPoint fourthLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag23 ? num : (num + 180.0)), leadOutRadius, bool0: false);
                                            double value18 = flag23 ? (num + 180.0 + num34) : (num + num34);
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                value18 = flag23 ? (num - num34 + 180.0) : (num - num34);
                                            }
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(fourthLeadOutArcCenterPoint, leadOutRadius, value18, bool0: true);
                                            leadPoint4.LeadOutArcCenterPoint = fourthLeadOutArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                        }
                                        double value19 = num - 90.0 + leadOutAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            value19 += 180.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, value19, bool0: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
                                if (!isValidLeadInOutPoints && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.AllowPiercingOverlap)
                                    {
                                        isValidLeadInOutPoints = true;
                                    }
                                }
                                if (isValidLeadInOutPoints && !flag18)
                                {
                                    CurveParameter otherCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, leadPoint4.LiloPointOnShape, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter otherShapeParam = otherCurveParameter;
                                    CurveParameter thirdCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, leadPoint4.LiloPointOnShape, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter thirdShapeParam = thirdCurveParameter;
                                    if (Math.Abs(otherShapeParam.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle) || Math.Abs(thirdShapeParam.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle))
                                    {
                                        if (shapeIndexAtPoint == shapesToLinesAndCurves.Count - 1)
                                        {
                                            shapeIndexAtPoint = 0;
                                            drawObject5 = shapesToLinesAndCurves[0];
                                        }
                                        else
                                        {
                                            shapeIndexAtPoint++;
                                            drawObject5 = shapesToLinesAndCurves[shapeIndexAtPoint];
                                        }
                                        continue;
                                    }
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam));
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdShapeParam));
                                    flag4 = true;
                                }
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Circle }:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject5.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, liloPointOnShape, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint4.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, bool0: true);
                                if (flag15)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint4.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            LeadStrategyHelper.GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref leadInRadius, ref leadInLength2);
                                            leadPoint4.LeadInRadius = leadInRadius;
                                            leadPoint4.LeadInLength = leadInLength2;
                                        }
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num26 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint unitPoint6 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadInRadius, bool0: false);
                                            double value20 = num - num26;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                value20 = num + num26;
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint6, leadInRadius, value20, bool0: true);
                                            leadPoint4.LeadInArcCenterPoint = unitPoint6;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !flag13 && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double value21 = num - 90.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, value21, bool0: true);
                                    }
                                    if (leadPoint4.IsLeadOutAsArcSelected)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double num27 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint unitPoint7 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadOutRadius, bool0: false);
                                            double value22 = num + num27;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint7, leadOutRadius, value22, bool0: true);
                                            leadPoint4.LeadOutArcCenterPoint = unitPoint7;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double value23 = num + 90.0 + leadOutAngle;
                                        if (num4 == 0.0)
                                        {
                                            value23 = 0.0;
                                        }
                                        if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            value23 = num - 90.0 - leadOutAngle;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, value23, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num28 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint unitPoint8 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, bool0: false);
                                            double value24 = num - num28 + 180.0;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                value24 = num - 180.0 + num28;
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint8, leadInRadius, value24, bool0: true);
                                            leadPoint4.LeadInArcCenterPoint = unitPoint8;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double value25 = num + 90.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, value25, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double num29 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint unitPoint9 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadOutRadius, bool0: false);
                                            double value26 = num + num29 + 180.0;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                value26 = num + 180.0 - num29;
                                            }
                                            if (num4 == 0.0)
                                            {
                                                value26 = 0.0;
                                            }
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint9, leadOutRadius, value26, bool0: true);
                                            leadPoint4.LeadOutArcCenterPoint = unitPoint9;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double value27 = num - 90.0 + leadOutAngle;
                                        if (num4 == 0.0)
                                        {
                                            value27 = 0.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, value27, bool0: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
                                if (!isValidLeadInOutPoints && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.AllowPiercingOverlap)
                                    {
                                        isValidLeadInOutPoints = true;
                                    }
                                }
                                if (isValidLeadInOutPoints)
                                {
                                    double endAngle = num + 180.0;
                                    CommonEnums.EArc3PDirection direction2 = flag15 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                    CurveParameter fourthCurveParameter = new(circleParameter2.CenterPoint, circleParameter2.Radius, num, endAngle)
                                    {
                                        Direction = direction2,
                                        IsGenerated = circleParameter2.IsGenerated,
                                        IsConvertedToNormal = circleParameter2.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel),
                                        IsLastCut = circleParameter2.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam = fourthCurveParameter;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                    CurveParameter curveParameter3 = new(circleParameter2.CenterPoint, circleParameter2.Radius, endAngle, num)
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
                                break;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints3 = drawObject5.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int num45 = 0; num45 < polylinePoints3.Length - 1; num45++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints3[num45], polylinePoints3[num45 + 1], liloPointOnShape, hitWidth))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints3[num45], polylinePoints3[num45 + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints3[num45], polylinePoints3[num45 + 1], liloPointOnShape, bool0: false);
                                        count2 = num45;
                                        break;
                                    }
                                }
                                double value28;
                                double value29;
                                if (flag15)
                                {
                                    value28 = 180.0 + num - leadInAngle;
                                    value29 = num + leadOutAngle;
                                }
                                else
                                {
                                    value28 = 180.0 + num - leadInAngle;
                                    value29 = num + leadOutAngle;
                                }
                                leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInLength2, value28, bool0: true);
                                leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, value29, bool0: true);
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
                                if (!isValidLeadInOutPoints)
                                {
                                    leadPoint4.LeadInPoint = PointAtOppositeAngle(unitPoint, leadInLength2, value28);
                                    leadPoint4.LeadOutPoint = PointAtOppositeAngle(unitPoint, leadOutLength, value29);
                                    isValidLeadInOutPoints = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
                                }
                                if (!isValidLeadInOutPoints && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.AllowPiercingOverlap)
                                    {
                                        isValidLeadInOutPoints = true;
                                    }
                                }
                                if (isValidLeadInOutPoints)
                                {
                                    List<UnitPoint> unitPoints = [unitPoint, .. polylinePoints3.Skip(count2)];
                                    UnitPoint[] P = [.. unitPoints];
                                    PolyLineParameter shapeParam3 = new(ref P);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, shapeParam3));
                                    unitPoints.Clear();
                                    unitPoints.AddRange(polylinePoints3.Take(count2));
                                    unitPoints.Add(unitPoint);
                                    P = [.. unitPoints];
                                    shapeParam3 = new PolyLineParameter(ref P);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, shapeParam3));
                                    flag4 = true;
                                }
                                break;
                            }
                        case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                            {
                                EllipseTool? ellipseTool = ellipse;
                                CommonEnums.EArc3PDirection eArc3PDirection = flag15 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, liloPointOnShape);
                                double length = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                                length += CommonConstants.MMScan;
                                List<IDrawObject> otherDrawObjects = [];
                                otherDrawObjects = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                                otherDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(otherDrawObjects, eArc3PDirection);
                                LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(otherDrawObjects, length, ellipseTool.EllipseParam.CenterPoint, num);
                                if (ellipsePolyLineAtAngle != null)
                                {
                                    IDrawObject drawObject6 = ellipsePolyLineAtAngle;
                                    int num16 = otherDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                    if (num16 != -1)
                                    {
                                        num16 = (num16 == 0) ? (otherDrawObjects.Count - 1) : (num16 - 1);
                                        drawObject6 = otherDrawObjects[num16];
                                    }
                                    leadPoint4.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                    UnitPoint firstUnitPoint = drawObject6.ShapeParam.Points[0];
                                    UnitPoint secondUnitPoint = drawObject6.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                                    if (flag15)
                                    {
                                        if (flag7)
                                        {
                                            if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                            {
                                                double num17 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, bool0: false);
                                                double num18 = LineHelper.LineAngle(unitPoint2, leadPoint4.LiloPointOnShape);
                                                double value30 = num18 - num17;
                                                leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadInRadius, value30, bool0: true);
                                                leadPoint4.LeadInArcCenterPoint = unitPoint2;
                                            }
                                            else
                                            {
                                                leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                                leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                            }
                                        }
                                        if (leadPoint4.IsLeadOutAsArcSelected)
                                        {
                                            if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                            {
                                                double num19 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, bool0: false);
                                                double num20 = LineHelper.LineAngle(unitPoint3, leadPoint4.LiloPointOnShape);
                                                double value31 = num20 + num19;
                                                leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, leadOutRadius, value31, bool0: true);
                                                leadPoint4.LeadOutArcCenterPoint = unitPoint3;
                                            }
                                            else
                                            {
                                                leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                                leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (flag9)
                                        {
                                            if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                            {
                                                double num21 = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, bool0: false);
                                                double num22 = LineHelper.LineAngle(unitPoint4, leadPoint4.LiloPointOnShape);
                                                double value32 = num22 - num21;
                                                leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, leadInRadius, value32, bool0: true);
                                                leadPoint4.LeadInArcCenterPoint = unitPoint4;
                                            }
                                            else
                                            {
                                                leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                                leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                            }
                                        }
                                        if (flag10)
                                        {
                                            if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                            {
                                                double num23 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, bool0: false);
                                                double num24 = LineHelper.LineAngle(unitPoint5, leadPoint4.LiloPointOnShape);
                                                double value33 = num24 + num23;
                                                leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint5, leadOutRadius, value33, bool0: true);
                                                leadPoint4.LeadOutArcCenterPoint = unitPoint5;
                                            }
                                            else
                                            {
                                                leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                                leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
                                    if (!isValidLeadInOutPoints && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.AllowPiercingOverlap)
                                        {
                                            isValidLeadInOutPoints = true;
                                        }
                                    }
                                    if (isValidLeadInOutPoints)
                                    {
                                        int num25 = otherDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                        list.Add(ellipsePolyLineAtAngle);
                                        if (num25 != otherDrawObjects.Count - 1)
                                        {
                                            list.AddRange(otherDrawObjects.Skip(num25 + 1));
                                        }
                                        if (num25 > 0)
                                        {
                                            list.AddRange(otherDrawObjects.Take(num25));
                                        }
                                    }
                                    break;
                                }
                                return false;
                            }
                    }
                    if (isValidLeadInOutPoints)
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
                                    if (shapeIndexAtPoint != shapesToLinesAndCurves.Count - 1)
                                    {
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(shapesToLinesAndCurves.Skip(shapeIndexAtPoint + 1));
                                    }
                                    if (shapeIndexAtPoint > 0)
                                    {
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(shapesToLinesAndCurves.Take(shapeIndexAtPoint));
                                    }
                                    closeShapeTool.CloseShapeParam.DrawingObjects.Add(list[1]);
                                }
                                else
                                {
                                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(shapesToLinesAndCurves.Skip(shapeIndexAtPoint));
                                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(shapesToLinesAndCurves.Take(shapeIndexAtPoint));
                                }
                                break;
                            case CommonEnums.EShape.Ellipse:
                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                break;
                            case CommonEnums.EShape.Circle:
                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                break;
                        }
                        leadPoint4.DrawObjects.Clear();
                        leadPoint4.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                        if (hasSideAndBevelTransition)
                        {
                            List<IDrawObject>? thirdDrawObjects = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint4.DrawObjects, leadPoint4.CuttingDirection, isOuterShape: true, bool3: false);
                            if (thirdDrawObjects == null)
                            {
                                isValidLeadInOutPoints = false;
                            }
                            if (isValidLeadInOutPoints && thirdDrawObjects != null)
                            {
                                leadPoint4.DrawObjects.Clear();
                                leadPoint4.DrawObjects.AddRange(thirdDrawObjects);
                                isValidLeadInOutPoints = LeadStrategyHelper.TryApplyLeadBevels(leadPoint4);
                            }
                            if (!isValidLeadInOutPoints)
                            {
                                return false;
                            }
                        }
                        if (LeadHelper.HasLeadInPoint(leadPoint4))
                        {
                            LeadHelper.SetPiercingHoleForLead(leadPoint4, cuttingOffset, configuration.IsLaserMachine);
                        }
                        if (leadPoint4.IsGeneratedBasedOnNewStrategy)
                        {
                            leadPoint4.IsGeneratedBasedOnNewStrategy = false;
                        }
                    }
                    if (flag15 || updateLeadPointInput == null || !updateLeadPointInput.RequireOldLeadPoint().IsGeneratedBasedOnNewStrategy || isValidLeadInOutPoints || flag13)
                    {
                        if (isValidLeadInOutPoints && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                        {
                            LeadStrategyHelper.ResetLeadOut(leadPoint4);
                        }
                        return isValidLeadInOutPoints;
                    }
                    break;
                }
                flag13 = true;
            }
            if (updateLeadPointInput is null)
            {
                return false;
            }
            LeadPoint? thirdSecondLeadPoint = LeadPointFactory.RecreateInnerCloseShapeLead(updateLeadPointInput);
            if (thirdSecondLeadPoint == null)
            {
                return false;
            }
            LeadHelper.CopyLeadValues(ref leadPoint4, thirdSecondLeadPoint);
            return true;
        }

        private static UnitPoint PointAtOppositeAngle(UnitPoint unitPoint, double leadOutLength, double value7)
        {
            return CircleHelper.PointOnCircle(unitPoint, leadOutLength, 180.0 + value7, bool0: true);
        }

    }
}
