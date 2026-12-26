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

        protected CloseShapeLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
        }

        protected CloseShapeLeadPoint(LeadSettings leadSettings, bool isInner)
            : base(leadSettings, isInner)
        {
            OperationMode = CommonEnums.EOperationMode.Cutting;
            CuttingDirection = (!isInner) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
        }

        protected CloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput, bool isInner, double hitWidth)
            : this((updateLeadPointInput ?? throw new ArgumentNullException(nameof(updateLeadPointInput))).RequireOldLeadPoint())
        {
            CAMShapeTool targetCamShape = updateLeadPointInput.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = updateLeadPointInput.RequireTargetCloseShape();
            UnitPoint mousePoint = updateLeadPointInput.MousePoint;
            List<CAMShapeTool> nestedShapes = updateLeadPointInput.NestedShapesOrEmpty;
            CamShape = targetCamShape;
            IsOuterLead = !isInner;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            if (TryPlaceValidManualLead(this, closeShapeTool, ref mousePoint, isInner, hitWidth, null, updateLeadPointInput))
            {
                if ((updateLeadPointInput.IsValid.HasValue && updateLeadPointInput.IsValid.Value) || !updateLeadPointInput.IsAllowedToValidate)
                {
                    return;
                }
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(this, nestedShapes) && updateLeadPointInput.WarnIntersectionAction != null)
                {
                    _ = updateLeadPointInput.WarnIntersectionAction();
                    if (!LeadPartCheckState.AllowPiercingOverlap)
                    {
                        updateLeadPointInput.IsValid = false;
                        return;
                    }
                }
                updateLeadPointInput.IsValid = true;
            }
            else
            {
                updateLeadPointInput.IsValid = false;
            }
        }

        protected CloseShapeLeadPoint(NewLeadPointManuallyInput newLeadPointManuallyInput, bool isInner, double hitWidth)
            : this((newLeadPointManuallyInput ?? throw new ArgumentNullException(nameof(newLeadPointManuallyInput))).GetLeadSettings(), isInner)
        {
            CAMShapeTool targetCamShape = newLeadPointManuallyInput.RequireTargetCamShape();
            CloseShapeTool closeShapeTool = newLeadPointManuallyInput.RequireTargetCloseShape();
            UnitPoint mousePoint = newLeadPointManuallyInput.MousePoint;
            List<CAMShapeTool> nestedShapes = newLeadPointManuallyInput.NestedShapesOrEmpty;
            CamShape = targetCamShape;
            IsOuterLead = !isInner;
            DrawObjects = MergeBevelToSideWhileSideIsZero(closeShapeTool);
            OriginalDrawObject = closeShapeTool;
            if (TryPlaceValidManualLead(this, closeShapeTool, ref mousePoint, isInner, hitWidth, newLeadPointManuallyInput))
            {
                if ((newLeadPointManuallyInput.IsValid.HasValue && newLeadPointManuallyInput.IsValid.Value) || !newLeadPointManuallyInput.IsAllowedToValidate)
                {
                    return;
                }
                if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(this, nestedShapes) && newLeadPointManuallyInput.WarnIntersectionAction != null)
                {
                    _ = newLeadPointManuallyInput.WarnIntersectionAction();
                    if (!LeadPartCheckState.AllowPiercingOverlap)
                    {
                        newLeadPointManuallyInput.IsValid = false;
                        return;
                    }
                }
                newLeadPointManuallyInput.IsValid = true;
            }
            else
            {
                newLeadPointManuallyInput.IsValid = false;
            }
        }

        private static bool TryPlaceValidManualLead(LeadPoint otherLeadPoint, CloseShapeTool contour, ref UnitPoint liloPointOnShape, bool isInner, double hitWidth, NewLeadPointManuallyInput? newLeadPointManuallyInput = null, UpdateLeadPointInput? updateLeadPointInput = null)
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
            List<IDrawObject> drawObjects = otherLeadPoint.DrawObjects;
            bool hasLoop = otherLeadPoint.DrawObjects.Any(secondDrawObject => secondDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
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
            double leadInAngle = otherLeadPoint.LeadInAngle;
            double leadOutAngle = otherLeadPoint.LeadOutAngle;
            double leadInLength = otherLeadPoint.LeadInLength;
            double adjustedLeadOutLength = otherLeadPoint.LeadOutLength;
            double leadInRadius = otherLeadPoint.LeadInRadius;
            double leadOutRadius = otherLeadPoint.LeadOutRadius;
            double otherLeadInLength = otherLeadPoint.LeadInLength;
            double leadOutLength = otherLeadPoint.LeadOutLength;
            bool leadInAsArc = otherLeadPoint.IsLeadInAsArcSelected;
            bool leadOutAsArc = otherLeadPoint.IsLeadOutAsArcSelected;
            bool secondLeadInAsArc = otherLeadPoint.IsLeadInAsArcSelected;
            bool secondLeadOutAsArc = otherLeadPoint.IsLeadOutAsArcSelected;
            otherLeadPoint.CuttingDirection = CommonEnums.ERotationDirection.CCW;
            if (!isInner)
            {
                otherLeadPoint.CuttingDirection = CommonEnums.ERotationDirection.CW;
            }
            if (otherLeadPoint.IsModified)
            {
                if (otherLeadPoint.LeadInObject != null)
                {
                    switch (otherLeadPoint.RequireLeadInObject().ObjectType)
                    {
                        case CommonEnums.EShape.Line:
                            {
                                LineParameter? lineParameter = otherLeadPoint.RequireLeadInObject().ShapeParam as LineParameter;
                                leadInLength = (lineParameter ?? throw new UnreachableException("lineParameter has no value.")).Length;
                                IDrawObject? drawObject = null;
                                for (int index = 0; index < shapesToLinesAndCurves.Count; index++)
                                {
                                    bool isPointOnSegment = false;
                                    IDrawObject otherDrawObject = shapesToLinesAndCurves[index];
                                    UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                                    for (int segmentIndex = 0; segmentIndex < polylinePoints.Length - 1; segmentIndex++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints[segmentIndex], polylinePoints[segmentIndex + 1], otherLeadPoint.LiloPointOnShape, hitWidth))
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
                                ArcParameter arcParameter = (ArcParameter)otherLeadPoint.RequireLeadInObject().ShapeParam;
                                double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                                leadInRadius = arcParameter.Radius;
                                otherLeadInLength = arcLenght;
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
                if (otherLeadPoint.LeadOutObject != null)
                {
                    switch (otherLeadPoint.RequireLeadOutObject().ObjectType)
                    {
                        case CommonEnums.EShape.Line:
                            {
                                LineParameter? otherLineParameter = otherLeadPoint.RequireLeadOutObject().ShapeParam as LineParameter;
                                adjustedLeadOutLength = (otherLineParameter ?? throw new UnreachableException("lineParameter2 has no value.")).Length;
                                IDrawObject? thirdDrawObject = null;
                                for (int objectIndex = 0; objectIndex < shapesToLinesAndCurves.Count; objectIndex++)
                                {
                                    bool isPointOnOtherSegment = false;
                                    IDrawObject fourthDrawObject = shapesToLinesAndCurves[objectIndex];
                                    UnitPoint[] otherPolylinePoints = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                                    for (int otherSegmentIndex = 0; otherSegmentIndex < otherPolylinePoints.Length - 1; otherSegmentIndex++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(otherPolylinePoints[otherSegmentIndex], otherPolylinePoints[otherSegmentIndex + 1], otherLeadPoint.LiloPointOnShape, hitWidth))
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
                                    double otherAngle = ((LineParameter)thirdDrawObject.ShapeParam).Angle;
                                    double relativeLeadOutAngle = 0.0 - otherAngle + otherLineParameter.Angle;
                                    leadOutAngle = relativeLeadOutAngle;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter otherArcParameter = (ArcParameter)otherLeadPoint.RequireLeadOutObject().ShapeParam;
                                double otherArcLenght = ArcHelper.GetArcLenght(otherArcParameter);
                                leadOutRadius = otherArcParameter.Radius;
                                leadOutLength = otherArcLenght;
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
            IDrawObject? fifthDrawObject = null;
            int shapeIndexAtPoint = -1;
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(shapesToLinesAndCurves, liloPointOnShape, hitWidth);
            if (tuple == null)
            {
                return false;
            }
            shapeIndexAtPoint = tuple.Item1;
            fifthDrawObject = tuple.Item2;
            if (fifthDrawObject == null)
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
                        List<LoopDetails> otherLoopDetails = LeadHelper.GetLoopDetails(closeShapeTool);
                        if (fifthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnLoopObject(fifthDrawObject, otherLoopDetails);
                            if (loopDetails != null)
                            {
                                clickedOnLoop = true;
                            }
                        }
                        else
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(liloPointOnShape, otherLoopDetails, hitWidth);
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
                        if (!flag && (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(fifthDrawObject, liloPointOnShape, hitWidth, ref otherUnitPoint) || clickedOnLoop))
                        {
                            if (otherUnitPoint == UnitPoint.Empty && clickedOnLoop)
                            {
                                otherUnitPoint = liloPointOnShape;
                            }
                            LeadPoint? leadPoint = LeadPointFactory.CreateOuterCloseShapeLeadAt(newLeadPointManuallyInput, shapeIndexAtPoint, otherUnitPoint);
                            if (leadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref otherLeadPoint, leadPoint);
                                return true;
                            }
                        }
                    }
                    if (updateLeadPointInput != null)
                    {
                        UnitPoint thirdUnitPoint = UnitPoint.Empty;
                        if (!flag && (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(fifthDrawObject, liloPointOnShape, hitWidth, ref thirdUnitPoint) || clickedOnLoop))
                        {
                            if (thirdUnitPoint == UnitPoint.Empty && clickedOnLoop)
                            {
                                thirdUnitPoint = liloPointOnShape;
                            }
                            LeadPoint? secondLeadPoint = LeadPointFactory.RecreateOuterCloseShapeLeadAt(updateLeadPointInput, shapeIndexAtPoint, thirdUnitPoint, hitWidth);
                            if (secondLeadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref otherLeadPoint, secondLeadPoint);
                                return true;
                            }
                        }
                    }
                    if (updateLeadPointInput != null && updateLeadPointInput.RequireOldLeadPoint().IsGeneratedBasedOnNewStrategy)
                    {
                        if (!otherLeadPoint.IsModified || updateLeadPointInput.RequireOldLeadPoint().IsGeneratedBasedOnNewStrategy)
                        {
                            if (!isLoopHandled)
                            {
                                LeadHelper.ApplyLeadSettings(ref otherLeadPoint, updateLeadPointInput.Configuration.DefaultLeadSettings);
                            }
                            else
                            {
                                LeadHelper.ApplyLeadSettings(ref otherLeadPoint, updateLeadPointInput.Configuration.AlternativeLeadSettings);
                            }
                        }
                        otherLeadPoint.CuttingDirection = CommonEnums.ERotationDirection.CW;
                        leadInAngle = otherLeadPoint.LeadInAngle;
                        leadOutAngle = otherLeadPoint.LeadOutAngle;
                        leadInLength = otherLeadPoint.LeadInLength;
                        adjustedLeadOutLength = otherLeadPoint.LeadOutLength;
                        leadInRadius = otherLeadPoint.LeadInRadius;
                        leadOutRadius = otherLeadPoint.LeadOutRadius;
                        otherLeadInLength = otherLeadPoint.LeadInLength;
                        leadOutLength = otherLeadPoint.LeadOutLength;
                        leadInAsArc = otherLeadPoint.IsLeadInAsArcSelected;
                        leadOutAsArc = otherLeadPoint.IsLeadOutAsArcSelected;
                        secondLeadInAsArc = otherLeadPoint.IsLeadInAsArcSelected;
                        secondLeadOutAsArc = otherLeadPoint.IsLeadOutAsArcSelected;
                    }
                }
                if (!isInner)
                {
                    if (fifthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                    if ((!otherLeadPoint.IsModified || (updateLeadPointInput ?? throw new UnreachableException("updateLeadPointInput has no value.")).OldLeadPoint?.IsGeneratedBasedOnNewStrategy == true) && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                    {
                        secondLeadInAsArc = true;
                        secondLeadOutAsArc = true;
                        otherLeadPoint.IsLeadInAsArcSelected = true;
                        otherLeadPoint.IsLeadOutAsArcSelected = true;
                        if (!isLoopHandled)
                        {
                            if (fifthDrawObject.ObjectType == CommonEnums.EShape.Circle)
                            {
                                leadInRadius = 2.0 * cuttingOffset;
                                otherLeadInLength = leadInRadius * 2.0 * 3.14 / 2.0;
                                leadOutRadius = 2.0 * cuttingOffset;
                                leadOutLength = leadOutRadius * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                leadInRadius = 3.0 * cuttingOffset;
                                otherLeadInLength = leadInRadius * 2.0 * 3.14 / 5.0;
                                leadOutRadius = 3.0 * cuttingOffset;
                                leadOutLength = 1.5 * cuttingOffset;
                            }
                            otherLeadPoint.LeadInRadius = leadInRadius;
                            otherLeadPoint.LeadOutRadius = leadOutRadius;
                            otherLeadPoint.LeadInLength = otherLeadInLength;
                            otherLeadPoint.LeadOutLength = leadOutLength;
                        }
                    }
                }
                if (isInner && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings && ShapeHelper.GetCollectionType(shapesToLinesAndCurves, ignoreGenerated: true) == CommonEnums.DrawingObjectCollectionType.OnlyLines)
                {
                    UnitPoint fourthUnitPoint = UnitPoint.Empty;
                    if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(fifthDrawObject, liloPointOnShape, hitWidth, ref fourthUnitPoint))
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
                                LeadHelper.CopyLeadValues(ref otherLeadPoint, innerCloseShapeLeadAt);
                                otherLeadPoint.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                        if (updateLeadPointInput != null)
                        {
                            LeadPoint? otherSecondLeadPoint = LeadPointFactory.RecreateInnerCloseShapeLeadAt(updateLeadPointInput, shapeIndexAtPoint, fourthUnitPoint);
                            if (otherSecondLeadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref otherLeadPoint, otherSecondLeadPoint);
                                otherLeadPoint.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                    }
                }
                if (isInner && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                {
                    leadInAsArc = true;
                    leadOutAsArc = true;
                    otherLeadPoint.IsLeadInAsArcSelected = true;
                    otherLeadPoint.IsLeadOutAsArcSelected = true;
                    leadOutAsArc = false;
                    otherLeadPoint.IsLeadOutAsArcSelected = false;
                    if (!otherLeadPoint.IsModified && !isLoopHandled)
                    {
                        leadInRadius = 3.0 * cuttingOffset;
                        otherLeadInLength = leadInRadius * 2.0 * 3.14 / 5.0;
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
                            otherLeadPoint.IsLeadOutAsArcSelected = false;
                            leadOutLength = CommonConstants.MMScan;
                            leadOutRadius = leadOutLength;
                            adjustedLeadOutLength = leadOutLength;
                        }
                        otherLeadPoint.LeadInRadius = leadInRadius;
                        otherLeadPoint.LeadOutRadius = leadOutRadius;
                        otherLeadPoint.LeadInLength = otherLeadInLength;
                        otherLeadPoint.LeadOutLength = leadOutLength;
                        if (configuration.IsLaserMachine)
                        {
                            LeadStrategyHelper.ResetValues(ref leadOutLength, ref leadOutRadius);
                            LeadStrategyHelper.ResetLeadOut(otherLeadPoint);
                        }
                        if (fifthDrawObject.ObjectType == CommonEnums.EShape.Circle)
                        {
                            if (!configuration.UseManualLeadInLeadOutSettings && !otherLeadPoint.IsModified)
                            {
                                CircleParameter circleParameter = (CircleParameter)fifthDrawObject.ShapeParam;
                                double radius = circleParameter.Radius;
                                double diameter = radius * 2.0;
                                if (configuration.IsLaserMachine)
                                {
                                    if (diameter <= 3.0 * CommonConstants.MMScan)
                                    {
                                        leadInRadius = radius / 2.0;
                                        otherLeadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                        otherLeadPoint.LeadInRadius = leadInRadius;
                                        otherLeadPoint.LeadInLength = otherLeadInLength;
                                    }
                                }
                                else if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    leadInRadius = diameter / 4.0;
                                    otherLeadInLength = 0.79 * diameter;
                                    otherLeadPoint.LeadInRadius = leadInRadius;
                                    otherLeadPoint.LeadInLength = otherLeadInLength;
                                }
                            }
                        }
                        else if (fifthDrawObject.ObjectType == CommonEnums.EShape.Curve && !configuration.UseManualLeadInLeadOutSettings && !otherLeadPoint.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)fifthDrawObject.ShapeParam;
                            double otherRadius = curveParameter.Radius;
                            double secondDiameter = otherRadius * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (secondDiameter <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = otherRadius / 2.0;
                                    otherLeadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    otherLeadPoint.LeadInRadius = leadInRadius;
                                    otherLeadPoint.LeadInLength = otherLeadInLength;
                                }
                            }
                            else if (secondDiameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = secondDiameter / 4.0;
                                otherLeadInLength = 0.79 * secondDiameter;
                                otherLeadPoint.LeadInRadius = leadInRadius;
                                otherLeadPoint.LeadInLength = otherLeadInLength;
                            }
                        }
                        Configuration otherConfiguration = Configuration.GetConfiguration();
                        if (LeadStrategyHelper.IsValidConfigurationForInnnerLeadOutZero(otherConfiguration.MachineId, otherConfiguration.MaterialId, otherConfiguration.MaterialTypeId, otherConfiguration.MaterialThicknessId))
                        {
                            leadOutLength = 0.0;
                            leadOutRadius = 0.0;
                            adjustedLeadOutLength = 0.0;
                            otherLeadPoint.LeadOutRadius = leadOutRadius;
                            otherLeadPoint.LeadOutLength = leadOutLength;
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
                    isSideAndBevelTransitionApplicable = IsSideAndBevelTransitionApplicable(fifthDrawObject);
                }
                if (isSideAndBevelTransitionApplicable)
                {
                    if (isInner)
                    {
                        leadInAsArc = false;
                        leadOutAsArc = false;
                        otherLeadPoint.IsLeadInAsArcSelected = false;
                        otherLeadPoint.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        secondLeadInAsArc = false;
                        secondLeadOutAsArc = false;
                        otherLeadPoint.IsLeadInAsArcSelected = false;
                        otherLeadPoint.IsLeadOutAsArcSelected = false;
                        leadInAngle = 90.0;
                        leadOutAngle = 45.0;
                    }
                }
                while (true)
                {
                    bool isValidLeadInOutPoints;
                    switch (fifthDrawObject)
                    {
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                UnitPoint firstSecondUnitPoint = fifthDrawObject.ShapeParam.Points[0];
                                UnitPoint secondSecondUnitPoint = fifthDrawObject.ShapeParam.Points[1];
                                unitPoint = LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref firstSecondUnitPoint, ref secondSecondUnitPoint, ref liloPointOnShape, isUnbounded: false);
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(secondSecondUnitPoint.X, 0.01) && unitPoint.Y.AbsoluteEqualsInPrecision(secondSecondUnitPoint.Y, 0.01))
                                {
                                    if (shapeIndexAtPoint == shapesToLinesAndCurves.Count - 1)
                                    {
                                        shapeIndexAtPoint = 0;
                                        fifthDrawObject = shapesToLinesAndCurves[0];
                                    }
                                    else
                                    {
                                        shapeIndexAtPoint++;
                                        fifthDrawObject = shapesToLinesAndCurves[shapeIndexAtPoint];
                                    }
                                    continue;
                                }
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(firstSecondUnitPoint.X, 0.01) && unitPoint.Y.AbsoluteEqualsInPrecision(firstSecondUnitPoint.Y, 0.01))
                                {
                                    int count = shapesToLinesAndCurves.Count;
                                    IDrawObject sixthDrawObject = shapesToLinesAndCurves[shapeIndexAtPoint];
                                    IDrawObject seventhDrawObject = shapesToLinesAndCurves[(count + shapeIndexAtPoint - 1) % count];
                                    LineParameter thirdLineParameter = (LineParameter)sixthDrawObject.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(sixthDrawObject);
                                    double otherShapeAngle = ShapeHelper.GetShapeAngle(seventhDrawObject);
                                    otherLeadPoint.LiloPointOnShape = thirdLineParameter.StartPoint;
                                    if ((secondLeadInAsArc && !isInner) || (leadInAsArc && isInner))
                                    {
                                        if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double arcInSweep = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection != otherLeadPoint.CuttingDirection)
                                            {
                                                leadInArcCenterPoint = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), leadInRadius, isRounded: false);
                                            }
                                            double arcInBaseAngle = LineHelper.LineAngle(leadInArcCenterPoint, otherLeadPoint.LiloPointOnShape);
                                            double arcInAngle = arcInBaseAngle - arcInSweep;
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection != otherLeadPoint.CuttingDirection)
                                            {
                                                arcInAngle = arcInBaseAngle + arcInSweep;
                                            }
                                            otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, arcInAngle, isDegrees: true);
                                            otherLeadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            otherLeadPoint.LeadInPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadInArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double lineInAngle = shapeAngle + 180.0 - leadInAngle;
                                        otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, leadInLength, lineInAngle, isDegrees: true);
                                        if (!contour.IsLeadPointValid(otherLeadPoint.LeadInPoint, otherLeadPoint.IsOuterLead))
                                        {
                                            lineInAngle += 180.0;
                                            otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, leadInLength, lineInAngle, isDegrees: true);
                                        }
                                    }
                                    if ((secondLeadOutAsArc && !isInner) || (leadOutAsArc && isInner))
                                    {
                                        if (secondLeadOutAsArc && !isInner && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            otherLeadPoint.LeadOutPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadOutArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                        else if (leadOutAsArc && isInner && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            otherLeadPoint.LeadOutPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadOutArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double arcOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(otherShapeAngle + 90.0), leadOutRadius, isRounded: false);
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection != otherLeadPoint.CuttingDirection)
                                            {
                                                leadOutArcCenterPoint = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(otherShapeAngle - 90.0), leadOutRadius, isRounded: false);
                                            }
                                            double arcOutBaseAngle = LineHelper.LineAngle(leadOutArcCenterPoint, otherLeadPoint.LiloPointOnShape);
                                            double arcOutAngle = arcOutBaseAngle + arcOutSweep;
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection != otherLeadPoint.CuttingDirection)
                                            {
                                                arcOutAngle = arcOutBaseAngle - arcOutSweep;
                                            }
                                            if (adjustedLeadOutLength == 0.0)
                                            {
                                                arcOutAngle = 0.0;
                                            }
                                            otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, arcOutAngle, isDegrees: true);
                                            otherLeadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!otherLeadPoint.IsModified && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double lineOutAngle = otherShapeAngle + leadOutAngle;
                                        if (adjustedLeadOutLength == 0.0)
                                        {
                                            lineOutAngle = 0.0;
                                        }
                                        otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, adjustedLeadOutLength, lineOutAngle, isDegrees: true);
                                        if (!contour.IsLeadPointValid(otherLeadPoint.LeadOutPoint, otherLeadPoint.IsOuterLead))
                                        {
                                            lineOutAngle += 180.0;
                                            otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, adjustedLeadOutLength, lineOutAngle, isDegrees: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(otherLeadPoint);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref otherLeadPoint, isInner);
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
                                    otherLeadPoint.LiloPointOnShape = unitPoint;
                                    if ((secondLeadInAsArc && !isInner) || (leadInAsArc && isInner))
                                    {
                                        if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double curveInSweep = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                                            double curveInBaseAngle = LineHelper.LineAngle(otherLeadInArcCenterPoint, otherLeadPoint.LiloPointOnShape);
                                            double curveInAngle = curveInBaseAngle - curveInSweep;
                                            if ((!isInner && otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW) || (isInner && otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW))
                                            {
                                                curveInAngle = curveInBaseAngle + curveInSweep;
                                            }
                                            otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, curveInAngle, isDegrees: true);
                                            otherLeadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            otherLeadPoint.LeadInPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadInArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double curveLineInAngle = num + 180.0 - leadInAngle;
                                        otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, leadInLength, curveLineInAngle, isDegrees: true);
                                        CloseShapeTool closeShape = contour;
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. otherLeadPoint.DrawObjects]);
                                            if (closeShapeFromShapes != null)
                                            {
                                                closeShapeFromShapes.IsOuterShape = contour.IsOuterShape;
                                                closeShape = closeShapeFromShapes;
                                            }
                                        }
                                        if (!closeShape.IsLeadPointValid(otherLeadPoint.LeadInPoint, otherLeadPoint.IsOuterLead))
                                        {
                                            curveLineInAngle += 180.0;
                                            otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, leadInLength, curveLineInAngle, isDegrees: true);
                                        }
                                    }
                                    if ((secondLeadOutAsArc && !isInner) || (leadOutAsArc && isInner))
                                    {
                                        if (secondLeadOutAsArc && !isInner && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            otherLeadPoint.LeadOutPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadOutArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                        else if (leadOutAsArc && isInner && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            otherLeadPoint.LeadOutPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadOutArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double curveOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, isRounded: false);
                                            double curveOutBaseAngle = LineHelper.LineAngle(otherLeadOutArcCenterPoint, otherLeadPoint.LiloPointOnShape);
                                            double curveOutAngle = curveOutBaseAngle + curveOutSweep;
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection != otherLeadPoint.CuttingDirection)
                                            {
                                                curveOutAngle = curveOutBaseAngle - curveOutSweep;
                                            }
                                            if (leadOutRadius == 0.0)
                                            {
                                                curveOutAngle = 0.0;
                                            }
                                            otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, curveOutAngle, isDegrees: true);
                                            otherLeadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!otherLeadPoint.IsModified && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double curveLineOutAngle = num + leadOutAngle;
                                        if (!otherLeadPoint.IsModified && otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection != otherLeadPoint.CuttingDirection)
                                        {
                                            curveLineOutAngle = num - leadOutAngle;
                                        }
                                        if (adjustedLeadOutLength == 0.0)
                                        {
                                            curveLineOutAngle = 0.0;
                                        }
                                        otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, adjustedLeadOutLength, curveLineOutAngle, isDegrees: true);
                                        CloseShapeTool otherCloseShape = contour;
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool? otherCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. otherLeadPoint.DrawObjects]);
                                            if (otherCloseShapeFromShapes != null)
                                            {
                                                otherCloseShapeFromShapes.IsOuterShape = contour.IsOuterShape;
                                                otherCloseShape = otherCloseShapeFromShapes;
                                            }
                                        }
                                        if (!otherCloseShape.IsLeadPointValid(otherLeadPoint.LeadOutPoint, otherLeadPoint.IsOuterLead))
                                        {
                                            curveLineOutAngle += 180.0;
                                            otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, adjustedLeadOutLength, curveLineOutAngle, isDegrees: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(otherLeadPoint);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref otherLeadPoint, isInner);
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
                                            IsGenerated = fifthDrawObject.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = fifthDrawObject.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(fifthDrawObject.ShapeParam.Bevel),
                                            IsLastCut = fifthDrawObject.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = fifthDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstSecondUnitPoint, unitPoint)
                                        {
                                            IsGenerated = fifthDrawObject.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = fifthDrawObject.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(fifthDrawObject.ShapeParam.Bevel),
                                            IsLastCut = fifthDrawObject.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = fifthDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        leadPlaced = true;
                                    }
                                }
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Curve }:
                            {
                                bool usedEndpointFallback = false;
                                CurveTool curveTool = (CurveTool)fifthDrawObject;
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
                                        fifthDrawObject = shapesToLinesAndCurves[0];
                                    }
                                    else
                                    {
                                        shapeIndexAtPoint++;
                                        fifthDrawObject = shapesToLinesAndCurves[shapeIndexAtPoint];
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
                                otherLeadPoint.LiloPointOnShape = unitPoint;
                                if (isInner)
                                {
                                    if (leadInAsArc)
                                    {
                                        if (!otherLeadPoint.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            LeadStrategyHelper.GetInnerLeadInRadiusAndLengthForSmallCurvyObject(leadInAsArc, fifthDrawObject, ref leadInRadius, ref otherLeadInLength);
                                            otherLeadPoint.LeadInRadius = leadInRadius;
                                            otherLeadPoint.LeadInLength = otherLeadInLength;
                                        }
                                        bool isCurveCenterPointInsideShape = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double innerInSweep = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCurveCenterPointInsideShape ? (num + 180.0) : num), leadInRadius, isRounded: false);
                                            double innerInAngle = isCurveCenterPointInsideShape ? (num - innerInSweep) : (num + 180.0 - innerInSweep);
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                innerInAngle = isCurveCenterPointInsideShape ? (num + innerInSweep) : (num + 180.0 + innerInSweep);
                                            }
                                            otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, innerInAngle, isDegrees: true);
                                            otherLeadPoint.LeadInArcCenterPoint = thirdLeadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            otherLeadPoint.LeadInPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadInArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool? thirdCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. otherLeadPoint.DrawObjects]);
                                            if (thirdCloseShapeFromShapes != null)
                                            {
                                                thirdCloseShapeFromShapes.IsOuterShape = contour.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!otherLeadPoint.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double innerLineInAngle = num - 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            innerLineInAngle += 180.0;
                                        }
                                        otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, leadInLength, innerLineInAngle, isDegrees: true);
                                    }
                                    if (leadOutAsArc)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            CloseShapeTool thirdCloseShape = closeShapeTool;
                                            if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                            {
                                                CloseShapeTool? fourthCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. otherLeadPoint.DrawObjects]);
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
                                            otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(thirdLeadOutArcCenterPoint, leadOutRadius, innerOutAngle, isDegrees: true);
                                            otherLeadPoint.LeadOutArcCenterPoint = thirdLeadOutArcCenterPoint;
                                        }
                                        else
                                        {
                                            otherLeadPoint.LeadOutPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadOutArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!otherLeadPoint.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double innerLineOutAngle = num + 90.0 + leadOutAngle;
                                        if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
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
                                        otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, adjustedLeadOutLength, innerLineOutAngle, isDegrees: true);
                                    }
                                }
                                else
                                {
                                    if (secondLeadInAsArc)
                                    {
                                        bool isInCenterInside = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double cornerInSweep = otherLeadInLength * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                            UnitPoint fourthLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isInCenterInside ? num : (num + 180.0)), leadInRadius, isRounded: false);
                                            double cornerInAngle = isInCenterInside ? (num + 180.0 - cornerInSweep) : (num - cornerInSweep);
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                cornerInAngle = isInCenterInside ? (num + cornerInSweep + 180.0) : (num + cornerInSweep);
                                            }
                                            otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(fourthLeadInArcCenterPoint, leadInRadius, cornerInAngle, isDegrees: true);
                                            otherLeadPoint.LeadInArcCenterPoint = fourthLeadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            otherLeadPoint.LeadInPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadInArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!otherLeadPoint.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = otherLeadInLength * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                        }
                                        double cornerLineInAngle = num + 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            cornerLineInAngle += 180.0;
                                        }
                                        otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, leadInLength, cornerLineInAngle, isDegrees: true);
                                    }
                                    if (secondLeadOutAsArc)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            bool isCornerOutCenterInside = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                            double cornerOutSweep = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                            UnitPoint fourthLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCornerOutCenterInside ? num : (num + 180.0)), leadOutRadius, isRounded: false);
                                            double cornerOutAngle = isCornerOutCenterInside ? (num + 180.0 + cornerOutSweep) : (num + cornerOutSweep);
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                cornerOutAngle = isCornerOutCenterInside ? (num - cornerOutSweep + 180.0) : (num - cornerOutSweep);
                                            }
                                            otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(fourthLeadOutArcCenterPoint, leadOutRadius, cornerOutAngle, isDegrees: true);
                                            otherLeadPoint.LeadOutArcCenterPoint = fourthLeadOutArcCenterPoint;
                                        }
                                        else
                                        {
                                            otherLeadPoint.LeadOutPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadOutArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!otherLeadPoint.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                        }
                                        double cornerLineOutAngle = num - 90.0 + leadOutAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            cornerLineOutAngle += 180.0;
                                        }
                                        otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, adjustedLeadOutLength, cornerLineOutAngle, isDegrees: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(otherLeadPoint);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref otherLeadPoint, isInner);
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
                                    CurveParameter otherCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, otherLeadPoint.LiloPointOnShape, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter otherShapeParam = otherCurveParameter;
                                    CurveParameter thirdCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, otherLeadPoint.LiloPointOnShape, curveTool.CurveParam.Direction)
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
                                            fifthDrawObject = shapesToLinesAndCurves[0];
                                        }
                                        else
                                        {
                                            shapeIndexAtPoint++;
                                            fifthDrawObject = shapesToLinesAndCurves[shapeIndexAtPoint];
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
                                CircleParameter otherCircleParameter = (CircleParameter)fifthDrawObject.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(otherCircleParameter.CenterPoint, otherCircleParameter.Radius, liloPointOnShape, 0.0001);
                                num = LineHelper.LineAngle(otherCircleParameter.CenterPoint, unitPoint);
                                otherLeadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(otherCircleParameter.CenterPoint, otherCircleParameter.Radius, num, isDegrees: true);
                                if (isInner)
                                {
                                    if (leadInAsArc)
                                    {
                                        if (!otherLeadPoint.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            LeadStrategyHelper.GetInnerLeadInRadiusAndLengthForSmallCurvyObject(leadInAsArc, fifthDrawObject, ref leadInRadius, ref otherLeadInLength);
                                            otherLeadPoint.LeadInRadius = leadInRadius;
                                            otherLeadPoint.LeadInLength = otherLeadInLength;
                                        }
                                        if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double lineInSweep = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint lineInCenter = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadInRadius, isRounded: false);
                                            double lineArcInAngle = num - lineInSweep;
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                lineArcInAngle = num + lineInSweep;
                                            }
                                            otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(lineInCenter, leadInRadius, lineArcInAngle, isDegrees: true);
                                            otherLeadPoint.LeadInArcCenterPoint = lineInCenter;
                                        }
                                        else
                                        {
                                            otherLeadPoint.LeadInPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadInArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!otherLeadPoint.IsModified && !isLoopHandled && !(configuration ?? throw new UnreachableException("configuration has no value.")).UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double straightInAngle = num - 90.0 - leadInAngle;
                                        otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, leadInLength, straightInAngle, isDegrees: true);
                                    }
                                    if (otherLeadPoint.IsLeadOutAsArcSelected)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double lineOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint lineOutCenter = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadOutRadius, isRounded: false);
                                            double lineArcOutAngle = num + lineOutSweep;
                                            otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(lineOutCenter, leadOutRadius, lineArcOutAngle, isDegrees: true);
                                            otherLeadPoint.LeadOutArcCenterPoint = lineOutCenter;
                                        }
                                        else
                                        {
                                            otherLeadPoint.LeadOutPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadOutArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!otherLeadPoint.IsModified && !isLoopHandled && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double straightOutAngle = num + 90.0 + leadOutAngle;
                                        if (adjustedLeadOutLength == 0.0)
                                        {
                                            straightOutAngle = 0.0;
                                        }
                                        if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            straightOutAngle = num - 90.0 - leadOutAngle;
                                        }
                                        otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, adjustedLeadOutLength, straightOutAngle, isDegrees: true);
                                    }
                                }
                                else
                                {
                                    if (secondLeadInAsArc)
                                    {
                                        if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double polyInSweep = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint polyInCenter = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, isRounded: false);
                                            double polyArcInAngle = num - polyInSweep + 180.0;
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                polyArcInAngle = num - 180.0 + polyInSweep;
                                            }
                                            otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(polyInCenter, leadInRadius, polyArcInAngle, isDegrees: true);
                                            otherLeadPoint.LeadInArcCenterPoint = polyInCenter;
                                        }
                                        else
                                        {
                                            otherLeadPoint.LeadInPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadInArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double polyLineInAngle = num + 90.0 - leadInAngle;
                                        otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, leadInLength, polyLineInAngle, isDegrees: true);
                                    }
                                    if (secondLeadOutAsArc)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double polyOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint polyOutCenter = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadOutRadius, isRounded: false);
                                            double polyArcOutAngle = num + polyOutSweep + 180.0;
                                            if (otherLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                polyArcOutAngle = num + 180.0 - polyOutSweep;
                                            }
                                            if (adjustedLeadOutLength == 0.0)
                                            {
                                                polyArcOutAngle = 0.0;
                                            }
                                            otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(polyOutCenter, leadOutRadius, polyArcOutAngle, isDegrees: true);
                                            otherLeadPoint.LeadOutArcCenterPoint = polyOutCenter;
                                        }
                                        else
                                        {
                                            otherLeadPoint.LeadOutPoint = otherLeadPoint.LiloPointOnShape;
                                            otherLeadPoint.LeadOutArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double polyLineOutAngle = num - 90.0 + leadOutAngle;
                                        if (adjustedLeadOutLength == 0.0)
                                        {
                                            polyLineOutAngle = 0.0;
                                        }
                                        otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadPoint.LiloPointOnShape, adjustedLeadOutLength, polyLineOutAngle, isDegrees: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(otherLeadPoint);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref otherLeadPoint, isInner);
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
                                    CommonEnums.EArc3PDirection otherDirection = isInner ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                    CurveParameter fourthCurveParameter = new(otherCircleParameter.CenterPoint, otherCircleParameter.Radius, num, endAngle)
                                    {
                                        Direction = otherDirection,
                                        IsGenerated = otherCircleParameter.IsGenerated,
                                        IsConvertedToNormal = otherCircleParameter.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(otherCircleParameter.Bevel),
                                        IsLastCut = otherCircleParameter.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = otherCircleParameter.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam = fourthCurveParameter;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                    CurveParameter secondCurveParameter = new(otherCircleParameter.CenterPoint, otherCircleParameter.Radius, endAngle, num)
                                    {
                                        Direction = otherDirection,
                                        IsGenerated = otherCircleParameter.IsGenerated,
                                        IsConvertedToNormal = otherCircleParameter.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(otherCircleParameter.Bevel),
                                        IsLastCut = otherCircleParameter.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = otherCircleParameter.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter secondShapeParam = secondCurveParameter;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, secondShapeParam));
                                    leadPlaced = true;
                                }
                                break;
                            }
                        default:
                            {
                                UnitPoint[] secondPolylinePoints = fifthDrawObject.GetPolylinePoints(isAllPoints: true);
                                int otherCount = 0;
                                for (int pointIndex = 0; pointIndex < secondPolylinePoints.Length - 1; pointIndex++)
                                {
                                    if (LineHelper.IsPointInLine(secondPolylinePoints[pointIndex], secondPolylinePoints[pointIndex + 1], liloPointOnShape, hitWidth))
                                    {
                                        num = LineHelper.LineAngle(secondPolylinePoints[pointIndex], secondPolylinePoints[pointIndex + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(secondPolylinePoints[pointIndex], secondPolylinePoints[pointIndex + 1], liloPointOnShape, isUnbounded: false);
                                        otherCount = pointIndex;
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
                                otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, otherLeadInLength, segmentInAngle, isDegrees: true);
                                otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, segmentOutAngle, isDegrees: true);
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    LeadStrategyHelper.ResetLeadOut(otherLeadPoint);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref otherLeadPoint, isInner);
                                if (!isValidLeadInOutPoints)
                                {
                                    otherLeadPoint.LeadInPoint = PointAtOppositeAngle(unitPoint, otherLeadInLength, segmentInAngle);
                                    otherLeadPoint.LeadOutPoint = PointAtOppositeAngle(unitPoint, leadOutLength, segmentOutAngle);
                                    isValidLeadInOutPoints = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref otherLeadPoint, isInner);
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
                                    List<UnitPoint> unitPoints = [unitPoint, .. secondPolylinePoints.Skip(otherCount)];
                                    UnitPoint[] P = [.. unitPoints];
                                    PolyLineParameter fourthShapeParam = new(ref P);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, fourthShapeParam));
                                    unitPoints.Clear();
                                    unitPoints.AddRange(secondPolylinePoints.Take(otherCount));
                                    unitPoints.Add(unitPoint);
                                    P = [.. unitPoints];
                                    fourthShapeParam = new PolyLineParameter(ref P);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, fourthShapeParam));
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
                                    IDrawObject eighthDrawObject = ellipsePolyLineAtAngle;
                                    int polyLineIndex = otherDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                    if (polyLineIndex != -1)
                                    {
                                        polyLineIndex = (polyLineIndex == 0) ? (otherDrawObjects.Count - 1) : (polyLineIndex - 1);
                                        eighthDrawObject = otherDrawObjects[polyLineIndex];
                                    }
                                    otherLeadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                    UnitPoint firstUnitPoint = eighthDrawObject.ShapeParam.Points[0];
                                    UnitPoint secondUnitPoint = eighthDrawObject.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                                    if (isInner)
                                    {
                                        if (leadInAsArc)
                                        {
                                            if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
                                            {
                                                double splitInSweep = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint splitInCenter = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                                                double splitInBaseAngle = LineHelper.LineAngle(splitInCenter, otherLeadPoint.LiloPointOnShape);
                                                double splitInAngle = splitInBaseAngle - splitInSweep;
                                                otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(splitInCenter, leadInRadius, splitInAngle, isDegrees: true);
                                                otherLeadPoint.LeadInArcCenterPoint = splitInCenter;
                                            }
                                            else
                                            {
                                                otherLeadPoint.LeadInPoint = otherLeadPoint.LiloPointOnShape;
                                                otherLeadPoint.LeadInArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                            }
                                        }
                                        if (otherLeadPoint.IsLeadOutAsArcSelected)
                                        {
                                            if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                            {
                                                double splitOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint splitOutCenter = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, isRounded: false);
                                                double splitOutBaseAngle = LineHelper.LineAngle(splitOutCenter, otherLeadPoint.LiloPointOnShape);
                                                double splitOutAngle = splitOutBaseAngle + splitOutSweep;
                                                otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(splitOutCenter, leadOutRadius, splitOutAngle, isDegrees: true);
                                                otherLeadPoint.LeadOutArcCenterPoint = splitOutCenter;
                                            }
                                            else
                                            {
                                                otherLeadPoint.LeadOutPoint = otherLeadPoint.LiloPointOnShape;
                                                otherLeadPoint.LeadOutArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (secondLeadInAsArc)
                                        {
                                            if (otherLeadInLength != 0.0 && leadInRadius != 0.0)
                                            {
                                                double nextInSweep = otherLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint nextInCenter = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                                                double nextInBaseAngle = LineHelper.LineAngle(nextInCenter, otherLeadPoint.LiloPointOnShape);
                                                double nextInAngle = nextInBaseAngle - nextInSweep;
                                                otherLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(nextInCenter, leadInRadius, nextInAngle, isDegrees: true);
                                                otherLeadPoint.LeadInArcCenterPoint = nextInCenter;
                                            }
                                            else
                                            {
                                                otherLeadPoint.LeadInPoint = otherLeadPoint.LiloPointOnShape;
                                                otherLeadPoint.LeadInArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                            }
                                        }
                                        if (secondLeadOutAsArc)
                                        {
                                            if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                            {
                                                double nextOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint nextOutCenter = HitUtil.LineEndpoint(otherLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, isRounded: false);
                                                double nextOutBaseAngle = LineHelper.LineAngle(nextOutCenter, otherLeadPoint.LiloPointOnShape);
                                                double nextOutAngle = nextOutBaseAngle + nextOutSweep;
                                                otherLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(nextOutCenter, leadOutRadius, nextOutAngle, isDegrees: true);
                                                otherLeadPoint.LeadOutArcCenterPoint = nextOutCenter;
                                            }
                                            else
                                            {
                                                otherLeadPoint.LeadOutPoint = otherLeadPoint.LiloPointOnShape;
                                                otherLeadPoint.LeadOutArcCenterPoint = otherLeadPoint.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        LeadStrategyHelper.ResetLeadOut(otherLeadPoint);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref otherLeadPoint, isInner);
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
                        switch (fifthDrawObject.ObjectType)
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
                        otherLeadPoint.DrawObjects.Clear();
                        otherLeadPoint.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                        if (hasSideAndBevelTransition)
                        {
                            List<IDrawObject>? thirdDrawObjects = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(otherLeadPoint.DrawObjects, otherLeadPoint.CuttingDirection, isOuterShape: true, isPreview: false);
                            if (thirdDrawObjects == null)
                            {
                                isValidLeadInOutPoints = false;
                            }
                            if (isValidLeadInOutPoints && thirdDrawObjects != null)
                            {
                                otherLeadPoint.DrawObjects.Clear();
                                otherLeadPoint.DrawObjects.AddRange(thirdDrawObjects);
                                isValidLeadInOutPoints = LeadStrategyHelper.TryApplyLeadBevels(otherLeadPoint);
                            }
                            if (!isValidLeadInOutPoints)
                            {
                                return false;
                            }
                        }
                        if (LeadHelper.HasLeadInPoint(otherLeadPoint))
                        {
                            LeadHelper.SetPiercingHoleForLead(otherLeadPoint, cuttingOffset, configuration.IsLaserMachine);
                        }
                        if (otherLeadPoint.IsGeneratedBasedOnNewStrategy)
                        {
                            otherLeadPoint.IsGeneratedBasedOnNewStrategy = false;
                        }
                    }
                    if (isInner || updateLeadPointInput == null || !updateLeadPointInput.RequireOldLeadPoint().IsGeneratedBasedOnNewStrategy || isValidLeadInOutPoints || isLoopHandled)
                    {
                        if (isValidLeadInOutPoints && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                        {
                            LeadStrategyHelper.ResetLeadOut(otherLeadPoint);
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
            LeadHelper.CopyLeadValues(ref otherLeadPoint, thirdSecondLeadPoint);
            return true;
        }

        private static UnitPoint PointAtOppositeAngle(UnitPoint unitPoint, double leadOutLength, double angle)
        {
            return CircleHelper.PointOnCircle(unitPoint, leadOutLength, 180.0 + angle, isDegrees: true);
        }

    }
}
