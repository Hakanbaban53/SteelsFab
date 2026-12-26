using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.Data.Providers;
using SteelsFab.Data.Model;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LeadStrategyHelper
    {
        private class LeadEdgePair
        {
            public required LeadEdge LeadEdge2 { get; set; }

            public required LeadEdge LeadEdge3 { get; set; }
        }

        private class LeadEdge
        {
            private UnitPoint unitPoint;

            private UnitPoint point;

            public required IDrawObject EdgeLine { get; set; }

            public UnitPoint StartPoint
            {
                get => unitPoint;
                set => unitPoint = value;
            }

            public UnitPoint Point
            {
                get => point;
                set => point = value;
            }
        }

        private static LeadEdgePair? leadEdgePair;

        private static LeadPoint? MOldLeadPoint { get; set; }

        private static double MExtraOffsetDistance { get; set; }

        internal static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, LeadPoint leadPoint, List<CAMShapeTool> nestedShapes, ref bool isAllowedToValidate, Func<bool>? func27, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0, bool canUseAlternativeLeadSettings, bool moveOnly = false)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            bool flag = closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            bool hasLoops = LoopHelper.HasLoops(leadPoint.DrawObjects);
            string id = closeShapeTool.Id;
            List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref drawObjects);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(drawObjects, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            CloseShapeTool closeShape = (CloseShapeTool)closeShapeTool.Clone();
            closeShape.Id = id;
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(drawObjects);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            int count = drawObjects.Count;
            bool leadRejected = false;
            List<LoopDetails> otherLoopDetails = [];
            if (hasLoops)
            {
                otherLoopDetails = LeadHelper.GetLoopDetails(closeShape);
                LeadHelper.RemoveLoops(otherLoopDetails, closeShape.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(otherLoopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(otherLoopDetails, drawObjects);
            }
            List<IDrawObject> list = [];
            if (leadLocationStrategy0 != CuttingOrderHelper.GetDefaultLeadLocation())
            {
                list = CuttingOrderHelper.ArrangeObjectsByLeadLocation(leadLocationStrategy0, drawObjects);
            }
            else
            {
                list = CuttingOrderHelper.GetRightBottomObjects(drawObjects);
                list = [.. list.Where(drawObject2 => !LeadHelper.HasMicroJoint(drawObject2))];
            }
            if (list.Count == 0)
            {
                list = drawObjects;
            }
            if (moveOnly)
            {
                Dictionary<int, IDrawObject> dictionary = [];
                bool isTransition = false;
                List<IDrawObject> otherDrawObjects = [.. closeShape.CloseShapeParam.DrawingObjects];
                for (int num = 0; num < otherDrawObjects.Count; num++)
                {
                    IDrawObject drawObject = otherDrawObjects[num];
                    if (LeadPoint.IsSideAndBevelTransitionApplicable(drawObject) != isTransition)
                    {
                        dictionary.Add(num, drawObject);
                        isTransition = !isTransition;
                    }
                }
                if (dictionary.Count > 1)
                {
                    KeyValuePair<int, IDrawObject> keyValuePair = dictionary.First();
                    KeyValuePair<int, IDrawObject> keyValuePair2 = dictionary.Last();
                    if (LeadPoint.IsSideAndBevelTransitionApplicable(keyValuePair.Value) == LeadPoint.IsSideAndBevelTransitionApplicable(keyValuePair2.Value))
                    {
                        _ = dictionary.Remove(keyValuePair.Key);
                    }
                    Dictionary<int, IDrawObject> reorderedObjects = (from entry3 in dictionary.ToList()
                                                                     orderby ShapeHelper.GetStartPoint(entry3.Value).YWhole
                                                                     select entry3).ToDictionary(entry => entry.Key, entry2 => entry2.Value);
                    dictionary = reorderedObjects;
                }
                int loopIndex = -1;
                foreach (KeyValuePair<int, IDrawObject> item in dictionary)
                {
                    loopIndex++;
                    IDrawObject value = item.Value;
                    int startIndex = (!hasLoops || loopIndex == 0) ? item.Key : closeShape.CloseShapeParam.DrawingObjects.IndexOf(value);
                    LoopDetails? loopDetails = null;
                    UnitPoint unitPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, value, tryLeadAt0);
                    if (hasLoops)
                    {
                        loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(unitPoint, otherLoopDetails);
                        if (loopIndex == 0)
                        {
                            LeadHelper.AddLoops(otherLoopDetails, loopDetails, closeShape.CloseShapeParam.DrawingObjects);
                            LeadHelper.AddLoops(otherLoopDetails, loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                            LeadHelper.AddLoops(otherLoopDetails, loopDetails, drawObjects);
                        }
                        else
                        {
                            LeadHelper.RemoveLoop(loopDetails, closeShape.CloseShapeParam.DrawingObjects);
                            LeadHelper.RemoveLoop(loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                            LeadHelper.RemoveLoop(loopDetails, drawObjects);
                        }
                        closeShapeTool.InvalidateContourRegion();
                    }
                    startIndex = closeShape.CloseShapeParam.DrawingObjects.IndexOf(value);
                    if (hasLoops && loopDetails != null)
                    {
                        _ = drawObjects[startIndex];
                        if (!loopDetails.MeetPoint.EqualsInPrecision4(unitPoint))
                        {
                            loopDetails = null;
                            RestoreLoops(otherLoopDetails, closeShape, closeShapeTool, drawObjects);
                            startIndex = closeShape.CloseShapeParam.DrawingObjects.IndexOf(value);
                        }
                    }
                    bool outerCloseShapeLeadPoint = GetOuterCloseShapeLeadPoint(bevelCuttingType0, drawObjects, startIndex, closeShapeTool, closeShape, nestedShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, leadLocationStrategy0, tryLeadAt0, useFallback: false);
                    if (moveOnly && outerCloseShapeLeadPoint)
                    {
                        List<IDrawObject>? thirdDrawObjects = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: true, isPreview: false);
                        if (thirdDrawObjects == null)
                        {
                            outerCloseShapeLeadPoint = false;
                        }
                        if (outerCloseShapeLeadPoint && thirdDrawObjects is not null)
                        {
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(thirdDrawObjects);
                            outerCloseShapeLeadPoint = TryApplyLeadBevels(leadPoint);
                        }
                        if (!outerCloseShapeLeadPoint)
                        {
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(drawObjects);
                            closeShape.CloseShapeParam.DrawingObjects.Clear();
                            closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                        }
                    }
                    if (outerCloseShapeLeadPoint)
                    {
                        return outerCloseShapeLeadPoint;
                    }
                }
                otherLoopDetails = [];
                if (hasLoops)
                {
                    otherLoopDetails = LeadHelper.GetLoopDetails(closeShape);
                    LeadHelper.RemoveLoops(otherLoopDetails, closeShape.CloseShapeParam.DrawingObjects);
                    LeadHelper.RemoveLoops(otherLoopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                    LeadHelper.RemoveLoops(otherLoopDetails, drawObjects);
                }
            }
            count = list.Count;
            int attemptIndex = 0;
            bool placed;
            while (true)
            {
                if (attemptIndex < count)
                {
                    IDrawObject otherDrawObject = list[attemptIndex];
                    if (!flag)
                    {
                        LoopDetails? loopDetails2 = null;
                        UnitPoint preferredLeadPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, otherDrawObject, tryLeadAt0);
                        if (hasLoops)
                        {
                            loopDetails2 = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(preferredLeadPoint, otherLoopDetails);
                            if (attemptIndex == 0)
                            {
                                LeadHelper.AddLoops(otherLoopDetails, loopDetails2, closeShape.CloseShapeParam.DrawingObjects);
                                LeadHelper.AddLoops(otherLoopDetails, loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                                LeadHelper.AddLoops(otherLoopDetails, loopDetails2, drawObjects);
                            }
                            else
                            {
                                LeadHelper.RemoveLoop(loopDetails2, closeShape.CloseShapeParam.DrawingObjects);
                                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                                LeadHelper.RemoveLoop(loopDetails2, drawObjects);
                            }
                            closeShapeTool.InvalidateContourRegion();
                        }
                        int otherDrawObjectIndex = closeShape.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                        if (hasLoops && loopDetails2 != null)
                        {
                            _ = drawObjects[otherDrawObjectIndex];
                            if (!loopDetails2.MeetPoint.EqualsInPrecision4(preferredLeadPoint))
                            {
                                loopDetails2 = null;
                                RestoreLoops(otherLoopDetails, closeShape, closeShapeTool, drawObjects);
                                otherDrawObjectIndex = closeShape.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                            }
                        }
                        placed = GetOuterCloseShapeLeadPoint(bevelCuttingType0, drawObjects, otherDrawObjectIndex, closeShapeTool, closeShape, nestedShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, leadLocationStrategy0, tryLeadAt0);
                        if (moveOnly && placed)
                        {
                            List<IDrawObject>? fourthDrawObjects = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: true, isPreview: false);
                            if (fourthDrawObjects == null)
                            {
                                placed = false;
                            }
                            if (placed && fourthDrawObjects is not null)
                            {
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(fourthDrawObjects);
                                placed = TryApplyLeadBevels(leadPoint);
                            }
                            if (!placed)
                            {
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(drawObjects);
                                closeShape.CloseShapeParam.DrawingObjects.Clear();
                                closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                            }
                        }
                        if (placed)
                        {
                            break;
                        }
                        RestoreSavedEdgeEndpoints(drawObjects);
                        leadPoint.DrawObjects.Clear();
                        leadPoint.DrawObjects.AddRange(drawObjects);
                        closeShape.CloseShapeParam.DrawingObjects.Clear();
                        closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                        if (hasLoops)
                        {
                            RestoreLoops(otherLoopDetails, closeShape, closeShapeTool, drawObjects);
                        }
                        if (leadRejected && isAllowedToValidate && attemptIndex == count - 1 && func27 != null)
                        {
                            _ = func27();
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                attemptIndex = -1;
                                isAllowedToValidate = false;
                            }
                        }
                        attemptIndex++;
                        continue;
                    }
                    bool isInner = !closeShapeTool.IsOuterShape;
                    LineParameter lineParameter = otherDrawObject.ShapeParam as LineParameter
                        ?? throw new InvalidOperationException();
                    UnitPoint meetPoint = LineHelper.LineMidpointWhole(lineParameter.StartPoint, lineParameter.EndPoint);
                    return TryMoveOuterLeadPoint(leadPoint, closeShape, ref meetPoint, isInner, 0.0);
                }
                throw new LeadPointFailedException();
            }
            return placed;
        }

        private static bool TryMoveOuterLeadPoint(LeadPoint leadPoint4, CloseShapeTool contour, ref UnitPoint meetPoint, bool isInner, double hitWidth, NewLeadPointManuallyInput? newLeadPointManuallyInput = null, UpdateLeadPointInput? updateLeadPointInput = null, bool forCuttingDirection = false)
        {
            bool flag = true;
            Func<bool>? func = null;
            if (newLeadPointManuallyInput != null)
            {
                flag = newLeadPointManuallyInput.IsAllowedToValidate;
                func = newLeadPointManuallyInput.WarnIntersectionAction;
            }
            else if (updateLeadPointInput != null)
            {
                flag = updateLeadPointInput.IsAllowedToValidate;
                func = updateLeadPointInput.WarnIntersectionAction;
            }
            List<IDrawObject> drawObjects = leadPoint4.DrawObjects;
            bool hasLoop = leadPoint4.DrawObjects.Any(drawObject8 => drawObject8.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            double intersectionTestTolerance = 0.01;
            bool isValidLeadInOutPoints = false;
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
            double adjustedLeadInLength = leadPoint4.LeadInLength;
            double adjustedLeadOutLength = leadPoint4.LeadOutLength;
            double leadInRadius = leadPoint4.LeadInRadius;
            double leadOutRadius = leadPoint4.LeadOutRadius;
            double leadInLength = leadPoint4.LeadInLength;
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
                                LineParameter lineParameter = leadPoint4.RequireLeadInObject().ShapeParam as LineParameter
                                    ?? throw new InvalidOperationException();
                                adjustedLeadInLength = lineParameter.Length;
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
                                    LineParameter drawLineParameter = drawObject.ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    double angle = drawLineParameter.Angle;
                                    double relativeLeadInAngle = angle - lineParameter.Angle;
                                    leadInAngle = relativeLeadInAngle;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter arcParameter = leadPoint4.RequireLeadInObject().ShapeParam as ArcParameter
                                    ?? throw new InvalidOperationException();
                                double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                                leadInRadius = arcParameter.Radius;
                                leadInLength = arcLenght;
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
                                LineParameter otherLineParameter = leadPoint4.RequireLeadOutObject().ShapeParam as LineParameter
                                    ?? throw new InvalidOperationException();
                                adjustedLeadOutLength = otherLineParameter.Length;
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
                                    LineParameter drawLineParameter = thirdDrawObject.ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    double angle2 = drawLineParameter.Angle;
                                    double relativeLeadOutAngle = 0.0 - angle2 + otherLineParameter.Angle;
                                    leadOutAngle = relativeLeadOutAngle;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter arcParameter2 = leadPoint4.RequireLeadOutObject().ShapeParam as ArcParameter
                                    ?? throw new InvalidOperationException();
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
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(shapesToLinesAndCurves, meetPoint, hitWidth);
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
            Configuration configuration = Configuration.GetConfiguration();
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
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(meetPoint, loopDetails2, hitWidth);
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
                        if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, meetPoint, hitWidth, ref otherUnitPoint) || clickedOnLoop)
                        {
                            if (otherUnitPoint == UnitPoint.Empty && clickedOnLoop)
                            {
                                otherUnitPoint = meetPoint;
                            }
                            LeadPoint? leadPoint = LeadPointFactory.CreateOuterCloseShapeLeadAt(newLeadPointManuallyInput, shapeIndexAtPoint, otherUnitPoint);
                            if (leadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint4, leadPoint);
                                return true;
                            }
                        }
                    }
                    if (!forCuttingDirection)
                    {
                        leadPoint4.CuttingDirection = CommonEnums.ERotationDirection.CW;
                        leadInAngle = leadPoint4.LeadInAngle;
                        leadOutAngle = leadPoint4.LeadOutAngle;
                        adjustedLeadInLength = leadPoint4.LeadInLength;
                        adjustedLeadOutLength = leadPoint4.LeadOutLength;
                        leadInRadius = leadPoint4.LeadInRadius;
                        leadOutRadius = leadPoint4.LeadOutRadius;
                        leadInLength = leadPoint4.LeadInLength;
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
                    if (!leadPoint4.IsModified && !configuration.UseManualLeadInLeadOutSettings)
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
                                leadInLength = leadInRadius * 2.0 * 3.14 / 2.0;
                                leadOutRadius = 2.0 * cuttingOffset;
                                leadOutLength = leadOutRadius * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                leadInRadius = 3.0 * cuttingOffset;
                                leadInLength = leadInRadius * 2.0 * 3.14 / 5.0;
                                leadOutRadius = 3.0 * cuttingOffset;
                                leadOutLength = 1.5 * cuttingOffset;
                            }
                            leadPoint4.LeadInRadius = leadInRadius;
                            leadPoint4.LeadOutRadius = leadOutRadius;
                            leadPoint4.LeadInLength = leadInLength;
                            leadPoint4.LeadOutLength = leadOutLength;
                        }
                    }
                }
                if (isInner && !configuration.UseManualLeadInLeadOutSettings && ShapeHelper.GetCollectionType(shapesToLinesAndCurves, ignoreGenerated: true) == CommonEnums.DrawingObjectCollectionType.OnlyLines)
                {
                    UnitPoint thirdUnitPoint = UnitPoint.Empty;
                    if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, meetPoint, hitWidth, ref thirdUnitPoint))
                    {
                        if (thirdUnitPoint == UnitPoint.Empty)
                        {
                            thirdUnitPoint = meetPoint;
                        }
                        if (newLeadPointManuallyInput != null)
                        {
                            LeadPoint? innerCloseShapeLeadAt = LeadPointFactory.CreateInnerCloseShapeLeadAt(newLeadPointManuallyInput, shapeIndexAtPoint, thirdUnitPoint);
                            if (innerCloseShapeLeadAt != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint4, innerCloseShapeLeadAt);
                                leadPoint4.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                        if (updateLeadPointInput != null)
                        {
                            LeadPoint? secondLeadPoint = LeadPointFactory.RecreateInnerCloseShapeLeadAt(updateLeadPointInput, shapeIndexAtPoint, thirdUnitPoint);
                            if (secondLeadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint4, secondLeadPoint);
                                leadPoint4.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                    }
                }
                if (isInner && !configuration.UseManualLeadInLeadOutSettings)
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
                        leadInLength = leadInRadius * 2.0 * 3.14 / 5.0;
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
                        leadPoint4.LeadInLength = leadInLength;
                        leadPoint4.LeadOutLength = leadOutLength;
                        if (configuration.IsLaserMachine)
                        {
                            ResetValues(ref leadOutLength, ref leadOutRadius);
                            ResetLeadOut(leadPoint4);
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
                                        leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                        leadPoint4.LeadInRadius = leadInRadius;
                                        leadPoint4.LeadInLength = leadInLength;
                                    }
                                }
                                else if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    leadInRadius = diameter / 4.0;
                                    leadInLength = 0.79 * diameter;
                                    leadPoint4.LeadInRadius = leadInRadius;
                                    leadPoint4.LeadInLength = leadInLength;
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
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint4.LeadInRadius = leadInRadius;
                                    leadPoint4.LeadInLength = leadInLength;
                                }
                            }
                            else if (secondDiameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = secondDiameter / 4.0;
                                leadInLength = 0.79 * secondDiameter;
                                leadPoint4.LeadInRadius = leadInRadius;
                                leadPoint4.LeadInLength = leadInLength;
                            }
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
                    hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(contour);
                }
                if (hasSideAndBevelTransition)
                {
                    isSideAndBevelTransitionApplicable = LeadPoint.IsSideAndBevelTransitionApplicable(drawObject5);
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
                    switch (drawObject5)
                    {
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                UnitPoint fourthUnitPoint = drawObject5.ShapeParam.Points[0];
                                UnitPoint secondSecondUnitPoint = drawObject5.ShapeParam.Points[1];
                                unitPoint = (!forCuttingDirection || IsUnset(leadPoint4.LiloPointOnShape)) ? LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref fourthUnitPoint, ref secondSecondUnitPoint, ref meetPoint, isUnbounded: false) : leadPoint4.LiloPointOnShape;
                                if (unitPoint.X.AbsoluteEqualsInPrecision(secondSecondUnitPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(secondSecondUnitPoint.Y, intersectionTestTolerance))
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
                                if (unitPoint.X.AbsoluteEqualsInPrecision(fourthUnitPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(fourthUnitPoint.Y, intersectionTestTolerance))
                                {
                                    int count = shapesToLinesAndCurves.Count;
                                    IDrawObject drawObject7 = shapesToLinesAndCurves[shapeIndexAtPoint];
                                    IDrawObject drawObject2 = shapesToLinesAndCurves[(count + shapeIndexAtPoint - 1) % count];
                                    LineParameter thirdLineParameter = (LineParameter)drawObject7.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject7);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject2);
                                    if (!forCuttingDirection || IsUnset(leadPoint4.LiloPointOnShape))
                                    {
                                        leadPoint4.LiloPointOnShape = thirdLineParameter.StartPoint;
                                    }
                                    if ((secondLeadInAsArc && !isInner) || (leadInAsArc && isInner))
                                    {
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double arcInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                                            double arcInBaseAngle = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double arcInAngle = (forCuttingDirection && leadPoint4.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? (arcInBaseAngle + arcInSweep) : (arcInBaseAngle - arcInSweep);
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
                                        double leadInDirection = shapeAngle + 180.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadInLength, leadInDirection, isDegrees: true);
                                        if (!contour.IsLeadPointValid(leadPoint4.LeadInPoint, leadPoint4.IsOuterLead))
                                        {
                                            leadInDirection += 180.0;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadInLength, leadInDirection, isDegrees: true);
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
                                            double arcOutBaseAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double arcOutAngle = arcOutBaseAngle + arcOutSweep;
                                            if (forCuttingDirection && leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                arcOutAngle = arcOutBaseAngle - arcOutSweep;
                                            }
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, arcOutAngle, isDegrees: true);
                                            leadPoint4.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double leadOutDirection = shapeAngle2 + leadOutAngle;
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, leadOutDirection, isDegrees: true);
                                        if (!contour.IsLeadPointValid(leadPoint4.LeadOutPoint, leadPoint4.IsOuterLead))
                                        {
                                            leadOutDirection += 180.0;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, leadOutDirection, isDegrees: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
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
                                    num = LineHelper.LineAngle(fourthUnitPoint, secondSecondUnitPoint);
                                    if (!forCuttingDirection || IsUnset(leadPoint4.LiloPointOnShape))
                                    {
                                        leadPoint4.LiloPointOnShape = unitPoint;
                                    }
                                    if ((secondLeadInAsArc && !isInner) || (leadInAsArc && isInner))
                                    {
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double curveInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                                            double curveInBaseAngle = LineHelper.LineAngle(otherLeadInArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double curveInAngle = (!forCuttingDirection || leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                                ? curveInBaseAngle - curveInSweep
                                                : (curveInBaseAngle = LineHelper.LineAngle(leadPoint4.LiloPointOnShape, otherLeadInArcCenterPoint)) + curveInSweep;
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
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadInLength, curveLineInAngle, isDegrees: true);
                                        CloseShapeTool closeShape = contour;
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint4.DrawObjects]);
                                            if (closeShapeFromShapes is not null)
                                            {
                                                closeShapeFromShapes.IsOuterShape = contour.IsOuterShape;
                                                closeShape = closeShapeFromShapes;
                                            }
                                        }
                                        if (!closeShape.IsLeadPointValid(leadPoint4.LeadInPoint, leadPoint4.IsOuterLead))
                                        {
                                            curveLineInAngle += 180.0;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadInLength, curveLineInAngle, isDegrees: true);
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
                                            double curveOutAngle = (!forCuttingDirection || leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                                ? curveOutBaseAngle + curveOutSweep
                                                : (curveOutBaseAngle = LineHelper.LineAngle(leadPoint4.LiloPointOnShape, otherLeadOutArcCenterPoint)) - curveOutSweep;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, curveOutAngle, isDegrees: true);
                                            leadPoint4.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double curveLineOutAngle = num + leadOutAngle;
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, curveLineOutAngle, isDegrees: true);
                                        CloseShapeTool otherCloseShape = contour;
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool? otherCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint4.DrawObjects]);
                                            if (otherCloseShapeFromShapes is not null)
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
                                        ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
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
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(fourthUnitPoint, unitPoint)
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
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, meetPoint, 0.0001);
                                bool isOffCurve;
                                if (!(isOffCurve = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, hitWidth)))
                                {
                                    isOffCurve = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, intersectionTestTolerance);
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
                                if (unitPoint.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, intersectionTestTolerance))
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
                                        if (!leadPoint4.IsModified && !isLoopHandled && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(leadInAsArc, drawObject5, ref leadInRadius, ref leadInLength);
                                            leadPoint4.LeadInRadius = leadInRadius;
                                            leadPoint4.LeadInLength = leadInLength;
                                        }
                                        bool isCurveCenterPointInsideShape = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double innerInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCurveCenterPointInsideShape ? (num + 180.0) : num), leadInRadius, isRounded: false);
                                            double innerInAngle = isCurveCenterPointInsideShape ? (num - innerInSweep) : (num + 180.0 - innerInSweep);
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
                                            if (thirdCloseShapeFromShapes is not null)
                                            {
                                                thirdCloseShapeFromShapes.IsOuterShape = contour.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !isLoopHandled && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double innerLineInAngle = num - 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            innerLineInAngle += 180.0;
                                        }
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadInLength, innerLineInAngle, isDegrees: true);
                                    }
                                    if (leadOutAsArc)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            CloseShapeTool thirdCloseShape = closeShapeTool;
                                            if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                            {
                                                CloseShapeTool? fourthCloseShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint4.DrawObjects]);
                                                if (fourthCloseShapeFromShapes is not null)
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
                                        if (!leadPoint4.IsModified && !isLoopHandled && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double innerLineOutAngle = num + 90.0 + leadOutAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            innerLineOutAngle += 180.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, innerLineOutAngle, isDegrees: true);
                                    }
                                }
                                else
                                {
                                    if (secondLeadInAsArc)
                                    {
                                        bool isInCenterInside = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double cornerInSweep = leadInLength * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                            UnitPoint fourthLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isInCenterInside ? num : (num + 180.0)), leadInRadius, isRounded: false);
                                            double cornerInAngle = isInCenterInside ? (num + 180.0 - cornerInSweep) : (num - cornerInSweep);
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
                                        if (!leadPoint4.IsModified && !isLoopHandled && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                        }
                                        double cornerLineInAngle = num + 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            cornerLineInAngle += 180.0;
                                        }
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadInLength, cornerLineInAngle, isDegrees: true);
                                    }
                                    if (secondLeadOutAsArc)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            bool isCornerOutCenterInside = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                            double cornerOutSweep = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                            UnitPoint fourthLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCornerOutCenterInside ? num : (num + 180.0)), leadOutRadius, isRounded: false);
                                            double cornerOutAngle = isCornerOutCenterInside ? (num + 180.0 + cornerOutSweep) : (num + cornerOutSweep);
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
                                        if (!leadPoint4.IsModified && !isLoopHandled && !configuration.UseManualLeadInLeadOutSettings)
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
                                    ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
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
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, meetPoint, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint4.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, isDegrees: true);
                                if (isInner)
                                {
                                    if (leadInAsArc)
                                    {
                                        if (!leadPoint4.IsModified && !isLoopHandled && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(leadInAsArc, drawObject5, ref leadInRadius, ref leadInLength);
                                            leadPoint4.LeadInRadius = leadInRadius;
                                            leadPoint4.LeadInLength = leadInLength;
                                        }
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double lineInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint lineInCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadInRadius, isRounded: false);
                                            double lineArcInAngle = num - lineInSweep;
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
                                        if (!leadPoint4.IsModified && !isLoopHandled && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double straightInAngle = num - 90.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadInLength, straightInAngle, isDegrees: true);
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
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, straightOutAngle, isDegrees: true);
                                    }
                                }
                                else
                                {
                                    if (secondLeadInAsArc)
                                    {
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double polyInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint polyInCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, isRounded: false);
                                            double polyArcInAngle = num - polyInSweep + 180.0;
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
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadInLength, polyLineInAngle, isDegrees: true);
                                    }
                                    if (secondLeadOutAsArc)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double polyOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint polyOutCenter = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadOutRadius, isRounded: false);
                                            double polyArcOutAngle = num + polyOutSweep + 180.0;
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
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, adjustedLeadOutLength, polyLineOutAngle, isDegrees: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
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
                                    CurveParameter curveParameter7 = new(circleParameter2.CenterPoint, circleParameter2.Radius, endAngle, num)
                                    {
                                        Direction = direction2,
                                        IsGenerated = circleParameter2.IsGenerated,
                                        IsConvertedToNormal = circleParameter2.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel),
                                        IsLastCut = circleParameter2.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam2 = curveParameter7;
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
                                    if (LineHelper.IsPointInLine(polylinePoints3[pointIndex], polylinePoints3[pointIndex + 1], meetPoint, hitWidth))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints3[pointIndex], polylinePoints3[pointIndex + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints3[pointIndex], polylinePoints3[pointIndex + 1], meetPoint, isUnbounded: false);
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
                                leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInLength, segmentInAngle, isDegrees: true);
                                leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, segmentOutAngle, isDegrees: true);
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
                                if (!isValidLeadInOutPoints)
                                {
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
                                num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, meetPoint);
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
                                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                                            {
                                                double splitInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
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
                                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                                            {
                                                double nextInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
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
                                        ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, isInner);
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
                            if (isValidLeadInOutPoints && thirdDrawObjects is not null)
                            {
                                leadPoint4.DrawObjects.Clear();
                                leadPoint4.DrawObjects.AddRange(thirdDrawObjects);
                                isValidLeadInOutPoints = TryApplyLeadBevels(leadPoint4);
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
                    if (isInner || updateLeadPointInput == null ||
                        !(updateLeadPointInput.OldLeadPoint ?? throw new InvalidOperationException()).IsGeneratedBasedOnNewStrategy ||
                        isValidLeadInOutPoints || isLoopHandled)
                    {
                        if (isValidLeadInOutPoints && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                        {
                            ResetLeadOut(leadPoint4);
                        }
                        return isValidLeadInOutPoints;
                    }
                    break;
                }
                isLoopHandled = true;
            }
            UpdateLeadPointInput updateInput = updateLeadPointInput ?? throw new InvalidOperationException();
            LeadPoint? otherSecondLeadPoint = LeadPointFactory.RecreateInnerCloseShapeLead(updateInput);
            if (otherSecondLeadPoint == null)
            {
                return false;
            }
            LeadHelper.CopyLeadValues(ref leadPoint4, otherSecondLeadPoint);
            return true;
        }

        private static bool IsUnset(UnitPoint point)
        {
            return point.IsEmpty || point.IsNull || point.IsNaN || point.IsZero;
        }

        internal static void RestoreLoops(List<LoopDetails> loopDetails, CloseShapeTool contour, CloseShapeTool contourToReorder, List<IDrawObject> drawObjects)
        {
            LeadHelper.RemoveLoops(loopDetails, contour.CloseShapeParam.DrawingObjects);
            LeadHelper.RemoveLoops(loopDetails, contourToReorder.CloseShapeParam.DrawingObjects);
            LeadHelper.RemoveLoops(loopDetails, drawObjects);
            LeadHelper.AddLoops(loopDetails, null, contour.CloseShapeParam.DrawingObjects);
            LeadHelper.AddLoops(loopDetails, null, contourToReorder.CloseShapeParam.DrawingObjects);
            LeadHelper.AddLoops(loopDetails, null, drawObjects);
            contourToReorder.InvalidateContourRegion();
        }

        public static bool GetOuterCloseShapeLeadPointForCuttingDirection(LeadPoint leadPoint, UpdateLeadPointInput updateLeadPointInput0, ref bool leadRejected, bool useAlternativeSettings, double hitWidth, bool hasSideAndBevelTransition = false)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            if (leadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool
                || closeShapeTool.CloseShapeParam.DrawingObjects.Count == 0 || leadPoint.DrawObjects.Count == 0)
            {
                return false;
            }
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeFromShapes is null)
            {
                return false;
            }
            bool flag = closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            bool isCircle = closeShapeFromShapes.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
            string id = closeShapeFromShapes.Id;
            bool isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
            List<IDrawObject> collection = ShapeHelper.ConvertShapesToLinesAndCurves(leadPoint.DrawObjects);
            List<IDrawObject> drawObjects = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.CloneWithSameId();
            if (drawObjects.Count == 0)
            {
                return false;
            }
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            CloseShapeTool closeShape = (CloseShapeTool)closeShapeFromShapes.Clone();
            IDrawObject drawObject2 = drawObjects.First();
            IDrawObject drawObject = drawObjects.Last();
            bool isBisectPoint = IsBisectPoint(drawObject2, drawObject, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape);
            List<IDrawObject> cuttingObjects = leadPoint.CuttingDrawingObjects ??= [];
            bool updated;
            if (isBisectPoint)
            {
                drawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
                collection = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
                collection = ShapeHelper.ConvertShapesToLinesAndCurves(collection);
                ShapeHelper.ReverseShapes(ref drawObjects);
                closeShape.Id = id;
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                cuttingObjects.Clear();
                closeShapeFromShapes.CloseShapeParam.DrawingObjects.Clear();
                if (flag)
                {
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    cuttingObjects.AddRange(drawObjects);
                    closeShapeFromShapes.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                }
                else
                {
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(collection);
                    cuttingObjects.AddRange(collection);
                    closeShapeFromShapes.CloseShapeParam.DrawingObjects.AddRange(collection);
                }
                Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(collection, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, hitWidth);
                if (tuple == null)
                {
                    return false;
                }
                int item = tuple.Item1;
                updated = (!flag) ? TryUpdateOuterLeads(updateLeadPointInput0, closeShape.CloseShapeParam.DrawingObjects, item, collection, closeShapeFromShapes, closeShape, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isBisectPoint, CuttingOrderHelper.GetDefaultLeadLocation()) : TryMoveOuterLeadPoint(leadPoint, closeShape, ref updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, isInner: false, hitWidth, forCuttingDirection: true);
            }
            else
            {
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
                {
                    ShapeHelper.ReverseShapes(ref drawObjects);
                }
                closeShape.Id = id;
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                cuttingObjects.Clear();
                closeShapeFromShapes.CloseShapeParam.DrawingObjects.Clear();
                if (isCircle)
                {
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(collection);
                    cuttingObjects.AddRange(collection);
                    closeShapeFromShapes.CloseShapeParam.DrawingObjects.AddRange(collection);
                }
                else
                {
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    cuttingObjects.AddRange(drawObjects);
                    closeShapeFromShapes.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                }
                if (flag)
                {
                    return TryMoveOuterLeadPoint(leadPoint, closeShape, ref updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, isInner: false, hitWidth, forCuttingDirection: true);
                }
                updated = TryUpdateOuterLeads(updateLeadPointInput0, closeShape.CloseShapeParam.DrawingObjects, 0, drawObjects, closeShapeFromShapes, closeShape, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isBisectPoint, CuttingOrderHelper.GetDefaultLeadLocation());
            }
            if (!updated)
            {
                CloseShapeTool targetCloseShape = updateLeadPointInput0.TargetShape as CloseShapeTool
                    ?? throw new InvalidOperationException();
                updated = MoveLeadInLeadOutPointsWithOriginalShapesV2(leadPoint, targetCloseShape, closeShape, ref leadPoint.LiloPointOnShape, useFirst: false, hitWidth, null, updateLeadPointInput0);
            }
            if (hasSideAndBevelTransition && updated)
            {
                _ = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(leadPoint.DrawObjects, leadPoint.LeadCuttingDirection.ManualCuttingDirection, isOuterShape: true, isPreview: false) ?? throw new LeadPointFailedException();
            }
            MOldLeadPoint = null;
            return updated;
        }

        public static bool MoveLeadInLeadOutPointsWithOriginalShapesV2(LeadPoint leadPoint1, CloseShapeTool contour, CloseShapeTool contourToReorder, ref UnitPoint meetPoint, bool useFirst, double hitWidth, NewLeadPointManuallyInput? newLeadPointManuallyInput0 = null, UpdateLeadPointInput? updateLeadPointInput0 = null)
        {
            ArgumentNullException.ThrowIfNull(contour);
            bool flag = contour.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            bool isAllowedToValidate = true;
            Func<bool>? func = null;
            LeadPointInput? leadPointInput = (LeadPointInput?)updateLeadPointInput0 ?? newLeadPointManuallyInput0;
            if (newLeadPointManuallyInput0 != null)
            {
                isAllowedToValidate = newLeadPointManuallyInput0.IsAllowedToValidate;
                func = newLeadPointManuallyInput0.WarnIntersectionAction;
            }
            else if (updateLeadPointInput0 != null)
            {
                isAllowedToValidate = updateLeadPointInput0.IsAllowedToValidate;
                func = updateLeadPointInput0.WarnIntersectionAction;
            }
            ArgumentNullException.ThrowIfNull(leadPoint1);
            List<IDrawObject> list;
            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
            {
                ArgumentNullException.ThrowIfNull(contourToReorder);
                list = contourToReorder.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            else
            {
                list = leadPoint1.DrawObjects;
            }
            bool hasLoop = leadPoint1.DrawObjects.Any(drawObject4 => drawObject4.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            double intersectionTestTolerance = 0.01;
            bool isValidLeadInOutPoints = false;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> drawObjects = [];
            bool needsReverse = false;
            bool isLastCutApplied = false;
            if (useFirst && updateLeadPointInput0 != null && updateLeadPointInput0.OldLeadPoint != null)
            {
                isLastCutApplied = LastCutEdgeHelper.IsLastCutApplied(updateLeadPointInput0.RequireOldLeadPoint().DrawObjects);
            }
            List<IDrawObject> otherDrawObjects = list;
            double leadInAngle = leadPoint1.LeadInAngle;
            double leadOutAngle = leadPoint1.LeadOutAngle;
            double leadInLength2 = leadPoint1.LeadInLength;
            double leadOutLength2 = leadPoint1.LeadOutLength;
            double leadInRadius = leadPoint1.LeadInRadius;
            double leadOutRadius = leadPoint1.LeadOutRadius;
            double leadInLength = leadPoint1.LeadInLength;
            double leadOutLength = leadPoint1.LeadOutLength;
            bool leadInAsArc = leadPoint1.IsLeadInAsArcSelected;
            bool leadOutAsArc = leadPoint1.IsLeadOutAsArcSelected;
            bool secondLeadInAsArc = leadPoint1.IsLeadInAsArcSelected;
            bool secondLeadOutAsArc = leadPoint1.IsLeadOutAsArcSelected;
            leadPoint1.CuttingDirection = CommonEnums.ERotationDirection.CCW;
            if (!useFirst)
            {
                leadPoint1.CuttingDirection = CommonEnums.ERotationDirection.CW;
            }
            if (leadPoint1.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint1, otherDrawObjects, ref leadInRadius, ref leadInLength, ref leadInLength2, ref leadInAngle, ref leadOutRadius, ref leadOutLength, ref leadOutLength2, ref leadOutAngle);
            }
            IDrawObject? drawObject = null;
            int nearestIndex = -1;
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(otherDrawObjects, meetPoint, hitWidth);
            if (tuple == null)
            {
                return false;
            }
            nearestIndex = tuple.Item1;
            drawObject = tuple.Item2;
            if (drawObject == null)
            {
                return false;
            }
            Configuration? optionalConfiguration = null;
            if (newLeadPointManuallyInput0 != null)
            {
                optionalConfiguration = newLeadPointManuallyInput0.Configuration;
            }
            if (updateLeadPointInput0 != null)
            {
                optionalConfiguration = updateLeadPointInput0.Configuration;
            }
            Configuration configuration = optionalConfiguration ?? throw new InvalidOperationException();
            Configuration activeConfiguration = configuration;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, !useFirst);
            CommonEnums.EShape eShape = ShapeHelper.DetectShapeType(otherDrawObjects);
            _ = ShapeHelper.GetShapeReferencePoint(eShape, otherDrawObjects);
            bool isLoopHandled = false;
            LeadPoint? oldLeadPoint = null;
            while (true)
            {
                if (!useFirst)
                {
                    bool clickedOnLoop = false;
                    if (hasLoop)
                    {
                        OuterCloseShapeLeadPoint.HitWidth = hitWidth;
                        OuterCloseShapeLeadPoint.IsClickedOnLoop = false;
                        LoopDetails? loopDetails = null;
                        List<LoopDetails> loopDetails2 = LeadHelper.GetLoopDetails(contourToReorder);
                        if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnLoopObject(drawObject, loopDetails2);
                            if (loopDetails != null)
                            {
                                clickedOnLoop = true;
                            }
                        }
                        else
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(meetPoint, loopDetails2, hitWidth);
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
                    oldLeadPoint = updateLeadPointInput0?.OldLeadPoint;
                    if (oldLeadPoint?.IsGeneratedBasedOnNewStrategy == true)
                    {
                        if (!leadPoint1.IsModified || oldLeadPoint.IsGeneratedBasedOnNewStrategy)
                        {
                            if (!isLoopHandled)
                            {
                                LeadHelper.ApplyLeadSettings(ref leadPoint1, activeConfiguration.DefaultLeadSettings);
                            }
                            else
                            {
                                LeadHelper.ApplyLeadSettings(ref leadPoint1, activeConfiguration.AlternativeLeadSettings);
                            }
                        }
                        leadPoint1.CuttingDirection = CommonEnums.ERotationDirection.CW;
                        leadInAngle = leadPoint1.LeadInAngle;
                        leadOutAngle = leadPoint1.LeadOutAngle;
                        leadInLength2 = leadPoint1.LeadInLength;
                        leadOutLength2 = leadPoint1.LeadOutLength;
                        leadInRadius = leadPoint1.LeadInRadius;
                        leadOutRadius = leadPoint1.LeadOutRadius;
                        leadInLength = leadPoint1.LeadInLength;
                        leadOutLength = leadPoint1.LeadOutLength;
                        leadInAsArc = leadPoint1.IsLeadInAsArcSelected;
                        leadOutAsArc = leadPoint1.IsLeadOutAsArcSelected;
                        secondLeadInAsArc = leadPoint1.IsLeadInAsArcSelected;
                        secondLeadOutAsArc = leadPoint1.IsLeadOutAsArcSelected;
                    }
                }
                if (!useFirst)
                {
                    if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                    if ((!leadPoint1.IsModified || oldLeadPoint?.IsGeneratedBasedOnNewStrategy == true) && !activeConfiguration.UseManualLeadInLeadOutSettings)
                    {
                        secondLeadInAsArc = true;
                        secondLeadOutAsArc = true;
                        leadPoint1.IsLeadInAsArcSelected = true;
                        leadPoint1.IsLeadOutAsArcSelected = true;
                        if (!isLoopHandled)
                        {
                            if (drawObject.ObjectType == CommonEnums.EShape.Circle)
                            {
                                leadInRadius = 2.0 * cuttingOffset;
                                leadInLength = leadInRadius * 2.0 * 3.14 / 2.0;
                                leadOutRadius = 2.0 * cuttingOffset;
                                leadOutLength = leadOutRadius * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                leadInRadius = 3.0 * cuttingOffset;
                                leadInLength = leadInRadius * 2.0 * 3.14 / 5.0;
                                leadOutRadius = 3.0 * cuttingOffset;
                                leadOutLength = 1.5 * cuttingOffset;
                            }
                            leadPoint1.LeadInRadius = leadInRadius;
                            leadPoint1.LeadOutRadius = leadOutRadius;
                            leadPoint1.LeadInLength = leadInLength;
                            leadPoint1.LeadOutLength = leadOutLength;
                        }
                    }
                }
                if (useFirst && !activeConfiguration.UseManualLeadInLeadOutSettings)
                {
                    leadInAsArc = true;
                    leadOutAsArc = true;
                    leadPoint1.IsLeadInAsArcSelected = true;
                    leadPoint1.IsLeadOutAsArcSelected = true;
                    leadOutAsArc = false;
                    leadPoint1.IsLeadOutAsArcSelected = false;
                    if (!leadPoint1.IsModified && !isLoopHandled)
                    {
                        leadInRadius = 3.0 * cuttingOffset;
                        leadInLength = leadInRadius * 2.0 * 3.14 / 5.0;
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Side;
                        if (newLeadPointManuallyInput0 != null)
                        {
                            bevelCuttingType = newLeadPointManuallyInput0.BevelType;
                        }
                        if (updateLeadPointInput0 != null)
                        {
                            bevelCuttingType = updateLeadPointInput0.BevelType;
                        }
                        if (bevelCuttingType != BevelCuttingType.Side)
                        {
                            leadOutLength = 0.0;
                            leadOutRadius = 0.0;
                        }
                        else
                        {
                            leadOutAsArc = false;
                            leadPoint1.IsLeadOutAsArcSelected = false;
                            leadOutLength = CommonConstants.MMScan;
                            leadOutRadius = leadOutLength;
                            leadOutLength2 = leadOutLength;
                        }
                        leadPoint1.LeadInRadius = leadInRadius;
                        leadPoint1.LeadOutRadius = leadOutRadius;
                        leadPoint1.LeadInLength = leadInLength;
                        leadPoint1.LeadOutLength = leadOutLength;
                        if (activeConfiguration.IsLaserMachine)
                        {
                            ResetValues(ref leadOutLength, ref leadOutRadius);
                            ResetLeadOut(leadPoint1);
                        }
                        Configuration configuration2 = Configuration.GetConfiguration();
                        if (IsValidConfigurationForInnnerLeadOutZero(configuration2.MachineId, configuration2.MaterialId, configuration2.MaterialTypeId, configuration2.MaterialThicknessId))
                        {
                            leadOutLength = 0.0;
                            leadOutRadius = leadPoint1.LeadOutRadius = 0.0;
                            leadPoint1.LeadOutLength = leadOutLength;
                        }
                        if (drawObject.ObjectType == CommonEnums.EShape.Circle)
                        {
                            if (!activeConfiguration.UseManualLeadInLeadOutSettings && !leadPoint1.IsModified)
                            {
                                CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                                double radius = circleParameter.Radius;
                                double diameter = radius * 2.0;
                                if (activeConfiguration.IsLaserMachine)
                                {
                                    if (diameter <= 3.0 * CommonConstants.MMScan)
                                    {
                                        leadInRadius = radius / 2.0;
                                        leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                        leadPoint1.LeadInRadius = leadInRadius;
                                        leadPoint1.LeadInLength = leadInLength;
                                    }
                                }
                                else if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    leadInRadius = diameter / 4.0;
                                    leadInLength = 0.79 * diameter;
                                    leadPoint1.LeadInRadius = leadInRadius;
                                    leadPoint1.LeadInLength = leadInLength;
                                }
                            }
                        }
                        else if (drawObject.ObjectType == CommonEnums.EShape.Curve && !activeConfiguration.UseManualLeadInLeadOutSettings && !leadPoint1.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double secondDiameter = radius2 * 2.0;
                            if (activeConfiguration.IsLaserMachine)
                            {
                                if (secondDiameter <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint1.LeadInRadius = leadInRadius;
                                    leadPoint1.LeadInLength = leadInLength;
                                }
                            }
                            else if (secondDiameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = secondDiameter / 4.0;
                                leadInLength = 0.79 * secondDiameter;
                                leadPoint1.LeadInRadius = leadInRadius;
                                leadPoint1.LeadInLength = leadInLength;
                            }
                        }
                    }
                }
                if (isLastCutApplied)
                {
                    break;
                }
                bool isSideAndBevelTransitionApplicable = false;
                bool hasSideAndBevelTransition = false;
                if (!useFirst)
                {
                    hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(contour);
                }
                if (hasSideAndBevelTransition)
                {
                    isSideAndBevelTransitionApplicable = LeadPoint.IsSideAndBevelTransitionApplicable(drawObject);
                }
                if (isSideAndBevelTransitionApplicable)
                {
                    if (useFirst)
                    {
                        leadInAsArc = false;
                        leadOutAsArc = false;
                        leadPoint1.IsLeadInAsArcSelected = false;
                        leadPoint1.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        secondLeadInAsArc = false;
                        secondLeadOutAsArc = false;
                        leadPoint1.IsLeadInAsArcSelected = false;
                        leadPoint1.IsLeadOutAsArcSelected = false;
                        leadInAngle = 90.0;
                        leadOutAngle = 45.0;
                    }
                }
                while (true)
                {
                    switch (drawObject)
                    {
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                UnitPoint otherUnitPoint = drawObject.ShapeParam.Points[0];
                                UnitPoint thirdUnitPoint = drawObject.ShapeParam.Points[1];
                                unitPoint = LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref otherUnitPoint, ref thirdUnitPoint, ref meetPoint, isUnbounded: false);
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(thirdUnitPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(thirdUnitPoint.Y, intersectionTestTolerance))
                                {
                                    if (nearestIndex == otherDrawObjects.Count - 1)
                                    {
                                        nearestIndex = 0;
                                        drawObject = otherDrawObjects[0];
                                    }
                                    else
                                    {
                                        nearestIndex++;
                                        drawObject = otherDrawObjects[nearestIndex];
                                    }
                                    continue;
                                }
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(otherUnitPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(otherUnitPoint.Y, intersectionTestTolerance))
                                {
                                    int count = otherDrawObjects.Count;
                                    IDrawObject otherDrawObject = otherDrawObjects[nearestIndex];
                                    IDrawObject drawObject2 = otherDrawObjects[(count + nearestIndex - 1) % count];
                                    LineParameter lineParameter = (LineParameter)otherDrawObject.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(otherDrawObject);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject2);
                                    leadPoint1.LiloPointOnShape = lineParameter.StartPoint;
                                    while (true)
                                    {
                                        if ((!secondLeadInAsArc || useFirst) && (!leadInAsArc || !useFirst))
                                        {
                                            double arcLineInAngle = shapeAngle + 180.0 - leadInAngle;
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, arcLineInAngle, isDegrees: true);
                                            if (!contour.IsLeadPointValid(leadPoint1.LeadInPoint, leadPoint1.IsOuterLead))
                                            {
                                                arcLineInAngle += 180.0;
                                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, arcLineInAngle, isDegrees: true);
                                            }
                                            if (!leadPoint1.IsModified || MOldLeadPoint?.LeadInObject?.ObjectType != CommonEnums.EShape.Arc || secondLeadInAsArc)
                                            {
                                                break;
                                            }
                                            LeadPoint leadPoint = leadPoint1;
                                            secondLeadInAsArc = true;
                                            leadPoint.IsLeadInAsArcSelected = true;
                                            continue;
                                        }
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double arcInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), leadInRadius, isRounded: false);
                                            }
                                            double arcInBaseAngle = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint1.LiloPointOnShape);
                                            double leadInDirection = arcInBaseAngle - arcInSweep;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                leadInDirection = arcInBaseAngle + arcInSweep;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInDirection, isDegrees: true);
                                            leadPoint1.LeadInArcCenterPoint = leadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        break;
                                    }
                                    if ((secondLeadOutAsArc && !useFirst) || (leadOutAsArc && useFirst))
                                    {
                                        if (secondLeadOutAsArc && !useFirst && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else if (leadOutAsArc && useFirst && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double arcOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadOutRadius, isRounded: false);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 - 90.0), leadOutRadius, isRounded: false);
                                            }
                                            double arcOutBaseAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint1.LiloPointOnShape);
                                            double secondLeadOutSweepAngle = arcOutBaseAngle + arcOutSweep;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                secondLeadOutSweepAngle = arcOutBaseAngle - arcOutSweep;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, secondLeadOutSweepAngle, isDegrees: true);
                                            leadPoint1.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double leadOutDirection = shapeAngle2 + leadOutAngle;
                                        if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                        {
                                            leadOutDirection = shapeAngle2 - leadOutAngle;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, leadOutDirection, isDegrees: true);
                                        if (!contour.IsLeadPointValid(leadPoint1.LeadOutPoint, leadPoint1.IsOuterLead))
                                        {
                                            leadOutDirection += 180.0;
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, leadOutDirection, isDegrees: true);
                                        }
                                    }
                                    if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint1);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, useFirst);
                                    if (!isValidLeadInOutPoints && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.AllowPiercingOverlap)
                                        {
                                            isValidLeadInOutPoints = true;
                                        }
                                        else
                                        {
                                            ArgumentNullException.ThrowIfNull(leadPointInput);
                                            leadPoint1.LeadCuttingDirection.ManualCuttingDirection = leadPointInput.ManualCuttingDirection;
                                            leadPointInput.Validity.IsAllowedToContinue = false;
                                            leadPointInput.IsAllowedToValidate = false;
                                        }
                                    }
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(otherUnitPoint, thirdUnitPoint);
                                    leadPoint1.LiloPointOnShape = unitPoint;
                                    if ((secondLeadInAsArc && !useFirst) || (leadInAsArc && useFirst))
                                    {
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double curveInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                                            double curveInBaseAngle = LineHelper.LineAngle(otherLeadInArcCenterPoint, leadPoint1.LiloPointOnShape);
                                            double leadInDirection = curveInBaseAngle - curveInSweep;
                                            if ((!useFirst && leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW) || (useFirst && leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW))
                                            {
                                                leadInDirection = curveInBaseAngle + curveInSweep;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, leadInDirection, isDegrees: true);
                                            leadPoint1.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double leadInDirection = num + 180.0 - leadInAngle;
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, isDegrees: true);
                                        CloseShapeTool closeShapeTool = contour;
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint1.DrawObjects])
                                                ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
                                            {
                                                closeShape.IsOuterShape = contour.IsOuterShape;
                                                closeShapeTool = closeShape;
                                            }
                                        }
                                        if (!closeShapeTool.IsLeadPointValid(leadPoint1.LeadInPoint, leadPoint1.IsOuterLead))
                                        {
                                            leadInDirection += 180.0;
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, isDegrees: true);
                                        }
                                    }
                                    if ((secondLeadOutAsArc && !useFirst) || (leadOutAsArc && useFirst))
                                    {
                                        if (secondLeadOutAsArc && !useFirst && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else if (leadOutAsArc && useFirst && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double curveOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, isRounded: false);
                                            double curveOutBaseAngle = LineHelper.LineAngle(otherLeadOutArcCenterPoint, leadPoint1.LiloPointOnShape);
                                            double curveLeadOutDirection = curveOutBaseAngle + curveOutSweep;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                curveLeadOutDirection = curveOutBaseAngle - curveOutSweep;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, curveLeadOutDirection, isDegrees: true);
                                            leadPoint1.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double curveLineOutDirection = num + leadOutAngle;
                                        if (!leadPoint1.IsModified && leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                        {
                                            curveLineOutDirection = num - leadOutAngle;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, curveLineOutDirection, isDegrees: true);
                                        CloseShapeTool otherCloseShape = contour;
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool thirdCloseShape = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint1.DrawObjects])
                                                ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
                                            {
                                                thirdCloseShape.IsOuterShape = contour.IsOuterShape;
                                                otherCloseShape = thirdCloseShape;
                                            }
                                        }
                                        if (!otherCloseShape.IsLeadPointValid(leadPoint1.LeadOutPoint, leadPoint1.IsOuterLead))
                                        {
                                            curveLineOutDirection += 180.0;
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, curveLineOutDirection, isDegrees: true);
                                        }
                                    }
                                    if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint1);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, useFirst);
                                    if (!isValidLeadInOutPoints && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.AllowPiercingOverlap)
                                        {
                                            isValidLeadInOutPoints = true;
                                        }
                                        else
                                        {
                                            ArgumentNullException.ThrowIfNull(leadPointInput);
                                            leadPoint1.LeadCuttingDirection.ManualCuttingDirection = leadPointInput.ManualCuttingDirection;
                                            leadPointInput.Validity.IsAllowedToContinue = false;
                                            leadPointInput.IsAllowedToValidate = false;
                                        }
                                    }
                                    if (isValidLeadInOutPoints)
                                    {
                                        drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, thirdUnitPoint)
                                        {
                                            IsGenerated = drawObject.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel),
                                            IsLastCut = drawObject.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(otherUnitPoint, unitPoint)
                                        {
                                            IsGenerated = drawObject.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel),
                                            IsLastCut = drawObject.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        needsReverse = true;
                                    }
                                }
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Curve }:
                            {
                                bool usedEndpointFallback = false;
                                CurveTool curveTool = (CurveTool)drawObject;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, meetPoint, 0.0001);
                                bool isOffCurve;
                                if (!(isOffCurve = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, hitWidth)))
                                {
                                    isOffCurve = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, intersectionTestTolerance);
                                }
                                if (isOffCurve)
                                {
                                    if (nearestIndex == otherDrawObjects.Count - 1)
                                    {
                                        nearestIndex = 0;
                                        drawObject = otherDrawObjects[0];
                                    }
                                    else
                                    {
                                        nearestIndex++;
                                        drawObject = otherDrawObjects[nearestIndex];
                                    }
                                    continue;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, intersectionTestTolerance))
                                {
                                    unitPoint = curveParam.StartPoint;
                                    num = curveParam.StartAngle;
                                    usedEndpointFallback = true;
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(curveParam.CenterPoint, unitPoint);
                                }
                                leadPoint1.LiloPointOnShape = unitPoint;
                                if (useFirst)
                                {
                                    if (leadInAsArc)
                                    {
                                        if (!leadPoint1.IsModified && !isLoopHandled && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(leadInAsArc, drawObject, ref leadInRadius, ref leadInLength);
                                            leadPoint1.LeadInRadius = leadInRadius;
                                            leadPoint1.LeadInLength = leadInLength;
                                        }
                                        bool isCurveCenterPointInsideShape = ArcHelper.IsCurveCenterPointInsideShape(contourToReorder, curveTool);
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double innerInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCurveCenterPointInsideShape ? (num + 180.0) : num), leadInRadius, isRounded: false);
                                            double leadInDirection = isCurveCenterPointInsideShape ? (num - innerInSweep) : (num + 180.0 - innerInSweep);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                leadInDirection = isCurveCenterPointInsideShape ? (num + innerInSweep) : (num + 180.0 + innerInSweep);
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, leadInDirection, isDegrees: true);
                                            leadPoint1.LeadInArcCenterPoint = thirdLeadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                        {
                                            CloseShapeTool fourthCloseShape = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint1.DrawObjects])
                                                ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
                                            {
                                                fourthCloseShape.IsOuterShape = contour.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !isLoopHandled && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double leadInDirection = num - 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            leadInDirection += 180.0;
                                        }
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, isDegrees: true);
                                    }
                                    if (leadOutAsArc)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            CloseShapeTool contour2 = contourToReorder;
                                            if (hasSideAndBevelTransition && isSideAndBevelTransitionApplicable)
                                            {
                                                CloseShapeTool closeShapeTool6 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint1.DrawObjects])
                                                    ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
                                                {
                                                    closeShapeTool6.IsOuterShape = contour.IsOuterShape;
                                                    contour2 = closeShapeTool6;
                                                }
                                            }
                                            bool isOutCenterInside = ArcHelper.IsCurveCenterPointInsideShape(contour2, curveTool);
                                            double innerOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint thirdLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isOutCenterInside ? (num + 180.0) : num), leadOutRadius, isRounded: false);
                                            double innerOutDirection = isOutCenterInside ? (num + innerOutSweep) : (num + 180.0 + innerOutSweep);
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(thirdLeadOutArcCenterPoint, leadOutRadius, innerOutDirection, isDegrees: true);
                                            leadPoint1.LeadOutArcCenterPoint = thirdLeadOutArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !isLoopHandled && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double innerLineOutDirection = num + 90.0 + leadOutAngle;
                                        if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            innerLineOutDirection = num - 90.0 - leadOutAngle;
                                        }
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            innerLineOutDirection += 180.0;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, innerLineOutDirection, isDegrees: true);
                                    }
                                }
                                else
                                {
                                    if (secondLeadInAsArc)
                                    {
                                        bool isInCenterInside = ArcHelper.IsCurveCenterPointInsideShape(contourToReorder, curveTool);
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double cornerInSweep = leadInLength * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                            UnitPoint fourthLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isInCenterInside ? num : (num + 180.0)), leadInRadius, isRounded: false);
                                            double leadInDirection = isInCenterInside ? (num + 180.0 - cornerInSweep) : (num - cornerInSweep);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                leadInDirection = isInCenterInside ? (num + cornerInSweep + 180.0) : (num + cornerInSweep);
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(fourthLeadInArcCenterPoint, leadInRadius, leadInDirection, isDegrees: true);
                                            leadPoint1.LeadInArcCenterPoint = fourthLeadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !isLoopHandled && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                        }
                                        double leadInDirection = num + 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            leadInDirection += 180.0;
                                        }
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, isDegrees: true);
                                    }
                                    while (true)
                                    {
                                        if (!secondLeadOutAsArc)
                                        {
                                            if (!leadPoint1.IsModified && !isLoopHandled && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                            {
                                                leadOutAngle = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                            }
                                            double cornerLineOutDirection = num - 90.0 + leadOutAngle;
                                            if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                            {
                                                cornerLineOutDirection += 180.0;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, cornerLineOutDirection, isDegrees: true);
                                            if (!leadPoint1.IsModified || MOldLeadPoint?.LeadOutObject?.ObjectType != CommonEnums.EShape.Arc || secondLeadOutAsArc)
                                            {
                                                break;
                                            }
                                            LeadPoint otherLeadPoint = leadPoint1;
                                            secondLeadOutAsArc = true;
                                            otherLeadPoint.IsLeadOutAsArcSelected = true;
                                            continue;
                                        }
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            bool isCornerOutCenterInside = ArcHelper.IsCurveCenterPointInsideShape(contourToReorder, curveTool);
                                            double cornerOutSweep = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                            UnitPoint fourthLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCornerOutCenterInside ? num : (num + 180.0)), leadOutRadius, isRounded: false);
                                            double cornerOutDirection = isCornerOutCenterInside ? (num + 180.0 + cornerOutSweep) : (num + cornerOutSweep);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                cornerOutDirection = isCornerOutCenterInside ? (num - cornerOutSweep + 180.0) : (num - cornerOutSweep);
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(fourthLeadOutArcCenterPoint, leadOutRadius, cornerOutDirection, isDegrees: true);
                                            leadPoint1.LeadOutArcCenterPoint = fourthLeadOutArcCenterPoint;
                                            leadPoint1.LeadOutAngle = cornerOutDirection;
                                            leadPoint1.LeadOutRadius = leadOutRadius;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        break;
                                    }
                                }
                                if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint1);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, useFirst);
                                if (!isValidLeadInOutPoints && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.AllowPiercingOverlap)
                                    {
                                        isValidLeadInOutPoints = true;
                                    }
                                    else
                                    {
                                        ArgumentNullException.ThrowIfNull(leadPointInput);
                                        leadPoint1.LeadCuttingDirection.ManualCuttingDirection = leadPointInput.ManualCuttingDirection;
                                        leadPointInput.Validity.IsAllowedToContinue = false;
                                        leadPointInput.IsAllowedToValidate = false;
                                    }
                                }
                                if (isValidLeadInOutPoints && !usedEndpointFallback)
                                {
                                    CurveParameter otherCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, leadPoint1.LiloPointOnShape, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter otherShapeParam = otherCurveParameter;
                                    CurveParameter thirdCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, leadPoint1.LiloPointOnShape, curveTool.CurveParam.Direction)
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
                                        if (nearestIndex == otherDrawObjects.Count - 1)
                                        {
                                            nearestIndex = 0;
                                            drawObject = otherDrawObjects[0];
                                        }
                                        else
                                        {
                                            nearestIndex++;
                                            drawObject = otherDrawObjects[nearestIndex];
                                        }
                                        continue;
                                    }
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam));
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdShapeParam));
                                    needsReverse = true;
                                }
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Circle }:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, meetPoint, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, isDegrees: true);
                                if (useFirst)
                                {
                                    if (leadInAsArc)
                                    {
                                        if (!leadPoint1.IsModified && !isLoopHandled && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(leadInAsArc, drawObject, ref leadInRadius, ref leadInLength);
                                            leadPoint1.LeadInRadius = leadInRadius;
                                            leadPoint1.LeadInLength = leadInLength;
                                        }
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double lineInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint lineInCenter = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadInRadius, isRounded: false);
                                            double leadInDirection = num - lineInSweep;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                leadInDirection = num + lineInSweep;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(lineInCenter, leadInRadius, leadInDirection, isDegrees: true);
                                            leadPoint1.LeadInArcCenterPoint = lineInCenter;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !isLoopHandled && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double leadInDirection = num - 90.0 - leadInAngle;
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, isDegrees: true);
                                    }
                                    if (leadPoint1.IsLeadOutAsArcSelected)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double lineOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint lineOutCenter = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadOutRadius, isRounded: false);
                                            double lineArcOutDirection = num + lineOutSweep;
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(lineOutCenter, leadOutRadius, lineArcOutDirection, isDegrees: true);
                                            leadPoint1.LeadOutArcCenterPoint = lineOutCenter;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !isLoopHandled && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double straightOutDirection = num + 90.0 + leadOutAngle;
                                        if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                        {
                                            straightOutDirection = num - 90.0 - leadOutAngle;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, straightOutDirection, isDegrees: true);
                                    }
                                }
                                else
                                {
                                    if (secondLeadInAsArc)
                                    {
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double polyInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint polyInCenter = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, isRounded: false);
                                            double leadInDirection = num - polyInSweep + 180.0;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                leadInDirection = num - 180.0 + polyInSweep;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(polyInCenter, leadInRadius, leadInDirection, isDegrees: true);
                                            leadPoint1.LeadInArcCenterPoint = polyInCenter;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double leadInDirection = num + 90.0 - leadInAngle;
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, isDegrees: true);
                                    }
                                    if (secondLeadOutAsArc)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double polyOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint polyOutCenter = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadOutRadius, isRounded: false);
                                            double polyArcOutDirection = num + polyOutSweep + 180.0;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                polyArcOutDirection = num + 180.0 - polyOutSweep;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(polyOutCenter, leadOutRadius, polyArcOutDirection, isDegrees: true);
                                            leadPoint1.LeadOutArcCenterPoint = polyOutCenter;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double polyLineOutDirection = num - 90.0 + leadOutAngle;
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, polyLineOutDirection, isDegrees: true);
                                    }
                                }
                                if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint1);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, useFirst);
                                if (!isValidLeadInOutPoints && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.AllowPiercingOverlap)
                                    {
                                        isValidLeadInOutPoints = true;
                                    }
                                    else
                                    {
                                        ArgumentNullException.ThrowIfNull(leadPointInput);
                                        leadPoint1.LeadCuttingDirection.ManualCuttingDirection = leadPointInput.ManualCuttingDirection;
                                        leadPointInput.Validity.IsAllowedToContinue = false;
                                        leadPointInput.IsAllowedToValidate = false;
                                    }
                                }
                                if (isValidLeadInOutPoints)
                                {
                                    double endAngle = num + 180.0;
                                    CommonEnums.EArc3PDirection direction = useFirst ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                    CurveParameter fourthCurveParameter = new(circleParameter2.CenterPoint, circleParameter2.Radius, num, endAngle)
                                    {
                                        Direction = direction,
                                        IsGenerated = circleParameter2.IsGenerated,
                                        IsConvertedToNormal = circleParameter2.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel),
                                        IsLastCut = circleParameter2.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam = fourthCurveParameter;
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                    CurveParameter curveParameter3 = new(circleParameter2.CenterPoint, circleParameter2.Radius, endAngle, num)
                                    {
                                        Direction = direction,
                                        IsGenerated = circleParameter2.IsGenerated,
                                        IsConvertedToNormal = circleParameter2.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel),
                                        IsLastCut = circleParameter2.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam2 = curveParameter3;
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                                    needsReverse = true;
                                }
                                break;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int index = 0; index < polylinePoints.Length - 1; index++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints[index], polylinePoints[index + 1], meetPoint, hitWidth))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints[index], polylinePoints[index + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints[index], polylinePoints[index + 1], meetPoint, isUnbounded: false);
                                        count2 = index;
                                        break;
                                    }
                                }
                                double leadInDirection;
                                double segmentOutDirection;
                                if (useFirst)
                                {
                                    leadInDirection = 180.0 + num - leadInAngle;
                                    segmentOutDirection = num + leadOutAngle;
                                }
                                else
                                {
                                    leadInDirection = 180.0 + num - leadInAngle;
                                    segmentOutDirection = num + leadOutAngle;
                                }
                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInLength, leadInDirection, isDegrees: true);
                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, segmentOutDirection, isDegrees: true);
                                if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint1);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, useFirst);
                                if (!isValidLeadInOutPoints)
                                {
                                    leadPoint1.LeadInPoint = OppositePointOnCircle(unitPoint, leadInLength, leadInDirection);
                                    leadPoint1.LeadOutPoint = OppositePointOnCircle(unitPoint, leadOutLength, segmentOutDirection);
                                    isValidLeadInOutPoints = LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, useFirst);
                                }
                                if (!isValidLeadInOutPoints && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.AllowPiercingOverlap)
                                    {
                                        isValidLeadInOutPoints = true;
                                    }
                                    else
                                    {
                                        ArgumentNullException.ThrowIfNull(leadPointInput);
                                        leadPoint1.LeadCuttingDirection.ManualCuttingDirection = leadPointInput.ManualCuttingDirection;
                                        leadPointInput.Validity.IsAllowedToContinue = false;
                                        leadPointInput.IsAllowedToValidate = false;
                                    }
                                }
                                if (isValidLeadInOutPoints)
                                {
                                    List<UnitPoint> unitPoints = [unitPoint, .. polylinePoints.Skip(count2)];
                                    UnitPoint[] P = [.. unitPoints];
                                    PolyLineParameter shapeParam3 = new(ref P);
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, shapeParam3));
                                    unitPoints.Clear();
                                    unitPoints.AddRange(polylinePoints.Take(count2));
                                    unitPoints.Add(unitPoint);
                                    P = [.. unitPoints];
                                    shapeParam3 = new PolyLineParameter(ref P);
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, shapeParam3));
                                    needsReverse = true;
                                }
                                break;
                            }
                        case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                            {
                                EllipseTool? ellipseTool = ellipse;
                                CommonEnums.EArc3PDirection eArc3PDirection = useFirst ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, meetPoint);
                                double length = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                                length += CommonConstants.MMScan;
                                List<IDrawObject> thirdDrawObjects = [];
                                thirdDrawObjects = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                                thirdDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(thirdDrawObjects, eArc3PDirection);
                                LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(thirdDrawObjects, length, ellipseTool.EllipseParam.CenterPoint, num);
                                if (ellipsePolyLineAtAngle != null)
                                {
                                    IDrawObject thirdDrawObject = ellipsePolyLineAtAngle;
                                    int polyLineIndex = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                    if (polyLineIndex != -1)
                                    {
                                        polyLineIndex = (polyLineIndex == 0) ? (thirdDrawObjects.Count - 1) : (polyLineIndex - 1);
                                        thirdDrawObject = thirdDrawObjects[polyLineIndex];
                                    }
                                    leadPoint1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                    UnitPoint firstUnitPoint = thirdDrawObject.ShapeParam.Points[0];
                                    UnitPoint secondUnitPoint = thirdDrawObject.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                                    if (useFirst)
                                    {
                                        if (leadInAsArc)
                                        {
                                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                                            {
                                                double splitInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint splitInCenter = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                                                double splitInBaseAngle = LineHelper.LineAngle(splitInCenter, leadPoint1.LiloPointOnShape);
                                                double leadInDirection = splitInBaseAngle - splitInSweep;
                                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(splitInCenter, leadInRadius, leadInDirection, isDegrees: true);
                                                leadPoint1.LeadInArcCenterPoint = splitInCenter;
                                            }
                                            else
                                            {
                                                leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                                leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                            }
                                        }
                                        if (leadPoint1.IsLeadOutAsArcSelected)
                                        {
                                            if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                            {
                                                double splitOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint splitOutCenter = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, isRounded: false);
                                                double splitOutBaseAngle = LineHelper.LineAngle(splitOutCenter, leadPoint1.LiloPointOnShape);
                                                double splitOutDirection = splitOutBaseAngle + splitOutSweep;
                                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(splitOutCenter, leadOutRadius, splitOutDirection, isDegrees: true);
                                                leadPoint1.LeadOutArcCenterPoint = splitOutCenter;
                                            }
                                            else
                                            {
                                                leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                                leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (secondLeadInAsArc)
                                        {
                                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                                            {
                                                double nextInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint nextInCenter = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                                                double nextInBaseAngle = LineHelper.LineAngle(nextInCenter, leadPoint1.LiloPointOnShape);
                                                double leadInDirection = nextInBaseAngle - nextInSweep;
                                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(nextInCenter, leadInRadius, leadInDirection, isDegrees: true);
                                                leadPoint1.LeadInArcCenterPoint = nextInCenter;
                                            }
                                            else
                                            {
                                                leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                                leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                            }
                                        }
                                        if (secondLeadOutAsArc)
                                        {
                                            if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                            {
                                                double nextOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint nextOutCenter = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, isRounded: false);
                                                double nextOutBaseAngle = LineHelper.LineAngle(nextOutCenter, leadPoint1.LiloPointOnShape);
                                                double nextOutDirection = nextOutBaseAngle + nextOutSweep;
                                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(nextOutCenter, leadOutRadius, nextOutDirection, isDegrees: true);
                                                leadPoint1.LeadOutArcCenterPoint = nextOutCenter;
                                            }
                                            else
                                            {
                                                leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                                leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint1);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, useFirst);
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
                                        int lastPolyLineIndex = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                        drawObjects.Add(ellipsePolyLineAtAngle);
                                        if (lastPolyLineIndex != thirdDrawObjects.Count - 1)
                                        {
                                            drawObjects.AddRange(thirdDrawObjects.Skip(lastPolyLineIndex + 1));
                                        }
                                        if (lastPolyLineIndex > 0)
                                        {
                                            drawObjects.AddRange(thirdDrawObjects.Take(lastPolyLineIndex));
                                        }
                                    }
                                    break;
                                }
                                return false;
                            }
                    }
                    if (isValidLeadInOutPoints)
                    {
                        ArgumentNullException.ThrowIfNull(contourToReorder);
                        contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                        switch (drawObject.ObjectType)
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
                                if (needsReverse)
                                {
                                    contourToReorder.CloseShapeParam.DrawingObjects.Add(drawObjects[0]);
                                    if (nearestIndex != otherDrawObjects.Count - 1)
                                    {
                                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects.Skip(nearestIndex + 1));
                                    }
                                    if (nearestIndex > 0)
                                    {
                                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects.Take(nearestIndex));
                                    }
                                    contourToReorder.CloseShapeParam.DrawingObjects.Add(drawObjects[1]);
                                }
                                else
                                {
                                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects.Skip(nearestIndex));
                                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects.Take(nearestIndex));
                                }
                                break;
                            case CommonEnums.EShape.Ellipse:
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                break;
                            case CommonEnums.EShape.Circle:
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                break;
                        }
                        leadPoint1.DrawObjects.Clear();
                        leadPoint1.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                        if (hasSideAndBevelTransition)
                        {
                            List<IDrawObject>? fourthDrawObjects = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(leadPoint1.DrawObjects, leadPoint1.CuttingDirection, isOuterShape: true, isPreview: false);
                            if (fourthDrawObjects is not null && isValidLeadInOutPoints)
                            {
                                leadPoint1.DrawObjects.Clear();
                                leadPoint1.DrawObjects.AddRange(fourthDrawObjects);
                                isValidLeadInOutPoints = TryApplyLeadBevels(leadPoint1);
                            }
                            else
                            {
                                isValidLeadInOutPoints = false;
                            }
                            if (!isValidLeadInOutPoints)
                            {
                                return false;
                            }
                        }
                        if (LeadHelper.HasLeadInPoint(leadPoint1))
                        {
                            LeadHelper.SetPiercingHoleForLead(leadPoint1, cuttingOffset, activeConfiguration.IsLaserMachine);
                        }
                        if (leadPoint1.IsGeneratedBasedOnNewStrategy)
                        {
                            leadPoint1.IsGeneratedBasedOnNewStrategy = false;
                        }
                    }
                    if (useFirst || oldLeadPoint?.IsGeneratedBasedOnNewStrategy != true || isValidLeadInOutPoints || isLoopHandled)
                    {
                        if (isValidLeadInOutPoints && !activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                        {
                            ResetLeadOut(leadPoint1);
                        }
                        return isValidLeadInOutPoints;
                    }
                    break;
                }
                isLoopHandled = true;
            }
            UpdateLeadPointInput requiredUpdateInput = updateLeadPointInput0 ?? throw new InvalidOperationException();
            LeadPoint? secondLeadPoint = LeadPointFactory.ReverseCloseShapeLead(requiredUpdateInput, hitWidth, isInner: true);
            if (secondLeadPoint == null)
            {
                return false;
            }
            LeadHelper.CopyLeadValues(ref leadPoint1, secondLeadPoint);
            return true;
        }

        private static UnitPoint OppositePointOnCircle(UnitPoint meetPoint, double radius, double leadInDirection)
        {
            return CircleHelper.PointOnCircle(meetPoint, radius, 180.0 + leadInDirection, isDegrees: true);
        }

        public static bool IsBisectPoint(IDrawObject firstDrawObject, IDrawObject secondDrawObject, UnitPoint meetPoint)
        {
            if ((IsShapeEndpointAt(checkStart: true, 0.001, meetPoint, firstDrawObject) || IsShapeEndpointAt(checkStart: false, 0.001, meetPoint, firstDrawObject)) && (IsShapeEndpointAt(checkStart: true, 0.001, meetPoint, firstDrawObject) || IsShapeEndpointAt(checkStart: false, 0.001, meetPoint, secondDrawObject)))
            {
                if (firstDrawObject is LineTool firstLine && secondDrawObject is LineTool secondLine)
                {
                    LineParameter lineParameter = firstLine.LineParam;
                    LineParameter otherLineParameter = secondLine.LineParam;
                    if (lineParameter.Angle.EqualsInPrecision(otherLineParameter.Angle, 0.001))
                    {
                        return true;
                    }
                }
                else if (firstDrawObject is CurveTool firstCurve && secondDrawObject is CurveTool secondCurve)
                {
                    CurveParameter curveParameter = firstCurve.CurveParam;
                    CurveParameter otherCurveParameter = secondCurve.CurveParam;
                    if (curveParameter.CenterPoint.EqualsInPrecision(otherCurveParameter.CenterPoint, 0.001) && curveParameter.Radius.EqualsInPrecision(otherCurveParameter.Radius, 0.001))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, List<IDrawObject> drawObjects, int otherDrawObjectIndex, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool leadRejected, bool canUseAlternativeLeadSettings, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0, bool useFallback = true)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            ArgumentNullException.ThrowIfNull(contour);
            ArgumentNullException.ThrowIfNull(contourToReorder);
            ArgumentNullException.ThrowIfNull(nestedShapes);
            ArgumentNullException.ThrowIfNull(leadPoint);
            if (otherDrawObjectIndex < 0 || otherDrawObjectIndex >= drawObjects.Count)
            {
                return false;
            }

            IDrawObject drawObject = drawObjects[otherDrawObjectIndex];
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            if (useFallback)
            {
                startPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, drawObject, tryLeadAt0);
            }
            return TryPlaceOuterLeads(bevelCuttingType0, drawObjects, otherDrawObjectIndex, startPoint, contour, contourToReorder, nestedShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, leadLocationStrategy0, tryLeadAt0);
        }

        public static bool GetBevelOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, List<IDrawObject> drawObjects, int thirdDrawObjectIndex, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool leadRejected, bool canUseAlternativeLeadSettings, bool moveOnly, bool onMove = false)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            ArgumentNullException.ThrowIfNull(contour);
            ArgumentNullException.ThrowIfNull(contourToReorder);
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool flag = leadPoint.DrawObjects.Any(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            if (moveOnly)
            {
                flag = false;
            }
            List<LoopDetails> otherLoopDetails = [];
            if (flag)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(contourToReorder);
                otherLoopDetails = LeadHelper.GetLoopDetails(contourToReorder);
                ArgumentNullException.ThrowIfNull(contourToReorder);
                LeadHelper.RemoveLoops(otherLoopDetails, contourToReorder.CloseShapeParam.DrawingObjects);
                ArgumentNullException.ThrowIfNull(contour);
                LeadHelper.RemoveLoops(otherLoopDetails, contour.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(otherLoopDetails, drawObjects);
                int num = -1;
                ArgumentNullException.ThrowIfNull(drawObjects);
                if (thirdDrawObjectIndex >= drawObjects.Count)
                {
                    for (int index = thirdDrawObjectIndex; index < closeShapeTool.CloseShapeParam.DrawingObjects.Count; index++)
                    {
                        IDrawObject otherDrawObject = closeShapeTool.CloseShapeParam.DrawingObjects[index];
                        IDrawObject? drawObject = drawObjects.FirstOrDefault(drawObject3 => drawObject3.FamilyId == otherDrawObject.FamilyId);
                        if (drawObject != null)
                        {
                            num = drawObjects.IndexOf(drawObject);
                            break;
                        }
                    }
                }
                if (num != -1)
                {
                    thirdDrawObjectIndex = num;
                }
            }
            if (thirdDrawObjectIndex >= 0 && thirdDrawObjectIndex < drawObjects.Count)
            {
                IDrawObject thirdDrawObject = drawObjects[thirdDrawObjectIndex];
                UnitPoint startPoint = ShapeHelper.GetStartPoint(thirdDrawObject);
                LoopDetails? loopDetails = null;
                if (flag)
                {
                    loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(startPoint, otherLoopDetails);
                    ArgumentNullException.ThrowIfNull(contourToReorder);
                    LeadHelper.AddLoops(otherLoopDetails, loopDetails, contourToReorder.CloseShapeParam.DrawingObjects);
                    ArgumentNullException.ThrowIfNull(contour);
                    LeadHelper.AddLoops(otherLoopDetails, loopDetails, contour.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(otherLoopDetails, loopDetails, drawObjects);
                    contour.InvalidateContourRegion();
                }
                if (flag && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(startPoint))
                {
                    loopDetails = null;
                    RestoreLoops(otherLoopDetails, contourToReorder, contour, drawObjects);
                }
                thirdDrawObjectIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject);
                bool placed = false;
                if ((placed = TrySetBevelOuterLeads(bevelCuttingType0, drawObjects, thirdDrawObjectIndex, startPoint, contour, contourToReorder, nestedShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, moveOnly, onMove: onMove)) && (drawObjects.Count != 1 || drawObjects[0].ObjectType != CommonEnums.EShape.Circle))
                {
                    placed = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: true, hasPartialBevel: false, isPreview: false);
                }
                if (!placed)
                {
                    RestoreSavedEdgeEndpoints(drawObjects);
                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    contour.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    if (flag)
                    {
                        RestoreLoops(otherLoopDetails, contourToReorder, contour, drawObjects);
                    }
                }
                ClearSavedEdgeEndpoints();
                return placed;
            }
            if (flag)
            {
                RestoreLoops(otherLoopDetails, contourToReorder, contour, drawObjects);
            }
            return false;
        }

        public static bool GetBevelOuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, List<IDrawObject> drawObjects, int thirdDrawObjectIndex, CloseShapeTool contour, CloseShapeTool contourToReorder, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool leadRejected, bool useAlternativeSettings, bool isBisectPoint)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            ArgumentNullException.ThrowIfNull(drawObjects);
            List<IDrawObject> otherDrawObjects = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.CloneWithSameId();
            ArgumentNullException.ThrowIfNull(contour);
            ArgumentNullException.ThrowIfNull(contourToReorder);
            bool flag = contour.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            bool isCircle = contour.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
            List<IDrawObject> thirdDrawObjects = drawObjects;
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool hasLoop = leadPoint.DrawObjects.Any(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            if (isBisectPoint)
            {
                hasLoop = false;
            }
            List<LoopDetails> otherLoopDetails = [];
            if (hasLoop)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(contourToReorder);
                otherLoopDetails = LeadHelper.GetLoopDetails(contourToReorder);
                ArgumentNullException.ThrowIfNull(contourToReorder);
                LeadHelper.RemoveLoops(otherLoopDetails, contourToReorder.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(otherLoopDetails, contour.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(otherLoopDetails, drawObjects);
                int num = -1;
                ArgumentNullException.ThrowIfNull(drawObjects);
                if (thirdDrawObjectIndex >= drawObjects.Count)
                {
                    for (int index = thirdDrawObjectIndex; index < closeShapeTool.CloseShapeParam.DrawingObjects.Count; index++)
                    {
                        IDrawObject otherDrawObject = closeShapeTool.CloseShapeParam.DrawingObjects[index];
                        IDrawObject? drawObject = drawObjects.FirstOrDefault(drawObject3 => drawObject3.FamilyId == otherDrawObject.FamilyId);
                        if (drawObject != null)
                        {
                            num = drawObjects.IndexOf(drawObject);
                            break;
                        }
                    }
                }
                if (num != -1)
                {
                    thirdDrawObjectIndex = num;
                }
            }
            if (thirdDrawObjectIndex >= 0 && thirdDrawObjectIndex < drawObjects.Count)
            {
                IDrawObject thirdDrawObject = drawObjects[thirdDrawObjectIndex];
                UnitPoint startPoint = ShapeHelper.GetStartPoint(thirdDrawObject);
                LoopDetails? loopDetails = null;
                if (hasLoop)
                {
                    loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(startPoint, otherLoopDetails);
                    ArgumentNullException.ThrowIfNull(contourToReorder);
                    LeadHelper.AddLoops(otherLoopDetails, loopDetails, contourToReorder.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(otherLoopDetails, loopDetails, contour.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(otherLoopDetails, loopDetails, drawObjects);
                    contour.InvalidateContourRegion();
                }
                if (hasLoop && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(startPoint))
                {
                    loopDetails = null;
                    RestoreLoops(otherLoopDetails, contourToReorder, contour, drawObjects);
                }
                bool updated = false;
                thirdDrawObjectIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject);
                IDrawObject firstDrawObject = otherDrawObjects.First();
                IDrawObject secondDrawObject = otherDrawObjects.Last();
                isBisectPoint = IsBisectPoint(firstDrawObject, secondDrawObject, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape);
                if (!isCircle && isBisectPoint)
                {
                    ShapeHelper.ReverseShapes(ref otherDrawObjects);
                    ShapeHelper.ReverseShapes(ref thirdDrawObjects);
                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                    if (flag)
                    {
                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                    }
                    else
                    {
                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(thirdDrawObjects);
                    }
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    if (flag)
                    {
                        contour.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                    }
                    else
                    {
                        contour.CloseShapeParam.DrawingObjects.AddRange(thirdDrawObjects);
                    }
                    if (isCircle)
                    {
                        leadPoint.LiloPointOnShape = updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape;
                    }
                    Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(thirdDrawObjects, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, 3.0);
                    if (tuple == null)
                    {
                        return false;
                    }
                    int item = tuple.Item1;
                    updated = TryUpdateOuterLeads(updateLeadPointInput0, contourToReorder.CloseShapeParam.DrawingObjects, item, thirdDrawObjects, contour, contourToReorder, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isBisectPoint, CuttingOrderHelper.GetDefaultLeadLocation());
                }
                else
                {
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
                    {
                        ShapeHelper.ReverseShapes(ref otherDrawObjects);
                    }
                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                    if (isCircle)
                    {
                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(thirdDrawObjects);
                    }
                    else
                    {
                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                    }
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    if (isCircle)
                    {
                        contour.CloseShapeParam.DrawingObjects.AddRange(thirdDrawObjects);
                    }
                    else
                    {
                        contour.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                    }
                    updated = TryUpdateOuterLeads(updateLeadPointInput0, thirdDrawObjects, 0, otherDrawObjects, contour, contourToReorder, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isBisectPoint, CuttingOrderHelper.GetDefaultLeadLocation());
                }
                if (updated)
                {
                    isCircle = drawObjects.Count == 1 && drawObjects[0].ObjectType == CommonEnums.EShape.Circle;
                    updated = (leadPoint.LeadCuttingDirection.ManualCuttingDirection == leadPoint.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, updateLeadPointInput0.BevelType, isOuterShape: true, hasPartialBevel: false, isPreview: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint, updateLeadPointInput0.BevelType, isOuterShape: true, hasPartialBevel: false, isPreview: false);
                }
                ClearSavedEdgeEndpoints();
                MOldLeadPoint = null;
                return updated;
            }
            if (hasLoop)
            {
                RestoreLoops(otherLoopDetails, contourToReorder, contour, drawObjects);
            }
            return false;
        }

        public static bool GetBevelInnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, IReadOnlyList<IDrawObject> firstDrawObjects, CloseShapeTool contour, CloseShapeTool contourToReorder, ref bool useAlternativeSettings, ref LeadPoint leadPoint, ref bool isAllowedToValidate)
        {
            bool flag;
            ArgumentNullException.ThrowIfNull(contour);
            _ = contour.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            bool isCircle = contour.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
            bool leadRejected = false;
            _ = Configuration.GetConfiguration();
            bool updated;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            List<IDrawObject> drawObjects = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.CloneWithSameId(includeBevels: true);
            if (!updateLeadPointInput0.MousePoint.IsEmpty && contour.CloseShapeParam.DrawingObjects.Count == 1)
            {
                CommonEnums.EShape objectType = contour.CloseShapeParam.DrawingObjects[0].ObjectType;
                if (objectType == CommonEnums.EShape.Circle)
                {
                }
            }
            IDrawObject drawObject2 = drawObjects.First();
            IDrawObject drawObject = drawObjects.Last();
            _ = IsBisectPoint(drawObject2, drawObject, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape);
            updated = false;
            ArgumentNullException.ThrowIfNull(leadPoint);
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(drawObjects, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, 3.0);
            if (tuple == null)
            {
                return false;
            }
            int item = tuple.Item1;
            int itemIndex = item;
            ArgumentNullException.ThrowIfNull(contourToReorder);
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            if (isCircle)
            {
                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(firstDrawObjects);
            }
            else
            {
                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            }
            contour.CloseShapeParam.DrawingObjects.Clear();
            if (isCircle)
            {
                contour.CloseShapeParam.DrawingObjects.AddRange(firstDrawObjects);
            }
            else
            {
                contour.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            }
            return (flag = GetBevelInnerCloseShapeLeadPointUsingFormulasV2(updateLeadPointInput0, firstDrawObjects, itemIndex, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, drawObjects, contour, contourToReorder, updateLeadPointInput0.NestedShapesOrEmpty, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, updated))
                ? flag
                : flag;
        }

        internal static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, LeadPoint leadPoint, LeadPoint? mOldLeadPoint, List<CAMShapeTool> nestedShapes, double hitWidth, int shapeIndexAtPoint, UnitPoint meetPoint, ref bool isAllowedToValidate, Func<bool>? func27, bool canUseAlternativeLeadSettings, bool isClickedOnLoop, CommonEnums.TryLeadAt tryLeadAt0, bool useFallback = false)
        {
            MOldLeadPoint = mOldLeadPoint;
            ArgumentNullException.ThrowIfNull(leadPoint);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            bool flag = leadPoint.DrawObjects.Any(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref drawObjects);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(drawObjects, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            CloseShapeTool closeShape = (CloseShapeTool)closeShapeTool.Clone();
            closeShape.Id = id;
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(drawObjects);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            bool leadRejected = false;
            int num = shapeIndexAtPoint;
            UnitPoint unitPoint = meetPoint;
            if (isClickedOnLoop && flag)
            {
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShape);
                LoopDetails? loopDetails2 = LeadHelper.FindLoopBasedOnPoint(meetPoint, loopDetails, hitWidth);
                if (loopDetails2 == null)
                {
                    return false;
                }
                LeadHelper.RemoveLoop(loopDetails2, closeShape.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoop(loopDetails2, drawObjects);
                closeShapeTool.InvalidateContourRegion();
                meetPoint = loopDetails2.MeetPoint;
                shapeIndexAtPoint = ShapeHelper.FindShapeIndexAtPoint(drawObjects, meetPoint);
                if (shapeIndexAtPoint == -1)
                {
                    shapeIndexAtPoint = num;
                    meetPoint = unitPoint;
                    LeadHelper.AddLoop(loopDetails2, closeShape.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoop(loopDetails2, drawObjects);
                    closeShapeTool.InvalidateContourRegion();
                    isClickedOnLoop = false;
                    if (drawObjects[shapeIndexAtPoint].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                }
            }
            bool placed = TryPlaceOuterLeads(bevelCuttingType0, drawObjects, shapeIndexAtPoint, meetPoint, closeShapeTool, closeShape, nestedShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, CuttingOrderHelper.GetDefaultLeadLocation(), tryLeadAt0);
            MOldLeadPoint = null;
            if (useFallback && placed)
            {
                List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: true, isPreview: false);
                if (list is not null && placed)
                {
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(list);
                    placed = TryApplyLeadBevels(leadPoint);
                }
                else
                {
                    placed = false;
                }
                if (!placed)
                {
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(drawObjects);
                    closeShape.CloseShapeParam.DrawingObjects.Clear();
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                }
            }
            if (!placed)
            {
                if (leadRejected && canUseAlternativeLeadSettings)
                {
                    ArgumentNullException.ThrowIfNull(func27);
                    if (!func27())
                    {
                        throw new LeadPointFailedException();
                    }
                    isAllowedToValidate = false;
                }
                throw new LeadPointFailedException();
            }
            return placed;
        }

        private static bool IsPreferredStartPoint(CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt, UnitPoint meetPoint, IDrawObject drawObject)
        {
            if (drawObject.ObjectType == CommonEnums.EShape.Curve && !drawObject.ShapeParam.IsGeneratedObject())
            {
                switch (tryLeadAt)
                {
                    case CommonEnums.TryLeadAt.PointAt315Angle:
                        {
                            UnitPoint unitPoint = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy, drawObject);
                            if (unitPoint != UnitPoint.Empty && !ShapeHelper.IsStartOrEndPoint(drawObject, unitPoint) && meetPoint.EqualsInPrecision4(unitPoint))
                            {
                                return false;
                            }
                            break;
                        }
                    case CommonEnums.TryLeadAt.MidPoint:
                        if (meetPoint.EqualsInPrecision4(((CurveTool)drawObject).CurveParam.ArcCenter))
                        {
                            return false;
                        }
                        break;
                    case CommonEnums.TryLeadAt.StartPoint:
                    case CommonEnums.TryLeadAt.EndPoint:
                    case CommonEnums.TryLeadAt.IntersectionPoint:
                    default:
                        break;
                }
            }
            return true;
        }

        private static bool IsShapeEndpointAt(bool checkStart, double tolerance, UnitPoint point, IDrawObject? shape)
        {
            return shape switch
            {
                { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } =>
                    point.IsConnected(checkStart ? curve.StartPoint : curve.EndPoint, tolerance),
                { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } =>
                    point.IsConnected(checkStart ? line.StartPoint : line.EndPoint, tolerance),
                _ => false
            };
        }

        private static bool TryPlaceOuterLeads(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int shapeIndexAtPoint, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
        {
            if (shapeIndexAtPoint < 0 || shapeIndexAtPoint >= drawObjects.Count)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject? drawObject2 = drawObjects.FirstOrDefault(drawObject9 => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject2, bevelCuttingType);
            int previousIndex = ShapeHelper.GetPreviousIndex(shapeIndexAtPoint, drawObjects.Count);
            int nextIndex = ShapeHelper.GetNextIndex(shapeIndexAtPoint, drawObjects.Count);
            IDrawObject drawObject = drawObjects[previousIndex];
            IDrawObject otherDrawObject = drawObjects[shapeIndexAtPoint];
            IDrawObject thirdDrawObject = drawObjects[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool placed = false;
            bool isPreferredStartPoint = IsPreferredStartPoint(leadLocationStrategy, tryLeadAt, meetPoint, otherDrawObject);
            if (otherDrawObject.ObjectType != CommonEnums.EShape.Circle && isPreferredStartPoint && !IsShapeEndpointAt(checkStart: false, connectionTolerance, meetPoint, drawObject))
            {
                IDrawObject fourthDrawObject = otherDrawObject;
                otherDrawObject = thirdDrawObject;
                drawObject = fourthDrawObject;
                if (!IsShapeEndpointAt(checkStart: true, connectionTolerance, meetPoint, otherDrawObject))
                {
                    meetPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy, otherDrawObject, tryLeadAt);
                }
                isPreferredStartPoint = IsPreferredStartPoint(leadLocationStrategy, tryLeadAt, meetPoint, otherDrawObject);
            }
            if (isPreferredStartPoint)
            {
                switch (otherDrawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    bool firstLeadValid = true;
                                    if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject nextObject = GetNextObject(otherDrawObject, drawObjects);
                                        if (nextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            firstLeadValid = false;
                                            if (!(placed = TryPlaceOuterLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                firstLeadValid = true;
                                            }
                                        }
                                    }
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject previousObject = GetPreviousObject(drawObject, drawObjects);
                                        if (previousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            firstLeadValid = false;
                                            if (!(placed = TryPlaceOuterCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                firstLeadValid = true;
                                            }
                                        }
                                    }
                                    if (firstLeadValid)
                                    {
                                        placed = TryPlaceOuterCurveCurveLead(curve, curve2, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, ref validate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                {
                                    bool secondLeadValid = true;
                                    if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject otherNextObject = GetNextObject(otherDrawObject, drawObjects);
                                        if (otherNextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            secondLeadValid = false;
                                            if (!(placed = TryPlaceOuterLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                secondLeadValid = true;
                                            }
                                        }
                                        if (otherNextObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                        {
                                            secondLeadValid = false;
                                            if (!(placed = TryPlaceOuterCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                secondLeadValid = true;
                                            }
                                        }
                                    }
                                    if (secondLeadValid)
                                    {
                                        placed = TryPlaceOuterCurveLineLead(curve, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: false, ref validate, ref leadRejected, useAlternativeSettings);
                                    }
                                    break;
                                }
                            default:
                                break;
                        }
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        switch (drawObject)
                        {
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    bool thirdLeadValid = true;
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject otherPreviousObject = GetPreviousObject(drawObject, drawObjects);
                                        if (otherPreviousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            thirdLeadValid = false;
                                            if (!(placed = TryPlaceOuterLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                thirdLeadValid = true;
                                            }
                                        }
                                        if (otherPreviousObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                        {
                                            thirdLeadValid = false;
                                            if (!(placed = TryPlaceOuterLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                thirdLeadValid = true;
                                            }
                                        }
                                    }
                                    if (thirdLeadValid)
                                    {
                                        placed = TryPlaceOuterLineCurveLead(leadEdgeLine, curve3, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: false, ref validate, ref leadRejected, useAlternativeSettings);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                placed = TryPlaceOuterLineLineLead(leadEdgeLine, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: false, ref validate, ref leadRejected, useAlternativeSettings);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        placed = TryPlaceOuterCircleLead(circle, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected, useAlternativeSettings, leadLocationStrategy);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        placed = TryPlaceOuterEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected, useAlternativeSettings);
                        break;
                    default:
                        break;
                }
            }
            else if (otherDrawObject is CurveTool singleCurve)
            {
                placed = TryPlaceOuterCurveCurveLead(singleCurve, singleCurve, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, ref validate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                if (placed && contourToReorder.CloseShapeParam.DrawingObjects is [var first, ..])
                {
                    otherDrawObject = first;
                }
            }
            if (configuration.UseManualLeadInLeadOutSettings)
            {
                List<IDrawObject> drawingObjects = contourToReorder.CloseShapeParam.DrawingObjects;
                int num = drawingObjects.IndexOf(otherDrawObject);
                int previousIndex2 = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
                bool skipTransition = false;
                bool skipPreviousTransition = false;
                if (num != -1)
                {
                    skipTransition = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[num]);
                }
                if (previousIndex2 != -1)
                {
                    skipPreviousTransition = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[previousIndex2]);
                }
                if (skipTransition)
                {
                    IDrawObject drawObject3 = drawingObjects[num];
                    placed = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint, drawObject3, contour, configuration, nestedShapes, isLeadOut: true, validate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                }
                if (skipPreviousTransition)
                {
                    IDrawObject drawObject4 = drawingObjects[previousIndex2];
                    placed = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint, drawObject4, contour, configuration, nestedShapes, isLeadOut: false, validate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                }
            }
            if (placed && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                int startIndex = -1;
                startIndex = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(startIndex)];
                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(startIndex));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(list);
            }
            if (placed)
            {
                if (!TryApplyLeadBevels(leadPoint))
                {
                    return false;
                }
                UpdatePiercingHole(leadPoint, configuration);
            }
            return placed;
        }

        private static bool TryUpdateOuterLeads(UpdateLeadPointInput updateLeadPointInput, List<IDrawObject> firstDrawObjects, int index3, List<IDrawObject> secondDrawObjects, CloseShapeTool contour, CloseShapeTool contourToReorder, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool leadRejected, bool useAlternativeSettings, bool isBisectPoint, CommonEnums.LeadLocationStrategy leadLocationStrategy)
        {
            bool flag = contour.CloseShapeParam.DrawingObjects is [{ ObjectType: CommonEnums.EShape.Circle }, ..];
            if (index3 < 0 || index3 >= secondDrawObjects.Count || (flag && index3 >= firstDrawObjects.Count))
            {
                return false;
            }

            UnitPoint liloPointOnShape = updateLeadPointInput.RequireOldLeadPoint().LiloPointOnShape;
            BevelCuttingType bevelType = updateLeadPointInput.BevelType;
            CommonEnums.TryLeadAt tryLeadAt = updateLeadPointInput.TryLeadAt;
            List<CAMShapeTool> nestedShapes = updateLeadPointInput.NestedShapesOrEmpty;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject? drawObject2 = firstDrawObjects.FirstOrDefault(drawObject3 => !drawObject3.ShapeParam.IsGeneratedObject() && drawObject3.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject2, bevelType);
            int previousIndex = ShapeHelper.GetPreviousIndex(index3, secondDrawObjects.Count);
            IDrawObject drawObject = secondDrawObjects[previousIndex];
            IDrawObject otherDrawObject = flag ? firstDrawObjects[index3] : secondDrawObjects[index3];
            bool updated = false;
            if (!isBisectPoint)
            {
                switch (otherDrawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case { ObjectType: CommonEnums.EShape.Curve }:
                                updated = TryUpdateOuterCurveLead(curve, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, leadLocationStrategy);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                updated = leadPoint.Type == BevelCuttingType.Side
                                    ? TryUpdateOuterCurveLineLead(curve, previousEdgeLine, liloPointOnShape, contour, nestedShapes, configuration, ref leadPoint, allowRetry: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings)
                                    : TrySetBevelOuterCurveLineLead(curve, previousEdgeLine, null, liloPointOnShape, contour, contourToReorder, nestedShapes, configuration, firstDrawObjects.Count, ref leadPoint, allowRetry: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isUpdate: true);
                                break;
                            default:
                                break;
                        }
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                updated = leadPoint.Type == BevelCuttingType.Side
                                    ? TryUpdateOuterLineCurveLead(leadEdgeLine, curve2, liloPointOnShape, contour, nestedShapes, configuration, ref leadPoint, allowRetry: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings)
                                    : TryUpdateBevelOuterLineCurveLead(leadEdgeLine, curve2, liloPointOnShape, contour, nestedShapes, configuration, ref leadPoint, allowRetry: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                updated = (leadPoint.Type != BevelCuttingType.Side) ? TrySetBevelOuterLineLineLead(leadEdgeLine, previousEdgeLine, null, liloPointOnShape, contour, contourToReorder, nestedShapes, configuration, firstDrawObjects.Count, ref leadPoint, acrossTransition: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, onMove: false) : TryUpdateOuterLineLineLead(leadEdgeLine, previousEdgeLine, liloPointOnShape, contour, nestedShapes, configuration, ref leadPoint, acrossTransition: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        updated = TryUpdateOuterCircleLead(circle, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        updated = TryPlaceOuterEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                        break;
                    default:
                        break;
                }
            }
            if (isBisectPoint)
            {
                switch (otherDrawObject)
                {
                    case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                        updated = (leadPoint.Type != BevelCuttingType.Side) ? TryUpdateBevelOuterCurveLead(curve3, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings) : TryUpdateOuterCurveLead(curve3, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, leadLocationStrategy);
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        updated = leadPoint.Type == BevelCuttingType.Side
                            ? GetLeadOnLineBisect(leadEdgeLine, liloPointOnShape, contourToReorder, ref leadPoint, configuration)
                            : drawObject is LineTool previousLine && TryUpdateBevelOuterLineLineLead(leadEdgeLine, previousLine, liloPointOnShape,
                                contour, nestedShapes, configuration, ref leadPoint, acrossTransition: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                        break;
                    case CircleTool circle2 when circle2.ObjectType == CommonEnums.EShape.Circle:
                        updated = (leadPoint.Type != BevelCuttingType.Side) ? TryUpdateBevelOuterCircleLead(circle2, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings) : TryUpdateOuterCircleLead(circle2, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                        break;
                    default:
                        break;
                }
            }
            if (configuration.UseManualLeadInLeadOutSettings)
            {
                List<IDrawObject> drawingObjects = contourToReorder.CloseShapeParam.DrawingObjects;
                int num = drawingObjects.IndexOf(otherDrawObject);
                int previousIndex2 = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
                bool skipTransition = false;
                bool skipPreviousTransition = false;
                if (num != -1)
                {
                    skipTransition = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[num]);
                }
                if (previousIndex2 != -1)
                {
                    skipPreviousTransition = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[previousIndex2]);
                }
                if (skipTransition)
                {
                    IDrawObject thirdDrawObject = drawingObjects[num];
                    updated = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint, thirdDrawObject, contour, configuration, nestedShapes, isLeadOut: true, isAllowedToValidate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                }
                if (skipPreviousTransition)
                {
                    IDrawObject fourthDrawObject = drawingObjects[previousIndex2];
                    updated = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint, fourthDrawObject, contour, configuration, nestedShapes, isLeadOut: false, isAllowedToValidate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                }
            }
            if (updated)
            {
                if (!TryApplyLeadBevels(leadPoint))
                {
                    return false;
                }
                UpdatePiercingHole(leadPoint, configuration);
            }
            return updated;
        }

        private static bool GetBevelInnerCloseShapeLeadPointUsingFormulasV2(UpdateLeadPointInput updateLeadPointInput0, IReadOnlyList<IDrawObject> firstDrawObjects, int startIndex, UnitPoint meetPoint, List<IDrawObject> secondDrawObjects, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool leadRejected, bool useAlternativeSettings, bool validate)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            ArgumentNullException.ThrowIfNull(firstDrawObjects);
            ArgumentNullException.ThrowIfNull(secondDrawObjects);
            ArgumentNullException.ThrowIfNull(nestedShapes);
            ArgumentNullException.ThrowIfNull(contour);
            ArgumentNullException.ThrowIfNull(contourToReorder);
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool flag = contour.CloseShapeParam.DrawingObjects is [{ ObjectType: CommonEnums.EShape.Circle }, ..];
            if (startIndex < 0 || startIndex >= secondDrawObjects.Count || (flag && startIndex >= firstDrawObjects.Count))
            {
                return false;
            }
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject? drawObject2 = firstDrawObjects.FirstOrDefault(drawObject3 => !drawObject3.ShapeParam.IsGeneratedObject() && drawObject3.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject2, updateLeadPointInput0.BevelType);
            int previousIndex = ShapeHelper.GetPreviousIndex(startIndex, secondDrawObjects.Count);
            int nextIndex = ShapeHelper.GetNextIndex(startIndex, secondDrawObjects.Count);
            IDrawObject drawObject = secondDrawObjects[previousIndex];
            IDrawObject otherDrawObject = flag ? firstDrawObjects[startIndex] : secondDrawObjects[startIndex];
            IDrawObject item = secondDrawObjects[nextIndex];
            bool updated = false;
            if (!validate)
            {
                switch (otherDrawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                updated = TryUpdateFormulaInnerCurveCurveLead(curve, curve2, meetPoint, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                updated = TrySetFormulaInnerCurveLineLead(curve, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, firstDrawObjects.Count, ref leadPoint, allowRetry: false, ref isAllowedToValidate, ref leadRejected, isUpdate: true);
                                break;
                            default:
                                break;
                        }
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        switch (drawObject)
                        {
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                                updated = TryUpdateFormulaInnerLineCurveLead(leadEdgeLine, curve3, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, firstDrawObjects.Count, ref leadPoint, allowRetry: false, ref isAllowedToValidate, ref leadRejected);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                updated = TryPlaceInnerLineLineLead(leadEdgeLine, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, firstDrawObjects.Count, ref leadPoint, acrossTransition: false, ref isAllowedToValidate, ref leadRejected, useFormula: true);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        updated = TryUpdateFormulaInnerCircleLead(circle, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        updated = TryPlaceOuterEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                        break;
                    default:
                        break;
                }
            }
            if (!updated && updateLeadPointInput0.WarnIntersectionAction != null)
            {
                _ = updateLeadPointInput0.WarnIntersectionAction();
                if (LeadPartCheckState.AllowPiercingOverlap)
                {
                    updated = true;
                }
            }
            if (updated)
            {
                int num = -1;
                num = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(item) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(num)];
                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(list);
                updated = (leadPoint.LeadCuttingDirection.ManualCuttingDirection == leadPoint.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, updateLeadPointInput0.BevelType, isOuterShape: false, hasPartialBevel: false, isPreview: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint, updateLeadPointInput0.BevelType, isOuterShape: false, hasPartialBevel: false, isPreview: false);
                if (!updated)
                {
                    RestoreSavedEdgeEndpoints(firstDrawObjects);
                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(firstDrawObjects);
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    contour.CloseShapeParam.DrawingObjects.AddRange(firstDrawObjects);
                    return updated;
                }
            }
            if (updated)
            {
                UpdatePiercingHole(leadPoint, configuration);
            }
            return updated;
        }

        public static bool GetLeadOnLineBisect(LineTool line, UnitPoint meetPoint, CloseShapeTool contour, ref LeadPoint leadPoint, Configuration configuration)
        {
            ArgumentNullException.ThrowIfNull(contour);
            ArgumentNullException.ThrowIfNull(configuration);
            _ = contour.CloseShapeParam.DrawingObjects[0].ObjectType;
            bool flag = true;
            bool isValid = false;
            bool hasNoIntersection = false;
            ArgumentNullException.ThrowIfNull(leadPoint);
            double leadInAngle = leadPoint.LeadInAngle;
            double leadOutAngle = leadPoint.LeadOutAngle;
            double leadInLength2 = leadPoint.LeadInLength;
            double leadOutLength2 = leadPoint.LeadOutLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadInLength = leadPoint.LeadInLength;
            double leadOutLength = leadPoint.LeadOutLength;
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            bool leadOutAsArc = leadPoint.IsLeadOutAsArcSelected;
            ArgumentNullException.ThrowIfNull(line);
            UnitPoint firstUnitPoint = line.ShapeParam.Points[0];
            UnitPoint secondUnitPoint = line.ShapeParam.Points[1];
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            _ = leadPoint.DrawObjects.Any(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (leadPoint.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint, shapesToLinesAndCurves, ref leadInRadius, ref leadInLength, ref leadInLength2, ref leadInAngle, ref leadOutRadius, ref leadOutLength, ref leadOutLength2, ref leadOutAngle);
            }
            if (!leadPoint.IsModified && !configuration.UseManualLeadInLeadOutSettings)
            {
                isLeadInAsArcSelected = true;
                leadOutAsArc = true;
                leadPoint.IsLeadInAsArcSelected = true;
                leadPoint.IsLeadOutAsArcSelected = true;
                if (!configuration.UseManualLeadInLeadOutSettings && configuration != null)
                {
                    if (line.ObjectType == CommonEnums.EShape.Circle)
                    {
                        leadInRadius = 2.0 * cuttingOffset;
                        leadInLength = leadInRadius * 2.0 * 3.14 / 2.0;
                        leadOutRadius = 2.0 * cuttingOffset;
                        leadOutLength = leadOutRadius * 2.0 * 3.14 / 4.0;
                    }
                    else
                    {
                        leadInRadius = 3.0 * cuttingOffset;
                        leadInLength = leadInRadius * 2.0 * 3.14 / 5.0;
                        leadOutRadius = 3.0 * cuttingOffset;
                        leadOutLength = 1.5 * cuttingOffset;
                    }
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadOutRadius = leadOutRadius;
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadOutLength = leadOutLength;
                }
            }
            num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
            leadPoint.LiloPointOnShape = meetPoint;
            if (isLeadInAsArcSelected)
            {
                if (leadInLength != 0.0 && leadInRadius != 0.0)
                {
                    double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, isRounded: false);
                    double leadInBaseAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                    double leadInDirection = leadInBaseAngle - leadInSweep;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        leadInDirection = leadInBaseAngle + leadInSweep;
                    }
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
            }
            if (leadOutAsArc)
            {
                if (leadOutAsArc && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else if (isLeadOutAsArcSelected && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, isRounded: false);
                    double leadOutBaseAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                    double leadOutDirection = leadOutBaseAngle + leadOutSweep;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        leadOutDirection = leadOutBaseAngle - leadOutSweep;
                    }
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutDirection, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                }
            }
            isValid = !flag || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: false);
            if (isValid && hasNoIntersection)
            {
                List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: true, isPreview: false);
                if (list is not null && isValid)
                {
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(list);
                    isValid = TryApplyLeadBevels(leadPoint);
                }
                else
                {
                    isValid = false;
                }
                if (!isValid)
                {
                    return false;
                }
            }
            return isValid;
        }

        private static bool TryPlaceOuterLineLineLead(LineTool edgeLine, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool acrossTransition, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double leadOutArcLength = 0.0;
            if (useAlternativeSettings)
            {
                _ = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                leadOutArcLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (acrossTransition)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(precedingLine, edgeLine))
                {
                    return false;
                }
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, requireOnFirst: true, requireOnSecond: true);
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                if (!useAlternativeSettings && lengthsModified)
                {
                    double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutLength = cuttingOffset + MExtraOffsetDistance;
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength, ref leadOutRadius, ref leadOutArcLength);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double edgeAngle;
                double precedingAngle;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = edgeAngle + 180.0;
                double leadOutDirection = precedingAngle + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && acrossTransition && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    double curveBisectorAngle = transition.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref contourToReorder, ref transition, ref leadPoint, transitionIndex, originalObjectCount, curveBisectorAngle))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryUpdateOuterLineLineLead(LineTool edgeLine, LineTool precedingLine, UnitPoint meetPoint, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, bool acrossTransition, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double leadOutArcLength = 0.0;
            if (useAlternativeSettings)
            {
                _ = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                leadOutArcLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (acrossTransition)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(precedingLine, edgeLine))
                {
                    return false;
                }
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, requireOnFirst: true, requireOnSecond: true);
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                if (!useAlternativeSettings && lengthsModified)
                {
                    double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutLength = cuttingOffset + MExtraOffsetDistance;
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength, ref leadOutRadius, ref leadOutArcLength);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double edgeAngle;
                double precedingAngle;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = edgeAngle + 180.0;
                double leadOutDirection = precedingAngle + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadInDirection = edgeAngle + 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadOutDirection = precedingAngle - 180.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceOuterLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength2 = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            if (useAlternativeSettings)
            {
                _ = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength2 = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = true;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(precedingCurve, edgeLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: false) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                bool rejected = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    rejected = true;
                }
                if (!useAlternativeSettings && lengthsModified)
                {
                    double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutRadius = precedingCurve.CurveParam.Radius;
                    leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                    if (rejected)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(precedingCurve);
                        double extraOffsetDistance = GetExtraOffsetDistance(precedingCurve, transitType);
                        leadOutLength2 = cuttingOffset + extraOffsetDistance;
                    }
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength2, ref leadOutRadius, ref leadOutLength);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        leadOutLength2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                }

                _ = (LineTool)edgeLine.Clone();
                double edgeAngle;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                leadInDirection = edgeAngle + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double lineAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                    }
                    if (rejected)
                    {
                        leadPoint.IsLeadOutAsArcSelected = false;
                        double leadOutDirection = lineAngle - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, leadOutDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength2;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, isRounded: false);
                        double leadOutAngle = lineAngle + leadOutSweep + 180.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                        leadPoint.LeadOutArcCenterPoint = unitPoint;
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (rejected)
                {
                    leadPoint.IsLeadOutAsArcSelected = false;
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    leadOutRadius = 0.0;
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength2, leadInRadius, leadOutRadius, ref leadPoint);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && allowRetry && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref contourToReorder, ref leadPoint, transitionIndex, originalObjectCount))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryUpdateOuterLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, UnitPoint meetPoint, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength = 0.0;
            double leadOutLength2 = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength2 = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = true;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(precedingCurve, edgeLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: false) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                bool rejected = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    rejected = true;
                }
                double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                if (!useAlternativeSettings && lengthsModified && !leadPoint.IsModified)
                {
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutRadius = precedingCurve.CurveParam.Radius;
                    leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                    if (rejected)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(precedingCurve);
                        double extraOffsetDistance = GetExtraOffsetDistance(precedingCurve, transitType);
                        leadOutLength2 = cuttingOffset + extraOffsetDistance;
                    }
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength2, ref leadOutRadius, ref leadOutLength);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc && leadPoint.IsLeadInAsArcSelected)
                    {
                        leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = _ = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    }
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc && leadPoint.IsLeadOutAsArcSelected)
                    {
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                        leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                    }
                    else
                    {
                        leadOutRadius = precedingCurve.CurveParam.Radius;
                        leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                    }
                }

                _ = (LineTool)edgeLine.Clone();
                double edgeAngle;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                leadInDirection = edgeAngle + 180.0;
                _ = leadPoint.LeadCuttingDirection.ManualCuttingDirection;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double lineAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                    }
                    if (rejected)
                    {
                        leadPoint.IsLeadOutAsArcSelected = false;
                        double leadOutDirection = lineAngle - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, leadOutDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength2;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, isRounded: false);
                        double leadOutAngle = lineAngle + leadOutSweep + 180.0;
                        if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            leadOutAngle = lineAngle - leadOutSweep + 180.0;
                        }
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                        leadPoint.LeadOutArcCenterPoint = unitPoint;
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (rejected)
                {
                    leadPoint.IsLeadOutAsArcSelected = false;
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    leadOutRadius = 0.0;
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength2, leadInRadius, leadOutRadius, ref leadPoint);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceOuterCurveLineLead(CurveTool edgeCurve, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength = 0.0;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double arcLeadInLength = 0.0;
            double leadOutRadius = 0.0;
            double leadOutArcLength = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                arcLeadInLength = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                leadOutArcLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(edgeCurve, precedingLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: true) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                bool rejected = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                {
                    rejected = true;
                }
                if (!useAlternativeSettings && lengthsModified)
                {
                    arcLeadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadInRadius = edgeCurve.CurveParam.Radius;
                    leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                    if (rejected)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(edgeCurve);
                        double extraOffsetDistance = GetExtraOffsetDistance(edgeCurve, transitType);
                        leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance;
                    }
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength, ref leadOutRadius, ref leadOutArcLength);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        arcLeadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double precedingAngle;
                double leadOutDirection;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                }
                if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
                {
                    double lineAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                    }
                    if (rejected)
                    {
                        leadPoint.IsLeadInAsArcSelected = false;
                        double leadInDirection = lineAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    else
                    {
                        double leadInSweep = arcLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, isRounded: false);
                        double leadInAngle = lineAngle - leadInSweep + 180.0;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = arcLeadInLength;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInAngle;
                    }
                }
                else if (rejected)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                leadOutDirection = precedingAngle + 180.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint, cuttingOffset);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && allowRetry && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref contourToReorder, ref leadPoint, transitionIndex, originalObjectCount))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceOuterCurveCurveLead(CurveTool edgeCurve, CurveTool precedingCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
        {
            double leadInLength = 0.0;
            double leadOutLength2 = 0.0;
            double leadInRadius = 0.0;
            double arcLeadInLength = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength2 = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                arcLeadInLength = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            switch (tryLeadAt)
            {
                case CommonEnums.TryLeadAt.PointAt315Angle:
                    {
                        UnitPoint liloPointOnShape = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy, edgeCurve);
                        if (liloPointOnShape == UnitPoint.Empty)
                        {
                            return false;
                        }
                        leadPoint.LiloPointOnShape = liloPointOnShape;
                        bool firstRejected = false;
                        bool secondRejected = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                        {
                            firstRejected = true;
                        }
                        if (!useAlternativeSettings)
                        {
                            leadInRadius = 3.0 * cuttingOffset;
                            arcLeadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                            leadOutRadius = 3.0 * cuttingOffset;
                            leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                            if (firstRejected)
                            {
                                BevelCuttingType transitType5 = LeadPoint.GetTransitType(edgeCurve);
                                double extraOffsetDistance5 = GetExtraOffsetDistance(edgeCurve, transitType5);
                                leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance5;
                            }
                            if (secondRejected)
                            {
                                BevelCuttingType transitType6 = LeadPoint.GetTransitType(edgeCurve);
                                double extraOffsetDistance6 = GetExtraOffsetDistance(edgeCurve, transitType6);
                                leadOutLength2 = cuttingOffset + extraOffsetDistance6;
                            }
                            if (configuration.IsLaserMachine)
                            {
                                ResetValues(ref leadOutRadius, ref leadOutLength, ref leadOutLength2);
                                ResetLeadOut(leadPoint);
                            }
                        }
                        double curveBisectorAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                        {
                            curveBisectorAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                        }
                        if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            if (firstRejected)
                            {
                                leadPoint.IsLeadInAsArcSelected = false;
                                double bisectorInAngle = curveBisectorAngle;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, bisectorInAngle, isDegrees: true);
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            }
                            else
                            {
                                double bisectorInSweep = arcLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(curveBisectorAngle), leadInRadius, isRounded: false);
                                double leadInAngle3 = curveBisectorAngle - bisectorInSweep + 180.0;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInAngle3, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                                leadPoint.LeadInLength = arcLeadInLength;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInAngle = leadInAngle3;
                            }
                        }
                        else if (firstRejected)
                        {
                            leadPoint.IsLeadInAsArcSelected = false;
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            if (secondRejected)
                            {
                                leadPoint.IsLeadOutAsArcSelected = false;
                                double bisectorOutAngle = curveBisectorAngle - 45.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, bisectorOutAngle, isDegrees: true);
                                leadPoint.LeadOutLength = leadOutLength2;
                                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            }
                            else
                            {
                                double bisectorOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(curveBisectorAngle), leadOutRadius, isRounded: false);
                                double leadOutAngle3 = curveBisectorAngle + bisectorOutSweep + 180.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle3, isDegrees: true);
                                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutRadius = leadOutRadius;
                                leadPoint.LeadOutAngle = leadOutAngle3;
                            }
                        }
                        else if (secondRejected)
                        {
                            leadPoint.IsLeadOutAsArcSelected = false;
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength2, leadInRadius, leadOutRadius, ref leadPoint);
                        if (!placed)
                        {
                            placed = false;
                            leadRejected = true;
                        }
                        if (validate && placed)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                placed = true;
                            }
                            else
                            {
                                placed = false;
                                leadRejected = true;
                            }
                        }
                        if (placed)
                        {
                            int edgeObjectIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(edgeCurve);
                            if (TryStartContourAtCornerArc(ref contourToReorder, ref edgeCurve, ref leadPoint, edgeObjectIndex, originalObjectCount, curveBisectorAngle))
                            {
                                placed = true;
                            }
                        }
                        break;
                    }
                case CommonEnums.TryLeadAt.MidPoint:
                    {
                        leadPoint.LiloPointOnShape = edgeCurve.CurveParam.ArcCenter;
                        bool cornerRejected = false;
                        bool cornerSecondRejected = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                        {
                            cornerRejected = true;
                        }
                        if (!useAlternativeSettings)
                        {
                            leadInRadius = 3.0 * cuttingOffset;
                            arcLeadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                            leadOutRadius = 3.0 * cuttingOffset;
                            leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                            if (cornerRejected)
                            {
                                BevelCuttingType transitType3 = LeadPoint.GetTransitType(edgeCurve);
                                double extraOffsetDistance3 = GetExtraOffsetDistance(edgeCurve, transitType3);
                                leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance3;
                            }
                            if (cornerSecondRejected)
                            {
                                BevelCuttingType transitType4 = LeadPoint.GetTransitType(edgeCurve);
                                double extraOffsetDistance4 = GetExtraOffsetDistance(edgeCurve, transitType4);
                                leadOutLength2 = cuttingOffset + extraOffsetDistance4;
                            }
                            if (configuration.IsLaserMachine)
                            {
                                ResetValues(ref leadOutRadius, ref leadOutLength, ref leadOutLength2);
                                ResetLeadOut(leadPoint);
                            }
                        }
                        double bisectorAngle = edgeCurve.CurveParam.GetCurveBisectorAngle();
                        if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                        {
                            bisectorAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                        }
                        if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            if (cornerRejected)
                            {
                                leadPoint.IsLeadInAsArcSelected = false;
                                double cornerInAngle = bisectorAngle;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, cornerInAngle, isDegrees: true);
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            }
                            else
                            {
                                double cornerInSweep = arcLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle), leadInRadius, isRounded: false);
                                double leadInAngle2 = bisectorAngle - cornerInSweep + 180.0;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, leadInAngle2, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                                leadPoint.LeadInLength = arcLeadInLength;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInAngle = leadInAngle2;
                            }
                        }
                        else if (cornerRejected)
                        {
                            leadPoint.IsLeadInAsArcSelected = false;
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            if (cornerSecondRejected)
                            {
                                leadPoint.IsLeadOutAsArcSelected = false;
                                double cornerOutAngle = bisectorAngle - 45.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, cornerOutAngle, isDegrees: true);
                                leadPoint.LeadOutLength = leadOutLength2;
                                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            }
                            else
                            {
                                double cornerOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle), leadOutRadius, isRounded: false);
                                double leadOutAngle2 = bisectorAngle + cornerOutSweep + 180.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, leadOutAngle2, isDegrees: true);
                                leadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutRadius = leadOutRadius;
                                leadPoint.LeadOutAngle = leadOutAngle2;
                            }
                        }
                        else if (cornerSecondRejected)
                        {
                            leadPoint.IsLeadOutAsArcSelected = false;
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength2, leadInRadius, leadOutRadius, ref leadPoint);
                        if (!placed)
                        {
                            placed = false;
                            leadRejected = true;
                        }
                        if (validate && placed)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                placed = true;
                            }
                            else
                            {
                                placed = false;
                                leadRejected = true;
                            }
                        }
                        if (placed)
                        {
                            int cornerObjectIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(edgeCurve);
                            if (TryStartContourAtCornerArc(ref contourToReorder, ref edgeCurve, ref leadPoint, cornerObjectIndex, originalObjectCount, bisectorAngle))
                            {
                                placed = true;
                            }
                        }
                        break;
                    }
                case CommonEnums.TryLeadAt.StartPoint:
                case CommonEnums.TryLeadAt.EndPoint:
                case CommonEnums.TryLeadAt.IntersectionPoint:
                default:
                    {
                        if (!(meetPoint != UnitPoint.Empty))
                        {
                            break;
                        }
                        leadPoint.LiloPointOnShape = meetPoint;
                        bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                        bool curveRejected = false;
                        bool curveSecondRejected = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                        {
                            curveRejected = true;
                        }
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                        {
                            curveSecondRejected = true;
                        }
                        if (!useAlternativeSettings && lengthsModified)
                        {
                            leadInRadius = 3.0 * cuttingOffset;
                            arcLeadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                            leadOutRadius = 3.0 * cuttingOffset;
                            leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                            if (curveRejected)
                            {
                                BevelCuttingType transitType = LeadPoint.GetTransitType(edgeCurve);
                                double extraOffsetDistance = GetExtraOffsetDistance(edgeCurve, transitType);
                                leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance;
                            }
                            if (curveSecondRejected)
                            {
                                BevelCuttingType transitType2 = LeadPoint.GetTransitType(precedingCurve);
                                double extraOffsetDistance2 = GetExtraOffsetDistance(precedingCurve, transitType2);
                                leadOutLength2 = cuttingOffset + extraOffsetDistance2;
                            }
                        }
                        else
                        {
                            if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                            {
                                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                                arcLeadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                            }
                            else if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Line)
                            {
                                leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                            }
                            if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                            {
                                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                                leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                            }
                            else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                            {
                                leadOutLength2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                            }
                        }
                        if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double radialInAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                            {
                                radialInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                            }
                            if (curveRejected)
                            {
                                leadPoint.IsLeadInAsArcSelected = false;
                                double leadInDirection = radialInAngle;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            }
                            else
                            {
                                double curveInSweep = arcLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialInAngle), leadInRadius, isRounded: false);
                                double leadInAngle = radialInAngle - curveInSweep + 180.0;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = unitPoint;
                                leadPoint.LeadInLength = arcLeadInLength;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInAngle = leadInAngle;
                            }
                        }
                        else if (curveRejected)
                        {
                            leadPoint.IsLeadInAsArcSelected = false;
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                        {
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double radialOutAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                            {
                                radialOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                            }
                            if (curveSecondRejected)
                            {
                                leadPoint.IsLeadOutAsArcSelected = false;
                                double leadOutDirection = radialOutAngle - 45.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, leadOutDirection, isDegrees: true);
                                leadPoint.LeadOutLength = leadOutLength2;
                                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            }
                            else
                            {
                                double curveOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                UnitPoint thirdLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialOutAngle), leadOutRadius, isRounded: false);
                                double leadOutAngle = radialOutAngle + curveOutSweep + 180.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(thirdLeadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                                leadPoint.LeadOutArcCenterPoint = thirdLeadOutArcCenterPoint;
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutRadius = leadOutRadius;
                                leadPoint.LeadOutAngle = leadOutAngle;
                            }
                        }
                        else if (curveSecondRejected)
                        {
                            leadPoint.IsLeadOutAsArcSelected = false;
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength2, leadInRadius, leadOutRadius, ref leadPoint);
                        if (!placed)
                        {
                            placed = false;
                            leadRejected = true;
                        }
                        if (validate && placed)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                placed = true;
                                break;
                            }
                            placed = false;
                            leadRejected = true;
                        }
                        break;
                    }
            }
            return placed;
        }

        private static bool TryUpdateOuterCurveLead(CurveTool curve, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings, CommonEnums.LeadLocationStrategy leadLocationStrategy)
        {
            double leadInLength2 = 0.0;
            double secondLeadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadInLength = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            double oldLeadOutRadius = 0.0;
            double leadOutAngle2 = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength2 = configuration.AlternativeLeadSettings.OuterLeadInLength;
                secondLeadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            List<IDrawObject> drawingObjects = contour.CloseShapeParam.DrawingObjects;
            if (leadPoint.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint, drawingObjects, ref leadInRadius, ref leadInLength, ref leadInLength2, ref oldLeadOutRadius, ref leadOutRadius, ref leadOutLength, ref secondLeadOutLength, ref leadOutAngle2);
            }
            UnitPoint unitPoint = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy, curve);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            if (leadPoint.LiloPointOnShape.IsEmpty || leadPoint.LiloPointOnShape.IsNull || leadPoint.LiloPointOnShape.IsNaN || leadPoint.LiloPointOnShape.IsZero)
            {
                leadPoint.LiloPointOnShape = unitPoint;
            }
            bool rejected = false;
            bool secondRejected = false;
            if (LeadPoint.IsSideAndBevelTransitionApplicable(curve))
            {
                rejected = true;
            }
            if (!useAlternativeSettings && !leadPoint.IsModified)
            {
                leadInRadius = 3.0 * num;
                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                leadOutRadius = 3.0 * num;
                leadOutLength = (1.5 * num) + MExtraOffsetDistance;
                if (rejected)
                {
                    BevelCuttingType transitType = LeadPoint.GetTransitType(curve);
                    double extraOffsetDistance = GetExtraOffsetDistance(curve, transitType);
                    leadInLength2 = (2.0 * num) + extraOffsetDistance;
                }
                if (secondRejected)
                {
                    BevelCuttingType transitType2 = LeadPoint.GetTransitType(curve);
                    double extraOffsetDistance2 = GetExtraOffsetDistance(curve, transitType2);
                    secondLeadOutLength = num + extraOffsetDistance2;
                }
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutRadius, ref leadOutLength, ref secondLeadOutLength);
                    ResetLeadOut(leadPoint);
                }
            }
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
            if (!ArcHelper.IsCurveCenterPointInsideShape(contour, curve))
            {
                lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
            }
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                if (rejected)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double leadInDirection = lineAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength2, leadInDirection, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength2;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                }
                else
                {
                    double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, isRounded: false);
                    double leadInAngle = lineAngle - leadInSweep + 180.0;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        leadInAngle = lineAngle + leadInSweep + 180.0;
                    }
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInAngle = leadInAngle;
                }
            }
            else if (rejected)
            {
                leadPoint.IsLeadInAsArcSelected = false;
                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            else
            {
                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
            {
                if (secondRejected)
                {
                    leadPoint.IsLeadOutAsArcSelected = false;
                    double leadOutDirection = lineAngle - 45.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, secondLeadOutLength, leadOutDirection, isDegrees: true);
                    leadPoint.LeadOutLength = secondLeadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                else
                {
                    double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, isRounded: false);
                    double leadOutAngle = lineAngle + leadOutSweep + 180.0;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        leadOutAngle = lineAngle - leadOutSweep + 180.0;
                    }
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutRadius = leadOutRadius;
                    leadPoint.LeadOutAngle = leadOutAngle;
                }
            }
            else if (secondRejected)
            {
                leadPoint.IsLeadOutAsArcSelected = false;
                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            else
            {
                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength2, secondLeadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
            if (!placed)
            {
                placed = false;
                leadRejected = true;
            }
            if (validate && placed)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                {
                    placed = true;
                }
                else
                {
                    placed = false;
                    leadRejected = true;
                }
            }
            return placed;
        }

        private static bool TryPlaceOuterCircleLead(CircleTool circle, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings, CommonEnums.LeadLocationStrategy leadLocationStrategy)
        {
            double leadInLength = 0.0;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double arcLeadInLength;
            double leadOutRadius = 0.0;
            double arcLeadOutLength = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                arcLeadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (!useAlternativeSettings && lengthsModified)
            {
                leadInRadius = 2.0 * cuttingOffset;
                arcLeadInLength = (leadInRadius * 2.0 * 3.14 / 2.0) + MExtraOffsetDistance;
                leadOutRadius = 2.0 * cuttingOffset;
                arcLeadOutLength = (leadOutRadius * 2.0 * 3.14 / 4.0) + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius, ref arcLeadOutLength);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                arcLeadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                arcLeadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }
            int probeAngle = -45;
            int angleStep = 45;
            int maxAttempts = 8;
            switch (leadLocationStrategy)
            {
                case CommonEnums.LeadLocationStrategy.BottomRight:
                case CommonEnums.LeadLocationStrategy.RightBottom:
                    probeAngle = -45;
                    break;
                case CommonEnums.LeadLocationStrategy.BottomLeft:
                case CommonEnums.LeadLocationStrategy.LeftBottom:
                    probeAngle = 225;
                    break;
                case CommonEnums.LeadLocationStrategy.TopLeft:
                case CommonEnums.LeadLocationStrategy.LeftTop:
                    probeAngle = 135;
                    break;
                case CommonEnums.LeadLocationStrategy.TopRight:
                case CommonEnums.LeadLocationStrategy.RightTop:
                    probeAngle = 45;
                    break;
                default:
                    break;
            }
            int attemptCount = 0;
            while (true)
            {
                if (attemptCount < maxAttempts)
                {
                    if (probeAngle == -45)
                    {
                        probeAngle = 315;
                    }
                    leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, probeAngle, isDegrees: true);
                    if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
                    {
                        double leadInDirection = arcLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        leadInDirection = probeAngle + 180 - leadInDirection;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(probeAngle), leadInRadius, isRounded: false);
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = arcLeadInLength;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInDirection;
                    }
                    else
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    if (arcLeadOutLength != 0.0 && leadOutRadius != 0.0)
                    {
                        double leadOutDirection = arcLeadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        leadOutDirection = probeAngle - 180 + leadOutDirection;
                        UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(probeAngle), leadOutRadius, isRounded: false);
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutDirection, isDegrees: true);
                        leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                        leadPoint.LeadOutLength = arcLeadOutLength;
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutAngle = leadOutDirection;
                    }
                    else
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    flag = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                    if (!flag)
                    {
                        flag = false;
                        leadRejected = true;
                    }
                    if (validate && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            leadRejected = true;
                        }
                    }
                    if (flag)
                    {
                        break;
                    }
                    if (probeAngle == 315)
                    {
                        probeAngle = -45;
                    }
                    probeAngle += angleStep;
                    attemptCount++;
                    continue;
                }
                return flag;
            }
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            double endAngle = (probeAngle + 180.0) % 360.0;
            CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, probeAngle, endAngle)
            {
                Direction = CommonEnums.EArc3PDirection.kCW
            };
            CurveParameter shapeParam = curveParameter;
            contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
            CurveParameter otherCurveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, endAngle, probeAngle)
            {
                Direction = CommonEnums.EArc3PDirection.kCW
            };
            CurveParameter shapeParam2 = otherCurveParameter;
            contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        private static bool TryUpdateOuterCircleLead(CircleTool circle, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength = 0.0;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double arcLeadInLength;
            double leadOutRadius = 0.0;
            double arcLeadOutLength = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                arcLeadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (!useAlternativeSettings && lengthsModified)
            {
                leadInRadius = 2.0 * cuttingOffset;
                arcLeadInLength = (leadInRadius * 2.0 * 3.14 / 2.0) + MExtraOffsetDistance;
                leadOutRadius = 2.0 * cuttingOffset;
                arcLeadOutLength = (leadOutRadius * 2.0 * 3.14 / 4.0) + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius, ref arcLeadOutLength);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                arcLeadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                arcLeadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }
            double lineAngle;
            lineAngle = LineHelper.LineAngle(circle.CircleParam.CenterPoint, leadPoint.LiloPointOnShape);
            if (leadPoint.LiloPointOnShape.IsEmpty || leadPoint.LiloPointOnShape.IsNull || leadPoint.LiloPointOnShape.IsNaN || leadPoint.LiloPointOnShape.IsZero)
            {
                leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, lineAngle, isDegrees: true);
            }
            if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
            {
                double leadInDirection = arcLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                leadInDirection = (leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CCW) ? (lineAngle + 180.0 - leadInDirection) : (lineAngle - 180.0 + leadInDirection);
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, isRounded: false);
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, isDegrees: true);
                leadPoint.LeadInArcCenterPoint = unitPoint;
                leadPoint.LeadInLength = arcLeadInLength;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInDirection;
            }
            else
            {
                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            if (arcLeadOutLength != 0.0 && leadOutRadius != 0.0)
            {
                double leadOutDirection = arcLeadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                leadOutDirection = (leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? (lineAngle + 180.0 - leadOutDirection) : (lineAngle - 180.0 + leadOutDirection);
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, isRounded: false);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                leadPoint.LeadOutLength = arcLeadOutLength;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutAngle = leadOutDirection;
            }
            else
            {
                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
            if (!placed)
            {
                placed = false;
                leadRejected = true;
            }
            if (validate && placed)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                {
                    placed = true;
                }
                else
                {
                    placed = false;
                    leadRejected = true;
                }
            }
            if (placed)
            {
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            return placed;
        }

        private static bool TryPlaceOuterEllipseLead(EllipseTool ellipse, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength = 0.0;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double arcLeadInLength;
            double leadOutRadius = 0.0;
            double arcLeadOutLength = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                arcLeadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (!useAlternativeSettings && lengthsModified)
            {
                leadInRadius = 3.0 * cuttingOffset;
                arcLeadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                leadOutRadius = 3.0 * cuttingOffset;
                arcLeadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius, ref arcLeadOutLength);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                arcLeadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                arcLeadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }

            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipse);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double length = (ellipse.EllipseParam.XRadius > ellipse.EllipseParam.YRadius) ? ellipse.EllipseParam.XRadius : ellipse.EllipseParam.YRadius;
            length += CommonConstants.MMScan;
            int probeAngle = -45;
            LineTool? ellipsePolyLineAtAngle;
            while (true)
            {
                if (probeAngle < 360)
                {
                    if (probeAngle == -45)
                    {
                        probeAngle = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipse.EllipseParam.CenterPoint, probeAngle);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int polyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
                        if (polyLineIndex != -1)
                        {
                            polyLineIndex = (polyLineIndex == 0) ? (list.Count - 1) : (polyLineIndex - 1);
                            drawObject = list[polyLineIndex];
                        }
                        leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint firstUnitPoint = drawObject.ShapeParam.Points[0];
                        UnitPoint secondUnitPoint = drawObject.ShapeParam.Points[1];
                        double tangentAngle = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                        if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double leadInSweep = arcLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(tangentAngle + 90.0), leadInRadius, isRounded: false);
                            double leadInBaseAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            double leadInAngle = leadInBaseAngle - leadInSweep;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                            leadPoint.LeadInArcCenterPoint = unitPoint;
                            leadPoint.LeadInLength = arcLeadInLength;
                            leadPoint.LeadInRadius = leadInRadius;
                            leadPoint.LeadInAngle = leadInAngle;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutRadius != 0.0 && arcLeadOutLength != 0.0)
                        {
                            double leadOutSweep = arcLeadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(tangentAngle + 90.0), leadOutRadius, isRounded: false);
                            double leadOutBaseAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                            double leadOutAngle = leadOutBaseAngle + leadOutSweep;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                            leadPoint.LeadOutLength = arcLeadOutLength;
                            leadPoint.LeadOutRadius = leadOutRadius;
                            leadPoint.LeadOutAngle = leadOutAngle;
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        flag = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                        if (!flag)
                        {
                            flag = false;
                            leadRejected = true;
                        }
                        if (validate && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                leadRejected = true;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                        if (probeAngle == 315)
                        {
                            probeAngle = -45;
                        }
                    }
                    probeAngle += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> drawObjects = [];
            int lastPolyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
            drawObjects.Add(ellipsePolyLineAtAngle);
            if (lastPolyLineIndex != list.Count - 1)
            {
                drawObjects.AddRange(list.Skip(lastPolyLineIndex + 1));
            }
            if (lastPolyLineIndex > 0)
            {
                drawObjects.AddRange(list.Take(lastPolyLineIndex));
            }
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        public static bool GetInnerCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, Func<bool>? func27, bool isAllowedToValidate, bool canUseAlternativeLeadSettings, bool hasSideAndBevelTransition = false)
        {
            bool leadRejected = false;
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(configuration);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref drawObjects);
            if ((drawObjects.Count != 1 || drawObjects[0].ObjectType != CommonEnums.EShape.Circle) && ShapeHelper.GetShapeDirection(drawObjects, [CommonEnums.EOperationMode.Loop]) == CommonEnums.EArc3PDirection.kCW)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            CloseShapeTool closeShape = (CloseShapeTool)closeShapeTool.Clone();
            closeShape.Id = id;
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(drawObjects);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            CommonEnums.EShape eShape = ShapeHelper.DetectShapeType(drawObjects);
            CommonEnums.DrawingObjectCollectionType drawingObjectCollectionType = ShapeHelper.GetCollectionType(drawObjects, ignoreGenerated: true);
            UnitPoint shapeReferencePoint = ShapeHelper.GetShapeReferencePoint(eShape, drawObjects);
            List<IDrawObject> otherDrawObjects = [];
            otherDrawObjects = drawingObjectCollectionType switch
            {
                CommonEnums.DrawingObjectCollectionType.OnlyLines => CuttingOrderHelper.ArrangeLineObjectsAccordingToWiderAngle(useShapeLines: false, drawObjects),
                CommonEnums.DrawingObjectCollectionType.OnlyArcs or CommonEnums.DrawingObjectCollectionType.LinesAndArcs => ShapeHelper.HasConvexArc(closeShapeTool, drawObjects)
                                        ? CuttingOrderHelper.ArrangeDrawingObjectsAccordingToConvexArcOrCurve(closeShapeTool, drawObjects)
                                        : drawingObjectCollectionType == CommonEnums.DrawingObjectCollectionType.LinesAndArcs
                                            ? CuttingOrderHelper.ArrangeDrawingObjectsAccordingToLongestLine(drawObjects)
                                            : CuttingOrderHelper.GetBottomRightObjects(closeShapeTool, drawObjects),
                CommonEnums.DrawingObjectCollectionType.None => CuttingOrderHelper.GetBottomRightObjects(closeShapeTool, drawObjects),
                _ => CuttingOrderHelper.GetBottomRightObjects(closeShapeTool, drawObjects),
            };
            otherDrawObjects = [.. otherDrawObjects.Where(drawObject => drawObject.OperationMode.Mode != CommonEnums.EOperationMode.Marking)];
            if (otherDrawObjects.IsNullOrEmpty())
            {
                otherDrawObjects = drawObjects;
            }
            int count = otherDrawObjects.Count;
            int index3 = 0;
            while (true)
            {
                if (index3 < count)
                {
                    int index = closeShape.CloseShapeParam.DrawingObjects.FindIndex(drawObject2 => drawObject2.Id == otherDrawObjects[index3].Id);
                    bool flag = false;
                    switch (drawingObjectCollectionType)
                    {
                        case CommonEnums.DrawingObjectCollectionType.OnlyLines:
                            flag = TryPlaceBevelInnerLineShapeLead(bevelCuttingType0, eShape, shapeReferencePoint, UnitPoint.Empty, drawObjects, index, closeShapeTool, closeShape, nestedShapes, configuration, ref leadPoint, ref leadRejected, ref isAllowedToValidate);
                            break;
                        case CommonEnums.DrawingObjectCollectionType.None:
                        case CommonEnums.DrawingObjectCollectionType.OnlyArcs:
                        case CommonEnums.DrawingObjectCollectionType.LinesAndArcs:
                            flag = TryPlaceBevelInnerArcShapeLead(bevelCuttingType0, drawObjects, index, closeShapeTool, closeShape, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings);
                            break;
                        default:
                            break;
                    }
                    if (hasSideAndBevelTransition && flag)
                    {
                        List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: false, isPreview: false);
                        if (list is not null && flag)
                        {
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(list);
                            flag = TryApplyLeadBevels(leadPoint);
                        }
                        else
                        {
                            flag = false;
                        }
                        if (!flag)
                        {
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(drawObjects);
                            closeShape.CloseShapeParam.DrawingObjects.Clear();
                            closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                        }
                    }
                    if (flag)
                    {
                        break;
                    }
                    if (leadRejected && index3 == count - 1 && func27 != null)
                    {
                        _ = func27();
                        if (LeadPartCheckState.AllowPiercingOverlap)
                        {
                            index3 = -1;
                            isAllowedToValidate = false;
                        }
                    }
                    index3++;
                    continue;
                }
                throw new LeadPointFailedException();
            }
            return true;
        }

        public static bool GetInnerCloseShapeLeadPointForObjects(UpdateLeadPointInput updateLeadPointInput0, LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, bool isAllowedToValidate, bool isInner)
        {
            bool leadRejected = false;
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(configuration);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref drawObjects);
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(drawObjects, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, 3.0);
            if (tuple == null)
            {
                return false;
            }
            int item = tuple.Item1;
            if (!updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.First().Id.Equals(tuple.Item2.Id, StringComparison.Ordinal))
            {
                _ = drawObjects.FirstOrDefault(drawObject => drawObject.Id.Equals(updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.First().Id, StringComparison.Ordinal));
            }
            CommonEnums.EShape eShape = ShapeHelper.DetectShapeType(drawObjects);
            CommonEnums.DrawingObjectCollectionType drawingObjectCollectionType = ShapeHelper.GetCollectionType(drawObjects, ignoreGenerated: true);
            UnitPoint shapeReferencePoint = ShapeHelper.GetShapeReferencePoint(eShape, drawObjects);
            CloseShapeTool closeShape = (CloseShapeTool)closeShapeTool.Clone();
            closeShape.Id = id;
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(drawObjects);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            bool placed = false;
            if (drawingObjectCollectionType == CommonEnums.DrawingObjectCollectionType.OnlyLines)
            {
                List<IDrawObject> list = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.CloneWithSameId();
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
                {
                    closeShape.CloseShapeParam.DrawingObjects.Clear();
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(list);
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(list);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                }
                placed = TryUpdateBevelInnerLineShapeLead(updateLeadPointInput0.BevelType, eShape, shapeReferencePoint, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection) ? list : drawObjects, (leadPoint.LeadCuttingDirection.ManualCuttingDirection == leadPoint.CuttingDirection) ? item : 0, closeShapeTool, closeShape, nestedShapes, configuration, updateLeadPointInput0.RequireOldLeadPoint(), ref leadPoint, ref leadRejected, ref isAllowedToValidate);
            }
            else
            {
                placed = TryUpdateBevelInnerArcShapeLead(updateLeadPointInput0.RequireOldLeadPoint(), updateLeadPointInput0.BevelType, drawObjects, item, closeShapeTool, closeShape, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, isInner);
            }
            if (!placed)
            {
                CloseShapeTool targetCloseShape = updateLeadPointInput0.TargetShape as CloseShapeTool
                    ?? throw new InvalidOperationException();
                placed = MoveLeadInLeadOutPointsWithOriginalShapesV2(leadPoint, targetCloseShape, closeShape, ref leadPoint.LiloPointOnShape, useFirst: true, 3.0, null, updateLeadPointInput0);
            }
            MOldLeadPoint = null;
            return placed;
        }

        public static bool GetInnerCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, LeadPoint leadPoint, LeadPoint? mOldLeadPoint, IReadOnlyList<CAMShapeTool> nestedShapes, int index, UnitPoint meetPoint, Configuration configuration, Func<bool>? func27, bool isAllowedToValidate)
        {
            MOldLeadPoint = mOldLeadPoint;
            ArgumentNullException.ThrowIfNull(leadPoint);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref drawObjects);
            if (ShapeHelper.GetDirection(drawObjects, [CommonEnums.EOperationMode.Loop]) == CommonEnums.EArc3PDirection.kCW)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            CloseShapeTool closeShape = (CloseShapeTool)closeShapeTool.Clone();
            closeShape.Id = id;
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(drawObjects);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            bool leadRejected = false;
            CommonEnums.EShape eShape = ShapeHelper.DetectShapeType(drawObjects);
            UnitPoint shapeReferencePoint = ShapeHelper.GetShapeReferencePoint(eShape, drawObjects);
            List<IDrawObject> list = drawObjects;
            int count = list.Count;
            int num = 0;
            while (true)
            {
                if (num < count)
                {
                    if (TryPlaceBevelInnerLineShapeLead(bevelCuttingType0, eShape, shapeReferencePoint, meetPoint, drawObjects, index, closeShapeTool, closeShape, nestedShapes, configuration, ref leadPoint, ref leadRejected, ref isAllowedToValidate))
                    {
                        break;
                    }
                    if (leadRejected && num == count - 1 && func27 != null)
                    {
                        _ = func27();
                        if (LeadPartCheckState.AllowPiercingOverlap)
                        {
                            num = -1;
                            isAllowedToValidate = false;
                        }
                    }
                    num++;
                    continue;
                }
                throw new LeadPointFailedException();
            }
            return true;
        }

        public static bool IsValidConfigurationForInnnerLeadOutZero(int machineId, int materialId, int materialTypeId, int materialThicknessId)
        {
            Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
            string text = machineMastersMachineNames[machineId];
            string materialName;
            if ((materialName = text.ToUpper(System.Globalization.CultureInfo.CurrentCulture)) != null && materialName == "PLASMA")
            {
                Dictionary<int, string> materialMasterByMachineId = MaterialMasterDataProvider.Instance.GetMaterialMasterByMachineId(machineId);
                if (materialMasterByMachineId.TryGetValue(materialId, out string? value) && (value.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("MILDSTEEL", StringComparison.Ordinal) || value.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("STAINLESSSTEEL", StringComparison.Ordinal) || value.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("ALUMINUM", StringComparison.Ordinal)))
                {
                    Dictionary<int, string> materialTypeNames = MaterialTypeDataProvider.Instance.GetMaterialTypeNames(materialId);
                    if (materialTypeNames.TryGetValue(materialTypeId, out string? typeName) && (typeName.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("30A", StringComparison.Ordinal) || typeName.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("40A", StringComparison.Ordinal) || typeName.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("80A", StringComparison.Ordinal) || typeName.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("45A N2N2", StringComparison.Ordinal) || typeName.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("45A F5N2", StringComparison.Ordinal) || typeName.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("80A AIR AIR", StringComparison.Ordinal) || typeName.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("80A F5N2", StringComparison.Ordinal)))
                    {
                        MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider = MaterialLeadSettingsDataProvider.Instance;
                        MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingRow = materialLeadSettingsDataProvider.GetMaterialLeadSettingRow(materialThicknessId);
                        return materialLeadSettingRow != null;
                    }
                }
            }
            return false;
        }

        private static bool TryPlaceBevelInnerArcShapeLead(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int index, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration2, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool canUseAlternativeLeadSettings)
        {
            IDrawObject drawObject = drawObjects[index];
            _ = LeadHelper.MaterialThickness;
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType);
            double leadInRadius = leadPoint.LeadInRadius;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadInLength = leadPoint.LeadInLength;
            double leadOutLength = leadPoint.LeadOutLength;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration2, isOuterLead: false);
            if (!canUseAlternativeLeadSettings)
            {
                leadInRadius = 3.0 * cuttingOffset;
                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                leadPoint.IsLeadOutAsArcSelected = false;
                leadOutLength = CommonConstants.MMScan;
                leadOutRadius = CommonConstants.MMScan;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadOutLength = leadOutLength;
                if (configuration2.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius);
                    ResetLeadOut(leadPoint);
                }
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (IsValidConfigurationForInnnerLeadOutZero(configuration.MachineId, configuration.MaterialId, configuration.MaterialTypeId, configuration.MaterialThicknessId))
            {
                leadOutLength = 0.0;
                leadOutRadius = 0.0;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutLength = leadOutLength;
            }
            switch (drawObject)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                        double leadInBaseAngle = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint.LiloPointOnShape);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double leadInPointAngle = leadInBaseAngle - leadInSweep;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInPointAngle, isDegrees: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double leadOutPointAngle = shapeAngle + leadOutSweep;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutPointAngle, isDegrees: true);
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        bool isValid;
                        isValid = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                        if (!isValid)
                        {
                            isValid = false;
                            leadRejected = true;
                        }
                        if (validate && isValid)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                isValid = true;
                            }
                            else
                            {
                                isValid = false;
                                leadRejected = true;
                            }
                        }
                        if (isValid || index == drawObjects.Count - 1)
                        {
                            if (isValid)
                            {
                                contourToReorder.CloseShapeParam.DrawingObjects.RemoveAt(index);
                                LineParameter otherLineParameter = new(leadPoint.LiloPointOnShape, lineParameter.EndPoint)
                                {
                                    Bevel = lineParameter.Bevel
                                };
                                LineParameter shapeParam3 = otherLineParameter;
                                LineParameter thirdLineParameter = new(lineParameter.StartPoint, leadPoint.LiloPointOnShape)
                                {
                                    Bevel = lineParameter.Bevel
                                };
                                LineParameter shapeParam4 = thirdLineParameter;
                                contourToReorder.CloseShapeParam.DrawingObjects.Insert(index, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam3));
                                contourToReorder.CloseShapeParam.DrawingObjects.Insert(index, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam4));
                                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(index + 1)];
                                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(index + 1));
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(list);
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration2);
                            }
                            return isValid;
                        }
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        double bisectorAngle = curveTool.CurveParam.GetCurveBisectorAngle();
                        UnitPoint arcCenter = curveTool.CurveParam.ArcCenter;
                        leadPoint.LiloPointOnShape = arcCenter;
                        bool rejected = false;
                        if (!contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            bisectorAngle += 180.0;
                            rejected = true;
                        }
                        if (!canUseAlternativeLeadSettings)
                        {
                            double radius2 = curveTool.CurveParam.Radius;
                            double diameter = radius2 * 2.0;
                            if (configuration2.IsLaserMachine)
                            {
                                if (diameter <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint.LeadInRadius = leadInRadius;
                                    leadPoint.LeadInLength = leadInLength;
                                }
                            }
                            else if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = diameter / 4.0;
                                leadInLength = 0.79 * diameter;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInLength = leadInLength;
                            }
                        }
                        bool needsFallback = true;
                        while (true)
                        {
                            if (leadInLength == 0.0 || leadInRadius == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double bisectorInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle + 180.0), leadInRadius, isRounded: false);
                                double bisectorInAngle = bisectorAngle - bisectorInSweep;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, bisectorInAngle, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                            }
                            if (contourToReorder.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) || !needsFallback)
                            {
                                break;
                            }
                            bisectorAngle += 180.0;
                            needsFallback = false;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double bisectorOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double bisectorOutAngle = bisectorAngle + 90.0 + bisectorOutSweep;
                            if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                            {
                                bisectorOutAngle += 180.0;
                            }
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, bisectorOutAngle, isDegrees: true);
                            if (!contour.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead))
                            {
                                bisectorOutAngle += 180.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, bisectorOutAngle, isDegrees: true);
                            }
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        bool isBisectorValid;
                        isBisectorValid = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                        if (!isBisectorValid)
                        {
                            isBisectorValid = false;
                            leadRejected = true;
                        }
                        if (validate && isBisectorValid)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                            {
                                isBisectorValid = true;
                            }
                            else
                            {
                                isBisectorValid = false;
                                leadRejected = true;
                            }
                        }
                        if (!isBisectorValid && index != drawObjects.Count - 1)
                        {
                            break;
                        }
                        if (rejected)
                        {
                        }
                        if (isBisectorValid)
                        {
                            bisectorAngle = curveTool.CurveParam.GetCurveBisectorAngle();
                            contourToReorder.CloseShapeParam.DrawingObjects.RemoveAt(index);
                            CurveParameter otherCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, bisectorAngle, curveTool.CurveParam.EndAngle)
                            {
                                Direction = curveTool.CurveParam.Direction,
                                IsGenerated = curveTool.CurveParam.IsGenerated,
                                IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                IsLastCut = curveTool.CurveParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter otherShapeParam = otherCurveParameter;
                            double cAxisStartAngle = 0.0;
                            if (otherShapeParam.Bevel != null)
                            {
                                cAxisStartAngle = otherShapeParam.Bevel.CAxisEndAngle - otherShapeParam.SweepAngle;
                                otherShapeParam.Bevel.CAxisStartAngle = cAxisStartAngle;
                            }
                            contourToReorder.CloseShapeParam.DrawingObjects.Insert(index, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam));
                            CurveParameter thirdCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, bisectorAngle)
                            {
                                Direction = curveTool.CurveParam.Direction,
                                IsGenerated = curveTool.CurveParam.IsGenerated,
                                IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                IsLastCut = curveTool.CurveParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter thirdShapeParam = thirdCurveParameter;
                            if (thirdShapeParam.Bevel != null)
                            {
                                thirdShapeParam.Bevel.CAxisEndAngle = cAxisStartAngle;
                            }
                            contourToReorder.CloseShapeParam.DrawingObjects.Insert(index, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdShapeParam));
                            List<IDrawObject> otherDrawObjects = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(index + 1)];
                            otherDrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(index + 1));
                            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                            UpdatePiercingHole(leadPoint, configuration2);
                        }
                        return isBisectorValid;
                    }
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    {
                        EllipseTool ellipseTool = ellipse;
                        List<IDrawObject> thirdDrawObjects = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                        thirdDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(thirdDrawObjects, CommonEnums.EArc3PDirection.kCCW);
                        double length = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                        length += CommonConstants.MMScan;
                        for (int i = -45; i < 360; i += 45)
                        {
                            if (i == -45)
                            {
                                i = 315;
                            }
                            LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(thirdDrawObjects, length, ellipseTool.EllipseParam.CenterPoint, i);
                            if (ellipsePolyLineAtAngle == null)
                            {
                                continue;
                            }
                            IDrawObject drawObject2 = ellipsePolyLineAtAngle;
                            int polyLineIndex = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                            if (polyLineIndex != -1)
                            {
                                polyLineIndex = (polyLineIndex == 0) ? (thirdDrawObjects.Count - 1) : (polyLineIndex - 1);
                                drawObject2 = thirdDrawObjects[polyLineIndex];
                            }
                            leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject2);
                            double polyInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadInRadius, isRounded: false);
                            double polyInBaseAngle = LineHelper.LineAngle(thirdLeadInArcCenterPoint, leadPoint.LiloPointOnShape);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double leadInAngle = polyInBaseAngle - polyInSweep;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, leadInAngle, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = thirdLeadInArcCenterPoint;
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInAngle = leadInAngle;
                            }
                            else
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double polyOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double leadOutAngle = i + 90 + polyOutSweep;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutAngle, isDegrees: true);
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutRadius = leadOutRadius;
                                leadPoint.LeadOutAngle = leadOutAngle;
                            }
                            else
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            bool isPolyValid;
                            isPolyValid = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                            if (!isPolyValid)
                            {
                                isPolyValid = false;
                                leadRejected = true;
                            }
                            if (validate && isPolyValid)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                                {
                                    isPolyValid = true;
                                }
                                else
                                {
                                    isPolyValid = false;
                                    leadRejected = true;
                                }
                            }
                            if (isPolyValid)
                            {
                                List<IDrawObject> fourthDrawObjects = [];
                                int lastPolyLineIndex = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                fourthDrawObjects.Add(ellipsePolyLineAtAngle);
                                if (lastPolyLineIndex != thirdDrawObjects.Count - 1)
                                {
                                    fourthDrawObjects.AddRange(thirdDrawObjects.Skip(lastPolyLineIndex + 1));
                                }
                                if (lastPolyLineIndex > 0)
                                {
                                    fourthDrawObjects.AddRange(thirdDrawObjects.Take(lastPolyLineIndex));
                                }
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(fourthDrawObjects);
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration2);
                                if (i == 315)
                                {
                                }
                                return isPolyValid;
                            }
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        if (!canUseAlternativeLeadSettings)
                        {
                            double radius = circleParameter.Radius;
                            double circleDiameter = radius * 2.0;
                            if (configuration2.IsLaserMachine)
                            {
                                if (circleDiameter <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint.LeadInRadius = leadInRadius;
                                    leadPoint.LeadInLength = leadInLength;
                                }
                            }
                            else if (circleDiameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = circleDiameter / 4.0;
                                leadInLength = 0.79 * circleDiameter;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInLength = leadInLength;
                            }
                        }
                        int probeAngle = 315;
                        int angleStep = 45;
                        int maxAttempts = 8;
                        int attemptCount = 0;
                        while (attemptCount < maxAttempts)
                        {
                            leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, probeAngle, isDegrees: true);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double circleInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(probeAngle + 180), leadInRadius, isRounded: false);
                                double leadInDirection = probeAngle - circleInSweep;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = unitPoint;
                            }
                            else
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double circleOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double leadOutDirection = probeAngle + 90 + circleOutSweep;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                            }
                            else
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            bool flag;
                            flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                            if (!flag)
                            {
                                flag = false;
                                leadRejected = true;
                            }
                            if (validate && flag)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                                {
                                    flag = true;
                                }
                                else
                                {
                                    flag = false;
                                    leadRejected = true;
                                }
                            }
                            if (!flag)
                            {
                                probeAngle += angleStep;
                                attemptCount++;
                                continue;
                            }
                            if (flag)
                            {
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                double endAngle = (probeAngle + 180.0) % 360.0;
                                CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, probeAngle, endAngle)
                                {
                                    Direction = CommonEnums.EArc3PDirection.kCCW,
                                    IsGenerated = circleParameter.IsGenerated,
                                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                    Bevel = circleParameter.Bevel,
                                    IsLastCut = circleParameter.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter shapeParam = curveParameter;
                                contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                CurveParameter fourthCurveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, endAngle, probeAngle)
                                {
                                    Direction = CommonEnums.EArc3PDirection.kCCW,
                                    IsGenerated = circleParameter.IsGenerated,
                                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                    Bevel = circleParameter.Bevel,
                                    IsLastCut = circleParameter.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter shapeParam2 = fourthCurveParameter;
                                contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration2);
                            }
                            return flag;
                        }
                        break;
                    }
            }
            return false;
        }

        private static bool TryUpdateBevelInnerArcShapeLead(LeadPoint firstLeadPoint, BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int index3, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration2, ref LeadPoint secondLeadPoint, ref bool validate, ref bool leadRejected, bool isRestore)
        {
            IDrawObject drawObject = drawObjects[index3];
            _ = LeadHelper.MaterialThickness;
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType);
            double leadInRadius = secondLeadPoint.LeadInRadius;
            double leadOutRadius = secondLeadPoint.LeadOutRadius;
            double leadInLength = secondLeadPoint.LeadInLength;
            double leadOutLength = secondLeadPoint.LeadOutLength;
            double secondLeadInLength = 0.0;
            double secondLeadOutLength = 0.0;
            double leadOutAngle2 = 0.0;
            secondLeadPoint.IsLeadInAsArcSelected = true;
            secondLeadPoint.IsLeadOutAsArcSelected = false;
            double num = LeadFormulas.GetCuttingOffset(configuration2, isOuterLead: false);
            if (!isRestore && !firstLeadPoint.IsModified)
            {
                leadInRadius = 3.0 * num;
                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                secondLeadPoint.IsLeadOutAsArcSelected = false;
                leadOutLength = CommonConstants.MMScan;
                leadOutRadius = CommonConstants.MMScan;
                secondLeadPoint.LeadInRadius = leadInRadius;
                secondLeadPoint.LeadOutRadius = leadOutRadius;
                secondLeadPoint.LeadInLength = leadInLength;
                secondLeadPoint.LeadOutLength = leadOutLength;
                if (configuration2.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius);
                    ResetLeadOut(secondLeadPoint);
                }
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (IsValidConfigurationForInnnerLeadOutZero(configuration.MachineId, configuration.MaterialId, configuration.MaterialTypeId, configuration.MaterialThicknessId))
            {
                leadOutLength = 0.0;
                leadOutRadius = 0.0;
                secondLeadPoint.LeadOutRadius = leadOutRadius;
                secondLeadPoint.LeadOutLength = leadOutLength;
            }
            List<IDrawObject> drawingObjects = contour.CloseShapeParam.DrawingObjects;
            if (firstLeadPoint.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(secondLeadPoint, drawingObjects, ref leadInRadius, ref leadInLength, ref secondLeadInLength, ref secondLeadOutLength, ref leadOutRadius, ref leadOutLength, ref leadOutLength, ref leadOutAngle2);
            }
            CommonEnums.EShape objectType = drawObject.ObjectType;
            if (objectType != CommonEnums.EShape.Circle)
            {
                switch (objectType)
                {
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or
                        CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        {
                            LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                            if (secondLeadPoint.LiloPointOnShape.IsEmpty || secondLeadPoint.LiloPointOnShape.IsNull || secondLeadPoint.LiloPointOnShape.IsNaN)
                            {
                                secondLeadPoint.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
                            }
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject);
                            double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadInRadius, isRounded: false);
                            double leadInBaseAngle = LineHelper.LineAngle(leadInArcCenterPoint, secondLeadPoint.LiloPointOnShape);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double secondLeadInSweepAngle = leadInBaseAngle - leadInSweep;
                                if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                {
                                    secondLeadInSweepAngle = leadInBaseAngle + leadInSweep;
                                }
                                secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, secondLeadInSweepAngle, isDegrees: true);
                                secondLeadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                            }
                            else
                            {
                                secondLeadPoint.LeadInPoint = secondLeadPoint.LiloPointOnShape;
                                secondLeadPoint.LeadInArcCenterPoint = secondLeadPoint.LiloPointOnShape;
                            }
                            double outDirection;
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double outSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                if (secondLeadPoint.IsModified && !configuration2.UseManualLeadInLeadOutSettings)
                                {
                                    LineParameter otherLineParameter = secondLeadPoint.RequireLeadOutObject().ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    if (otherLineParameter.Angle is > 180.0 and < 360.0)
                                    {
                                        if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            double firstDownDifference = Math.Abs(otherLineParameter.Angle - 270.0);
                                            outDirection = otherLineParameter.Angle + (firstDownDifference * 2.0);
                                        }
                                        else
                                        {
                                            double secondDownDifference = Math.Abs(otherLineParameter.Angle - 270.0);
                                            outDirection = otherLineParameter.Angle - (secondDownDifference * 2.0);
                                        }
                                    }
                                    else if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                    {
                                        double firstUpDifference = Math.Abs(otherLineParameter.Angle - 90.0);
                                        outDirection = otherLineParameter.Angle + (firstUpDifference * 2.0);
                                    }
                                    else
                                    {
                                        double secondUpDifference = Math.Abs(otherLineParameter.Angle - 90.0);
                                        outDirection = otherLineParameter.Angle - (secondUpDifference * 2.0);
                                    }
                                }
                                else
                                {
                                    outDirection = shapeAngle2 + outSweep;
                                    if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                    {
                                        outDirection = shapeAngle2 - outSweep + 180.0;
                                    }
                                }
                                secondLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(secondLeadPoint.LiloPointOnShape, leadOutLength, outDirection, isDegrees: true);
                            }
                            else
                            {
                                secondLeadPoint.LeadOutPoint = secondLeadPoint.LiloPointOnShape;
                                secondLeadPoint.LeadOutArcCenterPoint = secondLeadPoint.LiloPointOnShape;
                            }
                            bool isValid;
                            isValid = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref secondLeadPoint, allowIntersection: true);
                            if (!isValid)
                            {
                                isValid = false;
                                leadRejected = true;
                            }
                            if (validate && isValid)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(secondLeadPoint, nestedShapes))
                                {
                                    isValid = true;
                                }
                                else
                                {
                                    isValid = false;
                                    leadRejected = true;
                                }
                            }
                            if (isValid || index3 == drawObjects.Count - 1)
                            {
                                if (isValid)
                                {
                                    contourToReorder.CloseShapeParam.DrawingObjects.RemoveAt(index3);
                                    LineParameter thirdLineParameter = new(secondLeadPoint.LiloPointOnShape, lineParameter.EndPoint)
                                    {
                                        Bevel = lineParameter.Bevel
                                    };
                                    LineParameter shapeParam = thirdLineParameter;
                                    LineParameter fourthLineParameter = new(lineParameter.StartPoint, secondLeadPoint.LiloPointOnShape)
                                    {
                                        Bevel = lineParameter.Bevel
                                    };
                                    LineParameter shapeParam2 = fourthLineParameter;
                                    contourToReorder.CloseShapeParam.DrawingObjects.Insert(index3, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam));
                                    contourToReorder.CloseShapeParam.DrawingObjects.Insert(index3, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam2));
                                    List<IDrawObject> otherDrawObjects = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(index3 + 1)];
                                    otherDrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(index3 + 1));
                                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                                    secondLeadPoint.DrawObjects.Clear();
                                    secondLeadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                    UpdatePiercingHole(secondLeadPoint, configuration2);
                                }
                                return isValid;
                            }
                            break;
                        }
                    case CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = (CurveTool)drawObject;
                            double bisectorAngle = curveTool.CurveParam.GetCurveBisectorAngle();
                            UnitPoint arcCenter = curveTool.CurveParam.ArcCenter;
                            if (secondLeadPoint.LiloPointOnShape.IsEmpty || secondLeadPoint.LiloPointOnShape.IsNull || secondLeadPoint.LiloPointOnShape.IsNaN || secondLeadPoint.LiloPointOnShape.IsZero)
                            {
                                secondLeadPoint.LiloPointOnShape = arcCenter;
                            }
                            if (!contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                            {
                                bisectorAngle += 180.0;
                            }
                            if (!isRestore && !secondLeadPoint.IsModified)
                            {
                                double radius = curveTool.CurveParam.Radius;
                                double diameter = radius * 2.0;
                                if (configuration2.IsLaserMachine)
                                {
                                    if (diameter <= 3.0 * CommonConstants.MMScan)
                                    {
                                        leadInRadius = radius / 2.0;
                                        leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                        secondLeadPoint.LeadInRadius = leadInRadius;
                                        secondLeadPoint.LeadInLength = leadInLength;
                                    }
                                }
                                else if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    leadInRadius = diameter / 4.0;
                                    leadInLength = 0.79 * diameter;
                                    secondLeadPoint.LeadInRadius = leadInRadius;
                                    secondLeadPoint.LeadInLength = leadInLength;
                                }
                            }
                            bool needsFallback = true;
                            while (true)
                            {
                                if (leadInLength == 0.0 || leadInRadius == 0.0)
                                {
                                    secondLeadPoint.LeadInPoint = secondLeadPoint.LiloPointOnShape;
                                    secondLeadPoint.LeadInArcCenterPoint = secondLeadPoint.LiloPointOnShape;
                                }
                                else
                                {
                                    double bisectorInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                    UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle + 180.0), leadInRadius, isRounded: false);
                                    double bisectorInDirection = bisectorAngle - bisectorInSweep;
                                    if (secondLeadPoint.LiloPointOnShape.X.AbsoluteEqualsInPrecision(curveTool.CurveParam.StartPoint.X, 0.01) && secondLeadPoint.LiloPointOnShape.Y.AbsoluteEqualsInPrecision(curveTool.CurveParam.StartPoint.Y, 0.01))
                                    {
                                        if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            bisectorInDirection = bisectorAngle + bisectorInSweep;
                                        }
                                        secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, bisectorInDirection, isDegrees: true);
                                    }
                                    else if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                    {
                                        if (contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                                        {
                                            bisectorAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, secondLeadPoint.LiloPointOnShape);
                                        }
                                        otherLeadInArcCenterPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle + 180.0), leadInRadius, isRounded: false);
                                        bisectorInDirection = bisectorAngle + bisectorInSweep;
                                        secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, bisectorInDirection, isDegrees: true);
                                    }
                                    else
                                    {
                                        if (contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                                        {
                                            bisectorAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, secondLeadPoint.LiloPointOnShape);
                                        }
                                        otherLeadInArcCenterPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle + 180.0), leadInRadius, isRounded: false);
                                        bisectorInDirection = bisectorAngle - bisectorInSweep;
                                        secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, bisectorInDirection, isDegrees: true);
                                    }
                                    secondLeadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                                }
                                if (contourToReorder.IsLeadPointValid(secondLeadPoint.LeadInPoint, secondLeadPoint.IsOuterLead) || !needsFallback)
                                {
                                    break;
                                }
                                bisectorAngle += 180.0;
                                needsFallback = false;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                _ = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double bisectorOutSweep = 1.0 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double bisectorOutDirection = bisectorAngle + 90.0 + bisectorOutSweep;
                                if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                {
                                    bisectorOutDirection += 180.0;
                                }
                                if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                {
                                    bisectorOutDirection = bisectorAngle - 90.0 - bisectorOutSweep;
                                }
                                secondLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(secondLeadPoint.LiloPointOnShape, leadOutLength, bisectorOutDirection, isDegrees: true);
                                if (!contour.IsLeadPointValid(secondLeadPoint.LeadOutPoint, secondLeadPoint.IsOuterLead))
                                {
                                    bisectorOutDirection += 180.0;
                                    secondLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(secondLeadPoint.LiloPointOnShape, leadOutLength, bisectorOutDirection, isDegrees: true);
                                }
                            }
                            else
                            {
                                secondLeadPoint.LeadOutPoint = secondLeadPoint.LiloPointOnShape;
                                secondLeadPoint.LeadOutArcCenterPoint = secondLeadPoint.LiloPointOnShape;
                            }
                            bool isBisectorValid;
                            isBisectorValid = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref secondLeadPoint, allowIntersection: true);
                            if (!isBisectorValid)
                            {
                                isBisectorValid = false;
                                leadRejected = true;
                            }
                            if (validate && isBisectorValid)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(secondLeadPoint, nestedShapes))
                                {
                                    isBisectorValid = true;
                                }
                                else
                                {
                                    isBisectorValid = false;
                                    leadRejected = true;
                                }
                            }
                            if (isBisectorValid)
                            {
                                bisectorAngle = curveTool.CurveParam.GetCurveBisectorAngle();
                                contourToReorder.CloseShapeParam.DrawingObjects.RemoveAt(index3);
                                CurveParameter curveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, bisectorAngle, curveTool.CurveParam.EndAngle)
                                {
                                    Direction = curveTool.CurveParam.Direction,
                                    IsGenerated = curveTool.CurveParam.IsGenerated,
                                    IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                    Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                    IsLastCut = curveTool.CurveParam.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter otherShapeParam = curveParameter;
                                double cAxisStartAngle = 0.0;
                                if (otherShapeParam.Bevel != null)
                                {
                                    cAxisStartAngle = otherShapeParam.Bevel.CAxisEndAngle - otherShapeParam.SweepAngle;
                                    otherShapeParam.Bevel.CAxisStartAngle = cAxisStartAngle;
                                }
                                contourToReorder.CloseShapeParam.DrawingObjects.Insert(index3, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam));
                                CurveParameter otherCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, bisectorAngle)
                                {
                                    Direction = curveTool.CurveParam.Direction,
                                    IsGenerated = curveTool.CurveParam.IsGenerated,
                                    IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                    Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                    IsLastCut = curveTool.CurveParam.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter thirdShapeParam = otherCurveParameter;
                                if (thirdShapeParam.Bevel != null)
                                {
                                    thirdShapeParam.Bevel.CAxisEndAngle = cAxisStartAngle;
                                }
                                contourToReorder.CloseShapeParam.DrawingObjects.Insert(index3, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdShapeParam));
                                List<IDrawObject> thirdDrawObjects = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(index3 + 1)];
                                thirdDrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(index3 + 1));
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(thirdDrawObjects);
                                secondLeadPoint.DrawObjects.Clear();
                                secondLeadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(secondLeadPoint, configuration2);
                            }
                            return isBisectorValid;
                        }
                    case CommonEnums.EShape.Ellipse:
                        {
                            EllipseTool ellipseTool = drawObject as EllipseTool
                                ?? throw new InvalidOperationException();
                            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCCW);
                            double length = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                            length += CommonConstants.MMScan;
                            for (int i = -45; i < 360; i += 45)
                            {
                                if (i == -45)
                                {
                                    i = 315;
                                }
                                LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipseTool.EllipseParam.CenterPoint, i);
                                if (ellipsePolyLineAtAngle == null)
                                {
                                    continue;
                                }
                                IDrawObject drawObject2 = ellipsePolyLineAtAngle;
                                int polyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
                                if (polyLineIndex != -1)
                                {
                                    polyLineIndex = (polyLineIndex == 0) ? (list.Count - 1) : (polyLineIndex - 1);
                                    drawObject2 = list[polyLineIndex];
                                }
                                secondLeadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                double shapeAngle = ShapeHelper.GetShapeAngle(drawObject2);
                                double polyInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                                double polyInBaseAngle = LineHelper.LineAngle(unitPoint, secondLeadPoint.LiloPointOnShape);
                                if (leadInLength != 0.0 && leadInRadius != 0.0)
                                {
                                    double leadInAngle = polyInBaseAngle - polyInSweep;
                                    secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                                    secondLeadPoint.LeadInArcCenterPoint = unitPoint;
                                    secondLeadPoint.LeadInLength = leadInLength;
                                    secondLeadPoint.LeadInRadius = leadInRadius;
                                    secondLeadPoint.LeadInAngle = leadInAngle;
                                }
                                else
                                {
                                    secondLeadPoint.LeadInPoint = secondLeadPoint.LiloPointOnShape;
                                    secondLeadPoint.LeadInArcCenterPoint = secondLeadPoint.LiloPointOnShape;
                                }
                                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                                {
                                    double polyOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                    double leadOutAngle = i + 90 + polyOutSweep;
                                    secondLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(secondLeadPoint.LiloPointOnShape, leadOutLength, leadOutAngle, isDegrees: true);
                                    secondLeadPoint.LeadOutLength = leadOutLength;
                                    secondLeadPoint.LeadOutRadius = leadOutRadius;
                                    secondLeadPoint.LeadOutAngle = leadOutAngle;
                                }
                                else
                                {
                                    secondLeadPoint.LeadOutPoint = secondLeadPoint.LiloPointOnShape;
                                    secondLeadPoint.LeadOutArcCenterPoint = secondLeadPoint.LiloPointOnShape;
                                }
                                bool flag;
                                flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref secondLeadPoint, allowIntersection: true);
                                if (!flag)
                                {
                                    flag = false;
                                    leadRejected = true;
                                }
                                if (validate && flag)
                                {
                                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(secondLeadPoint, nestedShapes))
                                    {
                                        flag = true;
                                    }
                                    else
                                    {
                                        flag = false;
                                        leadRejected = true;
                                    }
                                }
                                if (flag)
                                {
                                    List<IDrawObject> fourthDrawObjects = [];
                                    int lastPolyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
                                    fourthDrawObjects.Add(ellipsePolyLineAtAngle);
                                    if (lastPolyLineIndex != list.Count - 1)
                                    {
                                        fourthDrawObjects.AddRange(list.Skip(lastPolyLineIndex + 1));
                                    }
                                    if (lastPolyLineIndex > 0)
                                    {
                                        fourthDrawObjects.AddRange(list.Take(lastPolyLineIndex));
                                    }
                                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(fourthDrawObjects);
                                    secondLeadPoint.DrawObjects.Clear();
                                    secondLeadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                    UpdatePiercingHole(secondLeadPoint, configuration2);
                                    if (i == 315)
                                    {
                                    }
                                    return flag;
                                }
                            }
                            break;
                        }
                }
                return false;
            }
            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
            if (!isRestore)
            {
                double radius2 = circleParameter.Radius;
                double circleDiameter = radius2 * 2.0;
                if (configuration2.IsLaserMachine)
                {
                    if (circleDiameter <= 3.0 * CommonConstants.MMScan)
                    {
                        leadInRadius = radius2 / 2.0;
                        leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                        secondLeadPoint.LeadInRadius = leadInRadius;
                        secondLeadPoint.LeadInLength = leadInLength;
                    }
                }
                else if (circleDiameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    leadInRadius = circleDiameter / 4.0;
                    leadInLength = 0.79 * circleDiameter;
                    secondLeadPoint.LeadInRadius = leadInRadius;
                    secondLeadPoint.LeadInLength = leadInLength;
                }
            }
            double startAngle = 315.0;
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                startAngle = LineHelper.LineAngle(circleParameter.CenterPoint, secondLeadPoint.LiloPointOnShape);
                double circleInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                if (secondLeadPoint.LiloPointOnShape.IsEmpty || secondLeadPoint.LiloPointOnShape.IsNull || secondLeadPoint.LiloPointOnShape.IsNaN)
                {
                    secondLeadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, startAngle, isDegrees: true);
                }
                UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(startAngle + 180.0), leadInRadius, isRounded: false);
                double leadInDirection = startAngle - circleInSweep;
                if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    leadInDirection = startAngle + circleInSweep;
                }
                secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, leadInDirection, isDegrees: true);
                secondLeadPoint.LeadInArcCenterPoint = thirdLeadInArcCenterPoint;
            }
            else
            {
                secondLeadPoint.LeadInPoint = secondLeadPoint.LiloPointOnShape;
                secondLeadPoint.LeadInArcCenterPoint = secondLeadPoint.LiloPointOnShape;
            }
            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
            {
                double circleOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                double leadOutDirection = startAngle + 90.0 + circleOutSweep;
                if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    leadOutDirection = startAngle - 90.0 - circleOutSweep;
                }
                secondLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(secondLeadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
            }
            else
            {
                secondLeadPoint.LeadOutPoint = secondLeadPoint.LiloPointOnShape;
                secondLeadPoint.LeadOutArcCenterPoint = secondLeadPoint.LiloPointOnShape;
            }
            bool isCircleValid;
            isCircleValid = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref secondLeadPoint, allowIntersection: true);
            if (!isCircleValid)
            {
                isCircleValid = false;
                leadRejected = true;
            }
            if (validate && isCircleValid)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(secondLeadPoint, nestedShapes))
                {
                    isCircleValid = true;
                }
                else
                {
                    isCircleValid = false;
                    leadRejected = true;
                }
            }
            if (!isCircleValid)
            {
                return isCircleValid;
            }
            if (isCircleValid)
            {
                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                double endAngle = (startAngle + 180.0) % 360.0;
                CurveParameter thirdCurveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, startAngle, endAngle)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW,
                    IsGenerated = circleParameter.IsGenerated,
                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                    Bevel = circleParameter.Bevel,
                    IsLastCut = circleParameter.IsLastCut,
                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter shapeParam3 = thirdCurveParameter;
                contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam3));
                CurveParameter fourthCurveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, endAngle, startAngle)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW,
                    IsGenerated = circleParameter.IsGenerated,
                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                    Bevel = circleParameter.Bevel,
                    IsLastCut = circleParameter.IsLastCut,
                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter shapeParam4 = fourthCurveParameter;
                contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam4));
                secondLeadPoint.DrawObjects.Clear();
                secondLeadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                UpdatePiercingHole(secondLeadPoint, configuration2);
            }
            if (startAngle == 315.0)
            {
            }
            return isCircleValid;
        }

        public static void GetInnerLeadInRadiusAndLengthForSmallCurvyObject(bool limitSmallArcs, IDrawObject drawObject, ref double leadInRadius, ref double leadInLength)
        {
            if (limitSmallArcs && drawObject != null && (drawObject.ObjectType == CommonEnums.EShape.Circle || drawObject.ObjectType == CommonEnums.EShape.Arc || drawObject.ObjectType == CommonEnums.EShape.Curve))
            {
                double num = 0.0;
                if (drawObject.ObjectType == CommonEnums.EShape.Circle)
                {
                    num = ((CircleTool)drawObject).CircleParam.Radius;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    num = ((ArcTool)drawObject).ArcParam.Radius;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    num = ((CurveTool)drawObject).CurveParam.Radius;
                }
                double diameter = num * 2.0;
                if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    leadInRadius = diameter / 4.0;
                    leadInLength = 0.79 * diameter;
                }
            }
        }

        internal static bool TryPlaceCommonCutInnerLeads(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int objectIndex, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected)
        {
            return TryPlaceCommonCutInnerLeadsByShapeType(bevelCuttingType, drawObjects, objectIndex, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected);
        }

        internal static bool TryPlaceAlternativeCommonCutInnerLeads(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int index3, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool useAlternative, bool canUseAlternativeLeadSettings)
        {
            if (configuration.UseManualLeadInLeadOutSettings)
            {
                return ManualLeadStrategyHelper.TryPlaceLeadsAtShapeStart(drawObjects, index3, contour, contourToReorder, ref leadPoint);
            }
            IDrawObject drawObject = drawObjects[index3];
            _ = LeadHelper.MaterialThickness;
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType);
            _ = leadPoint.LeadInRadius;
            _ = leadPoint.LeadOutRadius;
            _ = leadPoint.LeadInLength;
            _ = leadPoint.LeadOutLength;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            double leadInRadius = 3.0 * num;
            double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            leadPoint.IsLeadOutAsArcSelected = false;
            double leadOutLength = CommonConstants.MMScan;
            double leadOutRadius = CommonConstants.MMScan;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            leadPoint.LeadInLength = leadInLength;
            leadPoint.LeadOutLength = leadOutLength;
            if (configuration.IsLaserMachine)
            {
                ResetValues(ref leadOutLength, ref leadOutRadius);
                ResetLeadOut(leadPoint);
            }
            switch (drawObject)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint.LiloPointOnShape = lineParameter.StartPoint;
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                        double leadInBaseAngle = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint.LiloPointOnShape);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double leadInPointAngle = leadInBaseAngle - leadInSweep;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInPointAngle, isDegrees: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double leadOutPointAngle = shapeAngle + leadOutSweep;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutPointAngle, isDegrees: true);
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        bool isValid = LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                        if (useAlternative && isValid)
                        {
                            isValid = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes);
                        }
                        if (isValid || index3 == drawObjects.Count - 1)
                        {
                            if (isValid)
                            {
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration);
                            }
                            return isValid;
                        }
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        double startAngle = curveTool.CurveParam.StartAngle;
                        UnitPoint startPoint = curveTool.CurveParam.StartPoint;
                        leadPoint.LiloPointOnShape = startPoint;
                        bool rejected = false;
                        if (!contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            startAngle += 180.0;
                            rejected = true;
                        }
                        if (!canUseAlternativeLeadSettings)
                        {
                            double radius2 = curveTool.CurveParam.Radius;
                            double diameter = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (diameter <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint.LeadInRadius = leadInRadius;
                                    leadPoint.LeadInLength = leadInLength;
                                }
                            }
                            else if (diameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = diameter / 4.0;
                                leadInLength = 0.79 * diameter;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInLength = leadInLength;
                            }
                        }
                        bool needsFallback = true;
                        while (true)
                        {
                            if (leadInLength == 0.0 || leadInRadius == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double bisectorInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(startAngle + 180.0), leadInRadius, isRounded: false);
                                double bisectorInAngle = startAngle - bisectorInSweep;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, bisectorInAngle, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                            }
                            if (contourToReorder.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) || !needsFallback)
                            {
                                break;
                            }
                            startAngle += 180.0;
                            needsFallback = false;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double bisectorOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double bisectorOutAngle = startAngle + 90.0 + bisectorOutSweep;
                            if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                            {
                                bisectorOutAngle += 180.0;
                            }
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, bisectorOutAngle, isDegrees: true);
                            if (!contour.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead))
                            {
                                bisectorOutAngle += 180.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, bisectorOutAngle, isDegrees: true);
                            }
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        bool isBisectorValid = LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                        if (useAlternative && isBisectorValid)
                        {
                            isBisectorValid = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes);
                        }
                        if (isBisectorValid || index3 == drawObjects.Count - 1)
                        {
                            if (rejected)
                            {
                            }
                            if (isBisectorValid)
                            {
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration);
                            }
                            return isBisectorValid;
                        }
                        break;
                    }
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    {
                        EllipseTool ellipseTool = ellipse;
                        List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                        list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCCW);
                        double length = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                        length += CommonConstants.MMScan;
                        for (int i = -45; i < 360; i += 45)
                        {
                            if (i == -45)
                            {
                                i = 315;
                            }
                            LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipseTool.EllipseParam.CenterPoint, i);
                            if (ellipsePolyLineAtAngle == null)
                            {
                                continue;
                            }
                            IDrawObject drawObject2 = ellipsePolyLineAtAngle;
                            int polyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
                            if (polyLineIndex != -1)
                            {
                                polyLineIndex = (polyLineIndex == 0) ? (list.Count - 1) : (polyLineIndex - 1);
                                drawObject2 = list[polyLineIndex];
                            }
                            leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject2);
                            double polyInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadInRadius, isRounded: false);
                            double polyInBaseAngle = LineHelper.LineAngle(thirdLeadInArcCenterPoint, leadPoint.LiloPointOnShape);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double leadInAngle = polyInBaseAngle - polyInSweep;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, leadInAngle, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = thirdLeadInArcCenterPoint;
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInAngle = leadInAngle;
                            }
                            else
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double polyOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double leadOutAngle = i + 90 + polyOutSweep;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutAngle, isDegrees: true);
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutRadius = leadOutRadius;
                                leadPoint.LeadOutAngle = leadOutAngle;
                            }
                            else
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            bool isPolyValid = LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                            if (useAlternative && isPolyValid)
                            {
                                isPolyValid = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes);
                            }
                            if (isPolyValid)
                            {
                                List<IDrawObject> otherDrawObjects = [];
                                int lastPolyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
                                otherDrawObjects.Add(ellipsePolyLineAtAngle);
                                if (lastPolyLineIndex != list.Count - 1)
                                {
                                    otherDrawObjects.AddRange(list.Skip(lastPolyLineIndex + 1));
                                }
                                if (lastPolyLineIndex > 0)
                                {
                                    otherDrawObjects.AddRange(list.Take(lastPolyLineIndex));
                                }
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration);
                                if (i == 315)
                                {
                                }
                                return isPolyValid;
                            }
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        if (!canUseAlternativeLeadSettings)
                        {
                            double radius = circleParameter.Radius;
                            double circleDiameter = radius * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (circleDiameter <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint.LeadInRadius = leadInRadius;
                                    leadPoint.LeadInLength = leadInLength;
                                }
                            }
                            else if (circleDiameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = circleDiameter / 4.0;
                                leadInLength = 0.79 * circleDiameter;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInLength = leadInLength;
                            }
                        }
                        int probeAngle = 315;
                        int angleStep = 45;
                        int maxAttempts = 8;
                        int attemptCount = 0;
                        while (attemptCount < maxAttempts)
                        {
                            leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, probeAngle, isDegrees: true);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double circleInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(probeAngle + 180), leadInRadius, isRounded: false);
                                double leadInDirection = probeAngle - circleInSweep;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, isDegrees: true);
                                leadPoint.LeadInArcCenterPoint = unitPoint;
                            }
                            else
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double circleOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double leadOutDirection = probeAngle + 90 + circleOutSweep;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                            }
                            else
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            bool flag = LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                            if (useAlternative && flag)
                            {
                                flag = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes);
                            }
                            if (!flag)
                            {
                                probeAngle += angleStep;
                                attemptCount++;
                                continue;
                            }
                            if (flag)
                            {
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                double endAngle = (probeAngle + 180.0) % 360.0;
                                CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, probeAngle, endAngle)
                                {
                                    Direction = CommonEnums.EArc3PDirection.kCCW,
                                    IsGenerated = circleParameter.IsGenerated,
                                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                    Bevel = circleParameter.Bevel,
                                    IsLastCut = circleParameter.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter shapeParam = curveParameter;
                                contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                CurveParameter otherCurveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, endAngle, probeAngle)
                                {
                                    Direction = CommonEnums.EArc3PDirection.kCCW,
                                    IsGenerated = circleParameter.IsGenerated,
                                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                    Bevel = circleParameter.Bevel,
                                    IsLastCut = circleParameter.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter shapeParam2 = otherCurveParameter;
                                contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration);
                            }
                            return flag;
                        }
                        break;
                    }
            }
            return false;
        }

        private static bool TryPlaceBevelInnerLineShapeLead(BevelCuttingType bevelCuttingType, CommonEnums.EShape eShape, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, List<IDrawObject> drawObjects, int index, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool leadRejected, ref bool isAllowedToValidate)
        {
            IDrawObject? drawObject2 = drawObjects.FirstOrDefault(drawObject10 => !drawObject10.ShapeParam.IsGeneratedObject() && drawObject10.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject2, bevelCuttingType);
            int previousIndex = ShapeHelper.GetPreviousIndex(index, drawObjects.Count);
            int nextIndex = ShapeHelper.GetNextIndex(index, drawObjects.Count);
            IDrawObject drawObject = drawObjects[previousIndex];
            IDrawObject otherDrawObject = drawObjects[index];
            IDrawObject thirdDrawObject = drawObjects[nextIndex];
            double camCorrectCountourTolerance = CommonConstants.CamCorrectCountourTolerance;
            bool flag = false;
            bool placed = false;
            if (secondUnitPoint.IsEmpty)
            {
                secondUnitPoint = ShapeHelper.GetStartPoint(otherDrawObject);
            }
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    if (secondUnitPoint.IsConnected(((drawObject.ShapeParam as CurveParameter)
                        ?? throw new InvalidOperationException()).EndPoint, camCorrectCountourTolerance))
                    {
                        flag = true;
                    }
                    break;
                case CommonEnums.EShape.Line:
                    if (secondUnitPoint.IsConnected(((drawObject.ShapeParam as LineParameter)
                        ?? throw new InvalidOperationException()).EndPoint, camCorrectCountourTolerance))
                    {
                        flag = true;
                    }
                    break;
                case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                    CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                    CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
            if (!flag)
            {
                IDrawObject fourthDrawObject = otherDrawObject;
                otherDrawObject = thirdDrawObject;
                drawObject = fourthDrawObject;
                secondUnitPoint = ShapeHelper.GetStartPoint(otherDrawObject);
            }
            bool hasShortShape = false;
            if (eShape is CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle)
            {
                hasShortShape = drawObjects.Exists(shape => ShapeHelper.GetShapeLength(shape).LessOrEqualsInPrecision4(20.0 * CommonConstants.MMScan));
            }
            IDrawObject? drawObject5 = null;
            IDrawObject? drawObject6 = null;
            IDrawObject? drawObject7 = null;
            if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                drawObject5 = otherDrawObject;
                drawObject6 = drawObject;
            }
            else if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    IDrawObject previousObject = GetPreviousObject(drawObject, drawObjects);
                    if (previousObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        drawObject5 = otherDrawObject;
                        drawObject6 = previousObject;
                        drawObject7 = drawObject;
                    }
                }
            }
            else if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve && drawObject.ObjectType == CommonEnums.EShape.Line && otherDrawObject.ShapeParam.IsGeneratedObject())
            {
                IDrawObject nextObject = GetNextObject(otherDrawObject, drawObjects);
                if (nextObject.ObjectType == CommonEnums.EShape.Line)
                {
                    drawObject5 = nextObject;
                    drawObject6 = drawObject;
                    drawObject7 = otherDrawObject;
                }
            }
            if (drawObject5 != null && drawObject6 != null)
            {
                LineTool edgeLine = drawObject5 as LineTool ?? throw new InvalidOperationException();
                LineTool precedingLine = drawObject6 as LineTool ?? throw new InvalidOperationException();
                CurveTool? curveTool = drawObject7 is null
                    ? null
                    : drawObject7 as CurveTool;
                bool isWideAngle = false;
                if (eShape == CommonEnums.EShape.IrregularShape)
                {
                    isWideAngle = (drawObject7 != null) ? LineHelper.GetAngleBetweenLines(isDirected: false, isSigned: true, edgeLine, precedingLine).GreaterThanInPrecision(180.0, 1) : LineHelper.GetAngleBetweenLines(isDirected: false, isSigned: true, secondUnitPoint, edgeLine, precedingLine).GreaterThanInPrecision(180.0, 1);
                }
                placed = (!isWideAngle) ? TryPlaceBevelInnerLineLineLead(hasShortShape, firstUnitPoint, edgeLine, precedingLine, curveTool, secondUnitPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, drawObject7 != null, ref leadRejected, ref isAllowedToValidate) : TrySetBevelInnerReflexCornerLead(edgeLine, precedingLine, curveTool, secondUnitPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, drawObject7 != null, ref isAllowedToValidate, ref leadRejected, isUpdate: false);
                if (placed && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
                {
                    int num = -1;
                    num = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                    List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(num)];
                    list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(num));
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(list);
                }
                if (placed)
                {
                    if (!TryApplyLeadBevels(leadPoint))
                    {
                        return false;
                    }
                    UpdatePiercingHole(leadPoint, configuration);
                }
                return placed;
            }
            return false;
        }

        private static bool TryUpdateBevelInnerLineShapeLead(BevelCuttingType bevelCuttingType, CommonEnums.EShape eShape, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, List<IDrawObject> drawObjects, int index3, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, LeadPoint mOldLeadPoint, ref LeadPoint leadPoint, ref bool leadRejected, ref bool isAllowedToValidate)
        {
            IDrawObject? drawObject2 = drawObjects.FirstOrDefault(drawObject8 => !drawObject8.ShapeParam.IsGeneratedObject() && drawObject8.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject2, bevelCuttingType);
            int previousIndex = ShapeHelper.GetPreviousIndex(index3, drawObjects.Count);
            int nextIndex = ShapeHelper.GetNextIndex(index3, drawObjects.Count);
            IDrawObject drawObject = drawObjects[previousIndex];
            IDrawObject otherDrawObject = drawObjects[index3];
            IDrawObject item = drawObjects[nextIndex];
            bool flag = false;
            if (MOldLeadPoint == null && mOldLeadPoint.IsModified)
            {
                MOldLeadPoint = mOldLeadPoint;
            }
            if (secondUnitPoint.IsEmpty)
            {
                secondUnitPoint = ShapeHelper.GetStartPoint(otherDrawObject);
            }
            bool hasShortShape = false;
            if (eShape is CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle)
            {
                hasShortShape = drawObjects.Exists(shape => ShapeHelper.GetShapeLength(shape).LessOrEqualsInPrecision4(20.0 * CommonConstants.MMScan));
            }
            IDrawObject? thirdDrawObject = null;
            IDrawObject? fourthDrawObject = null;
            IDrawObject? drawObject5 = null;
            if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                thirdDrawObject = otherDrawObject;
                fourthDrawObject = drawObject;
            }
            else if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    IDrawObject previousObject = GetPreviousObject(drawObject, drawObjects);
                    if (previousObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        thirdDrawObject = otherDrawObject;
                        fourthDrawObject = previousObject;
                        drawObject5 = drawObject;
                    }
                }
            }
            else if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve && drawObject.ObjectType == CommonEnums.EShape.Line && otherDrawObject.ShapeParam.IsGeneratedObject())
            {
                IDrawObject nextObject = GetNextObject(otherDrawObject, drawObjects);
                if (nextObject.ObjectType == CommonEnums.EShape.Line)
                {
                    thirdDrawObject = nextObject;
                    fourthDrawObject = drawObject;
                    drawObject5 = otherDrawObject;
                }
            }
            if (thirdDrawObject != null && fourthDrawObject != null)
            {
                LineTool edgeLine = thirdDrawObject as LineTool ?? throw new InvalidOperationException();
                LineTool precedingLine = fourthDrawObject as LineTool ?? throw new InvalidOperationException();
                CurveTool? curveTool = drawObject5 is null
                    ? null
                    : drawObject5 as CurveTool;
                bool isWideAngle = false;
                if (eShape == CommonEnums.EShape.IrregularShape)
                {
                    isWideAngle = (drawObject5 != null) ? LineHelper.GetAngleBetweenLines(isDirected: false, isSigned: true, edgeLine, precedingLine).GreaterThanInPrecision(180.0, 1) : LineHelper.GetAngleBetweenLines(isDirected: false, isSigned: true, secondUnitPoint, edgeLine, precedingLine).GreaterThanInPrecision(180.0, 1);
                }
                flag = (!isWideAngle) ? TryPlaceBevelInnerLineLineLead(hasShortShape, firstUnitPoint, edgeLine, precedingLine, curveTool, secondUnitPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, drawObject5 != null, ref leadRejected, ref isAllowedToValidate) : TrySetBevelInnerReflexCornerLead(edgeLine, precedingLine, curveTool, secondUnitPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, drawObject5 != null, ref isAllowedToValidate, ref leadRejected, isUpdate: true);
                if (flag && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
                {
                    int num = -1;
                    num = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(item) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                    List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(num)];
                    list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(num));
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(list);
                }
                if (flag)
                {
                    if (!TryApplyLeadBevels(leadPoint))
                    {
                        return false;
                    }
                    UpdatePiercingHole(leadPoint, configuration);
                }
                return flag;
            }
            return false;
        }

        private static bool TryPlaceBevelInnerLineLineLead(bool hasShortShape, UnitPoint unitPoint, LineTool edgeLine, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint liloPointOnShape, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool acrossTransition, ref bool leadRejected, ref bool validate)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = 0.0;
            leadPoint.LeadOutRadius = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (acrossTransition)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(precedingLine, edgeLine))
                {
                    return false;
                }
                liloPointOnShape = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, requireOnFirst: true, requireOnSecond: true);
            }
            if (liloPointOnShape != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = liloPointOnShape;
                if (TryCopyModifiedState(leadPoint, MOldLeadPoint))
                {
                    leadInLength = (!hasShortShape) ? LeadFormulas.GetMovedLeadInLength(configuration) : PointHelper.Distance(leadPoint.LiloPointOnShape, unitPoint);
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                }
                double leadInDirection;
                if (hasShortShape)
                {
                    leadInDirection = LineHelper.LineAngle(leadPoint.LiloPointOnShape, unitPoint);
                }
                else
                {
                    double angleBetweenLines = LineHelper.GetAngleBetweenLines(precedingLine, edgeLine, liloPointOnShape);
                    leadInDirection = edgeLine.LineParam.Angle + (angleBetweenLines / 2.0);
                }
                double leadOutDirection = leadInDirection + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && acrossTransition)
                {
                    ArgumentNullException.ThrowIfNull(transitionCurve);
                    int transitionCurveIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transitionCurve);
                    double curveBisectorAngle = transitionCurve.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref contourToReorder, ref transitionCurve, ref leadPoint, transitionCurveIndex, originalObjectCount, curveBisectorAngle))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TrySetBevelInnerReflexCornerLead(LineTool edgeLine, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool acrossTransition, ref bool validate, ref bool leadRejected, bool isUpdate)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = 0.0;
            leadPoint.LeadOutRadius = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (acrossTransition)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(precedingLine, edgeLine))
                {
                    return false;
                }
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, requireOnFirst: true, requireOnSecond: true);
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                if (TryCopyModifiedState(leadPoint, MOldLeadPoint))
                {
                    leadInLength = LeadFormulas.GetMovedLeadInLength(configuration);
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                }
                double edgeAngle;
                double precedingAngle;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = edgeAngle + 180.0;
                double leadOutDirection = precedingAngle + 180.0;
                if (isUpdate && leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
                {
                    leadInDirection = precedingAngle + 180.0;
                    leadOutDirection = edgeAngle + 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!(isUpdate ? LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes) : LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes)))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && acrossTransition)
                {
                    ArgumentNullException.ThrowIfNull(transitionCurve);
                    int transitionCurveIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transitionCurve);
                    double curveBisectorAngle = transitionCurve.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref contourToReorder, ref transitionCurve, ref leadPoint, transitionCurveIndex, originalObjectCount, curveBisectorAngle))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceCommonCutInnerLeadsByShapeType(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int index3, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected)
        {
            if (index3 < 0 || index3 >= drawObjects.Count)
            {
                return false;
            }

            IDrawObject? drawObject2 = drawObjects.FirstOrDefault(drawObject9 => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject2, bevelCuttingType);
            int previousIndex = ShapeHelper.GetPreviousIndex(index3, drawObjects.Count);
            int nextIndex = ShapeHelper.GetNextIndex(index3, drawObjects.Count);
            IDrawObject drawObject = drawObjects[previousIndex];
            IDrawObject otherDrawObject = drawObjects[index3];
            IDrawObject thirdDrawObject = drawObjects[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool placed = false;
            UnitPoint startPoint = ShapeHelper.GetStartPoint(otherDrawObject);
            if (otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                if (!IsShapeEndpointAt(checkStart: false, connectionTolerance, startPoint, drawObject))
                {
                    IDrawObject fourthDrawObject = otherDrawObject;
                    otherDrawObject = thirdDrawObject;
                    drawObject = fourthDrawObject;
                    startPoint = ShapeHelper.GetStartPoint(otherDrawObject);
                }
            }
            switch (otherDrawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    switch (drawObject)
                    {
                        case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                            {
                                bool firstLeadValid = true;
                                if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject nextObject = GetNextObject(otherDrawObject, drawObjects);
                                    if (nextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        firstLeadValid = false;
                                        if (!(placed = TryPlaceCommonCutInnerLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected)))
                                        {
                                            firstLeadValid = true;
                                        }
                                    }
                                }
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject previousObject = GetPreviousObject(drawObject, drawObjects);
                                    if (previousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        firstLeadValid = false;
                                        if (!(placed = TryPlaceCommonCutInnerCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected)))
                                        {
                                            firstLeadValid = true;
                                        }
                                    }
                                }
                                if (firstLeadValid)
                                {
                                    placed = TryPlaceCommonCutInnerCurveCurveLead(curve, curve2, startPoint, contour, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            {
                                bool secondLeadValid = true;
                                if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject otherNextObject = GetNextObject(otherDrawObject, drawObjects);
                                    if (otherNextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        secondLeadValid = false;
                                        if (!(placed = TryPlaceInnerLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useFormula: false)))
                                        {
                                            secondLeadValid = true;
                                        }
                                    }
                                    if (otherNextObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                    {
                                        secondLeadValid = false;
                                        if (!(placed = TryPlaceCommonCutInnerCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected)))
                                        {
                                            secondLeadValid = true;
                                        }
                                    }
                                }
                                if (secondLeadValid)
                                {
                                    placed = TryPlaceCommonCutInnerCurveLineLead(curve, previousEdgeLine, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: false, ref validate, ref leadRejected);
                                }
                                break;
                            }
                        default:
                            break;
                    }
                    break;
                case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                    switch (drawObject)
                    {
                        case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                            {
                                bool thirdLeadValid = true;
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject otherPreviousObject = GetPreviousObject(drawObject, drawObjects);
                                    if (otherPreviousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        thirdLeadValid = false;
                                        if (!(placed = TryPlaceInnerLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useFormula: false)))
                                        {
                                            thirdLeadValid = true;
                                        }
                                    }
                                    if (otherPreviousObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                    {
                                        thirdLeadValid = false;
                                        if (!(placed = TryPlaceCommonCutInnerLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected)))
                                        {
                                            thirdLeadValid = true;
                                        }
                                    }
                                }
                                if (thirdLeadValid)
                                {
                                    placed = TryPlaceCommonCutInnerLineCurveLead(leadEdgeLine, curve3, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: false, ref validate, ref leadRejected);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            placed = TryPlaceInnerLineLineLead(leadEdgeLine, previousEdgeLine, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: false, ref validate, ref leadRejected, useFormula: false);
                            break;
                        default:
                            break;
                    }
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    placed = TryPlaceCommonCutInnerCircleLead(circle, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected);
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    placed = TryPlaceCommonCutInnerEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected);
                    break;
                default:
                    break;
            }
            if (placed && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                int num = -1;
                num = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(num)];
                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(list);
            }
            if (placed)
            {
                if (!TryApplyLeadBevels(leadPoint))
                {
                    return false;
                }
                UpdatePiercingHole(leadPoint, configuration);
            }
            return placed;
        }

        private static bool TryPlaceInnerLineLineLead(LineTool edgeLine, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool acrossTransition, ref bool validate, ref bool leadRejected, bool useFormula)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = 0.0;
            leadPoint.LeadOutRadius = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (acrossTransition)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(precedingLine, edgeLine))
                {
                    return false;
                }
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, requireOnFirst: true, requireOnSecond: true);
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                if (TryCopyModifiedState(leadPoint, MOldLeadPoint))
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.LineLine, LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false), MExtraOffsetDistance, edgeLine, precedingLine, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    leadInLength = leadFormulaOutput.LeadIn.Length;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                    if (!useFormula && configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double edgeAngle;
                double precedingAngle;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = edgeAngle + (useFormula ? 90.0 : 180.0);
                double leadOutDirection = precedingAngle + (useFormula ? 180.0 + 90.0 - 45.0 : 180.0);
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && acrossTransition && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    double curveBisectorAngle = transition.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref contourToReorder, ref transition, ref leadPoint, transitionIndex, originalObjectCount, curveBisectorAngle))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceCommonCutInnerLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected)
        {
            double leadInLength;
            double leadOutLength2 = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = true;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(precedingCurve, edgeLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: false) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                double leadSize = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
                bool rejected = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    rejected = true;
                }
                if (lengthsModified)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.LineArc, leadSize, MExtraOffsetDistance, edgeLine, precedingCurve, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    leadInLength = leadFormulaOutput.LeadIn.Length;
                    leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                    if (rejected)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(precedingCurve);
                        double extraOffsetDistance = GetExtraOffsetDistance(precedingCurve, transitType);
                        leadOutLength2 = leadSize + extraOffsetDistance;
                    }
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutRadius, ref leadOutLength, ref leadOutLength2);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        leadOutLength2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                }

                _ = (LineTool)edgeLine.Clone();
                double edgeAngle;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                leadInDirection = edgeAngle + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double lineAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                    }
                    if (rejected)
                    {
                        leadPoint.IsLeadOutAsArcSelected = false;
                        double leadOutDirection = lineAngle - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, leadOutDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength2;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 180.0), leadOutRadius, isRounded: false);
                        double leadOutAngle = lineAngle + leadOutSweep;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                        leadPoint.LeadOutArcCenterPoint = unitPoint;
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (rejected)
                {
                    leadPoint.IsLeadOutAsArcSelected = false;
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    leadOutRadius = 0.0;
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && allowRetry && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref contourToReorder, ref leadPoint, transitionIndex, originalObjectCount))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceCommonCutInnerCurveLineLead(CurveTool edgeCurve, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected)
        {
            double leadInLength = 0.0;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double arcLeadInLength = 0.0;
            double leadOutRadius = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(edgeCurve, precedingLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: true) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                double leadSize = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
                bool rejected = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                {
                    rejected = true;
                }
                if (lengthsModified)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcLine, leadSize, MExtraOffsetDistance, edgeCurve, precedingLine, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    arcLeadInLength = leadFormulaOutput.LeadIn.Length;
                    leadInRadius = leadFormulaOutput.LeadIn.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                    if (rejected)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(edgeCurve);
                        double extraOffsetDistance = GetExtraOffsetDistance(edgeCurve, transitType);
                        leadInLength = (2.0 * leadSize) + extraOffsetDistance;
                    }
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength, ref leadOutRadius);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        arcLeadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double precedingAngle;
                double leadOutDirection;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                }
                if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
                {
                    double lineAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                    }
                    if (rejected)
                    {
                        leadPoint.IsLeadInAsArcSelected = false;
                        double leadInDirection = lineAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    else
                    {
                        double leadInSweep = arcLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 180.0), leadInRadius, isRounded: false);
                        double leadInAngle = lineAngle - leadInSweep;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = arcLeadInLength;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInAngle;
                    }
                }
                else if (rejected)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                leadOutDirection = precedingAngle + 180.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && allowRetry && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref contourToReorder, ref leadPoint, transitionIndex, originalObjectCount))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceCommonCutInnerCurveCurveLead(CurveTool edgeCurve, CurveTool precedingCurve, UnitPoint meetPoint, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected)
        {
            double leadInLength = 0.0;
            double leadOutLength2 = 0.0;
            double leadInRadius = 0.0;
            double arcLeadInLength = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                double leadSize = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
                bool firstRejected = false;
                bool secondRejected = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                {
                    firstRejected = true;
                }
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    secondRejected = true;
                }
                if (lengthsModified)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcArc, leadSize, MExtraOffsetDistance, edgeCurve, precedingCurve, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    leadInRadius = leadFormulaOutput.LeadIn.Radius;
                    arcLeadInLength = leadFormulaOutput.LeadIn.Length;
                    leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                    if (firstRejected)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(edgeCurve);
                        double extraOffsetDistance = GetExtraOffsetDistance(edgeCurve, transitType);
                        leadInLength = (2.0 * leadSize) + extraOffsetDistance;
                    }
                    if (secondRejected)
                    {
                        BevelCuttingType transitType2 = LeadPoint.GetTransitType(precedingCurve);
                        double extraOffsetDistance2 = GetExtraOffsetDistance(precedingCurve, transitType2);
                        leadOutLength2 = leadSize + extraOffsetDistance2;
                    }
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutRadius, ref leadOutLength, ref leadOutLength2);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                        arcLeadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    else if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        leadOutLength2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                }
                if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
                {
                    double radialInAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                    {
                        radialInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                    }
                    if (firstRejected)
                    {
                        leadPoint.IsLeadInAsArcSelected = false;
                        double leadInDirection = radialInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    else
                    {
                        double leadInSweep = arcLeadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialInAngle + 180.0), leadInRadius, isRounded: false);
                        double leadInAngle = radialInAngle - leadInSweep;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = arcLeadInLength;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInAngle;
                    }
                }
                else if (firstRejected)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                }
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double radialOutAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                    {
                        radialOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                    }
                    if (secondRejected)
                    {
                        leadPoint.IsLeadOutAsArcSelected = false;
                        double leadOutDirection = radialOutAngle - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, leadOutDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength2;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialOutAngle + 180.0), leadOutRadius, isRounded: false);
                        double leadOutAngle = radialOutAngle + leadOutSweep;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                        leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (secondRejected)
                {
                    leadPoint.IsLeadOutAsArcSelected = false;
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceCommonCutInnerCircleLead(CircleTool circle, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected)
        {
            double leadInRadius = 0.0;
            double leadInLength;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            if (lengthsModified)
            {
                LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.Circle, cuttingOffset, MExtraOffsetDistance, circle, null, isOuter: false, configuration.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                leadInLength = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                leadOutLength = leadFormulaOutput.LeadOut.Length;
                CircleParameter circleParameter = (CircleParameter)circle.ShapeParam;
                double circleDiameter = circleParameter.Radius * 2.0;
                if (configuration.IsLaserMachine && circleDiameter <= 3.0 * CommonConstants.MMScan)
                {
                    leadInRadius = circleParameter.Radius / 2.0;
                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                }
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }
            int probeAngle = -45;
            int angleStep = 45;
            int maxAttempts = 8;
            int attemptCount = 0;
            while (true)
            {
                if (attemptCount < maxAttempts)
                {
                    if (probeAngle == -45)
                    {
                        probeAngle = 315;
                    }
                    leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, probeAngle, isDegrees: true);
                    if (leadInLength != 0.0 && leadInRadius != 0.0)
                    {
                        double leadInDirection = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        leadInDirection = probeAngle - leadInDirection;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(probeAngle + 180), leadInRadius, isRounded: false);
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInDirection;
                    }
                    else
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                    {
                        double leadOutDirection = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        leadOutDirection = probeAngle + leadOutDirection;
                        UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(probeAngle + 180), leadOutRadius, isRounded: false);
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutDirection, isDegrees: true);
                        leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutAngle = leadOutDirection;
                    }
                    else
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                    if (!flag)
                    {
                        flag = false;
                        leadRejected = true;
                    }
                    if (validate && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            leadRejected = true;
                        }
                    }
                    if (flag)
                    {
                        break;
                    }
                    if (probeAngle == 315)
                    {
                        probeAngle = -45;
                    }
                    probeAngle += angleStep;
                    attemptCount++;
                    continue;
                }
                return flag;
            }
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            double endAngle = (probeAngle + 180.0) % 360.0;
            CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, probeAngle, endAngle)
            {
                Direction = CommonEnums.EArc3PDirection.kCCW,
                IsGenerated = circle.CircleParam.IsGenerated,
                IsConvertedToNormal = circle.CircleParam.IsConvertedToNormal,
                Bevel = circle.CircleParam.Bevel,
                IsLastCut = circle.CircleParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = circle.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            CurveParameter shapeParam = curveParameter;
            contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
            CurveParameter otherCurveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, endAngle, probeAngle)
            {
                Direction = CommonEnums.EArc3PDirection.kCCW,
                IsGenerated = circle.CircleParam.IsGenerated,
                IsConvertedToNormal = circle.CircleParam.IsConvertedToNormal,
                Bevel = circle.CircleParam.Bevel,
                IsLastCut = circle.CircleParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = circle.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            CurveParameter shapeParam2 = otherCurveParameter;
            contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        private static bool TryPlaceCommonCutInnerEllipseLead(EllipseTool ellipse, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected)
        {
            double leadInRadius = 0.0;
            double leadInLength;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = true;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            if (lengthsModified)
            {
                LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.Ellipse, cuttingOffset, MExtraOffsetDistance, ellipse, null, isOuter: false, configuration.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                leadInLength = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                leadOutLength = leadFormulaOutput.LeadOut.Length;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutRadius, ref leadOutLength);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }

            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipse);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double length = (ellipse.EllipseParam.XRadius > ellipse.EllipseParam.YRadius) ? ellipse.EllipseParam.XRadius : ellipse.EllipseParam.YRadius;
            length += CommonConstants.MMScan;
            int probeAngle = -45;
            LineTool? ellipsePolyLineAtAngle;
            while (true)
            {
                if (probeAngle < 360)
                {
                    if (probeAngle == -45)
                    {
                        probeAngle = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipse.EllipseParam.CenterPoint, probeAngle);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int polyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
                        if (polyLineIndex != -1)
                        {
                            polyLineIndex = (polyLineIndex == 0) ? (list.Count - 1) : (polyLineIndex - 1);
                            drawObject = list[polyLineIndex];
                        }
                        leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint firstUnitPoint = drawObject.ShapeParam.Points[0];
                        UnitPoint secondUnitPoint = drawObject.ShapeParam.Points[1];
                        double tangentAngle = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double leadInSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(tangentAngle + 90.0), leadInRadius, isRounded: false);
                            double leadInBaseAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            double leadInAngle = leadInBaseAngle - leadInSweep;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                            leadPoint.LeadInArcCenterPoint = unitPoint;
                            leadPoint.LeadInLength = leadInLength;
                            leadPoint.LeadInRadius = leadInRadius;
                            leadPoint.LeadInAngle = leadInAngle;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                        {
                            double leadOutSweep = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(tangentAngle + 90.0), leadOutRadius, isRounded: false);
                            double leadOutBaseAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                            double leadOutAngle = leadOutBaseAngle + leadOutSweep;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutRadius = leadOutRadius;
                            leadPoint.LeadOutAngle = leadOutAngle;
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                        if (!flag)
                        {
                            flag = false;
                            leadRejected = true;
                        }
                        if (validate && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                leadRejected = true;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                        if (probeAngle == 315)
                        {
                            probeAngle = -45;
                        }
                    }
                    probeAngle += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> drawObjects = [];
            int lastPolyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
            drawObjects.Add(ellipsePolyLineAtAngle);
            if (lastPolyLineIndex != list.Count - 1)
            {
                drawObjects.AddRange(list.Skip(lastPolyLineIndex + 1));
            }
            if (lastPolyLineIndex > 0)
            {
                drawObjects.AddRange(list.Take(lastPolyLineIndex));
            }
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        internal static bool TryCopyModifiedState(LeadPoint firstLeadPoint, LeadPoint? secondLeadPoint)
        {
            if (secondLeadPoint == null)
            {
                return true;
            }
            if (!secondLeadPoint.IsModified)
            {
                return true;
            }
            if (firstLeadPoint.IsLeadInAsArcSelected == secondLeadPoint.IsLeadInAsArcSelected && firstLeadPoint.IsLeadOutAsArcSelected == secondLeadPoint.IsLeadOutAsArcSelected)
            {
                firstLeadPoint.IsModified = secondLeadPoint.IsModified;
                return false;
            }
            return true;
        }

        private static IDrawObject GetPreviousObject(IDrawObject drawObject, IReadOnlyList<IDrawObject> drawObjects)
        {
            int num = -1;
            for (int i = 0; i < drawObjects.Count; i++)
            {
                if (EqualityComparer<IDrawObject>.Default.Equals(drawObjects[i], drawObject))
                {
                    num = i;
                    break;
                }
            }
            int index = (num == 0) ? (drawObjects.Count - 1) : (num - 1);
            return drawObjects[index];
        }

        private static IDrawObject GetNextObject(IDrawObject drawObject, IReadOnlyList<IDrawObject> drawObjects)
        {
            int num = -1;
            for (int i = 0; i < drawObjects.Count; i++)
            {
                if (EqualityComparer<IDrawObject>.Default.Equals(drawObjects[i], drawObject))
                {
                    num = i;
                    break;
                }
            }
            int index = (num != drawObjects.Count - 1) ? (num + 1) : 0;
            return drawObjects[index];
        }

        private static bool TryStartContourAtCornerArc(ref CloseShapeTool contour, ref CurveTool curve, ref LeadPoint leadPoint, int index3, int originalObjectCount, double curveBisectorAngle)
        {
            List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
            if (index3 < 0 || index3 >= edges.Count || !ReferenceEquals(edges[index3], curve))
            {
                return false;
            }

            if (curve.CurveParam.IsGeneratedObject() && LeadValidationHelper.IsValidForSharpCornerLeadGeneration(contour, index3, originalObjectCount))
            {
                int num = (index3 - 1) % originalObjectCount;
                int index = (index3 + 1) % originalObjectCount;
                if (num < 0)
                {
                    num += originalObjectCount;
                }
                if (contour.CloseShapeParam.DrawingObjects[num] is LineTool lineTool && contour.CloseShapeParam.DrawingObjects[index] is LineTool line)
                {
                    UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool, line, requireOnFirst: true, requireOnSecond: true);
                    UnitPoint otherUnitPoint = UnitPoint.Empty;
                    if (!unitPoint.IsEqual(UnitPoint.Empty))
                    {
                        otherUnitPoint = unitPoint - leadPoint.LiloPointOnShape;
                        leadPoint.LiloPointOnShape = unitPoint;
                    }
                    SaveEdgeEndpoints(lineTool, line);
                    if (PointHelper.Distance(lineTool.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(lineTool.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                    {
                        lineTool.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        line.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        lineTool.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        line.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    contour.CloseShapeParam.DrawingObjects.RemoveAt(index3);
                    if (index3 != 0)
                    {
                        List<IDrawObject> collection = [.. contour.CloseShapeParam.DrawingObjects.Take(num + 1).Select(drawObject2 =>
                        {
                            IDrawObject drawObject = drawObject2.Clone();
                            drawObject.Id = drawObject2.Id;
                            return drawObject;
                        })];
                        contour.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
                        contour.CloseShapeParam.DrawingObjects.AddRange(collection);
                        leadPoint.DrawObjects.Clear();
                        leadPoint.DrawObjects.AddRange(contour.CloseShapeParam.DrawingObjects);
                    }
                    bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
                    bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
                    if (!otherUnitPoint.IsEqual(UnitPoint.Empty))
                    {
                        if (isLeadInAsArcSelected)
                        {
                            leadPoint.LeadInPoint += otherUnitPoint;
                            leadPoint.LeadInArcCenterPoint += otherUnitPoint;
                        }
                        else
                        {
                            leadPoint.LeadInPoint += otherUnitPoint;
                        }
                        if (isLeadOutAsArcSelected)
                        {
                            leadPoint.LeadOutPoint += otherUnitPoint;
                            leadPoint.LeadOutArcCenterPoint += otherUnitPoint;
                        }
                        else
                        {
                            leadPoint.LeadOutPoint += otherUnitPoint;
                        }
                    }
                    return true;
                }
                return false;
            }
            List<IDrawObject> list;
            if (IsAwayFromArcStart(curve, leadPoint.LiloPointOnShape))
            {
                contour.CloseShapeParam.DrawingObjects.RemoveAt(index3);
                if (!leadPoint.IsLiloPointOnShapeDifferent)
                {
                    curveBisectorAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                }
                CurveParameter curveParameter = new(curve.CurveParam.CenterPoint, curve.CurveParam.Radius, curveBisectorAngle, curve.CurveParam.EndAngle)
                {
                    Direction = curve.CurveParam.Direction,
                    IsGenerated = curve.CurveParam.IsGenerated,
                    IsConvertedToNormal = curve.CurveParam.IsConvertedToNormal,
                    Bevel = BevelShapeHelper.CloneBevelParameters(curve.CurveParam.Bevel),
                    IsLastCut = curve.CurveParam.IsLastCut,
                    CutEdgeNotCutEdgeInfo = curve.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter shapeParam = curveParameter;
                double cAxisStartAngle = 0.0;
                if (shapeParam.Bevel != null)
                {
                    cAxisStartAngle = shapeParam.Bevel.CAxisEndAngle - shapeParam.SweepAngle;
                    shapeParam.Bevel.CAxisStartAngle = cAxisStartAngle;
                }
                contour.CloseShapeParam.DrawingObjects.Insert(index3, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                CurveParameter otherCurveParameter = new(curve.CurveParam.CenterPoint, curve.CurveParam.Radius, curve.CurveParam.StartAngle, curveBisectorAngle)
                {
                    Direction = curve.CurveParam.Direction,
                    IsGenerated = curve.CurveParam.IsGenerated,
                    IsConvertedToNormal = curve.CurveParam.IsConvertedToNormal,
                    Bevel = curve.CurveParam.Bevel,
                    IsLastCut = curve.CurveParam.IsLastCut,
                    CutEdgeNotCutEdgeInfo = curve.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter otherShapeParam = otherCurveParameter;
                if (otherShapeParam.Bevel != null)
                {
                    otherShapeParam.Bevel.CAxisEndAngle = cAxisStartAngle;
                }
                contour.CloseShapeParam.DrawingObjects.Insert(index3, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam));
                list = [.. contour.CloseShapeParam.DrawingObjects.Skip(index3 + 1)];
                list.AddRange(contour.CloseShapeParam.DrawingObjects.Take(index3 + 1));
                contour.CloseShapeParam.DrawingObjects.Clear();
                contour.CloseShapeParam.DrawingObjects.AddRange(list);
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(list);
                return true;
            }
            list = [.. contour.CloseShapeParam.DrawingObjects.Skip(index3)];
            list.AddRange(contour.CloseShapeParam.DrawingObjects.Take(index3));
            contour.CloseShapeParam.DrawingObjects.Clear();
            contour.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(list);
            return true;
        }

        private static bool TryStartContourAtTransitionArc(ref CloseShapeTool contour, ref LeadPoint leadPoint, int transitionIndex, int originalObjectCount)
        {
            List<IDrawObject> edges = contour.CloseShapeParam.DrawingObjects;
            if (originalObjectCount < 3 || originalObjectCount > edges.Count || transitionIndex < 0 || transitionIndex >= originalObjectCount ||
                edges[transitionIndex] is not CurveTool transition || !transition.CurveParam.IsGeneratedObject())
            {
                return false;
            }

            int num = (transitionIndex - 1) % originalObjectCount;
            int index = (transitionIndex + 1) % originalObjectCount;
            if (num < 0)
            {
                num += originalObjectCount;
            }
            if (contour.CloseShapeParam.DrawingObjects[num] is LineTool lineTool && contour.CloseShapeParam.DrawingObjects[index] is CurveTool curveTool)
            {
                SaveEdgeEndpoints(lineTool, curveTool);
                if (PointHelper.Distance(lineTool.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(lineTool.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    lineTool.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    curveTool.CurveParam.StartPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    lineTool.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    curveTool.CurveParam.EndPoint = leadPoint.LiloPointOnShape;
                }
                contour.CloseShapeParam.DrawingObjects.RemoveAt(transitionIndex);
                if (transitionIndex != 0)
                {
                    List<IDrawObject> collection = [.. contour.CloseShapeParam.DrawingObjects.Take(num + 1).Select(drawObject2 =>
                    {
                        IDrawObject drawObject = drawObject2.Clone();
                        drawObject.Id = drawObject2.Id;
                        return drawObject;
                    })];
                    contour.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
                    contour.CloseShapeParam.DrawingObjects.AddRange(collection);
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(contour.CloseShapeParam.DrawingObjects);
                }
                return true;
            }
            if (contour.CloseShapeParam.DrawingObjects[num] is CurveTool curve && contour.CloseShapeParam.DrawingObjects[index] is LineTool line)
            {
                SaveEdgeEndpoints(curve, line);
                if (PointHelper.Distance(line.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(line.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    line.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    curve.CurveParam.StartPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    line.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    curve.CurveParam.EndPoint = leadPoint.LiloPointOnShape;
                }
                contour.CloseShapeParam.DrawingObjects.RemoveAt(transitionIndex);
                if (transitionIndex != 0)
                {
                    List<IDrawObject> collection2 = [.. contour.CloseShapeParam.DrawingObjects.Take(num + 1).Select(drawObject3 =>
                    {
                        IDrawObject drawObject = drawObject3.Clone();
                        drawObject.Id = drawObject3.Id;
                        return drawObject;
                    })];
                    contour.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
                    contour.CloseShapeParam.DrawingObjects.AddRange(collection2);
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(contour.CloseShapeParam.DrawingObjects);
                }
                return true;
            }
            return false;
        }

        private static bool IsAwayFromArcStart(CurveTool curve, UnitPoint meetPoint)
        {
            return PointHelper.Distance(curve.CurveParam.StartPoint, meetPoint).RoundToThreePrecision() != 0.0 && PointHelper.Distance(curve.CurveParam.EndPoint, meetPoint).RoundToThreePrecision() != 0.0;
        }

        public static double GetExtraOffsetDistance(IDrawObject? drawObject, BevelCuttingType bevelCuttingType0)
        {
            double result = 0.0;
            if (drawObject != null && drawObject.ShapeParam.Bevel != null)
            {
                switch (bevelCuttingType0)
                {
                    case BevelCuttingType.Side:
                        {
                            BevelCuttingType transitType = LeadPoint.GetTransitType(drawObject);
                            if (transitType != BevelCuttingType.Side)
                            {
                                result = GetExtraOffsetDistance(drawObject, transitType);
                            }
                            break;
                        }
                    case BevelCuttingType.Top:
                        result = drawObject.ShapeParam.Bevel.TopOffsetValue * (1.15 * CommonConstants.MMScan);
                        break;
                    case BevelCuttingType.Bottom:
                        result = drawObject.ShapeParam.Bevel.BottomOffsetValue * (1.15 * CommonConstants.MMScan);
                        break;
                    default:
                        break;
                }
                return result;
            }
            return result;
        }

        private static bool TrySetBevelOuterLeads(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int thirdDrawObjectIndex, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings, bool allowRetry, bool onMove)
        {
            if (thirdDrawObjectIndex < 0 || thirdDrawObjectIndex >= drawObjects.Count)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject? drawObject2 = drawObjects.FirstOrDefault(drawObject9 => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject2, bevelCuttingType);
            int index = (thirdDrawObjectIndex == 0) ? (drawObjects.Count - 1) : (thirdDrawObjectIndex - 1);
            int index2 = (thirdDrawObjectIndex != drawObjects.Count - 1) ? (thirdDrawObjectIndex + 1) : 0;
            IDrawObject drawObject = drawObjects[index];
            IDrawObject otherDrawObject = drawObjects[thirdDrawObjectIndex];
            IDrawObject thirdDrawObject = drawObjects[index2];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool placed = false;
            bool isWideAngle = true;
            if (otherDrawObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } selectedCurve &&
                !selectedCurve.ShapeParam.IsGeneratedObject() && meetPoint.EqualsInPrecision4(selectedCurve.CurveParam.ArcCenter))
            {
                isWideAngle = false;
            }
            if (allowRetry)
            {
                isWideAngle = false;
            }
            if (otherDrawObject.ObjectType != CommonEnums.EShape.Circle && isWideAngle)
            {
                if (!IsShapeEndpointAt(checkStart: false, connectionTolerance, meetPoint, drawObject))
                {
                    IDrawObject fourthDrawObject = otherDrawObject;
                    otherDrawObject = thirdDrawObject;
                    drawObject = fourthDrawObject;
                    meetPoint = ShapeHelper.GetStartPoint(otherDrawObject);
                }
            }
            if (isWideAngle)
            {
                switch (otherDrawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    bool firstLeadValid = true;
                                    if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject nextObject = GetNextObject(otherDrawObject, drawObjects);
                                        if (nextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            firstLeadValid = false;
                                            if (!(placed = TryPlaceBevelOuterLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                firstLeadValid = true;
                                            }
                                        }
                                    }
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject previousObject = GetPreviousObject(drawObject, drawObjects);
                                        if (previousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            firstLeadValid = false;
                                            if (!(placed = TrySetBevelOuterCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected, useAlternativeSettings, isUpdate: false)))
                                            {
                                                firstLeadValid = true;
                                            }
                                        }
                                    }
                                    if (firstLeadValid)
                                    {
                                        placed = TryPlaceBevelOuterCurveCurveLead(curve, curve2, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry, ref validate, ref leadRejected, useAlternativeSettings);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                {
                                    bool secondLeadValid = true;
                                    if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject otherNextObject = GetNextObject(otherDrawObject, drawObjects);
                                        if (otherNextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            secondLeadValid = false;
                                            if (!(placed = TrySetBevelOuterLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useAlternativeSettings, onMove: onMove)))
                                            {
                                                secondLeadValid = true;
                                            }
                                        }
                                        if (otherNextObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                        {
                                            secondLeadValid = false;
                                            if (!(placed = TrySetBevelOuterCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected, useAlternativeSettings, isUpdate: false)))
                                            {
                                                secondLeadValid = true;
                                            }
                                        }
                                    }
                                    if (secondLeadValid)
                                    {
                                        placed = TrySetBevelOuterCurveLineLead(curve, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: false, ref validate, ref leadRejected, useAlternativeSettings, isUpdate: false);
                                    }
                                    break;
                                }
                            default:
                                break;
                        }
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        switch (drawObject)
                        {
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    bool thirdLeadValid = true;
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject otherPreviousObject = GetPreviousObject(drawObject, drawObjects);
                                        if (otherPreviousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            thirdLeadValid = false;
                                            if (!(placed = TrySetBevelOuterLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useAlternativeSettings, onMove: onMove)))
                                            {
                                                thirdLeadValid = true;
                                            }
                                        }
                                        if (otherPreviousObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                        {
                                            thirdLeadValid = false;
                                            if (!(placed = TryPlaceBevelOuterLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                thirdLeadValid = true;
                                            }
                                        }
                                    }
                                    if (thirdLeadValid)
                                    {
                                        placed = TryPlaceBevelOuterLineCurveLead(leadEdgeLine, curve3, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: false, ref validate, ref leadRejected, useAlternativeSettings);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                placed = TrySetBevelOuterLineLineLead(leadEdgeLine, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: false, ref validate, ref leadRejected, useAlternativeSettings, onMove: onMove);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        placed = TryPlaceBevelOuterCircleLead(circle, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected, useAlternativeSettings);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        placed = TryPlaceBevelOuterEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected, useAlternativeSettings);
                        break;
                    default:
                        break;
                }
            }
            else if (otherDrawObject is CurveTool singleCurve)
            {
                placed = TryPlaceBevelOuterCurveCurveLead(singleCurve, singleCurve, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref validate, ref leadRejected, useAlternativeSettings);
            }
            if (placed && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                int count = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(count)];
                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(count));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(list);
            }
            if (placed)
            {
                UpdatePiercingHole(leadPoint, configuration);
            }
            return placed;
        }

        private static bool TrySetBevelOuterLineLineLead(LineTool edgeLine, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool acrossTransition, ref bool validate, ref bool leadRejected, bool useAlternativeSettings, bool onMove)
        {
            double leadInLength;
            double leadOutLength;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            if (useAlternativeSettings)
            {
                _ = configuration.AlternativeLeadSettings.OuterLeadInLength;
                _ = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double leadOutArcLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutRadius, ref leadOutArcLength);
                    ResetLeadOut(leadPoint);
                }
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (acrossTransition)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(precedingLine, edgeLine))
                {
                    return false;
                }
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, requireOnFirst: true, requireOnSecond: true);
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                if (!useAlternativeSettings && lengthsModified)
                {
                    double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutLength = cuttingOffset + MExtraOffsetDistance;
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double edgeAngle;
                double precedingAngle;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = edgeAngle + (onMove ? 90.0 : 180.0);
                double leadOutDirection = precedingAngle + (onMove ? 180.0 + 45.0 : 180.0);
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!(onMove ? LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes) : LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes)))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && acrossTransition && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    double curveBisectorAngle = transition.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref contourToReorder, ref transition, ref leadPoint, transitionIndex, originalObjectCount, curveBisectorAngle))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryUpdateBevelOuterLineLineLead(LineTool edgeLine, LineTool precedingLine, UnitPoint meetPoint, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, bool acrossTransition, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            if (useAlternativeSettings)
            {
                _ = configuration.AlternativeLeadSettings.OuterLeadInLength;
                _ = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double leadOutArcLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutRadius, ref leadOutArcLength);
                    ResetLeadOut(leadPoint);
                }
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (acrossTransition)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(precedingLine, edgeLine))
                {
                    return false;
                }
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, requireOnFirst: true, requireOnSecond: true);
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                if (!useAlternativeSettings && lengthsModified)
                {
                    double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutLength = cuttingOffset + MExtraOffsetDistance;
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double edgeAngle;
                double precedingAngle;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = edgeAngle + 90.0;
                double leadOutDirection = precedingAngle + 180.0 + 45.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadInDirection = edgeAngle - 90.0;
                    leadOutDirection = precedingAngle + 180.0 - 45.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceBevelOuterLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(precedingCurve, edgeLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: false) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                if (!useAlternativeSettings && lengthsModified)
                {
                    double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutLength = cuttingOffset + MExtraOffsetDistance;
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }

                _ = (LineTool)edgeLine.Clone();
                double edgeAngle;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                if (leadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadInDirection = edgeAngle + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                }
                if (leadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double lineAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                    }
                    double leadOutDirection = lineAngle - 45.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && allowRetry && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref contourToReorder, ref leadPoint, transitionIndex, originalObjectCount))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryUpdateBevelOuterLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, UnitPoint meetPoint, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(precedingCurve, edgeLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: false) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                if (!useAlternativeSettings && lengthsModified)
                {
                    double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutLength = cuttingOffset + MExtraOffsetDistance;
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }

                _ = (LineTool)edgeLine.Clone();
                double edgeAngle;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    edgeAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                if (leadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadInDirection = edgeAngle + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                }
                if (leadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double lineAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                        {
                            lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                        }
                        double outDirection = lineAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, outDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        lineAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                        {
                            lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                        }
                        double leadOutDirection = lineAngle - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
            }
            return placed;
        }

        private static bool TrySetBevelOuterCurveLineLead(CurveTool edgeCurve, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected, bool useAlternativeSettings, bool isUpdate)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(edgeCurve, precedingLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: true) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                if (!useAlternativeSettings && lengthsModified)
                {
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutLength = cuttingOffset + MExtraOffsetDistance;
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double precedingAngle;
                double leadOutDirection;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                }
                if (leadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double lineAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                    }
                    if (!isUpdate || leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                    {
                        double inDirection = lineAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, inDirection, isDegrees: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    else
                    {
                        lineAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                        {
                            lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                        }
                        double leadInDirection = lineAngle - 45.0;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                    }
                }
                if (leadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadOutDirection = precedingAngle + 180.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint, cuttingOffset);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && allowRetry && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref contourToReorder, ref leadPoint, transitionIndex, originalObjectCount))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceBevelOuterCurveCurveLead(CurveTool edgeCurve, CurveTool precedingCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double secondLeadOutLength = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (!allowRetry)
            {
                if (meetPoint != UnitPoint.Empty)
                {
                    leadPoint.LiloPointOnShape = meetPoint;
                    bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                    if (!useAlternativeSettings && lengthsModified)
                    {
                        leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                        leadOutLength = cuttingOffset + MExtraOffsetDistance;
                        if (configuration.IsLaserMachine)
                        {
                            ResetValues(ref leadOutLength, ref leadOutRadius, ref secondLeadOutLength);
                            ResetLeadOut(leadPoint);
                        }
                    }
                    else
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                    if (leadInLength == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double radialInAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                        {
                            radialInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                        }
                        double inDirection = radialInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, inDirection, isDegrees: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    if (leadOutLength == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double radialOutAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                        {
                            radialOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                        }
                        double outDirection = radialOutAngle - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, outDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                    if (!placed)
                    {
                        placed = false;
                        leadRejected = true;
                    }
                    if (validate && placed)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                        {
                            placed = true;
                        }
                        else
                        {
                            placed = false;
                            leadRejected = true;
                        }
                    }
                }
            }
            else
            {
                leadPoint.LiloPointOnShape = edgeCurve.CurveParam.ArcCenter;
                if (!useAlternativeSettings)
                {
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutLength = cuttingOffset + MExtraOffsetDistance;
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength, ref leadOutRadius, ref secondLeadOutLength);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double bisectorAngle = edgeCurve.CurveParam.GetCurveBisectorAngle();
                if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                {
                    bisectorAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                }
                if (leadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double leadInDirection = bisectorAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                }
                if (leadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double leadOutDirection = bisectorAngle - 45.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed)
                {
                    int edgeCurveIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(edgeCurve);
                    if (TryStartContourAtCornerArc(ref contourToReorder, ref edgeCurve, ref leadPoint, edgeCurveIndex, originalObjectCount, bisectorAngle))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryUpdateBevelOuterCurveLead(CurveTool curve, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double secondLeadOutLength = 0.0;
            bool placed;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (leadPoint.LiloPointOnShape.IsEmpty || leadPoint.LiloPointOnShape.IsNull || leadPoint.LiloPointOnShape.IsNaN || leadPoint.LiloPointOnShape.IsZero)
            {
                leadPoint.LiloPointOnShape = curve.CurveParam.ArcCenter;
            }
            if (!useAlternativeSettings)
            {
                leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                leadOutLength = cuttingOffset + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius, ref secondLeadOutLength);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }
            double bisectorAngle = curve.CurveParam.GetCurveBisectorAngle();
            if (!ArcHelper.IsCurveCenterPointInsideShape(contour, curve))
            {
                bisectorAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
            }
            if (leadInLength == 0.0)
            {
                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            else if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                double inDirection = bisectorAngle;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, inDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
            }
            else
            {
                double leadInDirection = bisectorAngle - 45.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadOutLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            else if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                double outDirection = bisectorAngle - 45.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, outDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
            }
            else
            {
                double leadOutDirection = bisectorAngle;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
            }
            placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
            if (!placed)
            {
                placed = false;
                leadRejected = true;
            }
            if (validate && placed)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                {
                    placed = true;
                }
                else
                {
                    placed = false;
                    leadRejected = true;
                }
            }
            return placed;
        }

        private static bool TryPlaceBevelOuterCircleLead(CircleTool circle, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            bool flag = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (!useAlternativeSettings && lengthsModified)
            {
                leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                leadOutLength = cuttingOffset + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength);
                }
            }
            else
            {
                leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }
            int probeAngle = -45;
            int angleStep = 45;
            int maxAttempts = 8;
            int attemptCount = 0;
            while (true)
            {
                if (attemptCount < maxAttempts)
                {
                    if (probeAngle == -45)
                    {
                        probeAngle = 315;
                    }
                    leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, probeAngle, isDegrees: true);
                    if (leadInLength == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        int leadInDirection = probeAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    if (leadOutLength == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double leadOutDirection = probeAngle - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    flag = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                    if (!flag)
                    {
                        flag = false;
                        leadRejected = true;
                    }
                    if (validate && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            leadRejected = true;
                        }
                    }
                    if (flag)
                    {
                        contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                        double endAngle = (probeAngle + 180.0) % 360.0;
                        CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, probeAngle, endAngle)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCW,
                            Bevel = BevelShapeHelper.CloneBevelParameters(circle.ShapeParam.Bevel)
                        };
                        CurveParameter shapeParam = curveParameter;
                        contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                        CurveParameter otherCurveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, endAngle, probeAngle)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCW,
                            Bevel = BevelShapeHelper.CloneBevelParameters(circle.ShapeParam.Bevel)
                        };
                        CurveParameter shapeParam2 = otherCurveParameter;
                        contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                        leadPoint.DrawObjects.Clear();
                        leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                        if (flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, leadPoint.Type, isOuterShape: true, hasPartialBevel: false, isPreview: false))
                        {
                            break;
                        }
                        if (probeAngle == 315)
                        {
                            probeAngle = -45;
                        }
                        probeAngle += angleStep;
                        contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(contour.CloseShapeParam.DrawingObjects);
                    }
                    else
                    {
                        if (probeAngle == 315)
                        {
                            probeAngle = -45;
                        }
                        probeAngle += angleStep;
                    }
                    attemptCount++;
                    continue;
                }
                return flag;
            }
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        private static bool TryUpdateBevelOuterCircleLead(CircleTool circle, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            bool placed;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (!useAlternativeSettings && lengthsModified)
            {
                leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                leadOutLength = cuttingOffset + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength);
                }
            }
            else
            {
                leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }
            double lineAngle;
            lineAngle = LineHelper.LineAngle(circle.CircleParam.CenterPoint, leadPoint.LiloPointOnShape);
            if (leadInLength == 0.0)
            {
                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            else
            {
                double leadInDirection = lineAngle;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
            }
            if (leadOutLength == 0.0)
            {
                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            else if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                double outDirection = lineAngle - 45.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, outDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
            }
            else
            {
                double leadOutDirection = lineAngle + 90.0 - 45.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
            }
            placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
            if (!placed)
            {
                placed = false;
                leadRejected = true;
            }
            if (validate && placed)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                {
                    placed = true;
                }
                else
                {
                    placed = false;
                    leadRejected = true;
                }
            }
            if (placed)
            {
                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                double endAngle = (lineAngle + 180.0) % 360.0;
                CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, lineAngle, endAngle)
                {
                    Direction = CommonEnums.EArc3PDirection.kCW,
                    Bevel = BevelShapeHelper.CloneBevelParameters(circle.ShapeParam.Bevel)
                };
                CurveParameter shapeParam = curveParameter;
                contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                CurveParameter otherCurveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, endAngle, lineAngle)
                {
                    Direction = CommonEnums.EArc3PDirection.kCW,
                    Bevel = BevelShapeHelper.CloneBevelParameters(circle.ShapeParam.Bevel)
                };
                CurveParameter shapeParam2 = otherCurveParameter;
                contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                if (!(_ = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, leadPoint.Type, isOuterShape: true, hasPartialBevel: false, isPreview: false)))
                {
                    if (lineAngle == 315.0)
                    {
                    }
                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(contour.CloseShapeParam.DrawingObjects);
                }
                UpdatePiercingHole(leadPoint, configuration);
                return true;
            }
            return placed;
        }

        private static bool TryPlaceBevelOuterEllipseLead(EllipseTool ellipse, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            bool flag = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (!useAlternativeSettings && lengthsModified)
            {
                leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                leadOutLength = cuttingOffset + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength);
                }
            }
            else
            {
                leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }

            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipse);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double length = (ellipse.EllipseParam.XRadius > ellipse.EllipseParam.YRadius) ? ellipse.EllipseParam.XRadius : ellipse.EllipseParam.YRadius;
            length += CommonConstants.MMScan;
            int probeAngle = -45;
            LineTool? ellipsePolyLineAtAngle;
            while (true)
            {
                if (probeAngle < 360)
                {
                    if (probeAngle == -45)
                    {
                        probeAngle = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipse.EllipseParam.CenterPoint, probeAngle);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int polyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
                        if (polyLineIndex != -1)
                        {
                            polyLineIndex = (polyLineIndex == 0) ? (list.Count - 1) : (polyLineIndex - 1);
                            drawObject = list[polyLineIndex];
                        }
                        leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint firstUnitPoint = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint = drawObject.ShapeParam.Points[1];
                        double lineAngle = LineHelper.LineAngle(firstUnitPoint, unitPoint);
                        if (leadInLength == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double leadInDirection = lineAngle + 90.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                            leadPoint.LeadInLength = leadInLength;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                        }
                        if (leadOutLength == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double leadOutDirection = lineAngle + 90.0 - 45.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                        }
                        flag = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint);
                        if (!flag)
                        {
                            flag = false;
                            leadRejected = true;
                        }
                        if (validate && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                leadRejected = true;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                        if (probeAngle == 315)
                        {
                            probeAngle = -45;
                        }
                    }
                    probeAngle += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> drawObjects = [];
            int lastPolyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
            drawObjects.Add(ellipsePolyLineAtAngle);
            if (lastPolyLineIndex != list.Count - 1)
            {
                drawObjects.AddRange(list.Skip(lastPolyLineIndex + 1));
            }
            if (lastPolyLineIndex > 0)
            {
                drawObjects.AddRange(list.Take(lastPolyLineIndex));
            }
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        public static bool GetBevelInnerCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, IReadOnlyList<IDrawObject> drawObjects, int objectIndex, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool canUseAlternativeLeadSettings, UnitPoint meetPoint)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentNullException.ThrowIfNull(drawObjects);
            IDrawObject drawObject = drawObjects[objectIndex];
            ArgumentNullException.ThrowIfNull(leadPoint);
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            _ = LeadHelper.MaterialThickness;
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType0);
            double leadInRadius = leadPoint.LeadInRadius;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadInLength = leadPoint.LeadInLength;
            double leadOutLength = leadPoint.LeadOutLength;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (!canUseAlternativeLeadSettings)
            {
                leadInRadius = 3.0 * num;
                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                leadOutLength = CommonConstants.MMScan;
                leadPoint.IsLeadOutAsArcSelected = false;
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadOutLength = leadOutLength;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius, ref leadOutLength);
                    ResetLeadOut(leadPoint);
                }
            }
            switch (drawObject)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
                        if (!meetPoint.IsEmpty)
                        {
                            leadPoint.LiloPointOnShape = meetPoint;
                        }
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double straightInAngle = shapeAngle + 90.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, straightInAngle, isDegrees: true);
                            leadPoint.LeadInLength = leadInLength;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutLength == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double straightOutAngle = shapeAngle + 90.0 - 45.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, straightOutAngle, isDegrees: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                        }
                        bool isStraightValid;
                        isStraightValid = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                        if (!isStraightValid)
                        {
                            isStraightValid = false;
                            leadRejected = true;
                        }
                        if (validate && isStraightValid)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                isStraightValid = true;
                            }
                            else
                            {
                                isStraightValid = false;
                                leadRejected = true;
                            }
                        }
                        if (isStraightValid)
                        {
                            ArgumentNullException.ThrowIfNull(contourToReorder);
                            contourToReorder.CloseShapeParam.DrawingObjects.RemoveAt(objectIndex);
                            LineParameter otherLineParameter = new(leadPoint.LiloPointOnShape, lineParameter.EndPoint)
                            {
                                Bevel = lineParameter.Bevel
                            };
                            LineParameter shapeParam3 = otherLineParameter;
                            LineParameter thirdLineParameter = new(lineParameter.StartPoint, leadPoint.LiloPointOnShape)
                            {
                                Bevel = lineParameter.Bevel
                            };
                            LineParameter shapeParam4 = thirdLineParameter;
                            contourToReorder.CloseShapeParam.DrawingObjects.Insert(objectIndex, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam3));
                            contourToReorder.CloseShapeParam.DrawingObjects.Insert(objectIndex, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam4));
                            List<IDrawObject> otherDrawObjects = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(objectIndex + 1)];
                            otherDrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(objectIndex + 1));
                            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                            if (!(isStraightValid = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: false, hasPartialBevel: false, isPreview: false)))
                            {
                                ArgumentNullException.ThrowIfNull(contour);
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                contour.CloseShapeParam.DrawingObjects.Clear();
                                contour.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                return isStraightValid;
                            }
                            UpdatePiercingHole(leadPoint, configuration);
                        }
                        return isStraightValid;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        double bisectorAngle = curveTool.CurveParam.GetCurveBisectorAngle();
                        UnitPoint liloPointOnShape = curveTool.CurveParam.ArcCenter;
                        if (!meetPoint.IsEmpty)
                        {
                            bisectorAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, meetPoint);
                            liloPointOnShape = meetPoint;
                        }
                        leadPoint.LiloPointOnShape = liloPointOnShape;
                        bool rejected = false;
                        ArgumentNullException.ThrowIfNull(contourToReorder);
                        if (!contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            bisectorAngle += 180.0;
                            rejected = true;
                        }
                        double arcDiameter = curveTool.CurveParam.Radius * 2.0;
                        if (!canUseAlternativeLeadSettings && arcDiameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                        {
                            _ = arcDiameter / 4.0;
                            leadInLength = 0.79 * arcDiameter;
                            leadPoint.LeadInLength = leadInLength;
                        }
                        bool needsFallback = true;
                        while (true)
                        {
                            if (leadInLength != 0.0)
                            {
                                double bisectorInAngle = bisectorAngle;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, bisectorInAngle, isDegrees: true);
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            }
                            else
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            if (contourToReorder.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) || !needsFallback)
                            {
                                break;
                            }
                            bisectorAngle += 180.0;
                            needsFallback = false;
                        }
                        if (leadOutLength == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double bisectorOutAngle = bisectorAngle - 45.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, bisectorOutAngle, isDegrees: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                        }
                        bool isBisectorValid;
                        isBisectorValid = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                        if (!isBisectorValid)
                        {
                            isBisectorValid = false;
                            leadRejected = true;
                        }
                        if (validate && isBisectorValid)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                isBisectorValid = true;
                            }
                            else
                            {
                                isBisectorValid = false;
                                leadRejected = true;
                            }
                        }
                        if (!isBisectorValid && objectIndex != drawObjects.Count - 1)
                        {
                            break;
                        }
                        if (rejected)
                        {
                        }
                        if (isBisectorValid)
                        {
                            bisectorAngle = curveTool.CurveParam.GetCurveBisectorAngle();
                            if (!meetPoint.IsEmpty)
                            {
                                bisectorAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, meetPoint);
                            }
                            contourToReorder.CloseShapeParam.DrawingObjects.RemoveAt(objectIndex);
                            CurveParameter otherCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, bisectorAngle, curveTool.CurveParam.EndAngle)
                            {
                                Direction = curveTool.CurveParam.Direction,
                                IsGenerated = curveTool.CurveParam.IsGenerated,
                                IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                IsLastCut = curveTool.CurveParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter otherShapeParam = otherCurveParameter;
                            double cAxisStartAngle = 0.0;
                            if (otherShapeParam.Bevel != null)
                            {
                                cAxisStartAngle = otherShapeParam.Bevel.CAxisEndAngle - otherShapeParam.SweepAngle;
                                otherShapeParam.Bevel.CAxisStartAngle = cAxisStartAngle;
                            }
                            contourToReorder.CloseShapeParam.DrawingObjects.Insert(objectIndex, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam));
                            CurveParameter thirdCurveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, bisectorAngle)
                            {
                                Direction = curveTool.CurveParam.Direction,
                                IsGenerated = curveTool.CurveParam.IsGenerated,
                                IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                IsLastCut = curveTool.CurveParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter thirdShapeParam = thirdCurveParameter;
                            if (thirdShapeParam.Bevel != null)
                            {
                                thirdShapeParam.Bevel.CAxisEndAngle = cAxisStartAngle;
                            }
                            contourToReorder.CloseShapeParam.DrawingObjects.Insert(objectIndex, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdShapeParam));
                            List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(objectIndex + 1)];
                            list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(objectIndex + 1));
                            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(list);
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                            if (!(isBisectorValid = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: false, hasPartialBevel: false, isPreview: false)))
                            {
                                ArgumentNullException.ThrowIfNull(contour);
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                contour.CloseShapeParam.DrawingObjects.Clear();
                                contour.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                return isBisectorValid;
                            }
                            UpdatePiercingHole(leadPoint, configuration);
                        }
                        return isBisectorValid;
                    }
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    {
                        EllipseTool ellipseTool = ellipse;
                        List<IDrawObject> thirdDrawObjects = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                        thirdDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(thirdDrawObjects, CommonEnums.EArc3PDirection.kCCW);
                        double length = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                        length += CommonConstants.MMScan;
                        for (int j = -45; j < 360; j += 45)
                        {
                            if (j == -45)
                            {
                                j = 315;
                            }
                            LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(thirdDrawObjects, length, ellipseTool.EllipseParam.CenterPoint, j);
                            if (ellipsePolyLineAtAngle == null)
                            {
                                continue;
                            }
                            IDrawObject drawObject2 = ellipsePolyLineAtAngle;
                            int polyLineIndex = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                            if (polyLineIndex != -1)
                            {
                                polyLineIndex = (polyLineIndex == 0) ? (thirdDrawObjects.Count - 1) : (polyLineIndex - 1);
                                drawObject2 = thirdDrawObjects[polyLineIndex];
                            }
                            leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                            _ = ShapeHelper.GetShapeAngle(drawObject2);
                            if (leadInLength == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                int polyInAngle = j;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, polyInAngle, isDegrees: true);
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            }
                            if (leadOutLength == 0.0)
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double polyOutAngle = j - 45.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, polyOutAngle, isDegrees: true);
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            }
                            bool isPolyValid;
                            isPolyValid = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                            if (!isPolyValid)
                            {
                                isPolyValid = false;
                                leadRejected = true;
                            }
                            if (validate && isPolyValid)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                                {
                                    isPolyValid = true;
                                }
                                else
                                {
                                    isPolyValid = false;
                                    leadRejected = true;
                                }
                            }
                            if (!isPolyValid)
                            {
                                continue;
                            }
                            List<IDrawObject> fourthDrawObjects = [];
                            int lastPolyLineIndex = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                            fourthDrawObjects.Add(ellipsePolyLineAtAngle);
                            if (lastPolyLineIndex != thirdDrawObjects.Count - 1)
                            {
                                fourthDrawObjects.AddRange(thirdDrawObjects.Skip(lastPolyLineIndex + 1));
                            }
                            if (lastPolyLineIndex > 0)
                            {
                                fourthDrawObjects.AddRange(thirdDrawObjects.Take(lastPolyLineIndex));
                            }
                            ArgumentNullException.ThrowIfNull(contourToReorder);
                            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(fourthDrawObjects);
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                            if (!(isPolyValid = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: false, hasPartialBevel: false, isPreview: false)))
                            {
                                if (j == 315)
                                {
                                    j = -45;
                                }
                                ArgumentNullException.ThrowIfNull(contour);
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(contour.CloseShapeParam.DrawingObjects);
                                continue;
                            }
                            UpdatePiercingHole(leadPoint, configuration);
                            if (j == 315)
                            {
                            }
                            return isPolyValid;
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        double circleDiameter = circleParameter.Radius * 2.0;
                        if (!canUseAlternativeLeadSettings)
                        {
                            if (circleDiameter.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                _ = circleDiameter / 4.0;
                                leadInLength = 0.79 * circleDiameter;
                                leadPoint.LeadInLength = leadInLength;
                            }
                            if (configuration.IsLaserMachine && circleDiameter <= 3.0 * CommonConstants.MMScan)
                            {
                                leadInRadius = circleParameter.Radius / 2.0;
                                leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                            }
                        }
                        double startAngle = -45.0;
                        int angleStep = 45;
                        int maxAttempts = 8;
                        if (!meetPoint.IsEmpty)
                        {
                            maxAttempts = 1;
                            startAngle = LineHelper.LineAngle(circleParameter.CenterPoint, meetPoint);
                        }
                        for (int i = 0; i < maxAttempts; i++)
                        {
                            if (startAngle == -45.0)
                            {
                                startAngle = 315.0;
                            }
                            leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, startAngle, isDegrees: true);
                            if (leadInLength == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double leadInDirection = startAngle + 180.0;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            }
                            if (leadOutLength == 0.0)
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double leadOutDirection = startAngle + 180.0 - 45.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            }
                            bool flag;
                            flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, allowIntersection: true);
                            if (!flag)
                            {
                                flag = false;
                                leadRejected = true;
                            }
                            if (validate && flag)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                                {
                                    flag = true;
                                }
                                else
                                {
                                    flag = false;
                                    leadRejected = true;
                                }
                            }
                            if (!flag && startAngle != 315.0)
                            {
                                continue;
                            }
                            ArgumentNullException.ThrowIfNull(contourToReorder);
                            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                            double endAngle = (startAngle + 180.0) % 360.0;
                            CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, startAngle, endAngle)
                            {
                                Direction = CommonEnums.EArc3PDirection.kCCW,
                                IsGenerated = circleParameter.IsGenerated,
                                IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                Bevel = circleParameter.Bevel,
                                IsLastCut = circleParameter.IsLastCut,
                                CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter shapeParam = curveParameter;
                            contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                            CurveParameter fourthCurveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, endAngle, startAngle)
                            {
                                Direction = CommonEnums.EArc3PDirection.kCCW,
                                IsGenerated = circleParameter.IsGenerated,
                                IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                Bevel = circleParameter.Bevel,
                                IsLastCut = circleParameter.IsLastCut,
                                CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter shapeParam2 = fourthCurveParameter;
                            contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                            if (flag)
                            {
                                if (!(flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: false, hasPartialBevel: false, isPreview: false)))
                                {
                                    if (startAngle == 315.0)
                                    {
                                        startAngle = -45.0;
                                    }
                                    startAngle += angleStep;
                                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                    ArgumentNullException.ThrowIfNull(contour);
                                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(contour.CloseShapeParam.DrawingObjects);
                                    continue;
                                }
                                UpdatePiercingHole(leadPoint, configuration);
                            }
                            return flag;
                        }
                        break;
                    }
            }
            return false;
        }

        public static bool GetBevelInnerCloseShapeLeadPointUsingFormulas(BevelCuttingType bevelCuttingType0, IReadOnlyList<IDrawObject> drawObjects, int thirdDrawObjectIndex, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool checkIntersections, ref bool leadRejected)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            ArgumentNullException.ThrowIfNull(contour);
            ArgumentNullException.ThrowIfNull(contourToReorder);
            ArgumentNullException.ThrowIfNull(nestedShapes);
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentNullException.ThrowIfNull(leadPoint);
            if (thirdDrawObjectIndex < 0 || thirdDrawObjectIndex >= drawObjects.Count)
            {
                return false;
            }

            IDrawObject? drawObject2 = drawObjects.FirstOrDefault(drawObject9 => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject2, bevelCuttingType0);
            int previousIndex = ShapeHelper.GetPreviousIndex(thirdDrawObjectIndex, drawObjects.Count);
            int nextIndex = ShapeHelper.GetNextIndex(thirdDrawObjectIndex, drawObjects.Count);
            IDrawObject drawObject = drawObjects[previousIndex];
            IDrawObject otherDrawObject = drawObjects[thirdDrawObjectIndex];
            IDrawObject thirdDrawObject = drawObjects[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool placed = false;
            UnitPoint startPoint = ShapeHelper.GetStartPoint(otherDrawObject);
            if (otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                if (!IsShapeEndpointAt(checkStart: false, connectionTolerance, startPoint, drawObject))
                {
                    IDrawObject fourthDrawObject = otherDrawObject;
                    otherDrawObject = thirdDrawObject;
                    drawObject = fourthDrawObject;
                    startPoint = ShapeHelper.GetStartPoint(otherDrawObject);
                }
            }
            switch (otherDrawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    switch (drawObject)
                    {
                        case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                            {
                                bool firstLeadValid = true;
                                if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject nextObject = GetNextObject(otherDrawObject, drawObjects);
                                    if (nextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        firstLeadValid = false;
                                        if (!(placed = TryPlaceFormulaInnerLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref checkIntersections, ref leadRejected)))
                                        {
                                            firstLeadValid = true;
                                        }
                                    }
                                }
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject previousObject = GetPreviousObject(drawObject, drawObjects);
                                    if (previousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        firstLeadValid = false;
                                        if (!(placed = TrySetFormulaInnerCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref checkIntersections, ref leadRejected, isUpdate: false)))
                                        {
                                            firstLeadValid = true;
                                        }
                                    }
                                }
                                if (firstLeadValid)
                                {
                                    placed = TryPlaceFormulaInnerCurveCurveLead(curve, curve2, startPoint, contour, nestedShapes, configuration, ref leadPoint, ref checkIntersections, ref leadRejected);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            {
                                bool secondLeadValid = true;
                                if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject otherNextObject = GetNextObject(otherDrawObject, drawObjects);
                                    if (otherNextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        secondLeadValid = false;
                                        if (!(placed = TryPlaceInnerLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref checkIntersections, ref leadRejected, useFormula: true)))
                                        {
                                            secondLeadValid = true;
                                        }
                                    }
                                    if (otherNextObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                    {
                                        secondLeadValid = false;
                                        if (!(placed = TrySetFormulaInnerCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref checkIntersections, ref leadRejected, isUpdate: false)))
                                        {
                                            secondLeadValid = true;
                                        }
                                    }
                                }
                                if (secondLeadValid)
                                {
                                    placed = TrySetFormulaInnerCurveLineLead(curve, previousEdgeLine, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: false, ref checkIntersections, ref leadRejected, isUpdate: false);
                                }
                                break;
                            }
                        default:
                            break;
                    }
                    break;
                case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                    switch (drawObject)
                    {
                        case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                            {
                                bool thirdLeadValid = true;
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject otherPreviousObject = GetPreviousObject(drawObject, drawObjects);
                                    if (otherPreviousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        thirdLeadValid = false;
                                        if (!(placed = TryPlaceInnerLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref checkIntersections, ref leadRejected, useFormula: true)))
                                        {
                                            thirdLeadValid = true;
                                        }
                                    }
                                    if (otherPreviousObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                    {
                                        thirdLeadValid = false;
                                        if (!(placed = TryPlaceFormulaInnerLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: true, ref checkIntersections, ref leadRejected)))
                                        {
                                            thirdLeadValid = true;
                                        }
                                    }
                                }
                                if (thirdLeadValid)
                                {
                                    placed = TryPlaceFormulaInnerLineCurveLead(leadEdgeLine, curve3, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, allowRetry: false, ref checkIntersections, ref leadRejected);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            placed = TryPlaceInnerLineLineLead(leadEdgeLine, previousEdgeLine, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: false, ref checkIntersections, ref leadRejected, useFormula: true);
                            break;
                        default:
                            break;
                    }
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    placed = TryPlaceFormulaInnerCircleLead(circle, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref checkIntersections, ref leadRejected);
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    placed = TryPlaceFormulaInnerEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref checkIntersections, ref leadRejected);
                    break;
                default:
                    break;
            }
            if (placed && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                int num = -1;
                num = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(num)];
                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(list);
                if (!(placed = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: false, hasPartialBevel: false, isPreview: false)))
                {
                    RestoreSavedEdgeEndpoints(drawObjects);
                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    contour.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    return placed;
                }
            }
            if (placed)
            {
                UpdatePiercingHole(leadPoint, configuration);
            }
            return placed;
        }

        private static bool TryPlaceFormulaInnerLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected)
        {
            double leadInLength;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(precedingCurve, edgeLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: false) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
                bool rejected = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    rejected = true;
                }
                if (lengthsModified)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.LineArc, cuttingOffset, MExtraOffsetDistance, edgeLine, precedingCurve, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    leadInLength = leadFormulaOutput.LeadIn.Length;
                    leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                    if (rejected)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(precedingCurve);
                        _ = GetExtraOffsetDistance(precedingCurve, transitType);
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        _ = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                }

                _ = (LineTool)edgeLine.Clone();
                double lineAngle;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                leadInDirection = lineAngle + 90.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, atStart: false);
                    double leadOutAngle = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                    double leadOutDirection = leadOutAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && allowRetry && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref contourToReorder, ref leadPoint, transitionIndex, originalObjectCount))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryUpdateFormulaInnerLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected)
        {
            double leadInLength;
            double leadLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(precedingCurve, edgeLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: false) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                double leadSize = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
                bool rejected = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    rejected = true;
                }
                if (lengthsModified)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.LineArc, leadSize, MExtraOffsetDistance, edgeLine, precedingCurve, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    leadInLength = leadFormulaOutput.LeadIn.Length;
                    _ = leadFormulaOutput.LeadOut.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                    if (rejected)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(precedingCurve);
                        double extraOffsetDistance = GetExtraOffsetDistance(precedingCurve, transitType);
                        _ = leadSize + extraOffsetDistance;
                    }
                }
                else
                {
                    leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        _ = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                        _ = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        leadLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                    leadOutLength = leadLength;
                }
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                double lineAngle;
                double leadInDirection;
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                leadInDirection = lineAngle + 90.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                if (leadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, atStart: false);
                    double leadOutAngle = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                    double leadOutDirection = leadOutAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && allowRetry && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref contourToReorder, ref leadPoint, transitionIndex, originalObjectCount))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TrySetFormulaInnerCurveLineLead(CurveTool edgeCurve, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected, bool isUpdate)
        {
            double leadInLength = 0.0;
            double leadOutLength;
            double leadInRadius = 0.0;
            double arcLeadInLength = 0.0;
            double leadOutRadius = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(edgeCurve, precedingLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: true) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                double leadSize = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
                bool rejected = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                {
                    rejected = true;
                }
                if (lengthsModified)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcLine, leadSize, MExtraOffsetDistance, edgeCurve, precedingLine, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    arcLeadInLength = leadFormulaOutput.LeadIn.Length;
                    leadInRadius = leadFormulaOutput.LeadIn.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                    if (rejected)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(edgeCurve);
                        double extraOffsetDistance = GetExtraOffsetDistance(edgeCurve, transitType);
                        leadInLength = (2.0 * leadSize) + extraOffsetDistance;
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        arcLeadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double lineAngle;
                double leadOutDirection;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                }
                if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(edgeCurve, atStart: true);
                    double leadInAngle = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                    double leadInDirection = leadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                leadOutDirection = lineAngle + 90.0 + 45.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!(isUpdate ? LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes) : LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes)))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
                if (placed && allowRetry && transitionCurve is { } transition)
                {
                    int transitionIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref contourToReorder, ref leadPoint, transitionIndex, originalObjectCount))
                    {
                        placed = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceFormulaInnerCurveCurveLead(CurveTool edgeCurve, CurveTool precedingCurve, UnitPoint meetPoint, CloseShapeTool contour, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected)
        {
            double leadInRadius = 0.0;
            double leadInLength = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                if (TryCopyModifiedState(leadPoint, MOldLeadPoint))
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcArc, LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false), MExtraOffsetDistance, edgeCurve, precedingCurve, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    leadInRadius = leadFormulaOutput.LeadIn.Radius;
                    leadInLength = leadFormulaOutput.LeadIn.Length;
                    leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                        leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    else if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                }
                if (leadInLength != 0.0 && leadInRadius != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(edgeCurve, atStart: true);
                    double leadInAngle = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                    double leadInDirection = leadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, atStart: false);
                    double leadOutAngle = lineSegmentFragmentFromCurve2.LineParam.Angle + 90.0 - 45.0;
                    double leadOutDirection = leadOutAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryUpdateFormulaInnerCurveCurveLead(CurveTool edgeCurve, CurveTool precedingCurve, UnitPoint meetPoint, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected)
        {
            double leadInRadius = 0.0;
            double arcLeadInLength = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (meetPoint != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = meetPoint;
                if (TryCopyModifiedState(leadPoint, MOldLeadPoint))
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcArc, LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false), MExtraOffsetDistance, edgeCurve, precedingCurve, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    leadInRadius = leadFormulaOutput.LeadIn.Radius;
                    arcLeadInLength = leadFormulaOutput.LeadIn.Length;
                    leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                        arcLeadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    else if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        arcLeadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                    }
                }
                if (arcLeadInLength != 0.0 && leadInRadius != 0.0)
                {
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, atStart: false);
                        double outLineAngle = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                        double outDirection = outLineAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, outDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, atStart: true);
                        double inLineAngle = lineSegmentFragmentFromCurve2.LineParam.Angle + 90.0;
                        double secondOutDirection = inLineAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, secondOutDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
                    }
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        LineTool lineSegmentFragmentFromCurve3 = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, atStart: false);
                        double thirdLineAngle = lineSegmentFragmentFromCurve3.LineParam.Angle + 90.0 - 45.0;
                        double thirdOutDirection = thirdLineAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, thirdOutDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        LineTool lineSegmentFragmentFromCurve4 = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, atStart: false);
                        double fourthOutDirection = lineSegmentFragmentFromCurve4.LineParam.Angle + 45.0;
                        double leadOutDirection = fourthOutDirection;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
                    }
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
            }
            return placed;
        }

        private static bool TryPlaceFormulaInnerCircleLead(CircleTool circle, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected)
        {
            double leadInRadius = 0.0;
            double leadInLength;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            if (lengthsModified)
            {
                LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.Circle, cuttingOffset, MExtraOffsetDistance, circle, null, isOuter: false, configuration.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                leadInLength = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                leadOutLength = leadFormulaOutput.LeadOut.Length;
                CircleParameter circleParameter = (CircleParameter)circle.ShapeParam;
                double circleDiameter = circleParameter.Radius * 2.0;
                if (configuration.IsLaserMachine && circleDiameter <= 3.0 * CommonConstants.MMScan)
                {
                    leadInRadius = circleParameter.Radius / 2.0;
                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                }
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }
            int probeAngle = -45;
            int angleStep = 45;
            int maxAttempts = 8;
            int attemptCount = 0;
            while (true)
            {
                if (attemptCount < maxAttempts)
                {
                    if (probeAngle == -45)
                    {
                        probeAngle = 315;
                    }
                    leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, probeAngle, isDegrees: true);
                    if (leadInLength != 0.0 && leadInRadius != 0.0)
                    {
                        int leadInDirection = probeAngle + 180;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    else
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                    {
                        double leadOutDirection = probeAngle + 180 - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                    if (!flag)
                    {
                        flag = false;
                        leadRejected = true;
                    }
                    if (validate && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            leadRejected = true;
                        }
                    }
                    if (flag)
                    {
                        contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                        double endAngle = (probeAngle + 180.0) % 360.0;
                        CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, probeAngle, endAngle)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCCW,
                            IsGenerated = circle.CircleParam.IsGenerated,
                            IsConvertedToNormal = circle.CircleParam.IsConvertedToNormal,
                            Bevel = circle.CircleParam.Bevel,
                            IsLastCut = circle.CircleParam.IsLastCut,
                            CutEdgeNotCutEdgeInfo = circle.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                        };
                        CurveParameter shapeParam = curveParameter;
                        contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                        CurveParameter otherCurveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, endAngle, probeAngle)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCCW,
                            IsGenerated = circle.CircleParam.IsGenerated,
                            IsConvertedToNormal = circle.CircleParam.IsConvertedToNormal,
                            Bevel = circle.CircleParam.Bevel,
                            IsLastCut = circle.CircleParam.IsLastCut,
                            CutEdgeNotCutEdgeInfo = circle.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                        };
                        CurveParameter shapeParam2 = otherCurveParameter;
                        contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                        leadPoint.DrawObjects.Clear();
                        leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                        if (flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, leadPoint.Type, isOuterShape: false, hasPartialBevel: false, isPreview: false))
                        {
                            break;
                        }
                        if (probeAngle == 315)
                        {
                            probeAngle = -45;
                        }
                        probeAngle += angleStep;
                        contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(contour.CloseShapeParam.DrawingObjects);
                    }
                    else
                    {
                        if (probeAngle == 315)
                        {
                            probeAngle = -45;
                        }
                        probeAngle += angleStep;
                    }
                    attemptCount++;
                    continue;
                }
                return flag;
            }
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        private static bool TryUpdateFormulaInnerCircleLead(CircleTool circle, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected)
        {
            double leadInRadius = 0.0;
            double leadInLength;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            if (lengthsModified)
            {
                LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.Circle, cuttingOffset, MExtraOffsetDistance, circle, null, isOuter: false, configuration.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                leadInLength = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                leadOutLength = leadFormulaOutput.LeadOut.Length;
                CircleParameter circleParameter = (CircleParameter)circle.ShapeParam;
                double circleDiameter = circleParameter.Radius * 2.0;
                if (configuration.IsLaserMachine && circleDiameter <= 3.0 * CommonConstants.MMScan)
                {
                    leadInRadius = circleParameter.Radius / 2.0;
                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                }
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }
            double lineAngle;
            lineAngle = LineHelper.LineAngle(circle.CircleParam.CenterPoint, leadPoint.LiloPointOnShape);
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                double leadInDirection = lineAngle + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
            }
            else
            {
                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
            {
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    double outDirection = lineAngle + 180.0 - 45.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, outDirection, isDegrees: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                else
                {
                    double leadOutDirection = lineAngle - 180.0 + 45.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
                }
            }
            else
            {
                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
            if (!placed)
            {
                placed = false;
                leadRejected = true;
            }
            if (validate && placed)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                {
                    placed = true;
                }
                else
                {
                    placed = false;
                    leadRejected = true;
                }
            }
            if (placed)
            {
                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                double endAngle = (lineAngle + 180.0) % 360.0;
                CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, lineAngle, endAngle)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW,
                    IsGenerated = circle.CircleParam.IsGenerated,
                    IsConvertedToNormal = circle.CircleParam.IsConvertedToNormal,
                    Bevel = circle.CircleParam.Bevel,
                    IsLastCut = circle.CircleParam.IsLastCut,
                    CutEdgeNotCutEdgeInfo = circle.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter shapeParam = curveParameter;
                contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                CurveParameter otherCurveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, endAngle, lineAngle)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW,
                    IsGenerated = circle.CircleParam.IsGenerated,
                    IsConvertedToNormal = circle.CircleParam.IsConvertedToNormal,
                    Bevel = circle.CircleParam.Bevel,
                    IsLastCut = circle.CircleParam.IsLastCut,
                    CutEdgeNotCutEdgeInfo = circle.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter shapeParam2 = otherCurveParameter;
                contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                return placed;
            }
            return placed;
        }

        private static bool TryPlaceFormulaInnerEllipseLead(EllipseTool ellipse, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected)
        {
            double leadInRadius = 0.0;
            double leadInLength;
            double leadOutRadius = 0.0;
            double leadOutLength;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: false);
            if (lengthsModified)
            {
                LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.Ellipse, cuttingOffset, MExtraOffsetDistance, ellipse, null, isOuter: false, configuration.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                leadInLength = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                leadOutLength = leadFormulaOutput.LeadOut.Length;
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }

            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipse);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double length = (ellipse.EllipseParam.XRadius > ellipse.EllipseParam.YRadius) ? ellipse.EllipseParam.XRadius : ellipse.EllipseParam.YRadius;
            length += CommonConstants.MMScan;
            int probeAngle = -45;
            LineTool? ellipsePolyLineAtAngle;
            while (true)
            {
                if (probeAngle < 360)
                {
                    if (probeAngle == -45)
                    {
                        probeAngle = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipse.EllipseParam.CenterPoint, probeAngle);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int polyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
                        if (polyLineIndex != -1)
                        {
                            polyLineIndex = (polyLineIndex == 0) ? (list.Count - 1) : (polyLineIndex - 1);
                            drawObject = list[polyLineIndex];
                        }
                        leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint firstUnitPoint = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint = drawObject.ShapeParam.Points[1];
                        _ = LineHelper.LineAngle(firstUnitPoint, unitPoint);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            int leadInDirection = probeAngle + 180;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                            leadPoint.LeadInLength = leadInLength;
                            leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                        {
                            double leadOutDirection = probeAngle + 180 - 45.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, allowIntersection: true);
                        if (!flag)
                        {
                            flag = false;
                            leadRejected = true;
                        }
                        if (validate && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                leadRejected = true;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                        if (probeAngle == 315)
                        {
                            probeAngle = -45;
                        }
                    }
                    probeAngle += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> drawObjects = [];
            int lastPolyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
            drawObjects.Add(ellipsePolyLineAtAngle);
            if (lastPolyLineIndex != list.Count - 1)
            {
                drawObjects.AddRange(list.Skip(lastPolyLineIndex + 1));
            }
            if (lastPolyLineIndex > 0)
            {
                drawObjects.AddRange(list.Take(lastPolyLineIndex));
            }
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        internal static bool TryApplyLeadBevels(LeadPoint leadPoint)
        {
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            if (drawObject == null)
            {
                return false;
            }
            IDrawObject otherDrawObject = leadPoint.DrawObjects.Last();
            if (otherDrawObject == null)
            {
                return false;
            }
            IDrawObject? leadOutShape = LeadHelper.CreateLeadOutShape(leadPoint, isLeadOut: true);
            if (leadOutShape == null)
            {
                return false;
            }
            IDrawObject? otherLeadOutShape = LeadHelper.CreateLeadOutShape(leadPoint, isLeadOut: false);
            if (otherLeadOutShape == null)
            {
                return false;
            }
            IBevel? leadInBevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel);
            leadOutShape.ShapeParam.Bevel = leadInBevel;
            if (leadInBevel != null)
            {
                leadPoint.LeadInCAxisStartAngle = leadInBevel.CAxisStartAngle;
                leadPoint.LeadInCAxisEndAngle = leadInBevel.CAxisStartAngle;
            }
            IBevel? leadOutBevel = BevelShapeHelper.CloneBevelParameters(otherDrawObject.ShapeParam.Bevel);
            otherLeadOutShape.ShapeParam.Bevel = leadOutBevel;
            if (leadOutBevel != null)
            {
                leadPoint.LeadOutCAxisStartAngle = leadOutBevel.CAxisEndAngle;
                leadPoint.LeadOutCAxisEndAngle = leadOutBevel.CAxisEndAngle;
            }
            return true;
        }

        internal static void ResetLeadOut(LeadPoint? leadPoint, double leadOutRadius = 0.0, double leadOutLength = 0.0)
        {
            if (leadPoint != null)
            {
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutPoint = leadPoint.IsLiloPointOnShapeDifferent ? leadPoint.LoPointOnShape : leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LeadOutPoint;
            }
        }

        internal static void ResetValues(ref double leadOutLength, double length = 0.0)
        {
            leadOutLength = length;
        }

        internal static void ResetValues(ref double value, ref double secondValue, double resetValue = 0.0)
        {
            value = resetValue;
            secondValue = resetValue;
        }

        internal static void ResetValues(ref double value, ref double leadOutRadius, ref double secondValue, double resetValue = 0.0)
        {
            value = resetValue;
            leadOutRadius = resetValue;
            secondValue = resetValue;
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint, Configuration configuration)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                configuration ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }

        private static void SaveEdgeEndpoints(LineTool edgeLine, LineTool precedingLine)
        {
            leadEdgePair = new LeadEdgePair
            {
                LeadEdge2 = new LeadEdge
                {
                    EdgeLine = edgeLine,
                    StartPoint = edgeLine.LineParam.StartPoint,
                    Point = edgeLine.LineParam.EndPoint
                },
                LeadEdge3 = new LeadEdge
                {
                    EdgeLine = precedingLine,
                    StartPoint = precedingLine.LineParam.StartPoint,
                    Point = precedingLine.LineParam.EndPoint
                }
            };
        }

        private static void SaveEdgeEndpoints(LineTool edgeLine, CurveTool precedingCurve)
        {
            leadEdgePair = new LeadEdgePair
            {
                LeadEdge2 = new LeadEdge
                {
                    EdgeLine = edgeLine,
                    StartPoint = edgeLine.LineParam.StartPoint,
                    Point = edgeLine.LineParam.EndPoint
                },
                LeadEdge3 = new LeadEdge
                {
                    EdgeLine = precedingCurve,
                    StartPoint = precedingCurve.CurveParam.StartPoint,
                    Point = precedingCurve.CurveParam.EndPoint
                }
            };
        }

        private static void SaveEdgeEndpoints(CurveTool edgeCurve, LineTool precedingLine)
        {
            leadEdgePair = new LeadEdgePair
            {
                LeadEdge2 = new LeadEdge
                {
                    EdgeLine = edgeCurve,
                    StartPoint = edgeCurve.CurveParam.StartPoint,
                    Point = edgeCurve.CurveParam.EndPoint
                },
                LeadEdge3 = new LeadEdge
                {
                    EdgeLine = precedingLine,
                    StartPoint = precedingLine.LineParam.StartPoint,
                    Point = precedingLine.LineParam.EndPoint
                }
            };
        }

        private static void RestoreSavedEdgeEndpoints(IReadOnlyList<IDrawObject> drawObjects)
        {
            if (leadEdgePair != null && !drawObjects.IsNullOrEmpty())
            {
                RestoreEdgeEndpoints(leadEdgePair.LeadEdge2);
                RestoreEdgeEndpoints(leadEdgePair.LeadEdge3);
                ClearSavedEdgeEndpoints();
            }
        }

        private static void RestoreEdgeEndpoints(LeadEdge? leadEdge)
        {
            if (leadEdge != null)
            {
                if (leadEdge.EdgeLine.ObjectType == CommonEnums.EShape.Line)
                {
                    LineParameter lineParameter = leadEdge.EdgeLine.ShapeParam as LineParameter
                        ?? throw new InvalidOperationException();
                    lineParameter.StartPoint = leadEdge.StartPoint;
                    lineParameter.EndPoint = leadEdge.Point;
                }
                else if (leadEdge.EdgeLine.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveParameter curveParameter = leadEdge.EdgeLine.ShapeParam as CurveParameter
                        ?? throw new InvalidOperationException();
                    curveParameter.StartPoint = leadEdge.StartPoint;
                    curveParameter.EndPoint = leadEdge.Point;
                }
            }
        }

        private static void ClearSavedEdgeEndpoints()
        {
            leadEdgePair = null;
        }

        private static bool TryUpdateOuterCurveLineLead(CurveTool edgeCurve, LineTool precedingLine, UnitPoint meetPoint, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, bool allowRetry, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength = 0.0;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double leadOutArcLength = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                leadOutArcLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (allowRetry)
            {
                UnitPoint firstUnitPoint = UnitPoint.Empty;
                UnitPoint secondUnitPoint = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(edgeCurve, precedingLine, ref firstUnitPoint, ref secondUnitPoint, nearLineEnd: true) == 0)
                {
                    return false;
                }
                meetPoint = firstUnitPoint;
            }
            if (meetPoint != UnitPoint.Empty)
            {
                double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                leadPoint.LiloPointOnShape = meetPoint;
                bool lengthsModified = TryCopyModifiedState(leadPoint, MOldLeadPoint);
                bool rejected = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                {
                    rejected = true;
                }
                if (!useAlternativeSettings && lengthsModified && !leadPoint.IsModified)
                {
                    num = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadInRadius = edgeCurve.CurveParam.Radius;
                    leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                    if (rejected)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(edgeCurve);
                        double extraOffsetDistance = GetExtraOffsetDistance(edgeCurve, transitType);
                        leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance;
                    }
                    if (configuration.IsLaserMachine)
                    {
                        ResetValues(ref leadOutLength, ref leadOutRadius, ref leadOutArcLength);
                        ResetLeadOut(leadPoint);
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc && leadPoint.IsLeadInAsArcSelected)
                    {
                        num = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        num = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                        leadInRadius = edgeCurve.CurveParam.Radius;
                    }
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc && leadPoint.IsLeadOutAsArcSelected)
                    {
                        num = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                    }
                    else
                    {
                        leadOutLength = leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                    }
                }
                double precedingAngle;
                double leadOutDirection;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (allowRetry)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                }
                else
                {
                    if (allowRetry)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    precedingAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                }
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    double radialAngle;
                    radialAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                    {
                        radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                    }
                    if (rejected)
                    {
                        leadPoint.IsLeadInAsArcSelected = false;
                        double leadInDirection = radialAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, isDegrees: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    else
                    {
                        double leadInSweep = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle), leadInRadius, isRounded: false);
                        double leadInAngle = radialAngle - leadInSweep + 180.0;
                        if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            leadInAngle = Math.Abs(radialAngle + leadInSweep) + 180.0;
                        }
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = num;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInAngle;
                    }
                }
                else if (rejected)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                leadOutDirection = precedingAngle + 180.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, isDegrees: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(contour, leadInLength, leadOutLength, leadInRadius, leadOutRadius, ref leadPoint, cuttingOffset);
                if (!placed)
                {
                    placed = false;
                    leadRejected = true;
                }
                if (validate && placed)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                    {
                        placed = true;
                    }
                    else
                    {
                        placed = false;
                        leadRejected = true;
                    }
                }
            }
            return placed;
        }

        public static void GetLeadInOutObjectValuesFromOldLeadPoint(LeadPoint leadPoint, IReadOnlyList<IDrawObject> drawObjects, ref double leadInRadius, ref double leadInLength, ref double firstLineLength, ref double leadInAngle, ref double leadOutRadius, ref double firstLeadOutLength, ref double secondLeadOutLength, ref double leadOutAngle)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            if (leadPoint.LeadInObject != null)
            {
                switch (leadPoint.RequireLeadInObject().ObjectType)
                {
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter lineParameter = leadPoint.RequireLeadInObject().ShapeParam as LineParameter
                                ?? throw new InvalidOperationException();
                            firstLineLength = lineParameter.Length;
                            IDrawObject? drawObject = null;
                            ArgumentNullException.ThrowIfNull(drawObjects);
                            for (int i = 0; i < drawObjects.Count; i++)
                            {
                                bool flag = false;
                                IDrawObject otherDrawObject = drawObjects[i];
                                UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                                for (int j = 0; j < polylinePoints.Length - 1; j++)
                                {
                                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], leadPoint.LiloPointOnShape, 3.0))
                                    {
                                        drawObject = otherDrawObject;
                                        flag = true;
                                        break;
                                    }
                                }
                                if (flag)
                                {
                                    break;
                                }
                            }
                            if (drawObject != null && drawObject.ObjectType == CommonEnums.EShape.Line)
                            {
                                double angle = ((drawObject.ShapeParam as LineParameter)
                                    ?? throw new InvalidOperationException()).Angle;
                                double num = angle - lineParameter.Angle;
                                leadInAngle = num;
                            }
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = leadPoint.RequireLeadInObject().ShapeParam as ArcParameter
                                ?? throw new InvalidOperationException();
                            double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                            leadInRadius = arcParameter.Radius;
                            leadInLength = arcLenght;
                            break;
                        }
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                        CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                        CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                        CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
            }
            if (leadPoint.LeadOutObject == null)
            {
                return;
            }
            switch (leadPoint.RequireLeadOutObject().ObjectType)
            {
                case CommonEnums.EShape.Line:
                    {
                        LineParameter otherLineParameter = leadPoint.RequireLeadOutObject().ShapeParam as LineParameter
                            ?? throw new InvalidOperationException();
                        secondLeadOutLength = otherLineParameter.Length;
                        ArgumentNullException.ThrowIfNull(drawObjects);
                        IDrawObject? thirdDrawObject = null;
                        for (int k = 0; k < drawObjects.Count; k++)
                        {
                            bool isPointOnSegment = false;
                            IDrawObject fourthDrawObject = drawObjects[k];
                            UnitPoint[] polylinePoints2 = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < polylinePoints2.Length - 1; l++)
                            {
                                if (LineHelper.IsFloatingPointInLine(polylinePoints2[l], polylinePoints2[l + 1], leadPoint.LiloPointOnShape, 3.0))
                                {
                                    thirdDrawObject = fourthDrawObject;
                                    isPointOnSegment = true;
                                    break;
                                }
                            }
                            if (isPointOnSegment)
                            {
                                break;
                            }
                        }
                        if (thirdDrawObject != null && thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                        {
                            double angle2 = ((thirdDrawObject.ShapeParam as LineParameter)
                                ?? throw new InvalidOperationException()).Angle;
                            double relativeLeadOutAngle = 0.0 - angle2 + otherLineParameter.Angle;
                            leadOutAngle = relativeLeadOutAngle;
                        }
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        ArcParameter arcParameter2 = leadPoint.RequireLeadOutObject().ShapeParam as ArcParameter
                            ?? throw new InvalidOperationException();
                        double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                        leadOutRadius = arcParameter2.Radius;
                        firstLeadOutLength = arcLenght2;
                        break;
                    }
                case CommonEnums.EShape.Circle:
                    break;
                case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                    CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                    CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                    CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    break;
            }
        }

        public static void GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(LeadPoint leadPoint, ref double leadInRadius, ref double inArcLength, ref double leadInLength, ref double leadOutRadius, ref double outArcLength, ref double leadOutLength)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            if (leadPoint.LeadInObject != null)
            {
                switch (leadPoint.RequireLeadInObject().ObjectType)
                {
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter lineParameter = leadPoint.RequireLeadInObject().ShapeParam as LineParameter
                                ?? throw new InvalidOperationException();
                            leadInLength = lineParameter.Length;
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = leadPoint.RequireLeadInObject().ShapeParam as ArcParameter
                                ?? throw new InvalidOperationException();
                            double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                            leadInRadius = arcParameter.Radius;
                            inArcLength = arcLenght;
                            break;
                        }
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                        CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                        CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                        CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
            }
            if (leadPoint.LeadOutObject != null)
            {
                switch (leadPoint.RequireLeadOutObject().ObjectType)
                {
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter otherLineParameter = leadPoint.RequireLeadOutObject().ShapeParam as LineParameter
                                ?? throw new InvalidOperationException();
                            leadOutLength = otherLineParameter.Length;
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter2 = leadPoint.RequireLeadOutObject().ShapeParam as ArcParameter
                                ?? throw new InvalidOperationException();
                            double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                            leadOutRadius = arcParameter2.Radius;
                            outArcLength = arcLenght2;
                            break;
                        }
                    case CommonEnums.EShape.Circle:
                        break;
                    case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
            }
        }

    }
}
