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

        internal static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, LeadPoint leadPoint, List<CAMShapeTool> nestedShapes, ref bool isAllowedToValidate, Func<bool>? func27, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0, bool canUseAlternativeLeadSettings, bool bool3 = false)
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
            if (bool3)
            {
                Dictionary<int, IDrawObject> dictionary = [];
                bool flag3 = false;
                List<IDrawObject> otherDrawObjects = [.. closeShape.CloseShapeParam.DrawingObjects];
                for (int num = 0; num < otherDrawObjects.Count; num++)
                {
                    IDrawObject drawObject = otherDrawObjects[num];
                    if (LeadPoint.IsSideAndBevelTransitionApplicable(drawObject) != flag3)
                    {
                        dictionary.Add(num, drawObject);
                        flag3 = !flag3;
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
                    Dictionary<int, IDrawObject> dictionary2 = (from entry3 in dictionary.ToList()
                                                                orderby ShapeHelper.GetStartPoint(entry3.Value).YWhole
                                                                select entry3).ToDictionary(entry => entry.Key, entry2 => entry2.Value);
                    dictionary = dictionary2;
                }
                int num2 = -1;
                foreach (KeyValuePair<int, IDrawObject> item in dictionary)
                {
                    num2++;
                    IDrawObject value = item.Value;
                    int num3 = (!hasLoops || num2 == 0) ? item.Key : closeShape.CloseShapeParam.DrawingObjects.IndexOf(value);
                    LoopDetails? loopDetails = null;
                    UnitPoint unitPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, value, tryLeadAt0);
                    if (hasLoops)
                    {
                        loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(unitPoint, otherLoopDetails);
                        if (num2 == 0)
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
                    num3 = closeShape.CloseShapeParam.DrawingObjects.IndexOf(value);
                    if (hasLoops && loopDetails != null)
                    {
                        _ = drawObjects[num3];
                        if (!loopDetails.MeetPoint.EqualsInPrecision4(unitPoint))
                        {
                            loopDetails = null;
                            RestoreLoops(otherLoopDetails, closeShape, closeShapeTool, drawObjects);
                            num3 = closeShape.CloseShapeParam.DrawingObjects.IndexOf(value);
                        }
                    }
                    bool outerCloseShapeLeadPoint = GetOuterCloseShapeLeadPoint(bevelCuttingType0, drawObjects, num3, closeShapeTool, closeShape, nestedShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, leadLocationStrategy0, tryLeadAt0, bool5: false);
                    if (bool3 && outerCloseShapeLeadPoint)
                    {
                        List<IDrawObject>? thirdDrawObjects = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: true, bool3: false);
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
            int num4 = 0;
            bool flag5;
            while (true)
            {
                if (num4 < count)
                {
                    IDrawObject otherDrawObject = list[num4];
                    if (!flag)
                    {
                        LoopDetails? loopDetails2 = null;
                        UnitPoint preferredLeadPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, otherDrawObject, tryLeadAt0);
                        if (hasLoops)
                        {
                            loopDetails2 = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(preferredLeadPoint, otherLoopDetails);
                            if (num4 == 0)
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
                        flag5 = GetOuterCloseShapeLeadPoint(bevelCuttingType0, drawObjects, otherDrawObjectIndex, closeShapeTool, closeShape, nestedShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, leadLocationStrategy0, tryLeadAt0);
                        if (bool3 && flag5)
                        {
                            List<IDrawObject>? fourthDrawObjects = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: true, bool3: false);
                            if (fourthDrawObjects == null)
                            {
                                flag5 = false;
                            }
                            if (flag5 && fourthDrawObjects is not null)
                            {
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(fourthDrawObjects);
                                flag5 = TryApplyLeadBevels(leadPoint);
                            }
                            if (!flag5)
                            {
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(drawObjects);
                                closeShape.CloseShapeParam.DrawingObjects.Clear();
                                closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                            }
                        }
                        if (flag5)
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
                        if (leadRejected && isAllowedToValidate && num4 == count - 1 && func27 != null)
                        {
                            _ = func27();
                            if (LeadPartCheckState.AllowPiercingOverlap)
                            {
                                num4 = -1;
                                isAllowedToValidate = false;
                            }
                        }
                        num4++;
                        continue;
                    }
                    bool flag10 = !closeShapeTool.IsOuterShape;
                    LineParameter lineParameter = otherDrawObject.ShapeParam as LineParameter
                        ?? throw new InvalidOperationException();
                    UnitPoint meetPoint = LineHelper.LineMidpointWhole(lineParameter.StartPoint, lineParameter.EndPoint);
                    return TryMoveOuterLeadPoint(leadPoint, closeShape, ref meetPoint, flag10, 0.0);
                }
                throw new LeadPointFailedException();
            }
            return flag5;
        }

        private static bool TryMoveOuterLeadPoint(LeadPoint leadPoint4, CloseShapeTool contour, ref UnitPoint meetPoint, bool flag15, double hitWidth, NewLeadPointManuallyInput? newLeadPointManuallyInput = null, UpdateLeadPointInput? updateLeadPointInput = null, bool forCuttingDirection = false)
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
            bool flag2 = leadPoint4.DrawObjects.Any(drawObject8 => drawObject8.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            double intersectionTestTolerance = 0.01;
            bool isValidLeadInOutPoints = false;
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
            double num4 = leadPoint4.LeadInLength;
            double num5 = leadPoint4.LeadOutLength;
            double leadInRadius = leadPoint4.LeadInRadius;
            double leadOutRadius = leadPoint4.LeadOutRadius;
            double leadInLength = leadPoint4.LeadInLength;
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
                                LineParameter lineParameter = leadPoint4.RequireLeadInObject().ShapeParam as LineParameter
                                    ?? throw new InvalidOperationException();
                                num4 = lineParameter.Length;
                                IDrawObject? drawObject = null;
                                for (int index = 0; index < shapesToLinesAndCurves.Count; index++)
                                {
                                    bool flag11 = false;
                                    IDrawObject otherDrawObject = shapesToLinesAndCurves[index];
                                    UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                                    for (int num7 = 0; num7 < polylinePoints.Length - 1; num7++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints[num7], polylinePoints[num7 + 1], leadPoint4.LiloPointOnShape, hitWidth))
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
                                    LineParameter drawLineParameter = drawObject.ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    double angle = drawLineParameter.Angle;
                                    double num8 = angle - lineParameter.Angle;
                                    leadInAngle = num8;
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
                                num5 = otherLineParameter.Length;
                                IDrawObject? thirdDrawObject = null;
                                for (int num9 = 0; num9 < shapesToLinesAndCurves.Count; num9++)
                                {
                                    bool flag12 = false;
                                    IDrawObject fourthDrawObject = shapesToLinesAndCurves[num9];
                                    UnitPoint[] polylinePoints2 = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                                    for (int num10 = 0; num10 < polylinePoints2.Length - 1; num10++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints2[num10], polylinePoints2[num10 + 1], leadPoint4.LiloPointOnShape, hitWidth))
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
                                    LineParameter drawLineParameter = thirdDrawObject.ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    double angle2 = drawLineParameter.Angle;
                                    double num11 = 0.0 - angle2 + otherLineParameter.Angle;
                                    leadOutAngle = num11;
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
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, !flag15);
            CommonEnums.EShape eShape = ShapeHelper.DetectShapeType(shapesToLinesAndCurves);
            _ = ShapeHelper.GetShapeReferencePoint(eShape, shapesToLinesAndCurves);
            bool flag13 = false;
            while (true)
            {
                if (!flag15)
                {
                    bool flag14 = false;
                    if (flag2)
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
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(meetPoint, loopDetails2, hitWidth);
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
                        if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, meetPoint, hitWidth, ref otherUnitPoint) || flag14)
                        {
                            if (otherUnitPoint == UnitPoint.Empty && flag14)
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
                        num4 = leadPoint4.LeadInLength;
                        num5 = leadPoint4.LeadOutLength;
                        leadInRadius = leadPoint4.LeadInRadius;
                        leadOutRadius = leadPoint4.LeadOutRadius;
                        leadInLength = leadPoint4.LeadInLength;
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
                    if (!leadPoint4.IsModified && !configuration.UseManualLeadInLeadOutSettings)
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
                if (flag15 && !configuration.UseManualLeadInLeadOutSettings && ShapeHelper.GetCollectionType(shapesToLinesAndCurves, flag9: true) == CommonEnums.DrawingObjectCollectionType.OnlyLines)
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
                if (flag15 && !configuration.UseManualLeadInLeadOutSettings)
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
                            flag8 = false;
                            leadPoint4.IsLeadOutAsArcSelected = false;
                            leadOutLength = CommonConstants.MMScan;
                            leadOutRadius = leadOutLength;
                            num5 = leadOutLength;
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
                                double num14 = radius * 2.0;
                                if (configuration.IsLaserMachine)
                                {
                                    if (num14 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        leadInRadius = radius / 2.0;
                                        leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                        leadPoint4.LeadInRadius = leadInRadius;
                                        leadPoint4.LeadInLength = leadInLength;
                                    }
                                }
                                else if (num14.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    leadInRadius = num14 / 4.0;
                                    leadInLength = 0.79 * num14;
                                    leadPoint4.LeadInRadius = leadInRadius;
                                    leadPoint4.LeadInLength = leadInLength;
                                }
                            }
                        }
                        else if (drawObject5.ObjectType == CommonEnums.EShape.Curve && !configuration.UseManualLeadInLeadOutSettings && !leadPoint4.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject5.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double num15 = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (num15 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint4.LeadInRadius = leadInRadius;
                                    leadPoint4.LeadInLength = leadInLength;
                                }
                            }
                            else if (num15.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num15 / 4.0;
                                leadInLength = 0.79 * num15;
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
                if (!flag15)
                {
                    hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(contour);
                }
                if (hasSideAndBevelTransition)
                {
                    isSideAndBevelTransitionApplicable = LeadPoint.IsSideAndBevelTransitionApplicable(drawObject5);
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
                    switch (drawObject5)
                    {
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                UnitPoint fourthUnitPoint = drawObject5.ShapeParam.Points[0];
                                UnitPoint secondSecondUnitPoint = drawObject5.ShapeParam.Points[1];
                                unitPoint = (!forCuttingDirection || IsUnset(leadPoint4.LiloPointOnShape)) ? LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref fourthUnitPoint, ref secondSecondUnitPoint, ref meetPoint, bool0: false) : leadPoint4.LiloPointOnShape;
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
                                    if ((flag9 && !flag15) || (flag7 && flag15))
                                    {
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num38 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                                            double num39 = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double num20 = (forCuttingDirection && leadPoint4.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? (num39 + num38) : (num39 - num38);
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, num20, bool0: true);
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
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, leadInDirection, bool0: true);
                                        if (!contour.IsLeadPointValid(leadPoint4.LeadInPoint, leadPoint4.IsOuterLead))
                                        {
                                            leadInDirection += 180.0;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, leadInDirection, bool0: true);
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
                                            double num41 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadOutRadius, bool0: false);
                                            double num42 = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double num23 = num42 + num41;
                                            if (forCuttingDirection && leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                num23 = num42 - num41;
                                            }
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, num23, bool0: true);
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
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num5, leadOutDirection, bool0: true);
                                        if (!contour.IsLeadPointValid(leadPoint4.LeadOutPoint, leadPoint4.IsOuterLead))
                                        {
                                            leadOutDirection += 180.0;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num5, leadOutDirection, bool0: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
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
                                    if ((flag9 && !flag15) || (flag7 && flag15))
                                    {
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num44 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, bool0: false);
                                            double num45 = LineHelper.LineAngle(otherLeadInArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double num20 = (!forCuttingDirection || leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                                ? num45 - num44
                                                : (num45 = LineHelper.LineAngle(leadPoint4.LiloPointOnShape, otherLeadInArcCenterPoint)) + num44;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, num20, bool0: true);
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
                                        double num20 = num + 180.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, num20, bool0: true);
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
                                            num20 += 180.0;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, num20, bool0: true);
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
                                            double num46 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, bool0: false);
                                            double num47 = LineHelper.LineAngle(otherLeadOutArcCenterPoint, leadPoint4.LiloPointOnShape);
                                            double num23 = (!forCuttingDirection || leadPoint4.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                                ? num47 + num46
                                                : (num47 = LineHelper.LineAngle(leadPoint4.LiloPointOnShape, otherLeadOutArcCenterPoint)) - num46;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, num23, bool0: true);
                                            leadPoint4.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double num23 = num + leadOutAngle;
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num5, num23, bool0: true);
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
                                            num23 += 180.0;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num5, num23, bool0: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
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
                                        flag4 = true;
                                    }
                                }
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Curve }:
                            {
                                bool flag17 = false;
                                CurveTool curveTool = (CurveTool)drawObject5;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, meetPoint, 0.0001);
                                bool flag18;
                                if (!(flag18 = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, hitWidth)))
                                {
                                    flag18 = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, intersectionTestTolerance);
                                }
                                if (flag18)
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
                                    flag17 = true;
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
                                        if (!leadPoint4.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref leadInRadius, ref leadInLength);
                                            leadPoint4.LeadInRadius = leadInRadius;
                                            leadPoint4.LeadInLength = leadInLength;
                                        }
                                        bool isCurveCenterPointInsideShape = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num29 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCurveCenterPointInsideShape ? (num + 180.0) : num), leadInRadius, bool0: false);
                                            double num20 = isCurveCenterPointInsideShape ? (num - num29) : (num + 180.0 - num29);
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, num20, bool0: true);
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
                                        if (!leadPoint4.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double num20 = num - 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            num20 += 180.0;
                                        }
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (flag8)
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
                                            bool flag20 = ArcHelper.IsCurveCenterPointInsideShape(thirdCloseShape, curveTool);
                                            double num30 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint thirdLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag20 ? (num + 180.0) : num), leadOutRadius, bool0: false);
                                            double num23 = flag20 ? (num + num30) : (num + 180.0 + num30);
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(thirdLeadOutArcCenterPoint, leadOutRadius, num23, bool0: true);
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
                                        if (!leadPoint4.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double num23 = num + 90.0 + leadOutAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            num23 += 180.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        bool flag21 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num31 = leadInLength * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                            UnitPoint fourthLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag21 ? num : (num + 180.0)), leadInRadius, bool0: false);
                                            double num20 = flag21 ? (num + 180.0 - num31) : (num - num31);
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(fourthLeadInArcCenterPoint, leadInRadius, num20, bool0: true);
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
                                        if (!leadPoint4.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                        }
                                        double num20 = num + 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            num20 += 180.0;
                                        }
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            bool flag22 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                            double num32 = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                            UnitPoint fourthLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag22 ? num : (num + 180.0)), leadOutRadius, bool0: false);
                                            double num23 = flag22 ? (num + 180.0 + num32) : (num + num32);
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(fourthLeadOutArcCenterPoint, leadOutRadius, num23, bool0: true);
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
                                        if (!leadPoint4.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                        }
                                        double num23 = num - 90.0 + leadOutAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            num23 += 180.0;
                                        }
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
                                if (!isValidLeadInOutPoints && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.AllowPiercingOverlap)
                                    {
                                        isValidLeadInOutPoints = true;
                                    }
                                }
                                if (isValidLeadInOutPoints && !flag17)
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
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, meetPoint, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint4.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, bool0: true);
                                if (flag15)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint4.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref leadInRadius, ref leadInLength);
                                            leadPoint4.LeadInRadius = leadInRadius;
                                            leadPoint4.LeadInLength = leadInLength;
                                        }
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num33 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint unitPoint10 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadInRadius, bool0: false);
                                            double num20 = num - num33;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint10, leadInRadius, num20, bool0: true);
                                            leadPoint4.LeadInArcCenterPoint = unitPoint10;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint4.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double num20 = num - 90.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (leadPoint4.IsLeadOutAsArcSelected)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double num34 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint unitPoint11 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadOutRadius, bool0: false);
                                            double num23 = num + num34;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint11, leadOutRadius, num23, bool0: true);
                                            leadPoint4.LeadOutArcCenterPoint = unitPoint11;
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
                                        double num23 = num + 90.0 + leadOutAngle;
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num35 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint unitPoint12 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, bool0: false);
                                            double num20 = num - num35 + 180.0;
                                            leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint12, leadInRadius, num20, bool0: true);
                                            leadPoint4.LeadInArcCenterPoint = unitPoint12;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadInPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadInArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num20 = num + 90.0 - leadInAngle;
                                        leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double num36 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint unitPoint13 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadOutRadius, bool0: false);
                                            double num23 = num + num36 + 180.0;
                                            leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint13, leadOutRadius, num23, bool0: true);
                                            leadPoint4.LeadOutArcCenterPoint = unitPoint13;
                                        }
                                        else
                                        {
                                            leadPoint4.LeadOutPoint = leadPoint4.LiloPointOnShape;
                                            leadPoint4.LeadOutArcCenterPoint = leadPoint4.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num23 = num - 90.0 + leadOutAngle;
                                        leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint4.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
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
                                    flag4 = true;
                                }
                                break;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints3 = drawObject5.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int num48 = 0; num48 < polylinePoints3.Length - 1; num48++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints3[num48], polylinePoints3[num48 + 1], meetPoint, hitWidth))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints3[num48], polylinePoints3[num48 + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints3[num48], polylinePoints3[num48 + 1], meetPoint, bool0: false);
                                        count2 = num48;
                                        break;
                                    }
                                }
                                double num20;
                                double num23;
                                if (flag15)
                                {
                                    num20 = 180.0 + num - leadInAngle;
                                    num23 = num + leadOutAngle;
                                }
                                else
                                {
                                    num20 = 180.0 + num - leadInAngle;
                                    num23 = num + leadOutAngle;
                                }
                                leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInLength, num20, bool0: true);
                                leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, num23, bool0: true);
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint4);
                                }
                                isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
                                if (!isValidLeadInOutPoints)
                                {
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
                                    int num17 = otherDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                    if (num17 != -1)
                                    {
                                        num17 = (num17 == 0) ? (otherDrawObjects.Count - 1) : (num17 - 1);
                                        drawObject6 = otherDrawObjects[num17];
                                    }
                                    leadPoint4.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                    UnitPoint firstUnitPoint = drawObject6.ShapeParam.Points[0];
                                    UnitPoint secondUnitPoint = drawObject6.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                                    if (flag15)
                                    {
                                        if (flag7)
                                        {
                                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                                            {
                                                double num18 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, bool0: false);
                                                double num19 = LineHelper.LineAngle(unitPoint2, leadPoint4.LiloPointOnShape);
                                                double num20 = num19 - num18;
                                                leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadInRadius, num20, bool0: true);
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
                                                double num21 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, bool0: false);
                                                double num22 = LineHelper.LineAngle(unitPoint3, leadPoint4.LiloPointOnShape);
                                                double num23 = num22 + num21;
                                                leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, leadOutRadius, num23, bool0: true);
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
                                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                                            {
                                                double num24 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, bool0: false);
                                                double num25 = LineHelper.LineAngle(unitPoint4, leadPoint4.LiloPointOnShape);
                                                double num20 = num25 - num24;
                                                leadPoint4.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, leadInRadius, num20, bool0: true);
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
                                                double num26 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint4.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, bool0: false);
                                                double num27 = LineHelper.LineAngle(unitPoint5, leadPoint4.LiloPointOnShape);
                                                double num23 = num27 + num26;
                                                leadPoint4.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint5, leadOutRadius, num23, bool0: true);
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
                                        ResetLeadOut(leadPoint4);
                                    }
                                    isValidLeadInOutPoints = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint4, flag15);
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
                                        int num28 = otherDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                        list.Add(ellipsePolyLineAtAngle);
                                        if (num28 != otherDrawObjects.Count - 1)
                                        {
                                            list.AddRange(otherDrawObjects.Skip(num28 + 1));
                                        }
                                        if (num28 > 0)
                                        {
                                            list.AddRange(otherDrawObjects.Take(num28));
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
                    if (flag15 || updateLeadPointInput == null ||
                        !(updateLeadPointInput.OldLeadPoint ?? throw new InvalidOperationException()).IsGeneratedBasedOnNewStrategy ||
                        isValidLeadInOutPoints || flag13)
                    {
                        if (isValidLeadInOutPoints && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                        {
                            ResetLeadOut(leadPoint4);
                        }
                        return isValidLeadInOutPoints;
                    }
                    break;
                }
                flag13 = true;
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
            bool flag2 = closeShapeFromShapes.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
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
            bool flag3;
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
                flag3 = (!flag) ? TryUpdateOuterLeads(updateLeadPointInput0, closeShape.CloseShapeParam.DrawingObjects, item, collection, closeShapeFromShapes, closeShape, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isBisectPoint, CuttingOrderHelper.GetDefaultLeadLocation()) : TryMoveOuterLeadPoint(leadPoint, closeShape, ref updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, flag15: false, hitWidth, forCuttingDirection: true);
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
                if (flag2)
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
                    return TryMoveOuterLeadPoint(leadPoint, closeShape, ref updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, flag15: false, hitWidth, forCuttingDirection: true);
                }
                flag3 = TryUpdateOuterLeads(updateLeadPointInput0, closeShape.CloseShapeParam.DrawingObjects, 0, drawObjects, closeShapeFromShapes, closeShape, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isBisectPoint, CuttingOrderHelper.GetDefaultLeadLocation());
            }
            if (!flag3)
            {
                CloseShapeTool targetCloseShape = updateLeadPointInput0.TargetShape as CloseShapeTool
                    ?? throw new InvalidOperationException();
                flag3 = MoveLeadInLeadOutPointsWithOriginalShapesV2(leadPoint, targetCloseShape, closeShape, ref leadPoint.LiloPointOnShape, bool0: false, hitWidth, null, updateLeadPointInput0);
            }
            if (hasSideAndBevelTransition && flag3)
            {
                _ = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(leadPoint.DrawObjects, leadPoint.LeadCuttingDirection.ManualCuttingDirection, isOuterShape: true, bool3: false) ?? throw new LeadPointFailedException();
            }
            MOldLeadPoint = null;
            return flag3;
        }

        public static bool MoveLeadInLeadOutPointsWithOriginalShapesV2(LeadPoint leadPoint1, CloseShapeTool contour, CloseShapeTool contourToReorder, ref UnitPoint meetPoint, bool bool0, double hitWidth, NewLeadPointManuallyInput? newLeadPointManuallyInput0 = null, UpdateLeadPointInput? updateLeadPointInput0 = null)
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
            bool flag3 = leadPoint1.DrawObjects.Any(drawObject4 => drawObject4.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            double intersectionTestTolerance = 0.01;
            bool isValidLeadInOutPoints = false;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> drawObjects = [];
            bool flag5 = false;
            bool isLastCutApplied = false;
            if (bool0 && updateLeadPointInput0 != null && updateLeadPointInput0.OldLeadPoint != null)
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
            bool flag7 = leadPoint1.IsLeadInAsArcSelected;
            bool flag8 = leadPoint1.IsLeadOutAsArcSelected;
            bool flag9 = leadPoint1.IsLeadInAsArcSelected;
            bool flag10 = leadPoint1.IsLeadOutAsArcSelected;
            leadPoint1.CuttingDirection = CommonEnums.ERotationDirection.CCW;
            if (!bool0)
            {
                leadPoint1.CuttingDirection = CommonEnums.ERotationDirection.CW;
            }
            if (leadPoint1.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint1, otherDrawObjects, ref leadInRadius, ref leadInLength, ref leadInLength2, ref leadInAngle, ref leadOutRadius, ref leadOutLength, ref leadOutLength2, ref leadOutAngle);
            }
            IDrawObject? drawObject = null;
            int num2 = -1;
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(otherDrawObjects, meetPoint, hitWidth);
            if (tuple == null)
            {
                return false;
            }
            num2 = tuple.Item1;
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
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, !bool0);
            CommonEnums.EShape eShape = ShapeHelper.DetectShapeType(otherDrawObjects);
            _ = ShapeHelper.GetShapeReferencePoint(eShape, otherDrawObjects);
            bool flag11 = false;
            LeadPoint? oldLeadPoint = null;
            while (true)
            {
                if (!bool0)
                {
                    bool flag12 = false;
                    if (flag3)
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
                                flag12 = true;
                            }
                        }
                        else
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(meetPoint, loopDetails2, hitWidth);
                            if (loopDetails != null)
                            {
                                flag12 = true;
                            }
                        }
                        if (flag12)
                        {
                            OuterCloseShapeLeadPoint.IsClickedOnLoop = true;
                        }
                    }
                    oldLeadPoint = updateLeadPointInput0?.OldLeadPoint;
                    if (oldLeadPoint?.IsGeneratedBasedOnNewStrategy == true)
                    {
                        if (!leadPoint1.IsModified || oldLeadPoint.IsGeneratedBasedOnNewStrategy)
                        {
                            if (!flag11)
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
                        flag7 = leadPoint1.IsLeadInAsArcSelected;
                        flag8 = leadPoint1.IsLeadOutAsArcSelected;
                        flag9 = leadPoint1.IsLeadInAsArcSelected;
                        flag10 = leadPoint1.IsLeadOutAsArcSelected;
                    }
                }
                if (!bool0)
                {
                    if (drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                    if ((!leadPoint1.IsModified || oldLeadPoint?.IsGeneratedBasedOnNewStrategy == true) && !activeConfiguration.UseManualLeadInLeadOutSettings)
                    {
                        flag9 = true;
                        flag10 = true;
                        leadPoint1.IsLeadInAsArcSelected = true;
                        leadPoint1.IsLeadOutAsArcSelected = true;
                        if (!flag11)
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
                if (bool0 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                {
                    flag7 = true;
                    flag8 = true;
                    leadPoint1.IsLeadInAsArcSelected = true;
                    leadPoint1.IsLeadOutAsArcSelected = true;
                    flag8 = false;
                    leadPoint1.IsLeadOutAsArcSelected = false;
                    if (!leadPoint1.IsModified && !flag11)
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
                            flag8 = false;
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
                                double num4 = radius * 2.0;
                                if (activeConfiguration.IsLaserMachine)
                                {
                                    if (num4 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        leadInRadius = radius / 2.0;
                                        leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                        leadPoint1.LeadInRadius = leadInRadius;
                                        leadPoint1.LeadInLength = leadInLength;
                                    }
                                }
                                else if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    leadInRadius = num4 / 4.0;
                                    leadInLength = 0.79 * num4;
                                    leadPoint1.LeadInRadius = leadInRadius;
                                    leadPoint1.LeadInLength = leadInLength;
                                }
                            }
                        }
                        else if (drawObject.ObjectType == CommonEnums.EShape.Curve && !activeConfiguration.UseManualLeadInLeadOutSettings && !leadPoint1.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double num5 = radius2 * 2.0;
                            if (activeConfiguration.IsLaserMachine)
                            {
                                if (num5 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint1.LeadInRadius = leadInRadius;
                                    leadPoint1.LeadInLength = leadInLength;
                                }
                            }
                            else if (num5.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num5 / 4.0;
                                leadInLength = 0.79 * num5;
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
                if (!bool0)
                {
                    hasSideAndBevelTransition = LeadPoint.HasSideAndBevelTransition(contour);
                }
                if (hasSideAndBevelTransition)
                {
                    isSideAndBevelTransitionApplicable = LeadPoint.IsSideAndBevelTransitionApplicable(drawObject);
                }
                if (isSideAndBevelTransitionApplicable)
                {
                    if (bool0)
                    {
                        flag7 = false;
                        flag8 = false;
                        leadPoint1.IsLeadInAsArcSelected = false;
                        leadPoint1.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        flag9 = false;
                        flag10 = false;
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
                                unitPoint = LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref otherUnitPoint, ref thirdUnitPoint, ref meetPoint, bool0: false);
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(thirdUnitPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(thirdUnitPoint.Y, intersectionTestTolerance))
                                {
                                    if (num2 == otherDrawObjects.Count - 1)
                                    {
                                        num2 = 0;
                                        drawObject = otherDrawObjects[0];
                                    }
                                    else
                                    {
                                        num2++;
                                        drawObject = otherDrawObjects[num2];
                                    }
                                    continue;
                                }
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(otherUnitPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(otherUnitPoint.Y, intersectionTestTolerance))
                                {
                                    int count = otherDrawObjects.Count;
                                    IDrawObject otherDrawObject = otherDrawObjects[num2];
                                    IDrawObject drawObject2 = otherDrawObjects[(count + num2 - 1) % count];
                                    LineParameter lineParameter = (LineParameter)otherDrawObject.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(otherDrawObject);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject2);
                                    leadPoint1.LiloPointOnShape = lineParameter.StartPoint;
                                    while (true)
                                    {
                                        if ((!flag9 || bool0) && (!flag7 || !bool0))
                                        {
                                            double num19 = shapeAngle + 180.0 - leadInAngle;
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, num19, bool0: true);
                                            if (!contour.IsLeadPointValid(leadPoint1.LeadInPoint, leadPoint1.IsOuterLead))
                                            {
                                                num19 += 180.0;
                                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, num19, bool0: true);
                                            }
                                            if (!leadPoint1.IsModified || MOldLeadPoint?.LeadInObject?.ObjectType != CommonEnums.EShape.Arc || flag9)
                                            {
                                                break;
                                            }
                                            LeadPoint leadPoint = leadPoint1;
                                            flag9 = true;
                                            leadPoint.IsLeadInAsArcSelected = true;
                                            continue;
                                        }
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num20 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), leadInRadius, bool0: false);
                                            }
                                            double num21 = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint1.LiloPointOnShape);
                                            double leadInDirection = num21 - num20;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                leadInDirection = num21 + num20;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInDirection, bool0: true);
                                            leadPoint1.LeadInArcCenterPoint = leadInArcCenterPoint;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        break;
                                    }
                                    if ((flag10 && !bool0) || (flag8 && bool0))
                                    {
                                        if (flag10 && !bool0 && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool0 && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num22 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadOutRadius, bool0: false);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 - 90.0), leadOutRadius, bool0: false);
                                            }
                                            double num23 = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint1.LiloPointOnShape);
                                            double num13 = num23 + num22;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                num13 = num23 - num22;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, num13, bool0: true);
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
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, leadOutDirection, bool0: true);
                                        if (!contour.IsLeadPointValid(leadPoint1.LeadOutPoint, leadPoint1.IsOuterLead))
                                        {
                                            leadOutDirection += 180.0;
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, leadOutDirection, bool0: true);
                                        }
                                    }
                                    if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint1);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, bool0);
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
                                    if ((flag9 && !bool0) || (flag7 && bool0))
                                    {
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num25 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, bool0: false);
                                            double num26 = LineHelper.LineAngle(otherLeadInArcCenterPoint, leadPoint1.LiloPointOnShape);
                                            double leadInDirection = num26 - num25;
                                            if ((!bool0 && leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW) || (bool0 && leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW))
                                            {
                                                leadInDirection = num26 + num25;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, leadInDirection, bool0: true);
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
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, bool0: true);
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
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, bool0: true);
                                        }
                                    }
                                    if ((flag10 && !bool0) || (flag8 && bool0))
                                    {
                                        if (flag10 && !bool0 && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool0 && (leadOutRadius == 0.0 || leadOutLength == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num27 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, bool0: false);
                                            double num28 = LineHelper.LineAngle(otherLeadOutArcCenterPoint, leadPoint1.LiloPointOnShape);
                                            double num13 = num28 + num27;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                num13 = num28 - num27;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, num13, bool0: true);
                                            leadPoint1.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double num13 = num + leadOutAngle;
                                        if (!leadPoint1.IsModified && leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                        {
                                            num13 = num - leadOutAngle;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, num13, bool0: true);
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
                                            num13 += 180.0;
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, num13, bool0: true);
                                        }
                                    }
                                    if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint1);
                                    }
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, bool0);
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
                                        flag5 = true;
                                    }
                                }
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Curve }:
                            {
                                bool flag15 = false;
                                CurveTool curveTool = (CurveTool)drawObject;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, meetPoint, 0.0001);
                                bool flag16;
                                if (!(flag16 = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, hitWidth)))
                                {
                                    flag16 = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, intersectionTestTolerance);
                                }
                                if (flag16)
                                {
                                    if (num2 == otherDrawObjects.Count - 1)
                                    {
                                        num2 = 0;
                                        drawObject = otherDrawObjects[0];
                                    }
                                    else
                                    {
                                        num2++;
                                        drawObject = otherDrawObjects[num2];
                                    }
                                    continue;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, intersectionTestTolerance) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, intersectionTestTolerance))
                                {
                                    unitPoint = curveParam.StartPoint;
                                    num = curveParam.StartAngle;
                                    flag15 = true;
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(curveParam.CenterPoint, unitPoint);
                                }
                                leadPoint1.LiloPointOnShape = unitPoint;
                                if (bool0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject, ref leadInRadius, ref leadInLength);
                                            leadPoint1.LeadInRadius = leadInRadius;
                                            leadPoint1.LeadInLength = leadInLength;
                                        }
                                        bool isCurveCenterPointInsideShape = ArcHelper.IsCurveCenterPointInsideShape(contourToReorder, curveTool);
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num34 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(isCurveCenterPointInsideShape ? (num + 180.0) : num), leadInRadius, bool0: false);
                                            double leadInDirection = isCurveCenterPointInsideShape ? (num - num34) : (num + 180.0 - num34);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                leadInDirection = isCurveCenterPointInsideShape ? (num + num34) : (num + 180.0 + num34);
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, leadInDirection, bool0: true);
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
                                        if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double leadInDirection = num - 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            leadInDirection += 180.0;
                                        }
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, bool0: true);
                                    }
                                    if (flag8)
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
                                            bool flag18 = ArcHelper.IsCurveCenterPointInsideShape(contour2, curveTool);
                                            double num35 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint thirdLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag18 ? (num + 180.0) : num), leadOutRadius, bool0: false);
                                            double num13 = flag18 ? (num + num35) : (num + 180.0 + num35);
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(thirdLeadOutArcCenterPoint, leadOutRadius, num13, bool0: true);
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
                                        if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double num13 = num + 90.0 + leadOutAngle;
                                        if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            num13 = num - 90.0 - leadOutAngle;
                                        }
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            num13 += 180.0;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, num13, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        bool flag19 = ArcHelper.IsCurveCenterPointInsideShape(contourToReorder, curveTool);
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num36 = leadInLength * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                            UnitPoint fourthLeadInArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag19 ? num : (num + 180.0)), leadInRadius, bool0: false);
                                            double leadInDirection = flag19 ? (num + 180.0 - num36) : (num - num36);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                leadInDirection = flag19 ? (num + num36 + 180.0) : (num + num36);
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(fourthLeadInArcCenterPoint, leadInRadius, leadInDirection, bool0: true);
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
                                        if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength * 360.0 / (Math.PI * 2.0 * leadInRadius);
                                        }
                                        double leadInDirection = num + 90.0 - leadInAngle;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            leadInDirection += 180.0;
                                        }
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, bool0: true);
                                    }
                                    while (true)
                                    {
                                        if (!flag10)
                                        {
                                            if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                            {
                                                leadOutAngle = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                            }
                                            double num13 = num - 90.0 + leadOutAngle;
                                            if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                            {
                                                num13 += 180.0;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, num13, bool0: true);
                                            if (!leadPoint1.IsModified || MOldLeadPoint?.LeadOutObject?.ObjectType != CommonEnums.EShape.Arc || flag10)
                                            {
                                                break;
                                            }
                                            LeadPoint otherLeadPoint = leadPoint1;
                                            flag10 = true;
                                            otherLeadPoint.IsLeadOutAsArcSelected = true;
                                            continue;
                                        }
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            bool flag20 = ArcHelper.IsCurveCenterPointInsideShape(contourToReorder, curveTool);
                                            double num37 = leadOutLength * 360.0 / (Math.PI * 2.0 * leadOutRadius);
                                            UnitPoint fourthLeadOutArcCenterPoint = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag20 ? num : (num + 180.0)), leadOutRadius, bool0: false);
                                            double num13 = flag20 ? (num + 180.0 + num37) : (num + num37);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                num13 = flag20 ? (num - num37 + 180.0) : (num - num37);
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(fourthLeadOutArcCenterPoint, leadOutRadius, num13, bool0: true);
                                            leadPoint1.LeadOutArcCenterPoint = fourthLeadOutArcCenterPoint;
                                            leadPoint1.LeadOutAngle = num13;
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
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, bool0);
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
                                if (isValidLeadInOutPoints && !flag15)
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
                                        if (num2 == otherDrawObjects.Count - 1)
                                        {
                                            num2 = 0;
                                            drawObject = otherDrawObjects[0];
                                        }
                                        else
                                        {
                                            num2++;
                                            drawObject = otherDrawObjects[num2];
                                        }
                                        continue;
                                    }
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam));
                                    drawObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdShapeParam));
                                    flag5 = true;
                                }
                                break;
                            }
                        case { ObjectType: CommonEnums.EShape.Circle }:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, meetPoint, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, bool0: true);
                                if (bool0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject, ref leadInRadius, ref leadInLength);
                                            leadPoint1.LeadInRadius = leadInRadius;
                                            leadPoint1.LeadInLength = leadInLength;
                                        }
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num29 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint unitPoint10 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadInRadius, bool0: false);
                                            double leadInDirection = num - num29;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                leadInDirection = num + num29;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint10, leadInRadius, leadInDirection, bool0: true);
                                            leadPoint1.LeadInArcCenterPoint = unitPoint10;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadInAngle = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                        }
                                        double leadInDirection = num - 90.0 - leadInAngle;
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, bool0: true);
                                    }
                                    if (leadPoint1.IsLeadOutAsArcSelected)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double num30 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint unitPoint11 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), leadOutRadius, bool0: false);
                                            double num13 = num + num30;
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint11, leadOutRadius, num13, bool0: true);
                                            leadPoint1.LeadOutArcCenterPoint = unitPoint11;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            leadOutAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                        }
                                        double num13 = num + 90.0 + leadOutAngle;
                                        if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                        {
                                            num13 = num - 90.0 - leadOutAngle;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, num13, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                                        {
                                            double num31 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                            UnitPoint unitPoint12 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, bool0: false);
                                            double leadInDirection = num - num31 + 180.0;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                leadInDirection = num - 180.0 + num31;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint12, leadInRadius, leadInDirection, bool0: true);
                                            leadPoint1.LeadInArcCenterPoint = unitPoint12;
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
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadInLength2, leadInDirection, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                        {
                                            double num32 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                            UnitPoint unitPoint13 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadOutRadius, bool0: false);
                                            double num13 = num + num32 + 180.0;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                num13 = num + 180.0 - num32;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint13, leadOutRadius, num13, bool0: true);
                                            leadPoint1.LeadOutArcCenterPoint = unitPoint13;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num13 = num - 90.0 + leadOutAngle;
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, leadOutLength2, num13, bool0: true);
                                    }
                                }
                                if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint1);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, bool0);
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
                                    CommonEnums.EArc3PDirection direction = bool0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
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
                                    flag5 = true;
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
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints[index], polylinePoints[index + 1], meetPoint, bool0: false);
                                        count2 = index;
                                        break;
                                    }
                                }
                                double leadInDirection;
                                double num13;
                                if (bool0)
                                {
                                    leadInDirection = 180.0 + num - leadInAngle;
                                    num13 = num + leadOutAngle;
                                }
                                else
                                {
                                    leadInDirection = 180.0 + num - leadInAngle;
                                    num13 = num + leadOutAngle;
                                }
                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInLength, leadInDirection, bool0: true);
                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutLength, num13, bool0: true);
                                if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint1);
                                }
                                isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, bool0);
                                if (!isValidLeadInOutPoints)
                                {
                                    leadPoint1.LeadInPoint = OppositePointOnCircle(unitPoint, leadInLength, leadInDirection);
                                    leadPoint1.LeadOutPoint = OppositePointOnCircle(unitPoint, leadOutLength, num13);
                                    isValidLeadInOutPoints = LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, bool0);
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
                                    flag5 = true;
                                }
                                break;
                            }
                        case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                            {
                                EllipseTool? ellipseTool = ellipse;
                                CommonEnums.EArc3PDirection eArc3PDirection = bool0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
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
                                    int num7 = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                    if (num7 != -1)
                                    {
                                        num7 = (num7 == 0) ? (thirdDrawObjects.Count - 1) : (num7 - 1);
                                        thirdDrawObject = thirdDrawObjects[num7];
                                    }
                                    leadPoint1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                    UnitPoint firstUnitPoint = thirdDrawObject.ShapeParam.Points[0];
                                    UnitPoint secondUnitPoint = thirdDrawObject.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                                    if (bool0)
                                    {
                                        if (flag7)
                                        {
                                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                                            {
                                                double num8 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, bool0: false);
                                                double num9 = LineHelper.LineAngle(unitPoint2, leadPoint1.LiloPointOnShape);
                                                double leadInDirection = num9 - num8;
                                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadInRadius, leadInDirection, bool0: true);
                                                leadPoint1.LeadInArcCenterPoint = unitPoint2;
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
                                                double num11 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, bool0: false);
                                                double num12 = LineHelper.LineAngle(unitPoint3, leadPoint1.LiloPointOnShape);
                                                double num13 = num12 + num11;
                                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, leadOutRadius, num13, bool0: true);
                                                leadPoint1.LeadOutArcCenterPoint = unitPoint3;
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
                                        if (flag9)
                                        {
                                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                                            {
                                                double num14 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, bool0: false);
                                                double num15 = LineHelper.LineAngle(unitPoint4, leadPoint1.LiloPointOnShape);
                                                double leadInDirection = num15 - num14;
                                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, leadInRadius, leadInDirection, bool0: true);
                                                leadPoint1.LeadInArcCenterPoint = unitPoint4;
                                            }
                                            else
                                            {
                                                leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                                leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                            }
                                        }
                                        if (flag10)
                                        {
                                            if (leadOutRadius != 0.0 && leadOutLength != 0.0)
                                            {
                                                double num16 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                                UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, bool0: false);
                                                double num17 = LineHelper.LineAngle(unitPoint5, leadPoint1.LiloPointOnShape);
                                                double num13 = num17 + num16;
                                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint5, leadOutRadius, num13, bool0: true);
                                                leadPoint1.LeadOutArcCenterPoint = unitPoint5;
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
                                    isValidLeadInOutPoints = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint1, bool0);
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
                                        int num18 = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                        drawObjects.Add(ellipsePolyLineAtAngle);
                                        if (num18 != thirdDrawObjects.Count - 1)
                                        {
                                            drawObjects.AddRange(thirdDrawObjects.Skip(num18 + 1));
                                        }
                                        if (num18 > 0)
                                        {
                                            drawObjects.AddRange(thirdDrawObjects.Take(num18));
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
                                if (flag5)
                                {
                                    contourToReorder.CloseShapeParam.DrawingObjects.Add(drawObjects[0]);
                                    if (num2 != otherDrawObjects.Count - 1)
                                    {
                                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects.Skip(num2 + 1));
                                    }
                                    if (num2 > 0)
                                    {
                                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects.Take(num2));
                                    }
                                    contourToReorder.CloseShapeParam.DrawingObjects.Add(drawObjects[1]);
                                }
                                else
                                {
                                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects.Skip(num2));
                                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects.Take(num2));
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
                            List<IDrawObject>? fourthDrawObjects = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(leadPoint1.DrawObjects, leadPoint1.CuttingDirection, isOuterShape: true, bool3: false);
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
                    if (bool0 || oldLeadPoint?.IsGeneratedBasedOnNewStrategy != true || isValidLeadInOutPoints || flag11)
                    {
                        if (isValidLeadInOutPoints && !activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                        {
                            ResetLeadOut(leadPoint1);
                        }
                        return isValidLeadInOutPoints;
                    }
                    break;
                }
                flag11 = true;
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

        private static UnitPoint OppositePointOnCircle(UnitPoint meetPoint, double value6, double leadInDirection)
        {
            return CircleHelper.PointOnCircle(meetPoint, value6, 180.0 + leadInDirection, bool0: true);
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

        private static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, List<IDrawObject> drawObjects, int otherDrawObjectIndex, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool leadRejected, bool canUseAlternativeLeadSettings, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0, bool bool5 = true)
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
            if (bool5)
            {
                startPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, drawObject, tryLeadAt0);
            }
            return TryPlaceOuterLeads(bevelCuttingType0, drawObjects, otherDrawObjectIndex, startPoint, contour, contourToReorder, nestedShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, leadLocationStrategy0, tryLeadAt0);
        }

        public static bool GetBevelOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, List<IDrawObject> drawObjects, int thirdDrawObjectIndex, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool leadRejected, bool canUseAlternativeLeadSettings, bool bool3, bool onMove = false)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            ArgumentNullException.ThrowIfNull(contour);
            ArgumentNullException.ThrowIfNull(contourToReorder);
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool flag = leadPoint.DrawObjects.Any(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            if (bool3)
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
                bool flag2 = false;
                if ((flag2 = TrySetBevelOuterLeads(bevelCuttingType0, drawObjects, thirdDrawObjectIndex, startPoint, contour, contourToReorder, nestedShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, bool3, onMove: onMove)) && (drawObjects.Count != 1 || drawObjects[0].ObjectType != CommonEnums.EShape.Circle))
                {
                    flag2 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: true, hasPartialBevel: false, bool4: false);
                }
                if (!flag2)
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
                return flag2;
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
            bool flag2 = contour.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
            List<IDrawObject> thirdDrawObjects = drawObjects;
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool flag3 = leadPoint.DrawObjects.Any(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            if (isBisectPoint)
            {
                flag3 = false;
            }
            List<LoopDetails> otherLoopDetails = [];
            if (flag3)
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
                if (flag3)
                {
                    loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(startPoint, otherLoopDetails);
                    ArgumentNullException.ThrowIfNull(contourToReorder);
                    LeadHelper.AddLoops(otherLoopDetails, loopDetails, contourToReorder.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(otherLoopDetails, loopDetails, contour.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(otherLoopDetails, loopDetails, drawObjects);
                    contour.InvalidateContourRegion();
                }
                if (flag3 && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(startPoint))
                {
                    loopDetails = null;
                    RestoreLoops(otherLoopDetails, contourToReorder, contour, drawObjects);
                }
                bool flag4 = false;
                thirdDrawObjectIndex = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject);
                IDrawObject firstDrawObject = otherDrawObjects.First();
                IDrawObject secondDrawObject = otherDrawObjects.Last();
                isBisectPoint = IsBisectPoint(firstDrawObject, secondDrawObject, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape);
                if (!flag2 && isBisectPoint)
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
                    if (flag2)
                    {
                        leadPoint.LiloPointOnShape = updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape;
                    }
                    Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(thirdDrawObjects, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, 3.0);
                    if (tuple == null)
                    {
                        return false;
                    }
                    int item = tuple.Item1;
                    flag4 = TryUpdateOuterLeads(updateLeadPointInput0, contourToReorder.CloseShapeParam.DrawingObjects, item, thirdDrawObjects, contour, contourToReorder, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isBisectPoint, CuttingOrderHelper.GetDefaultLeadLocation());
                }
                else
                {
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
                    {
                        ShapeHelper.ReverseShapes(ref otherDrawObjects);
                    }
                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                    if (flag2)
                    {
                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(thirdDrawObjects);
                    }
                    else
                    {
                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                    }
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    if (flag2)
                    {
                        contour.CloseShapeParam.DrawingObjects.AddRange(thirdDrawObjects);
                    }
                    else
                    {
                        contour.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                    }
                    flag4 = TryUpdateOuterLeads(updateLeadPointInput0, thirdDrawObjects, 0, otherDrawObjects, contour, contourToReorder, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isBisectPoint, CuttingOrderHelper.GetDefaultLeadLocation());
                }
                if (flag4)
                {
                    flag2 = drawObjects.Count == 1 && drawObjects[0].ObjectType == CommonEnums.EShape.Circle;
                    flag4 = (leadPoint.LeadCuttingDirection.ManualCuttingDirection == leadPoint.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, updateLeadPointInput0.BevelType, isOuterShape: true, hasPartialBevel: false, bool4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint, updateLeadPointInput0.BevelType, isOuterShape: true, hasPartialBevel: false, bool4: false);
                }
                ClearSavedEdgeEndpoints();
                MOldLeadPoint = null;
                return flag4;
            }
            if (flag3)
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
            bool flag2 = contour.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
            bool leadRejected = false;
            _ = Configuration.GetConfiguration();
            bool flag3;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            List<IDrawObject> drawObjects = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.CloneWithSameId(bool0: true);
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
            flag3 = false;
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
            int int0 = item;
            ArgumentNullException.ThrowIfNull(contourToReorder);
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            if (flag2)
            {
                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(firstDrawObjects);
            }
            else
            {
                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            }
            contour.CloseShapeParam.DrawingObjects.Clear();
            if (flag2)
            {
                contour.CloseShapeParam.DrawingObjects.AddRange(firstDrawObjects);
            }
            else
            {
                contour.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            }
            return (flag = GetBevelInnerCloseShapeLeadPointUsingFormulasV2(updateLeadPointInput0, firstDrawObjects, int0, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, drawObjects, contour, contourToReorder, updateLeadPointInput0.NestedShapesOrEmpty, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, flag3))
                ? flag
                : flag;
        }

        internal static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, LeadPoint leadPoint, LeadPoint? mOldLeadPoint, List<CAMShapeTool> nestedShapes, double hitWidth, int shapeIndexAtPoint, UnitPoint meetPoint, ref bool isAllowedToValidate, Func<bool>? func27, bool canUseAlternativeLeadSettings, bool isClickedOnLoop, CommonEnums.TryLeadAt tryLeadAt0, bool bool4 = false)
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
            bool flag2 = TryPlaceOuterLeads(bevelCuttingType0, drawObjects, shapeIndexAtPoint, meetPoint, closeShapeTool, closeShape, nestedShapes, ref leadPoint, ref isAllowedToValidate, ref leadRejected, canUseAlternativeLeadSettings, CuttingOrderHelper.GetDefaultLeadLocation(), tryLeadAt0);
            MOldLeadPoint = null;
            if (bool4 && flag2)
            {
                List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: true, bool3: false);
                if (list is not null && flag2)
                {
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(list);
                    flag2 = TryApplyLeadBevels(leadPoint);
                }
                else
                {
                    flag2 = false;
                }
                if (!flag2)
                {
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(drawObjects);
                    closeShape.CloseShapeParam.DrawingObjects.Clear();
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                }
            }
            if (!flag2)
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
            return flag2;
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
                                    bool flag4 = true;
                                    if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject nextObject = GetNextObject(otherDrawObject, drawObjects);
                                        if (nextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            flag4 = false;
                                            if (!(placed = TryPlaceOuterLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject previousObject = GetPreviousObject(drawObject, drawObjects);
                                        if (previousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            flag4 = false;
                                            if (!(placed = TryPlaceOuterCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        placed = TryPlaceOuterCurveCurveLead(curve, curve2, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, ref validate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                {
                                    bool flag4 = true;
                                    if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject otherNextObject = GetNextObject(otherDrawObject, drawObjects);
                                        if (otherNextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            flag4 = false;
                                            if (!(placed = TryPlaceOuterLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                        if (otherNextObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                        {
                                            flag4 = false;
                                            if (!(placed = TryPlaceOuterCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        placed = TryPlaceOuterCurveLineLead(curve, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: false, ref validate, ref leadRejected, useAlternativeSettings);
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
                                    bool flag3 = true;
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject otherPreviousObject = GetPreviousObject(drawObject, drawObjects);
                                        if (otherPreviousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            flag3 = false;
                                            if (!(placed = TryPlaceOuterLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                flag3 = true;
                                            }
                                        }
                                        if (otherPreviousObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                        {
                                            flag3 = false;
                                            if (!(placed = TryPlaceOuterLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                flag3 = true;
                                            }
                                        }
                                    }
                                    if (flag3)
                                    {
                                        placed = TryPlaceOuterLineCurveLead(leadEdgeLine, curve3, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: false, ref validate, ref leadRejected, useAlternativeSettings);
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
                bool flag5 = false;
                bool flag6 = false;
                if (num != -1)
                {
                    flag5 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[num]);
                }
                if (previousIndex2 != -1)
                {
                    flag6 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[previousIndex2]);
                }
                if (flag5)
                {
                    IDrawObject drawObject3 = drawingObjects[num];
                    placed = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint, drawObject3, contour, configuration, nestedShapes, bool0: true, validate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                }
                if (flag6)
                {
                    IDrawObject drawObject4 = drawingObjects[previousIndex2];
                    placed = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint, drawObject4, contour, configuration, nestedShapes, bool0: false, validate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                }
            }
            if (placed && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                int num2 = -1;
                num2 = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(num2)];
                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(num2));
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
            bool flag2 = false;
            if (!isBisectPoint)
            {
                switch (otherDrawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case { ObjectType: CommonEnums.EShape.Curve }:
                                flag2 = TryUpdateOuterCurveLead(curve, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, leadLocationStrategy);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = leadPoint.Type == BevelCuttingType.Side
                                    ? TryUpdateOuterCurveLineLead(curve, previousEdgeLine, liloPointOnShape, contour, nestedShapes, configuration, ref leadPoint, flag9: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings)
                                    : TrySetBevelOuterCurveLineLead(curve, previousEdgeLine, null, liloPointOnShape, contour, contourToReorder, nestedShapes, configuration, firstDrawObjects.Count, ref leadPoint, flag9: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, isUpdate: true);
                                break;
                            default:
                                break;
                        }
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                flag2 = leadPoint.Type == BevelCuttingType.Side
                                    ? TryUpdateOuterLineCurveLead(leadEdgeLine, curve2, liloPointOnShape, contour, nestedShapes, configuration, ref leadPoint, flag9: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings)
                                    : TryUpdateBevelOuterLineCurveLead(leadEdgeLine, curve2, liloPointOnShape, contour, nestedShapes, configuration, ref leadPoint, flag9: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = (leadPoint.Type != BevelCuttingType.Side) ? TrySetBevelOuterLineLineLead(leadEdgeLine, previousEdgeLine, null, liloPointOnShape, contour, contourToReorder, nestedShapes, configuration, firstDrawObjects.Count, ref leadPoint, acrossTransition: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, onMove: false) : TryUpdateOuterLineLineLead(leadEdgeLine, previousEdgeLine, liloPointOnShape, contour, nestedShapes, configuration, ref leadPoint, acrossTransition: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        flag2 = TryUpdateOuterCircleLead(circle, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        flag2 = TryPlaceOuterEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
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
                        flag2 = (leadPoint.Type != BevelCuttingType.Side) ? TryUpdateBevelOuterCurveLead(curve3, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings) : TryUpdateOuterCurveLead(curve3, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings, leadLocationStrategy);
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        flag2 = leadPoint.Type == BevelCuttingType.Side
                            ? GetLeadOnLineBisect(leadEdgeLine, liloPointOnShape, contourToReorder, ref leadPoint, configuration)
                            : drawObject is LineTool previousLine && TryUpdateBevelOuterLineLineLead(leadEdgeLine, previousLine, liloPointOnShape,
                                contour, nestedShapes, configuration, ref leadPoint, acrossTransition: false, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                        break;
                    case CircleTool circle2 when circle2.ObjectType == CommonEnums.EShape.Circle:
                        flag2 = (leadPoint.Type != BevelCuttingType.Side) ? TryUpdateBevelOuterCircleLead(circle2, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings) : TryUpdateOuterCircleLead(circle2, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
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
                bool flag3 = false;
                bool flag4 = false;
                if (num != -1)
                {
                    flag3 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[num]);
                }
                if (previousIndex2 != -1)
                {
                    flag4 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[previousIndex2]);
                }
                if (flag3)
                {
                    IDrawObject thirdDrawObject = drawingObjects[num];
                    flag2 = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint, thirdDrawObject, contour, configuration, nestedShapes, bool0: true, isAllowedToValidate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                }
                if (flag4)
                {
                    IDrawObject fourthDrawObject = drawingObjects[previousIndex2];
                    flag2 = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint, fourthDrawObject, contour, configuration, nestedShapes, bool0: false, isAllowedToValidate, ref leadRejected, useAlternativeSettings, leadLocationStrategy, tryLeadAt);
                }
            }
            if (flag2)
            {
                if (!TryApplyLeadBevels(leadPoint))
                {
                    return false;
                }
                UpdatePiercingHole(leadPoint, configuration);
            }
            return flag2;
        }

        private static bool GetBevelInnerCloseShapeLeadPointUsingFormulasV2(UpdateLeadPointInput updateLeadPointInput0, IReadOnlyList<IDrawObject> firstDrawObjects, int int0, UnitPoint meetPoint, List<IDrawObject> secondDrawObjects, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool leadRejected, bool useAlternativeSettings, bool bool3)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            ArgumentNullException.ThrowIfNull(firstDrawObjects);
            ArgumentNullException.ThrowIfNull(secondDrawObjects);
            ArgumentNullException.ThrowIfNull(nestedShapes);
            ArgumentNullException.ThrowIfNull(contour);
            ArgumentNullException.ThrowIfNull(contourToReorder);
            ArgumentNullException.ThrowIfNull(leadPoint);
            bool flag = contour.CloseShapeParam.DrawingObjects is [{ ObjectType: CommonEnums.EShape.Circle }, ..];
            if (int0 < 0 || int0 >= secondDrawObjects.Count || (flag && int0 >= firstDrawObjects.Count))
            {
                return false;
            }
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject? drawObject2 = firstDrawObjects.FirstOrDefault(drawObject3 => !drawObject3.ShapeParam.IsGeneratedObject() && drawObject3.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject2, updateLeadPointInput0.BevelType);
            int previousIndex = ShapeHelper.GetPreviousIndex(int0, secondDrawObjects.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int0, secondDrawObjects.Count);
            IDrawObject drawObject = secondDrawObjects[previousIndex];
            IDrawObject otherDrawObject = flag ? firstDrawObjects[int0] : secondDrawObjects[int0];
            IDrawObject item = secondDrawObjects[nextIndex];
            bool flag2 = false;
            if (!bool3)
            {
                switch (otherDrawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                flag2 = TryUpdateFormulaInnerCurveCurveLead(curve, curve2, meetPoint, contour, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = TrySetFormulaInnerCurveLineLead(curve, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, firstDrawObjects.Count, ref leadPoint, flag9: false, ref isAllowedToValidate, ref leadRejected, isUpdate: true);
                                break;
                            default:
                                break;
                        }
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        switch (drawObject)
                        {
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                                flag2 = TryUpdateFormulaInnerLineCurveLead(leadEdgeLine, curve3, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, firstDrawObjects.Count, ref leadPoint, flag9: false, ref isAllowedToValidate, ref leadRejected);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = TryPlaceInnerLineLineLead(leadEdgeLine, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, firstDrawObjects.Count, ref leadPoint, acrossTransition: false, ref isAllowedToValidate, ref leadRejected, useFormula: true);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        flag2 = TryUpdateFormulaInnerCircleLead(circle, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        flag2 = TryPlaceOuterEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, useAlternativeSettings);
                        break;
                    default:
                        break;
                }
            }
            if (!flag2 && updateLeadPointInput0.WarnIntersectionAction != null)
            {
                _ = updateLeadPointInput0.WarnIntersectionAction();
                if (LeadPartCheckState.AllowPiercingOverlap)
                {
                    flag2 = true;
                }
            }
            if (flag2)
            {
                int num = -1;
                num = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(item) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(num)];
                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(list);
                flag2 = (leadPoint.LeadCuttingDirection.ManualCuttingDirection == leadPoint.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, updateLeadPointInput0.BevelType, isOuterShape: false, hasPartialBevel: false, bool4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint, updateLeadPointInput0.BevelType, isOuterShape: false, hasPartialBevel: false, bool4: false);
                if (!flag2)
                {
                    RestoreSavedEdgeEndpoints(firstDrawObjects);
                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(firstDrawObjects);
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    contour.CloseShapeParam.DrawingObjects.AddRange(firstDrawObjects);
                    return flag2;
                }
            }
            if (flag2)
            {
                UpdatePiercingHole(leadPoint, configuration);
            }
            return flag2;
        }

        public static bool GetLeadOnLineBisect(LineTool line, UnitPoint meetPoint, CloseShapeTool contour, ref LeadPoint leadPoint, Configuration configuration)
        {
            ArgumentNullException.ThrowIfNull(contour);
            ArgumentNullException.ThrowIfNull(configuration);
            _ = contour.CloseShapeParam.DrawingObjects[0].ObjectType;
            bool flag = true;
            bool flag2 = false;
            bool flag3 = false;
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
            bool flag5 = leadPoint.IsLeadOutAsArcSelected;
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
                flag5 = true;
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
                    double num3 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadInRadius, bool0: false);
                    double num4 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                    double leadInDirection = num4 - num3;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        leadInDirection = num4 + num3;
                    }
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, bool0: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
            }
            if (flag5)
            {
                if (flag5 && (leadOutRadius == 0.0 || leadOutLength == 0.0))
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
                    double num6 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), leadOutRadius, bool0: false);
                    double num7 = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                    double leadOutDirection = num7 + num6;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        leadOutDirection = num7 - num6;
                    }
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutDirection, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                }
            }
            flag2 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: false);
            if (flag2 && flag3)
            {
                List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: true, bool3: false);
                if (list is not null && flag2)
                {
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(list);
                    flag2 = TryApplyLeadBevels(leadPoint);
                }
                else
                {
                    flag2 = false;
                }
                if (!flag2)
                {
                    return false;
                }
            }
            return flag2;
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
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, bool0: true, bool1: true);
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
                double num5;
                double num6;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = num5 + 180.0;
                double leadOutDirection = num6 + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, bool0: true, bool1: true);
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
                double num5;
                double num6;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = num5 + 180.0;
                double leadOutDirection = num6 + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadInDirection = num5 + 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadOutDirection = num6 - 180.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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

        private static bool TryPlaceOuterLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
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
            if (flag9)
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
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    flag3 = true;
                }
                if (!useAlternativeSettings && lengthsModified)
                {
                    double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutRadius = precedingCurve.CurveParam.Radius;
                    leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                    if (flag3)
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
                double num4;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                leadInDirection = num4 + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double lineAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint.IsLeadOutAsArcSelected = false;
                        double leadOutDirection = lineAngle - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, leadOutDirection, bool0: true);
                        leadPoint.LeadOutLength = leadOutLength2;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        double num8 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, bool0: false);
                        double leadOutAngle = lineAngle + num8 + 180.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, leadOutAngle, bool0: true);
                        leadPoint.LeadOutArcCenterPoint = unitPoint;
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag3)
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
                if (placed && flag9 && transitionCurve is { } transition)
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

        private static bool TryUpdateOuterLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, UnitPoint meetPoint, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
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
            if (flag9)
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
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    flag3 = true;
                }
                double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
                if (!useAlternativeSettings && lengthsModified && !leadPoint.IsModified)
                {
                    leadInLength = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadOutRadius = precedingCurve.CurveParam.Radius;
                    leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                    if (flag3)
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
                double num4;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                leadInDirection = num4 + 180.0;
                _ = leadPoint.LeadCuttingDirection.ManualCuttingDirection;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double lineAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint.IsLeadOutAsArcSelected = false;
                        double leadOutDirection = lineAngle - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, leadOutDirection, bool0: true);
                        leadPoint.LeadOutLength = leadOutLength2;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        double num8 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, bool0: false);
                        double leadOutAngle = lineAngle + num8 + 180.0;
                        if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            leadOutAngle = lineAngle - num8 + 180.0;
                        }
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, leadOutAngle, bool0: true);
                        leadPoint.LeadOutArcCenterPoint = unitPoint;
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag3)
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

        private static bool TryPlaceOuterCurveLineLead(CurveTool edgeCurve, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength = 0.0;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double num3 = 0.0;
            double leadOutRadius = 0.0;
            double leadOutArcLength = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                num3 = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                leadOutArcLength = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (flag9)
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
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                {
                    flag3 = true;
                }
                if (!useAlternativeSettings && lengthsModified)
                {
                    num3 = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadInRadius = edgeCurve.CurveParam.Radius;
                    leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                    if (flag3)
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
                        num3 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double leadOutDirection;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (flag9)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                }
                if (num3 != 0.0 && leadInRadius != 0.0)
                {
                    double lineAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint.IsLeadInAsArcSelected = false;
                        double leadInDirection = lineAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    else
                    {
                        double num9 = num3 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, bool0: false);
                        double leadInAngle = lineAngle - num9 + 180.0;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = num3;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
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
                leadOutDirection = num5 + 180.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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
                if (placed && flag9 && transitionCurve is { } transition)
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
            double num2 = 0.0;
            double leadOutRadius = 0.0;
            double leadOutLength = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength2 = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                num2 = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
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
                        bool flag7 = false;
                        bool flag8 = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                        {
                            flag7 = true;
                        }
                        if (!useAlternativeSettings)
                        {
                            leadInRadius = 3.0 * cuttingOffset;
                            num2 = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                            leadOutRadius = 3.0 * cuttingOffset;
                            leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                            if (flag7)
                            {
                                BevelCuttingType transitType5 = LeadPoint.GetTransitType(edgeCurve);
                                double extraOffsetDistance5 = GetExtraOffsetDistance(edgeCurve, transitType5);
                                leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance5;
                            }
                            if (flag8)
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
                        if (num2 != 0.0 && leadInRadius != 0.0)
                        {
                            if (flag7)
                            {
                                leadPoint.IsLeadInAsArcSelected = false;
                                double num16 = curveBisectorAngle;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, num16, bool0: true);
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            }
                            else
                            {
                                double num17 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(curveBisectorAngle), leadInRadius, bool0: false);
                                double leadInAngle3 = curveBisectorAngle - num17 + 180.0;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInAngle3, bool0: true);
                                leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                                leadPoint.LeadInLength = num2;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInAngle = leadInAngle3;
                            }
                        }
                        else if (flag7)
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
                            if (flag8)
                            {
                                leadPoint.IsLeadOutAsArcSelected = false;
                                double num18 = curveBisectorAngle - 45.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, num18, bool0: true);
                                leadPoint.LeadOutLength = leadOutLength2;
                                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            }
                            else
                            {
                                double num19 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(curveBisectorAngle), leadOutRadius, bool0: false);
                                double leadOutAngle3 = curveBisectorAngle + num19 + 180.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle3, bool0: true);
                                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutRadius = leadOutRadius;
                                leadPoint.LeadOutAngle = leadOutAngle3;
                            }
                        }
                        else if (flag8)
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
                            int number7 = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(edgeCurve);
                            if (TryStartContourAtCornerArc(ref contourToReorder, ref edgeCurve, ref leadPoint, number7, originalObjectCount, curveBisectorAngle))
                            {
                                placed = true;
                            }
                        }
                        break;
                    }
                case CommonEnums.TryLeadAt.MidPoint:
                    {
                        leadPoint.LiloPointOnShape = edgeCurve.CurveParam.ArcCenter;
                        bool flag5 = false;
                        bool flag6 = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                        {
                            flag5 = true;
                        }
                        if (!useAlternativeSettings)
                        {
                            leadInRadius = 3.0 * cuttingOffset;
                            num2 = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                            leadOutRadius = 3.0 * cuttingOffset;
                            leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                            if (flag5)
                            {
                                BevelCuttingType transitType3 = LeadPoint.GetTransitType(edgeCurve);
                                double extraOffsetDistance3 = GetExtraOffsetDistance(edgeCurve, transitType3);
                                leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance3;
                            }
                            if (flag6)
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
                        if (num2 != 0.0 && leadInRadius != 0.0)
                        {
                            if (flag5)
                            {
                                leadPoint.IsLeadInAsArcSelected = false;
                                double num11 = bisectorAngle;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, num11, bool0: true);
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            }
                            else
                            {
                                double num12 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle), leadInRadius, bool0: false);
                                double leadInAngle2 = bisectorAngle - num12 + 180.0;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, leadInAngle2, bool0: true);
                                leadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                                leadPoint.LeadInLength = num2;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInAngle = leadInAngle2;
                            }
                        }
                        else if (flag5)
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
                            if (flag6)
                            {
                                leadPoint.IsLeadOutAsArcSelected = false;
                                double num13 = bisectorAngle - 45.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, num13, bool0: true);
                                leadPoint.LeadOutLength = leadOutLength2;
                                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            }
                            else
                            {
                                double num14 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle), leadOutRadius, bool0: false);
                                double leadOutAngle2 = bisectorAngle + num14 + 180.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadOutRadius, leadOutAngle2, bool0: true);
                                leadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutRadius = leadOutRadius;
                                leadPoint.LeadOutAngle = leadOutAngle2;
                            }
                        }
                        else if (flag6)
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
                            int number8 = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(edgeCurve);
                            if (TryStartContourAtCornerArc(ref contourToReorder, ref edgeCurve, ref leadPoint, number8, originalObjectCount, bisectorAngle))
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
                        bool flag3 = false;
                        bool flag4 = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                        {
                            flag3 = true;
                        }
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                        {
                            flag4 = true;
                        }
                        if (!useAlternativeSettings && lengthsModified)
                        {
                            leadInRadius = 3.0 * cuttingOffset;
                            num2 = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                            leadOutRadius = 3.0 * cuttingOffset;
                            leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                            if (flag3)
                            {
                                BevelCuttingType transitType = LeadPoint.GetTransitType(edgeCurve);
                                double extraOffsetDistance = GetExtraOffsetDistance(edgeCurve, transitType);
                                leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance;
                            }
                            if (flag4)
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
                                num2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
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
                        if (num2 != 0.0 && leadInRadius != 0.0)
                        {
                            double num4 = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                            {
                                num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                            }
                            if (flag3)
                            {
                                leadPoint.IsLeadInAsArcSelected = false;
                                double leadInDirection = num4;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            }
                            else
                            {
                                double num6 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), leadInRadius, bool0: false);
                                double leadInAngle = num4 - num6 + 180.0;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                                leadPoint.LeadInArcCenterPoint = unitPoint;
                                leadPoint.LeadInLength = num2;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInAngle = leadInAngle;
                            }
                        }
                        else if (flag3)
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
                            double num7 = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                            {
                                num7 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                            }
                            if (flag4)
                            {
                                leadPoint.IsLeadOutAsArcSelected = false;
                                double leadOutDirection = num7 - 45.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, leadOutDirection, bool0: true);
                                leadPoint.LeadOutLength = leadOutLength2;
                                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            }
                            else
                            {
                                double num9 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                UnitPoint thirdLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num7), leadOutRadius, bool0: false);
                                double leadOutAngle = num7 + num9 + 180.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(thirdLeadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
                                leadPoint.LeadOutArcCenterPoint = thirdLeadOutArcCenterPoint;
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutRadius = leadOutRadius;
                                leadPoint.LeadOutAngle = leadOutAngle;
                            }
                        }
                        else if (flag4)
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
            double value6 = 0.0;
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
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint, drawingObjects, ref leadInRadius, ref leadInLength, ref leadInLength2, ref value6, ref leadOutRadius, ref leadOutLength, ref secondLeadOutLength, ref leadOutAngle2);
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
            bool flag2 = false;
            bool flag3 = false;
            if (LeadPoint.IsSideAndBevelTransitionApplicable(curve))
            {
                flag2 = true;
            }
            if (!useAlternativeSettings && !leadPoint.IsModified)
            {
                leadInRadius = 3.0 * num;
                leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                leadOutRadius = 3.0 * num;
                leadOutLength = (1.5 * num) + MExtraOffsetDistance;
                if (flag2)
                {
                    BevelCuttingType transitType = LeadPoint.GetTransitType(curve);
                    double extraOffsetDistance = GetExtraOffsetDistance(curve, transitType);
                    leadInLength2 = (2.0 * num) + extraOffsetDistance;
                }
                if (flag3)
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
                if (flag2)
                {
                    leadPoint.IsLeadInAsArcSelected = false;
                    double leadInDirection = lineAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength2, leadInDirection, bool0: true);
                    leadPoint.LeadInLength = leadInLength2;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                }
                else
                {
                    double num4 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, bool0: false);
                    double leadInAngle = lineAngle - num4 + 180.0;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        leadInAngle = lineAngle + num4 + 180.0;
                    }
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInAngle, bool0: true);
                    leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInAngle = leadInAngle;
                }
            }
            else if (flag2)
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
                if (flag3)
                {
                    leadPoint.IsLeadOutAsArcSelected = false;
                    double leadOutDirection = lineAngle - 45.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, secondLeadOutLength, leadOutDirection, bool0: true);
                    leadPoint.LeadOutLength = secondLeadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                else
                {
                    double num6 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, bool0: false);
                    double leadOutAngle = lineAngle + num6 + 180.0;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        leadOutAngle = lineAngle - num6 + 180.0;
                    }
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutRadius = leadOutRadius;
                    leadPoint.LeadOutAngle = leadOutAngle;
                }
            }
            else if (flag3)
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
            double num2;
            double leadOutRadius = 0.0;
            double num3 = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num3 = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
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
                num2 = (leadInRadius * 2.0 * 3.14 / 2.0) + MExtraOffsetDistance;
                leadOutRadius = 2.0 * cuttingOffset;
                num3 = (leadOutRadius * 2.0 * 3.14 / 4.0) + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius, ref num3);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                num2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                num3 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }
            int num5 = -45;
            int num6 = 45;
            int num7 = 8;
            switch (leadLocationStrategy)
            {
                case CommonEnums.LeadLocationStrategy.BottomRight:
                case CommonEnums.LeadLocationStrategy.RightBottom:
                    num5 = -45;
                    break;
                case CommonEnums.LeadLocationStrategy.BottomLeft:
                case CommonEnums.LeadLocationStrategy.LeftBottom:
                    num5 = 225;
                    break;
                case CommonEnums.LeadLocationStrategy.TopLeft:
                case CommonEnums.LeadLocationStrategy.LeftTop:
                    num5 = 135;
                    break;
                case CommonEnums.LeadLocationStrategy.TopRight:
                case CommonEnums.LeadLocationStrategy.RightTop:
                    num5 = 45;
                    break;
                default:
                    break;
            }
            int num8 = 0;
            while (true)
            {
                if (num8 < num7)
                {
                    if (num5 == -45)
                    {
                        num5 = 315;
                    }
                    leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, num5, bool0: true);
                    if (num2 != 0.0 && leadInRadius != 0.0)
                    {
                        double leadInDirection = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        leadInDirection = num5 + 180 - leadInDirection;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadInRadius, bool0: false);
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = num2;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInDirection;
                    }
                    else
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    if (num3 != 0.0 && leadOutRadius != 0.0)
                    {
                        double leadOutDirection = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        leadOutDirection = num5 - 180 + leadOutDirection;
                        UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadOutRadius, bool0: false);
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutDirection, bool0: true);
                        leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                        leadPoint.LeadOutLength = num3;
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
                    if (num5 == 315)
                    {
                        num5 = -45;
                    }
                    num5 += num6;
                    num8++;
                    continue;
                }
                return flag;
            }
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            double endAngle = (num5 + 180.0) % 360.0;
            CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, num5, endAngle)
            {
                Direction = CommonEnums.EArc3PDirection.kCW
            };
            CurveParameter shapeParam = curveParameter;
            contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
            CurveParameter otherCurveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, endAngle, num5)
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
            double num2;
            double leadOutRadius = 0.0;
            double num3 = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num3 = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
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
                num2 = (leadInRadius * 2.0 * 3.14 / 2.0) + MExtraOffsetDistance;
                leadOutRadius = 2.0 * cuttingOffset;
                num3 = (leadOutRadius * 2.0 * 3.14 / 4.0) + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius, ref num3);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                num2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                num3 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }
            double lineAngle;
            lineAngle = LineHelper.LineAngle(circle.CircleParam.CenterPoint, leadPoint.LiloPointOnShape);
            if (leadPoint.LiloPointOnShape.IsEmpty || leadPoint.LiloPointOnShape.IsNull || leadPoint.LiloPointOnShape.IsNaN || leadPoint.LiloPointOnShape.IsZero)
            {
                leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, lineAngle, bool0: true);
            }
            if (num2 != 0.0 && leadInRadius != 0.0)
            {
                double leadInDirection = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                leadInDirection = (leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CCW) ? (lineAngle + 180.0 - leadInDirection) : (lineAngle - 180.0 + leadInDirection);
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, bool0: false);
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, bool0: true);
                leadPoint.LeadInArcCenterPoint = unitPoint;
                leadPoint.LeadInLength = num2;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInDirection;
            }
            else
            {
                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            if (num3 != 0.0 && leadOutRadius != 0.0)
            {
                double leadOutDirection = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                leadOutDirection = (leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? (lineAngle + 180.0 - leadOutDirection) : (lineAngle - 180.0 + leadOutDirection);
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, bool0: false);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutDirection, bool0: true);
                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                leadPoint.LeadOutLength = num3;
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
            double num2;
            double leadOutRadius = 0.0;
            double num3 = 0.0;
            if (useAlternativeSettings)
            {
                leadInLength = configuration.AlternativeLeadSettings.OuterLeadInLength;
                leadOutLength = configuration.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num3 = configuration.AlternativeLeadSettings.OuterLeadOutArcLength;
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
                num2 = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                leadOutRadius = 3.0 * cuttingOffset;
                num3 = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                if (configuration.IsLaserMachine)
                {
                    ResetValues(ref leadOutLength, ref leadOutRadius, ref num3);
                    ResetLeadOut(leadPoint);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                num2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: true);
                num3 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
            }

            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipse);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double length = (ellipse.EllipseParam.XRadius > ellipse.EllipseParam.YRadius) ? ellipse.EllipseParam.XRadius : ellipse.EllipseParam.YRadius;
            length += CommonConstants.MMScan;
            int num6 = -45;
            LineTool? ellipsePolyLineAtAngle;
            while (true)
            {
                if (num6 < 360)
                {
                    if (num6 == -45)
                    {
                        num6 = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipse.EllipseParam.CenterPoint, num6);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num7 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num7 != -1)
                        {
                            num7 = (num7 == 0) ? (list.Count - 1) : (num7 - 1);
                            drawObject = list[num7];
                        }
                        leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint firstUnitPoint = drawObject.ShapeParam.Points[0];
                        UnitPoint secondUnitPoint = drawObject.ShapeParam.Points[1];
                        double num8 = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                        if (num2 != 0.0 && leadInRadius != 0.0)
                        {
                            double num9 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num8 + 90.0), leadInRadius, bool0: false);
                            double num10 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            double leadInAngle = num10 - num9;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                            leadPoint.LeadInArcCenterPoint = unitPoint;
                            leadPoint.LeadInLength = num2;
                            leadPoint.LeadInRadius = leadInRadius;
                            leadPoint.LeadInAngle = leadInAngle;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutRadius != 0.0 && num3 != 0.0)
                        {
                            double num11 = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num8 + 90.0), leadOutRadius, bool0: false);
                            double num12 = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                            double leadOutAngle = num12 + num11;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                            leadPoint.LeadOutLength = num3;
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
                        if (num6 == 315)
                        {
                            num6 = -45;
                        }
                    }
                    num6 += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> drawObjects = [];
            int num13 = list.IndexOf(ellipsePolyLineAtAngle);
            drawObjects.Add(ellipsePolyLineAtAngle);
            if (num13 != list.Count - 1)
            {
                drawObjects.AddRange(list.Skip(num13 + 1));
            }
            if (num13 > 0)
            {
                drawObjects.AddRange(list.Take(num13));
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
            CommonEnums.DrawingObjectCollectionType drawingObjectCollectionType = ShapeHelper.GetCollectionType(drawObjects, flag9: true);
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
                        List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: false, bool3: false);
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

        public static bool GetInnerCloseShapeLeadPointForObjects(UpdateLeadPointInput updateLeadPointInput0, LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, bool isAllowedToValidate, bool bool1)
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
            CommonEnums.DrawingObjectCollectionType drawingObjectCollectionType = ShapeHelper.GetCollectionType(drawObjects, flag9: true);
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
                placed = TryUpdateBevelInnerArcShapeLead(updateLeadPointInput0.RequireOldLeadPoint(), updateLeadPointInput0.BevelType, drawObjects, item, closeShapeTool, closeShape, nestedShapes, configuration, ref leadPoint, ref isAllowedToValidate, ref leadRejected, bool1);
            }
            if (!placed)
            {
                CloseShapeTool targetCloseShape = updateLeadPointInput0.TargetShape as CloseShapeTool
                    ?? throw new InvalidOperationException();
                placed = MoveLeadInLeadOutPointsWithOriginalShapesV2(leadPoint, targetCloseShape, closeShape, ref leadPoint.LiloPointOnShape, bool0: true, 3.0, null, updateLeadPointInput0);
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
            string text2;
            if ((text2 = text.ToUpper(System.Globalization.CultureInfo.CurrentCulture)) != null && text2 == "PLASMA")
            {
                Dictionary<int, string> materialMasterByMachineId = MaterialMasterDataProvider.Instance.GetMaterialMasterByMachineId(machineId);
                if (materialMasterByMachineId.TryGetValue(materialId, out string? value) && (value.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("MILDSTEEL", StringComparison.Ordinal) || value.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("STAINLESSSTEEL", StringComparison.Ordinal) || value.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("ALUMINUM", StringComparison.Ordinal)))
                {
                    Dictionary<int, string> materialTypeNames = MaterialTypeDataProvider.Instance.GetMaterialTypeNames(materialId);
                    if (materialTypeNames.TryGetValue(materialTypeId, out string? value2) && (value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("30A", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("40A", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("80A", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("45A N2N2", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("45A F5N2", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("80A AIR AIR", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("80A F5N2", StringComparison.Ordinal)))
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
                        double num14 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                        double num15 = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint.LiloPointOnShape);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double num16 = num15 - num14;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, num16, bool0: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double num17 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double num18 = shapeAngle + num17;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num18, bool0: true);
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        bool flag2;
                        flag2 = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
                        if (!flag2)
                        {
                            flag2 = false;
                            leadRejected = true;
                        }
                        if (validate && flag2)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                flag2 = true;
                            }
                            else
                            {
                                flag2 = false;
                                leadRejected = true;
                            }
                        }
                        if (flag2 || index == drawObjects.Count - 1)
                        {
                            if (flag2)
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
                            return flag2;
                        }
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        double bisectorAngle = curveTool.CurveParam.GetCurveBisectorAngle();
                        UnitPoint arcCenter = curveTool.CurveParam.ArcCenter;
                        leadPoint.LiloPointOnShape = arcCenter;
                        bool flag3 = false;
                        if (!contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            bisectorAngle += 180.0;
                            flag3 = true;
                        }
                        if (!canUseAlternativeLeadSettings)
                        {
                            double radius2 = curveTool.CurveParam.Radius;
                            double num20 = radius2 * 2.0;
                            if (configuration2.IsLaserMachine)
                            {
                                if (num20 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint.LeadInRadius = leadInRadius;
                                    leadPoint.LeadInLength = leadInLength;
                                }
                            }
                            else if (num20.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num20 / 4.0;
                                leadInLength = 0.79 * num20;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInLength = leadInLength;
                            }
                        }
                        bool flag4 = true;
                        while (true)
                        {
                            if (leadInLength == 0.0 || leadInRadius == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double num21 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle + 180.0), leadInRadius, bool0: false);
                                double num22 = bisectorAngle - num21;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, num22, bool0: true);
                                leadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                            }
                            if (contourToReorder.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) || !flag4)
                            {
                                break;
                            }
                            bisectorAngle += 180.0;
                            flag4 = false;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double num23 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double num24 = bisectorAngle + 90.0 + num23;
                            if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                            {
                                num24 += 180.0;
                            }
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num24, bool0: true);
                            if (!contour.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead))
                            {
                                num24 += 180.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num24, bool0: true);
                            }
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        bool flag5;
                        flag5 = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
                        if (!flag5)
                        {
                            flag5 = false;
                            leadRejected = true;
                        }
                        if (validate && flag5)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint, nestedShapes))
                            {
                                flag5 = true;
                            }
                            else
                            {
                                flag5 = false;
                                leadRejected = true;
                            }
                        }
                        if (!flag5 && index != drawObjects.Count - 1)
                        {
                            break;
                        }
                        if (flag3)
                        {
                        }
                        if (flag5)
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
                        return flag5;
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
                            int num27 = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                            if (num27 != -1)
                            {
                                num27 = (num27 == 0) ? (thirdDrawObjects.Count - 1) : (num27 - 1);
                                drawObject2 = thirdDrawObjects[num27];
                            }
                            leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject2);
                            double num28 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadInRadius, bool0: false);
                            double num29 = LineHelper.LineAngle(thirdLeadInArcCenterPoint, leadPoint.LiloPointOnShape);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double leadInAngle = num29 - num28;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, leadInAngle, bool0: true);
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
                                double num30 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double leadOutAngle = i + 90 + num30;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutAngle, bool0: true);
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutRadius = leadOutRadius;
                                leadPoint.LeadOutAngle = leadOutAngle;
                            }
                            else
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            bool flag6;
                            flag6 = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
                            if (!flag6)
                            {
                                flag6 = false;
                                leadRejected = true;
                            }
                            if (validate && flag6)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                                {
                                    flag6 = true;
                                }
                                else
                                {
                                    flag6 = false;
                                    leadRejected = true;
                                }
                            }
                            if (flag6)
                            {
                                List<IDrawObject> fourthDrawObjects = [];
                                int num31 = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                                fourthDrawObjects.Add(ellipsePolyLineAtAngle);
                                if (num31 != thirdDrawObjects.Count - 1)
                                {
                                    fourthDrawObjects.AddRange(thirdDrawObjects.Skip(num31 + 1));
                                }
                                if (num31 > 0)
                                {
                                    fourthDrawObjects.AddRange(thirdDrawObjects.Take(num31));
                                }
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(fourthDrawObjects);
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration2);
                                if (i == 315)
                                {
                                }
                                return flag6;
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
                            double num4 = radius * 2.0;
                            if (configuration2.IsLaserMachine)
                            {
                                if (num4 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint.LeadInRadius = leadInRadius;
                                    leadPoint.LeadInLength = leadInLength;
                                }
                            }
                            else if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num4 / 4.0;
                                leadInLength = 0.79 * num4;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInLength = leadInLength;
                            }
                        }
                        int num5 = 315;
                        int num6 = 45;
                        int num7 = 8;
                        int num8 = 0;
                        while (num8 < num7)
                        {
                            leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num5, bool0: true);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double num9 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num5 + 180), leadInRadius, bool0: false);
                                double leadInDirection = num5 - num9;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, bool0: true);
                                leadPoint.LeadInArcCenterPoint = unitPoint;
                            }
                            else
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double num11 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double leadOutDirection = num5 + 90 + num11;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                            }
                            else
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            bool flag;
                            flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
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
                                num5 += num6;
                                num8++;
                                continue;
                            }
                            if (flag)
                            {
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                double endAngle = (num5 + 180.0) % 360.0;
                                CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, num5, endAngle)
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
                                CurveParameter fourthCurveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, endAngle, num5)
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

        private static bool TryUpdateBevelInnerArcShapeLead(LeadPoint firstLeadPoint, BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int index3, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration2, ref LeadPoint secondLeadPoint, ref bool validate, ref bool leadRejected, bool flag9)
        {
            IDrawObject drawObject = drawObjects[index3];
            _ = LeadHelper.MaterialThickness;
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType);
            double leadInRadius = secondLeadPoint.LeadInRadius;
            double leadOutRadius = secondLeadPoint.LeadOutRadius;
            double leadInLength = secondLeadPoint.LeadInLength;
            double leadOutLength = secondLeadPoint.LeadOutLength;
            double value6 = 0.0;
            double value7 = 0.0;
            double leadOutAngle2 = 0.0;
            secondLeadPoint.IsLeadInAsArcSelected = true;
            secondLeadPoint.IsLeadOutAsArcSelected = false;
            double num = LeadFormulas.GetCuttingOffset(configuration2, isOuterLead: false);
            if (!flag9 && !firstLeadPoint.IsModified)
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
                GetLeadInOutObjectValuesFromOldLeadPoint(secondLeadPoint, drawingObjects, ref leadInRadius, ref leadInLength, ref value6, ref value7, ref leadOutRadius, ref leadOutLength, ref leadOutLength, ref leadOutAngle2);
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
                            double num8 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadInRadius, bool0: false);
                            double num9 = LineHelper.LineAngle(leadInArcCenterPoint, secondLeadPoint.LiloPointOnShape);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double num10 = num9 - num8;
                                if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                {
                                    num10 = num9 + num8;
                                }
                                secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, num10, bool0: true);
                                secondLeadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                            }
                            else
                            {
                                secondLeadPoint.LeadInPoint = secondLeadPoint.LiloPointOnShape;
                                secondLeadPoint.LeadInArcCenterPoint = secondLeadPoint.LiloPointOnShape;
                            }
                            double num11;
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double num12 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                if (secondLeadPoint.IsModified && !configuration2.UseManualLeadInLeadOutSettings)
                                {
                                    LineParameter otherLineParameter = secondLeadPoint.RequireLeadOutObject().ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    if (otherLineParameter.Angle is > 180.0 and < 360.0)
                                    {
                                        if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            double num13 = Math.Abs(otherLineParameter.Angle - 270.0);
                                            num11 = otherLineParameter.Angle + (num13 * 2.0);
                                        }
                                        else
                                        {
                                            double num14 = Math.Abs(otherLineParameter.Angle - 270.0);
                                            num11 = otherLineParameter.Angle - (num14 * 2.0);
                                        }
                                    }
                                    else if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                    {
                                        double num15 = Math.Abs(otherLineParameter.Angle - 90.0);
                                        num11 = otherLineParameter.Angle + (num15 * 2.0);
                                    }
                                    else
                                    {
                                        double num16 = Math.Abs(otherLineParameter.Angle - 90.0);
                                        num11 = otherLineParameter.Angle - (num16 * 2.0);
                                    }
                                }
                                else
                                {
                                    num11 = shapeAngle2 + num12;
                                    if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                    {
                                        num11 = shapeAngle2 - num12 + 180.0;
                                    }
                                }
                                secondLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(secondLeadPoint.LiloPointOnShape, leadOutLength, num11, bool0: true);
                            }
                            else
                            {
                                secondLeadPoint.LeadOutPoint = secondLeadPoint.LiloPointOnShape;
                                secondLeadPoint.LeadOutArcCenterPoint = secondLeadPoint.LiloPointOnShape;
                            }
                            bool flag2;
                            flag2 = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref secondLeadPoint, bool0: true);
                            if (!flag2)
                            {
                                flag2 = false;
                                leadRejected = true;
                            }
                            if (validate && flag2)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(secondLeadPoint, nestedShapes))
                                {
                                    flag2 = true;
                                }
                                else
                                {
                                    flag2 = false;
                                    leadRejected = true;
                                }
                            }
                            if (flag2 || index3 == drawObjects.Count - 1)
                            {
                                if (flag2)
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
                                return flag2;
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
                            if (!flag9 && !secondLeadPoint.IsModified)
                            {
                                double radius = curveTool.CurveParam.Radius;
                                double num18 = radius * 2.0;
                                if (configuration2.IsLaserMachine)
                                {
                                    if (num18 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        leadInRadius = radius / 2.0;
                                        leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                        secondLeadPoint.LeadInRadius = leadInRadius;
                                        secondLeadPoint.LeadInLength = leadInLength;
                                    }
                                }
                                else if (num18.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    leadInRadius = num18 / 4.0;
                                    leadInLength = 0.79 * num18;
                                    secondLeadPoint.LeadInRadius = leadInRadius;
                                    secondLeadPoint.LeadInLength = leadInLength;
                                }
                            }
                            bool flag3 = true;
                            while (true)
                            {
                                if (leadInLength == 0.0 || leadInRadius == 0.0)
                                {
                                    secondLeadPoint.LeadInPoint = secondLeadPoint.LiloPointOnShape;
                                    secondLeadPoint.LeadInArcCenterPoint = secondLeadPoint.LiloPointOnShape;
                                }
                                else
                                {
                                    double num19 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                    UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle + 180.0), leadInRadius, bool0: false);
                                    double num20 = bisectorAngle - num19;
                                    if (secondLeadPoint.LiloPointOnShape.X.AbsoluteEqualsInPrecision(curveTool.CurveParam.StartPoint.X, 0.01) && secondLeadPoint.LiloPointOnShape.Y.AbsoluteEqualsInPrecision(curveTool.CurveParam.StartPoint.Y, 0.01))
                                    {
                                        if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            num20 = bisectorAngle + num19;
                                        }
                                        secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, num20, bool0: true);
                                    }
                                    else if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                    {
                                        if (contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                                        {
                                            bisectorAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, secondLeadPoint.LiloPointOnShape);
                                        }
                                        otherLeadInArcCenterPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle + 180.0), leadInRadius, bool0: false);
                                        num20 = bisectorAngle + num19;
                                        secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, num20, bool0: true);
                                    }
                                    else
                                    {
                                        if (contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                                        {
                                            bisectorAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, secondLeadPoint.LiloPointOnShape);
                                        }
                                        otherLeadInArcCenterPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(bisectorAngle + 180.0), leadInRadius, bool0: false);
                                        num20 = bisectorAngle - num19;
                                        secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, num20, bool0: true);
                                    }
                                    secondLeadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                                }
                                if (contourToReorder.IsLeadPointValid(secondLeadPoint.LeadInPoint, secondLeadPoint.IsOuterLead) || !flag3)
                                {
                                    break;
                                }
                                bisectorAngle += 180.0;
                                flag3 = false;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                _ = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double num21 = 1.0 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double num22 = bisectorAngle + 90.0 + num21;
                                if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                {
                                    num22 += 180.0;
                                }
                                if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                {
                                    num22 = bisectorAngle - 90.0 - num21;
                                }
                                secondLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(secondLeadPoint.LiloPointOnShape, leadOutLength, num22, bool0: true);
                                if (!contour.IsLeadPointValid(secondLeadPoint.LeadOutPoint, secondLeadPoint.IsOuterLead))
                                {
                                    num22 += 180.0;
                                    secondLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(secondLeadPoint.LiloPointOnShape, leadOutLength, num22, bool0: true);
                                }
                            }
                            else
                            {
                                secondLeadPoint.LeadOutPoint = secondLeadPoint.LiloPointOnShape;
                                secondLeadPoint.LeadOutArcCenterPoint = secondLeadPoint.LiloPointOnShape;
                            }
                            bool flag4;
                            flag4 = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref secondLeadPoint, bool0: true);
                            if (!flag4)
                            {
                                flag4 = false;
                                leadRejected = true;
                            }
                            if (validate && flag4)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(secondLeadPoint, nestedShapes))
                                {
                                    flag4 = true;
                                }
                                else
                                {
                                    flag4 = false;
                                    leadRejected = true;
                                }
                            }
                            if (flag4)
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
                            return flag4;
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
                                int num3 = list.IndexOf(ellipsePolyLineAtAngle);
                                if (num3 != -1)
                                {
                                    num3 = (num3 == 0) ? (list.Count - 1) : (num3 - 1);
                                    drawObject2 = list[num3];
                                }
                                secondLeadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                double shapeAngle = ShapeHelper.GetShapeAngle(drawObject2);
                                double num4 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                                double num5 = LineHelper.LineAngle(unitPoint, secondLeadPoint.LiloPointOnShape);
                                if (leadInLength != 0.0 && leadInRadius != 0.0)
                                {
                                    double leadInAngle = num5 - num4;
                                    secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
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
                                    double num6 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                    double leadOutAngle = i + 90 + num6;
                                    secondLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(secondLeadPoint.LiloPointOnShape, leadOutLength, leadOutAngle, bool0: true);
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
                                flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref secondLeadPoint, bool0: true);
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
                                    int num7 = list.IndexOf(ellipsePolyLineAtAngle);
                                    fourthDrawObjects.Add(ellipsePolyLineAtAngle);
                                    if (num7 != list.Count - 1)
                                    {
                                        fourthDrawObjects.AddRange(list.Skip(num7 + 1));
                                    }
                                    if (num7 > 0)
                                    {
                                        fourthDrawObjects.AddRange(list.Take(num7));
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
            if (!flag9)
            {
                double radius2 = circleParameter.Radius;
                double num24 = radius2 * 2.0;
                if (configuration2.IsLaserMachine)
                {
                    if (num24 <= 3.0 * CommonConstants.MMScan)
                    {
                        leadInRadius = radius2 / 2.0;
                        leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                        secondLeadPoint.LeadInRadius = leadInRadius;
                        secondLeadPoint.LeadInLength = leadInLength;
                    }
                }
                else if (num24.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    leadInRadius = num24 / 4.0;
                    leadInLength = 0.79 * num24;
                    secondLeadPoint.LeadInRadius = leadInRadius;
                    secondLeadPoint.LeadInLength = leadInLength;
                }
            }
            double startAngle = 315.0;
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                startAngle = LineHelper.LineAngle(circleParameter.CenterPoint, secondLeadPoint.LiloPointOnShape);
                double num26 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                if (secondLeadPoint.LiloPointOnShape.IsEmpty || secondLeadPoint.LiloPointOnShape.IsNull || secondLeadPoint.LiloPointOnShape.IsNaN)
                {
                    secondLeadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, startAngle, bool0: true);
                }
                UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(secondLeadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(startAngle + 180.0), leadInRadius, bool0: false);
                double leadInDirection = startAngle - num26;
                if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    leadInDirection = startAngle + num26;
                }
                secondLeadPoint.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, leadInDirection, bool0: true);
                secondLeadPoint.LeadInArcCenterPoint = thirdLeadInArcCenterPoint;
            }
            else
            {
                secondLeadPoint.LeadInPoint = secondLeadPoint.LiloPointOnShape;
                secondLeadPoint.LeadInArcCenterPoint = secondLeadPoint.LiloPointOnShape;
            }
            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
            {
                double num28 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                double leadOutDirection = startAngle + 90.0 + num28;
                if (secondLeadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    leadOutDirection = startAngle - 90.0 - num28;
                }
                secondLeadPoint.LeadOutPoint = CircleHelper.PointOnCircle(secondLeadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
            }
            else
            {
                secondLeadPoint.LeadOutPoint = secondLeadPoint.LiloPointOnShape;
                secondLeadPoint.LeadOutArcCenterPoint = secondLeadPoint.LiloPointOnShape;
            }
            bool flag5;
            flag5 = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref secondLeadPoint, bool0: true);
            if (!flag5)
            {
                flag5 = false;
                leadRejected = true;
            }
            if (validate && flag5)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(secondLeadPoint, nestedShapes))
                {
                    flag5 = true;
                }
                else
                {
                    flag5 = false;
                    leadRejected = true;
                }
            }
            if (!flag5)
            {
                return flag5;
            }
            if (flag5)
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
            return flag5;
        }

        public static void GetInnerLeadInRadiusAndLengthForSmallCurvyObject(bool bool0, IDrawObject drawObject, ref double leadInRadius, ref double leadInLength)
        {
            if (bool0 && drawObject != null && (drawObject.ObjectType == CommonEnums.EShape.Circle || drawObject.ObjectType == CommonEnums.EShape.Arc || drawObject.ObjectType == CommonEnums.EShape.Curve))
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
                double num2 = num * 2.0;
                if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    leadInRadius = num2 / 4.0;
                    leadInLength = 0.79 * num2;
                }
            }
        }

        internal static bool TryPlaceCommonCutInnerLeads(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int number7, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool flag9, ref bool leadRejected)
        {
            return TryPlaceCommonCutInnerLeadsByShapeType(bevelCuttingType, drawObjects, number7, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref flag9, ref leadRejected);
        }

        internal static bool TryPlaceAlternativeCommonCutInnerLeads(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int index3, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool flag9, bool canUseAlternativeLeadSettings)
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
                        double num12 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                        double num13 = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint.LiloPointOnShape);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double num14 = num13 - num12;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, num14, bool0: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                        }
                        else
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double num15 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double num16 = shapeAngle + num15;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num16, bool0: true);
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        bool flag2 = LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
                        if (flag9 && flag2)
                        {
                            flag2 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes);
                        }
                        if (flag2 || index3 == drawObjects.Count - 1)
                        {
                            if (flag2)
                            {
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration);
                            }
                            return flag2;
                        }
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        double startAngle = curveTool.CurveParam.StartAngle;
                        UnitPoint startPoint = curveTool.CurveParam.StartPoint;
                        leadPoint.LiloPointOnShape = startPoint;
                        bool flag3 = false;
                        if (!contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            startAngle += 180.0;
                            flag3 = true;
                        }
                        if (!canUseAlternativeLeadSettings)
                        {
                            double radius2 = curveTool.CurveParam.Radius;
                            double num18 = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (num18 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint.LeadInRadius = leadInRadius;
                                    leadPoint.LeadInLength = leadInLength;
                                }
                            }
                            else if (num18.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num18 / 4.0;
                                leadInLength = 0.79 * num18;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInLength = leadInLength;
                            }
                        }
                        bool flag4 = true;
                        while (true)
                        {
                            if (leadInLength == 0.0 || leadInRadius == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double num19 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(startAngle + 180.0), leadInRadius, bool0: false);
                                double num20 = startAngle - num19;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadInRadius, num20, bool0: true);
                                leadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                            }
                            if (contourToReorder.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) || !flag4)
                            {
                                break;
                            }
                            startAngle += 180.0;
                            flag4 = false;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double num21 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double num22 = startAngle + 90.0 + num21;
                            if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                            {
                                num22 += 180.0;
                            }
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num22, bool0: true);
                            if (!contour.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead))
                            {
                                num22 += 180.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num22, bool0: true);
                            }
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        bool flag5 = LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
                        if (flag9 && flag5)
                        {
                            flag5 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes);
                        }
                        if (flag5 || index3 == drawObjects.Count - 1)
                        {
                            if (flag3)
                            {
                            }
                            if (flag5)
                            {
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration);
                            }
                            return flag5;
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
                            int num24 = list.IndexOf(ellipsePolyLineAtAngle);
                            if (num24 != -1)
                            {
                                num24 = (num24 == 0) ? (list.Count - 1) : (num24 - 1);
                                drawObject2 = list[num24];
                            }
                            leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject2);
                            double num25 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint thirdLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadInRadius, bool0: false);
                            double num26 = LineHelper.LineAngle(thirdLeadInArcCenterPoint, leadPoint.LiloPointOnShape);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double leadInAngle = num26 - num25;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(thirdLeadInArcCenterPoint, leadInRadius, leadInAngle, bool0: true);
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
                                double num27 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double leadOutAngle = i + 90 + num27;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutAngle, bool0: true);
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutRadius = leadOutRadius;
                                leadPoint.LeadOutAngle = leadOutAngle;
                            }
                            else
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            bool flag6 = LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
                            if (flag9 && flag6)
                            {
                                flag6 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes);
                            }
                            if (flag6)
                            {
                                List<IDrawObject> otherDrawObjects = [];
                                int num28 = list.IndexOf(ellipsePolyLineAtAngle);
                                otherDrawObjects.Add(ellipsePolyLineAtAngle);
                                if (num28 != list.Count - 1)
                                {
                                    otherDrawObjects.AddRange(list.Skip(num28 + 1));
                                }
                                if (num28 > 0)
                                {
                                    otherDrawObjects.AddRange(list.Take(num28));
                                }
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                                leadPoint.DrawObjects.Clear();
                                leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint, configuration);
                                if (i == 315)
                                {
                                }
                                return flag6;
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
                            double num2 = radius * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (num2 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint.LeadInRadius = leadInRadius;
                                    leadPoint.LeadInLength = leadInLength;
                                }
                            }
                            else if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num2 / 4.0;
                                leadInLength = 0.79 * num2;
                                leadPoint.LeadInRadius = leadInRadius;
                                leadPoint.LeadInLength = leadInLength;
                            }
                        }
                        int num3 = 315;
                        int num4 = 45;
                        int num5 = 8;
                        int num6 = 0;
                        while (num6 < num5)
                        {
                            leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num3, bool0: true);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double num7 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num3 + 180), leadInRadius, bool0: false);
                                double leadInDirection = num3 - num7;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, bool0: true);
                                leadPoint.LeadInArcCenterPoint = unitPoint;
                            }
                            else
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double num9 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double leadOutDirection = num3 + 90 + num9;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                            }
                            else
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            bool flag = LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
                            if (flag9 && flag)
                            {
                                flag = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes);
                            }
                            if (!flag)
                            {
                                num3 += num4;
                                num6++;
                                continue;
                            }
                            if (flag)
                            {
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                double endAngle = (num3 + 180.0) % 360.0;
                                CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, num3, endAngle)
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
                                CurveParameter otherCurveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, endAngle, num3)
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
            bool flag2 = false;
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
            bool flag9 = false;
            if (eShape is CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle)
            {
                flag9 = drawObjects.Exists(shape => ShapeHelper.GetShapeLength(shape).LessOrEqualsInPrecision4(20.0 * CommonConstants.MMScan));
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
                bool flag3 = false;
                if (eShape == CommonEnums.EShape.IrregularShape)
                {
                    flag3 = (drawObject7 != null) ? LineHelper.GetAngleBetweenLines(bool0: false, bool1: true, edgeLine, precedingLine).GreaterThanInPrecision(180.0, 1) : LineHelper.GetAngleBetweenLines(bool0: false, bool1: true, secondUnitPoint, edgeLine, precedingLine).GreaterThanInPrecision(180.0, 1);
                }
                flag2 = (!flag3) ? TryPlaceBevelInnerLineLineLead(flag9, firstUnitPoint, edgeLine, precedingLine, curveTool, secondUnitPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, drawObject7 != null, ref leadRejected, ref isAllowedToValidate) : TrySetBevelInnerReflexCornerLead(edgeLine, precedingLine, curveTool, secondUnitPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, drawObject7 != null, ref isAllowedToValidate, ref leadRejected, isUpdate: false);
                if (flag2 && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
                {
                    int num = -1;
                    num = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                    List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(num)];
                    list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(num));
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(list);
                }
                if (flag2)
                {
                    if (!TryApplyLeadBevels(leadPoint))
                    {
                        return false;
                    }
                    UpdatePiercingHole(leadPoint, configuration);
                }
                return flag2;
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
            bool flag9 = false;
            if (eShape is CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle)
            {
                flag9 = drawObjects.Exists(shape => ShapeHelper.GetShapeLength(shape).LessOrEqualsInPrecision4(20.0 * CommonConstants.MMScan));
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
                bool flag2 = false;
                if (eShape == CommonEnums.EShape.IrregularShape)
                {
                    flag2 = (drawObject5 != null) ? LineHelper.GetAngleBetweenLines(bool0: false, bool1: true, edgeLine, precedingLine).GreaterThanInPrecision(180.0, 1) : LineHelper.GetAngleBetweenLines(bool0: false, bool1: true, secondUnitPoint, edgeLine, precedingLine).GreaterThanInPrecision(180.0, 1);
                }
                flag = (!flag2) ? TryPlaceBevelInnerLineLineLead(flag9, firstUnitPoint, edgeLine, precedingLine, curveTool, secondUnitPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, drawObject5 != null, ref leadRejected, ref isAllowedToValidate) : TrySetBevelInnerReflexCornerLead(edgeLine, precedingLine, curveTool, secondUnitPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, drawObject5 != null, ref isAllowedToValidate, ref leadRejected, isUpdate: true);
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

        private static bool TryPlaceBevelInnerLineLineLead(bool flag9, UnitPoint unitPoint, LineTool edgeLine, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint liloPointOnShape, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool acrossTransition, ref bool leadRejected, ref bool validate)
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
                liloPointOnShape = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, bool0: true, bool1: true);
            }
            if (liloPointOnShape != UnitPoint.Empty)
            {
                leadPoint.LiloPointOnShape = liloPointOnShape;
                if (TryCopyModifiedState(leadPoint, MOldLeadPoint))
                {
                    leadInLength = (!flag9) ? LeadFormulas.GetMovedLeadInLength(configuration) : PointHelper.Distance(leadPoint.LiloPointOnShape, unitPoint);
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
                if (flag9)
                {
                    leadInDirection = LineHelper.LineAngle(leadPoint.LiloPointOnShape, unitPoint);
                }
                else
                {
                    double angleBetweenLines = LineHelper.GetAngleBetweenLines(precedingLine, edgeLine, liloPointOnShape);
                    leadInDirection = edgeLine.LineParam.Angle + (angleBetweenLines / 2.0);
                }
                double leadOutDirection = leadInDirection + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, bool0: true, bool1: true);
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
                double num2;
                double num3;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    num2 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    num2 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = num2 + 180.0;
                double leadOutDirection = num3 + 180.0;
                if (isUpdate && leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
                {
                    leadInDirection = num3 + 180.0;
                    leadOutDirection = num2 + 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
            bool flag2 = false;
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
                                bool flag4 = true;
                                if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject nextObject = GetNextObject(otherDrawObject, drawObjects);
                                    if (nextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceCommonCutInnerLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject previousObject = GetPreviousObject(drawObject, drawObjects);
                                    if (previousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceCommonCutInnerCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = TryPlaceCommonCutInnerCurveCurveLead(curve, curve2, startPoint, contour, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            {
                                bool flag4 = true;
                                if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject otherNextObject = GetNextObject(otherDrawObject, drawObjects);
                                    if (otherNextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceInnerLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useFormula: false)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                    if (otherNextObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceCommonCutInnerCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = TryPlaceCommonCutInnerCurveLineLead(curve, previousEdgeLine, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: false, ref validate, ref leadRejected);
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
                                bool flag3 = true;
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject otherPreviousObject = GetPreviousObject(drawObject, drawObjects);
                                    if (otherPreviousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = TryPlaceInnerLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useFormula: false)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (otherPreviousObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = TryPlaceCommonCutInnerLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                }
                                if (flag3)
                                {
                                    flag2 = TryPlaceCommonCutInnerLineCurveLead(leadEdgeLine, curve3, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: false, ref validate, ref leadRejected);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            flag2 = TryPlaceInnerLineLineLead(leadEdgeLine, previousEdgeLine, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: false, ref validate, ref leadRejected, useFormula: false);
                            break;
                        default:
                            break;
                    }
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    flag2 = TryPlaceCommonCutInnerCircleLead(circle, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected);
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    flag2 = TryPlaceCommonCutInnerEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected);
                    break;
                default:
                    break;
            }
            if (flag2 && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                int num = -1;
                num = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(num)];
                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(list);
            }
            if (flag2)
            {
                if (!TryApplyLeadBevels(leadPoint))
                {
                    return false;
                }
                UpdatePiercingHole(leadPoint, configuration);
            }
            return flag2;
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
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, bool0: true, bool1: true);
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
                double num3;
                double num4;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    num3 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    num3 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = num3 + (useFormula ? 90.0 : 180.0);
                double leadOutDirection = num4 + (useFormula ? 180.0 + 90.0 - 45.0 : 180.0);
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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

        private static bool TryPlaceCommonCutInnerLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected)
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
            if (flag9)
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
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    flag3 = true;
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
                    if (flag3)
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
                double num3;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                leadInDirection = num3 + 180.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double lineAngle = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint.IsLeadOutAsArcSelected = false;
                        double leadOutDirection = lineAngle - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, leadOutDirection, bool0: true);
                        leadPoint.LeadOutLength = leadOutLength2;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        double num7 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 180.0), leadOutRadius, bool0: false);
                        double leadOutAngle = lineAngle + num7;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, leadOutAngle, bool0: true);
                        leadPoint.LeadOutArcCenterPoint = unitPoint;
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag3)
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
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                if (placed && flag9 && transitionCurve is { } transition)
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

        private static bool TryPlaceCommonCutInnerCurveLineLead(CurveTool edgeCurve, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected)
        {
            double leadInLength = 0.0;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double num3 = 0.0;
            double leadOutRadius = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = true;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (flag9)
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
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                {
                    flag3 = true;
                }
                if (lengthsModified)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcLine, leadSize, MExtraOffsetDistance, edgeCurve, precedingLine, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num3 = leadFormulaOutput.LeadIn.Length;
                    leadInRadius = leadFormulaOutput.LeadIn.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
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
                        num3 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    leadOutLength = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double leadOutDirection;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (flag9)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                }
                if (num3 != 0.0 && leadInRadius != 0.0)
                {
                    double lineAngle = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint.IsLeadInAsArcSelected = false;
                        double leadInDirection = lineAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    else
                    {
                        double num9 = num3 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(lineAngle + 180.0), leadInRadius, bool0: false);
                        double leadInAngle = lineAngle - num9;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = num3;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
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
                leadOutDirection = num5 + 180.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                if (placed && flag9 && transitionCurve is { } transition)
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
            double num2 = 0.0;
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
                bool flag3 = false;
                bool flag4 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                {
                    flag3 = true;
                }
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    flag4 = true;
                }
                if (lengthsModified)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcArc, leadSize, MExtraOffsetDistance, edgeCurve, precedingCurve, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    leadInRadius = leadFormulaOutput.LeadIn.Radius;
                    num2 = leadFormulaOutput.LeadIn.Length;
                    leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(edgeCurve);
                        double extraOffsetDistance = GetExtraOffsetDistance(edgeCurve, transitType);
                        leadInLength = (2.0 * leadSize) + extraOffsetDistance;
                    }
                    if (flag4)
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
                        num2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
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
                if (num2 != 0.0 && leadInRadius != 0.0)
                {
                    double num4 = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                    {
                        num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint.IsLeadInAsArcSelected = false;
                        double leadInDirection = num4;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    else
                    {
                        double num6 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180.0), leadInRadius, bool0: false);
                        double leadInAngle = num4 - num6;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = num2;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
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
                    double num7 = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                    {
                        num7 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                    }
                    if (flag4)
                    {
                        leadPoint.IsLeadOutAsArcSelected = false;
                        double leadOutDirection = num7 - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength2, leadOutDirection, bool0: true);
                        leadPoint.LeadOutLength = leadOutLength2;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        double num9 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 180.0), leadOutRadius, bool0: false);
                        double leadOutAngle = num7 + num9;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
                        leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutRadius = leadOutRadius;
                        leadPoint.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag4)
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
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                double num3 = circleParameter.Radius * 2.0;
                if (configuration.IsLaserMachine && num3 <= 3.0 * CommonConstants.MMScan)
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
            int num4 = -45;
            int num5 = 45;
            int num6 = 8;
            int num7 = 0;
            while (true)
            {
                if (num7 < num6)
                {
                    if (num4 == -45)
                    {
                        num4 = 315;
                    }
                    leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, num4, bool0: true);
                    if (leadInLength != 0.0 && leadInRadius != 0.0)
                    {
                        double leadInDirection = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        leadInDirection = num4 - leadInDirection;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180), leadInRadius, bool0: false);
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInDirection, bool0: true);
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
                        leadOutDirection = num4 + leadOutDirection;
                        UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180), leadOutRadius, bool0: false);
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutDirection, bool0: true);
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
                    flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                    if (num4 == 315)
                    {
                        num4 = -45;
                    }
                    num4 += num5;
                    num7++;
                    continue;
                }
                return flag;
            }
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            double endAngle = (num4 + 180.0) % 360.0;
            CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, num4, endAngle)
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
            CurveParameter otherCurveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, endAngle, num4)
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
            int num4 = -45;
            LineTool? ellipsePolyLineAtAngle;
            while (true)
            {
                if (num4 < 360)
                {
                    if (num4 == -45)
                    {
                        num4 = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipse.EllipseParam.CenterPoint, num4);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num5 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num5 != -1)
                        {
                            num5 = (num5 == 0) ? (list.Count - 1) : (num5 - 1);
                            drawObject = list[num5];
                        }
                        leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint firstUnitPoint = drawObject.ShapeParam.Points[0];
                        UnitPoint secondUnitPoint = drawObject.ShapeParam.Points[1];
                        double num6 = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double num7 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadInRadius, bool0: false);
                            double num8 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            double leadInAngle = num8 - num7;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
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
                            double num9 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadOutRadius, bool0: false);
                            double num10 = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                            double leadOutAngle = num10 + num9;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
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
                        flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                    }
                    num4 += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> drawObjects = [];
            int num11 = list.IndexOf(ellipsePolyLineAtAngle);
            drawObjects.Add(ellipsePolyLineAtAngle);
            if (num11 != list.Count - 1)
            {
                drawObjects.AddRange(list.Skip(num11 + 1));
            }
            if (num11 > 0)
            {
                drawObjects.AddRange(list.Take(num11));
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
                    UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool, line, bool0: true, bool1: true);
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

        private static bool TrySetBevelOuterLeads(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, int thirdDrawObjectIndex, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool useAlternativeSettings, bool flag9, bool onMove)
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
            bool flag2 = false;
            bool flag3 = true;
            if (otherDrawObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } selectedCurve &&
                !selectedCurve.ShapeParam.IsGeneratedObject() && meetPoint.EqualsInPrecision4(selectedCurve.CurveParam.ArcCenter))
            {
                flag3 = false;
            }
            if (flag9)
            {
                flag3 = false;
            }
            if (otherDrawObject.ObjectType != CommonEnums.EShape.Circle && flag3)
            {
                if (!IsShapeEndpointAt(checkStart: false, connectionTolerance, meetPoint, drawObject))
                {
                    IDrawObject fourthDrawObject = otherDrawObject;
                    otherDrawObject = thirdDrawObject;
                    drawObject = fourthDrawObject;
                    meetPoint = ShapeHelper.GetStartPoint(otherDrawObject);
                }
            }
            if (flag3)
            {
                switch (otherDrawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    bool flag5 = true;
                                    if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject nextObject = GetNextObject(otherDrawObject, drawObjects);
                                        if (nextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TryPlaceBevelOuterLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject previousObject = GetPreviousObject(drawObject, drawObjects);
                                        if (previousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TrySetBevelOuterCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected, useAlternativeSettings, isUpdate: false)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (flag5)
                                    {
                                        flag2 = TryPlaceBevelOuterCurveCurveLead(curve, curve2, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9, ref validate, ref leadRejected, useAlternativeSettings);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                {
                                    bool flag5 = true;
                                    if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject otherNextObject = GetNextObject(otherDrawObject, drawObjects);
                                        if (otherNextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TrySetBevelOuterLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useAlternativeSettings, onMove: onMove)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                        if (otherNextObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TrySetBevelOuterCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected, useAlternativeSettings, isUpdate: false)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (flag5)
                                    {
                                        flag2 = TrySetBevelOuterCurveLineLead(curve, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: false, ref validate, ref leadRejected, useAlternativeSettings, isUpdate: false);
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
                                    bool flag4 = true;
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject otherPreviousObject = GetPreviousObject(drawObject, drawObjects);
                                        if (otherPreviousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            flag4 = false;
                                            if (!(flag2 = TrySetBevelOuterLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref validate, ref leadRejected, useAlternativeSettings, onMove: onMove)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                        if (otherPreviousObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                        {
                                            flag4 = false;
                                            if (!(flag2 = TryPlaceBevelOuterLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected, useAlternativeSettings)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        flag2 = TryPlaceBevelOuterLineCurveLead(leadEdgeLine, curve3, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: false, ref validate, ref leadRejected, useAlternativeSettings);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = TrySetBevelOuterLineLineLead(leadEdgeLine, previousEdgeLine, null, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: false, ref validate, ref leadRejected, useAlternativeSettings, onMove: onMove);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        flag2 = TryPlaceBevelOuterCircleLead(circle, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected, useAlternativeSettings);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        flag2 = TryPlaceBevelOuterEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref validate, ref leadRejected, useAlternativeSettings);
                        break;
                    default:
                        break;
                }
            }
            else if (otherDrawObject is CurveTool singleCurve)
            {
                flag2 = TryPlaceBevelOuterCurveCurveLead(singleCurve, singleCurve, meetPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref validate, ref leadRejected, useAlternativeSettings);
            }
            if (flag2 && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                int count = contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(count)];
                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(count));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(list);
            }
            if (flag2)
            {
                UpdatePiercingHole(leadPoint, configuration);
            }
            return flag2;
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
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, bool0: true, bool1: true);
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
                double num5;
                double num6;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = num5 + (onMove ? 90.0 : 180.0);
                double leadOutDirection = num6 + (onMove ? 180.0 + 45.0 : 180.0);
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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
                meetPoint = LineHelper.FindApparentIntersectPoint(precedingLine, edgeLine, bool0: true, bool1: true);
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
                double num5;
                double num6;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                else
                {
                    if (acrossTransition)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                double leadInDirection = num5 + 90.0;
                double leadOutDirection = num6 + 180.0 + 45.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadInDirection = num5 - 90.0;
                    leadOutDirection = num6 + 180.0 - 45.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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

        private static bool TryPlaceBevelOuterLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (flag9)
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
                double num4;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                if (leadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadInDirection = num4 + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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
                if (placed && flag9 && transitionCurve is { } transition)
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

        private static bool TryUpdateBevelOuterLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, UnitPoint meetPoint, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (flag9)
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
                double num4;
                double leadInDirection;
                LineTool trimmedEdgeLine = (LineTool)edgeLine.Clone();
                if (PointHelper.Distance(edgeLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(edgeLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                if (leadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadInDirection = num4 + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                        double num7 = lineAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num7, bool0: true);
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
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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

        private static bool TrySetBevelOuterCurveLineLead(CurveTool edgeCurve, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected, bool useAlternativeSettings, bool isUpdate)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (flag9)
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
                double num4;
                double leadOutDirection;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (flag9)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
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
                        double num7 = lineAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, num7, bool0: true);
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
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                    leadOutDirection = num4 + 180.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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
                if (placed && flag9 && transitionCurve is { } transition)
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

        private static bool TryPlaceBevelOuterCurveCurveLead(CurveTool edgeCurve, CurveTool precedingCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
        {
            double leadInLength;
            double leadOutLength = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double value7 = 0.0;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (!flag9)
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
                            ResetValues(ref leadOutLength, ref leadOutRadius, ref value7);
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
                        double num4 = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                        {
                            num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                        }
                        double num5 = num4;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, num5, bool0: true);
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
                        double num6 = LineHelper.LineAngle(precedingCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(contour, precedingCurve))
                        {
                            num6 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, precedingCurve.CurveParam.CenterPoint);
                        }
                        double num7 = num6 - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num7, bool0: true);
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
                        ResetValues(ref leadOutLength, ref leadOutRadius, ref value7);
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
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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
            double value7 = 0.0;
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
                    ResetValues(ref leadOutLength, ref leadOutRadius, ref value7);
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
                double num5 = bisectorAngle;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, num5, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
            }
            else
            {
                double leadInDirection = bisectorAngle - 45.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                double num7 = bisectorAngle - 45.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num7, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
            }
            else
            {
                double leadOutDirection = bisectorAngle;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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
            int num4 = -45;
            int num5 = 45;
            int num6 = 8;
            int num7 = 0;
            while (true)
            {
                if (num7 < num6)
                {
                    if (num4 == -45)
                    {
                        num4 = 315;
                    }
                    leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, num4, bool0: true);
                    if (leadInLength == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        int leadInDirection = num4;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                        double leadOutDirection = num4 - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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
                        double endAngle = (num4 + 180.0) % 360.0;
                        CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, num4, endAngle)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCW,
                            Bevel = BevelShapeHelper.CloneBevelParameters(circle.ShapeParam.Bevel)
                        };
                        CurveParameter shapeParam = curveParameter;
                        contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                        CurveParameter otherCurveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, endAngle, num4)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCW,
                            Bevel = BevelShapeHelper.CloneBevelParameters(circle.ShapeParam.Bevel)
                        };
                        CurveParameter shapeParam2 = otherCurveParameter;
                        contourToReorder.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                        leadPoint.DrawObjects.Clear();
                        leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                        if (flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, leadPoint.Type, isOuterShape: true, hasPartialBevel: false, bool4: false))
                        {
                            break;
                        }
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                        num4 += num5;
                        contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(contour.CloseShapeParam.DrawingObjects);
                    }
                    else
                    {
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                        num4 += num5;
                    }
                    num7++;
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
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                double num6 = lineAngle - 45.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num6, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
            }
            else
            {
                double leadOutDirection = lineAngle + 90.0 - 45.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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
                if (!(_ = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, leadPoint.Type, isOuterShape: true, hasPartialBevel: false, bool4: false)))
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
            int num5 = -45;
            LineTool? ellipsePolyLineAtAngle;
            while (true)
            {
                if (num5 < 360)
                {
                    if (num5 == -45)
                    {
                        num5 = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipse.EllipseParam.CenterPoint, num5);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num6 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num6 != -1)
                        {
                            num6 = (num6 == 0) ? (list.Count - 1) : (num6 - 1);
                            drawObject = list[num6];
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
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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
                        if (num5 == 315)
                        {
                            num5 = -45;
                        }
                    }
                    num5 += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> drawObjects = [];
            int num10 = list.IndexOf(ellipsePolyLineAtAngle);
            drawObjects.Add(ellipsePolyLineAtAngle);
            if (num10 != list.Count - 1)
            {
                drawObjects.AddRange(list.Skip(num10 + 1));
            }
            if (num10 > 0)
            {
                drawObjects.AddRange(list.Take(num10));
            }
            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint, configuration);
            return true;
        }

        public static bool GetBevelInnerCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, IReadOnlyList<IDrawObject> drawObjects, int int0, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, ref bool validate, ref bool leadRejected, bool canUseAlternativeLeadSettings, UnitPoint meetPoint)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentNullException.ThrowIfNull(drawObjects);
            IDrawObject drawObject = drawObjects[int0];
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
                            double num16 = shapeAngle + 90.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, num16, bool0: true);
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
                            double num17 = shapeAngle + 90.0 - 45.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num17, bool0: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                        }
                        bool flag5;
                        flag5 = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
                        if (!flag5)
                        {
                            flag5 = false;
                            leadRejected = true;
                        }
                        if (validate && flag5)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                flag5 = true;
                            }
                            else
                            {
                                flag5 = false;
                                leadRejected = true;
                            }
                        }
                        if (flag5)
                        {
                            ArgumentNullException.ThrowIfNull(contourToReorder);
                            contourToReorder.CloseShapeParam.DrawingObjects.RemoveAt(int0);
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
                            contourToReorder.CloseShapeParam.DrawingObjects.Insert(int0, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam3));
                            contourToReorder.CloseShapeParam.DrawingObjects.Insert(int0, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam4));
                            List<IDrawObject> otherDrawObjects = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(int0 + 1)];
                            otherDrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(int0 + 1));
                            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(otherDrawObjects);
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                            if (!(flag5 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: false, hasPartialBevel: false, bool4: false)))
                            {
                                ArgumentNullException.ThrowIfNull(contour);
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                contour.CloseShapeParam.DrawingObjects.Clear();
                                contour.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                return flag5;
                            }
                            UpdatePiercingHole(leadPoint, configuration);
                        }
                        return flag5;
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
                        bool flag2 = false;
                        ArgumentNullException.ThrowIfNull(contourToReorder);
                        if (!contourToReorder.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            bisectorAngle += 180.0;
                            flag2 = true;
                        }
                        double num12 = curveTool.CurveParam.Radius * 2.0;
                        if (!canUseAlternativeLeadSettings && num12.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                        {
                            _ = num12 / 4.0;
                            leadInLength = 0.79 * num12;
                            leadPoint.LeadInLength = leadInLength;
                        }
                        bool flag3 = true;
                        while (true)
                        {
                            if (leadInLength != 0.0)
                            {
                                double num13 = bisectorAngle;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, num13, bool0: true);
                                leadPoint.LeadInLength = leadInLength;
                                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                            }
                            else
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            if (contourToReorder.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead) || !flag3)
                            {
                                break;
                            }
                            bisectorAngle += 180.0;
                            flag3 = false;
                        }
                        if (leadOutLength == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double num14 = bisectorAngle - 45.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num14, bool0: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                        }
                        bool flag4;
                        flag4 = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
                        if (!flag4)
                        {
                            flag4 = false;
                            leadRejected = true;
                        }
                        if (validate && flag4)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                            {
                                flag4 = true;
                            }
                            else
                            {
                                flag4 = false;
                                leadRejected = true;
                            }
                        }
                        if (!flag4 && int0 != drawObjects.Count - 1)
                        {
                            break;
                        }
                        if (flag2)
                        {
                        }
                        if (flag4)
                        {
                            bisectorAngle = curveTool.CurveParam.GetCurveBisectorAngle();
                            if (!meetPoint.IsEmpty)
                            {
                                bisectorAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, meetPoint);
                            }
                            contourToReorder.CloseShapeParam.DrawingObjects.RemoveAt(int0);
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
                            contourToReorder.CloseShapeParam.DrawingObjects.Insert(int0, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam));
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
                            contourToReorder.CloseShapeParam.DrawingObjects.Insert(int0, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, thirdShapeParam));
                            List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(int0 + 1)];
                            list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(int0 + 1));
                            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(list);
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                            if (!(flag4 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: false, hasPartialBevel: false, bool4: false)))
                            {
                                ArgumentNullException.ThrowIfNull(contour);
                                contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                                contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                contour.CloseShapeParam.DrawingObjects.Clear();
                                contour.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                                return flag4;
                            }
                            UpdatePiercingHole(leadPoint, configuration);
                        }
                        return flag4;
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
                            int num19 = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                            if (num19 != -1)
                            {
                                num19 = (num19 == 0) ? (thirdDrawObjects.Count - 1) : (num19 - 1);
                                drawObject2 = thirdDrawObjects[num19];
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
                                int num20 = j;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, num20, bool0: true);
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
                                double num21 = j - 45.0;
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num21, bool0: true);
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            }
                            bool flag6;
                            flag6 = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
                            if (!flag6)
                            {
                                flag6 = false;
                                leadRejected = true;
                            }
                            if (validate && flag6)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, nestedShapes))
                                {
                                    flag6 = true;
                                }
                                else
                                {
                                    flag6 = false;
                                    leadRejected = true;
                                }
                            }
                            if (!flag6)
                            {
                                continue;
                            }
                            List<IDrawObject> fourthDrawObjects = [];
                            int num22 = thirdDrawObjects.IndexOf(ellipsePolyLineAtAngle);
                            fourthDrawObjects.Add(ellipsePolyLineAtAngle);
                            if (num22 != thirdDrawObjects.Count - 1)
                            {
                                fourthDrawObjects.AddRange(thirdDrawObjects.Skip(num22 + 1));
                            }
                            if (num22 > 0)
                            {
                                fourthDrawObjects.AddRange(thirdDrawObjects.Take(num22));
                            }
                            ArgumentNullException.ThrowIfNull(contourToReorder);
                            contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                            contourToReorder.CloseShapeParam.DrawingObjects.AddRange(fourthDrawObjects);
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(contourToReorder.CloseShapeParam.DrawingObjects);
                            if (!(flag6 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: false, hasPartialBevel: false, bool4: false)))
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
                            return flag6;
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        double num4 = circleParameter.Radius * 2.0;
                        if (!canUseAlternativeLeadSettings)
                        {
                            if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                _ = num4 / 4.0;
                                leadInLength = 0.79 * num4;
                                leadPoint.LeadInLength = leadInLength;
                            }
                            if (configuration.IsLaserMachine && num4 <= 3.0 * CommonConstants.MMScan)
                            {
                                leadInRadius = circleParameter.Radius / 2.0;
                                leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                            }
                        }
                        double startAngle = -45.0;
                        int num6 = 45;
                        int num7 = 8;
                        if (!meetPoint.IsEmpty)
                        {
                            num7 = 1;
                            startAngle = LineHelper.LineAngle(circleParameter.CenterPoint, meetPoint);
                        }
                        for (int i = 0; i < num7; i++)
                        {
                            if (startAngle == -45.0)
                            {
                                startAngle = 315.0;
                            }
                            leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, startAngle, bool0: true);
                            if (leadInLength == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double leadInDirection = startAngle + 180.0;
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                                leadPoint.LeadOutLength = leadOutLength;
                                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                            }
                            bool flag;
                            flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contourToReorder, ref leadPoint, bool0: true);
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
                                if (!(flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: false, hasPartialBevel: false, bool4: false)))
                                {
                                    if (startAngle == 315.0)
                                    {
                                        startAngle = -45.0;
                                    }
                                    startAngle += num6;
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
            bool flag2 = false;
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
                                bool flag4 = true;
                                if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject nextObject = GetNextObject(otherDrawObject, drawObjects);
                                    if (nextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceFormulaInnerLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref checkIntersections, ref leadRejected)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject previousObject = GetPreviousObject(drawObject, drawObjects);
                                    if (previousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TrySetFormulaInnerCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref checkIntersections, ref leadRejected, isUpdate: false)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = TryPlaceFormulaInnerCurveCurveLead(curve, curve2, startPoint, contour, nestedShapes, configuration, ref leadPoint, ref checkIntersections, ref leadRejected);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            {
                                bool flag4 = true;
                                if (otherDrawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject otherNextObject = GetNextObject(otherDrawObject, drawObjects);
                                    if (otherNextObject is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceInnerLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref checkIntersections, ref leadRejected, useFormula: true)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                    if (otherNextObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TrySetFormulaInnerCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref checkIntersections, ref leadRejected, isUpdate: false)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = TrySetFormulaInnerCurveLineLead(curve, previousEdgeLine, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: false, ref checkIntersections, ref leadRejected, isUpdate: false);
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
                                bool flag3 = true;
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject otherPreviousObject = GetPreviousObject(drawObject, drawObjects);
                                    if (otherPreviousObject is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = TryPlaceInnerLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: true, ref checkIntersections, ref leadRejected, useFormula: true)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (otherPreviousObject is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = TryPlaceFormulaInnerLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: true, ref checkIntersections, ref leadRejected)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                }
                                if (flag3)
                                {
                                    flag2 = TryPlaceFormulaInnerLineCurveLead(leadEdgeLine, curve3, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, flag9: false, ref checkIntersections, ref leadRejected);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            flag2 = TryPlaceInnerLineLineLead(leadEdgeLine, previousEdgeLine, null, startPoint, contour, contourToReorder, nestedShapes, configuration, drawObjects.Count, ref leadPoint, acrossTransition: false, ref checkIntersections, ref leadRejected, useFormula: true);
                            break;
                        default:
                            break;
                    }
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    flag2 = TryPlaceFormulaInnerCircleLead(circle, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref checkIntersections, ref leadRejected);
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    flag2 = TryPlaceFormulaInnerEllipseLead(ellipse, contour, contourToReorder, nestedShapes, configuration, ref leadPoint, ref checkIntersections, ref leadRejected);
                    break;
                default:
                    break;
            }
            if (flag2 && otherDrawObject.ObjectType != CommonEnums.EShape.Circle)
            {
                int num = -1;
                num = (!contourToReorder.CloseShapeParam.DrawingObjects.Contains(otherDrawObject)) ? contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(thirdDrawObject) : contourToReorder.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                List<IDrawObject> list = [.. contourToReorder.CloseShapeParam.DrawingObjects.Skip(num)];
                list.AddRange(contourToReorder.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(list);
                if (!(flag2 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, bevelCuttingType0, isOuterShape: false, hasPartialBevel: false, bool4: false)))
                {
                    RestoreSavedEdgeEndpoints(drawObjects);
                    contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                    contourToReorder.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    contour.CloseShapeParam.DrawingObjects.Clear();
                    contour.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    return flag2;
                }
            }
            if (flag2)
            {
                UpdatePiercingHole(leadPoint, configuration);
            }
            return flag2;
        }

        private static bool TryPlaceFormulaInnerLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected)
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
            if (flag9)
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
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    flag3 = true;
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
                    if (flag3)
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
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                leadInDirection = lineAngle + 90.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, bool0: false);
                    double num6 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                    double leadOutDirection = num6;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                if (placed && flag9 && transitionCurve is { } transition)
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

        private static bool TryUpdateFormulaInnerLineCurveLead(LineTool edgeLine, CurveTool precedingCurve, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, List<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected)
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
            if (flag9)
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
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(precedingCurve))
                {
                    flag3 = true;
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
                    if (flag3)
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
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedEdgeLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedEdgeLine.LineParam.EndPoint);
                }
                leadInDirection = lineAngle + 90.0;
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadInPoint);
                if (leadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, bool0: false);
                    double num7 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                    double leadOutDirection = num7;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                if (placed && flag9 && transitionCurve is { } transition)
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

        private static bool TrySetFormulaInnerCurveLineLead(CurveTool edgeCurve, LineTool precedingLine, CurveTool? transitionCurve, UnitPoint meetPoint, CloseShapeTool contour, CloseShapeTool contourToReorder, IReadOnlyList<CAMShapeTool> nestedShapes, Configuration configuration, int originalObjectCount, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected, bool isUpdate)
        {
            double leadInLength = 0.0;
            double leadOutLength;
            double leadInRadius = 0.0;
            double num3 = 0.0;
            double leadOutRadius = 0.0;
            leadPoint.LeadInRadius = leadInRadius;
            leadPoint.LeadOutRadius = leadOutRadius;
            bool placed = false;
            leadPoint.IsLeadInAsArcSelected = false;
            leadPoint.IsLeadOutAsArcSelected = false;
            if (flag9)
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
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                {
                    flag3 = true;
                }
                if (lengthsModified)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadInAndOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcLine, leadSize, MExtraOffsetDistance, edgeCurve, precedingLine, isOuter: false, configuration.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num3 = leadFormulaOutput.LeadIn.Length;
                    leadInRadius = leadFormulaOutput.LeadIn.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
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
                        num3 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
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
                    if (flag9)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    lineAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                }
                if (num3 != 0.0 && leadInRadius != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(edgeCurve, bool0: true);
                    double num7 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                    double leadInDirection = num7;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                leadOutDirection = lineAngle + 90.0 + 45.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                if (placed && flag9 && transitionCurve is { } transition)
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
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(edgeCurve, bool0: true);
                    double num5 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                    double leadInDirection = num5;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                    LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, bool0: false);
                    double num7 = lineSegmentFragmentFromCurve2.LineParam.Angle + 90.0 - 45.0;
                    double leadOutDirection = num7;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
            double num2 = 0.0;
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
                    num2 = leadFormulaOutput.LeadIn.Length;
                    leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                    leadOutLength = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        leadInRadius = (MOldLeadPoint ?? leadPoint).MeasureLeadArcRadius(leadOut: false);
                        num2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
                    }
                    else if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        num2 = (MOldLeadPoint ?? leadPoint).MeasureLeadLength(leadOut: false);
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
                if (num2 != 0.0 && leadInRadius != 0.0)
                {
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, bool0: false);
                        double num5 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                        double num6 = num5;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num6, bool0: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, bool0: true);
                        double num7 = lineSegmentFragmentFromCurve2.LineParam.Angle + 90.0;
                        double num8 = num7;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num8, bool0: true);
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
                        LineTool lineSegmentFragmentFromCurve3 = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, bool0: false);
                        double num9 = lineSegmentFragmentFromCurve3.LineParam.Angle + 90.0 - 45.0;
                        double num10 = num9;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num10, bool0: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        LineTool lineSegmentFragmentFromCurve4 = ShapeHelper.GetLineSegmentFragmentFromCurve(precedingCurve, bool0: false);
                        double num11 = lineSegmentFragmentFromCurve4.LineParam.Angle + 45.0;
                        double leadOutDirection = num11;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
                    }
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                double num3 = circleParameter.Radius * 2.0;
                if (configuration.IsLaserMachine && num3 <= 3.0 * CommonConstants.MMScan)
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
            int num4 = -45;
            int num5 = 45;
            int num6 = 8;
            int num7 = 0;
            while (true)
            {
                if (num7 < num6)
                {
                    if (num4 == -45)
                    {
                        num4 = 315;
                    }
                    leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, num4, bool0: true);
                    if (leadInLength != 0.0 && leadInRadius != 0.0)
                    {
                        int leadInDirection = num4 + 180;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                        double leadOutDirection = num4 + 180 - 45.0;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                        leadPoint.LeadOutLength = leadOutLength;
                        leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                    }
                    else
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                        double endAngle = (num4 + 180.0) % 360.0;
                        CurveParameter curveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, num4, endAngle)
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
                        CurveParameter otherCurveParameter = new(circle.CircleParam.CenterPoint, circle.CircleParam.Radius, endAngle, num4)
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
                        if (flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint, leadPoint.Type, isOuterShape: false, hasPartialBevel: false, bool4: false))
                        {
                            break;
                        }
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                        num4 += num5;
                        contourToReorder.CloseShapeParam.DrawingObjects.Clear();
                        contourToReorder.CloseShapeParam.DrawingObjects.AddRange(contour.CloseShapeParam.DrawingObjects);
                    }
                    else
                    {
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                        num4 += num5;
                    }
                    num7++;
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
                double num3 = circleParameter.Radius * 2.0;
                if (configuration.IsLaserMachine && num3 <= 3.0 * CommonConstants.MMScan)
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
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                    double num6 = lineAngle + 180.0 - 45.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, num6, bool0: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                }
                else
                {
                    double leadOutDirection = lineAngle - 180.0 + 45.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                    leadPoint.LeadOutLength = leadOutLength;
                    leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LeadOutPoint, leadPoint.LiloPointOnShape);
                }
            }
            else
            {
                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
            }
            placed = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
            int num4 = -45;
            LineTool? ellipsePolyLineAtAngle;
            while (true)
            {
                if (num4 < 360)
                {
                    if (num4 == -45)
                    {
                        num4 = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipse.EllipseParam.CenterPoint, num4);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num5 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num5 != -1)
                        {
                            num5 = (num5 == 0) ? (list.Count - 1) : (num5 - 1);
                            drawObject = list[num5];
                        }
                        leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint firstUnitPoint = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint = drawObject.ShapeParam.Points[1];
                        _ = LineHelper.LineAngle(firstUnitPoint, unitPoint);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            int leadInDirection = num4 + 180;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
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
                            double leadOutDirection = num4 + 180 - 45.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
                            leadPoint.LeadOutLength = leadOutLength;
                            leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, leadPoint.LeadOutPoint);
                        }
                        else
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        flag = !validate || LeadValidationHelper.IsValidLeadInOutPoints(contour, ref leadPoint, bool0: true);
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
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                    }
                    num4 += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> drawObjects = [];
            int num8 = list.IndexOf(ellipsePolyLineAtAngle);
            drawObjects.Add(ellipsePolyLineAtAngle);
            if (num8 != list.Count - 1)
            {
                drawObjects.AddRange(list.Skip(num8 + 1));
            }
            if (num8 > 0)
            {
                drawObjects.AddRange(list.Take(num8));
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
            IDrawObject? leadOutShape = LeadHelper.CreateLeadOutShape(leadPoint, flag9: true);
            if (leadOutShape == null)
            {
                return false;
            }
            IDrawObject? otherLeadOutShape = LeadHelper.CreateLeadOutShape(leadPoint, flag9: false);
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

        internal static void ResetValues(ref double leadOutLength, double value6 = 0.0)
        {
            leadOutLength = value6;
        }

        internal static void ResetValues(ref double value6, ref double value7, double value8 = 0.0)
        {
            value6 = value8;
            value7 = value8;
        }

        internal static void ResetValues(ref double value6, ref double leadOutRadius, ref double value7, double value8 = 0.0)
        {
            value6 = value8;
            leadOutRadius = value8;
            value7 = value8;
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

        private static bool TryUpdateOuterCurveLineLead(CurveTool edgeCurve, LineTool precedingLine, UnitPoint meetPoint, CloseShapeTool contour, List<CAMShapeTool> nestedShapes, Configuration configuration, ref LeadPoint leadPoint, bool flag9, ref bool validate, ref bool leadRejected, bool useAlternativeSettings)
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
            if (flag9)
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
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(edgeCurve))
                {
                    flag3 = true;
                }
                if (!useAlternativeSettings && lengthsModified && !leadPoint.IsModified)
                {
                    num = (2.0 * cuttingOffset) + MExtraOffsetDistance;
                    leadInRadius = edgeCurve.CurveParam.Radius;
                    leadOutLength = (1.5 * cuttingOffset) + MExtraOffsetDistance;
                    if (flag3)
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
                double num3;
                double leadOutDirection;
                LineTool trimmedPrecedingLine = (LineTool)precedingLine.Clone();
                if (PointHelper.Distance(precedingLine.LineParam.EndPoint, leadPoint.LiloPointOnShape) < PointHelper.Distance(precedingLine.LineParam.StartPoint, leadPoint.LiloPointOnShape))
                {
                    if (flag9)
                    {
                        trimmedPrecedingLine.LineParam.EndPoint = leadPoint.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.StartPoint);
                }
                else
                {
                    if (flag9)
                    {
                        trimmedPrecedingLine.LineParam.StartPoint = leadPoint.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, trimmedPrecedingLine.LineParam.EndPoint);
                }
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    double num5;
                    num5 = LineHelper.LineAngle(edgeCurve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, edgeCurve))
                    {
                        num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, edgeCurve.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint.IsLeadInAsArcSelected = false;
                        double leadInDirection = num5;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadInLength, leadInDirection, bool0: true);
                        leadPoint.LeadInLength = leadInLength;
                        leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    }
                    else
                    {
                        double num7 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadInRadius, bool0: false);
                        double leadInAngle = num5 - num7 + 180.0;
                        if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            leadInAngle = Math.Abs(num5 + num7) + 180.0;
                        }
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = num;
                        leadPoint.LeadInRadius = leadInRadius;
                        leadPoint.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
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
                leadOutDirection = num3 + 180.0;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadOutLength, leadOutDirection, bool0: true);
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

        public static void GetLeadInOutObjectValuesFromOldLeadPoint(LeadPoint leadPoint, IReadOnlyList<IDrawObject> drawObjects, ref double leadInRadius, ref double leadInLength, ref double double4, ref double leadInAngle, ref double leadOutRadius, ref double firstLeadOutLength, ref double secondLeadOutLength, ref double leadOutAngle)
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
                            double4 = lineParameter.Length;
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
                            bool flag2 = false;
                            IDrawObject fourthDrawObject = drawObjects[k];
                            UnitPoint[] polylinePoints2 = fourthDrawObject.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < polylinePoints2.Length - 1; l++)
                            {
                                if (LineHelper.IsFloatingPointInLine(polylinePoints2[l], polylinePoints2[l + 1], leadPoint.LiloPointOnShape, 3.0))
                                {
                                    thirdDrawObject = fourthDrawObject;
                                    flag2 = true;
                                    break;
                                }
                            }
                            if (flag2)
                            {
                                break;
                            }
                        }
                        if (thirdDrawObject != null && thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                        {
                            double angle2 = ((thirdDrawObject.ShapeParam as LineParameter)
                                ?? throw new InvalidOperationException()).Angle;
                            double num2 = 0.0 - angle2 + otherLineParameter.Angle;
                            leadOutAngle = num2;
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

        public static void GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(LeadPoint leadPoint, ref double leadInRadius, ref double double3, ref double leadInLength, ref double leadOutRadius, ref double double6, ref double leadOutLength)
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
                            double3 = arcLenght;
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
                            double6 = arcLenght2;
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
