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

        protected CloseShapeLeadPoint(LeadSettings leadSettings0, bool isInner)
            : base(leadSettings0, isInner)
        {
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = (!isInner) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
        }

        protected CloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool isInner, double hitWidth)
            : this((updateLeadPointInput0 ?? throw new ArgumentNullException(nameof(updateLeadPointInput0))).RequireOldLeadPoint())
        {
            CAMShapeTool targetCamShape = updateLeadPointInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = updateLeadPointInput0.RequireTargetCloseShape();
            UnitPoint mousePoint = updateLeadPointInput0.MousePoint;
            List<CAMShapeTool> nestedShapes = updateLeadPointInput0.NestedShapesOrEmpty;
            CamShape = targetCamShape;
            IsOuterLead = !isInner;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            if (TryPlaceValidManualLead(this, closeShapeTool, ref mousePoint, isInner, hitWidth, null, updateLeadPointInput0))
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

        protected CloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput0, bool isInner, double hitWidth)
            : this((newLeadPointManuallyInput0 ?? throw new ArgumentNullException(nameof(newLeadPointManuallyInput0))).GetLeadSettings(), isInner)
        {
            CAMShapeTool targetCamShape = newLeadPointManuallyInput0.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointManuallyInput0.RequireTargetCloseShape();
            UnitPoint mousePoint = newLeadPointManuallyInput0.MousePoint;
            List<CAMShapeTool> nestedShapes = newLeadPointManuallyInput0.NestedShapesOrEmpty;
            CamShape = targetCamShape;
            IsOuterLead = !isInner;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            if (TryPlaceValidManualLead(this, closeShapeTool, ref mousePoint, isInner, hitWidth, newLeadPointManuallyInput0))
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

        private static bool TryPlaceValidManualLead(LeadPoint leadPoint4, CloseShapeTool contour, ref UnitPoint liloPointOnShape, bool isInner, double hitWidth, NewLeadPointManuallyInput? newLeadPointManuallyInput = null, UpdateLeadPointInput? updateLeadPointInput = null)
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
            bool hasLoop = leadPoint4.DrawObjects.Any(drawObject8 => drawObject8.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> list = [];
            bool leadPlaced = false;
            bool isLastCutApplied = false;
            if (isInner && updateLeadPointInput != null && updateLeadPointInput.OldLeadPoint != null)
            {
                isLastCutApplied = LastCutEdgeHelper.IsLastCutApplied(updateLeadPointInput.RequireOldLeadPoint().DrawObjects);
            }
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(shapesToLinesAndCurves, [CommonEnums.EOperationMode.Loop]);
            bool needsReverse = false;
            if (isInner && direction == CommonEnums.EArc3PDirection.kCW)
            {
                needsReverse = true;
            }
            else if (!isInner && direction == CommonEnums.EArc3PDirection.kCCW)
            {
                needsReverse = true;
            }
            if (needsReverse)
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
            double adjustedLeadOutLength = leadPoint4.LeadOutLength;
            double leadInRadius = leadPoint4.LeadInRadius;
            double leadOutRadius = leadPoint4.LeadOutRadius;
            double leadInLength2 = leadPoint4.LeadInLength;
            double leadOutLength = leadPoint4.LeadOutLength;
            bool leadInAsArc = leadPoint4.IsLeadInAsArcSelected;
            bool leadOutAsArc = leadPoint4.IsLeadOutAsArcSelected;
            bool secondLeadInAsArc = leadPoint4.IsLeadInAsArcSelected;
            bool secondLeadOutAsArc = leadPoint4.IsLeadOutAsArcSelected;
            leadPoint4.CuttingDirection = CommonEnums.ERotationDirection.CCW;
            if (!isInner)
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
                                    bool isPointOnSegment = false;
                                    IDrawObject otherDrawObject = shapesToLinesAndCurves[index];
                                    UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                                    for (int segmentIndex = 0; segmentIndex < polylinePoints.Length - 1; segmentIndex++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints[segmentIndex], polylinePoints[segmentIndex + 1], leadPoint4.LiloPointOnShape, hitWidth))
                                        {
                                            drawObject = otherDrawObject;
                                            isPointOnSegment = true;
                                            break;
                                        }
                                    }
                                    if (isPointOnSegment)
                                    {
                                        break;
                                    }
                                }
                                if (drawObject != null && drawObject.ObjectType == CommonEnums.EShape.Line)
                                {
                                    double angle = ((LineParameter)drawObject.ShapeParam).Angle;
                                    double relativeLeadInAngle = angle - lineParameter.Angle;
                                    leadInAngle = relativeLeadInAngle;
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
                                adjustedLeadOutLength = (otherLineParameter ?? throw new UnreachableException("lineParameter2 has no value.")).Length;
                                IDrawObject? thirdDrawObject = null;
                                for (int objectIndex = 0; objectIndex < shapesToLinesAndCurves.Count; objectIndex++)
                                {
                                    bool isPointOnOtherSegment = false;
                                    IDrawObject fourthDrawObject = shapesToLinesAndCurves[objectIndex];
                                    UnitPoint[] polylinePoints2 = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                                    for (int otherSegmentIndex = 0; otherSegmentIndex < polylinePoints2.Length - 1; otherSegmentIndex++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints2[otherSegmentIndex], polylinePoints2[otherSegmentIndex + 1], leadPoint4.LiloPointOnShape, hitWidth))
                                        {
                                            thirdDrawObject = fourthDrawObject;
                                            isPointOnOtherSegment = true;
                                            break;
                                        }
                                    }
                                    if (isPointOnOtherSegment)
                                    {
                                        break;
                                    }
                                }
                                if (thirdDrawObject != null && thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                                {
                                    double angle2 = ((LineParameter)thirdDrawObject.ShapeParam).Angle;
                                    double relativeLeadOutAngle = 0.0 - angle2 + otherLineParameter.Angle;
                                    leadOutAngle = relativeLeadOutAngle;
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
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, !isInner);
            CommonEnums.EShape eShape = ShapeHelper.DetectShapeType(shapesToLinesAndCurves);
            _ = ShapeHelper.GetShapeReferencePoint(eShape, shapesToLinesAndCurves);
            bool isLoopHandled = false;
            while (true)
            {
                if (!isInner)
                {
                    bool clickedOnLoop = false;
                    if (hasLoop)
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
                                clickedOnLoop = true;
                            }
                        }
                        else
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(liloPointOnShape, loopDetails2, hitWidth);
                            if (loopDetails != null)
                            {
                                clickedOnLoop = true;
                            }
                        }
                        if (clickedOnLoop)
                        {
                            OuterCloseShapeLeadPoint.IsClickedOnLoop = true;
                        }
                    }
                    if (newLeadPointManuallyInput != null)
                    {
                        UnitPoint otherUnitPoint = UnitPoint.Empty;
                        if (!flag && (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, liloPointOnShape, hitWidth, ref otherUnitPoint) || clickedOnLoop))
                        {
                            if (otherUnitPoint == UnitPoint.Empty && clickedOnLoop)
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
                        if (!flag && (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, liloPointOnShape, hitWidth, ref thirdUnitPoint) || clickedOnLoop))
                        {
                            if (thirdUnitPoint == UnitPoint.Empty && clickedOnLoop)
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
                            if (!isLoopHandled)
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
                        adjustedLeadOutLength = leadPoint4.LeadOutLength;
                        leadInRadius = leadPoint4.LeadInRadius;
                        leadOutRadius = leadPoint4.LeadOutRadius;
                        leadInLength2 = leadPoint4.LeadInLength;
                        leadOutLength = leadPoint4.LeadOutLength;
                        leadInAsArc = leadPoint4.IsLeadInAsArcSelected;
                        leadOutAsArc = leadPoint4.IsLeadOutAsArcSelected;
                        secondLeadInAsArc = leadPoint4.IsLeadInAsArcSelected;
                        secondLeadOutAsArc = leadPoint4.IsLeadOutAsArcSelected;
                    }
                }
                if (!isInner)
                {
                    if (drawObject5.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                    if ((!leadPoint4.IsModified || (updateLeadPointInput ?? throw new UnreachableException("updateLeadPointInput has no value.")).OldLeadPoint?.IsGeneratedBasedOnNewStrategy == true) && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                    {
                        secondLeadInAsArc = true;
                        secondLeadOutAsArc = true;
                        leadPoint4.IsLeadInAsArcSelected = true;
                        leadPoint4.IsLeadOutAsArcSelected = true;
                        if (!isLoopHandled)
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
                if (isInner && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings && ShapeHelper.GetCollectionType(shapesToLinesAndCurves, ignoreGenerated: true) == CommonEnums.DrawingObjectCollectionType.OnlyLines)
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
                if (isInner && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                {
                    leadInAsArc = true;
                    leadOutAsArc = true;
                    leadPoint4.IsLeadInAsArcSelected = true;
                    leadPoint4.IsLeadOutAsArcSelected = true;
                    leadOutAsArc = false;
                    leadPoint4.IsLeadOutAsArcSelected = false;
                    if (!leadPoint4.IsModified && !isLoopHandled)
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
                            leadOutAsArc = false;
                            leadPoint4.IsLeadOutAsArcSelected = false;
                            leadOutLength = CommonConstants.MMScan;
                            leadOutRadius = leadOutLength;
                            adjustedLeadOutLength = leadOutLength;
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
                                double diameter = radius * 2.0;
                                if (configuration.IsLaserMachine)
                                {
                                    if (diameter <= 3.0 * CommonConstants.MMScan)
                                    {
                                        leadInRadius = radius / 2.0;
                                        leadInLength2 = Math.PI * 2.0 * leadInRadius / 2.0;
                                        leadPoint4.LeadInRadius = leadInRadius;
                                        leadPoint4.LeadInLength = leadInLength2;
                                    }
                                }
                                else if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    leadInRadius = diameter / 4.0;
                                    leadInLength2 = 0.79 * diameter;
                                    leadPoint4.LeadInRadius = leadInRadius;
                                    leadPoint4.LeadInLength = leadInLength2;
                                }
                            }
                        }
                        else if (drawObject5.ObjectType == CommonEnums.EShape.Curve && !configuration.UseManualLeadInLeadOutSettings && !leadPoint4.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject5.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double secondDiameter = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (secondDiameter <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength2 = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint4.LeadInRadius = leadInRadius;
                                    leadPoint4.LeadInLength = leadInLength2;
                                }
                            }
                            else if (secondDiameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = secondDiameter / 4.0;
                                leadInLength2 = 0.79 * secondDiameter;
                                leadPoint4.LeadInRadius = leadInRadius;
                                leadPoint4.LeadInLength = leadInLength2;
                            }
                        }
                        Configuration configuration2 = Configuration.GetConfiguration();
                        if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero(configuration2.MachineId, configuration2.MaterialId, configuration2.MaterialTypeId, configuration2.MaterialThicknessId))
                        {
                            leadOutLength = 0.0;
                            leadOutRadius = 0.0;
                            adjustedLeadOutLength = 0.0;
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
                if (!isInner)
                {
                    hasSideAndBevelTransition = HasSideAndBevelTransition(contour);
                }
                if (hasSideAndBevelTransition)
                {
                    isSideAndBevelTransitionApplicable = IsSideAndBevelTransitionApplicable(drawObject5);
                }
                if (isSideAndBevelTransitionApplicable)
                {
                    if (isInner)
                    {
                        leadInAsArc = false;
                        leadOutAsArc = false;
                        leadPoint4.IsLeadInAsArcSelected = false;
                        leadPoint4.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        secondLeadInAsArc = false;
                        secondLeadOutAsArc = false;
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
                                unitPoint = LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref firstSecondUnitPoint, ref secondSecondUnitPoint, ref liloPointOnShape, isUnbounded: false);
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
                                    if ((secondLeadInAsArc && !isInner) || (leadInAsArc && isInner))
                                    {
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double arcInSweep = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                            {
                                                leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), leadInRadius, isRounded: false);
                                            }
                                            double arcInBaseAngle = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double arcInAngle = arcInBaseAngle - arcInSweep;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                            {
                                                arcInAngle = arcInBaseAngle + arcInSweep;
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, arcInAngle, isDegrees: true);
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
                                        double lineInAngle = shapeAngle + 180.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, lineInAngle, isDegrees: true);
                                        if (!contour.IsLeadPointValid(leadPoint4.LeadInPoint, leadPoint4.IsOuterLead))
                                        {
                                            lineInAngle += 180.0;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, lineInAngle, isDegrees: true);
                                        }
                                    }
                                    if ((secondLeadOutAsArc && !isInner) || (leadOutAsArc && isInner))
                                    {
                                        if (secondLeadOutAsArc && !isInner && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                        else if (leadOutAsArc && isInner && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double arcOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadOutRadius, isRounded: false);
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                            {
                                                leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 - 90.0), leadOutRadius, isRounded: false);
                                            }
                                            double arcOutBaseAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double arcOutAngle = arcOutBaseAngle + arcOutSweep;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                            {
                                                arcOutAngle = arcOutBaseAngle - arcOutSweep;
                                            }
                                            if (adjustedLeadOutLength == 0.0)
                                            {
                                                arcOutAngle = 0.0;
                                            }
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, arcOutAngle, isDegrees: true);
                                            leadPoint4.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double lineOutAngle = shapeAngle2 + leadOutAngle;
                                        if (adjustedLeadOutLength == 0.0)
                                        {
                                            lineOutAngle = 0.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, lineOutAngle, isDegrees: true);
                                        if (!contour.IsLeadPointValid(leadPoint4.LeadOutPoint, leadPoint4.IsOuterLead))
                                        {
                                            lineOutAngle += 180.0;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, lineOutAngle, isDegrees: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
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
                                    if ((secondLeadInAsArc && !isInner) || (leadInAsArc && isInner))
                                    {
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double curveInSweep = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                                            double curveInBaseAngle = LineHelper.LineAngle(otherLeadInArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double curveInAngle = curveInBaseAngle - curveInSweep;
                                            if ((!isInner && leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW) || (isInner && leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW))
                                            {
                                                curveInAngle = curveInBaseAngle + curveInSweep;
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, curveInAngle, isDegrees: true);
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
                                        double curveLineInAngle = num + 180.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, curveLineInAngle, isDegrees: true);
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
                                            curveLineInAngle += 180.0;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, curveLineInAngle, isDegrees: true);
                                        }
                                    }
                                    if ((secondLeadOutAsArc && !isInner) || (leadOutAsArc && isInner))
                                    {
                                        if (secondLeadOutAsArc && !isInner && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                        else if (leadOutAsArc && isInner && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double curveOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, isRounded: false);
                                            double curveOutBaseAngle = LineHelper.LineAngle(otherLeadOutArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double curveOutAngle = curveOutBaseAngle + curveOutSweep;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                            {
                                                curveOutAngle = curveOutBaseAngle - curveOutSweep;
                                            }
                                            if (leadOutRadius == 0.0)
                                            {
                                                curveOutAngle = 0.0;
                                            }
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, curveOutAngle, isDegrees: true);
                                            leadPoint4.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double curveLineOutAngle = num + leadOutAngle;
                                        if (!leadPoint4.IsModified && leadPoint4.LeadCuttingDirection.ManualCuttingDirection != leadPoint4.CuttingDirection)
                                        {
                                            curveLineOutAngle = num - leadOutAngle;
                                        }
                                        if (adjustedLeadOutLength == 0.0)
                                        {
                                            curveLineOutAngle = 0.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, curveLineOutAngle, isDegrees: true);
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
                                            curveLineOutAngle += 180.0;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, curveLineOutAngle, isDegrees: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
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
                                        leadPlaced = true;
                                    }
                                }
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Curve }:
                            {
                                bool usedEndpointFallback = false;
                                CurveTool curveTool = (CurveTool)drawObject5;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, liloPointOnShape, 0.0001);
                                bool isOffCurve;
                                if (!(isOffCurve = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, hitWidth)))
                                {
                                    isOffCurve = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, 0.01) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, 0.01);
                                }
                                if (isOffCurve)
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
                                    usedEndpointFallback = true;
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(curveParam.CenterPoint, unitPoint);
                                }
                                leadPoint4.LiloPointOnShape = unitPoint;
                                if (isInner)
                                {
                                    if (leadInAsArc)
                                    {
                                        if (!leadPoint4.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            LeadStrategyHelper.GetInnerLeadInRadiusAndLengthForSmallCurvyObject(leadInAsArc, drawObject5, ref leadInRadius, ref leadInLength2);
                                            leadPoint4.LeadInRadius = leadInRadius;
                                            leadPoint4.LeadInLength = leadInLength2;
                                        }
                                        bool isCurveCenterPointInsideShape = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double innerInSweep = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCurveCenterPointInsideShape ? (num + 180.0) : num), leadInRadius, isRounded: false);
                                            double innerInAngle = isCurveCenterPointInsideShape ? (num - innerInSweep) : (num + 180.0 - innerInSweep);
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                innerInAngle = isCurveCenterPointInsideShape ? (num + innerInSweep) : (num + 180.0 + innerInSweep);
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, innerInAngle, isDegrees: true);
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
                                        if (!leadPoint4.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double innerLineInAngle = num - 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            innerLineInAngle += 180.0;
                                        }
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, innerLineInAngle, isDegrees: true);
                                    }
                                    if (leadOutAsArc)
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
                                            bool isOutCenterInside = ArcHelper.IsCurveCenterPointInsideShape(thirdCloseShape, curveTool);
                                            double innerOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint thirdLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isOutCenterInside ? (num + 180.0) : num), leadOutRadius, isRounded: false);
                                            double innerOutAngle = isOutCenterInside ? (num + innerOutSweep) : (num + 180.0 + innerOutSweep);
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(thirdLeadOutArcCenterPoint, leadOutRadius, innerOutAngle, isDegrees: true);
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
                                        if (!leadPoint4.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double innerLineOutAngle = num + 90.0 + leadOutAngle;
                                        if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            innerLineOutAngle = num - 90.0 - leadOutAngle;
                                        }
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            innerLineOutAngle += 180.0;
                                        }
                                        if (adjustedLeadOutLength == 0.0)
                                        {
                                            innerLineOutAngle = 0.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, innerLineOutAngle, isDegrees: true);
                                    }
                                }
                                else
                                {
                                    if (secondLeadInAsArc)
                                    {
                                        bool isInCenterInside = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double cornerInSweep = leadInLength2 * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                            UnitPoint fourthLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isInCenterInside ? num : (num + 180.0)), leadInRadius, isRounded: false);
                                            double cornerInAngle = isInCenterInside ? (num + 180.0 - cornerInSweep) : (num - cornerInSweep);
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                cornerInAngle = isInCenterInside ? (num + cornerInSweep + 180.0) : (num + cornerInSweep);
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(fourthLeadInArcCenterPoint, leadInRadius, cornerInAngle, isDegrees: true);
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
                                        if (!leadPoint4.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength2 * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                        }
                                        double cornerLineInAngle = num + 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            cornerLineInAngle += 180.0;
                                        }
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, cornerLineInAngle, isDegrees: true);
                                    }
                                    if (secondLeadOutAsArc)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            bool isCornerOutCenterInside = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                            double cornerOutSweep = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                            UnitPoint fourthLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCornerOutCenterInside ? num : (num + 180.0)), leadOutRadius, isRounded: false);
                                            double cornerOutAngle = isCornerOutCenterInside ? (num + 180.0 + cornerOutSweep) : (num + cornerOutSweep);
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                cornerOutAngle = isCornerOutCenterInside ? (num - cornerOutSweep + 180.0) : (num - cornerOutSweep);
                                            }
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(fourthLeadOutArcCenterPoint, leadOutRadius, cornerOutAngle, isDegrees: true);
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
                                        if (!leadPoint4.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                        }
                                        double cornerLineOutAngle = num - 90.0 + leadOutAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            cornerLineOutAngle += 180.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, cornerLineOutAngle, isDegrees: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
                                if (!isValidLeadInOutPoints && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.AllowPiercingOverlap)
                                    {
                                        isValidLeadInOutPoints = true;
                                    }
                                }
                                if (isValidLeadInOutPoints && !usedEndpointFallback)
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
                                    leadPlaced = true;
                                }
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Circle }:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject5.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, liloPointOnShape, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint4.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, isDegrees: true);
                                if (isInner)
                                {
                                    if (leadInAsArc)
                                    {
                                        if (!leadPoint4.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            LeadStrategyHelper.GetInnerLeadInRadiusAndLengthForSmallCurvyObject(leadInAsArc, drawObject5, ref leadInRadius, ref leadInLength2);
                                            leadPoint4.LeadInRadius = leadInRadius;
                                            leadPoint4.LeadInLength = leadInLength2;
                                        }
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double lineInSweep = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint lineInCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadInRadius, isRounded: false);
                                            double lineArcInAngle = num - lineInSweep;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                lineArcInAngle = num + lineInSweep;
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(lineInCenter, leadInRadius, lineArcInAngle, isDegrees: true);
                                            leadPoint4.LeadInArcCenterPoint = lineInCenter;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double straightInAngle = num - 90.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, straightInAngle, isDegrees: true);
                                    }
                                    if (leadPoint4.IsLeadOutAsArcSelected)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double lineOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint lineOutCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadOutRadius, isRounded: false);
                                            double lineArcOutAngle = num + lineOutSweep;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(lineOutCenter, leadOutRadius, lineArcOutAngle, isDegrees: true);
                                            leadPoint4.LeadOutArcCenterPoint = lineOutCenter;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !isLoopHandled && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double straightOutAngle = num + 90.0 + leadOutAngle;
                                        if (adjustedLeadOutLength == 0.0)
                                        {
                                            straightOutAngle = 0.0;
                                        }
                                        if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            straightOutAngle = num - 90.0 - leadOutAngle;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, straightOutAngle, isDegrees: true);
                                    }
                                }
                                else
                                {
                                    if (secondLeadInAsArc)
                                    {
                                        if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                        {
                                            double polyInSweep = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint polyInCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, isRounded: false);
                                            double polyArcInAngle = num - polyInSweep + 180.0;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                polyArcInAngle = num - 180.0 + polyInSweep;
                                            }
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(polyInCenter, leadInRadius, polyArcInAngle, isDegrees: true);
                                            leadPoint4.LeadInArcCenterPoint = polyInCenter;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double polyLineInAngle = num + 90.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, leadInLength, polyLineInAngle, isDegrees: true);
                                    }
                                    if (secondLeadOutAsArc)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double polyOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint polyOutCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadOutRadius, isRounded: false);
                                            double polyArcOutAngle = num + polyOutSweep + 180.0;
                                            if (leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                polyArcOutAngle = num + 180.0 - polyOutSweep;
                                            }
                                            if (adjustedLeadOutLength == 0.0)
                                            {
                                                polyArcOutAngle = 0.0;
                                            }
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(polyOutCenter, leadOutRadius, polyArcOutAngle, isDegrees: true);
                                            leadPoint4.LeadOutArcCenterPoint = polyOutCenter;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double polyLineOutAngle = num - 90.0 + leadOutAngle;
                                        if (adjustedLeadOutLength == 0.0)
                                        {
                                            polyLineOutAngle = 0.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, polyLineOutAngle, isDegrees: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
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
                                    CommonEnums.EArc3PDirection direction2 = isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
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
                                    leadPlaced = true;
                                }
                                break;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints3 = drawObject5.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int pointIndex = 0; pointIndex < polylinePoints3.Length - 1; pointIndex++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints3[pointIndex], polylinePoints3[pointIndex + 1], liloPointOnShape, hitWidth))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints3[pointIndex], polylinePoints3[pointIndex + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints3[pointIndex], polylinePoints3[pointIndex + 1], liloPointOnShape, isUnbounded: false);
                                        count2 = pointIndex;
                                        break;
                                    }
                                }
                                double segmentInAngle;
                                double segmentOutAngle;
                                if (isInner)
                                {
                                    segmentInAngle = 180.0 + num - leadInAngle;
                                    segmentOutAngle = num + leadOutAngle;
                                }
                                else
                                {
                                    segmentInAngle = 180.0 + num - leadInAngle;
                                    segmentOutAngle = num + leadOutAngle;
                                }
                                leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInLength2, segmentInAngle, isDegrees: true);
                                leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, segmentOutAngle, isDegrees: true);
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
                                if (!isValidLeadInOutPoints)
                                {
                                    leadPoint4.LeadInPoint = PointAtOppositeAngle(unitPoint, leadInLength2, segmentInAngle);
                                    leadPoint4.LeadOutPoint = PointAtOppositeAngle(unitPoint, leadOutLength, segmentOutAngle);
                                    isValidLeadInOutPoints = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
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
                                    leadPlaced = true;
                                }
                                break;
                            }
                        case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                            {
                                EllipseTool? ellipseTool = ellipse;
                                CommonEnums.EArc3PDirection eArc3PDirection = isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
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
                                    int polyLineIndex = otherDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                    if (polyLineIndex != -1)
                                    {
                                        polyLineIndex = (polyLineIndex == 0) ? (otherDrawObjects.Count - 1) : (polyLineIndex - 1);
                                        drawObject6 = otherDrawObjects[polyLineIndex];
                                    }
                                    leadPoint4.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                    UnitPoint firstUnitPoint = drawObject6.ShapeParam.Points[0];
                                    UnitPoint secondUnitPoint = drawObject6.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                                    if (isInner)
                                    {
                                        if (leadInAsArc)
                                        {
                                            if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                            {
                                                double splitInSweep = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint splitInCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                                                double splitInBaseAngle = LineHelper.LineAngle(splitInCenter, leadPoint4.LiloPointOnShape);
                                                double splitInAngle = splitInBaseAngle - splitInSweep;
                                                leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(splitInCenter, leadInRadius, splitInAngle, isDegrees: true);
                                                leadPoint4.LeadInArcCenterPoint = splitInCenter;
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
                                                double splitOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint splitOutCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, isRounded: false);
                                                double splitOutBaseAngle = LineHelper.LineAngle(splitOutCenter, leadPoint4.LiloPointOnShape);
                                                double splitOutAngle = splitOutBaseAngle + splitOutSweep;
                                                leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(splitOutCenter, leadOutRadius, splitOutAngle, isDegrees: true);
                                                leadPoint4.LeadOutArcCenterPoint = splitOutCenter;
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
                                        if (secondLeadInAsArc)
                                        {
                                            if (leadInLength2 != 0.0 && leadInRadius != 0.0)
                                            {
                                                double nextInSweep = leadInLength2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint nextInCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                                                double nextInBaseAngle = LineHelper.LineAngle(nextInCenter, leadPoint4.LiloPointOnShape);
                                                double nextInAngle = nextInBaseAngle - nextInSweep;
                                                leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(nextInCenter, leadInRadius, nextInAngle, isDegrees: true);
                                                leadPoint4.LeadInArcCenterPoint = nextInCenter;
                                            }
                                            else
                                            {
                                                leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                                leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                            }
                                        }
                                        if (secondLeadOutAsArc)
                                        {
                                            if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                            {
                                                double nextOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint nextOutCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, isRounded: false);
                                                double nextOutBaseAngle = LineHelper.LineAngle(nextOutCenter, leadPoint4.LiloPointOnShape);
                                                double nextOutAngle = nextOutBaseAngle + nextOutSweep;
                                                leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(nextOutCenter, leadOutRadius, nextOutAngle, isDegrees: true);
                                                leadPoint4.LeadOutArcCenterPoint = nextOutCenter;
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
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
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
                                        int lastPolyLineIndex = otherDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                        list.Add(ellipsePolyLineAtAngle);
                                        if (lastPolyLineIndex != otherDrawObjects.Count - 1)
                                        {
                                            list.AddRange(otherDrawObjects.Skip(lastPolyLineIndex + 1));
                                        }
                                        if (lastPolyLineIndex > 0)
                                        {
                                            list.AddRange(otherDrawObjects.Take(lastPolyLineIndex));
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
                                if (leadPlaced)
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
                            List<IDrawObject>? thirdDrawObjects = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint4.DrawObjects, leadPoint4.CuttingDirection, isOuterShape: true, isPreview: false);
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
                    if (isInner || updateLeadPointInput == null || !updateLeadPointInput.RequireOldLeadPoint().IsGeneratedBasedOnNewStrategy || isValidLeadInOutPoints || isLoopHandled)
                    {
                        if (isValidLeadInOutPoints && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                        {
                            LeadStrategyHelper.ResetLeadOut(leadPoint4);
                        }
                        return isValidLeadInOutPoints;
                    }
                    break;
                }
                isLoopHandled = true;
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

        private static UnitPoint PointAtOppositeAngle(UnitPoint unitPoint, double leadOutLength, double angle)
        {
            return CircleHelper.PointOnCircle(unitPoint, leadOutLength, 180.0 + angle, isDegrees: true);
        }

    }
}
