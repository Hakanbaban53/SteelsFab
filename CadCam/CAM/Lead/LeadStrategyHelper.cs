using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.Data.Providers;
using SteelsFab.Data.Model;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LeadStrategyHelper
    {
        private class LeadEdgePair
        {
            [field: CompilerGenerated]
            public required LeadEdge Class283_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public required LeadEdge Class283_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private class LeadEdge
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [CompilerGenerated]
            private UnitPoint unitPoint_1;

            [field: CompilerGenerated]
            public required IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public UnitPoint StartPoint
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get => unitPoint_1; [CompilerGenerated]
                set => unitPoint_1 = value;
            }
        }

        private static LeadEdgePair? class282_0;

        [field: CompilerGenerated]
        private static LeadPoint? MOldLeadPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static double MExtraOffsetDistance
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        internal static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, LeadPoint leadPoint1, List<CAMShapeTool> list0, ref bool bool0, Func<bool>? func27, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0, bool bool1, bool bool3 = false)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            bool flag = closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            bool flag2 = LoopHelper.HasLoops(leadPoint1.DrawObjects);
            string id = closeShapeTool.Id;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list_1, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
            leadPoint1.DrawObjects.Clear();
            leadPoint1.DrawObjects.AddRange(list_1);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
            int count = list_1.Count;
            bool bool_4 = false;
            List<LoopDetails> list_2 = [];
            if (flag2)
            {
                list_2 = LeadHelper.GetLoopDetails(closeShapeTool2);
                LeadHelper.RemoveLoops(list_2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, list_1);
            }
            List<IDrawObject> list = [];
            if (leadLocationStrategy0 != CuttingOrderHelper.GetDefaultLeadLocation())
            {
                list = CuttingOrderHelper.ArrangeObjectsByLeadLocation(leadLocationStrategy0, list_1);
            }
            else
            {
                list = CuttingOrderHelper.GetRightBottomObjects(list_1);
                list = [.. list.Where(idrawObject_0 => !LeadHelper.HasMicroJoint(idrawObject_0))];
            }
            if (list.Count == 0)
            {
                list = list_1;
            }
            if (bool3)
            {
                Dictionary<int, IDrawObject> dictionary = [];
                bool flag3 = false;
                List<IDrawObject> list2 = [.. closeShapeTool2.CloseShapeParam.DrawingObjects];
                for (int num = 0; num < list2.Count; num++)
                {
                    IDrawObject drawObject = list2[num];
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
                    Dictionary<int, IDrawObject> dictionary2 = (from keyValuePair_0 in dictionary.ToList()
                                                                orderby ShapeHelper.GetStartPoint(keyValuePair_0.Value).YWhole
                                                                select keyValuePair_0).ToDictionary(keyValuePair_0 => keyValuePair_0.Key, keyValuePair_0 => keyValuePair_0.Value);
                    dictionary = dictionary2;
                }
                int num2 = -1;
                foreach (KeyValuePair<int, IDrawObject> item in dictionary)
                {
                    num2++;
                    IDrawObject value = item.Value;
                    int num3 = (!flag2 || num2 == 0) ? item.Key : closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(value);
                    LoopDetails? loopDetails = null;
                    UnitPoint unitPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, value, tryLeadAt0);
                    if (flag2)
                    {
                        loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(unitPoint, list_2);
                        if (num2 == 0)
                        {
                            LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool2.CloseShapeParam.DrawingObjects);
                            LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                            LeadHelper.AddLoops(list_2, loopDetails, list_1);
                        }
                        else
                        {
                            LeadHelper.RemoveLoop(loopDetails, closeShapeTool2.CloseShapeParam.DrawingObjects);
                            LeadHelper.RemoveLoop(loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                            LeadHelper.RemoveLoop(loopDetails, list_1);
                        }
                        closeShapeTool.InvalidateContourRegion();
                    }
                    num3 = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(value);
                    if (flag2 && loopDetails != null)
                    {
                        _ = list_1[num3];
                        if (!loopDetails.MeetPoint.EqualsInPrecision4(unitPoint))
                        {
                            loopDetails = null;
                            RestoreLoops(list_2, closeShapeTool2, closeShapeTool, list_1);
                            num3 = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(value);
                        }
                    }
                    bool flag4 = GetOuterCloseShapeLeadPoint(bevelCuttingType0, list_1, num3, closeShapeTool, closeShapeTool2, list0, ref leadPoint1, ref bool0, ref bool_4, bool1, leadLocationStrategy0, tryLeadAt0, bool5: false);
                    if (bool3 && flag4)
                    {
                        List<IDrawObject>? list3 = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint1.DrawObjects, leadPoint1.CuttingDirection, bool2: true, bool3: false);
                        if (list3 == null)
                        {
                            flag4 = false;
                        }
                        if (flag4 && list3 is not null)
                        {
                            leadPoint1.DrawObjects.Clear();
                            leadPoint1.DrawObjects.AddRange(list3);
                            flag4 = TryApplyLeadBevels(leadPoint1);
                        }
                        if (!flag4)
                        {
                            leadPoint1.DrawObjects.Clear();
                            leadPoint1.DrawObjects.AddRange(list_1);
                            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                        }
                    }
                    if (flag4)
                    {
                        return flag4;
                    }
                }
                list_2 = [];
                if (flag2)
                {
                    list_2 = LeadHelper.GetLoopDetails(closeShapeTool2);
                    LeadHelper.RemoveLoops(list_2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                    LeadHelper.RemoveLoops(list_2, closeShapeTool.CloseShapeParam.DrawingObjects);
                    LeadHelper.RemoveLoops(list_2, list_1);
                }
            }
            count = list.Count;
            int num4 = 0;
            bool flag5;
            while (true)
            {
                if (num4 < count)
                {
                    IDrawObject drawObject2 = list[num4];
                    if (!flag)
                    {
                        LoopDetails? loopDetails2 = null;
                        UnitPoint unitPoint2 = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, drawObject2, tryLeadAt0);
                        if (flag2)
                        {
                            loopDetails2 = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(unitPoint2, list_2);
                            if (num4 == 0)
                            {
                                LeadHelper.AddLoops(list_2, loopDetails2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                                LeadHelper.AddLoops(list_2, loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                                LeadHelper.AddLoops(list_2, loopDetails2, list_1);
                            }
                            else
                            {
                                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                                LeadHelper.RemoveLoop(loopDetails2, list_1);
                            }
                            closeShapeTool.InvalidateContourRegion();
                        }
                        int num5 = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                        if (flag2 && loopDetails2 != null)
                        {
                            _ = list_1[num5];
                            if (!loopDetails2.MeetPoint.EqualsInPrecision4(unitPoint2))
                            {
                                loopDetails2 = null;
                                RestoreLoops(list_2, closeShapeTool2, closeShapeTool, list_1);
                                num5 = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                            }
                        }
                        flag5 = GetOuterCloseShapeLeadPoint(bevelCuttingType0, list_1, num5, closeShapeTool, closeShapeTool2, list0, ref leadPoint1, ref bool0, ref bool_4, bool1, leadLocationStrategy0, tryLeadAt0);
                        if (bool3 && flag5)
                        {
                            List<IDrawObject>? list4 = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint1.DrawObjects, leadPoint1.CuttingDirection, bool2: true, bool3: false);
                            if (list4 == null)
                            {
                                flag5 = false;
                            }
                            if (flag5 && list4 is not null)
                            {
                                leadPoint1.DrawObjects.Clear();
                                leadPoint1.DrawObjects.AddRange(list4);
                                flag5 = TryApplyLeadBevels(leadPoint1);
                            }
                            if (!flag5)
                            {
                                leadPoint1.DrawObjects.Clear();
                                leadPoint1.DrawObjects.AddRange(list_1);
                                closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                            }
                        }
                        if (flag5)
                        {
                            break;
                        }
                        RestoreSavedEdgeEndpoints(list_1);
                        leadPoint1.DrawObjects.Clear();
                        leadPoint1.DrawObjects.AddRange(list_1);
                        closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                        if (flag2)
                        {
                            RestoreLoops(list_2, closeShapeTool2, closeShapeTool, list_1);
                        }
                        if (bool_4 && bool0 && num4 == count - 1 && func27 != null)
                        {
                            _ = func27();
                            if (LeadPartCheckState.bool_3)
                            {
                                num4 = -1;
                                bool0 = false;
                            }
                        }
                        num4++;
                        continue;
                    }
                    bool bool_5 = !closeShapeTool.IsOuterShape;
                    LineParameter lineParameter = drawObject2.ShapeParam as LineParameter
                        ?? throw new InvalidOperationException();
                    UnitPoint unitPoint_ = LineHelper.LineMidpointWhole(lineParameter.StartPoint, lineParameter.EndPoint);
                    return TryMoveOuterLeadPoint(leadPoint1, closeShapeTool2, ref unitPoint_, bool_5, 0.0);
                }
                throw new LeadPointFailedException();
            }
            return flag5;
        }

        private static bool TryMoveOuterLeadPoint(LeadPoint leadPoint_1, CloseShapeTool closeShapeTool_0, ref UnitPoint unitPoint_0, bool bool_0, double double_2, NewLeadPointManuallyInput? newLeadPointManuallyInput_0 = null, UpdateLeadPointInput? updateLeadPointInput_0 = null)
        {
            bool flag = true;
            Func<bool>? func = null;
            if (newLeadPointManuallyInput_0 != null)
            {
                flag = newLeadPointManuallyInput_0.IsAllowedToValidate;
                func = newLeadPointManuallyInput_0.WarnIntersectionAction;
            }
            else if (updateLeadPointInput_0 != null)
            {
                flag = updateLeadPointInput_0.IsAllowedToValidate;
                func = updateLeadPointInput_0.WarnIntersectionAction;
            }
            List<IDrawObject> drawObjects = leadPoint_1.DrawObjects;
            bool flag2 = leadPoint_1.DrawObjects.Any(drawObject8 => drawObject8.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            double double_3 = 0.01;
            bool flag3 = false;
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
            double num2 = leadPoint_1.LeadInAngle;
            double num3 = leadPoint_1.LeadOutAngle;
            double num4 = leadPoint_1.LeadInLength;
            double num5 = leadPoint_1.LeadOutLength;
            double double_4 = leadPoint_1.LeadInRadius;
            double double_5 = leadPoint_1.LeadOutRadius;
            double double_6 = leadPoint_1.LeadInLength;
            double double_7 = leadPoint_1.LeadOutLength;
            bool flag7 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag8 = leadPoint_1.IsLeadOutAsArcSelected;
            bool flag9 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag10 = leadPoint_1.IsLeadOutAsArcSelected;
            leadPoint_1.CuttingDirection = CommonEnums.ERotationDirection.CCW;
            if (!bool_0)
            {
                leadPoint_1.CuttingDirection = CommonEnums.ERotationDirection.CW;
            }
            if (leadPoint_1.IsModified)
            {
                if (leadPoint_1.LeadInObject != null)
                {
                    switch (leadPoint_1.RequireLeadInObject().ObjectType)
                    {
                        case CommonEnums.EShape.Line:
                            {
                                LineParameter lineParameter = leadPoint_1.RequireLeadInObject().ShapeParam as LineParameter
                                    ?? throw new InvalidOperationException();
                                num4 = lineParameter.Length;
                                IDrawObject? drawObject = null;
                                for (int num6 = 0; num6 < list_.Count; num6++)
                                {
                                    bool flag11 = false;
                                    IDrawObject drawObject2 = list_[num6];
                                    UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                                    for (int num7 = 0; num7 < polylinePoints.Length - 1; num7++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints[num7], polylinePoints[num7 + 1], leadPoint_1.LiloPointOnShape, double_2))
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
                                    LineParameter drawLineParameter = drawObject.ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    double angle = drawLineParameter.Angle;
                                    double num8 = angle - lineParameter.Angle;
                                    num2 = num8;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter arcParameter = leadPoint_1.RequireLeadInObject().ShapeParam as ArcParameter
                                    ?? throw new InvalidOperationException();
                                double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                                double_4 = arcParameter.Radius;
                                double_6 = arcLenght;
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
                if (leadPoint_1.LeadOutObject != null)
                {
                    switch (leadPoint_1.RequireLeadOutObject().ObjectType)
                    {
                        case CommonEnums.EShape.Line:
                            {
                                LineParameter lineParameter2 = leadPoint_1.RequireLeadOutObject().ShapeParam as LineParameter
                                    ?? throw new InvalidOperationException();
                                num5 = lineParameter2.Length;
                                IDrawObject? drawObject3 = null;
                                for (int num9 = 0; num9 < list_.Count; num9++)
                                {
                                    bool flag12 = false;
                                    IDrawObject drawObject4 = list_[num9];
                                    UnitPoint[] polylinePoints2 = drawObject4.GetPolylinePoints(isAllPoints: true);
                                    for (int num10 = 0; num10 < polylinePoints2.Length - 1; num10++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints2[num10], polylinePoints2[num10 + 1], leadPoint_1.LiloPointOnShape, double_2))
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
                                    LineParameter drawLineParameter = drawObject3.ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    double angle2 = drawLineParameter.Angle;
                                    double num11 = 0.0 - angle2 + lineParameter2.Angle;
                                    num3 = num11;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter arcParameter2 = leadPoint_1.RequireLeadOutObject().ShapeParam as ArcParameter
                                    ?? throw new InvalidOperationException();
                                double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                                double_5 = arcParameter2.Radius;
                                double_7 = arcLenght2;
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
            int num12 = -1;
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(list_, unitPoint_0, double_2);
            if (tuple == null)
            {
                return false;
            }
            num12 = tuple.Item1;
            drawObject5 = tuple.Item2;
            if (drawObject5 == null)
            {
                return false;
            }
            Configuration configuration = Configuration.GetConfiguration();
            double num13 = LeadFormulas.Smethod1(configuration, !bool_0);
            CommonEnums.EShape eShape_ = ShapeHelper.DetectShapeType(list_);
            _ = ShapeHelper.GetShapeReferencePoint(eShape_, list_);
            bool flag13 = false;
            while (true)
            {
                if (!bool_0)
                {
                    bool flag14 = false;
                    if (flag2)
                    {
                        OuterCloseShapeLeadPoint.HitWidth = double_2;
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
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(unitPoint_0, loopDetails2, double_2);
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
                        if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_2, ref unitPoint_1) || flag14)
                        {
                            if (unitPoint_1 == UnitPoint.Empty && flag14)
                            {
                                unitPoint_1 = unitPoint_0;
                            }
                            LeadPoint? leadPoint = LeadPointFactory.CreateOuterCloseShapeLeadAt(newLeadPointManuallyInput_0, num12, unitPoint_1);
                            if (leadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint_1, leadPoint);
                                return true;
                            }
                        }
                    }
                    leadPoint_1.CuttingDirection = CommonEnums.ERotationDirection.CW;
                    num2 = leadPoint_1.LeadInAngle;
                    num3 = leadPoint_1.LeadOutAngle;
                    num4 = leadPoint_1.LeadInLength;
                    num5 = leadPoint_1.LeadOutLength;
                    double_4 = leadPoint_1.LeadInRadius;
                    double_5 = leadPoint_1.LeadOutRadius;
                    double_6 = leadPoint_1.LeadInLength;
                    double_7 = leadPoint_1.LeadOutLength;
                    flag7 = leadPoint_1.IsLeadInAsArcSelected;
                    flag8 = leadPoint_1.IsLeadOutAsArcSelected;
                    flag9 = leadPoint_1.IsLeadInAsArcSelected;
                    flag10 = leadPoint_1.IsLeadOutAsArcSelected;
                }
                if (!bool_0)
                {
                    if (drawObject5.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                    if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                    {
                        flag9 = true;
                        flag10 = true;
                        leadPoint_1.IsLeadInAsArcSelected = true;
                        leadPoint_1.IsLeadOutAsArcSelected = true;
                        if (!flag13)
                        {
                            if (drawObject5.ObjectType == CommonEnums.EShape.Circle)
                            {
                                double_4 = 2.0 * num13;
                                double_6 = double_4 * 2.0 * 3.14 / 2.0;
                                double_5 = 2.0 * num13;
                                double_7 = double_5 * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                double_4 = 3.0 * num13;
                                double_6 = double_4 * 2.0 * 3.14 / 5.0;
                                double_5 = 3.0 * num13;
                                double_7 = 1.5 * num13;
                            }
                            leadPoint_1.LeadInRadius = double_4;
                            leadPoint_1.LeadOutRadius = double_5;
                            leadPoint_1.LeadInLength = double_6;
                            leadPoint_1.LeadOutLength = double_7;
                        }
                    }
                }
                if (bool_0 && !configuration.UseManualLeadInLeadOutSettings && ShapeHelper.GetCollectionType(list_, bool_0: true) == CommonEnums.DrawingObjectCollectionType.OnlyLines)
                {
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_2, ref unitPoint_2))
                    {
                        if (unitPoint_2 == UnitPoint.Empty)
                        {
                            unitPoint_2 = unitPoint_0;
                        }
                        if (newLeadPointManuallyInput_0 != null)
                        {
                            LeadPoint? leadPoint2 = LeadPointFactory.CreateInnerCloseShapeLeadAt(newLeadPointManuallyInput_0, num12, unitPoint_2);
                            if (leadPoint2 != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint_1, leadPoint2);
                                leadPoint_1.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                        if (updateLeadPointInput_0 != null)
                        {
                            LeadPoint? leadPoint3 = LeadPointFactory.RecreateInnerCloseShapeLeadAt(updateLeadPointInput_0, num12, unitPoint_2);
                            if (leadPoint3 != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint_1, leadPoint3);
                                leadPoint_1.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                    }
                }
                if (bool_0 && !configuration.UseManualLeadInLeadOutSettings)
                {
                    flag7 = true;
                    flag8 = true;
                    leadPoint_1.IsLeadInAsArcSelected = true;
                    leadPoint_1.IsLeadOutAsArcSelected = true;
                    flag8 = false;
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    if (!leadPoint_1.IsModified && !flag13)
                    {
                        double_4 = 3.0 * num13;
                        double_6 = double_4 * 2.0 * 3.14 / 5.0;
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
                            double_7 = 0.0;
                            double_5 = 0.0;
                        }
                        else
                        {
                            flag8 = false;
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            double_7 = CommonConstants.MMScan;
                            double_5 = double_7;
                            num5 = double_7;
                        }
                        leadPoint_1.LeadInRadius = double_4;
                        leadPoint_1.LeadOutRadius = double_5;
                        leadPoint_1.LeadInLength = double_6;
                        leadPoint_1.LeadOutLength = double_7;
                        if (configuration.IsLaserMachine)
                        {
                            ResetValues(ref double_7, ref double_5);
                            ResetLeadOut(leadPoint_1);
                        }
                        if (drawObject5.ObjectType == CommonEnums.EShape.Circle)
                        {
                            if (!configuration.UseManualLeadInLeadOutSettings && !leadPoint_1.IsModified)
                            {
                                CircleParameter circleParameter = (CircleParameter)drawObject5.ShapeParam;
                                double radius = circleParameter.Radius;
                                double num14 = radius * 2.0;
                                if (configuration.IsLaserMachine)
                                {
                                    if (num14 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        double_4 = radius / 2.0;
                                        double_6 = Math.PI * 2.0 * double_4 / 2.0;
                                        leadPoint_1.LeadInRadius = double_4;
                                        leadPoint_1.LeadInLength = double_6;
                                    }
                                }
                                else if (num14.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    double_4 = num14 / 4.0;
                                    double_6 = 0.79 * num14;
                                    leadPoint_1.LeadInRadius = double_4;
                                    leadPoint_1.LeadInLength = double_6;
                                }
                            }
                        }
                        else if (drawObject5.ObjectType == CommonEnums.EShape.Curve && !configuration.UseManualLeadInLeadOutSettings && !leadPoint_1.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject5.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double num15 = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (num15 <= 3.0 * CommonConstants.MMScan)
                                {
                                    double_4 = radius2 / 2.0;
                                    double_6 = Math.PI * 2.0 * double_4 / 2.0;
                                    leadPoint_1.LeadInRadius = double_4;
                                    leadPoint_1.LeadInLength = double_6;
                                }
                            }
                            else if (num15.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                double_4 = num15 / 4.0;
                                double_6 = 0.79 * num15;
                                leadPoint_1.LeadInRadius = double_4;
                                leadPoint_1.LeadInLength = double_6;
                            }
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
                    flag16 = LeadPoint.HasSideAndBevelTransition(closeShapeTool_0);
                }
                if (flag16)
                {
                    flag15 = LeadPoint.IsSideAndBevelTransitionApplicable(drawObject5);
                }
                if (flag15)
                {
                    if (bool_0)
                    {
                        flag7 = false;
                        flag8 = false;
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        flag9 = false;
                        flag10 = false;
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        num2 = 90.0;
                        num3 = 45.0;
                    }
                }
                while (true)
                {
                    switch (drawObject5)
                    {
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                UnitPoint unitPoint_5 = drawObject5.ShapeParam.Points[0];
                                UnitPoint unitPoint_6 = drawObject5.ShapeParam.Points[1];
                                unitPoint = LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref unitPoint_5, ref unitPoint_6, ref unitPoint_0, bool0: false);
                                if (unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_6.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_6.Y, double_3))
                                {
                                    if (num12 == list_.Count - 1)
                                    {
                                        num12 = 0;
                                        drawObject5 = list_[0];
                                    }
                                    else
                                    {
                                        num12++;
                                        drawObject5 = list_[num12];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_5.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_5.Y, double_3))
                                {
                                    int count = list_.Count;
                                    IDrawObject drawObject7 = list_[num12];
                                    IDrawObject idrawObject_ = list_[(count + num12 - 1) % count];
                                    LineParameter lineParameter3 = (LineParameter)drawObject7.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject7);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                                    leadPoint_1.LiloPointOnShape = lineParameter3.StartPoint;
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num38 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint14 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_4, bool0: false);
                                            double num39 = LineHelper.LineAngle(unitPoint14, leadPoint_1.LiloPointOnShape);
                                            double num20 = num39 - num38;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint14, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint14;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num40 = shapeAngle + 180.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num40, bool0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num40 += 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num40, bool0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num41 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint15 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), double_5, bool0: false);
                                            double num42 = LineHelper.LineAngle(unitPoint15, leadPoint_1.LiloPointOnShape);
                                            double num23 = num42 + num41;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint15, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint15;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num43 = shapeAngle2 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num43, bool0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num43 += 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num43, bool0: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(unitPoint_5, unitPoint_6);
                                    leadPoint_1.LiloPointOnShape = unitPoint;
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num44 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint16 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool0: false);
                                            double num45 = LineHelper.LineAngle(unitPoint16, leadPoint_1.LiloPointOnShape);
                                            double num20 = num45 - num44;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint16, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint16;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num20 = num + 180.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                        CloseShapeTool closeShapeTool4 = closeShapeTool_0;
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool? closeShapeTool5 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_1.DrawObjects]);
                                            if (closeShapeTool5 is not null)
                                            {
                                                closeShapeTool5.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool4 = closeShapeTool5;
                                            }
                                        }
                                        if (!closeShapeTool4.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num20 += 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num46 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint17 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool0: false);
                                            double num47 = LineHelper.LineAngle(unitPoint17, leadPoint_1.LiloPointOnShape);
                                            double num23 = num47 + num46;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint17, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint17;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                        CloseShapeTool closeShapeTool6 = closeShapeTool_0;
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool? closeShapeTool7 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_1.DrawObjects]);
                                            if (closeShapeTool7 is not null)
                                            {
                                                closeShapeTool7.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool6 = closeShapeTool7;
                                            }
                                        }
                                        if (!closeShapeTool6.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num23 += 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (flag3)
                                    {
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, unitPoint_6)
                                        {
                                            IsGenerated = drawObject5.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject5.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject5.ShapeParam.Bevel),
                                            IsLastCut = drawObject5.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint_5, unitPoint)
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
                                goto IL_27c8;
                            }
                        case { ObjectType: CommonEnums.EShape.Curve }:
                            {
                                bool flag17 = false;
                                CurveTool curveTool = (CurveTool)drawObject5;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, unitPoint_0, 0.0001);
                                bool flag18;
                                if (!(flag18 = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, double_2)))
                                {
                                    flag18 = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, double_3);
                                }
                                if (flag18)
                                {
                                    if (num12 == list_.Count - 1)
                                    {
                                        num12 = 0;
                                        drawObject5 = list_[0];
                                    }
                                    else
                                    {
                                        num12++;
                                        drawObject5 = list_[num12];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, double_3))
                                {
                                    unitPoint = curveParam.StartPoint;
                                    num = curveParam.StartAngle;
                                    flag17 = true;
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(curveParam.CenterPoint, unitPoint);
                                }
                                leadPoint_1.LiloPointOnShape = unitPoint;
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref double_4, ref double_6);
                                            leadPoint_1.LeadInRadius = double_4;
                                            leadPoint_1.LeadInLength = double_6;
                                        }
                                        bool flag19 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num29 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint6 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag19 ? (num + 180.0) : num), double_4, bool0: false);
                                            double num20 = flag19 ? (num - num29) : (num + 180.0 - num29);
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint6, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint6;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool? closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_1.DrawObjects]);
                                            if (closeShapeTool2 is not null)
                                            {
                                                closeShapeTool2.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                        }
                                        double num20 = num - 90.0 - num2;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            num20 += 180.0;
                                        }
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (flag8)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            CloseShapeTool closeShapeTool_1 = closeShapeTool;
                                            if (flag16 && flag15)
                                            {
                                                CloseShapeTool? closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_1.DrawObjects]);
                                                if (closeShapeTool3 is not null)
                                                {
                                                    closeShapeTool3.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                    closeShapeTool_1 = closeShapeTool3;
                                                }
                                            }
                                            bool flag20 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_1, curveTool);
                                            double num30 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint7 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag20 ? (num + 180.0) : num), double_5, bool0: false);
                                            double num23 = flag20 ? (num + num30) : (num + 180.0 + num30);
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint7, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint7;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + 90.0 + num3;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            num23 += 180.0;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        bool flag21 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num31 = double_6 * 360.0 / (Math.PI * 2.0 * double_4);
                                            UnitPoint unitPoint8 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag21 ? num : (num + 180.0)), double_4, bool0: false);
                                            double num20 = flag21 ? (num + 180.0 - num31) : (num - num31);
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint8, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint8;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 * 360.0 / (Math.PI * 2.0 * double_4);
                                        }
                                        double num20 = num + 90.0 - num2;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            num20 += 180.0;
                                        }
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            bool flag22 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                            double num32 = double_7 * 360.0 / (Math.PI * 2.0 * double_5);
                                            UnitPoint unitPoint9 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag22 ? num : (num + 180.0)), double_5, bool0: false);
                                            double num23 = flag22 ? (num + 180.0 + num32) : (num + num32);
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint9, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint9;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 * 360.0 / (Math.PI * 2.0 * double_5);
                                        }
                                        double num23 = num - 90.0 + num3;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            num23 += 180.0;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3 && !flag17)
                                {
                                    CurveParameter curveParameter2 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, leadPoint_1.LiloPointOnShape, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter curveParameter3 = curveParameter2;
                                    CurveParameter curveParameter4 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, leadPoint_1.LiloPointOnShape, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter curveParameter5 = curveParameter4;
                                    if (Math.Abs(curveParameter3.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle) || Math.Abs(curveParameter5.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle))
                                    {
                                        if (num12 == list_.Count - 1)
                                        {
                                            num12 = 0;
                                            drawObject5 = list_[0];
                                        }
                                        else
                                        {
                                            num12++;
                                            drawObject5 = list_[num12];
                                        }
                                        break;
                                    }
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter3));
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter5));
                                    flag4 = true;
                                }
                                goto IL_27c8;
                            }
                        case { ObjectType: CommonEnums.EShape.Circle }:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject5.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, unitPoint_0, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, bool0: true);
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref double_4, ref double_6);
                                            leadPoint_1.LeadInRadius = double_4;
                                            leadPoint_1.LeadInLength = double_6;
                                        }
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num33 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint10 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_4, bool0: false);
                                            double num20 = num - num33;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint10, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint10;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                        }
                                        double num20 = num - 90.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (leadPoint_1.IsLeadOutAsArcSelected)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            double num34 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint11 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_5, bool0: false);
                                            double num23 = num + num34;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint11, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint11;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + 90.0 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num35 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint12 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_4, bool0: false);
                                            double num20 = num - num35 + 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint12, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint12;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num20 = num + 90.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            double num36 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint13 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_5, bool0: false);
                                            double num23 = num + num36 + 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint13, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint13;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num23 = num - 90.0 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3)
                                {
                                    double num37 = num + 180.0;
                                    CommonEnums.EArc3PDirection direction2 = bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                    CurveParameter curveParameter6 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num, num37)
                                    {
                                        Direction = direction2,
                                        IsGenerated = circleParameter2.IsGenerated,
                                        IsConvertedToNormal = circleParameter2.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel),
                                        IsLastCut = circleParameter2.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam = curveParameter6;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                    CurveParameter curveParameter7 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num37, num)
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
                                goto IL_27c8;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints3 = drawObject5.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int num48 = 0; num48 < polylinePoints3.Length - 1; num48++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints3[num48], polylinePoints3[num48 + 1], unitPoint_0, double_2))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints3[num48], polylinePoints3[num48 + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints3[num48], polylinePoints3[num48 + 1], unitPoint_0, bool0: false);
                                        count2 = num48;
                                        break;
                                    }
                                }
                                double num20;
                                double num23;
                                if (bool_0)
                                {
                                    num20 = 180.0 + num - num2;
                                    num23 = num + num3;
                                }
                                else
                                {
                                    num20 = 180.0 + num - num2;
                                    num23 = num + num3;
                                }
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_6, num20, bool0: true);
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_7, num23, bool0: true);
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3)
                                {
                                    flag3 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                }
                                if (!flag3 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3)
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
                                goto IL_27c8;
                            }
                        case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                            {
                                EllipseTool? ellipseTool = ellipse;
                                CommonEnums.EArc3PDirection eArc3PDirection_ = bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint_0);
                                double num16 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                                num16 += CommonConstants.MMScan;
                                List<IDrawObject> list2 = [];
                                list2 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                                list2 = ShapeHelper.ArrangeShapesInContinuousOrder(list2, eArc3PDirection_);
                                LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list2, num16, ellipseTool.EllipseParam.CenterPoint, num);
                                if (ellipsePolyLineAtAngle != null)
                                {
                                    IDrawObject drawObject6 = ellipsePolyLineAtAngle;
                                    int num17 = list2.IndexOf(ellipsePolyLineAtAngle);
                                    if (num17 != -1)
                                    {
                                        num17 = (num17 == 0) ? (list2.Count - 1) : (num17 - 1);
                                        drawObject6 = list2[num17];
                                    }
                                    leadPoint_1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                    UnitPoint unitPoint_3 = drawObject6.ShapeParam.Points[0];
                                    UnitPoint unitPoint_4 = drawObject6.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(unitPoint_3, unitPoint_4);
                                    if (bool_0)
                                    {
                                        if (flag7)
                                        {
                                            if (double_6 != 0.0 && double_4 != 0.0)
                                            {
                                                double num18 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool0: false);
                                                double num19 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                                                double num20 = num19 - num18;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, num20, bool0: true);
                                                leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                        if (leadPoint_1.IsLeadOutAsArcSelected)
                                        {
                                            if (double_5 != 0.0 && double_7 != 0.0)
                                            {
                                                double num21 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool0: false);
                                                double num22 = LineHelper.LineAngle(unitPoint3, leadPoint_1.LiloPointOnShape);
                                                double num23 = num22 + num21;
                                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_5, num23, bool0: true);
                                                leadPoint_1.LeadOutArcCenterPoint = unitPoint3;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (flag9)
                                        {
                                            if (double_6 != 0.0 && double_4 != 0.0)
                                            {
                                                double num24 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool0: false);
                                                double num25 = LineHelper.LineAngle(unitPoint4, leadPoint_1.LiloPointOnShape);
                                                double num20 = num25 - num24;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_4, num20, bool0: true);
                                                leadPoint_1.LeadInArcCenterPoint = unitPoint4;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                        if (flag10)
                                        {
                                            if (double_5 != 0.0 && double_7 != 0.0)
                                            {
                                                double num26 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                                UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool0: false);
                                                double num27 = LineHelper.LineAngle(unitPoint5, leadPoint_1.LiloPointOnShape);
                                                double num23 = num27 + num26;
                                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint5, double_5, num23, bool0: true);
                                                leadPoint_1.LeadOutArcCenterPoint = unitPoint5;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (flag3)
                                    {
                                        int num28 = list2.IndexOf(ellipsePolyLineAtAngle);
                                        list.Add(ellipsePolyLineAtAngle);
                                        if (num28 != list2.Count - 1)
                                        {
                                            list.AddRange(list2.Skip(num28 + 1));
                                        }
                                        if (num28 > 0)
                                        {
                                            list.AddRange(list2.Take(num28));
                                        }
                                    }
                                    goto IL_27c8;
                                }
                                return false;
                            }
                        IL_27c8:
                            if (flag3)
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
                                            if (num12 != list_.Count - 1)
                                            {
                                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Skip(num12 + 1));
                                            }
                                            if (num12 > 0)
                                            {
                                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Take(num12));
                                            }
                                            closeShapeTool.CloseShapeParam.DrawingObjects.Add(list[1]);
                                        }
                                        else
                                        {
                                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Skip(num12));
                                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Take(num12));
                                        }
                                        break;
                                    case CommonEnums.EShape.Ellipse:
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                        break;
                                    case CommonEnums.EShape.Circle:
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                        break;
                                }
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                                if (flag16)
                                {
                                    List<IDrawObject>? list3 = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint_1.DrawObjects, leadPoint_1.CuttingDirection, bool2: true, bool3: false);
                                    if (list3 == null)
                                    {
                                        flag3 = false;
                                    }
                                    if (flag3 && list3 is not null)
                                    {
                                        leadPoint_1.DrawObjects.Clear();
                                        leadPoint_1.DrawObjects.AddRange(list3);
                                        flag3 = TryApplyLeadBevels(leadPoint_1);
                                    }
                                    if (!flag3)
                                    {
                                        return false;
                                    }
                                }
                                if (LeadHelper.HasLeadInPoint(leadPoint_1))
                                {
                                    LeadHelper.SetPiercingHoleForLead(leadPoint_1, num13, configuration.IsLaserMachine);
                                }
                                if (leadPoint_1.IsGeneratedBasedOnNewStrategy)
                                {
                                    leadPoint_1.IsGeneratedBasedOnNewStrategy = false;
                                }
                            }
                            if (bool_0 || updateLeadPointInput_0 == null ||
                                !(updateLeadPointInput_0.OldLeadPoint ?? throw new InvalidOperationException()).IsGeneratedBasedOnNewStrategy ||
                                flag3 || flag13)
                            {
                                if (flag3 && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint_1);
                                }
                                return flag3;
                            }
                            goto end_IL_1339;
                    }
                    continue;
                end_IL_1339:
                    break;
                }
                flag13 = true;
            }
            UpdateLeadPointInput updateInput = updateLeadPointInput_0 ?? throw new InvalidOperationException();
            LeadPoint? leadPoint4 = LeadPointFactory.RecreateInnerCloseShapeLead(updateInput);
            if (leadPoint4 == null)
            {
                return false;
            }
            LeadHelper.CopyLeadValues(ref leadPoint_1, leadPoint4);
            return true;
        }

        private static bool TryMoveOuterLeadPointForCuttingDirection(LeadPoint leadPoint_1, CloseShapeTool closeShapeTool_0, ref UnitPoint unitPoint_0, bool bool_0, double double_2, NewLeadPointManuallyInput? newLeadPointManuallyInput_0 = null, UpdateLeadPointInput? updateLeadPointInput_0 = null)
        {
            bool flag = true;
            Func<bool>? func = null;
            if (newLeadPointManuallyInput_0 != null)
            {
                flag = newLeadPointManuallyInput_0.IsAllowedToValidate;
                func = newLeadPointManuallyInput_0.WarnIntersectionAction;
            }
            else if (updateLeadPointInput_0 != null)
            {
                flag = updateLeadPointInput_0.IsAllowedToValidate;
                func = updateLeadPointInput_0.WarnIntersectionAction;
            }
            List<IDrawObject> drawObjects = leadPoint_1.DrawObjects;
            bool flag2 = leadPoint_1.DrawObjects.Any(drawObject8 => drawObject8.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            double double_3 = 0.01;
            bool flag3 = false;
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
            double num2 = leadPoint_1.LeadInAngle;
            double num3 = leadPoint_1.LeadOutAngle;
            double num4 = leadPoint_1.LeadInLength;
            double num5 = leadPoint_1.LeadOutLength;
            double double_4 = leadPoint_1.LeadInRadius;
            double double_5 = leadPoint_1.LeadOutRadius;
            double double_6 = leadPoint_1.LeadInLength;
            double double_7 = leadPoint_1.LeadOutLength;
            bool flag7 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag8 = leadPoint_1.IsLeadOutAsArcSelected;
            bool flag9 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag10 = leadPoint_1.IsLeadOutAsArcSelected;
            leadPoint_1.CuttingDirection = CommonEnums.ERotationDirection.CCW;
            if (!bool_0)
            {
                leadPoint_1.CuttingDirection = CommonEnums.ERotationDirection.CW;
            }
            if (leadPoint_1.IsModified)
            {
                if (leadPoint_1.LeadInObject != null)
                {
                    switch (leadPoint_1.RequireLeadInObject().ObjectType)
                    {
                        case CommonEnums.EShape.Line:
                            {
                                LineParameter lineParameter = leadPoint_1.RequireLeadInObject().ShapeParam as LineParameter
                                    ?? throw new InvalidOperationException();
                                num4 = lineParameter.Length;
                                IDrawObject? drawObject = null;
                                for (int num6 = 0; num6 < list_.Count; num6++)
                                {
                                    bool flag11 = false;
                                    IDrawObject drawObject2 = list_[num6];
                                    UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                                    for (int num7 = 0; num7 < polylinePoints.Length - 1; num7++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints[num7], polylinePoints[num7 + 1], leadPoint_1.LiloPointOnShape, double_2))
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
                                    LineParameter drawLineParameter = drawObject.ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    double angle = drawLineParameter.Angle;
                                    double num8 = angle - lineParameter.Angle;
                                    num2 = num8;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter arcParameter = leadPoint_1.RequireLeadInObject().ShapeParam as ArcParameter
                                    ?? throw new InvalidOperationException();
                                double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                                double_4 = arcParameter.Radius;
                                double_6 = arcLenght;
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
                if (leadPoint_1.LeadOutObject != null)
                {
                    switch (leadPoint_1.RequireLeadOutObject().ObjectType)
                    {
                        case CommonEnums.EShape.Line:
                            {
                                LineParameter lineParameter2 = leadPoint_1.RequireLeadOutObject().ShapeParam as LineParameter
                                    ?? throw new InvalidOperationException();
                                num5 = lineParameter2.Length;
                                IDrawObject? drawObject3 = null;
                                for (int num9 = 0; num9 < list_.Count; num9++)
                                {
                                    bool flag12 = false;
                                    IDrawObject drawObject4 = list_[num9];
                                    UnitPoint[] polylinePoints2 = drawObject4.GetPolylinePoints(isAllPoints: true);
                                    for (int num10 = 0; num10 < polylinePoints2.Length - 1; num10++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints2[num10], polylinePoints2[num10 + 1], leadPoint_1.LiloPointOnShape, double_2))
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
                                    LineParameter drawLineParameter = drawObject3.ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    double angle2 = drawLineParameter.Angle;
                                    double num11 = 0.0 - angle2 + lineParameter2.Angle;
                                    num3 = num11;
                                }
                                break;
                            }
                        case CommonEnums.EShape.Arc:
                            {
                                ArcParameter arcParameter2 = leadPoint_1.RequireLeadOutObject().ShapeParam as ArcParameter
                                    ?? throw new InvalidOperationException();
                                double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                                double_5 = arcParameter2.Radius;
                                double_7 = arcLenght2;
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
            int num12 = -1;
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(list_, unitPoint_0, double_2);
            if (tuple == null)
            {
                return false;
            }
            num12 = tuple.Item1;
            drawObject5 = tuple.Item2;
            if (drawObject5 == null)
            {
                return false;
            }
            Configuration configuration = Configuration.GetConfiguration();
            double num13 = LeadFormulas.Smethod1(configuration, !bool_0);
            CommonEnums.EShape eShape_ = ShapeHelper.DetectShapeType(list_);
            _ = ShapeHelper.GetShapeReferencePoint(eShape_, list_);
            bool flag13 = false;
            while (true)
            {
                if (!bool_0)
                {
                    bool flag14 = false;
                    if (flag2)
                    {
                        OuterCloseShapeLeadPoint.HitWidth = double_2;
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
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(unitPoint_0, loopDetails2, double_2);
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
                        if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_2, ref unitPoint_1) || flag14)
                        {
                            if (unitPoint_1 == UnitPoint.Empty && flag14)
                            {
                                unitPoint_1 = unitPoint_0;
                            }
                            LeadPoint? leadPoint = LeadPointFactory.CreateOuterCloseShapeLeadAt(newLeadPointManuallyInput_0, num12, unitPoint_1);
                            if (leadPoint != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint_1, leadPoint);
                                return true;
                            }
                        }
                    }
                }
                if (!bool_0)
                {
                    if (drawObject5.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                    if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                    {
                        flag9 = true;
                        flag10 = true;
                        leadPoint_1.IsLeadInAsArcSelected = true;
                        leadPoint_1.IsLeadOutAsArcSelected = true;
                        if (!flag13)
                        {
                            if (drawObject5.ObjectType == CommonEnums.EShape.Circle)
                            {
                                double_4 = 2.0 * num13;
                                double_6 = double_4 * 2.0 * 3.14 / 2.0;
                                double_5 = 2.0 * num13;
                                double_7 = double_5 * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                double_4 = 3.0 * num13;
                                double_6 = double_4 * 2.0 * 3.14 / 5.0;
                                double_5 = 3.0 * num13;
                                double_7 = 1.5 * num13;
                            }
                            leadPoint_1.LeadInRadius = double_4;
                            leadPoint_1.LeadOutRadius = double_5;
                            leadPoint_1.LeadInLength = double_6;
                            leadPoint_1.LeadOutLength = double_7;
                        }
                    }
                }
                if (bool_0 && !configuration.UseManualLeadInLeadOutSettings && ShapeHelper.GetCollectionType(list_, bool_0: true) == CommonEnums.DrawingObjectCollectionType.OnlyLines)
                {
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_2, ref unitPoint_2))
                    {
                        if (unitPoint_2 == UnitPoint.Empty)
                        {
                            unitPoint_2 = unitPoint_0;
                        }
                        if (newLeadPointManuallyInput_0 != null)
                        {
                            LeadPoint? leadPoint2 = LeadPointFactory.CreateInnerCloseShapeLeadAt(newLeadPointManuallyInput_0, num12, unitPoint_2);
                            if (leadPoint2 != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint_1, leadPoint2);
                                leadPoint_1.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                        if (updateLeadPointInput_0 != null)
                        {
                            LeadPoint? leadPoint3 = LeadPointFactory.RecreateInnerCloseShapeLeadAt(updateLeadPointInput_0, num12, unitPoint_2);
                            if (leadPoint3 != null)
                            {
                                LeadHelper.CopyLeadValues(ref leadPoint_1, leadPoint3);
                                leadPoint_1.RequireCamShape().InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                    }
                }
                if (bool_0 && !configuration.UseManualLeadInLeadOutSettings)
                {
                    flag7 = true;
                    flag8 = true;
                    leadPoint_1.IsLeadInAsArcSelected = true;
                    leadPoint_1.IsLeadOutAsArcSelected = true;
                    flag8 = false;
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    if (!leadPoint_1.IsModified && !flag13)
                    {
                        double_4 = 3.0 * num13;
                        double_6 = double_4 * 2.0 * 3.14 / 5.0;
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
                            double_7 = 0.0;
                            double_5 = 0.0;
                        }
                        else
                        {
                            flag8 = false;
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            double_7 = CommonConstants.MMScan;
                            double_5 = double_7;
                            num5 = double_7;
                        }
                        leadPoint_1.LeadInRadius = double_4;
                        leadPoint_1.LeadOutRadius = double_5;
                        leadPoint_1.LeadInLength = double_6;
                        leadPoint_1.LeadOutLength = double_7;
                        if (configuration.IsLaserMachine)
                        {
                            ResetValues(ref double_7, ref double_5);
                            ResetLeadOut(leadPoint_1);
                        }
                        if (drawObject5.ObjectType == CommonEnums.EShape.Circle)
                        {
                            if (!configuration.UseManualLeadInLeadOutSettings && !leadPoint_1.IsModified)
                            {
                                CircleParameter circleParameter = (CircleParameter)drawObject5.ShapeParam;
                                double radius = circleParameter.Radius;
                                double num14 = radius * 2.0;
                                if (configuration.IsLaserMachine)
                                {
                                    if (num14 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        double_4 = radius / 2.0;
                                        double_6 = Math.PI * 2.0 * double_4 / 2.0;
                                        leadPoint_1.LeadInRadius = double_4;
                                        leadPoint_1.LeadInLength = double_6;
                                    }
                                }
                                else if (num14.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    double_4 = num14 / 4.0;
                                    double_6 = 0.79 * num14;
                                    leadPoint_1.LeadInRadius = double_4;
                                    leadPoint_1.LeadInLength = double_6;
                                }
                            }
                        }
                        else if (drawObject5.ObjectType == CommonEnums.EShape.Curve && !configuration.UseManualLeadInLeadOutSettings && !leadPoint_1.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject5.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double num15 = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (num15 <= 3.0 * CommonConstants.MMScan)
                                {
                                    double_4 = radius2 / 2.0;
                                    double_6 = Math.PI * 2.0 * double_4 / 2.0;
                                    leadPoint_1.LeadInRadius = double_4;
                                    leadPoint_1.LeadInLength = double_6;
                                }
                            }
                            else if (num15.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                double_4 = num15 / 4.0;
                                double_6 = 0.79 * num15;
                                leadPoint_1.LeadInRadius = double_4;
                                leadPoint_1.LeadInLength = double_6;
                            }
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
                    flag16 = LeadPoint.HasSideAndBevelTransition(closeShapeTool_0);
                }
                if (flag16)
                {
                    flag15 = LeadPoint.IsSideAndBevelTransitionApplicable(drawObject5);
                }
                if (flag15)
                {
                    if (bool_0)
                    {
                        flag7 = false;
                        flag8 = false;
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        flag9 = false;
                        flag10 = false;
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        num2 = 90.0;
                        num3 = 45.0;
                    }
                }
                while (true)
                {
                    switch (drawObject5)
                    {
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                UnitPoint unitPoint_5 = drawObject5.ShapeParam.Points[0];
                                UnitPoint unitPoint_6 = drawObject5.ShapeParam.Points[1];
                                unitPoint = (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero) ? LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref unitPoint_5, ref unitPoint_6, ref unitPoint_0, bool0: false) : leadPoint_1.LiloPointOnShape;
                                if (unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_6.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_6.Y, double_3))
                                {
                                    if (num12 == list_.Count - 1)
                                    {
                                        num12 = 0;
                                        drawObject5 = list_[0];
                                    }
                                    else
                                    {
                                        num12++;
                                        drawObject5 = list_[num12];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_5.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_5.Y, double_3))
                                {
                                    int count = list_.Count;
                                    IDrawObject drawObject7 = list_[num12];
                                    IDrawObject idrawObject_ = list_[(count + num12 - 1) % count];
                                    LineParameter lineParameter3 = (LineParameter)drawObject7.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject7);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                                    if (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero)
                                    {
                                        leadPoint_1.LiloPointOnShape = lineParameter3.StartPoint;
                                    }
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num38 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint14 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_4, bool0: false);
                                            double num39 = LineHelper.LineAngle(unitPoint14, leadPoint_1.LiloPointOnShape);
                                            double num20 = (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? (num39 + num38) : (num39 - num38);
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint14, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint14;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num40 = shapeAngle + 180.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num40, bool0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num40 += 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num40, bool0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num41 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint15 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), double_5, bool0: false);
                                            double num42 = LineHelper.LineAngle(unitPoint15, leadPoint_1.LiloPointOnShape);
                                            double num23 = num42 + num41;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                num23 = num42 - num41;
                                            }
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint15, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint15;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num43 = shapeAngle2 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num43, bool0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num43 += 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num43, bool0: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(unitPoint_5, unitPoint_6);
                                    if (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero)
                                    {
                                        leadPoint_1.LiloPointOnShape = unitPoint;
                                    }
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num44 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint16 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool0: false);
                                            double num45 = LineHelper.LineAngle(unitPoint16, leadPoint_1.LiloPointOnShape);
                                            double num20;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                num20 = num45 - num44;
                                            }
                                            else
                                            {
                                                num45 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, unitPoint16);
                                                num20 = num45 + num44;
                                            }
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint16, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint16;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num20 = num + 180.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                        CloseShapeTool closeShapeTool4 = closeShapeTool_0;
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool? closeShapeTool5 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_1.DrawObjects]);
                                            if (closeShapeTool5 is not null)
                                            {
                                                closeShapeTool5.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool4 = closeShapeTool5;
                                            }
                                        }
                                        if (!closeShapeTool4.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num20 += 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num46 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint17 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool0: false);
                                            double num47 = LineHelper.LineAngle(unitPoint17, leadPoint_1.LiloPointOnShape);
                                            double num23;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                num23 = num47 + num46;
                                            }
                                            else
                                            {
                                                num47 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, unitPoint17);
                                                num23 = num47 - num46;
                                            }
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint17, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint17;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                        CloseShapeTool closeShapeTool6 = closeShapeTool_0;
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool? closeShapeTool7 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_1.DrawObjects]);
                                            if (closeShapeTool7 is not null)
                                            {
                                                closeShapeTool7.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool6 = closeShapeTool7;
                                            }
                                        }
                                        if (!closeShapeTool6.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num23 += 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (flag3)
                                    {
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, unitPoint_6)
                                        {
                                            IsGenerated = drawObject5.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject5.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject5.ShapeParam.Bevel),
                                            IsLastCut = drawObject5.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint_5, unitPoint)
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
                                goto IL_28ee;
                            }
                        case { ObjectType: CommonEnums.EShape.Curve }:
                            {
                                bool flag17 = false;
                                CurveTool curveTool = (CurveTool)drawObject5;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, unitPoint_0, 0.0001);
                                bool flag18;
                                if (!(flag18 = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, double_2)))
                                {
                                    flag18 = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, double_3);
                                }
                                if (flag18)
                                {
                                    if (num12 == list_.Count - 1)
                                    {
                                        num12 = 0;
                                        drawObject5 = list_[0];
                                    }
                                    else
                                    {
                                        num12++;
                                        drawObject5 = list_[num12];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, double_3))
                                {
                                    unitPoint = curveParam.StartPoint;
                                    num = curveParam.StartAngle;
                                    flag17 = true;
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(curveParam.CenterPoint, unitPoint);
                                }
                                leadPoint_1.LiloPointOnShape = unitPoint;
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref double_4, ref double_6);
                                            leadPoint_1.LeadInRadius = double_4;
                                            leadPoint_1.LeadInLength = double_6;
                                        }
                                        bool flag19 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num29 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint6 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag19 ? (num + 180.0) : num), double_4, bool0: false);
                                            double num20 = flag19 ? (num - num29) : (num + 180.0 - num29);
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint6, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint6;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool? closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_1.DrawObjects]);
                                            if (closeShapeTool2 is not null)
                                            {
                                                closeShapeTool2.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                        }
                                        double num20 = num - 90.0 - num2;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            num20 += 180.0;
                                        }
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (flag8)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            CloseShapeTool closeShapeTool_1 = closeShapeTool;
                                            if (flag16 && flag15)
                                            {
                                                CloseShapeTool? closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint_1.DrawObjects]);
                                                if (closeShapeTool3 is not null)
                                                {
                                                    closeShapeTool3.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                    closeShapeTool_1 = closeShapeTool3;
                                                }
                                            }
                                            bool flag20 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_1, curveTool);
                                            double num30 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint7 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag20 ? (num + 180.0) : num), double_5, bool0: false);
                                            double num23 = flag20 ? (num + num30) : (num + 180.0 + num30);
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint7, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint7;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + 90.0 + num3;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            num23 += 180.0;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        bool flag21 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num31 = double_6 * 360.0 / (Math.PI * 2.0 * double_4);
                                            UnitPoint unitPoint8 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag21 ? num : (num + 180.0)), double_4, bool0: false);
                                            double num20 = flag21 ? (num + 180.0 - num31) : (num - num31);
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint8, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint8;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 * 360.0 / (Math.PI * 2.0 * double_4);
                                        }
                                        double num20 = num + 90.0 - num2;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            num20 += 180.0;
                                        }
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            bool flag22 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                            double num32 = double_7 * 360.0 / (Math.PI * 2.0 * double_5);
                                            UnitPoint unitPoint9 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag22 ? num : (num + 180.0)), double_5, bool0: false);
                                            double num23 = flag22 ? (num + 180.0 + num32) : (num + num32);
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint9, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint9;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 * 360.0 / (Math.PI * 2.0 * double_5);
                                        }
                                        double num23 = num - 90.0 + num3;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            num23 += 180.0;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3 && !flag17)
                                {
                                    CurveParameter curveParameter2 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, leadPoint_1.LiloPointOnShape, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter curveParameter3 = curveParameter2;
                                    CurveParameter curveParameter4 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, leadPoint_1.LiloPointOnShape, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter curveParameter5 = curveParameter4;
                                    if (Math.Abs(curveParameter3.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle) || Math.Abs(curveParameter5.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle))
                                    {
                                        if (num12 == list_.Count - 1)
                                        {
                                            num12 = 0;
                                            drawObject5 = list_[0];
                                        }
                                        else
                                        {
                                            num12++;
                                            drawObject5 = list_[num12];
                                        }
                                        break;
                                    }
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter3));
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter5));
                                    flag4 = true;
                                }
                                goto IL_28ee;
                            }
                        case { ObjectType: CommonEnums.EShape.Circle }:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject5.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, unitPoint_0, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, bool0: true);
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref double_4, ref double_6);
                                            leadPoint_1.LeadInRadius = double_4;
                                            leadPoint_1.LeadInLength = double_6;
                                        }
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num33 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint10 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_4, bool0: false);
                                            double num20 = num - num33;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint10, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint10;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                        }
                                        double num20 = num - 90.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (leadPoint_1.IsLeadOutAsArcSelected)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            double num34 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint11 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_5, bool0: false);
                                            double num23 = num + num34;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint11, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint11;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + 90.0 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num35 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint12 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_4, bool0: false);
                                            double num20 = num - num35 + 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint12, double_4, num20, bool0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint12;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num20 = num + 90.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            double num36 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint13 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_5, bool0: false);
                                            double num23 = num + num36 + 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint13, double_5, num23, bool0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint13;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num23 = num - 90.0 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool0: true);
                                    }
                                }
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3)
                                {
                                    double num37 = num + 180.0;
                                    CommonEnums.EArc3PDirection direction2 = bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                    CurveParameter curveParameter6 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num, num37)
                                    {
                                        Direction = direction2,
                                        IsGenerated = circleParameter2.IsGenerated,
                                        IsConvertedToNormal = circleParameter2.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel),
                                        IsLastCut = circleParameter2.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam = curveParameter6;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                    CurveParameter curveParameter7 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num37, num)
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
                                goto IL_28ee;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints3 = drawObject5.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int num48 = 0; num48 < polylinePoints3.Length - 1; num48++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints3[num48], polylinePoints3[num48 + 1], unitPoint_0, double_2))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints3[num48], polylinePoints3[num48 + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints3[num48], polylinePoints3[num48 + 1], unitPoint_0, bool0: false);
                                        count2 = num48;
                                        break;
                                    }
                                }
                                double num20;
                                double num23;
                                if (bool_0)
                                {
                                    num20 = 180.0 + num - num2;
                                    num23 = num + num3;
                                }
                                else
                                {
                                    num20 = 180.0 + num - num2;
                                    num23 = num + num3;
                                }
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_6, num20, bool0: true);
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_7, num23, bool0: true);
                                if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3)
                                {
                                    flag3 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                }
                                if (!flag3 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3)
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
                                goto IL_28ee;
                            }
                        case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                            {
                                EllipseTool? ellipseTool = ellipse;
                                CommonEnums.EArc3PDirection eArc3PDirection_ = bool_0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint_0);
                                double num16 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                                num16 += CommonConstants.MMScan;
                                List<IDrawObject> list2 = [];
                                list2 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                                list2 = ShapeHelper.ArrangeShapesInContinuousOrder(list2, eArc3PDirection_);
                                LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list2, num16, ellipseTool.EllipseParam.CenterPoint, num);
                                if (ellipsePolyLineAtAngle != null)
                                {
                                    IDrawObject drawObject6 = ellipsePolyLineAtAngle;
                                    int num17 = list2.IndexOf(ellipsePolyLineAtAngle);
                                    if (num17 != -1)
                                    {
                                        num17 = (num17 == 0) ? (list2.Count - 1) : (num17 - 1);
                                        drawObject6 = list2[num17];
                                    }
                                    leadPoint_1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                    UnitPoint unitPoint_3 = drawObject6.ShapeParam.Points[0];
                                    UnitPoint unitPoint_4 = drawObject6.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(unitPoint_3, unitPoint_4);
                                    if (bool_0)
                                    {
                                        if (flag7)
                                        {
                                            if (double_6 != 0.0 && double_4 != 0.0)
                                            {
                                                double num18 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool0: false);
                                                double num19 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                                                double num20 = num19 - num18;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, num20, bool0: true);
                                                leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                        if (leadPoint_1.IsLeadOutAsArcSelected)
                                        {
                                            if (double_5 != 0.0 && double_7 != 0.0)
                                            {
                                                double num21 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool0: false);
                                                double num22 = LineHelper.LineAngle(unitPoint3, leadPoint_1.LiloPointOnShape);
                                                double num23 = num22 + num21;
                                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_5, num23, bool0: true);
                                                leadPoint_1.LeadOutArcCenterPoint = unitPoint3;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (flag9)
                                        {
                                            if (double_6 != 0.0 && double_4 != 0.0)
                                            {
                                                double num24 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool0: false);
                                                double num25 = LineHelper.LineAngle(unitPoint4, leadPoint_1.LiloPointOnShape);
                                                double num20 = num25 - num24;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_4, num20, bool0: true);
                                                leadPoint_1.LeadInArcCenterPoint = unitPoint4;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                        if (flag10)
                                        {
                                            if (double_5 != 0.0 && double_7 != 0.0)
                                            {
                                                double num26 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                                UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool0: false);
                                                double num27 = LineHelper.LineAngle(unitPoint5, leadPoint_1.LiloPointOnShape);
                                                double num23 = num27 + num26;
                                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint5, double_5, num23, bool0: true);
                                                leadPoint_1.LeadOutArcCenterPoint = unitPoint5;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    if (!configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (flag3)
                                    {
                                        int num28 = list2.IndexOf(ellipsePolyLineAtAngle);
                                        list.Add(ellipsePolyLineAtAngle);
                                        if (num28 != list2.Count - 1)
                                        {
                                            list.AddRange(list2.Skip(num28 + 1));
                                        }
                                        if (num28 > 0)
                                        {
                                            list.AddRange(list2.Take(num28));
                                        }
                                    }
                                    goto IL_28ee;
                                }
                                return false;
                            }
                        IL_28ee:
                            if (flag3)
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
                                            if (num12 != list_.Count - 1)
                                            {
                                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Skip(num12 + 1));
                                            }
                                            if (num12 > 0)
                                            {
                                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Take(num12));
                                            }
                                            closeShapeTool.CloseShapeParam.DrawingObjects.Add(list[1]);
                                        }
                                        else
                                        {
                                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Skip(num12));
                                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Take(num12));
                                        }
                                        break;
                                    case CommonEnums.EShape.Ellipse:
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                        break;
                                    case CommonEnums.EShape.Circle:
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                        break;
                                }
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                                if (flag16)
                                {
                                    List<IDrawObject>? list3 = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint_1.DrawObjects, leadPoint_1.CuttingDirection, bool2: true, bool3: false);
                                    if (list3 == null)
                                    {
                                        flag3 = false;
                                    }
                                    if (flag3 && list3 is not null)
                                    {
                                        leadPoint_1.DrawObjects.Clear();
                                        leadPoint_1.DrawObjects.AddRange(list3);
                                        flag3 = TryApplyLeadBevels(leadPoint_1);
                                    }
                                    if (!flag3)
                                    {
                                        return false;
                                    }
                                }
                                if (LeadHelper.HasLeadInPoint(leadPoint_1))
                                {
                                    LeadHelper.SetPiercingHoleForLead(leadPoint_1, num13, configuration.IsLaserMachine);
                                }
                                if (leadPoint_1.IsGeneratedBasedOnNewStrategy)
                                {
                                    leadPoint_1.IsGeneratedBasedOnNewStrategy = false;
                                }
                            }
                            if (bool_0 || updateLeadPointInput_0 == null ||
                                !(updateLeadPointInput_0.OldLeadPoint ?? throw new InvalidOperationException()).IsGeneratedBasedOnNewStrategy ||
                                flag3 || flag13)
                            {
                                if (flag3 && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint_1);
                                }
                                return flag3;
                            }
                            goto end_IL_1377;
                    }
                    continue;
                end_IL_1377:
                    break;
                }
                flag13 = true;
            }
            UpdateLeadPointInput updateInput = updateLeadPointInput_0 ?? throw new InvalidOperationException();
            LeadPoint? leadPoint4 = LeadPointFactory.RecreateInnerCloseShapeLead(updateInput);
            if (leadPoint4 == null)
            {
                return false;
            }
            LeadHelper.CopyLeadValues(ref leadPoint_1, leadPoint4);
            return true;
        }

        internal static void RestoreLoops(List<LoopDetails> list_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<IDrawObject> list_1)
        {
            LeadHelper.RemoveLoops(list_0, closeShapeTool_0.CloseShapeParam.DrawingObjects);
            LeadHelper.RemoveLoops(list_0, closeShapeTool_1.CloseShapeParam.DrawingObjects);
            LeadHelper.RemoveLoops(list_0, list_1);
            LeadHelper.AddLoops(list_0, null, closeShapeTool_0.CloseShapeParam.DrawingObjects);
            LeadHelper.AddLoops(list_0, null, closeShapeTool_1.CloseShapeParam.DrawingObjects);
            LeadHelper.AddLoops(list_0, null, list_1);
            closeShapeTool_1.InvalidateContourRegion();
        }

        public static bool GetOuterCloseShapeLeadPointForCuttingDirection(LeadPoint leadPoint1, UpdateLeadPointInput updateLeadPointInput0, ref bool bool0, bool bool1, double double2, bool bool3 = false)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            if (leadPoint1.OriginalDrawObject is not CloseShapeTool closeShapeTool
                || closeShapeTool.CloseShapeParam.DrawingObjects.Count == 0 || leadPoint1.DrawObjects.Count == 0)
            {
                return false;
            }
            CloseShapeTool? closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool2 is null)
            {
                return false;
            }
            bool flag = closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            bool flag2 = closeShapeTool2.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
            string id = closeShapeTool2.Id;
            bool bool_4 = updateLeadPointInput0.IsAllowedToValidate;
            List<IDrawObject> collection = ShapeHelper.ConvertShapesToLinesAndCurves(leadPoint1.DrawObjects);
            List<IDrawObject> list_ = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.CloneWithSameId();
            if (list_.Count == 0)
            {
                return false;
            }
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            CloseShapeTool closeShapeTool3 = (CloseShapeTool)closeShapeTool2.Clone();
            IDrawObject idrawObject_ = list_.First();
            IDrawObject idrawObject_2 = list_.Last();
            bool isBisectPoint = IsBisectPoint(idrawObject_, idrawObject_2, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape);
            List<IDrawObject> cuttingObjects = leadPoint1.CuttingDrawingObjects ??= [];
            bool flag3;
            if (isBisectPoint)
            {
                list_ = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
                collection = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
                collection = ShapeHelper.ConvertShapesToLinesAndCurves(collection);
                ShapeHelper.ReverseShapes(ref list_);
                closeShapeTool3.Id = id;
                closeShapeTool3.CloseShapeParam.DrawingObjects.Clear();
                cuttingObjects.Clear();
                closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                if (flag)
                {
                    closeShapeTool3.CloseShapeParam.DrawingObjects.AddRange(list_);
                    cuttingObjects.AddRange(list_);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_);
                }
                else
                {
                    closeShapeTool3.CloseShapeParam.DrawingObjects.AddRange(collection);
                    cuttingObjects.AddRange(collection);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(collection);
                }
                Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(collection, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, double2);
                if (tuple == null)
                {
                    return false;
                }
                int item = tuple.Item1;
                flag3 = (!flag) ? TryUpdateOuterLeads(updateLeadPointInput0, closeShapeTool3.CloseShapeParam.DrawingObjects, item, collection, closeShapeTool2, closeShapeTool3, ref leadPoint1, ref bool_4, ref bool0, bool1, isBisectPoint, CuttingOrderHelper.GetDefaultLeadLocation()) : TryMoveOuterLeadPointForCuttingDirection(leadPoint1, closeShapeTool3, ref updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, bool_0: false, double2);
            }
            else
            {
                if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                {
                    ShapeHelper.ReverseShapes(ref list_);
                }
                closeShapeTool3.Id = id;
                closeShapeTool3.CloseShapeParam.DrawingObjects.Clear();
                cuttingObjects.Clear();
                closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                if (flag2)
                {
                    closeShapeTool3.CloseShapeParam.DrawingObjects.AddRange(collection);
                    cuttingObjects.AddRange(collection);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(collection);
                }
                else
                {
                    closeShapeTool3.CloseShapeParam.DrawingObjects.AddRange(list_);
                    cuttingObjects.AddRange(list_);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_);
                }
                if (flag)
                {
                    return TryMoveOuterLeadPointForCuttingDirection(leadPoint1, closeShapeTool3, ref updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, bool_0: false, double2);
                }
                flag3 = TryUpdateOuterLeads(updateLeadPointInput0, closeShapeTool3.CloseShapeParam.DrawingObjects, 0, list_, closeShapeTool2, closeShapeTool3, ref leadPoint1, ref bool_4, ref bool0, bool1, isBisectPoint, CuttingOrderHelper.GetDefaultLeadLocation());
            }
            if (!flag3)
            {
                CloseShapeTool targetCloseShape = updateLeadPointInput0.TargetShape as CloseShapeTool
                    ?? throw new InvalidOperationException();
                flag3 = MoveLeadInLeadOutPointsWithOriginalShapesV2(leadPoint1, targetCloseShape, closeShapeTool3, ref leadPoint1.LiloPointOnShape, bool0: false, double2, null, updateLeadPointInput0);
            }
            if (bool3 && flag3)
            {
                _ = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(leadPoint1.DrawObjects, leadPoint1.LeadCuttingDirection.ManualCuttingDirection, bool2: true, bool3: false) ?? throw new LeadPointFailedException();
            }
            MOldLeadPoint = null;
            return flag3;
        }

        public static bool MoveLeadInLeadOutPointsWithOriginalShapesV2(LeadPoint leadPoint1, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, ref UnitPoint unitPoint0, bool bool0, double double2, NewLeadPointManuallyInput? newLeadPointManuallyInput0 = null, UpdateLeadPointInput? updateLeadPointInput0 = null)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            bool flag = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            bool flag2 = true;
            Func<bool>? func = null;
            LeadPointInput? leadPointInput = (LeadPointInput?)updateLeadPointInput0 ?? newLeadPointManuallyInput0;
            if (newLeadPointManuallyInput0 != null)
            {
                flag2 = newLeadPointManuallyInput0.IsAllowedToValidate;
                func = newLeadPointManuallyInput0.WarnIntersectionAction;
            }
            else if (updateLeadPointInput0 != null)
            {
                flag2 = updateLeadPointInput0.IsAllowedToValidate;
                func = updateLeadPointInput0.WarnIntersectionAction;
            }
            ArgumentNullException.ThrowIfNull(leadPoint1);
            List<IDrawObject> list;
            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
            {
                ArgumentNullException.ThrowIfNull(closeShapeTool1);
                list = closeShapeTool1.CloseShapeParam.DrawingObjects.CloneWithSameId();
            }
            else
            {
                list = leadPoint1.DrawObjects;
            }
            bool flag3 = leadPoint1.DrawObjects.Any(drawObject4 => drawObject4.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            double double_3 = 0.01;
            bool flag4 = false;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> list2 = [];
            bool flag5 = false;
            bool flag6 = false;
            if (bool0 && updateLeadPointInput0 != null && updateLeadPointInput0.OldLeadPoint != null)
            {
                flag6 = LastCutEdgeHelper.IsLastCutApplied(updateLeadPointInput0.RequireOldLeadPoint().DrawObjects);
            }
            List<IDrawObject> list3 = list;
            double double_4 = leadPoint1.LeadInAngle;
            double double_5 = leadPoint1.LeadOutAngle;
            double double_6 = leadPoint1.LeadInLength;
            double double_7 = leadPoint1.LeadOutLength;
            double double_8 = leadPoint1.LeadInRadius;
            double double_9 = leadPoint1.LeadOutRadius;
            double double_10 = leadPoint1.LeadInLength;
            double double_11 = leadPoint1.LeadOutLength;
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
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint1, list3, ref double_8, ref double_10, ref double_6, ref double_4, ref double_9, ref double_11, ref double_7, ref double_5);
            }
            IDrawObject? drawObject = null;
            int num2 = -1;
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(list3, unitPoint0, double2);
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
            double num3 = LeadFormulas.Smethod1(configuration, !bool0);
            CommonEnums.EShape eShape_ = ShapeHelper.DetectShapeType(list3);
            _ = ShapeHelper.GetShapeReferencePoint(eShape_, list3);
            bool flag11 = false;
            LeadPoint? oldLeadPoint = null;
            while (true)
            {
                if (!bool0)
                {
                    bool flag12 = false;
                    if (flag3)
                    {
                        OuterCloseShapeLeadPoint.HitWidth = double2;
                        OuterCloseShapeLeadPoint.IsClickedOnLoop = false;
                        LoopDetails? loopDetails = null;
                        List<LoopDetails> loopDetails2 = LeadHelper.GetLoopDetails(closeShapeTool1);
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
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(unitPoint0, loopDetails2, double2);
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
                        double_4 = leadPoint1.LeadInAngle;
                        double_5 = leadPoint1.LeadOutAngle;
                        double_6 = leadPoint1.LeadInLength;
                        double_7 = leadPoint1.LeadOutLength;
                        double_8 = leadPoint1.LeadInRadius;
                        double_9 = leadPoint1.LeadOutRadius;
                        double_10 = leadPoint1.LeadInLength;
                        double_11 = leadPoint1.LeadOutLength;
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
                                double_8 = 2.0 * num3;
                                double_10 = double_8 * 2.0 * 3.14 / 2.0;
                                double_9 = 2.0 * num3;
                                double_11 = double_9 * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                double_8 = 3.0 * num3;
                                double_10 = double_8 * 2.0 * 3.14 / 5.0;
                                double_9 = 3.0 * num3;
                                double_11 = 1.5 * num3;
                            }
                            leadPoint1.LeadInRadius = double_8;
                            leadPoint1.LeadOutRadius = double_9;
                            leadPoint1.LeadInLength = double_10;
                            leadPoint1.LeadOutLength = double_11;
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
                        double_8 = 3.0 * num3;
                        double_10 = double_8 * 2.0 * 3.14 / 5.0;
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
                            double_11 = 0.0;
                            double_9 = 0.0;
                        }
                        else
                        {
                            flag8 = false;
                            leadPoint1.IsLeadOutAsArcSelected = false;
                            double_11 = CommonConstants.MMScan;
                            double_9 = double_11;
                            double_7 = double_11;
                        }
                        leadPoint1.LeadInRadius = double_8;
                        leadPoint1.LeadOutRadius = double_9;
                        leadPoint1.LeadInLength = double_10;
                        leadPoint1.LeadOutLength = double_11;
                        if (activeConfiguration.IsLaserMachine)
                        {
                            ResetValues(ref double_11, ref double_9);
                            ResetLeadOut(leadPoint1);
                        }
                        Configuration configuration2 = Configuration.GetConfiguration();
                        if (IsValidConfigurationForInnnerLeadOutZero(configuration2.MachineId, configuration2.MaterialId, configuration2.MaterialTypeId, configuration2.MaterialThicknessId))
                        {
                            double_11 = 0.0;
                            double_9 = leadPoint1.LeadOutRadius = 0.0;
                            leadPoint1.LeadOutLength = double_11;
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
                                        double_8 = radius / 2.0;
                                        double_10 = Math.PI * 2.0 * double_8 / 2.0;
                                        leadPoint1.LeadInRadius = double_8;
                                        leadPoint1.LeadInLength = double_10;
                                    }
                                }
                                else if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    double_8 = num4 / 4.0;
                                    double_10 = 0.79 * num4;
                                    leadPoint1.LeadInRadius = double_8;
                                    leadPoint1.LeadInLength = double_10;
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
                                    double_8 = radius2 / 2.0;
                                    double_10 = Math.PI * 2.0 * double_8 / 2.0;
                                    leadPoint1.LeadInRadius = double_8;
                                    leadPoint1.LeadInLength = double_10;
                                }
                            }
                            else if (num5.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                double_8 = num5 / 4.0;
                                double_10 = 0.79 * num5;
                                leadPoint1.LeadInRadius = double_8;
                                leadPoint1.LeadInLength = double_10;
                            }
                        }
                    }
                }
                if (flag6)
                {
                    break;
                }
                bool flag13 = false;
                bool flag14 = false;
                if (!bool0)
                {
                    flag14 = LeadPoint.HasSideAndBevelTransition(closeShapeTool0);
                }
                if (flag14)
                {
                    flag13 = LeadPoint.IsSideAndBevelTransitionApplicable(drawObject);
                }
                if (flag13)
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
                        double_4 = 90.0;
                        double_5 = 45.0;
                    }
                }
                while (true)
                {
                    switch (drawObject)
                    {
                        case { ObjectType: CommonEnums.EShape.Line }:
                            {
                                UnitPoint unitPoint_3 = drawObject.ShapeParam.Points[0];
                                UnitPoint unitPoint_4 = drawObject.ShapeParam.Points[1];
                                unitPoint = LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref unitPoint_3, ref unitPoint_4, ref unitPoint0, bool0: false);
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_4.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_4.Y, double_3))
                                {
                                    if (num2 == list3.Count - 1)
                                    {
                                        num2 = 0;
                                        drawObject = list3[0];
                                    }
                                    else
                                    {
                                        num2++;
                                        drawObject = list3[num2];
                                    }
                                    break;
                                }
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_3.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_3.Y, double_3))
                                {
                                    int count = list3.Count;
                                    IDrawObject drawObject3 = list3[num2];
                                    IDrawObject idrawObject_ = list3[(count + num2 - 1) % count];
                                    LineParameter lineParameter = (LineParameter)drawObject3.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject3);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                                    leadPoint1.LiloPointOnShape = lineParameter.StartPoint;
                                    while (true)
                                    {
                                        if ((!flag9 || bool0) && (!flag7 || !bool0))
                                        {
                                            double num19 = shapeAngle + 180.0 - double_4;
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_6, num19, bool0: true);
                                            if (!closeShapeTool0.IsLeadPointValid(leadPoint1.LeadInPoint, leadPoint1.IsOuterLead))
                                            {
                                                num19 += 180.0;
                                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_6, num19, bool0: true);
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
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num20 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                            UnitPoint unitPoint6 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_8, bool0: false);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                unitPoint6 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), double_8, bool0: false);
                                            }
                                            double num21 = LineHelper.LineAngle(unitPoint6, leadPoint1.LiloPointOnShape);
                                            double num10 = num21 - num20;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                num10 = num21 + num20;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint6, double_8, num10, bool0: true);
                                            leadPoint1.LeadInArcCenterPoint = unitPoint6;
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
                                        if (flag10 && !bool0 && (double_9 == 0.0 || double_11 == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool0 && (double_9 == 0.0 || double_11 == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num22 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                            UnitPoint unitPoint7 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), double_9, bool0: false);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                unitPoint7 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 - 90.0), double_9, bool0: false);
                                            }
                                            double num23 = LineHelper.LineAngle(unitPoint7, leadPoint1.LiloPointOnShape);
                                            double num13 = num23 + num22;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                num13 = num23 - num22;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint7, double_9, num13, bool0: true);
                                            leadPoint1.LeadOutArcCenterPoint = unitPoint7;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            double_5 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                        }
                                        double num24 = shapeAngle2 + double_5;
                                        if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                        {
                                            num24 = shapeAngle2 - double_5;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_7, num24, bool0: true);
                                        if (!closeShapeTool0.IsLeadPointValid(leadPoint1.LeadOutPoint, leadPoint1.IsOuterLead))
                                        {
                                            num24 += 180.0;
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_7, num24, bool0: true);
                                        }
                                    }
                                    if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint1);
                                    }
                                    flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0);
                                    if (!flag4 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag4 = true;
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
                                    num = LineHelper.LineAngle(unitPoint_3, unitPoint_4);
                                    leadPoint1.LiloPointOnShape = unitPoint;
                                    if ((flag9 && !bool0) || (flag7 && bool0))
                                    {
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num25 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                            UnitPoint unitPoint8 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_8, bool0: false);
                                            double num26 = LineHelper.LineAngle(unitPoint8, leadPoint1.LiloPointOnShape);
                                            double num10 = num26 - num25;
                                            if ((!bool0 && leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW) || (bool0 && leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW))
                                            {
                                                num10 = num26 + num25;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint8, double_8, num10, bool0: true);
                                            leadPoint1.LeadInArcCenterPoint = unitPoint8;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num10 = num + 180.0 - double_4;
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_6, num10, bool0: true);
                                        CloseShapeTool closeShapeTool = closeShapeTool0;
                                        if (flag14 && flag13)
                                        {
                                            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint1.DrawObjects])
                                                ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
                                            {
                                                closeShapeTool2.IsOuterShape = closeShapeTool0.IsOuterShape;
                                                closeShapeTool = closeShapeTool2;
                                            }
                                        }
                                        if (!closeShapeTool.IsLeadPointValid(leadPoint1.LeadInPoint, leadPoint1.IsOuterLead))
                                        {
                                            num10 += 180.0;
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_6, num10, bool0: true);
                                        }
                                    }
                                    if ((flag10 && !bool0) || (flag8 && bool0))
                                    {
                                        if (flag10 && !bool0 && (double_9 == 0.0 || double_11 == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool0 && (double_9 == 0.0 || double_11 == 0.0))
                                        {
                                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num27 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                            UnitPoint unitPoint9 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_9, bool0: false);
                                            double num28 = LineHelper.LineAngle(unitPoint9, leadPoint1.LiloPointOnShape);
                                            double num13 = num28 + num27;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                num13 = num28 - num27;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint9, double_9, num13, bool0: true);
                                            leadPoint1.LeadOutArcCenterPoint = unitPoint9;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            double_5 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                        }
                                        double num13 = num + double_5;
                                        if (!leadPoint1.IsModified && leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                        {
                                            num13 = num - double_5;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_7, num13, bool0: true);
                                        CloseShapeTool closeShapeTool3 = closeShapeTool0;
                                        if (flag14 && flag13)
                                        {
                                            CloseShapeTool closeShapeTool4 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint1.DrawObjects])
                                                ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
                                            {
                                                closeShapeTool4.IsOuterShape = closeShapeTool0.IsOuterShape;
                                                closeShapeTool3 = closeShapeTool4;
                                            }
                                        }
                                        if (!closeShapeTool3.IsLeadPointValid(leadPoint1.LeadOutPoint, leadPoint1.IsOuterLead))
                                        {
                                            num13 += 180.0;
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_7, num13, bool0: true);
                                        }
                                    }
                                    if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                    {
                                        ResetLeadOut(leadPoint1);
                                    }
                                    flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0);
                                    if (!flag4 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag4 = true;
                                        }
                                        else
                                        {
                                            ArgumentNullException.ThrowIfNull(leadPointInput);
                                            leadPoint1.LeadCuttingDirection.ManualCuttingDirection = leadPointInput.ManualCuttingDirection;
                                            leadPointInput.Validity.IsAllowedToContinue = false;
                                            leadPointInput.IsAllowedToValidate = false;
                                        }
                                    }
                                    if (flag4)
                                    {
                                        list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, unitPoint_4)
                                        {
                                            IsGenerated = drawObject.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel),
                                            IsLastCut = drawObject.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint_3, unitPoint)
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
                                goto IL_293e;
                            }
                        case { ObjectType: CommonEnums.EShape.Curve }:
                            {
                                bool flag15 = false;
                                CurveTool curveTool = (CurveTool)drawObject;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, unitPoint0, 0.0001);
                                bool flag16;
                                if (!(flag16 = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, double2)))
                                {
                                    flag16 = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, double_3);
                                }
                                if (flag16)
                                {
                                    if (num2 == list3.Count - 1)
                                    {
                                        num2 = 0;
                                        drawObject = list3[0];
                                    }
                                    else
                                    {
                                        num2++;
                                        drawObject = list3[num2];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, double_3))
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
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject, ref double_8, ref double_10);
                                            leadPoint1.LeadInRadius = double_8;
                                            leadPoint1.LeadInLength = double_10;
                                        }
                                        bool flag17 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool1, curveTool);
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num34 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                            UnitPoint unitPoint14 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag17 ? (num + 180.0) : num), double_8, bool0: false);
                                            double num10 = flag17 ? (num - num34) : (num + 180.0 - num34);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                            {
                                                num10 = flag17 ? (num + num34) : (num + 180.0 + num34);
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint14, double_8, num10, bool0: true);
                                            leadPoint1.LeadInArcCenterPoint = unitPoint14;
                                        }
                                        else
                                        {
                                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                                        }
                                        if (flag14 && flag13)
                                        {
                                            CloseShapeTool closeShapeTool5 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint1.DrawObjects])
                                                ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
                                            {
                                                closeShapeTool5.IsOuterShape = closeShapeTool0.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            double_4 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                        }
                                        double num10 = num - 90.0 - double_4;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            num10 += 180.0;
                                        }
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_6, num10, bool0: true);
                                    }
                                    if (flag8)
                                    {
                                        if (double_9 != 0.0 && double_11 != 0.0)
                                        {
                                            CloseShapeTool closeShapeTool_2 = closeShapeTool1;
                                            if (flag14 && flag13)
                                            {
                                                CloseShapeTool closeShapeTool6 = CloseShapeTool.CreateCloseShapeFromShapes([.. leadPoint1.DrawObjects])
                                                    ?? throw new InvalidOperationException("Lead-point shapes must not be empty.");
                                                {
                                                    closeShapeTool6.IsOuterShape = closeShapeTool0.IsOuterShape;
                                                    closeShapeTool_2 = closeShapeTool6;
                                                }
                                            }
                                            bool flag18 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_2, curveTool);
                                            double num35 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                            UnitPoint unitPoint15 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag18 ? (num + 180.0) : num), double_9, bool0: false);
                                            double num13 = flag18 ? (num + num35) : (num + 180.0 + num35);
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint15, double_9, num13, bool0: true);
                                            leadPoint1.LeadOutArcCenterPoint = unitPoint15;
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
                                            double_5 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                        }
                                        double num13 = num + 90.0 + double_5;
                                        if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            num13 = num - 90.0 - double_5;
                                        }
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                        {
                                            num13 += 180.0;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_7, num13, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        bool flag19 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool1, curveTool);
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num36 = double_10 * 360.0 / (Math.PI * 2.0 * double_8);
                                            UnitPoint unitPoint16 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag19 ? num : (num + 180.0)), double_8, bool0: false);
                                            double num10 = flag19 ? (num + 180.0 - num36) : (num - num36);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                num10 = flag19 ? (num + num36 + 180.0) : (num + num36);
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint16, double_8, num10, bool0: true);
                                            leadPoint1.LeadInArcCenterPoint = unitPoint16;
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
                                            double_4 = double_10 * 360.0 / (Math.PI * 2.0 * double_8);
                                        }
                                        double num10 = num + 90.0 - double_4;
                                        if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                        {
                                            num10 += 180.0;
                                        }
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_6, num10, bool0: true);
                                    }
                                    while (true)
                                    {
                                        if (!flag10)
                                        {
                                            if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                            {
                                                double_5 = double_11 * 360.0 / (Math.PI * 2.0 * double_9);
                                            }
                                            double num13 = num - 90.0 + double_5;
                                            if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCCW)
                                            {
                                                num13 += 180.0;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_7, num13, bool0: true);
                                            if (!leadPoint1.IsModified || MOldLeadPoint?.LeadOutObject?.ObjectType != CommonEnums.EShape.Arc || flag10)
                                            {
                                                break;
                                            }
                                            LeadPoint leadPoint2 = leadPoint1;
                                            flag10 = true;
                                            leadPoint2.IsLeadOutAsArcSelected = true;
                                            continue;
                                        }
                                        if (double_9 != 0.0 && double_11 != 0.0)
                                        {
                                            bool flag20 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool1, curveTool);
                                            double num37 = double_11 * 360.0 / (Math.PI * 2.0 * double_9);
                                            UnitPoint unitPoint17 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag20 ? num : (num + 180.0)), double_9, bool0: false);
                                            double num13 = flag20 ? (num + 180.0 + num37) : (num + num37);
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                                            {
                                                num13 = flag20 ? (num - num37 + 180.0) : (num - num37);
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint17, double_9, num13, bool0: true);
                                            leadPoint1.LeadOutArcCenterPoint = unitPoint17;
                                            leadPoint1.LeadOutAngle = num13;
                                            leadPoint1.LeadOutRadius = double_9;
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
                                flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0);
                                if (!flag4 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag4 = true;
                                    }
                                    else
                                    {
                                        ArgumentNullException.ThrowIfNull(leadPointInput);
                                        leadPoint1.LeadCuttingDirection.ManualCuttingDirection = leadPointInput.ManualCuttingDirection;
                                        leadPointInput.Validity.IsAllowedToContinue = false;
                                        leadPointInput.IsAllowedToValidate = false;
                                    }
                                }
                                if (flag4 && !flag15)
                                {
                                    CurveParameter curveParameter4 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, leadPoint1.LiloPointOnShape, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction)
                                    {
                                        IsGenerated = curveTool.CurveParam.IsGenerated,
                                        IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                        IsLastCut = curveTool.CurveParam.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter curveParameter5 = curveParameter4;
                                    CurveParameter curveParameter6 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, leadPoint1.LiloPointOnShape, curveTool.CurveParam.Direction)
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
                                        if (num2 == list3.Count - 1)
                                        {
                                            num2 = 0;
                                            drawObject = list3[0];
                                        }
                                        else
                                        {
                                            num2++;
                                            drawObject = list3[num2];
                                        }
                                        break;
                                    }
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter5));
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter7));
                                    flag5 = true;
                                }
                                goto IL_293e;
                            }
                        case { ObjectType: CommonEnums.EShape.Circle }:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, unitPoint0, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, bool0: true);
                                if (bool0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint1.IsModified && !flag11 && !activeConfiguration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject, ref double_8, ref double_10);
                                            leadPoint1.LeadInRadius = double_8;
                                            leadPoint1.LeadInLength = double_10;
                                        }
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num29 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                            UnitPoint unitPoint10 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_8, bool0: false);
                                            double num10 = num - num29;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                num10 = num + num29;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint10, double_8, num10, bool0: true);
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
                                            double_4 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                        }
                                        double num10 = num - 90.0 - double_4;
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_6, num10, bool0: true);
                                    }
                                    if (leadPoint1.IsLeadOutAsArcSelected)
                                    {
                                        if (double_9 != 0.0 && double_11 != 0.0)
                                        {
                                            double num30 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                            UnitPoint unitPoint11 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_9, bool0: false);
                                            double num13 = num + num30;
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint11, double_9, num13, bool0: true);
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
                                            double_5 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                        }
                                        double num13 = num + 90.0 + double_5;
                                        if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                        {
                                            num13 = num - 90.0 - double_5;
                                        }
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_7, num13, bool0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num31 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                            UnitPoint unitPoint12 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_8, bool0: false);
                                            double num10 = num - num31 + 180.0;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                num10 = num - 180.0 + num31;
                                            }
                                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint12, double_8, num10, bool0: true);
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
                                        double num10 = num + 90.0 - double_4;
                                        leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_6, num10, bool0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_9 != 0.0 && double_11 != 0.0)
                                        {
                                            double num32 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                            UnitPoint unitPoint13 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_9, bool0: false);
                                            double num13 = num + num32 + 180.0;
                                            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                                            {
                                                num13 = num + 180.0 - num32;
                                            }
                                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint13, double_9, num13, bool0: true);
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
                                        double num13 = num - 90.0 + double_5;
                                        leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_7, num13, bool0: true);
                                    }
                                }
                                if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint1);
                                }
                                flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0);
                                if (!flag4 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag4 = true;
                                    }
                                    else
                                    {
                                        ArgumentNullException.ThrowIfNull(leadPointInput);
                                        leadPoint1.LeadCuttingDirection.ManualCuttingDirection = leadPointInput.ManualCuttingDirection;
                                        leadPointInput.Validity.IsAllowedToContinue = false;
                                        leadPointInput.IsAllowedToValidate = false;
                                    }
                                }
                                if (flag4)
                                {
                                    double num33 = num + 180.0;
                                    CommonEnums.EArc3PDirection direction = bool0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                    CurveParameter curveParameter2 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num, num33)
                                    {
                                        Direction = direction,
                                        IsGenerated = circleParameter2.IsGenerated,
                                        IsConvertedToNormal = circleParameter2.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel),
                                        IsLastCut = circleParameter2.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam = curveParameter2;
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                    CurveParameter curveParameter3 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num33, num)
                                    {
                                        Direction = direction,
                                        IsGenerated = circleParameter2.IsGenerated,
                                        IsConvertedToNormal = circleParameter2.IsConvertedToNormal,
                                        Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel),
                                        IsLastCut = circleParameter2.IsLastCut,
                                        CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone()
                                    };
                                    CurveParameter shapeParam2 = curveParameter3;
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                                    flag5 = true;
                                }
                                goto IL_293e;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int num38 = 0; num38 < polylinePoints.Length - 1; num38++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints[num38], polylinePoints[num38 + 1], unitPoint0, double2))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints[num38], polylinePoints[num38 + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints[num38], polylinePoints[num38 + 1], unitPoint0, bool0: false);
                                        count2 = num38;
                                        break;
                                    }
                                }
                                double num10;
                                double num13;
                                if (bool0)
                                {
                                    num10 = 180.0 + num - double_4;
                                    num13 = num + double_5;
                                }
                                else
                                {
                                    num10 = 180.0 + num - double_4;
                                    num13 = num + double_5;
                                }
                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_10, num10, bool0: true);
                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_11, num13, bool0: true);
                                if (!activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint1);
                                }
                                flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0);
                                if (!flag4)
                                {
                                    leadPoint1.LeadInPoint = OppositePointOnCircle(unitPoint, double_10, num10);
                                    leadPoint1.LeadOutPoint = OppositePointOnCircle(unitPoint, double_11, num13);
                                    flag4 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0);
                                }
                                if (!flag4 && func != null)
                                {
                                    _ = func();
                                    if (LeadPartCheckState.bool_3)
                                    {
                                        flag4 = true;
                                    }
                                    else
                                    {
                                        ArgumentNullException.ThrowIfNull(leadPointInput);
                                        leadPoint1.LeadCuttingDirection.ManualCuttingDirection = leadPointInput.ManualCuttingDirection;
                                        leadPointInput.Validity.IsAllowedToContinue = false;
                                        leadPointInput.IsAllowedToValidate = false;
                                    }
                                }
                                if (flag4)
                                {
                                    List<UnitPoint> list6 = [unitPoint, .. polylinePoints.Skip(count2)];
                                    UnitPoint[] P = [.. list6];
                                    PolyLineParameter shapeParam3 = new(ref P);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, shapeParam3));
                                    list6.Clear();
                                    list6.AddRange(polylinePoints.Take(count2));
                                    list6.Add(unitPoint);
                                    P = [.. list6];
                                    shapeParam3 = new PolyLineParameter(ref P);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, shapeParam3));
                                    flag5 = true;
                                }
                                goto IL_293e;
                            }
                        case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                            {
                                EllipseTool? ellipseTool = ellipse;
                                CommonEnums.EArc3PDirection eArc3PDirection_ = bool0 ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                                num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint0);
                                double num6 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                                num6 += CommonConstants.MMScan;
                                List<IDrawObject> list4 = [];
                                list4 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                                list4 = ShapeHelper.ArrangeShapesInContinuousOrder(list4, eArc3PDirection_);
                                LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list4, num6, ellipseTool.EllipseParam.CenterPoint, num);
                                if (ellipsePolyLineAtAngle != null)
                                {
                                    IDrawObject drawObject2 = ellipsePolyLineAtAngle;
                                    int num7 = list4.IndexOf(ellipsePolyLineAtAngle);
                                    if (num7 != -1)
                                    {
                                        num7 = (num7 == 0) ? (list4.Count - 1) : (num7 - 1);
                                        drawObject2 = list4[num7];
                                    }
                                    leadPoint1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                    UnitPoint unitPoint_1 = drawObject2.ShapeParam.Points[0];
                                    UnitPoint unitPoint_2 = drawObject2.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(unitPoint_1, unitPoint_2);
                                    if (bool0)
                                    {
                                        if (flag7)
                                        {
                                            if (double_10 != 0.0 && double_8 != 0.0)
                                            {
                                                double num8 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_8, bool0: false);
                                                double num9 = LineHelper.LineAngle(unitPoint2, leadPoint1.LiloPointOnShape);
                                                double num10 = num9 - num8;
                                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_8, num10, bool0: true);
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
                                            if (double_9 != 0.0 && double_11 != 0.0)
                                            {
                                                double num11 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_9, bool0: false);
                                                double num12 = LineHelper.LineAngle(unitPoint3, leadPoint1.LiloPointOnShape);
                                                double num13 = num12 + num11;
                                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_9, num13, bool0: true);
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
                                            if (double_10 != 0.0 && double_8 != 0.0)
                                            {
                                                double num14 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_8, bool0: false);
                                                double num15 = LineHelper.LineAngle(unitPoint4, leadPoint1.LiloPointOnShape);
                                                double num10 = num15 - num14;
                                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_8, num10, bool0: true);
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
                                            if (double_9 != 0.0 && double_11 != 0.0)
                                            {
                                                double num16 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                                UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_9, bool0: false);
                                                double num17 = LineHelper.LineAngle(unitPoint5, leadPoint1.LiloPointOnShape);
                                                double num13 = num17 + num16;
                                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint5, double_9, num13, bool0: true);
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
                                    flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0);
                                    if (!flag4 && func != null)
                                    {
                                        _ = func();
                                        if (LeadPartCheckState.bool_3)
                                        {
                                            flag4 = true;
                                        }
                                    }
                                    if (flag4)
                                    {
                                        int num18 = list4.IndexOf(ellipsePolyLineAtAngle);
                                        list2.Add(ellipsePolyLineAtAngle);
                                        if (num18 != list4.Count - 1)
                                        {
                                            list2.AddRange(list4.Skip(num18 + 1));
                                        }
                                        if (num18 > 0)
                                        {
                                            list2.AddRange(list4.Take(num18));
                                        }
                                    }
                                    goto IL_293e;
                                }
                                return false;
                            }
                        IL_293e:
                            if (flag4)
                            {
                                ArgumentNullException.ThrowIfNull(closeShapeTool1);
                                closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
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
                                            closeShapeTool1.CloseShapeParam.DrawingObjects.Add(list2[0]);
                                            if (num2 != list3.Count - 1)
                                            {
                                                closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list3.Skip(num2 + 1));
                                            }
                                            if (num2 > 0)
                                            {
                                                closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list3.Take(num2));
                                            }
                                            closeShapeTool1.CloseShapeParam.DrawingObjects.Add(list2[1]);
                                        }
                                        else
                                        {
                                            closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list3.Skip(num2));
                                            closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list3.Take(num2));
                                        }
                                        break;
                                    case CommonEnums.EShape.Ellipse:
                                        closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list2);
                                        break;
                                    case CommonEnums.EShape.Circle:
                                        closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list2);
                                        break;
                                }
                                leadPoint1.DrawObjects.Clear();
                                leadPoint1.DrawObjects.AddRange(closeShapeTool1.CloseShapeParam.DrawingObjects);
                                if (flag14)
                                {
                                    List<IDrawObject>? list5 = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(leadPoint1.DrawObjects, leadPoint1.CuttingDirection, bool2: true, bool3: false);
                                    if (list5 is not null && flag4)
                                    {
                                        leadPoint1.DrawObjects.Clear();
                                        leadPoint1.DrawObjects.AddRange(list5);
                                        flag4 = TryApplyLeadBevels(leadPoint1);
                                    }
                                    else
                                    {
                                        flag4 = false;
                                    }
                                    if (!flag4)
                                    {
                                        return false;
                                    }
                                }
                                if (LeadHelper.HasLeadInPoint(leadPoint1))
                                {
                                    LeadHelper.SetPiercingHoleForLead(leadPoint1, num3, activeConfiguration.IsLaserMachine);
                                }
                                if (leadPoint1.IsGeneratedBasedOnNewStrategy)
                                {
                                    leadPoint1.IsGeneratedBasedOnNewStrategy = false;
                                }
                            }
                            if (bool0 || oldLeadPoint?.IsGeneratedBasedOnNewStrategy != true || flag4 || flag11)
                            {
                                if (flag4 && !activeConfiguration.UseManualLeadInLeadOutSettings && activeConfiguration.IsLaserMachine)
                                {
                                    ResetLeadOut(leadPoint1);
                                }
                                return flag4;
                            }
                            goto end_IL_11db;
                    }
                    continue;
                end_IL_11db:
                    break;
                }
                flag11 = true;
            }
            UpdateLeadPointInput requiredUpdateInput = updateLeadPointInput0 ?? throw new InvalidOperationException();
            LeadPoint? leadPoint3 = LeadPointFactory.ReverseCloseShapeLead(requiredUpdateInput, double2, bool_0: true);
            if (leadPoint3 == null)
            {
                return false;
            }
            LeadHelper.CopyLeadValues(ref leadPoint1, leadPoint3);
            return true;
        }

        private static UnitPoint OppositePointOnCircle(UnitPoint unitPoint_0, double double_2, double double_3)
        {
            return CircleHelper.PointOnCircle(unitPoint_0, double_2, 180.0 + double_3, bool0: true);
        }

        public static bool IsBisectPoint(IDrawObject idrawObject0, IDrawObject idrawObject1, UnitPoint unitPoint0)
        {
            if ((IsShapeEndpointAt(checkStart: true, 0.001, unitPoint0, idrawObject0) || IsShapeEndpointAt(checkStart: false, 0.001, unitPoint0, idrawObject0)) && (IsShapeEndpointAt(checkStart: true, 0.001, unitPoint0, idrawObject0) || IsShapeEndpointAt(checkStart: false, 0.001, unitPoint0, idrawObject1)))
            {
                if (idrawObject0 is LineTool firstLine && idrawObject1 is LineTool secondLine)
                {
                    LineParameter lineParameter = firstLine.LineParam;
                    LineParameter lineParameter2 = secondLine.LineParam;
                    if (lineParameter.Angle.EqualsInPrecision(lineParameter2.Angle, 0.001))
                    {
                        return true;
                    }
                }
                else if (idrawObject0 is CurveTool firstCurve && idrawObject1 is CurveTool secondCurve)
                {
                    CurveParameter curveParameter = firstCurve.CurveParam;
                    CurveParameter curveParameter2 = secondCurve.CurveParam;
                    if (curveParameter.CenterPoint.EqualsInPrecision(curveParameter2.CenterPoint, 0.001) && curveParameter.Radius.EqualsInPrecision(curveParameter2.Radius, 0.001))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, List<IDrawObject> list0, int int0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, List<CAMShapeTool> list1, ref LeadPoint leadPoint1, ref bool bool0, ref bool bool1, bool bool2, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0, bool bool5 = true)
        {
            ArgumentNullException.ThrowIfNull(list0);
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            ArgumentNullException.ThrowIfNull(list1);
            ArgumentNullException.ThrowIfNull(leadPoint1);
            if (int0 < 0 || int0 >= list0.Count)
            {
                return false;
            }

            IDrawObject idrawObject_ = list0[int0];
            UnitPoint unitPoint_ = ShapeHelper.GetStartPoint(idrawObject_);
            if (bool5)
            {
                unitPoint_ = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, idrawObject_, tryLeadAt0);
            }
            return TryPlaceOuterLeads(bevelCuttingType0, list0, int0, unitPoint_, closeShapeTool0, closeShapeTool1, list1, ref leadPoint1, ref bool0, ref bool1, bool2, leadLocationStrategy0, tryLeadAt0);
        }

        public static bool GetBevelOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, List<IDrawObject> list0, int int0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, IReadOnlyList<CAMShapeTool> list1, ref LeadPoint leadPoint1, ref bool bool0, ref bool bool1, bool bool2, bool bool3)
        {
            ArgumentNullException.ThrowIfNull(list0);
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            ArgumentNullException.ThrowIfNull(leadPoint1);
            bool flag = leadPoint1.DrawObjects.Any(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            if (bool3)
            {
                flag = false;
            }
            List<LoopDetails> list_2 = [];
            if (flag)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool1);
                list_2 = LeadHelper.GetLoopDetails(closeShapeTool1);
                ArgumentNullException.ThrowIfNull(closeShapeTool1);
                LeadHelper.RemoveLoops(list_2, closeShapeTool1.CloseShapeParam.DrawingObjects);
                ArgumentNullException.ThrowIfNull(closeShapeTool0);
                LeadHelper.RemoveLoops(list_2, closeShapeTool0.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, list0);
                int num = -1;
                ArgumentNullException.ThrowIfNull(list0);
                if (int0 >= list0.Count)
                {
                    for (int num2 = int0; num2 < closeShapeTool.CloseShapeParam.DrawingObjects.Count; num2++)
                    {
                        IDrawObject idrawObject_0 = closeShapeTool.CloseShapeParam.DrawingObjects[num2];
                        IDrawObject? drawObject = list0.FirstOrDefault(drawObject3 => drawObject3.FamilyId == idrawObject_0.FamilyId);
                        if (drawObject != null)
                        {
                            num = list0.IndexOf(drawObject);
                            break;
                        }
                    }
                }
                if (num != -1)
                {
                    int0 = num;
                }
            }
            if (int0 >= 0 && int0 < list0.Count)
            {
                IDrawObject drawObject2 = list0[int0];
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
                LoopDetails? loopDetails = null;
                if (flag)
                {
                    loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(startPoint, list_2);
                    ArgumentNullException.ThrowIfNull(closeShapeTool1);
                    LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool1.CloseShapeParam.DrawingObjects);
                    ArgumentNullException.ThrowIfNull(closeShapeTool0);
                    LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool0.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(list_2, loopDetails, list0);
                    closeShapeTool0.InvalidateContourRegion();
                }
                if (flag && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(startPoint))
                {
                    loopDetails = null;
                    RestoreLoops(list_2, closeShapeTool1, closeShapeTool0, list0);
                }
                int0 = closeShapeTool1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                bool flag2 = false;
                if ((flag2 = TryPlaceBevelOuterLeads(bevelCuttingType0, list0, int0, startPoint, closeShapeTool0, closeShapeTool1, list1, ref leadPoint1, ref bool0, ref bool1, bool2, bool3)) && (list0.Count != 1 || list0[0].ObjectType != CommonEnums.EShape.Circle))
                {
                    flag2 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint1, bevelCuttingType0, bool2: true, bool3: false, bool4: false);
                }
                if (!flag2)
                {
                    RestoreSavedEdgeEndpoints(list0);
                    closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list0);
                    closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list0);
                    if (flag)
                    {
                        RestoreLoops(list_2, closeShapeTool1, closeShapeTool0, list0);
                    }
                }
                ClearSavedEdgeEndpoints();
                return flag2;
            }
            if (flag)
            {
                RestoreLoops(list_2, closeShapeTool1, closeShapeTool0, list0);
            }
            return false;
        }

        public static bool GetBevelOuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, List<IDrawObject> list0, int int0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, ref LeadPoint leadPoint1, ref bool bool0, ref bool bool1, bool bool2, bool bool3)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            ArgumentNullException.ThrowIfNull(list0);
            List<IDrawObject> list_2 = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.CloneWithSameId();
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            bool flag = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            bool flag2 = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
            List<IDrawObject> list_3 = list0;
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            ArgumentNullException.ThrowIfNull(leadPoint1);
            bool flag3 = leadPoint1.DrawObjects.Any(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            if (bool3)
            {
                flag3 = false;
            }
            List<LoopDetails> list_4 = [];
            if (flag3)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool1);
                list_4 = LeadHelper.GetLoopDetails(closeShapeTool1);
                ArgumentNullException.ThrowIfNull(closeShapeTool1);
                LeadHelper.RemoveLoops(list_4, closeShapeTool1.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_4, closeShapeTool0.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_4, list0);
                int num = -1;
                ArgumentNullException.ThrowIfNull(list0);
                if (int0 >= list0.Count)
                {
                    for (int num2 = int0; num2 < closeShapeTool.CloseShapeParam.DrawingObjects.Count; num2++)
                    {
                        IDrawObject idrawObject_0 = closeShapeTool.CloseShapeParam.DrawingObjects[num2];
                        IDrawObject? drawObject = list0.FirstOrDefault(drawObject3 => drawObject3.FamilyId == idrawObject_0.FamilyId);
                        if (drawObject != null)
                        {
                            num = list0.IndexOf(drawObject);
                            break;
                        }
                    }
                }
                if (num != -1)
                {
                    int0 = num;
                }
            }
            if (int0 >= 0 && int0 < list0.Count)
            {
                IDrawObject drawObject2 = list0[int0];
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
                LoopDetails? loopDetails = null;
                if (flag3)
                {
                    loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(startPoint, list_4);
                    ArgumentNullException.ThrowIfNull(closeShapeTool1);
                    LeadHelper.AddLoops(list_4, loopDetails, closeShapeTool1.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(list_4, loopDetails, closeShapeTool0.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(list_4, loopDetails, list0);
                    closeShapeTool0.InvalidateContourRegion();
                }
                if (flag3 && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(startPoint))
                {
                    loopDetails = null;
                    RestoreLoops(list_4, closeShapeTool1, closeShapeTool0, list0);
                }
                bool flag4 = false;
                int0 = closeShapeTool1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                IDrawObject idrawObject_1 = list_2.First();
                IDrawObject idrawObject_2 = list_2.Last();
                bool3 = IsBisectPoint(idrawObject_1, idrawObject_2, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape);
                if (!flag2 && bool3)
                {
                    ShapeHelper.ReverseShapes(ref list_2);
                    ShapeHelper.ReverseShapes(ref list_3);
                    closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                    if (flag)
                    {
                        closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list_2);
                    }
                    else
                    {
                        closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list_3);
                    }
                    closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                    if (flag)
                    {
                        closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list_2);
                    }
                    else
                    {
                        closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list_3);
                    }
                    if (flag2)
                    {
                        leadPoint1.LiloPointOnShape = updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape;
                    }
                    Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(list_3, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, 3.0);
                    if (tuple == null)
                    {
                        return false;
                    }
                    int item = tuple.Item1;
                    flag4 = TryUpdateOuterLeads(updateLeadPointInput0, closeShapeTool1.CloseShapeParam.DrawingObjects, item, list_3, closeShapeTool0, closeShapeTool1, ref leadPoint1, ref bool0, ref bool1, bool2, bool3, CuttingOrderHelper.GetDefaultLeadLocation());
                }
                else
                {
                    if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                    {
                        ShapeHelper.ReverseShapes(ref list_2);
                    }
                    closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                    if (flag2)
                    {
                        closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list_3);
                    }
                    else
                    {
                        closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list_2);
                    }
                    closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                    if (flag2)
                    {
                        closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list_3);
                    }
                    else
                    {
                        closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list_2);
                    }
                    flag4 = TryUpdateOuterLeads(updateLeadPointInput0, list_3, 0, list_2, closeShapeTool0, closeShapeTool1, ref leadPoint1, ref bool0, ref bool1, bool2, bool3, CuttingOrderHelper.GetDefaultLeadLocation());
                }
                if (flag4)
                {
                    flag2 = list0.Count == 1 && list0[0].ObjectType == CommonEnums.EShape.Circle;
                    flag4 = (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == leadPoint1.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint1, updateLeadPointInput0.BevelType, bool2: true, bool3: false, bool4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint1, updateLeadPointInput0.BevelType, bool2: true, bool3: false, bool4: false);
                }
                ClearSavedEdgeEndpoints();
                MOldLeadPoint = null;
                return flag4;
            }
            if (flag3)
            {
                RestoreLoops(list_4, closeShapeTool1, closeShapeTool0, list0);
            }
            return false;
        }

        public static bool GetBevelInnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, IReadOnlyList<IDrawObject> list0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, ref bool bool0, ref LeadPoint leadPoint1, ref bool bool1)
        {
            bool flag;
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            _ = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Ellipse;
            bool flag2 = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
            bool bool_3 = false;
            _ = Configuration.GetConfiguration();
            bool flag3;
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            List<IDrawObject> list_1 = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.CloneWithSameId(bool0: true);
            if (!updateLeadPointInput0.MousePoint.IsEmpty && closeShapeTool0.CloseShapeParam.DrawingObjects.Count == 1)
            {
                CommonEnums.EShape objectType = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType;
                if (objectType == CommonEnums.EShape.Circle)
                {
                }
            }
            IDrawObject idrawObject_ = list_1.First();
            IDrawObject idrawObject_2 = list_1.Last();
            _ = IsBisectPoint(idrawObject_, idrawObject_2, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape);
            flag3 = false;
            ArgumentNullException.ThrowIfNull(leadPoint1);
            if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(list_1, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, 3.0);
            if (tuple == null)
            {
                return false;
            }
            int item = tuple.Item1;
            int int0 = item;
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
            if (flag2)
            {
                closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list0);
            }
            else
            {
                closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list_1);
            }
            closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
            if (flag2)
            {
                closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list0);
            }
            else
            {
                closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list_1);
            }
            return (flag = GetBevelInnerCloseShapeLeadPointUsingFormulasV2(updateLeadPointInput0, list0, int0, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, list_1, closeShapeTool0, closeShapeTool1, updateLeadPointInput0.NestedShapesOrEmpty, ref leadPoint1, ref bool1, ref bool_3, bool0, flag3))
                ? flag
                : flag;
        }

        public static bool GetBevelOuterCloseShapeLeadPointOnMove(BevelCuttingType bevelCuttingType0, List<IDrawObject> list0, int int0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, IReadOnlyList<CAMShapeTool> list1, ref LeadPoint leadPoint1, ref bool bool0, ref bool bool1, bool bool2, bool bool3)
        {
            ArgumentNullException.ThrowIfNull(list0);
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            ArgumentNullException.ThrowIfNull(leadPoint1);
            bool flag = leadPoint1.DrawObjects.Any(drawObject3 => drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            if (bool3)
            {
                flag = false;
            }
            List<LoopDetails> list_2 = [];
            if (flag)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool1);
                list_2 = LeadHelper.GetLoopDetails(closeShapeTool1);
                ArgumentNullException.ThrowIfNull(closeShapeTool1);
                LeadHelper.RemoveLoops(list_2, closeShapeTool1.CloseShapeParam.DrawingObjects);
                ArgumentNullException.ThrowIfNull(closeShapeTool0);
                LeadHelper.RemoveLoops(list_2, closeShapeTool0.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, list0);
                int num = -1;
                ArgumentNullException.ThrowIfNull(list0);
                if (int0 >= list0.Count)
                {
                    for (int num2 = int0; num2 < closeShapeTool.CloseShapeParam.DrawingObjects.Count; num2++)
                    {
                        IDrawObject idrawObject_0 = closeShapeTool.CloseShapeParam.DrawingObjects[num2];
                        IDrawObject? drawObject = list0.FirstOrDefault(drawObject3 => drawObject3.FamilyId == idrawObject_0.FamilyId);
                        if (drawObject != null)
                        {
                            num = list0.IndexOf(drawObject);
                            break;
                        }
                    }
                }
                if (num != -1)
                {
                    int0 = num;
                }
            }
            if (int0 >= 0 && int0 < list0.Count)
            {
                IDrawObject drawObject2 = list0[int0];
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
                LoopDetails? loopDetails = null;
                if (flag)
                {
                    loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(startPoint, list_2);
                    ArgumentNullException.ThrowIfNull(closeShapeTool1);
                    LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool1.CloseShapeParam.DrawingObjects);
                    ArgumentNullException.ThrowIfNull(closeShapeTool0);
                    LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool0.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(list_2, loopDetails, list0);
                    closeShapeTool0.InvalidateContourRegion();
                }
                if (flag && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(startPoint))
                {
                    loopDetails = null;
                    RestoreLoops(list_2, closeShapeTool1, closeShapeTool0, list0);
                }
                int0 = closeShapeTool1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                bool flag2 = false;
                if ((flag2 = TryMoveBevelOuterLeads(bevelCuttingType0, list0, int0, startPoint, closeShapeTool0, closeShapeTool1, list1, ref leadPoint1, ref bool0, ref bool1, bool2, bool3)) && (list0.Count != 1 || list0[0].ObjectType != CommonEnums.EShape.Circle))
                {
                    flag2 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint1, bevelCuttingType0, bool2: true, bool3: false, bool4: false);
                }
                if (!flag2)
                {
                    RestoreSavedEdgeEndpoints(list0);
                    closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list0);
                    closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list0);
                    if (flag)
                    {
                        RestoreLoops(list_2, closeShapeTool1, closeShapeTool0, list0);
                    }
                }
                ClearSavedEdgeEndpoints();
                return flag2;
            }
            if (flag)
            {
                RestoreLoops(list_2, closeShapeTool1, closeShapeTool0, list0);
            }
            return false;
        }

        internal static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, LeadPoint leadPoint1, LeadPoint? leadPoint2, List<CAMShapeTool> list0, double double2, int int0, UnitPoint unitPoint0, ref bool bool0, Func<bool>? func27, bool bool1, bool bool2, CommonEnums.TryLeadAt tryLeadAt0, bool bool4 = false)
        {
            MOldLeadPoint = leadPoint2;
            ArgumentNullException.ThrowIfNull(leadPoint1);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            bool flag = leadPoint1.DrawObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list_1, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
            leadPoint1.DrawObjects.Clear();
            leadPoint1.DrawObjects.AddRange(list_1);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
            bool bool_5 = false;
            int num = int0;
            UnitPoint unitPoint = unitPoint0;
            if (bool2 && flag)
            {
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShapeTool2);
                LoopDetails? loopDetails2 = LeadHelper.FindLoopBasedOnPoint(unitPoint0, loopDetails, double2);
                if (loopDetails2 == null)
                {
                    return false;
                }
                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoop(loopDetails2, list_1);
                closeShapeTool.InvalidateContourRegion();
                unitPoint0 = loopDetails2.MeetPoint;
                int0 = ShapeHelper.FindShapeIndexAtPoint(list_1, unitPoint0);
                if (int0 == -1)
                {
                    int0 = num;
                    unitPoint0 = unitPoint;
                    LeadHelper.AddLoop(loopDetails2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoop(loopDetails2, list_1);
                    closeShapeTool.InvalidateContourRegion();
                    bool2 = false;
                    if (list_1[int0].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                }
            }
            bool flag2 = TryPlaceOuterLeads(bevelCuttingType0, list_1, int0, unitPoint0, closeShapeTool, closeShapeTool2, list0, ref leadPoint1, ref bool0, ref bool_5, bool1, CuttingOrderHelper.GetDefaultLeadLocation(), tryLeadAt0);
            MOldLeadPoint = null;
            if (bool4 && flag2)
            {
                List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint1.DrawObjects, leadPoint1.CuttingDirection, bool2: true, bool3: false);
                if (list is not null && flag2)
                {
                    leadPoint1.DrawObjects.Clear();
                    leadPoint1.DrawObjects.AddRange(list);
                    flag2 = TryApplyLeadBevels(leadPoint1);
                }
                else
                {
                    flag2 = false;
                }
                if (!flag2)
                {
                    leadPoint1.DrawObjects.Clear();
                    leadPoint1.DrawObjects.AddRange(list_1);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                }
            }
            if (!flag2)
            {
                if (bool_5 && bool1)
                {
                    ArgumentNullException.ThrowIfNull(func27);
                    if (!func27())
                    {
                        throw new LeadPointFailedException();
                    }
                    bool0 = false;
                }
                throw new LeadPointFailedException();
            }
            return flag2;
        }

        private static bool IsPreferredStartPoint(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0, UnitPoint unitPoint_0, IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve && !idrawObject_0.ShapeParam.IsGeneratedObject())
            {
                switch (tryLeadAt_0)
                {
                    case CommonEnums.TryLeadAt.PointAt315Angle:
                        {
                            UnitPoint unitPoint = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy_0, idrawObject_0);
                            if (unitPoint != UnitPoint.Empty && !ShapeHelper.IsStartOrEndPoint(idrawObject_0, unitPoint) && unitPoint_0.EqualsInPrecision4(unitPoint))
                            {
                                return false;
                            }
                            break;
                        }
                    case CommonEnums.TryLeadAt.MidPoint:
                        if (unitPoint_0.EqualsInPrecision4(((CurveTool)idrawObject_0).CurveParam.ArcCenter))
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

        private static bool TryPlaceOuterLeads(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0)
        {
            if (int_0 < 0 || int_0 >= list_0.Count)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject? idrawObject_ = list_0.FirstOrDefault(drawObject9 => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag = false;
            bool flag2 = IsPreferredStartPoint(leadLocationStrategy_0, tryLeadAt_0, unitPoint_0, drawObject2);
            if (drawObject2.ObjectType != CommonEnums.EShape.Circle && flag2 && !IsShapeEndpointAt(checkStart: false, connectionTolerance, unitPoint_0, drawObject))
            {
                IDrawObject drawObject4 = drawObject2;
                drawObject2 = drawObject3;
                drawObject = drawObject4;
                if (!IsShapeEndpointAt(checkStart: true, connectionTolerance, unitPoint_0, drawObject2))
                {
                    unitPoint_0 = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy_0, drawObject2, tryLeadAt_0);
                }
                flag2 = IsPreferredStartPoint(leadLocationStrategy_0, tryLeadAt_0, unitPoint_0, drawObject2);
            }
            if (flag2)
            {
                switch (drawObject2)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    bool flag4 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject7 = GetNextObject(drawObject2, list_0);
                                        if (drawObject7 is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            flag4 = false;
                                            if (!(flag = TryPlaceOuterLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject8 = GetPreviousObject(drawObject, list_0);
                                        if (drawObject8 is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            flag4 = false;
                                            if (!(flag = TryPlaceOuterCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        flag = TryPlaceOuterCurveCurveLead(curve, curve2, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt_0);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                {
                                    bool flag4 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject6 = GetNextObject(drawObject2, list_0);
                                        if (drawObject6 is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            flag4 = false;
                                            if (!(flag = TryPlaceOuterLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                        if (drawObject6 is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                        {
                                            flag4 = false;
                                            if (!(flag = TryPlaceOuterCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        flag = TryPlaceOuterCurveLineLead(curve, previousEdgeLine, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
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
                                        IDrawObject drawObject5 = GetPreviousObject(drawObject, list_0);
                                        if (drawObject5 is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            flag3 = false;
                                            if (!(flag = TryPlaceOuterLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag3 = true;
                                            }
                                        }
                                        if (drawObject5 is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                        {
                                            flag3 = false;
                                            if (!(flag = TryPlaceOuterLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag3 = true;
                                            }
                                        }
                                    }
                                    if (flag3)
                                    {
                                        flag = TryPlaceOuterLineCurveLead(leadEdgeLine, curve3, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag = TryPlaceOuterLineLineLead(leadEdgeLine, previousEdgeLine, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        flag = TryPlaceOuterCircleLead(circle, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, leadLocationStrategy_0);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        flag = TryPlaceOuterEllipseLead(ellipse, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    default:
                        break;
                }
            }
            else if (drawObject2 is CurveTool singleCurve)
            {
                flag = TryPlaceOuterCurveCurveLead(singleCurve, singleCurve, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt_0);
                if (flag && closeShapeTool_1.CloseShapeParam.DrawingObjects is [var first, ..])
                {
                    drawObject2 = first;
                }
            }
            if (configuration.UseManualLeadInLeadOutSettings)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                int num = drawingObjects.IndexOf(drawObject2);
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
                    IDrawObject idrawObject_2 = drawingObjects[num];
                    flag = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint_1, idrawObject_2, closeShapeTool_0, configuration, list_1, bool0: true, bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt_0);
                }
                if (flag6)
                {
                    IDrawObject idrawObject_3 = drawingObjects[previousIndex2];
                    flag = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint_1, idrawObject_3, closeShapeTool_0, configuration, list_1, bool0: false, bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt_0);
                }
            }
            if (flag && drawObject2.ObjectType != CommonEnums.EShape.Circle)
            {
                int num2 = -1;
                num2 = (!closeShapeTool_1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject3) : closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(num2)];
                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num2));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
            }
            if (flag)
            {
                if (!TryApplyLeadBevels(leadPoint_1))
                {
                    return false;
                }
                UpdatePiercingHole(leadPoint_1, configuration);
            }
            return flag;
        }

        private static bool TryUpdateOuterLeads(UpdateLeadPointInput updateLeadPointInput_0, List<IDrawObject> list_0, int int_0, List<IDrawObject> list_1, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3, CommonEnums.LeadLocationStrategy leadLocationStrategy_0)
        {
            bool flag = closeShapeTool_0.CloseShapeParam.DrawingObjects is [{ ObjectType: CommonEnums.EShape.Circle }, ..];
            if (int_0 < 0 || int_0 >= list_1.Count || (flag && int_0 >= list_0.Count))
            {
                return false;
            }

            UnitPoint liloPointOnShape = updateLeadPointInput_0.RequireOldLeadPoint().LiloPointOnShape;
            BevelCuttingType bevelType = updateLeadPointInput_0.BevelType;
            CommonEnums.TryLeadAt tryLeadAt = updateLeadPointInput_0.TryLeadAt;
            List<CAMShapeTool> nestedShapes = updateLeadPointInput_0.NestedShapesOrEmpty;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject? idrawObject_ = list_0.FirstOrDefault(drawObject3 => !drawObject3.ShapeParam.IsGeneratedObject() && drawObject3.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelType);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_1.Count);
            IDrawObject drawObject = list_1[previousIndex];
            IDrawObject drawObject2 = flag ? list_0[int_0] : list_1[int_0];
            bool flag2 = false;
            if (!bool_3)
            {
                switch (drawObject2)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case { ObjectType: CommonEnums.EShape.Curve }:
                                flag2 = TryUpdateOuterCurveLead(curve, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, leadLocationStrategy_0);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = leadPoint_1.Type == BevelCuttingType.Side
                                    ? TryUpdateOuterCurveLineLead(curve, previousEdgeLine, liloPointOnShape, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2)
                                    : TryUpdateBevelOuterCurveLineLead(curve, previousEdgeLine, null, liloPointOnShape, closeShapeTool_0, closeShapeTool_1, nestedShapes, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                break;
                            default:
                                break;
                        }
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                flag2 = leadPoint_1.Type == BevelCuttingType.Side
                                    ? TryUpdateOuterLineCurveLead(leadEdgeLine, curve2, liloPointOnShape, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2)
                                    : TryUpdateBevelOuterLineCurveLead(leadEdgeLine, curve2, liloPointOnShape, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = (leadPoint_1.Type != BevelCuttingType.Side) ? TryPlaceBevelOuterLineLineLead(leadEdgeLine, previousEdgeLine, null, liloPointOnShape, closeShapeTool_0, closeShapeTool_1, nestedShapes, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2) : TryUpdateOuterLineLineLead(leadEdgeLine, previousEdgeLine, liloPointOnShape, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        flag2 = TryUpdateOuterCircleLead(circle, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        flag2 = TryPlaceOuterEllipseLead(ellipse, closeShapeTool_0, closeShapeTool_1, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    default:
                        break;
                }
            }
            if (bool_3)
            {
                switch (drawObject2)
                {
                    case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                        flag2 = (leadPoint_1.Type != BevelCuttingType.Side) ? TryUpdateBevelOuterCurveLead(curve3, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2) : TryUpdateOuterCurveLead(curve3, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, leadLocationStrategy_0);
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        flag2 = leadPoint_1.Type == BevelCuttingType.Side
                            ? GetLeadOnLineBisect(leadEdgeLine, liloPointOnShape, closeShapeTool_1, ref leadPoint_1, configuration)
                            : drawObject is LineTool previousLine && TryUpdateBevelOuterLineLineLead(leadEdgeLine, previousLine, liloPointOnShape,
                                closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                        break;
                    case CircleTool circle2 when circle2.ObjectType == CommonEnums.EShape.Circle:
                        flag2 = (leadPoint_1.Type != BevelCuttingType.Side) ? TryUpdateBevelOuterCircleLead(circle2, closeShapeTool_0, closeShapeTool_1, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2) : TryUpdateOuterCircleLead(circle2, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    default:
                        break;
                }
            }
            if (configuration.UseManualLeadInLeadOutSettings)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                int num = drawingObjects.IndexOf(drawObject2);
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
                    IDrawObject idrawObject_2 = drawingObjects[num];
                    flag2 = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint_1, idrawObject_2, closeShapeTool_0, configuration, nestedShapes, bool0: true, bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt);
                }
                if (flag4)
                {
                    IDrawObject idrawObject_3 = drawingObjects[previousIndex2];
                    flag2 = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint_1, idrawObject_3, closeShapeTool_0, configuration, nestedShapes, bool0: false, bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt);
                }
            }
            if (flag2)
            {
                if (!TryApplyLeadBevels(leadPoint_1))
                {
                    return false;
                }
                UpdatePiercingHole(leadPoint_1, configuration);
            }
            return flag2;
        }

        private static bool GetBevelInnerCloseShapeLeadPointUsingFormulasV2(UpdateLeadPointInput updateLeadPointInput0, IReadOnlyList<IDrawObject> list0, int int0, UnitPoint unitPoint0, List<IDrawObject> list1, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, List<CAMShapeTool> list2, ref LeadPoint leadPoint1, ref bool bool0, ref bool bool1, bool bool2, bool bool3)
        {
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            ArgumentNullException.ThrowIfNull(list0);
            ArgumentNullException.ThrowIfNull(list1);
            ArgumentNullException.ThrowIfNull(list2);
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            ArgumentNullException.ThrowIfNull(leadPoint1);
            bool flag = closeShapeTool0.CloseShapeParam.DrawingObjects is [{ ObjectType: CommonEnums.EShape.Circle }, ..];
            if (int0 < 0 || int0 >= list1.Count || (flag && int0 >= list0.Count))
            {
                return false;
            }
            MOldLeadPoint = updateLeadPointInput0.OldLeadPoint;
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject? idrawObject_ = list0.FirstOrDefault(drawObject3 => !drawObject3.ShapeParam.IsGeneratedObject() && drawObject3.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, updateLeadPointInput0.BevelType);
            int previousIndex = ShapeHelper.GetPreviousIndex(int0, list1.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int0, list1.Count);
            IDrawObject drawObject = list1[previousIndex];
            IDrawObject drawObject2 = flag ? list0[int0] : list1[int0];
            IDrawObject item = list1[nextIndex];
            bool flag2 = false;
            if (!bool3)
            {
                switch (drawObject2)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                flag2 = TryUpdateFormulaInnerCurveCurveLead(curve, curve2, unitPoint0, closeShapeTool0, list2, configuration, ref leadPoint1, ref bool0, ref bool1);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = TryUpdateFormulaInnerCurveLineLead(curve, previousEdgeLine, unitPoint0, closeShapeTool0, list2, configuration, ref leadPoint1, bool_0: false, ref bool0, ref bool1);
                                break;
                            default:
                                break;
                        }
                        break;
                    case LineTool { ObjectType: CommonEnums.EShape.Line } leadEdgeLine:
                        switch (drawObject)
                        {
                            case CurveTool curve3 when curve3.ObjectType == CommonEnums.EShape.Curve:
                                flag2 = TryUpdateFormulaInnerLineCurveLead(leadEdgeLine, curve3, null, unitPoint0, closeShapeTool0, closeShapeTool1, list2, configuration, list0.Count, ref leadPoint1, bool_0: false, ref bool0, ref bool1);
                                break;
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = TryUpdateFormulaInnerLineLineLead(leadEdgeLine, previousEdgeLine, null, unitPoint0, closeShapeTool0, closeShapeTool1, list2, configuration, list0.Count, ref leadPoint1, bool_0: false, ref bool0, ref bool1);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        flag2 = TryUpdateFormulaInnerCircleLead(circle, closeShapeTool0, closeShapeTool1, list2, configuration, ref leadPoint1, ref bool0, ref bool1);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        flag2 = TryPlaceOuterEllipseLead(ellipse, closeShapeTool0, closeShapeTool1, list2, configuration, ref leadPoint1, ref bool0, ref bool1, bool2);
                        break;
                    default:
                        break;
                }
            }
            if (!flag2 && updateLeadPointInput0.WarnIntersectionAction != null)
            {
                _ = updateLeadPointInput0.WarnIntersectionAction();
                if (LeadPartCheckState.bool_3)
                {
                    flag2 = true;
                }
            }
            if (flag2)
            {
                int num = -1;
                num = (!closeShapeTool1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool1.CloseShapeParam.DrawingObjects.IndexOf(item) : closeShapeTool1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = [.. closeShapeTool1.CloseShapeParam.DrawingObjects.Skip(num)];
                list.AddRange(closeShapeTool1.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint1.DrawObjects.Clear();
                leadPoint1.DrawObjects.AddRange(list);
                flag2 = (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == leadPoint1.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint1, updateLeadPointInput0.BevelType, bool2: false, bool3: false, bool4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint1, updateLeadPointInput0.BevelType, bool2: false, bool3: false, bool4: false);
                if (!flag2)
                {
                    RestoreSavedEdgeEndpoints(list0);
                    closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list0);
                    closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list0);
                    return flag2;
                }
            }
            if (flag2)
            {
                UpdatePiercingHole(leadPoint1, configuration);
            }
            return flag2;
        }

        public static bool GetLeadOnLineBisect(LineTool lineTool0, UnitPoint unitPoint0, CloseShapeTool closeShapeTool0, ref LeadPoint leadPoint1, Configuration configuration0)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(configuration0);
            _ = closeShapeTool0.CloseShapeParam.DrawingObjects[0].ObjectType;
            bool flag = true;
            bool flag2 = false;
            bool flag3 = false;
            ArgumentNullException.ThrowIfNull(leadPoint1);
            double double_ = leadPoint1.LeadInAngle;
            double double_2 = leadPoint1.LeadOutAngle;
            double double_3 = leadPoint1.LeadInLength;
            double double_4 = leadPoint1.LeadOutLength;
            double double_5 = leadPoint1.LeadInRadius;
            double double_6 = leadPoint1.LeadOutRadius;
            double double_7 = leadPoint1.LeadInLength;
            double double_8 = leadPoint1.LeadOutLength;
            bool isLeadOutAsArcSelected = leadPoint1.IsLeadOutAsArcSelected;
            bool flag4 = leadPoint1.IsLeadInAsArcSelected;
            bool flag5 = leadPoint1.IsLeadOutAsArcSelected;
            ArgumentNullException.ThrowIfNull(lineTool0);
            UnitPoint unitPoint_1 = lineTool0.ShapeParam.Points[0];
            UnitPoint unitPoint_2 = lineTool0.ShapeParam.Points[1];
            List<IDrawObject> drawObjects = leadPoint1.DrawObjects;
            _ = leadPoint1.DrawObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop);
            double num = 0.0;
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_);
            double num2 = LeadFormulas.Smethod1(configuration0, bool_0: true);
            if (leadPoint1.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint1, list_, ref double_5, ref double_7, ref double_3, ref double_, ref double_6, ref double_8, ref double_4, ref double_2);
            }
            if (!leadPoint1.IsModified && !configuration0.UseManualLeadInLeadOutSettings)
            {
                flag4 = true;
                flag5 = true;
                leadPoint1.IsLeadInAsArcSelected = true;
                leadPoint1.IsLeadOutAsArcSelected = true;
                if (!configuration0.UseManualLeadInLeadOutSettings && configuration0 != null)
                {
                    if (lineTool0.ObjectType == CommonEnums.EShape.Circle)
                    {
                        double_5 = 2.0 * num2;
                        double_7 = double_5 * 2.0 * 3.14 / 2.0;
                        double_6 = 2.0 * num2;
                        double_8 = double_6 * 2.0 * 3.14 / 4.0;
                    }
                    else
                    {
                        double_5 = 3.0 * num2;
                        double_7 = double_5 * 2.0 * 3.14 / 5.0;
                        double_6 = 3.0 * num2;
                        double_8 = 1.5 * num2;
                    }
                    leadPoint1.LeadInRadius = double_5;
                    leadPoint1.LeadOutRadius = double_6;
                    leadPoint1.LeadInLength = double_7;
                    leadPoint1.LeadOutLength = double_8;
                }
            }
            num = LineHelper.LineAngle(unitPoint_1, unitPoint_2);
            leadPoint1.LiloPointOnShape = unitPoint0;
            if (flag4)
            {
                if (double_7 != 0.0 && double_5 != 0.0)
                {
                    double num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool0: false);
                    double num4 = LineHelper.LineAngle(unitPoint, leadPoint1.LiloPointOnShape);
                    double num5 = num4 - num3;
                    if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        num5 = num4 + num3;
                    }
                    leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_5, num5, bool0: true);
                    leadPoint1.LeadInArcCenterPoint = unitPoint;
                }
                else
                {
                    leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                    leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                }
            }
            if (flag5)
            {
                if (flag5 && (double_6 == 0.0 || double_8 == 0.0))
                {
                    leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                    leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                }
                else if (isLeadOutAsArcSelected && (double_6 == 0.0 || double_8 == 0.0))
                {
                    leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                    leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                }
                else
                {
                    double num6 = double_8 / (Math.PI * 2.0 * double_6) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_6, bool0: false);
                    double num7 = LineHelper.LineAngle(unitPoint2, leadPoint1.LiloPointOnShape);
                    double num8 = num7 + num6;
                    if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        num8 = num7 - num6;
                    }
                    leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_6, num8, bool0: true);
                    leadPoint1.LeadOutArcCenterPoint = unitPoint2;
                }
            }
            flag2 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool0, ref leadPoint1, bool0: false);
            if (flag2 && flag3)
            {
                List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint1.DrawObjects, leadPoint1.CuttingDirection, bool2: true, bool3: false);
                if (list is not null && flag2)
                {
                    leadPoint1.DrawObjects.Clear();
                    leadPoint1.DrawObjects.AddRange(list);
                    flag2 = TryApplyLeadBevels(leadPoint1);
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

        private static bool TryPlaceOuterLineLineLead(LineTool lineTool_0, LineTool lineTool_1, CurveTool? curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double num3 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num3;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                    num = (2.0 * num4) + MExtraOffsetDistance;
                    num2 = num4 + MExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref num2, ref double_2, ref double_3);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double num6;
                LineTool lineTool = (LineTool)lineTool_1.Clone();
                LineTool lineTool2 = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num7 = num5 + 180.0;
                double num8 = num6 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_2, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_0 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    double curveBisectorAngle = transition.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref transition, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateOuterLineLineLead(LineTool lineTool_0, LineTool lineTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double num3 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num3;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                    num = (2.0 * num4) + MExtraOffsetDistance;
                    num2 = num4 + MExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref num2, ref double_2, ref double_3);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double num6;
                LineTool lineTool = (LineTool)lineTool_1.Clone();
                LineTool lineTool2 = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num7 = num5 + 180.0;
                double num8 = num6 + 180.0;
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    num7 = num5 + 180.0;
                }
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    num8 = num6 - 180.0;
                }
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_2, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceOuterLineCurveLead(LineTool lineTool_0, CurveTool curveTool_0, CurveTool? curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double double_ = 0.0;
            double num2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            if (bool_3)
            {
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_4 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num2;
            leadPoint_1.LeadOutRadius = double_3;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (!bool_3 && flag2)
                {
                    double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                    num = (2.0 * num3) + MExtraOffsetDistance;
                    double_3 = curveTool_0.CurveParam.Radius;
                    double_4 = (1.5 * num3) + MExtraOffsetDistance;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        double_ = num3 + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref double_, ref double_3, ref double_4);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        double_3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                        double_4 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        double_ = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                }

                _ = (LineTool)lineTool_0.Clone();
                double num4;
                double num5;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                num5 = num4 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                if (double_4 != 0.0 && double_3 != 0.0)
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        double num7 = num6 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num7, bool0: true);
                        leadPoint_1.LeadOutLength = double_;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        double num8 = double_4 / (Math.PI * 2.0 * double_3) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num6), double_3, bool0: false);
                        double leadOutAngle = num6 + num8 + 180.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_3, leadOutAngle, bool0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint;
                        leadPoint_1.LeadOutLength = double_4;
                        leadPoint_1.LeadOutRadius = double_3;
                        leadPoint_1.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    double_3 = 0.0;
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, double_, num2, double_3, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_1 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateOuterLineCurveLead(LineTool lineTool_0, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double leadInLength = 0.0;
            double double_ = 0.0;
            double num = 0.0;
            double leadOutRadius = 0.0;
            double num2 = 0.0;
            if (bool_3)
            {
                leadInLength = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                if (!bool_3 && flag2 && !leadPoint_1.IsModified)
                {
                    leadInLength = (2.0 * num3) + MExtraOffsetDistance;
                    leadOutRadius = curveTool_0.CurveParam.Radius;
                    num2 = (1.5 * num3) + MExtraOffsetDistance;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        double_ = num3 + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref double_, ref leadOutRadius, ref num2);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc && leadPoint_1.IsLeadInAsArcSelected)
                    {
                        leadOutRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = _ = (2.0 * num3) + MExtraOffsetDistance;
                    }
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc && leadPoint_1.IsLeadOutAsArcSelected)
                    {
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                        leadOutRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                    }
                    else
                    {
                        leadOutRadius = curveTool_0.CurveParam.Radius;
                        num2 = (1.5 * num3) + MExtraOffsetDistance;
                    }
                }

                _ = (LineTool)lineTool_0.Clone();
                double num4;
                double num5;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                num5 = num4 + 180.0;
                _ = leadPoint_1.LeadCuttingDirection.ManualCuttingDirection;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num5, bool0: true);
                leadPoint_1.LeadInLength = leadInLength;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                if (num2 != 0.0 && leadOutRadius != 0.0)
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        double num7 = num6 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num7, bool0: true);
                        leadPoint_1.LeadOutLength = double_;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        double num8 = num2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num6), leadOutRadius, bool0: false);
                        double leadOutAngle = num6 + num8 + 180.0;
                        if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            leadOutAngle = num6 - num8 + 180.0;
                        }
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, leadOutAngle, bool0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint;
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutRadius = leadOutRadius;
                        leadPoint_1.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    leadOutRadius = 0.0;
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, double_, num, leadOutRadius, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceOuterCurveLineLead(CurveTool curveTool_0, LineTool lineTool_0, CurveTool? curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double leadInLength = 0.0;
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double double_ = 0.0;
            double double_2 = 0.0;
            if (bool_3)
            {
                leadInLength = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                num = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                num3 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_ = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_2 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num2;
            leadPoint_1.LeadOutRadius = double_;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (!bool_3 && flag2)
                {
                    num3 = (2.0 * num4) + MExtraOffsetDistance;
                    num2 = curveTool_0.CurveParam.Radius;
                    num = (1.5 * num4) + MExtraOffsetDistance;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = (2.0 * num4) + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref num, ref double_, ref double_2);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        num3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    }
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double num6;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num3 != 0.0 && num2 != 0.0)
                {
                    double num7 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num7 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        double num8 = num7;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num8, bool0: true);
                        leadPoint_1.LeadInLength = leadInLength;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        double num9 = num3 / (Math.PI * 2.0 * num2) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num7), num2, bool0: false);
                        double leadInAngle = num7 - num9 + 180.0;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, leadInAngle, bool0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num3;
                        leadPoint_1.LeadInRadius = num2;
                        leadPoint_1.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadInAsArcSelected = false;
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                num6 = num5 + 180.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool0: true);
                leadPoint_1.LeadOutLength = num;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, num, num2, double_, ref leadPoint_1, num4);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_1 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceOuterCurveCurveLead(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, ref bool bool_1, ref bool bool_2, bool bool_3, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0)
        {
            double leadInLength = 0.0;
            double double_ = 0.0;
            double num = 0.0;
            double num2 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                leadInLength = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            switch (tryLeadAt_0)
            {
                case CommonEnums.TryLeadAt.PointAt315Angle:
                    {
                        UnitPoint unitPoint5 = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy_0, curveTool_0);
                        if (unitPoint5 == UnitPoint.Empty)
                        {
                            return false;
                        }
                        leadPoint_1.LiloPointOnShape = unitPoint5;
                        bool flag7 = false;
                        bool flag8 = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                        {
                            flag7 = true;
                        }
                        if (!bool_3)
                        {
                            num = 3.0 * num3;
                            num2 = (num * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                            double_2 = 3.0 * num3;
                            double_3 = (1.5 * num3) + MExtraOffsetDistance;
                            if (flag7)
                            {
                                BevelCuttingType transitType5 = LeadPoint.GetTransitType(curveTool_0);
                                double extraOffsetDistance5 = GetExtraOffsetDistance(curveTool_0, transitType5);
                                leadInLength = (2.0 * num3) + extraOffsetDistance5;
                            }
                            if (flag8)
                            {
                                BevelCuttingType transitType6 = LeadPoint.GetTransitType(curveTool_0);
                                double extraOffsetDistance6 = GetExtraOffsetDistance(curveTool_0, transitType6);
                                double_ = num3 + extraOffsetDistance6;
                            }
                            if (configuration_0.IsLaserMachine)
                            {
                                ResetValues(ref double_2, ref double_3, ref double_);
                                ResetLeadOut(leadPoint_1);
                            }
                        }
                        double num15 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num15 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        if (num2 != 0.0 && num != 0.0)
                        {
                            if (flag7)
                            {
                                leadPoint_1.IsLeadInAsArcSelected = false;
                                double num16 = num15;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num16, bool0: true);
                                leadPoint_1.LeadInLength = leadInLength;
                                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                            }
                            else
                            {
                                double num17 = num2 / (Math.PI * 2.0 * num) * 360.0;
                                UnitPoint unitPoint6 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num15), num, bool0: false);
                                double leadInAngle3 = num15 - num17 + 180.0;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint6, num, leadInAngle3, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint6;
                                leadPoint_1.LeadInLength = num2;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInAngle = leadInAngle3;
                            }
                        }
                        else if (flag7)
                        {
                            leadPoint_1.IsLeadInAsArcSelected = false;
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (double_3 != 0.0 && double_2 != 0.0)
                        {
                            if (flag8)
                            {
                                leadPoint_1.IsLeadOutAsArcSelected = false;
                                double num18 = num15 - 45.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num18, bool0: true);
                                leadPoint_1.LeadOutLength = double_;
                                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                            }
                            else
                            {
                                double num19 = double_3 / (Math.PI * 2.0 * double_2) * 360.0;
                                UnitPoint unitPoint7 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num15), double_2, bool0: false);
                                double leadOutAngle3 = num15 + num19 + 180.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint7, double_2, leadOutAngle3, bool0: true);
                                leadPoint_1.LeadOutArcCenterPoint = unitPoint7;
                                leadPoint_1.LeadOutLength = double_3;
                                leadPoint_1.LeadOutRadius = double_2;
                                leadPoint_1.LeadOutAngle = leadOutAngle3;
                            }
                        }
                        else if (flag8)
                        {
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, double_, num, double_2, ref leadPoint_1);
                        if (!flag)
                        {
                            flag = false;
                            bool_2 = true;
                        }
                        if (bool_1 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_2 = true;
                            }
                        }
                        if (flag)
                        {
                            int int_2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                            if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_2, int_0, num15))
                            {
                                flag = true;
                            }
                        }
                        break;
                    }
                case CommonEnums.TryLeadAt.MidPoint:
                    {
                        leadPoint_1.LiloPointOnShape = curveTool_0.CurveParam.ArcCenter;
                        bool flag5 = false;
                        bool flag6 = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                        {
                            flag5 = true;
                        }
                        if (!bool_3)
                        {
                            num = 3.0 * num3;
                            num2 = (num * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                            double_2 = 3.0 * num3;
                            double_3 = (1.5 * num3) + MExtraOffsetDistance;
                            if (flag5)
                            {
                                BevelCuttingType transitType3 = LeadPoint.GetTransitType(curveTool_0);
                                double extraOffsetDistance3 = GetExtraOffsetDistance(curveTool_0, transitType3);
                                leadInLength = (2.0 * num3) + extraOffsetDistance3;
                            }
                            if (flag6)
                            {
                                BevelCuttingType transitType4 = LeadPoint.GetTransitType(curveTool_0);
                                double extraOffsetDistance4 = GetExtraOffsetDistance(curveTool_0, transitType4);
                                double_ = num3 + extraOffsetDistance4;
                            }
                            if (configuration_0.IsLaserMachine)
                            {
                                ResetValues(ref double_2, ref double_3, ref double_);
                                ResetLeadOut(leadPoint_1);
                            }
                        }
                        double num10 = curveTool_0.CurveParam.GetCurveBisectorAngle();
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num10 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        if (num2 != 0.0 && num != 0.0)
                        {
                            if (flag5)
                            {
                                leadPoint_1.IsLeadInAsArcSelected = false;
                                double num11 = num10;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num11, bool0: true);
                                leadPoint_1.LeadInLength = leadInLength;
                                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                            }
                            else
                            {
                                double num12 = num2 / (Math.PI * 2.0 * num) * 360.0;
                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num10), num, bool0: false);
                                double leadInAngle2 = num10 - num12 + 180.0;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, num, leadInAngle2, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint3;
                                leadPoint_1.LeadInLength = num2;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInAngle = leadInAngle2;
                            }
                        }
                        else if (flag5)
                        {
                            leadPoint_1.IsLeadInAsArcSelected = false;
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (double_3 != 0.0 && double_2 != 0.0)
                        {
                            if (flag6)
                            {
                                leadPoint_1.IsLeadOutAsArcSelected = false;
                                double num13 = num10 - 45.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num13, bool0: true);
                                leadPoint_1.LeadOutLength = double_;
                                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                            }
                            else
                            {
                                double num14 = double_3 / (Math.PI * 2.0 * double_2) * 360.0;
                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num10), double_2, bool0: false);
                                double leadOutAngle2 = num10 + num14 + 180.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, leadOutAngle2, bool0: true);
                                leadPoint_1.LeadOutArcCenterPoint = unitPoint4;
                                leadPoint_1.LeadOutLength = double_3;
                                leadPoint_1.LeadOutRadius = double_2;
                                leadPoint_1.LeadOutAngle = leadOutAngle2;
                            }
                        }
                        else if (flag6)
                        {
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, double_, num, double_2, ref leadPoint_1);
                        if (!flag)
                        {
                            flag = false;
                            bool_2 = true;
                        }
                        if (bool_1 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_2 = true;
                            }
                        }
                        if (flag)
                        {
                            int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                            if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, num10))
                            {
                                flag = true;
                            }
                        }
                        break;
                    }
                case CommonEnums.TryLeadAt.StartPoint:
                case CommonEnums.TryLeadAt.EndPoint:
                case CommonEnums.TryLeadAt.IntersectionPoint:
                default:
                    {
                        if (!(unitPoint_0 != UnitPoint.Empty))
                        {
                            break;
                        }
                        leadPoint_1.LiloPointOnShape = unitPoint_0;
                        bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                        bool flag3 = false;
                        bool flag4 = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                        {
                            flag3 = true;
                        }
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_1))
                        {
                            flag4 = true;
                        }
                        if (!bool_3 && flag2)
                        {
                            num = 3.0 * num3;
                            num2 = (num * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                            double_2 = 3.0 * num3;
                            double_3 = (1.5 * num3) + MExtraOffsetDistance;
                            if (flag3)
                            {
                                BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                                double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                                leadInLength = (2.0 * num3) + extraOffsetDistance;
                            }
                            if (flag4)
                            {
                                BevelCuttingType transitType2 = LeadPoint.GetTransitType(curveTool_1);
                                double extraOffsetDistance2 = GetExtraOffsetDistance(curveTool_1, transitType2);
                                double_ = num3 + extraOffsetDistance2;
                            }
                        }
                        else
                        {
                            if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                            {
                                num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                            }
                            else if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Line)
                            {
                                leadInLength = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                            }
                            if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                            {
                                double_2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                                double_3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                            }
                            else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                            {
                                double_ = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                            }
                        }
                        if (num2 != 0.0 && num != 0.0)
                        {
                            double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                            {
                                num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                            }
                            if (flag3)
                            {
                                leadPoint_1.IsLeadInAsArcSelected = false;
                                double num5 = num4;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num5, bool0: true);
                                leadPoint_1.LeadInLength = leadInLength;
                                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                            }
                            else
                            {
                                double num6 = num2 / (Math.PI * 2.0 * num) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), num, bool0: false);
                                double leadInAngle = num4 - num6 + 180.0;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num, leadInAngle, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint;
                                leadPoint_1.LeadInLength = num2;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInAngle = leadInAngle;
                            }
                        }
                        else if (flag3)
                        {
                            leadPoint_1.IsLeadInAsArcSelected = false;
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_1))
                        {
                        }
                        if (double_3 != 0.0 && double_2 != 0.0)
                        {
                            double num7 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
                            {
                                num7 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
                            }
                            if (flag4)
                            {
                                leadPoint_1.IsLeadOutAsArcSelected = false;
                                double num8 = num7 - 45.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num8, bool0: true);
                                leadPoint_1.LeadOutLength = double_;
                                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                            }
                            else
                            {
                                double num9 = double_3 / (Math.PI * 2.0 * double_2) * 360.0;
                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num7), double_2, bool0: false);
                                double leadOutAngle = num7 + num9 + 180.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, leadOutAngle, bool0: true);
                                leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                                leadPoint_1.LeadOutLength = double_3;
                                leadPoint_1.LeadOutRadius = double_2;
                                leadPoint_1.LeadOutAngle = leadOutAngle;
                            }
                        }
                        else if (flag4)
                        {
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, double_, num, double_2, ref leadPoint_1);
                        if (!flag)
                        {
                            flag = false;
                            bool_2 = true;
                        }
                        if (bool_1 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                                break;
                            }
                            flag = false;
                            bool_2 = true;
                        }
                        break;
                    }
            }
            return flag;
        }

        private static bool TryUpdateOuterCurveLead(CurveTool curveTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_1, ref bool bool_2, bool bool_3, CommonEnums.LeadLocationStrategy leadLocationStrategy_0)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            double double_8 = 0.0;
            if (bool_3)
            {
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                double_3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                double_4 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_5 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_6 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = double_3;
            leadPoint_1.LeadOutRadius = double_5;
            bool flag;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (leadPoint_1.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_1, drawingObjects, ref double_3, ref double_4, ref double_, ref double_7, ref double_5, ref double_6, ref double_2, ref double_8);
            }
            UnitPoint unitPoint = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy_0, curveTool_0);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            if (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero)
            {
                leadPoint_1.LiloPointOnShape = unitPoint;
            }
            bool flag2 = false;
            bool flag3 = false;
            if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
            {
                flag2 = true;
            }
            if (!bool_3 && !leadPoint_1.IsModified)
            {
                double_3 = 3.0 * num;
                double_4 = (double_3 * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                double_5 = 3.0 * num;
                double_6 = (1.5 * num) + MExtraOffsetDistance;
                if (flag2)
                {
                    BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                    double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                    double_ = (2.0 * num) + extraOffsetDistance;
                }
                if (flag3)
                {
                    BevelCuttingType transitType2 = LeadPoint.GetTransitType(curveTool_0);
                    double extraOffsetDistance2 = GetExtraOffsetDistance(curveTool_0, transitType2);
                    double_2 = num + extraOffsetDistance2;
                }
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref double_5, ref double_6, ref double_2);
                    ResetLeadOut(leadPoint_1);
                }
            }
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
            {
                num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            if (double_4 != 0.0 && double_3 != 0.0)
            {
                if (flag2)
                {
                    leadPoint_1.IsLeadInAsArcSelected = false;
                    double num3 = num2;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num3, bool0: true);
                    leadPoint_1.LeadInLength = double_;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                else
                {
                    double num4 = double_4 / (Math.PI * 2.0 * double_3) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num2), double_3, bool0: false);
                    double leadInAngle = num2 - num4 + 180.0;
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        leadInAngle = num2 + num4 + 180.0;
                    }
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_3, leadInAngle, bool0: true);
                    leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                    leadPoint_1.LeadInLength = double_4;
                    leadPoint_1.LeadInRadius = double_3;
                    leadPoint_1.LeadInAngle = leadInAngle;
                }
            }
            else if (flag2)
            {
                leadPoint_1.IsLeadInAsArcSelected = false;
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else
            {
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            if (double_6 != 0.0 && double_5 != 0.0)
            {
                if (flag3)
                {
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    double num5 = num2 - 45.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num5, bool0: true);
                    leadPoint_1.LeadOutLength = double_2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                else
                {
                    double num6 = double_6 / (Math.PI * 2.0 * double_5) * 360.0;
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num2), double_5, bool0: false);
                    double leadOutAngle = num2 + num6 + 180.0;
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        leadOutAngle = num2 - num6 + 180.0;
                    }
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_5, leadOutAngle, bool0: true);
                    leadPoint_1.LeadOutArcCenterPoint = unitPoint3;
                    leadPoint_1.LeadOutLength = double_6;
                    leadPoint_1.LeadOutRadius = double_5;
                    leadPoint_1.LeadOutAngle = leadOutAngle;
                }
            }
            else if (flag3)
            {
                leadPoint_1.IsLeadOutAsArcSelected = false;
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else
            {
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, double_, double_2, double_3, double_5, ref leadPoint_1);
            if (!flag)
            {
                flag = false;
                bool_2 = true;
            }
            if (bool_1 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool_2 = true;
                }
            }
            return flag;
        }

        private static bool TryPlaceOuterCircleLead(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, CommonEnums.LeadLocationStrategy leadLocationStrategy_0)
        {
            double num = 0.0;
            double double_ = 0.0;
            double leadInRadius = 0.0;
            double num2;
            double leadOutRadius = 0.0;
            double num3 = 0.0;
            if (bool_2)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                leadInRadius = 2.0 * num4;
                num2 = (leadInRadius * 2.0 * 3.14 / 2.0) + MExtraOffsetDistance;
                leadOutRadius = 2.0 * num4;
                num3 = (leadOutRadius * 2.0 * 3.14 / 4.0) + MExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref double_, ref leadOutRadius, ref num3);
                    ResetLeadOut(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                num3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
            }
            int num5 = -45;
            int num6 = 45;
            int num7 = 8;
            switch (leadLocationStrategy_0)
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
                    leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num5, bool0: true);
                    if (num2 != 0.0 && leadInRadius != 0.0)
                    {
                        double num9 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        num9 = num5 + 180 - num9;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadInRadius, bool0: false);
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num9, bool0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num2;
                        leadPoint_1.LeadInRadius = leadInRadius;
                        leadPoint_1.LeadInAngle = num9;
                    }
                    else
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    if (num3 != 0.0 && leadOutRadius != 0.0)
                    {
                        double num10 = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        num10 = num5 - 180 + num10;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadOutRadius, bool0: false);
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, num10, bool0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                        leadPoint_1.LeadOutLength = num3;
                        leadPoint_1.LeadOutRadius = leadOutRadius;
                        leadPoint_1.LeadOutAngle = num10;
                    }
                    else
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, double_, leadInRadius, leadOutRadius, ref leadPoint_1);
                    if (!flag)
                    {
                        flag = false;
                        bool_1 = true;
                    }
                    if (bool_0 && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            bool_1 = true;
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
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            double num11 = (num5 + 180.0) % 360.0;
            CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num5, num11)
            {
                Direction = CommonEnums.EArc3PDirection.kCW
            };
            CurveParameter shapeParam = curveParameter;
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
            CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num11, num5)
            {
                Direction = CommonEnums.EArc3PDirection.kCW
            };
            CurveParameter shapeParam2 = curveParameter2;
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint_1, configuration_0);
            return true;
        }

        private static bool TryUpdateOuterCircleLead(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            double num = 0.0;
            double double_ = 0.0;
            double leadInRadius = 0.0;
            double num2;
            double leadOutRadius = 0.0;
            double num3 = 0.0;
            if (bool_2)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                leadInRadius = 2.0 * num4;
                num2 = (leadInRadius * 2.0 * 3.14 / 2.0) + MExtraOffsetDistance;
                leadOutRadius = 2.0 * num4;
                num3 = (leadOutRadius * 2.0 * 3.14 / 4.0) + MExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref double_, ref leadOutRadius, ref num3);
                    ResetLeadOut(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                num3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
            }
            double num5;
            num5 = LineHelper.LineAngle(circleTool_0.CircleParam.CenterPoint, leadPoint_1.LiloPointOnShape);
            if (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero)
            {
                leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num5, bool0: true);
            }
            if (num2 != 0.0 && leadInRadius != 0.0)
            {
                double num6 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                num6 = (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CCW) ? (num5 + 180.0 - num6) : (num5 - 180.0 + num6);
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadInRadius, bool0: false);
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num6, bool0: true);
                leadPoint_1.LeadInArcCenterPoint = unitPoint;
                leadPoint_1.LeadInLength = num2;
                leadPoint_1.LeadInRadius = leadInRadius;
                leadPoint_1.LeadInAngle = num6;
            }
            else
            {
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            if (num3 != 0.0 && leadOutRadius != 0.0)
            {
                double num7 = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                num7 = (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? (num5 + 180.0 - num7) : (num5 - 180.0 + num7);
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadOutRadius, bool0: false);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, num7, bool0: true);
                leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                leadPoint_1.LeadOutLength = num3;
                leadPoint_1.LeadOutRadius = leadOutRadius;
                leadPoint_1.LeadOutAngle = num7;
            }
            else
            {
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, double_, leadInRadius, leadOutRadius, ref leadPoint_1);
            if (!flag)
            {
                flag = false;
                bool_1 = true;
            }
            if (bool_0 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool_1 = true;
                }
            }
            if (flag)
            {
                UpdatePiercingHole(leadPoint_1, configuration_0);
                return true;
            }
            return flag;
        }

        private static bool TryPlaceOuterEllipseLead(EllipseTool ellipseTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            double num = 0.0;
            double double_ = 0.0;
            double leadInRadius = 0.0;
            double num2;
            double leadOutRadius = 0.0;
            double num3 = 0.0;
            if (bool_2)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                leadInRadius = 3.0 * num4;
                num2 = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                leadOutRadius = 3.0 * num4;
                num3 = (1.5 * num4) + MExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref double_, ref leadOutRadius, ref num3);
                    ResetLeadOut(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                num3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
            }

            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool_0);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double num5 = (ellipseTool_0.EllipseParam.XRadius > ellipseTool_0.EllipseParam.YRadius) ? ellipseTool_0.EllipseParam.XRadius : ellipseTool_0.EllipseParam.YRadius;
            num5 += CommonConstants.MMScan;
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
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num5, ellipseTool_0.EllipseParam.CenterPoint, num6);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num7 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num7 != -1)
                        {
                            num7 = (num7 == 0) ? (list.Count - 1) : (num7 - 1);
                            drawObject = list[num7];
                        }
                        leadPoint_1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint unitPoint_ = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint_2 = drawObject.ShapeParam.Points[1];
                        double num8 = LineHelper.LineAngle(unitPoint_, unitPoint_2);
                        if (num2 != 0.0 && leadInRadius != 0.0)
                        {
                            double num9 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num8 + 90.0), leadInRadius, bool0: false);
                            double num10 = LineHelper.LineAngle(unitPoint, leadPoint_1.LiloPointOnShape);
                            double leadInAngle = num10 - num9;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint;
                            leadPoint_1.LeadInLength = num2;
                            leadPoint_1.LeadInRadius = leadInRadius;
                            leadPoint_1.LeadInAngle = leadInAngle;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (leadOutRadius != 0.0 && num3 != 0.0)
                        {
                            double num11 = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num8 + 90.0), leadOutRadius, bool0: false);
                            double num12 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                            double leadOutAngle = num12 + num11;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, leadOutAngle, bool0: true);
                            leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                            leadPoint_1.LeadOutLength = num3;
                            leadPoint_1.LeadOutRadius = leadOutRadius;
                            leadPoint_1.LeadOutAngle = leadOutAngle;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, double_, leadInRadius, leadOutRadius, ref leadPoint_1);
                        if (!flag)
                        {
                            flag = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_1 = true;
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
            List<IDrawObject> list2 = [];
            int num13 = list.IndexOf(ellipsePolyLineAtAngle);
            list2.Add(ellipsePolyLineAtAngle);
            if (num13 != list.Count - 1)
            {
                list2.AddRange(list.Skip(num13 + 1));
            }
            if (num13 > 0)
            {
                list2.AddRange(list.Take(num13));
            }
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint_1, configuration_0);
            return true;
        }

        public static bool GetInnerCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, LeadPoint leadPoint1, IReadOnlyList<CAMShapeTool> list0, Configuration configuration0, Func<bool>? func27, bool bool0, bool bool1, bool bool2 = false)
        {
            bool bool_3 = false;
            ArgumentNullException.ThrowIfNull(leadPoint1);
            ArgumentNullException.ThrowIfNull(configuration0);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
            leadPoint1.IsLeadInAsArcSelected = true;
            leadPoint1.IsLeadOutAsArcSelected = true;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            if ((list_1.Count != 1 || list_1[0].ObjectType != CommonEnums.EShape.Circle) && ShapeHelper.GetShapeDirection(list_1, [CommonEnums.EOperationMode.Loop]) == CommonEnums.EArc3PDirection.kCW)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
            leadPoint1.DrawObjects.Clear();
            leadPoint1.DrawObjects.AddRange(list_1);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
            CommonEnums.EShape eShape_ = ShapeHelper.DetectShapeType(list_1);
            CommonEnums.DrawingObjectCollectionType drawingObjectCollectionType = ShapeHelper.GetCollectionType(list_1, bool_0: true);
            UnitPoint unitPoint_ = ShapeHelper.GetShapeReferencePoint(eShape_, list_1);
            List<IDrawObject> list_2 = [];
            list_2 = drawingObjectCollectionType switch
            {
                CommonEnums.DrawingObjectCollectionType.OnlyLines => CuttingOrderHelper.ArrangeLineObjectsAccordingToWiderAngle(bool0: false, list_1),
                CommonEnums.DrawingObjectCollectionType.OnlyArcs or CommonEnums.DrawingObjectCollectionType.LinesAndArcs => ShapeHelper.HasConvexArc(closeShapeTool, list_1)
                                        ? CuttingOrderHelper.ArrangeDrawingObjectsAccordingToConvexArcOrCurve(closeShapeTool, list_1)
                                        : drawingObjectCollectionType == CommonEnums.DrawingObjectCollectionType.LinesAndArcs
                                            ? CuttingOrderHelper.ArrangeDrawingObjectsAccordingToLongestLine(list_1)
                                            : CuttingOrderHelper.GetBottomRightObjects(closeShapeTool, list_1),
                CommonEnums.DrawingObjectCollectionType.None => CuttingOrderHelper.GetBottomRightObjects(closeShapeTool, list_1),
                _ => CuttingOrderHelper.GetBottomRightObjects(closeShapeTool, list_1),
            };
            list_2 = [.. list_2.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.Marking)];
            if (list_2.IsNullOrEmpty())
            {
                list_2 = list_1;
            }
            int count = list_2.Count;
            int int_0 = 0;
            while (true)
            {
                if (int_0 < count)
                {
                    int int_1 = closeShapeTool2.CloseShapeParam.DrawingObjects.FindIndex(idrawObject_0 => idrawObject_0.Id == list_2[int_0].Id);
                    bool flag = false;
                    switch (drawingObjectCollectionType)
                    {
                        case CommonEnums.DrawingObjectCollectionType.OnlyLines:
                            flag = TryPlaceBevelInnerLineShapeLead(bevelCuttingType0, eShape_, unitPoint_, UnitPoint.Empty, list_1, int_1, closeShapeTool, closeShapeTool2, list0, configuration0, ref leadPoint1, ref bool_3, ref bool0);
                            break;
                        case CommonEnums.DrawingObjectCollectionType.None:
                        case CommonEnums.DrawingObjectCollectionType.OnlyArcs:
                        case CommonEnums.DrawingObjectCollectionType.LinesAndArcs:
                            flag = TryPlaceBevelInnerArcShapeLead(bevelCuttingType0, list_1, int_1, closeShapeTool, closeShapeTool2, list0, configuration0, ref leadPoint1, ref bool0, ref bool_3, bool1);
                            break;
                        default:
                            break;
                    }
                    if (bool2 && flag)
                    {
                        List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint1.DrawObjects, leadPoint1.CuttingDirection, bool2: false, bool3: false);
                        if (list is not null && flag)
                        {
                            leadPoint1.DrawObjects.Clear();
                            leadPoint1.DrawObjects.AddRange(list);
                            flag = TryApplyLeadBevels(leadPoint1);
                        }
                        else
                        {
                            flag = false;
                        }
                        if (!flag)
                        {
                            leadPoint1.DrawObjects.Clear();
                            leadPoint1.DrawObjects.AddRange(list_1);
                            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                        }
                    }
                    if (flag)
                    {
                        break;
                    }
                    if (bool_3 && int_0 == count - 1 && func27 != null)
                    {
                        _ = func27();
                        if (LeadPartCheckState.bool_3)
                        {
                            int_0 = -1;
                            bool0 = false;
                        }
                    }
                    int_0++;
                    continue;
                }
                throw new LeadPointFailedException();
            }
            return true;
        }

        public static bool GetInnerCloseShapeLeadPointForObjects(UpdateLeadPointInput updateLeadPointInput0, LeadPoint leadPoint1, IReadOnlyList<CAMShapeTool> list0, Configuration configuration0, bool bool0, bool bool1)
        {
            bool bool_2 = false;
            ArgumentNullException.ThrowIfNull(leadPoint1);
            ArgumentNullException.ThrowIfNull(configuration0);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
            leadPoint1.IsLeadInAsArcSelected = true;
            leadPoint1.IsLeadOutAsArcSelected = true;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            ArgumentNullException.ThrowIfNull(updateLeadPointInput0);
            Tuple<int, IDrawObject>? tuple = ShapeHelper.FindNearestShapeSegment(list_1, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, 3.0);
            if (tuple == null)
            {
                return false;
            }
            int item = tuple.Item1;
            if (!updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.First().Id.Equals(tuple.Item2.Id, StringComparison.Ordinal))
            {
                _ = list_1.FirstOrDefault(idrawObject_0 => idrawObject_0.Id.Equals(updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.First().Id, StringComparison.Ordinal));
            }
            CommonEnums.EShape eShape_ = ShapeHelper.DetectShapeType(list_1);
            CommonEnums.DrawingObjectCollectionType drawingObjectCollectionType = ShapeHelper.GetCollectionType(list_1, bool_0: true);
            UnitPoint unitPoint_ = ShapeHelper.GetShapeReferencePoint(eShape_, list_1);
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
            leadPoint1.DrawObjects.Clear();
            leadPoint1.DrawObjects.AddRange(list_1);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
            bool flag = false;
            if (drawingObjectCollectionType == CommonEnums.DrawingObjectCollectionType.OnlyLines)
            {
                List<IDrawObject> list = updateLeadPointInput0.RequireOldLeadPoint().DrawObjects.CloneWithSameId();
                if (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection)
                {
                    closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list);
                    leadPoint1.DrawObjects.Clear();
                    leadPoint1.DrawObjects.AddRange(list);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                }
                flag = TryUpdateBevelInnerLineShapeLead(updateLeadPointInput0.BevelType, eShape_, unitPoint_, updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape, (leadPoint1.LeadCuttingDirection.ManualCuttingDirection != leadPoint1.CuttingDirection) ? list : list_1, (leadPoint1.LeadCuttingDirection.ManualCuttingDirection == leadPoint1.CuttingDirection) ? item : 0, closeShapeTool, closeShapeTool2, list0, configuration0, updateLeadPointInput0.RequireOldLeadPoint(), ref leadPoint1, ref bool_2, ref bool0);
            }
            else
            {
                flag = TryUpdateBevelInnerArcShapeLead(updateLeadPointInput0.RequireOldLeadPoint(), updateLeadPointInput0.BevelType, list_1, item, closeShapeTool, closeShapeTool2, list0, configuration0, ref leadPoint1, ref bool0, ref bool_2, bool1);
            }
            if (!flag)
            {
                CloseShapeTool targetCloseShape = updateLeadPointInput0.TargetShape as CloseShapeTool
                    ?? throw new InvalidOperationException();
                flag = MoveLeadInLeadOutPointsWithOriginalShapesV2(leadPoint1, targetCloseShape, closeShapeTool2, ref leadPoint1.LiloPointOnShape, bool0: true, 3.0, null, updateLeadPointInput0);
            }
            MOldLeadPoint = null;
            return flag;
        }

        public static bool GetInnerCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, LeadPoint leadPoint1, LeadPoint? leadPoint2, IReadOnlyList<CAMShapeTool> list0, int int0, UnitPoint unitPoint0, Configuration configuration0, Func<bool>? func27, bool bool0)
        {
            MOldLeadPoint = leadPoint2;
            ArgumentNullException.ThrowIfNull(leadPoint1);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
            leadPoint1.IsLeadInAsArcSelected = true;
            leadPoint1.IsLeadOutAsArcSelected = true;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            if (ShapeHelper.GetDirection(list_1, [CommonEnums.EOperationMode.Loop]) == CommonEnums.EArc3PDirection.kCW)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
            leadPoint1.DrawObjects.Clear();
            leadPoint1.DrawObjects.AddRange(list_1);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
            bool bool_2 = false;
            CommonEnums.EShape eShape_ = ShapeHelper.DetectShapeType(list_1);
            UnitPoint unitPoint_1 = ShapeHelper.GetShapeReferencePoint(eShape_, list_1);
            List<IDrawObject> list = list_1;
            int count = list.Count;
            int num = 0;
            while (true)
            {
                if (num < count)
                {
                    if (TryPlaceBevelInnerLineShapeLead(bevelCuttingType0, eShape_, unitPoint_1, unitPoint0, list_1, int0, closeShapeTool, closeShapeTool2, list0, configuration0, ref leadPoint1, ref bool_2, ref bool0))
                    {
                        break;
                    }
                    if (bool_2 && num == count - 1 && func27 != null)
                    {
                        _ = func27();
                        if (LeadPartCheckState.bool_3)
                        {
                            num = -1;
                            bool0 = false;
                        }
                    }
                    num++;
                    continue;
                }
                throw new LeadPointFailedException();
            }
            return true;
        }

        public static bool IsValidConfigurationForInnnerLeadOutZero(int int0, int int1, int int2, int int3)
        {
            Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
            string text = machineMastersMachineNames[int0];
            string text2;
            if ((text2 = text.ToUpper(System.Globalization.CultureInfo.CurrentCulture)) != null && text2 == "PLASMA")
            {
                Dictionary<int, string> materialMasterByMachineId = MaterialMasterDataProvider.Instance.GetMaterialMasterByMachineId(int0);
                if (materialMasterByMachineId.TryGetValue(int1, out string? value) && (value.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("MILDSTEEL", StringComparison.Ordinal) || value.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("STAINLESSSTEEL", StringComparison.Ordinal) || value.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("ALUMINUM", StringComparison.Ordinal)))
                {
                    Dictionary<int, string> materialTypeNames = MaterialTypeDataProvider.Instance.GetMaterialTypeNames(int1);
                    if (materialTypeNames.TryGetValue(int2, out string? value2) && (value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("30A", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("40A", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("80A", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("45A N2N2", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("45A F5N2", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("80A AIR AIR", StringComparison.Ordinal) || value2.ToUpper(System.Globalization.CultureInfo.CurrentCulture).Equals("80A F5N2", StringComparison.Ordinal)))
                    {
                        MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider = MaterialLeadSettingsDataProvider.Instance;
                        MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingRow = materialLeadSettingsDataProvider.GetMaterialLeadSettingRow(int3);
                        return materialLeadSettingRow != null;
                    }
                }
            }
            return false;
        }

        private static bool TryPlaceBevelInnerArcShapeLead(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            IDrawObject drawObject = list_0[int_0];
            _ = LeadHelper.MaterialThickness;
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType_0);
            double num = leadPoint_1.LeadInRadius;
            double double_ = leadPoint_1.LeadOutRadius;
            double num2 = leadPoint_1.LeadInLength;
            double double_2 = leadPoint_1.LeadOutLength;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            if (!bool_2)
            {
                num = 3.0 * num3;
                num2 = (num * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                leadPoint_1.IsLeadOutAsArcSelected = false;
                double_2 = CommonConstants.MMScan;
                double_ = CommonConstants.MMScan;
                leadPoint_1.LeadInRadius = num;
                leadPoint_1.LeadOutRadius = double_;
                leadPoint_1.LeadInLength = num2;
                leadPoint_1.LeadOutLength = double_2;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref double_2, ref double_);
                    ResetLeadOut(leadPoint_1);
                }
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (IsValidConfigurationForInnnerLeadOutZero(configuration.MachineId, configuration.MaterialId, configuration.MaterialTypeId, configuration.MaterialThicknessId))
            {
                double_2 = 0.0;
                double_ = 0.0;
                leadPoint_1.LeadOutRadius = double_;
                leadPoint_1.LeadOutLength = double_2;
            }
            switch (drawObject)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint_1.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        double num14 = num2 / (Math.PI * 2.0 * num) * 360.0;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num, bool0: false);
                        double num15 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                        if (num2 != 0.0 && num != 0.0)
                        {
                            double num16 = num15 - num14;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num, num16, bool0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (double_2 != 0.0 && double_ != 0.0)
                        {
                            double num17 = double_2 / (Math.PI * 2.0 * double_) * 360.0;
                            double num18 = shapeAngle + num17;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num18, bool0: true);
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        bool flag2;
                        flag2 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool0: true);
                        if (!flag2)
                        {
                            flag2 = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag2)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                            {
                                flag2 = true;
                            }
                            else
                            {
                                flag2 = false;
                                bool_1 = true;
                            }
                        }
                        if (flag2 || int_0 == list_0.Count - 1)
                        {
                            if (flag2)
                            {
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                                LineParameter lineParameter2 = new(leadPoint_1.LiloPointOnShape, lineParameter.EndPoint)
                                {
                                    Bevel = lineParameter.Bevel
                                };
                                LineParameter shapeParam3 = lineParameter2;
                                LineParameter lineParameter3 = new(lineParameter.StartPoint, leadPoint_1.LiloPointOnShape)
                                {
                                    Bevel = lineParameter.Bevel
                                };
                                LineParameter shapeParam4 = lineParameter3;
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam3));
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam4));
                                List<IDrawObject> list = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(int_0 + 1)];
                                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list);
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint_1, configuration_0);
                            }
                            return flag2;
                        }
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        double num19 = curveTool.CurveParam.GetCurveBisectorAngle();
                        UnitPoint arcCenter = curveTool.CurveParam.ArcCenter;
                        leadPoint_1.LiloPointOnShape = arcCenter;
                        bool flag3 = false;
                        if (!closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num19 += 180.0;
                            flag3 = true;
                        }
                        if (!bool_2)
                        {
                            double radius2 = curveTool.CurveParam.Radius;
                            double num20 = radius2 * 2.0;
                            if (configuration_0.IsLaserMachine)
                            {
                                if (num20 <= 3.0 * CommonConstants.MMScan)
                                {
                                    num = radius2 / 2.0;
                                    num2 = Math.PI * 2.0 * num / 2.0;
                                    leadPoint_1.LeadInRadius = num;
                                    leadPoint_1.LeadInLength = num2;
                                }
                            }
                            else if (num20.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                num = num20 / 4.0;
                                num2 = 0.79 * num20;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInLength = num2;
                            }
                        }
                        bool flag4 = true;
                        while (true)
                        {
                            if (num2 == 0.0 || num == 0.0)
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num21 = num2 / (Math.PI * 2.0 * num) * 360.0;
                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num19 + 180.0), num, bool0: false);
                                double num22 = num19 - num21;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, num, num22, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint3;
                            }
                            if (closeShapeTool_1.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead) || !flag4)
                            {
                                break;
                            }
                            num19 += 180.0;
                            flag4 = false;
                        }
                        if (double_2 != 0.0 && double_ != 0.0)
                        {
                            double num23 = double_2 / (Math.PI * 2.0 * double_) * 360.0;
                            double num24 = num19 + 90.0 + num23;
                            if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                            {
                                num24 += 180.0;
                            }
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num24, bool0: true);
                            if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                            {
                                num24 += 180.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num24, bool0: true);
                            }
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        bool flag5;
                        flag5 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool0: true);
                        if (!flag5)
                        {
                            flag5 = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag5)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_1))
                            {
                                flag5 = true;
                            }
                            else
                            {
                                flag5 = false;
                                bool_1 = true;
                            }
                        }
                        if (!flag5 && int_0 != list_0.Count - 1)
                        {
                            break;
                        }
                        if (flag3)
                        {
                        }
                        if (flag5)
                        {
                            num19 = curveTool.CurveParam.GetCurveBisectorAngle();
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                            CurveParameter curveParameter3 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num19, curveTool.CurveParam.EndAngle)
                            {
                                Direction = curveTool.CurveParam.Direction,
                                IsGenerated = curveTool.CurveParam.IsGenerated,
                                IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                IsLastCut = curveTool.CurveParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter curveParameter4 = curveParameter3;
                            double num25 = 0.0;
                            if (curveParameter4.Bevel != null)
                            {
                                num25 = curveParameter4.Bevel.CAxisEndAngle - curveParameter4.SweepAngle;
                                curveParameter4.Bevel.CAxisStartAngle = num25;
                            }
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4));
                            CurveParameter curveParameter5 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, num19)
                            {
                                Direction = curveTool.CurveParam.Direction,
                                IsGenerated = curveTool.CurveParam.IsGenerated,
                                IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                IsLastCut = curveTool.CurveParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter curveParameter6 = curveParameter5;
                            if (curveParameter6.Bevel != null)
                            {
                                curveParameter6.Bevel.CAxisEndAngle = num25;
                            }
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter6));
                            List<IDrawObject> list2 = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(int_0 + 1)];
                            list2.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
                            leadPoint_1.DrawObjects.Clear();
                            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                            UpdatePiercingHole(leadPoint_1, configuration_0);
                        }
                        return flag5;
                    }
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    {
                        EllipseTool ellipseTool = ellipse;
                        List<IDrawObject> list3 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                        list3 = ShapeHelper.ArrangeShapesInContinuousOrder(list3, CommonEnums.EArc3PDirection.kCCW);
                        double num26 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                        num26 += CommonConstants.MMScan;
                        for (int i = -45; i < 360; i += 45)
                        {
                            if (i == -45)
                            {
                                i = 315;
                            }
                            LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list3, num26, ellipseTool.EllipseParam.CenterPoint, i);
                            if (ellipsePolyLineAtAngle == null)
                            {
                                continue;
                            }
                            IDrawObject idrawObject_ = ellipsePolyLineAtAngle;
                            int num27 = list3.IndexOf(ellipsePolyLineAtAngle);
                            if (num27 != -1)
                            {
                                num27 = (num27 == 0) ? (list3.Count - 1) : (num27 - 1);
                                idrawObject_ = list3[num27];
                            }
                            leadPoint_1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                            double num28 = num2 / (Math.PI * 2.0 * num) * 360.0;
                            UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), num, bool0: false);
                            double num29 = LineHelper.LineAngle(unitPoint4, leadPoint_1.LiloPointOnShape);
                            if (num2 != 0.0 && num != 0.0)
                            {
                                double leadInAngle = num29 - num28;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, num, leadInAngle, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint4;
                                leadPoint_1.LeadInLength = num2;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInAngle = leadInAngle;
                            }
                            else
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            if (double_2 != 0.0 && double_ != 0.0)
                            {
                                double num30 = double_2 / (Math.PI * 2.0 * double_) * 360.0;
                                double leadOutAngle = i + 90 + num30;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, leadOutAngle, bool0: true);
                                leadPoint_1.LeadOutLength = double_2;
                                leadPoint_1.LeadOutRadius = double_;
                                leadPoint_1.LeadOutAngle = leadOutAngle;
                            }
                            else
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            bool flag6;
                            flag6 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool0: true);
                            if (!flag6)
                            {
                                flag6 = false;
                                bool_1 = true;
                            }
                            if (bool_0 && flag6)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                                {
                                    flag6 = true;
                                }
                                else
                                {
                                    flag6 = false;
                                    bool_1 = true;
                                }
                            }
                            if (flag6)
                            {
                                List<IDrawObject> list4 = [];
                                int num31 = list3.IndexOf(ellipsePolyLineAtAngle);
                                list4.Add(ellipsePolyLineAtAngle);
                                if (num31 != list3.Count - 1)
                                {
                                    list4.AddRange(list3.Skip(num31 + 1));
                                }
                                if (num31 > 0)
                                {
                                    list4.AddRange(list3.Take(num31));
                                }
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list4);
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint_1, configuration_0);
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
                        if (!bool_2)
                        {
                            double radius = circleParameter.Radius;
                            double num4 = radius * 2.0;
                            if (configuration_0.IsLaserMachine)
                            {
                                if (num4 <= 3.0 * CommonConstants.MMScan)
                                {
                                    num = radius / 2.0;
                                    num2 = Math.PI * 2.0 * num / 2.0;
                                    leadPoint_1.LeadInRadius = num;
                                    leadPoint_1.LeadInLength = num2;
                                }
                            }
                            else if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                num = num4 / 4.0;
                                num2 = 0.79 * num4;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInLength = num2;
                            }
                        }
                        int num5 = 315;
                        int num6 = 45;
                        int num7 = 8;
                        int num8 = 0;
                        while (num8 < num7)
                        {
                            leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num5, bool0: true);
                            if (num2 != 0.0 && num != 0.0)
                            {
                                double num9 = num2 / (Math.PI * 2.0 * num) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5 + 180), num, bool0: false);
                                double num10 = num5 - num9;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num, num10, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint;
                            }
                            else
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            if (double_2 != 0.0 && double_ != 0.0)
                            {
                                double num11 = double_2 / (Math.PI * 2.0 * double_) * 360.0;
                                double num12 = num5 + 90 + num11;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num12, bool0: true);
                            }
                            else
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            bool flag;
                            flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool0: true);
                            if (!flag)
                            {
                                flag = false;
                                bool_1 = true;
                            }
                            if (bool_0 && flag)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                                {
                                    flag = true;
                                }
                                else
                                {
                                    flag = false;
                                    bool_1 = true;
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
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                double num13 = (num5 + 180.0) % 360.0;
                                CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, num5, num13)
                                {
                                    Direction = CommonEnums.EArc3PDirection.kCCW,
                                    IsGenerated = circleParameter.IsGenerated,
                                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                    Bevel = circleParameter.Bevel,
                                    IsLastCut = circleParameter.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter shapeParam = curveParameter;
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                CurveParameter curveParameter2 = new(circleParameter.CenterPoint, circleParameter.Radius, num13, num5)
                                {
                                    Direction = CommonEnums.EArc3PDirection.kCCW,
                                    IsGenerated = circleParameter.IsGenerated,
                                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                    Bevel = circleParameter.Bevel,
                                    IsLastCut = circleParameter.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter shapeParam2 = curveParameter2;
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint_1, configuration_0);
                            }
                            return flag;
                        }
                        break;
                    }
            }
            return false;
        }

        private static bool TryUpdateBevelInnerArcShapeLead(LeadPoint leadPoint_1, BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_2, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            IDrawObject drawObject = list_0[int_0];
            _ = LeadHelper.MaterialThickness;
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType_0);
            double double_ = leadPoint_2.LeadInRadius;
            double double_2 = leadPoint_2.LeadOutRadius;
            double double_3 = leadPoint_2.LeadInLength;
            double double_4 = leadPoint_2.LeadOutLength;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            leadPoint_2.IsLeadInAsArcSelected = true;
            leadPoint_2.IsLeadOutAsArcSelected = false;
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            if (!bool_2 && !leadPoint_1.IsModified)
            {
                double_ = 3.0 * num;
                double_3 = (double_ * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                leadPoint_2.IsLeadOutAsArcSelected = false;
                double_4 = CommonConstants.MMScan;
                double_2 = CommonConstants.MMScan;
                leadPoint_2.LeadInRadius = double_;
                leadPoint_2.LeadOutRadius = double_2;
                leadPoint_2.LeadInLength = double_3;
                leadPoint_2.LeadOutLength = double_4;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref double_4, ref double_2);
                    ResetLeadOut(leadPoint_2);
                }
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (IsValidConfigurationForInnnerLeadOutZero(configuration.MachineId, configuration.MaterialId, configuration.MaterialTypeId, configuration.MaterialThicknessId))
            {
                double_4 = 0.0;
                double_2 = 0.0;
                leadPoint_2.LeadOutRadius = double_2;
                leadPoint_2.LeadOutLength = double_4;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (leadPoint_1.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_2, drawingObjects, ref double_, ref double_3, ref double_5, ref double_6, ref double_2, ref double_4, ref double_4, ref double_7);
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
                            if (leadPoint_2.LiloPointOnShape.IsEmpty || leadPoint_2.LiloPointOnShape.IsNull || leadPoint_2.LiloPointOnShape.IsNaN)
                            {
                                leadPoint_2.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
                            }
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject);
                            double num8 = double_3 / (Math.PI * 2.0 * double_) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), double_, bool0: false);
                            double num9 = LineHelper.LineAngle(unitPoint2, leadPoint_2.LiloPointOnShape);
                            if (double_3 != 0.0 && double_ != 0.0)
                            {
                                double num10 = num9 - num8;
                                if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                {
                                    num10 = num9 + num8;
                                }
                                leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_, num10, bool0: true);
                                leadPoint_2.LeadInArcCenterPoint = unitPoint2;
                            }
                            else
                            {
                                leadPoint_2.LeadInPoint = leadPoint_2.LiloPointOnShape;
                                leadPoint_2.LeadInArcCenterPoint = leadPoint_2.LiloPointOnShape;
                            }
                            double num11;
                            if (double_4 != 0.0 && double_2 != 0.0)
                            {
                                double num12 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                if (leadPoint_2.IsModified && !configuration_0.UseManualLeadInLeadOutSettings)
                                {
                                    LineParameter lineParameter2 = leadPoint_2.RequireLeadOutObject().ShapeParam as LineParameter
                                        ?? throw new InvalidOperationException();
                                    if (lineParameter2.Angle is > 180.0 and < 360.0)
                                    {
                                        if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            double num13 = Math.Abs(lineParameter2.Angle - 270.0);
                                            num11 = lineParameter2.Angle + (num13 * 2.0);
                                        }
                                        else
                                        {
                                            double num14 = Math.Abs(lineParameter2.Angle - 270.0);
                                            num11 = lineParameter2.Angle - (num14 * 2.0);
                                        }
                                    }
                                    else if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                    {
                                        double num15 = Math.Abs(lineParameter2.Angle - 90.0);
                                        num11 = lineParameter2.Angle + (num15 * 2.0);
                                    }
                                    else
                                    {
                                        double num16 = Math.Abs(lineParameter2.Angle - 90.0);
                                        num11 = lineParameter2.Angle - (num16 * 2.0);
                                    }
                                }
                                else
                                {
                                    num11 = shapeAngle2 + num12;
                                    if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                    {
                                        num11 = shapeAngle2 - num12 + 180.0;
                                    }
                                }
                                leadPoint_2.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_2.LiloPointOnShape, double_4, num11, bool0: true);
                            }
                            else
                            {
                                leadPoint_2.LeadOutPoint = leadPoint_2.LiloPointOnShape;
                                leadPoint_2.LeadOutArcCenterPoint = leadPoint_2.LiloPointOnShape;
                            }
                            bool flag2;
                            flag2 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_2, bool0: true);
                            if (!flag2)
                            {
                                flag2 = false;
                                bool_1 = true;
                            }
                            if (bool_0 && flag2)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_2, list_1))
                                {
                                    flag2 = true;
                                }
                                else
                                {
                                    flag2 = false;
                                    bool_1 = true;
                                }
                            }
                            if (flag2 || int_0 == list_0.Count - 1)
                            {
                                if (flag2)
                                {
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                                    LineParameter lineParameter3 = new(leadPoint_2.LiloPointOnShape, lineParameter.EndPoint)
                                    {
                                        Bevel = lineParameter.Bevel
                                    };
                                    LineParameter shapeParam = lineParameter3;
                                    LineParameter lineParameter4 = new(lineParameter.StartPoint, leadPoint_2.LiloPointOnShape)
                                    {
                                        Bevel = lineParameter.Bevel
                                    };
                                    LineParameter shapeParam2 = lineParameter4;
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam));
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam2));
                                    List<IDrawObject> list3 = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(int_0 + 1)];
                                    list3.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list3);
                                    leadPoint_2.DrawObjects.Clear();
                                    leadPoint_2.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                    UpdatePiercingHole(leadPoint_2, configuration_0);
                                }
                                return flag2;
                            }
                            break;
                        }
                    case CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = (CurveTool)drawObject;
                            double num17 = curveTool.CurveParam.GetCurveBisectorAngle();
                            UnitPoint arcCenter = curveTool.CurveParam.ArcCenter;
                            if (leadPoint_2.LiloPointOnShape.IsEmpty || leadPoint_2.LiloPointOnShape.IsNull || leadPoint_2.LiloPointOnShape.IsNaN || leadPoint_2.LiloPointOnShape.IsZero)
                            {
                                leadPoint_2.LiloPointOnShape = arcCenter;
                            }
                            if (!closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                            {
                                num17 += 180.0;
                            }
                            if (!bool_2 && !leadPoint_2.IsModified)
                            {
                                double radius = curveTool.CurveParam.Radius;
                                double num18 = radius * 2.0;
                                if (configuration_0.IsLaserMachine)
                                {
                                    if (num18 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        double_ = radius / 2.0;
                                        double_3 = Math.PI * 2.0 * double_ / 2.0;
                                        leadPoint_2.LeadInRadius = double_;
                                        leadPoint_2.LeadInLength = double_3;
                                    }
                                }
                                else if (num18.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    double_ = num18 / 4.0;
                                    double_3 = 0.79 * num18;
                                    leadPoint_2.LeadInRadius = double_;
                                    leadPoint_2.LeadInLength = double_3;
                                }
                            }
                            bool flag3 = true;
                            while (true)
                            {
                                if (double_3 == 0.0 || double_ == 0.0)
                                {
                                    leadPoint_2.LeadInPoint = leadPoint_2.LiloPointOnShape;
                                    leadPoint_2.LeadInArcCenterPoint = leadPoint_2.LiloPointOnShape;
                                }
                                else
                                {
                                    double num19 = double_3 / (Math.PI * 2.0 * double_) * 360.0;
                                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(num17 + 180.0), double_, bool0: false);
                                    double num20 = num17 - num19;
                                    if (leadPoint_2.LiloPointOnShape.X.AbsoluteEqualsInPrecision(curveTool.CurveParam.StartPoint.X, 0.01) && leadPoint_2.LiloPointOnShape.Y.AbsoluteEqualsInPrecision(curveTool.CurveParam.StartPoint.Y, 0.01))
                                    {
                                        if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                        {
                                            num20 = num17 + num19;
                                        }
                                        leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, double_, num20, bool0: true);
                                    }
                                    else if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                    {
                                        if (closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                                        {
                                            num17 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_2.LiloPointOnShape);
                                        }
                                        unitPoint3 = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(num17 + 180.0), double_, bool0: false);
                                        num20 = num17 + num19;
                                        leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, double_, num20, bool0: true);
                                    }
                                    else
                                    {
                                        if (closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                                        {
                                            num17 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_2.LiloPointOnShape);
                                        }
                                        unitPoint3 = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(num17 + 180.0), double_, bool0: false);
                                        num20 = num17 - num19;
                                        leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, double_, num20, bool0: true);
                                    }
                                    leadPoint_2.LeadInArcCenterPoint = unitPoint3;
                                }
                                if (closeShapeTool_1.IsLeadPointValid(leadPoint_2.LeadInPoint, leadPoint_2.IsOuterLead) || !flag3)
                                {
                                    break;
                                }
                                num17 += 180.0;
                                flag3 = false;
                            }
                            if (double_4 != 0.0 && double_2 != 0.0)
                            {
                                _ = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                double num21 = 1.0 / (Math.PI * 2.0 * double_2) * 360.0;
                                double num22 = num17 + 90.0 + num21;
                                if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                                {
                                    num22 += 180.0;
                                }
                                if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                                {
                                    num22 = num17 - 90.0 - num21;
                                }
                                leadPoint_2.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_2.LiloPointOnShape, double_4, num22, bool0: true);
                                if (!closeShapeTool_0.IsLeadPointValid(leadPoint_2.LeadOutPoint, leadPoint_2.IsOuterLead))
                                {
                                    num22 += 180.0;
                                    leadPoint_2.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_2.LiloPointOnShape, double_4, num22, bool0: true);
                                }
                            }
                            else
                            {
                                leadPoint_2.LeadOutPoint = leadPoint_2.LiloPointOnShape;
                                leadPoint_2.LeadOutArcCenterPoint = leadPoint_2.LiloPointOnShape;
                            }
                            bool flag4;
                            flag4 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_2, bool0: true);
                            if (!flag4)
                            {
                                flag4 = false;
                                bool_1 = true;
                            }
                            if (bool_0 && flag4)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_2, list_1))
                                {
                                    flag4 = true;
                                }
                                else
                                {
                                    flag4 = false;
                                    bool_1 = true;
                                }
                            }
                            if (flag4)
                            {
                                num17 = curveTool.CurveParam.GetCurveBisectorAngle();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                                CurveParameter curveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num17, curveTool.CurveParam.EndAngle)
                                {
                                    Direction = curveTool.CurveParam.Direction,
                                    IsGenerated = curveTool.CurveParam.IsGenerated,
                                    IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                    Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                    IsLastCut = curveTool.CurveParam.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter curveParameter2 = curveParameter;
                                double num23 = 0.0;
                                if (curveParameter2.Bevel != null)
                                {
                                    num23 = curveParameter2.Bevel.CAxisEndAngle - curveParameter2.SweepAngle;
                                    curveParameter2.Bevel.CAxisStartAngle = num23;
                                }
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2));
                                CurveParameter curveParameter3 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, num17)
                                {
                                    Direction = curveTool.CurveParam.Direction,
                                    IsGenerated = curveTool.CurveParam.IsGenerated,
                                    IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                    Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                    IsLastCut = curveTool.CurveParam.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter curveParameter4 = curveParameter3;
                                if (curveParameter4.Bevel != null)
                                {
                                    curveParameter4.Bevel.CAxisEndAngle = num23;
                                }
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4));
                                List<IDrawObject> list4 = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(int_0 + 1)];
                                list4.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list4);
                                leadPoint_2.DrawObjects.Clear();
                                leadPoint_2.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint_2, configuration_0);
                            }
                            return flag4;
                        }
                    case CommonEnums.EShape.Ellipse:
                        {
                            EllipseTool ellipseTool = drawObject as EllipseTool
                                ?? throw new InvalidOperationException();
                            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCCW);
                            double num2 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                            num2 += CommonConstants.MMScan;
                            for (int i = -45; i < 360; i += 45)
                            {
                                if (i == -45)
                                {
                                    i = 315;
                                }
                                LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num2, ellipseTool.EllipseParam.CenterPoint, i);
                                if (ellipsePolyLineAtAngle == null)
                                {
                                    continue;
                                }
                                IDrawObject idrawObject_ = ellipsePolyLineAtAngle;
                                int num3 = list.IndexOf(ellipsePolyLineAtAngle);
                                if (num3 != -1)
                                {
                                    num3 = (num3 == 0) ? (list.Count - 1) : (num3 - 1);
                                    idrawObject_ = list[num3];
                                }
                                leadPoint_2.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                                double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_);
                                double num4 = double_3 / (Math.PI * 2.0 * double_) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_, bool0: false);
                                double num5 = LineHelper.LineAngle(unitPoint, leadPoint_2.LiloPointOnShape);
                                if (double_3 != 0.0 && double_ != 0.0)
                                {
                                    double leadInAngle = num5 - num4;
                                    leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_, leadInAngle, bool0: true);
                                    leadPoint_2.LeadInArcCenterPoint = unitPoint;
                                    leadPoint_2.LeadInLength = double_3;
                                    leadPoint_2.LeadInRadius = double_;
                                    leadPoint_2.LeadInAngle = leadInAngle;
                                }
                                else
                                {
                                    leadPoint_2.LeadInPoint = leadPoint_2.LiloPointOnShape;
                                    leadPoint_2.LeadInArcCenterPoint = leadPoint_2.LiloPointOnShape;
                                }
                                if (double_4 != 0.0 && double_2 != 0.0)
                                {
                                    double num6 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                    double leadOutAngle = i + 90 + num6;
                                    leadPoint_2.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_2.LiloPointOnShape, double_4, leadOutAngle, bool0: true);
                                    leadPoint_2.LeadOutLength = double_4;
                                    leadPoint_2.LeadOutRadius = double_2;
                                    leadPoint_2.LeadOutAngle = leadOutAngle;
                                }
                                else
                                {
                                    leadPoint_2.LeadOutPoint = leadPoint_2.LiloPointOnShape;
                                    leadPoint_2.LeadOutArcCenterPoint = leadPoint_2.LiloPointOnShape;
                                }
                                bool flag;
                                flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_2, bool0: true);
                                if (!flag)
                                {
                                    flag = false;
                                    bool_1 = true;
                                }
                                if (bool_0 && flag)
                                {
                                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_2, list_1))
                                    {
                                        flag = true;
                                    }
                                    else
                                    {
                                        flag = false;
                                        bool_1 = true;
                                    }
                                }
                                if (flag)
                                {
                                    List<IDrawObject> list2 = [];
                                    int num7 = list.IndexOf(ellipsePolyLineAtAngle);
                                    list2.Add(ellipsePolyLineAtAngle);
                                    if (num7 != list.Count - 1)
                                    {
                                        list2.AddRange(list.Skip(num7 + 1));
                                    }
                                    if (num7 > 0)
                                    {
                                        list2.AddRange(list.Take(num7));
                                    }
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
                                    leadPoint_2.DrawObjects.Clear();
                                    leadPoint_2.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                    UpdatePiercingHole(leadPoint_2, configuration_0);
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
            if (!bool_2)
            {
                double radius2 = circleParameter.Radius;
                double num24 = radius2 * 2.0;
                if (configuration_0.IsLaserMachine)
                {
                    if (num24 <= 3.0 * CommonConstants.MMScan)
                    {
                        double_ = radius2 / 2.0;
                        double_3 = Math.PI * 2.0 * double_ / 2.0;
                        leadPoint_2.LeadInRadius = double_;
                        leadPoint_2.LeadInLength = double_3;
                    }
                }
                else if (num24.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    double_ = num24 / 4.0;
                    double_3 = 0.79 * num24;
                    leadPoint_2.LeadInRadius = double_;
                    leadPoint_2.LeadInLength = double_3;
                }
            }
            double num25 = 315.0;
            if (double_3 != 0.0 && double_ != 0.0)
            {
                num25 = LineHelper.LineAngle(circleParameter.CenterPoint, leadPoint_2.LiloPointOnShape);
                double num26 = double_3 / (Math.PI * 2.0 * double_) * 360.0;
                if (leadPoint_2.LiloPointOnShape.IsEmpty || leadPoint_2.LiloPointOnShape.IsNull || leadPoint_2.LiloPointOnShape.IsNaN)
                {
                    leadPoint_2.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num25, bool0: true);
                }
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(num25 + 180.0), double_, bool0: false);
                double num27 = num25 - num26;
                if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    num27 = num25 + num26;
                }
                leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_, num27, bool0: true);
                leadPoint_2.LeadInArcCenterPoint = unitPoint4;
            }
            else
            {
                leadPoint_2.LeadInPoint = leadPoint_2.LiloPointOnShape;
                leadPoint_2.LeadInArcCenterPoint = leadPoint_2.LiloPointOnShape;
            }
            if (double_4 != 0.0 && double_2 != 0.0)
            {
                double num28 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                double num29 = num25 + 90.0 + num28;
                if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                {
                    num29 = num25 - 90.0 - num28;
                }
                leadPoint_2.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_2.LiloPointOnShape, double_4, num29, bool0: true);
            }
            else
            {
                leadPoint_2.LeadOutPoint = leadPoint_2.LiloPointOnShape;
                leadPoint_2.LeadOutArcCenterPoint = leadPoint_2.LiloPointOnShape;
            }
            bool flag5;
            flag5 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_2, bool0: true);
            if (!flag5)
            {
                flag5 = false;
                bool_1 = true;
            }
            if (bool_0 && flag5)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_2, list_1))
                {
                    flag5 = true;
                }
                else
                {
                    flag5 = false;
                    bool_1 = true;
                }
            }
            if (!flag5)
            {
                return flag5;
            }
            if (flag5)
            {
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                double num30 = (num25 + 180.0) % 360.0;
                CurveParameter curveParameter5 = new(circleParameter.CenterPoint, circleParameter.Radius, num25, num30)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW,
                    IsGenerated = circleParameter.IsGenerated,
                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                    Bevel = circleParameter.Bevel,
                    IsLastCut = circleParameter.IsLastCut,
                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter shapeParam3 = curveParameter5;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam3));
                CurveParameter curveParameter6 = new(circleParameter.CenterPoint, circleParameter.Radius, num30, num25)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW,
                    IsGenerated = circleParameter.IsGenerated,
                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                    Bevel = circleParameter.Bevel,
                    IsLastCut = circleParameter.IsLastCut,
                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter shapeParam4 = curveParameter6;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam4));
                leadPoint_2.DrawObjects.Clear();
                leadPoint_2.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                UpdatePiercingHole(leadPoint_2, configuration_0);
            }
            if (num25 == 315.0)
            {
            }
            return flag5;
        }

        public static void GetInnerLeadInRadiusAndLengthForSmallCurvyObject(bool bool0, IDrawObject idrawObject0, ref double double2, ref double double3)
        {
            if (bool0 && idrawObject0 != null && (idrawObject0.ObjectType == CommonEnums.EShape.Circle || idrawObject0.ObjectType == CommonEnums.EShape.Arc || idrawObject0.ObjectType == CommonEnums.EShape.Curve))
            {
                double num = 0.0;
                if (idrawObject0.ObjectType == CommonEnums.EShape.Circle)
                {
                    num = ((CircleTool)idrawObject0).CircleParam.Radius;
                }
                else if (idrawObject0.ObjectType == CommonEnums.EShape.Arc)
                {
                    num = ((ArcTool)idrawObject0).ArcParam.Radius;
                }
                else if (idrawObject0.ObjectType == CommonEnums.EShape.Curve)
                {
                    num = ((CurveTool)idrawObject0).CurveParam.Radius;
                }
                double num2 = num * 2.0;
                if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    double2 = num2 / 4.0;
                    double3 = 0.79 * num2;
                }
            }
        }

        internal static bool TryPlaceCommonCutInnerLeads(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            return TryPlaceCommonCutInnerLeadsByShapeType(bevelCuttingType_0, list_0, int_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
        }

        internal static bool TryPlaceAlternativeCommonCutInnerLeads(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, bool bool_1)
        {
            if (configuration_0.UseManualLeadInLeadOutSettings)
            {
                return ManualLeadStrategyHelper.TryPlaceLeadsAtShapeStart(list_0, int_0, closeShapeTool_0, closeShapeTool_1, ref leadPoint_1);
            }
            IDrawObject drawObject = list_0[int_0];
            _ = LeadHelper.MaterialThickness;
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType_0);
            _ = leadPoint_1.LeadInRadius;
            _ = leadPoint_1.LeadOutRadius;
            _ = leadPoint_1.LeadInLength;
            _ = leadPoint_1.LeadOutLength;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            double num = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            double leadInRadius = 3.0 * num;
            double leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            double leadOutLength = CommonConstants.MMScan;
            double leadOutRadius = CommonConstants.MMScan;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            leadPoint_1.LeadInLength = leadInLength;
            leadPoint_1.LeadOutLength = leadOutLength;
            if (configuration_0.IsLaserMachine)
            {
                ResetValues(ref leadOutLength, ref leadOutRadius);
                ResetLeadOut(leadPoint_1);
            }
            switch (drawObject)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint_1.LiloPointOnShape = lineParameter.StartPoint;
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        double num12 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                        double num13 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double num14 = num13 - num12;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadInRadius, num14, bool0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double num15 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double num16 = shapeAngle + num15;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadOutLength, num16, bool0: true);
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        bool flag2 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool0: true);
                        if (bool_0 && flag2)
                        {
                            flag2 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1);
                        }
                        if (flag2 || int_0 == list_0.Count - 1)
                        {
                            if (flag2)
                            {
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint_1, configuration_0);
                            }
                            return flag2;
                        }
                        break;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        double num17 = curveTool.CurveParam.StartAngle;
                        UnitPoint startPoint = curveTool.CurveParam.StartPoint;
                        leadPoint_1.LiloPointOnShape = startPoint;
                        bool flag3 = false;
                        if (!closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num17 += 180.0;
                            flag3 = true;
                        }
                        if (!bool_1)
                        {
                            double radius2 = curveTool.CurveParam.Radius;
                            double num18 = radius2 * 2.0;
                            if (configuration_0.IsLaserMachine)
                            {
                                if (num18 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint_1.LeadInRadius = leadInRadius;
                                    leadPoint_1.LeadInLength = leadInLength;
                                }
                            }
                            else if (num18.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num18 / 4.0;
                                leadInLength = 0.79 * num18;
                                leadPoint_1.LeadInRadius = leadInRadius;
                                leadPoint_1.LeadInLength = leadInLength;
                            }
                        }
                        bool flag4 = true;
                        while (true)
                        {
                            if (leadInLength == 0.0 || leadInRadius == 0.0)
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num19 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num17 + 180.0), leadInRadius, bool0: false);
                                double num20 = num17 - num19;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, leadInRadius, num20, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint3;
                            }
                            if (closeShapeTool_1.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead) || !flag4)
                            {
                                break;
                            }
                            num17 += 180.0;
                            flag4 = false;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double num21 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double num22 = num17 + 90.0 + num21;
                            if (curveTool.CurveParam.Direction == CommonEnums.EArc3PDirection.kCW)
                            {
                                num22 += 180.0;
                            }
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadOutLength, num22, bool0: true);
                            if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                            {
                                num22 += 180.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadOutLength, num22, bool0: true);
                            }
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        bool flag5 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool0: true);
                        if (bool_0 && flag5)
                        {
                            flag5 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1);
                        }
                        if (flag5 || int_0 == list_0.Count - 1)
                        {
                            if (flag3)
                            {
                            }
                            if (flag5)
                            {
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint_1, configuration_0);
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
                        double num23 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                        num23 += CommonConstants.MMScan;
                        for (int i = -45; i < 360; i += 45)
                        {
                            if (i == -45)
                            {
                                i = 315;
                            }
                            LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num23, ellipseTool.EllipseParam.CenterPoint, i);
                            if (ellipsePolyLineAtAngle == null)
                            {
                                continue;
                            }
                            IDrawObject idrawObject_ = ellipsePolyLineAtAngle;
                            int num24 = list.IndexOf(ellipsePolyLineAtAngle);
                            if (num24 != -1)
                            {
                                num24 = (num24 == 0) ? (list.Count - 1) : (num24 - 1);
                                idrawObject_ = list[num24];
                            }
                            leadPoint_1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                            double num25 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadInRadius, bool0: false);
                            double num26 = LineHelper.LineAngle(unitPoint4, leadPoint_1.LiloPointOnShape);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double leadInAngle = num26 - num25;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, leadInRadius, leadInAngle, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint4;
                                leadPoint_1.LeadInLength = leadInLength;
                                leadPoint_1.LeadInRadius = leadInRadius;
                                leadPoint_1.LeadInAngle = leadInAngle;
                            }
                            else
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double num27 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double leadOutAngle = i + 90 + num27;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadOutLength, leadOutAngle, bool0: true);
                                leadPoint_1.LeadOutLength = leadOutLength;
                                leadPoint_1.LeadOutRadius = leadOutRadius;
                                leadPoint_1.LeadOutAngle = leadOutAngle;
                            }
                            else
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            bool flag6 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool0: true);
                            if (bool_0 && flag6)
                            {
                                flag6 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1);
                            }
                            if (flag6)
                            {
                                List<IDrawObject> list2 = [];
                                int num28 = list.IndexOf(ellipsePolyLineAtAngle);
                                list2.Add(ellipsePolyLineAtAngle);
                                if (num28 != list.Count - 1)
                                {
                                    list2.AddRange(list.Skip(num28 + 1));
                                }
                                if (num28 > 0)
                                {
                                    list2.AddRange(list.Take(num28));
                                }
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint_1, configuration_0);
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
                        if (!bool_1)
                        {
                            double radius = circleParameter.Radius;
                            double num2 = radius * 2.0;
                            if (configuration_0.IsLaserMachine)
                            {
                                if (num2 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint_1.LeadInRadius = leadInRadius;
                                    leadPoint_1.LeadInLength = leadInLength;
                                }
                            }
                            else if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num2 / 4.0;
                                leadInLength = 0.79 * num2;
                                leadPoint_1.LeadInRadius = leadInRadius;
                                leadPoint_1.LeadInLength = leadInLength;
                            }
                        }
                        int num3 = 315;
                        int num4 = 45;
                        int num5 = 8;
                        int num6 = 0;
                        while (num6 < num5)
                        {
                            leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num3, bool0: true);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double num7 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num3 + 180), leadInRadius, bool0: false);
                                double num8 = num3 - num7;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num8, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint;
                            }
                            else
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double num9 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double num10 = num3 + 90 + num9;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadOutLength, num10, bool0: true);
                            }
                            else
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            bool flag = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool0: true);
                            if (bool_0 && flag)
                            {
                                flag = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1);
                            }
                            if (!flag)
                            {
                                num3 += num4;
                                num6++;
                                continue;
                            }
                            if (flag)
                            {
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                double num11 = (num3 + 180.0) % 360.0;
                                CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, num3, num11)
                                {
                                    Direction = CommonEnums.EArc3PDirection.kCCW,
                                    IsGenerated = circleParameter.IsGenerated,
                                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                    Bevel = circleParameter.Bevel,
                                    IsLastCut = circleParameter.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter shapeParam = curveParameter;
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                                CurveParameter curveParameter2 = new(circleParameter.CenterPoint, circleParameter.Radius, num11, num3)
                                {
                                    Direction = CommonEnums.EArc3PDirection.kCCW,
                                    IsGenerated = circleParameter.IsGenerated,
                                    IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                    Bevel = circleParameter.Bevel,
                                    IsLastCut = circleParameter.IsLastCut,
                                    CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                                };
                                CurveParameter shapeParam2 = curveParameter2;
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                UpdatePiercingHole(leadPoint_1, configuration_0);
                            }
                            return flag;
                        }
                        break;
                    }
            }
            return false;
        }

        private static bool TryPlaceBevelInnerLineShapeLead(BevelCuttingType bevelCuttingType_0, CommonEnums.EShape eShape_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            IDrawObject? idrawObject_ = list_0.FirstOrDefault(drawObject10 => !drawObject10.ShapeParam.IsGeneratedObject() && drawObject10.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[nextIndex];
            double camCorrectCountourTolerance = CommonConstants.CamCorrectCountourTolerance;
            bool flag = false;
            bool flag2 = false;
            if (unitPoint_1.IsEmpty)
            {
                unitPoint_1 = ShapeHelper.GetStartPoint(drawObject2);
            }
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    if (unitPoint_1.IsConnected(((drawObject.ShapeParam as CurveParameter)
                        ?? throw new InvalidOperationException()).EndPoint, camCorrectCountourTolerance))
                    {
                        flag = true;
                    }
                    break;
                case CommonEnums.EShape.Line:
                    if (unitPoint_1.IsConnected(((drawObject.ShapeParam as LineParameter)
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
                IDrawObject drawObject4 = drawObject2;
                drawObject2 = drawObject3;
                drawObject = drawObject4;
                unitPoint_1 = ShapeHelper.GetStartPoint(drawObject2);
            }
            bool bool_2 = false;
            if (eShape_0 is CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle)
            {
                bool_2 = list_0.Exists(idrawObject_2 => ShapeHelper.GetShapeLength(idrawObject_2).LessOrEqualsInPrecision4(20.0 * CommonConstants.MMScan));
            }
            IDrawObject? drawObject5 = null;
            IDrawObject? drawObject6 = null;
            IDrawObject? drawObject7 = null;
            if (drawObject2.ObjectType == CommonEnums.EShape.Line && drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                drawObject5 = drawObject2;
                drawObject6 = drawObject;
            }
            else if (drawObject2.ObjectType == CommonEnums.EShape.Line && drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    IDrawObject drawObject8 = GetPreviousObject(drawObject, list_0);
                    if (drawObject8.ObjectType == CommonEnums.EShape.Line)
                    {
                        drawObject5 = drawObject2;
                        drawObject6 = drawObject8;
                        drawObject7 = drawObject;
                    }
                }
            }
            else if (drawObject2.ObjectType == CommonEnums.EShape.Curve && drawObject.ObjectType == CommonEnums.EShape.Line && drawObject2.ShapeParam.IsGeneratedObject())
            {
                IDrawObject drawObject9 = GetNextObject(drawObject2, list_0);
                if (drawObject9.ObjectType == CommonEnums.EShape.Line)
                {
                    drawObject5 = drawObject9;
                    drawObject6 = drawObject;
                    drawObject7 = drawObject2;
                }
            }
            if (drawObject5 != null && drawObject6 != null)
            {
                LineTool lineTool0 = drawObject5 as LineTool ?? throw new InvalidOperationException();
                LineTool lineTool1 = drawObject6 as LineTool ?? throw new InvalidOperationException();
                CurveTool? curveTool = drawObject7 is null
                    ? null
                    : drawObject7 as CurveTool;
                bool flag3 = false;
                if (eShape_0 == CommonEnums.EShape.IrregularShape)
                {
                    flag3 = (drawObject7 != null) ? LineHelper.GetAngleBetweenLines(bool0: false, bool1: true, lineTool0, lineTool1).GreaterThanInPrecision(180.0, 1) : LineHelper.GetAngleBetweenLines(bool0: false, bool1: true, unitPoint_1, lineTool0, lineTool1).GreaterThanInPrecision(180.0, 1);
                }
                flag2 = (!flag3) ? TryPlaceBevelInnerLineLineLead(bool_2, unitPoint_0, lineTool0, lineTool1, curveTool, unitPoint_1, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, drawObject7 != null, ref bool_0, ref bool_1) : TryPlaceBevelInnerReflexCornerLead(lineTool0, lineTool1, curveTool, unitPoint_1, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, drawObject7 != null, ref bool_1, ref bool_0);
                if (flag2 && drawObject2.ObjectType != CommonEnums.EShape.Circle)
                {
                    int num = -1;
                    num = (!closeShapeTool_1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject3) : closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                    List<IDrawObject> list = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(num)];
                    list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num));
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(list);
                }
                if (flag2)
                {
                    if (!TryApplyLeadBevels(leadPoint_1))
                    {
                        return false;
                    }
                    UpdatePiercingHole(leadPoint_1, configuration_0);
                }
                return flag2;
            }
            return false;
        }

        private static bool TryUpdateBevelInnerLineShapeLead(BevelCuttingType bevelCuttingType_0, CommonEnums.EShape eShape_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_1, Configuration configuration_0, LeadPoint leadPoint_1, ref LeadPoint leadPoint_2, ref bool bool_0, ref bool bool_1)
        {
            IDrawObject? idrawObject_ = list_0.FirstOrDefault(drawObject8 => !drawObject8.ShapeParam.IsGeneratedObject() && drawObject8.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject item = list_0[nextIndex];
            bool flag = false;
            if (MOldLeadPoint == null && leadPoint_1.IsModified)
            {
                MOldLeadPoint = leadPoint_1;
            }
            if (unitPoint_1.IsEmpty)
            {
                unitPoint_1 = ShapeHelper.GetStartPoint(drawObject2);
            }
            bool bool_2 = false;
            if (eShape_0 is CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle)
            {
                bool_2 = list_0.Exists(idrawObject_2 => ShapeHelper.GetShapeLength(idrawObject_2).LessOrEqualsInPrecision4(20.0 * CommonConstants.MMScan));
            }
            IDrawObject? drawObject3 = null;
            IDrawObject? drawObject4 = null;
            IDrawObject? drawObject5 = null;
            if (drawObject2.ObjectType == CommonEnums.EShape.Line && drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                drawObject3 = drawObject2;
                drawObject4 = drawObject;
            }
            else if (drawObject2.ObjectType == CommonEnums.EShape.Line && drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    IDrawObject drawObject6 = GetPreviousObject(drawObject, list_0);
                    if (drawObject6.ObjectType == CommonEnums.EShape.Line)
                    {
                        drawObject3 = drawObject2;
                        drawObject4 = drawObject6;
                        drawObject5 = drawObject;
                    }
                }
            }
            else if (drawObject2.ObjectType == CommonEnums.EShape.Curve && drawObject.ObjectType == CommonEnums.EShape.Line && drawObject2.ShapeParam.IsGeneratedObject())
            {
                IDrawObject drawObject7 = GetNextObject(drawObject2, list_0);
                if (drawObject7.ObjectType == CommonEnums.EShape.Line)
                {
                    drawObject3 = drawObject7;
                    drawObject4 = drawObject;
                    drawObject5 = drawObject2;
                }
            }
            if (drawObject3 != null && drawObject4 != null)
            {
                LineTool lineTool0 = drawObject3 as LineTool ?? throw new InvalidOperationException();
                LineTool lineTool1 = drawObject4 as LineTool ?? throw new InvalidOperationException();
                CurveTool? curveTool = drawObject5 is null
                    ? null
                    : drawObject5 as CurveTool;
                bool flag2 = false;
                if (eShape_0 == CommonEnums.EShape.IrregularShape)
                {
                    flag2 = (drawObject5 != null) ? LineHelper.GetAngleBetweenLines(bool0: false, bool1: true, lineTool0, lineTool1).GreaterThanInPrecision(180.0, 1) : LineHelper.GetAngleBetweenLines(bool0: false, bool1: true, unitPoint_1, lineTool0, lineTool1).GreaterThanInPrecision(180.0, 1);
                }
                flag = (!flag2) ? TryPlaceBevelInnerLineLineLead(bool_2, unitPoint_0, lineTool0, lineTool1, curveTool, unitPoint_1, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_2, drawObject5 != null, ref bool_0, ref bool_1) : TryUpdateBevelInnerReflexCornerLead(lineTool0, lineTool1, curveTool, unitPoint_1, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_2, drawObject5 != null, ref bool_1, ref bool_0);
                if (flag && drawObject2.ObjectType != CommonEnums.EShape.Circle)
                {
                    int num = -1;
                    num = (!closeShapeTool_1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(item) : closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                    List<IDrawObject> list = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(num)];
                    list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num));
                    leadPoint_2.DrawObjects.Clear();
                    leadPoint_2.DrawObjects.AddRange(list);
                }
                if (flag)
                {
                    if (!TryApplyLeadBevels(leadPoint_2))
                    {
                        return false;
                    }
                    UpdatePiercingHole(leadPoint_2, configuration_0);
                }
                return flag;
            }
            return false;
        }

        private static bool TryPlaceBevelInnerLineLineLead(bool bool_0, UnitPoint unitPoint_0, LineTool lineTool_0, LineTool lineTool_1, CurveTool? curveTool_0, UnitPoint unitPoint_1, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_1, ref bool bool_2, ref bool bool_3)
        {
            double num;
            double double_ = 0.0;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_1)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_1 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_1 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_1;
                if (TryCopyModifiedState(leadPoint_1, MOldLeadPoint))
                {
                    num = (!bool_0) ? LeadFormulas.Smethod_0(configuration_0) : PointHelper.Distance(leadPoint_1.LiloPointOnShape, unitPoint_0);
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref double_);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                }
                double num2;
                if (bool_0)
                {
                    num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, unitPoint_0);
                }
                else
                {
                    double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool_1, lineTool_0, unitPoint_1);
                    num2 = lineTool_0.LineParam.Angle + (angleBetweenLines / 2.0);
                }
                double num3 = num2 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num2, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num3, bool0: true);
                leadPoint_1.LeadOutLength = double_;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_3 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_3 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_1)
                {
                    ArgumentNullException.ThrowIfNull(curveTool_0);
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceBevelInnerReflexCornerLead(LineTool lineTool_0, LineTool lineTool_1, CurveTool? curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double double_ = 0.0;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (TryCopyModifiedState(leadPoint_1, MOldLeadPoint))
                {
                    num = LeadFormulas.Smethod_0(configuration_0);
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref double_);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                }
                double num2;
                double num3;
                LineTool lineTool = (LineTool)lineTool_1.Clone();
                LineTool lineTool2 = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num4 = num2 + 180.0;
                double num5 = num3 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num4, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num5, bool0: true);
                leadPoint_1.LeadOutLength = double_;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    ArgumentNullException.ThrowIfNull(curveTool_0);
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateBevelInnerReflexCornerLead(LineTool lineTool_0, LineTool lineTool_1, CurveTool? curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double double_ = 0.0;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (TryCopyModifiedState(leadPoint_1, MOldLeadPoint))
                {
                    num = LeadFormulas.Smethod_0(configuration_0);
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref double_);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                }
                double num2;
                double num3;
                LineTool lineTool = (LineTool)lineTool_1.Clone();
                LineTool lineTool2 = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num4 = num2 + 180.0;
                double num5 = num3 + 180.0;
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                {
                    num4 = num3 + 180.0;
                    num5 = num2 + 180.0;
                }
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num4, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num5, bool0: true);
                leadPoint_1.LeadOutLength = double_;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    ArgumentNullException.ThrowIfNull(curveTool_0);
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceCommonCutInnerLeadsByShapeType(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            if (int_0 < 0 || int_0 >= list_0.Count)
            {
                return false;
            }

            IDrawObject? idrawObject_ = list_0.FirstOrDefault(drawObject9 => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag2 = false;
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
            if (drawObject2.ObjectType != CommonEnums.EShape.Circle)
            {
                if (!IsShapeEndpointAt(checkStart: false, connectionTolerance, startPoint, drawObject))
                {
                    IDrawObject drawObject4 = drawObject2;
                    drawObject2 = drawObject3;
                    drawObject = drawObject4;
                    startPoint = ShapeHelper.GetStartPoint(drawObject2);
                }
            }
            switch (drawObject2)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    switch (drawObject)
                    {
                        case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                            {
                                bool flag4 = true;
                                if (drawObject2.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject7 = GetNextObject(drawObject2, list_0);
                                    if (drawObject7 is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceCommonCutInnerLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject8 = GetPreviousObject(drawObject, list_0);
                                    if (drawObject8 is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceCommonCutInnerCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = TryPlaceCommonCutInnerCurveCurveLead(curve, curve2, startPoint, closeShapeTool_0, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            {
                                bool flag4 = true;
                                if (drawObject2.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject6 = GetNextObject(drawObject2, list_0);
                                    if (drawObject6 is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceCommonCutInnerLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                    if (drawObject6 is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceCommonCutInnerCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = TryPlaceCommonCutInnerCurveLineLead(curve, previousEdgeLine, null, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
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
                                    IDrawObject drawObject5 = GetPreviousObject(drawObject, list_0);
                                    if (drawObject5 is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = TryPlaceCommonCutInnerLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (drawObject5 is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = TryPlaceCommonCutInnerLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                }
                                if (flag3)
                                {
                                    flag2 = TryPlaceCommonCutInnerLineCurveLead(leadEdgeLine, curve3, null, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            flag2 = TryPlaceCommonCutInnerLineLineLead(leadEdgeLine, previousEdgeLine, null, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                            break;
                        default:
                            break;
                    }
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    flag2 = TryPlaceCommonCutInnerCircleLead(circle, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    flag2 = TryPlaceCommonCutInnerEllipseLead(ellipse, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
                    break;
                default:
                    break;
            }
            if (flag2 && drawObject2.ObjectType != CommonEnums.EShape.Circle)
            {
                int num = -1;
                num = (!closeShapeTool_1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject3) : closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(num)];
                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
            }
            if (flag2)
            {
                if (!TryApplyLeadBevels(leadPoint_1))
                {
                    return false;
                }
                UpdatePiercingHole(leadPoint_1, configuration_0);
            }
            return flag2;
        }

        private static bool TryPlaceCommonCutInnerLineLineLead(LineTool lineTool_0, LineTool lineTool_1, CurveTool? curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double num2 = 0.0;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (TryCopyModifiedState(leadPoint_1, MOldLeadPoint))
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.LineLine, LeadFormulas.Smethod1(configuration_0, bool_0: false), MExtraOffsetDistance, lineTool_0, lineTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadOut.Length;
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref num2);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num3;
                double num4;
                LineTool lineTool = (LineTool)lineTool_1.Clone();
                LineTool lineTool2 = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num5 = num3 + 180.0;
                double num6 = num4 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_0 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    double curveBisectorAngle = transition.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref transition, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceCommonCutInnerLineCurveLead(LineTool lineTool_0, CurveTool curveTool_0, CurveTool? curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double double_ = 0.0;
            double leadInRadius = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                double num2 = LeadFormulas.Smethod1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.LineArc, num2, MExtraOffsetDistance, lineTool_0, curveTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    double_2 = leadFormulaOutput.LeadOut.Radius;
                    double_3 = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        double_ = num2 + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref double_2, ref double_3, ref double_);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        double_2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                        double_3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        double_ = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                }

                _ = (LineTool)lineTool_0.Clone();
                double num3;
                double num4;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                num4 = num3 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num4, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                if (double_3 != 0.0 && double_2 != 0.0)
                {
                    double num5 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        double num6 = num5 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num6, bool0: true);
                        leadPoint_1.LeadOutLength = double_;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        double num7 = double_3 / (Math.PI * 2.0 * double_2) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5 + 180.0), double_2, bool0: false);
                        double leadOutAngle = num5 + num7;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, leadOutAngle, bool0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint;
                        leadPoint_1.LeadOutLength = double_3;
                        leadPoint_1.LeadOutRadius = double_2;
                        leadPoint_1.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    double_2 = 0.0;
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_1 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceCommonCutInnerCurveLineLead(CurveTool curveTool_0, LineTool lineTool_0, CurveTool? curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double leadInLength = 0.0;
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double double_ = 0.0;
            leadPoint_1.LeadInRadius = num2;
            leadPoint_1.LeadOutRadius = double_;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcLine, num4, MExtraOffsetDistance, curveTool_0, lineTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num3 = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadIn.Radius;
                    num = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = (2.0 * num4) + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref num, ref double_);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        num3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    }
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double num6;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num3 != 0.0 && num2 != 0.0)
                {
                    double num7 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num7 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        double num8 = num7;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num8, bool0: true);
                        leadPoint_1.LeadInLength = leadInLength;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        double num9 = num3 / (Math.PI * 2.0 * num2) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 180.0), num2, bool0: false);
                        double leadInAngle = num7 - num9;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, leadInAngle, bool0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num3;
                        leadPoint_1.LeadInRadius = num2;
                        leadPoint_1.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadInAsArcSelected = false;
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                num6 = num5 + 180.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool0: true);
                leadPoint_1.LeadOutLength = num;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_1 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceCommonCutInnerCurveCurveLead(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInLength = 0.0;
            double double_ = 0.0;
            double num = 0.0;
            double num2 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            leadPoint_1.LeadInRadius = num;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: false);
                bool flag3 = false;
                bool flag4 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_1))
                {
                    flag4 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcArc, num3, MExtraOffsetDistance, curveTool_0, curveTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Radius;
                    num2 = leadFormulaOutput.LeadIn.Length;
                    double_2 = leadFormulaOutput.LeadOut.Radius;
                    double_3 = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = (2.0 * num3) + extraOffsetDistance;
                    }
                    if (flag4)
                    {
                        BevelCuttingType transitType2 = LeadPoint.GetTransitType(curveTool_1);
                        double extraOffsetDistance2 = GetExtraOffsetDistance(curveTool_1, transitType2);
                        double_ = num3 + extraOffsetDistance2;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref double_2, ref double_3, ref double_);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    }
                    else if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    }
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        double_2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                        double_3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        double_ = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                }
                if (num2 != 0.0 && num != 0.0)
                {
                    double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        double num5 = num4;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num5, bool0: true);
                        leadPoint_1.LeadInLength = leadInLength;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        double num6 = num2 / (Math.PI * 2.0 * num) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180.0), num, bool0: false);
                        double leadInAngle = num4 - num6;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num, leadInAngle, bool0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num2;
                        leadPoint_1.LeadInRadius = num;
                        leadPoint_1.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadInAsArcSelected = false;
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_1))
                {
                }
                if (double_3 != 0.0 && double_2 != 0.0)
                {
                    double num7 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
                    {
                        num7 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
                    }
                    if (flag4)
                    {
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        double num8 = num7 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num8, bool0: true);
                        leadPoint_1.LeadOutLength = double_;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        double num9 = double_3 / (Math.PI * 2.0 * double_2) * 360.0;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 180.0), double_2, bool0: false);
                        double leadOutAngle = num7 + num9;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, leadOutAngle, bool0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                        leadPoint_1.LeadOutLength = double_3;
                        leadPoint_1.LeadOutRadius = double_2;
                        leadPoint_1.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag4)
                {
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_1 = true;
                }
                if (bool_0 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_1 = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceCommonCutInnerCircleLead(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double num2 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double double_ = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            if (flag2)
            {
                LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.Circle, double_, MExtraOffsetDistance, circleTool_0, null, bool_2: false, configuration_0.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                num = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                num2 = leadFormulaOutput.LeadOut.Length;
                CircleParameter circleParameter = (CircleParameter)circleTool_0.ShapeParam;
                double num3 = circleParameter.Radius * 2.0;
                if (configuration_0.IsLaserMachine && num3 <= 3.0 * CommonConstants.MMScan)
                {
                    leadInRadius = circleParameter.Radius / 2.0;
                    num = Math.PI * 2.0 * leadInRadius / 2.0;
                }
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref num2, ref leadOutRadius);
                    ResetLeadOut(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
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
                    leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, bool0: true);
                    if (num != 0.0 && leadInRadius != 0.0)
                    {
                        double num8 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        num8 = num4 - num8;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180), leadInRadius, bool0: false);
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num8, bool0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInRadius = leadInRadius;
                        leadPoint_1.LeadInAngle = num8;
                    }
                    else
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    if (num2 != 0.0 && leadOutRadius != 0.0)
                    {
                        double num9 = num2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        num9 = num4 + num9;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180), leadOutRadius, bool0: false);
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, num9, bool0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutRadius = leadOutRadius;
                        leadPoint_1.LeadOutAngle = num9;
                    }
                    else
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                    if (!flag)
                    {
                        flag = false;
                        bool_1 = true;
                    }
                    if (bool_0 && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            bool_1 = true;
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
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            double num10 = (num4 + 180.0) % 360.0;
            CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num10)
            {
                Direction = CommonEnums.EArc3PDirection.kCCW,
                IsGenerated = circleTool_0.CircleParam.IsGenerated,
                IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal,
                Bevel = circleTool_0.CircleParam.Bevel,
                IsLastCut = circleTool_0.CircleParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            CurveParameter shapeParam = curveParameter;
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
            CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num10, num4)
            {
                Direction = CommonEnums.EArc3PDirection.kCCW,
                IsGenerated = circleTool_0.CircleParam.IsGenerated,
                IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal,
                Bevel = circleTool_0.CircleParam.Bevel,
                IsLastCut = circleTool_0.CircleParam.IsLastCut,
                CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
            };
            CurveParameter shapeParam2 = curveParameter2;
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint_1, configuration_0);
            return true;
        }

        private static bool TryPlaceCommonCutInnerEllipseLead(EllipseTool ellipseTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double num2 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double double_ = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            if (flag2)
            {
                LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.Ellipse, double_, MExtraOffsetDistance, ellipseTool_0, null, bool_2: false, configuration_0.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                num = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                num2 = leadFormulaOutput.LeadOut.Length;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref leadOutRadius, ref num2);
                    ResetLeadOut(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
            }

            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool_0);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double num3 = (ellipseTool_0.EllipseParam.XRadius > ellipseTool_0.EllipseParam.YRadius) ? ellipseTool_0.EllipseParam.XRadius : ellipseTool_0.EllipseParam.YRadius;
            num3 += CommonConstants.MMScan;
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
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num3, ellipseTool_0.EllipseParam.CenterPoint, num4);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num5 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num5 != -1)
                        {
                            num5 = (num5 == 0) ? (list.Count - 1) : (num5 - 1);
                            drawObject = list[num5];
                        }
                        leadPoint_1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint unitPoint_ = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint_2 = drawObject.ShapeParam.Points[1];
                        double num6 = LineHelper.LineAngle(unitPoint_, unitPoint_2);
                        if (num != 0.0 && leadInRadius != 0.0)
                        {
                            double num7 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadInRadius, bool0: false);
                            double num8 = LineHelper.LineAngle(unitPoint, leadPoint_1.LiloPointOnShape);
                            double leadInAngle = num8 - num7;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint;
                            leadPoint_1.LeadInLength = num;
                            leadPoint_1.LeadInRadius = leadInRadius;
                            leadPoint_1.LeadInAngle = leadInAngle;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (leadOutRadius != 0.0 && num2 != 0.0)
                        {
                            double num9 = num2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadOutRadius, bool0: false);
                            double num10 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                            double leadOutAngle = num10 + num9;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, leadOutAngle, bool0: true);
                            leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                            leadPoint_1.LeadOutLength = num2;
                            leadPoint_1.LeadOutRadius = leadOutRadius;
                            leadPoint_1.LeadOutAngle = leadOutAngle;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                        if (!flag)
                        {
                            flag = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_1 = true;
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
            List<IDrawObject> list2 = [];
            int num11 = list.IndexOf(ellipsePolyLineAtAngle);
            list2.Add(ellipsePolyLineAtAngle);
            if (num11 != list.Count - 1)
            {
                list2.AddRange(list.Skip(num11 + 1));
            }
            if (num11 > 0)
            {
                list2.AddRange(list.Take(num11));
            }
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint_1, configuration_0);
            return true;
        }

        internal static bool TryCopyModifiedState(LeadPoint leadPoint_1, LeadPoint? leadPoint_2)
        {
            if (leadPoint_2 == null)
            {
                return true;
            }
            if (!leadPoint_2.IsModified)
            {
                return true;
            }
            if (leadPoint_1.IsLeadInAsArcSelected == leadPoint_2.IsLeadInAsArcSelected && leadPoint_1.IsLeadOutAsArcSelected == leadPoint_2.IsLeadOutAsArcSelected)
            {
                leadPoint_1.IsModified = leadPoint_2.IsModified;
                return false;
            }
            return true;
        }

        private static IDrawObject GetPreviousObject(IDrawObject idrawObject_0, IReadOnlyList<IDrawObject> list_0)
        {
            int num = -1;
            for (int i = 0; i < list_0.Count; i++)
            {
                if (EqualityComparer<IDrawObject>.Default.Equals(list_0[i], idrawObject_0))
                {
                    num = i;
                    break;
                }
            }
            int index = (num == 0) ? (list_0.Count - 1) : (num - 1);
            return list_0[index];
        }

        private static IDrawObject GetNextObject(IDrawObject idrawObject_0, IReadOnlyList<IDrawObject> list_0)
        {
            int num = -1;
            for (int i = 0; i < list_0.Count; i++)
            {
                if (EqualityComparer<IDrawObject>.Default.Equals(list_0[i], idrawObject_0))
                {
                    num = i;
                    break;
                }
            }
            int index = (num != list_0.Count - 1) ? (num + 1) : 0;
            return list_0[index];
        }

        private static bool TryStartContourAtCornerArc(ref CloseShapeTool closeShapeTool_0, ref CurveTool curveTool_0, ref LeadPoint leadPoint_1, int int_0, int int_1, double double_2)
        {
            List<IDrawObject> edges = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (int_0 < 0 || int_0 >= edges.Count || !ReferenceEquals(edges[int_0], curveTool_0))
            {
                return false;
            }

            if (curveTool_0.CurveParam.IsGeneratedObject() && LeadValidationHelper.IsValidForSharpCornerLeadGeneration(closeShapeTool_0, int_0, int_1))
            {
                int num = (int_0 - 1) % int_1;
                int index = (int_0 + 1) % int_1;
                if (num < 0)
                {
                    num += int_1;
                }
                if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is LineTool lineTool && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is LineTool lineTool2)
                {
                    UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool, lineTool2, bool0: true, bool1: true);
                    UnitPoint unitPoint2 = UnitPoint.Empty;
                    if (!unitPoint.IsEqual(UnitPoint.Empty))
                    {
                        unitPoint2 = unitPoint - leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LiloPointOnShape = unitPoint;
                    }
                    SaveEdgeEndpoints(lineTool, lineTool2);
                    if (PointHelper.Distance(lineTool.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                    if (int_0 != 0)
                    {
                        List<IDrawObject> collection = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(num + 1).Select(idrawObject_0 =>
                        {
                            IDrawObject drawObject = idrawObject_0.Clone();
                            drawObject.Id = idrawObject_0.Id;
                            return drawObject;
                        })];
                        closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
                        closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
                        leadPoint_1.DrawObjects.Clear();
                        leadPoint_1.DrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                    }
                    bool isLeadInAsArcSelected = leadPoint_1.IsLeadInAsArcSelected;
                    bool isLeadOutAsArcSelected = leadPoint_1.IsLeadOutAsArcSelected;
                    if (!unitPoint2.IsEqual(UnitPoint.Empty))
                    {
                        if (isLeadInAsArcSelected)
                        {
                            leadPoint_1.LeadInPoint += unitPoint2;
                            leadPoint_1.LeadInArcCenterPoint += unitPoint2;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint += unitPoint2;
                        }
                        if (isLeadOutAsArcSelected)
                        {
                            leadPoint_1.LeadOutPoint += unitPoint2;
                            leadPoint_1.LeadOutArcCenterPoint += unitPoint2;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint += unitPoint2;
                        }
                    }
                    return true;
                }
                return false;
            }
            List<IDrawObject> list;
            if (IsAwayFromArcStart(curveTool_0, leadPoint_1.LiloPointOnShape))
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                if (!leadPoint_1.IsLiloPointOnShapeDifferent)
                {
                    double_2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                }
                CurveParameter curveParameter = new(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, double_2, curveTool_0.CurveParam.EndAngle)
                {
                    Direction = curveTool_0.CurveParam.Direction,
                    IsGenerated = curveTool_0.CurveParam.IsGenerated,
                    IsConvertedToNormal = curveTool_0.CurveParam.IsConvertedToNormal,
                    Bevel = BevelShapeHelper.CloneBevelParameters(curveTool_0.CurveParam.Bevel),
                    IsLastCut = curveTool_0.CurveParam.IsLastCut,
                    CutEdgeNotCutEdgeInfo = curveTool_0.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter curveParameter2 = curveParameter;
                double num2 = 0.0;
                if (curveParameter2.Bevel != null)
                {
                    num2 = curveParameter2.Bevel.CAxisEndAngle - curveParameter2.SweepAngle;
                    curveParameter2.Bevel.CAxisStartAngle = num2;
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter2));
                CurveParameter curveParameter3 = new(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, curveTool_0.CurveParam.StartAngle, double_2)
                {
                    Direction = curveTool_0.CurveParam.Direction,
                    IsGenerated = curveTool_0.CurveParam.IsGenerated,
                    IsConvertedToNormal = curveTool_0.CurveParam.IsConvertedToNormal,
                    Bevel = curveTool_0.CurveParam.Bevel,
                    IsLastCut = curveTool_0.CurveParam.IsLastCut,
                    CutEdgeNotCutEdgeInfo = curveTool_0.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter curveParameter4 = curveParameter3;
                if (curveParameter4.Bevel != null)
                {
                    curveParameter4.Bevel.CAxisEndAngle = num2;
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4));
                list = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Skip(int_0 + 1)];
                list.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
                return true;
            }
            list = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Skip(int_0)];
            list.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(int_0));
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(list);
            return true;
        }

        private static bool TryStartContourAtTransitionArc(ref CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_1, int int_0, int int_1)
        {
            List<IDrawObject> edges = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (int_1 < 3 || int_1 > edges.Count || int_0 < 0 || int_0 >= int_1 ||
                edges[int_0] is not CurveTool transition || !transition.CurveParam.IsGeneratedObject())
            {
                return false;
            }

            int num = (int_0 - 1) % int_1;
            int index = (int_0 + 1) % int_1;
            if (num < 0)
            {
                num += int_1;
            }
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is LineTool lineTool && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is CurveTool curveTool)
            {
                SaveEdgeEndpoints(lineTool, curveTool);
                if (PointHelper.Distance(lineTool.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    curveTool.CurveParam.StartPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    curveTool.CurveParam.EndPoint = leadPoint_1.LiloPointOnShape;
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                if (int_0 != 0)
                {
                    List<IDrawObject> collection = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(num + 1).Select(idrawObject_0 =>
                    {
                        IDrawObject drawObject = idrawObject_0.Clone();
                        drawObject.Id = idrawObject_0.Id;
                        return drawObject;
                    })];
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                }
                return true;
            }
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is CurveTool curveTool2 && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is LineTool lineTool2)
            {
                SaveEdgeEndpoints(curveTool2, lineTool2);
                if (PointHelper.Distance(lineTool2.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool2.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    curveTool2.CurveParam.StartPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    curveTool2.CurveParam.EndPoint = leadPoint_1.LiloPointOnShape;
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                if (int_0 != 0)
                {
                    List<IDrawObject> collection2 = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(num + 1).Select(idrawObject_0 =>
                    {
                        IDrawObject drawObject = idrawObject_0.Clone();
                        drawObject.Id = idrawObject_0.Id;
                        return drawObject;
                    })];
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection2);
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                }
                return true;
            }
            return false;
        }

        private static bool IsAwayFromArcStart(CurveTool curveTool_0, UnitPoint unitPoint_0)
        {
            return PointHelper.Distance(curveTool_0.CurveParam.StartPoint, unitPoint_0).RoundToThreePrecision() != 0.0 && PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_0).RoundToThreePrecision() != 0.0;
        }

        public static double GetExtraOffsetDistance(IDrawObject? idrawObject0, BevelCuttingType bevelCuttingType0)
        {
            double result = 0.0;
            if (idrawObject0 != null && idrawObject0.ShapeParam.Bevel != null)
            {
                switch (bevelCuttingType0)
                {
                    case BevelCuttingType.Side:
                        {
                            BevelCuttingType transitType = LeadPoint.GetTransitType(idrawObject0);
                            if (transitType != BevelCuttingType.Side)
                            {
                                result = GetExtraOffsetDistance(idrawObject0, transitType);
                            }
                            break;
                        }
                    case BevelCuttingType.Top:
                        result = idrawObject0.ShapeParam.Bevel.TopOffsetValue * (1.15 * CommonConstants.MMScan);
                        break;
                    case BevelCuttingType.Bottom:
                        result = idrawObject0.ShapeParam.Bevel.BottomOffsetValue * (1.15 * CommonConstants.MMScan);
                        break;
                    default:
                        break;
                }
                return result;
            }
            return result;
        }

        private static bool TryPlaceBevelOuterLeads(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3)
        {
            if (int_0 < 0 || int_0 >= list_0.Count)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject? idrawObject_ = list_0.FirstOrDefault(drawObject9 => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int index = (int_0 == 0) ? (list_0.Count - 1) : (int_0 - 1);
            int index2 = (int_0 != list_0.Count - 1) ? (int_0 + 1) : 0;
            IDrawObject drawObject = list_0[index];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[index2];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag2 = false;
            bool flag3 = true;
            if (drawObject2 is CurveTool { ObjectType: CommonEnums.EShape.Curve } selectedCurve &&
                !selectedCurve.ShapeParam.IsGeneratedObject() && unitPoint_0.EqualsInPrecision4(selectedCurve.CurveParam.ArcCenter))
            {
                flag3 = false;
            }
            if (bool_3)
            {
                flag3 = false;
            }
            if (drawObject2.ObjectType != CommonEnums.EShape.Circle && flag3)
            {
                if (!IsShapeEndpointAt(checkStart: false, connectionTolerance, unitPoint_0, drawObject))
                {
                    IDrawObject drawObject4 = drawObject2;
                    drawObject2 = drawObject3;
                    drawObject = drawObject4;
                    unitPoint_0 = ShapeHelper.GetStartPoint(drawObject2);
                }
            }
            if (flag3)
            {
                switch (drawObject2)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    bool flag5 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject7 = GetNextObject(drawObject2, list_0);
                                        if (drawObject7 is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TryPlaceBevelOuterLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject8 = GetPreviousObject(drawObject, list_0);
                                        if (drawObject8 is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TryPlaceBevelOuterCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (flag5)
                                    {
                                        flag2 = TryPlaceBevelOuterCurveCurveLead(curve, curve2, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_3, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                {
                                    bool flag5 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject6 = GetNextObject(drawObject2, list_0);
                                        if (drawObject6 is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TryPlaceBevelOuterLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                        if (drawObject6 is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TryPlaceBevelOuterCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (flag5)
                                    {
                                        flag2 = TryPlaceBevelOuterCurveLineLead(curve, previousEdgeLine, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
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
                                        IDrawObject drawObject5 = GetPreviousObject(drawObject, list_0);
                                        if (drawObject5 is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            flag4 = false;
                                            if (!(flag2 = TryPlaceBevelOuterLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                        if (drawObject5 is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                        {
                                            flag4 = false;
                                            if (!(flag2 = TryPlaceBevelOuterLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        flag2 = TryPlaceBevelOuterLineCurveLead(leadEdgeLine, curve3, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = TryPlaceBevelOuterLineLineLead(leadEdgeLine, previousEdgeLine, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        flag2 = TryPlaceBevelOuterCircleLead(circle, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        flag2 = TryPlaceBevelOuterEllipseLead(ellipse, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    default:
                        break;
                }
            }
            else if (drawObject2 is CurveTool singleCurve)
            {
                flag2 = TryPlaceBevelOuterCurveCurveLead(singleCurve, singleCurve, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2);
            }
            if (flag2 && drawObject2.ObjectType != CommonEnums.EShape.Circle)
            {
                int count = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(count)];
                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(count));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
            }
            if (flag2)
            {
                UpdatePiercingHole(leadPoint_1, configuration);
            }
            return flag2;
        }

        private static bool TryMoveBevelOuterLeads(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3)
        {
            if (int_0 < 0 || int_0 >= list_0.Count)
            {
                return false;
            }

            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject? idrawObject_ = list_0.FirstOrDefault(drawObject9 => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int index = (int_0 == 0) ? (list_0.Count - 1) : (int_0 - 1);
            int index2 = (int_0 != list_0.Count - 1) ? (int_0 + 1) : 0;
            IDrawObject drawObject = list_0[index];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[index2];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag2 = false;
            bool flag3 = true;
            if (drawObject2 is CurveTool { ObjectType: CommonEnums.EShape.Curve } selectedCurve &&
                !selectedCurve.ShapeParam.IsGeneratedObject() && unitPoint_0.EqualsInPrecision4(selectedCurve.CurveParam.ArcCenter))
            {
                flag3 = false;
            }
            if (bool_3)
            {
                flag3 = false;
            }
            if (drawObject2.ObjectType != CommonEnums.EShape.Circle && flag3)
            {
                if (!IsShapeEndpointAt(checkStart: false, connectionTolerance, unitPoint_0, drawObject))
                {
                    IDrawObject drawObject4 = drawObject2;
                    drawObject2 = drawObject3;
                    drawObject = drawObject4;
                    unitPoint_0 = ShapeHelper.GetStartPoint(drawObject2);
                }
            }
            if (flag3)
            {
                switch (drawObject2)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        switch (drawObject)
                        {
                            case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                                {
                                    bool flag5 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject7 = GetNextObject(drawObject2, list_0);
                                        if (drawObject7 is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TryPlaceBevelOuterLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject8 = GetPreviousObject(drawObject, list_0);
                                        if (drawObject8 is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TryPlaceBevelOuterCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (flag5)
                                    {
                                        flag2 = TryPlaceBevelOuterCurveCurveLead(curve, curve2, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_3, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                {
                                    bool flag5 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject6 = GetNextObject(drawObject2, list_0);
                                        if (drawObject6 is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TryMoveBevelOuterLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                        if (drawObject6 is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = TryPlaceBevelOuterCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (flag5)
                                    {
                                        flag2 = TryPlaceBevelOuterCurveLineLead(curve, previousEdgeLine, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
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
                                        IDrawObject drawObject5 = GetPreviousObject(drawObject, list_0);
                                        if (drawObject5 is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                        {
                                            flag4 = false;
                                            if (!(flag2 = TryMoveBevelOuterLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                        if (drawObject5 is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                        {
                                            flag4 = false;
                                            if (!(flag2 = TryPlaceBevelOuterLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        flag2 = TryPlaceBevelOuterLineCurveLead(leadEdgeLine, curve3, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                            case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                                flag2 = TryMoveBevelOuterLineLineLead(leadEdgeLine, previousEdgeLine, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                break;
                            default:
                                break;
                        }
                        break;
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        flag2 = TryPlaceBevelOuterCircleLead(circle, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        flag2 = TryPlaceBevelOuterEllipseLead(ellipse, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    default:
                        break;
                }
            }
            else if (drawObject2 is CurveTool singleCurve)
            {
                flag2 = TryPlaceBevelOuterCurveCurveLead(singleCurve, singleCurve, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2);
            }
            if (flag2 && drawObject2.ObjectType != CommonEnums.EShape.Circle)
            {
                int count = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(count)];
                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(count));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
            }
            if (flag2)
            {
                UpdatePiercingHole(leadPoint_1, configuration);
            }
            return flag2;
        }

        private static bool TryPlaceBevelOuterLineLineLead(LineTool lineTool_0, LineTool lineTool_1, CurveTool? curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2;
            double num3 = 0.0;
            double double_2 = 0.0;
            if (bool_3)
            {
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref double_2, ref double_3);
                    ResetLeadOut(leadPoint_1);
                }
            }
            leadPoint_1.LeadInRadius = num3;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                    num = (2.0 * num4) + MExtraOffsetDistance;
                    num2 = num4 + MExtraOffsetDistance;
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double num6;
                LineTool lineTool = (LineTool)lineTool_1.Clone();
                LineTool lineTool2 = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num7 = num5 + 180.0;
                double num8 = num6 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_2, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_0 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    double curveBisectorAngle = transition.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref transition, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryMoveBevelOuterLineLineLead(LineTool lineTool_0, LineTool lineTool_1, CurveTool? curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2;
            double num3 = 0.0;
            double double_2 = 0.0;
            if (bool_3)
            {
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref double_2, ref double_3);
                    ResetLeadOut(leadPoint_1);
                }
            }
            leadPoint_1.LeadInRadius = num3;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                    num = (2.0 * num4) + MExtraOffsetDistance;
                    num2 = num4 + MExtraOffsetDistance;
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double num6;
                LineTool lineTool = (LineTool)lineTool_1.Clone();
                LineTool lineTool2 = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num7 = num5 + 90.0;
                double num8 = num6 + 180.0 + 45.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_2, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_0 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    double curveBisectorAngle = transition.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref transition, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateBevelOuterLineLineLead(LineTool lineTool_0, LineTool lineTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2;
            double num3 = 0.0;
            double double_2 = 0.0;
            if (bool_3)
            {
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref double_2, ref double_3);
                    ResetLeadOut(leadPoint_1);
                }
            }
            leadPoint_1.LeadInRadius = num3;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                    num = (2.0 * num4) + MExtraOffsetDistance;
                    num2 = num4 + MExtraOffsetDistance;
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double num6;
                LineTool lineTool = (LineTool)lineTool_1.Clone();
                LineTool lineTool2 = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num7 = num5 + 90.0;
                double num8 = num6 + 180.0 + 45.0;
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    num7 = num5 - 90.0;
                    num8 = num6 + 180.0 - 45.0;
                }
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_2, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceBevelOuterLineCurveLead(LineTool lineTool_0, CurveTool curveTool_0, CurveTool? curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                    num = (2.0 * num3) + MExtraOffsetDistance;
                    num2 = num3 + MExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref num2);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }

                _ = (LineTool)lineTool_0.Clone();
                double num4;
                double num5;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    num5 = num4 + 180.0;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                    leadPoint_1.LeadInLength = num;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                }
                if (num2 == 0.0)
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num7 = num6 - 45.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_1 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateBevelOuterLineCurveLead(LineTool lineTool_0, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                    num = (2.0 * num3) + MExtraOffsetDistance;
                    num2 = num3 + MExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref num2);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }

                _ = (LineTool)lineTool_0.Clone();
                double num4;
                double num5;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    num5 = num4 + 180.0;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                    leadPoint_1.LeadInLength = num;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                }
                if (num2 == 0.0)
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double num7 = num6;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool0: true);
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double num8 = num6 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool0: true);
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceBevelOuterCurveLineLead(CurveTool curveTool_0, LineTool lineTool_0, CurveTool? curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                if (!bool_3 && flag2)
                {
                    num = (2.0 * num3) + MExtraOffsetDistance;
                    num2 = num3 + MExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref num2);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num4;
                double num5;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num7 = num6;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool0: true);
                    leadPoint_1.LeadInLength = num;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    num5 = num4 + 180.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num5, bool0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1, num3);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_1 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateBevelOuterCurveLineLead(CurveTool curveTool_0, LineTool lineTool_0, CurveTool? curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                if (!bool_3 && flag2)
                {
                    num = (2.0 * num3) + MExtraOffsetDistance;
                    num2 = num3 + MExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref num2);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num4;
                double num5;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
                    {
                        double num7 = num6;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool0: true);
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double num8 = num6 - 45.0;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num8, bool0: true);
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                    }
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    num5 = num4 + 180.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num5, bool0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1, num3);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_1 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceBevelOuterCurveCurveLead(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (!bool_0)
            {
                if (unitPoint_0 != UnitPoint.Empty)
                {
                    leadPoint_1.LiloPointOnShape = unitPoint_0;
                    bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                    if (!bool_3 && flag2)
                    {
                        num = (2.0 * num3) + MExtraOffsetDistance;
                        num2 = num3 + MExtraOffsetDistance;
                        if (configuration_0.IsLaserMachine)
                        {
                            ResetValues(ref num2, ref double_3, ref double_4);
                            ResetLeadOut(leadPoint_1);
                        }
                    }
                    else
                    {
                        num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                    if (num == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double num5 = num4;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    if (num2 == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num6 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
                        {
                            num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
                        }
                        double num7 = num6 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool0: true);
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                    if (!flag)
                    {
                        flag = false;
                        bool_2 = true;
                    }
                    if (bool_1 && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            bool_2 = true;
                        }
                    }
                }
            }
            else
            {
                leadPoint_1.LiloPointOnShape = curveTool_0.CurveParam.ArcCenter;
                if (!bool_3)
                {
                    num = (2.0 * num3) + MExtraOffsetDistance;
                    num2 = num3 + MExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref num2, ref double_3, ref double_4);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num8 = curveTool_0.CurveParam.GetCurveBisectorAngle();
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                {
                    num8 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num9 = num8;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num9, bool0: true);
                    leadPoint_1.LeadInLength = num;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                if (num2 == 0.0)
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num10 = num8 - 45.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num10, bool0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, num8))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateBevelOuterCurveLead(CurveTool curveTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            bool flag;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero)
            {
                leadPoint_1.LiloPointOnShape = curveTool_0.CurveParam.ArcCenter;
            }
            if (!bool_3)
            {
                num = (2.0 * num3) + MExtraOffsetDistance;
                num2 = num3 + MExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref num2, ref double_3, ref double_4);
                    ResetLeadOut(leadPoint_1);
                }
            }
            else
            {
                num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
            }
            double num4 = curveTool_0.CurveParam.GetCurveBisectorAngle();
            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
            {
                num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            if (num == 0.0)
            {
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                double num5 = num4;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
            }
            else
            {
                double num6 = num4 - 45.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool0: true);
                leadPoint_1.LeadInLength = num2;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
            }
            if (num2 == 0.0)
            {
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                double num7 = num4 - 45.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
            }
            else
            {
                double num8 = num4;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LeadOutPoint, leadPoint_1.LiloPointOnShape);
            }
            flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
            if (!flag)
            {
                flag = false;
                bool_2 = true;
            }
            if (bool_1 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool_2 = true;
                }
            }
            return flag;
        }

        private static bool TryPlaceBevelOuterCircleLead(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                num = (2.0 * num3) + MExtraOffsetDistance;
                num2 = num3 + MExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref num2);
                }
            }
            else
            {
                num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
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
                    leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, bool0: true);
                    if (num == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        int num8 = num4;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num8, bool0: true);
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    if (num2 == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num9 = num4 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num9, bool0: true);
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                    if (!flag)
                    {
                        flag = false;
                        bool_1 = true;
                    }
                    if (bool_0 && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            bool_1 = true;
                        }
                    }
                    if (flag)
                    {
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                        double num10 = (num4 + 180.0) % 360.0;
                        CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num10)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCW,
                            Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.ShapeParam.Bevel)
                        };
                        CurveParameter shapeParam = curveParameter;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                        CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num10, num4)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCW,
                            Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.ShapeParam.Bevel)
                        };
                        CurveParameter shapeParam2 = curveParameter2;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                        leadPoint_1.DrawObjects.Clear();
                        leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                        if (flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, leadPoint_1.Type, bool2: true, bool3: false, bool4: false))
                        {
                            break;
                        }
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                        num4 += num5;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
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
            UpdatePiercingHole(leadPoint_1, configuration_0);
            return true;
        }

        private static bool TryUpdateBevelOuterCircleLead(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                num = (2.0 * num3) + MExtraOffsetDistance;
                num2 = num3 + MExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref num2);
                }
            }
            else
            {
                num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
            }
            double num4;
            num4 = LineHelper.LineAngle(circleTool_0.CircleParam.CenterPoint, leadPoint_1.LiloPointOnShape);
            if (num == 0.0)
            {
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else
            {
                double num5 = num4;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
            }
            if (num2 == 0.0)
            {
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CW)
            {
                double num6 = num4 - 45.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
            }
            else
            {
                double num7 = num4 + 90.0 - 45.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LeadOutPoint, leadPoint_1.LiloPointOnShape);
            }
            flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
            if (!flag)
            {
                flag = false;
                bool_1 = true;
            }
            if (bool_0 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool_1 = true;
                }
            }
            if (flag)
            {
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                double num8 = (num4 + 180.0) % 360.0;
                CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num8)
                {
                    Direction = CommonEnums.EArc3PDirection.kCW,
                    Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.ShapeParam.Bevel)
                };
                CurveParameter shapeParam = curveParameter;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num8, num4)
                {
                    Direction = CommonEnums.EArc3PDirection.kCW,
                    Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.ShapeParam.Bevel)
                };
                CurveParameter shapeParam2 = curveParameter2;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                if (!(_ = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, leadPoint_1.Type, bool2: true, bool3: false, bool4: false)))
                {
                    if (num4 == 315.0)
                    {
                    }
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                }
                UpdatePiercingHole(leadPoint_1, configuration_0);
                return true;
            }
            return flag;
        }

        private static bool TryPlaceBevelOuterEllipseLead(EllipseTool ellipseTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double num3 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                num = (2.0 * num3) + MExtraOffsetDistance;
                num2 = num3 + MExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref num2);
                }
            }
            else
            {
                num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
            }

            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool_0);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double num4 = (ellipseTool_0.EllipseParam.XRadius > ellipseTool_0.EllipseParam.YRadius) ? ellipseTool_0.EllipseParam.XRadius : ellipseTool_0.EllipseParam.YRadius;
            num4 += CommonConstants.MMScan;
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
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num4, ellipseTool_0.EllipseParam.CenterPoint, num5);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num6 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num6 != -1)
                        {
                            num6 = (num6 == 0) ? (list.Count - 1) : (num6 - 1);
                            drawObject = list[num6];
                        }
                        leadPoint_1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint unitPoint_ = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint_2 = drawObject.ShapeParam.Points[1];
                        double num7 = LineHelper.LineAngle(unitPoint_, unitPoint_2);
                        if (num == 0.0)
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double num8 = num7 + 90.0;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num8, bool0: true);
                            leadPoint_1.LeadInLength = num;
                            leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                        }
                        if (num2 == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double num9 = num7 + 90.0 - 45.0;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num9, bool0: true);
                            leadPoint_1.LeadOutLength = num2;
                            leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                        }
                        flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                        if (!flag)
                        {
                            flag = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_1 = true;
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
            List<IDrawObject> list2 = [];
            int num10 = list.IndexOf(ellipsePolyLineAtAngle);
            list2.Add(ellipsePolyLineAtAngle);
            if (num10 != list.Count - 1)
            {
                list2.AddRange(list.Skip(num10 + 1));
            }
            if (num10 > 0)
            {
                list2.AddRange(list.Take(num10));
            }
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint_1, configuration_0);
            return true;
        }

        public static bool GetBevelInnerCloseShapeLeadPoint(BevelCuttingType bevelCuttingType0, IReadOnlyList<IDrawObject> list0, int int0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, IReadOnlyList<CAMShapeTool> list1, Configuration configuration0, ref LeadPoint leadPoint1, ref bool bool0, ref bool bool1, bool bool2, UnitPoint unitPoint0)
        {
            ArgumentNullException.ThrowIfNull(configuration0);
            ArgumentNullException.ThrowIfNull(list0);
            IDrawObject drawObject = list0[int0];
            ArgumentNullException.ThrowIfNull(leadPoint1);
            double num = LeadFormulas.Smethod1(configuration0, leadPoint1.IsOuterLead);
            _ = LeadHelper.MaterialThickness;
            MExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType0);
            double num2 = leadPoint1.LeadInRadius;
            double double_ = leadPoint1.LeadOutRadius;
            double num3 = leadPoint1.LeadInLength;
            double double_2 = leadPoint1.LeadOutLength;
            leadPoint1.IsLeadInAsArcSelected = false;
            leadPoint1.IsLeadOutAsArcSelected = false;
            if (!bool2)
            {
                num2 = 3.0 * num;
                num3 = (num2 * 2.0 * 3.14 / 5.0) + MExtraOffsetDistance;
                double_2 = CommonConstants.MMScan;
                leadPoint1.IsLeadOutAsArcSelected = false;
                leadPoint1.LeadInLength = num3;
                leadPoint1.LeadOutLength = double_2;
                if (configuration0.IsLaserMachine)
                {
                    ResetValues(ref double_2, ref double_, ref double_2);
                    ResetLeadOut(leadPoint1);
                }
            }
            switch (drawObject)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint1.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
                        if (!unitPoint0.IsEmpty)
                        {
                            leadPoint1.LiloPointOnShape = unitPoint0;
                        }
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        if (num3 != 0.0 && num2 != 0.0)
                        {
                            double num16 = shapeAngle + 90.0;
                            leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, num3, num16, bool0: true);
                            leadPoint1.LeadInLength = num3;
                            leadPoint1.LeadInAngle = LineHelper.LineAngle(leadPoint1.LeadInPoint, leadPoint1.LiloPointOnShape);
                        }
                        else
                        {
                            leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                            leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                        }
                        if (double_2 == 0.0)
                        {
                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                        }
                        else
                        {
                            double num17 = shapeAngle + 90.0 - 45.0;
                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_2, num17, bool0: true);
                            leadPoint1.LeadOutLength = double_2;
                            leadPoint1.LeadOutAngle = LineHelper.LineAngle(leadPoint1.LiloPointOnShape, leadPoint1.LeadOutPoint);
                        }
                        bool flag5;
                        flag5 = !bool0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0: true);
                        if (!flag5)
                        {
                            flag5 = false;
                            bool1 = true;
                        }
                        if (bool0 && flag5)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint1, list1))
                            {
                                flag5 = true;
                            }
                            else
                            {
                                flag5 = false;
                                bool1 = true;
                            }
                        }
                        if (flag5)
                        {
                            ArgumentNullException.ThrowIfNull(closeShapeTool1);
                            closeShapeTool1.CloseShapeParam.DrawingObjects.RemoveAt(int0);
                            LineParameter lineParameter2 = new(leadPoint1.LiloPointOnShape, lineParameter.EndPoint)
                            {
                                Bevel = lineParameter.Bevel
                            };
                            LineParameter shapeParam3 = lineParameter2;
                            LineParameter lineParameter3 = new(lineParameter.StartPoint, leadPoint1.LiloPointOnShape)
                            {
                                Bevel = lineParameter.Bevel
                            };
                            LineParameter shapeParam4 = lineParameter3;
                            closeShapeTool1.CloseShapeParam.DrawingObjects.Insert(int0, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam3));
                            closeShapeTool1.CloseShapeParam.DrawingObjects.Insert(int0, ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam4));
                            List<IDrawObject> list2 = [.. closeShapeTool1.CloseShapeParam.DrawingObjects.Skip(int0 + 1)];
                            list2.AddRange(closeShapeTool1.CloseShapeParam.DrawingObjects.Take(int0 + 1));
                            closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list2);
                            leadPoint1.DrawObjects.Clear();
                            leadPoint1.DrawObjects.AddRange(closeShapeTool1.CloseShapeParam.DrawingObjects);
                            if (!(flag5 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint1, bevelCuttingType0, bool2: false, bool3: false, bool4: false)))
                            {
                                ArgumentNullException.ThrowIfNull(closeShapeTool0);
                                closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list0);
                                closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list0);
                                return flag5;
                            }
                            UpdatePiercingHole(leadPoint1, configuration0);
                        }
                        return flag5;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        double num11 = curveTool.CurveParam.GetCurveBisectorAngle();
                        UnitPoint liloPointOnShape = curveTool.CurveParam.ArcCenter;
                        if (!unitPoint0.IsEmpty)
                        {
                            num11 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint0);
                            liloPointOnShape = unitPoint0;
                        }
                        leadPoint1.LiloPointOnShape = liloPointOnShape;
                        bool flag2 = false;
                        ArgumentNullException.ThrowIfNull(closeShapeTool1);
                        if (!closeShapeTool1.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num11 += 180.0;
                            flag2 = true;
                        }
                        double num12 = curveTool.CurveParam.Radius * 2.0;
                        if (!bool2 && num12.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                        {
                            _ = num12 / 4.0;
                            num3 = 0.79 * num12;
                            leadPoint1.LeadInLength = num3;
                        }
                        bool flag3 = true;
                        while (true)
                        {
                            if (num3 != 0.0)
                            {
                                double num13 = num11;
                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, num3, num13, bool0: true);
                                leadPoint1.LeadInLength = num3;
                                leadPoint1.LeadInAngle = LineHelper.LineAngle(leadPoint1.LeadInPoint, leadPoint1.LiloPointOnShape);
                            }
                            else
                            {
                                leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                            }
                            if (closeShapeTool1.IsLeadPointValid(leadPoint1.LeadInPoint, leadPoint1.IsOuterLead) || !flag3)
                            {
                                break;
                            }
                            num11 += 180.0;
                            flag3 = false;
                        }
                        if (double_2 == 0.0)
                        {
                            leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                            leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                        }
                        else
                        {
                            double num14 = num11 - 45.0;
                            leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_2, num14, bool0: true);
                            leadPoint1.LeadOutLength = double_2;
                            leadPoint1.LeadOutAngle = LineHelper.LineAngle(leadPoint1.LiloPointOnShape, leadPoint1.LeadOutPoint);
                        }
                        bool flag4;
                        flag4 = !bool0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0: true);
                        if (!flag4)
                        {
                            flag4 = false;
                            bool1 = true;
                        }
                        if (bool0 && flag4)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint1, list1))
                            {
                                flag4 = true;
                            }
                            else
                            {
                                flag4 = false;
                                bool1 = true;
                            }
                        }
                        if (!flag4 && int0 != list0.Count - 1)
                        {
                            break;
                        }
                        if (flag2)
                        {
                        }
                        if (flag4)
                        {
                            num11 = curveTool.CurveParam.GetCurveBisectorAngle();
                            if (!unitPoint0.IsEmpty)
                            {
                                num11 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint0);
                            }
                            closeShapeTool1.CloseShapeParam.DrawingObjects.RemoveAt(int0);
                            CurveParameter curveParameter3 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num11, curveTool.CurveParam.EndAngle)
                            {
                                Direction = curveTool.CurveParam.Direction,
                                IsGenerated = curveTool.CurveParam.IsGenerated,
                                IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                IsLastCut = curveTool.CurveParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter curveParameter4 = curveParameter3;
                            double num15 = 0.0;
                            if (curveParameter4.Bevel != null)
                            {
                                num15 = curveParameter4.Bevel.CAxisEndAngle - curveParameter4.SweepAngle;
                                curveParameter4.Bevel.CAxisStartAngle = num15;
                            }
                            closeShapeTool1.CloseShapeParam.DrawingObjects.Insert(int0, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter4));
                            CurveParameter curveParameter5 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, num11)
                            {
                                Direction = curveTool.CurveParam.Direction,
                                IsGenerated = curveTool.CurveParam.IsGenerated,
                                IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal,
                                Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel),
                                IsLastCut = curveTool.CurveParam.IsLastCut,
                                CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter curveParameter6 = curveParameter5;
                            if (curveParameter6.Bevel != null)
                            {
                                curveParameter6.Bevel.CAxisEndAngle = num15;
                            }
                            closeShapeTool1.CloseShapeParam.DrawingObjects.Insert(int0, ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter6));
                            List<IDrawObject> list = [.. closeShapeTool1.CloseShapeParam.DrawingObjects.Skip(int0 + 1)];
                            list.AddRange(closeShapeTool1.CloseShapeParam.DrawingObjects.Take(int0 + 1));
                            closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list);
                            leadPoint1.DrawObjects.Clear();
                            leadPoint1.DrawObjects.AddRange(closeShapeTool1.CloseShapeParam.DrawingObjects);
                            if (!(flag4 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint1, bevelCuttingType0, bool2: false, bool3: false, bool4: false)))
                            {
                                ArgumentNullException.ThrowIfNull(closeShapeTool0);
                                closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list0);
                                closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list0);
                                return flag4;
                            }
                            UpdatePiercingHole(leadPoint1, configuration0);
                        }
                        return flag4;
                    }
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    {
                        EllipseTool ellipseTool = ellipse;
                        List<IDrawObject> list3 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                        list3 = ShapeHelper.ArrangeShapesInContinuousOrder(list3, CommonEnums.EArc3PDirection.kCCW);
                        double num18 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                        num18 += CommonConstants.MMScan;
                        for (int j = -45; j < 360; j += 45)
                        {
                            if (j == -45)
                            {
                                j = 315;
                            }
                            LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list3, num18, ellipseTool.EllipseParam.CenterPoint, j);
                            if (ellipsePolyLineAtAngle == null)
                            {
                                continue;
                            }
                            IDrawObject idrawObject_ = ellipsePolyLineAtAngle;
                            int num19 = list3.IndexOf(ellipsePolyLineAtAngle);
                            if (num19 != -1)
                            {
                                num19 = (num19 == 0) ? (list3.Count - 1) : (num19 - 1);
                                idrawObject_ = list3[num19];
                            }
                            leadPoint1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                            _ = ShapeHelper.GetShapeAngle(idrawObject_);
                            if (num3 == 0.0)
                            {
                                leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                            }
                            else
                            {
                                int num20 = j;
                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, num3, num20, bool0: true);
                                leadPoint1.LeadInLength = num3;
                                leadPoint1.LeadInAngle = LineHelper.LineAngle(leadPoint1.LeadInPoint, leadPoint1.LiloPointOnShape);
                            }
                            if (double_2 == 0.0)
                            {
                                leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                            }
                            else
                            {
                                double num21 = j - 45.0;
                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_2, num21, bool0: true);
                                leadPoint1.LeadOutLength = double_2;
                                leadPoint1.LeadOutAngle = LineHelper.LineAngle(leadPoint1.LiloPointOnShape, leadPoint1.LeadOutPoint);
                            }
                            bool flag6;
                            flag6 = !bool0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0: true);
                            if (!flag6)
                            {
                                flag6 = false;
                                bool1 = true;
                            }
                            if (bool0 && flag6)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint1, list1))
                                {
                                    flag6 = true;
                                }
                                else
                                {
                                    flag6 = false;
                                    bool1 = true;
                                }
                            }
                            if (!flag6)
                            {
                                continue;
                            }
                            List<IDrawObject> list4 = [];
                            int num22 = list3.IndexOf(ellipsePolyLineAtAngle);
                            list4.Add(ellipsePolyLineAtAngle);
                            if (num22 != list3.Count - 1)
                            {
                                list4.AddRange(list3.Skip(num22 + 1));
                            }
                            if (num22 > 0)
                            {
                                list4.AddRange(list3.Take(num22));
                            }
                            ArgumentNullException.ThrowIfNull(closeShapeTool1);
                            closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list4);
                            leadPoint1.DrawObjects.Clear();
                            leadPoint1.DrawObjects.AddRange(closeShapeTool1.CloseShapeParam.DrawingObjects);
                            if (!(flag6 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint1, bevelCuttingType0, bool2: false, bool3: false, bool4: false)))
                            {
                                if (j == 315)
                                {
                                    j = -45;
                                }
                                ArgumentNullException.ThrowIfNull(closeShapeTool0);
                                closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool0.CloseShapeParam.DrawingObjects);
                                continue;
                            }
                            UpdatePiercingHole(leadPoint1, configuration0);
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
                        if (!bool2)
                        {
                            if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                _ = num4 / 4.0;
                                num3 = 0.79 * num4;
                                leadPoint1.LeadInLength = num3;
                            }
                            if (configuration0.IsLaserMachine && num4 <= 3.0 * CommonConstants.MMScan)
                            {
                                num2 = circleParameter.Radius / 2.0;
                                num3 = Math.PI * 2.0 * num2 / 2.0;
                            }
                        }
                        double num5 = -45.0;
                        int num6 = 45;
                        int num7 = 8;
                        if (!unitPoint0.IsEmpty)
                        {
                            num7 = 1;
                            num5 = LineHelper.LineAngle(circleParameter.CenterPoint, unitPoint0);
                        }
                        for (int i = 0; i < num7; i++)
                        {
                            if (num5 == -45.0)
                            {
                                num5 = 315.0;
                            }
                            leadPoint1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num5, bool0: true);
                            if (num3 == 0.0)
                            {
                                leadPoint1.LeadInPoint = leadPoint1.LiloPointOnShape;
                                leadPoint1.LeadInArcCenterPoint = leadPoint1.LiloPointOnShape;
                            }
                            else
                            {
                                double num8 = num5 + 180.0;
                                leadPoint1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, num3, num8, bool0: true);
                                leadPoint1.LeadInLength = num3;
                                leadPoint1.LeadInAngle = LineHelper.LineAngle(leadPoint1.LeadInPoint, leadPoint1.LiloPointOnShape);
                            }
                            if (double_2 == 0.0)
                            {
                                leadPoint1.LeadOutPoint = leadPoint1.LiloPointOnShape;
                                leadPoint1.LeadOutArcCenterPoint = leadPoint1.LiloPointOnShape;
                            }
                            else
                            {
                                double num9 = num5 + 180.0 - 45.0;
                                leadPoint1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint1.LiloPointOnShape, double_2, num9, bool0: true);
                                leadPoint1.LeadOutLength = double_2;
                                leadPoint1.LeadOutAngle = LineHelper.LineAngle(leadPoint1.LiloPointOnShape, leadPoint1.LeadOutPoint);
                            }
                            bool flag;
                            flag = !bool0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool1, ref leadPoint1, bool0: true);
                            if (!flag)
                            {
                                flag = false;
                                bool1 = true;
                            }
                            if (bool0 && flag)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint1, list1))
                                {
                                    flag = true;
                                }
                                else
                                {
                                    flag = false;
                                    bool1 = true;
                                }
                            }
                            if (!flag && num5 != 315.0)
                            {
                                continue;
                            }
                            ArgumentNullException.ThrowIfNull(closeShapeTool1);
                            closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                            double num10 = (num5 + 180.0) % 360.0;
                            CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, num5, num10)
                            {
                                Direction = CommonEnums.EArc3PDirection.kCCW,
                                IsGenerated = circleParameter.IsGenerated,
                                IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                Bevel = circleParameter.Bevel,
                                IsLastCut = circleParameter.IsLastCut,
                                CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter shapeParam = curveParameter;
                            closeShapeTool1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                            CurveParameter curveParameter2 = new(circleParameter.CenterPoint, circleParameter.Radius, num10, num5)
                            {
                                Direction = CommonEnums.EArc3PDirection.kCCW,
                                IsGenerated = circleParameter.IsGenerated,
                                IsConvertedToNormal = circleParameter.IsConvertedToNormal,
                                Bevel = circleParameter.Bevel,
                                IsLastCut = circleParameter.IsLastCut,
                                CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone()
                            };
                            CurveParameter shapeParam2 = curveParameter2;
                            closeShapeTool1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                            leadPoint1.DrawObjects.Clear();
                            leadPoint1.DrawObjects.AddRange(closeShapeTool1.CloseShapeParam.DrawingObjects);
                            if (flag)
                            {
                                if (!(flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint1, bevelCuttingType0, bool2: false, bool3: false, bool4: false)))
                                {
                                    if (num5 == 315.0)
                                    {
                                        num5 = -45.0;
                                    }
                                    num5 += num6;
                                    closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                                    ArgumentNullException.ThrowIfNull(closeShapeTool0);
                                    closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool0.CloseShapeParam.DrawingObjects);
                                    continue;
                                }
                                UpdatePiercingHole(leadPoint1, configuration0);
                            }
                            return flag;
                        }
                        break;
                    }
            }
            return false;
        }

        public static bool GetBevelInnerCloseShapeLeadPointUsingFormulas(BevelCuttingType bevelCuttingType0, IReadOnlyList<IDrawObject> list0, int int0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, IReadOnlyList<CAMShapeTool> list1, Configuration configuration0, ref LeadPoint leadPoint1, ref bool bool0, ref bool bool1)
        {
            ArgumentNullException.ThrowIfNull(list0);
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            ArgumentNullException.ThrowIfNull(list1);
            ArgumentNullException.ThrowIfNull(configuration0);
            ArgumentNullException.ThrowIfNull(leadPoint1);
            if (int0 < 0 || int0 >= list0.Count)
            {
                return false;
            }

            IDrawObject? idrawObject_ = list0.FirstOrDefault(drawObject9 => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            MExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType0);
            int previousIndex = ShapeHelper.GetPreviousIndex(int0, list0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int0, list0.Count);
            IDrawObject drawObject = list0[previousIndex];
            IDrawObject drawObject2 = list0[int0];
            IDrawObject drawObject3 = list0[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag2 = false;
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
            if (drawObject2.ObjectType != CommonEnums.EShape.Circle)
            {
                if (!IsShapeEndpointAt(checkStart: false, connectionTolerance, startPoint, drawObject))
                {
                    IDrawObject drawObject4 = drawObject2;
                    drawObject2 = drawObject3;
                    drawObject = drawObject4;
                    startPoint = ShapeHelper.GetStartPoint(drawObject2);
                }
            }
            switch (drawObject2)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    switch (drawObject)
                    {
                        case CurveTool curve2 when curve2.ObjectType == CommonEnums.EShape.Curve:
                            {
                                bool flag4 = true;
                                if (drawObject2.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject7 = GetNextObject(drawObject2, list0);
                                    if (drawObject7 is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceFormulaInnerLineCurveLead(followingLine, curve2, curve, UnitPoint.Empty, closeShapeTool0, closeShapeTool1, list1, configuration0, list0.Count, ref leadPoint1, bool_0: true, ref bool0, ref bool1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject8 = GetPreviousObject(drawObject, list0);
                                    if (drawObject8 is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceFormulaInnerCurveLineLead(curve, precedingLine, curve2, UnitPoint.Empty, closeShapeTool0, closeShapeTool1, list1, configuration0, list0.Count, ref leadPoint1, bool_0: true, ref bool0, ref bool1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = TryPlaceFormulaInnerCurveCurveLead(curve, curve2, startPoint, closeShapeTool0, list1, configuration0, ref leadPoint1, ref bool0, ref bool1);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            {
                                bool flag4 = true;
                                if (drawObject2.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject6 = GetNextObject(drawObject2, list0);
                                    if (drawObject6 is LineTool { ObjectType: CommonEnums.EShape.Line } followingLine)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceFormulaInnerLineLineLead(followingLine, previousEdgeLine, curve, UnitPoint.Empty, closeShapeTool0, closeShapeTool1, list1, configuration0, list0.Count, ref leadPoint1, bool_0: true, ref bool0, ref bool1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                    if (drawObject6 is CurveTool { ObjectType: CommonEnums.EShape.Curve } followingCurve)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = TryPlaceFormulaInnerCurveLineLead(followingCurve, previousEdgeLine, curve, UnitPoint.Empty, closeShapeTool0, closeShapeTool1, list1, configuration0, list0.Count, ref leadPoint1, bool_0: true, ref bool0, ref bool1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = TryPlaceFormulaInnerCurveLineLead(curve, previousEdgeLine, null, startPoint, closeShapeTool0, closeShapeTool1, list1, configuration0, list0.Count, ref leadPoint1, bool_0: false, ref bool0, ref bool1);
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
                                    IDrawObject drawObject5 = GetPreviousObject(drawObject, list0);
                                    if (drawObject5 is LineTool { ObjectType: CommonEnums.EShape.Line } precedingLine)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = TryPlaceFormulaInnerLineLineLead(leadEdgeLine, precedingLine, curve3, UnitPoint.Empty, closeShapeTool0, closeShapeTool1, list1, configuration0, list0.Count, ref leadPoint1, bool_0: true, ref bool0, ref bool1)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (drawObject5 is CurveTool { ObjectType: CommonEnums.EShape.Curve } precedingCurve)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = TryPlaceFormulaInnerLineCurveLead(leadEdgeLine, precedingCurve, curve3, UnitPoint.Empty, closeShapeTool0, closeShapeTool1, list1, configuration0, list0.Count, ref leadPoint1, bool_0: true, ref bool0, ref bool1)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                }
                                if (flag3)
                                {
                                    flag2 = TryPlaceFormulaInnerLineCurveLead(leadEdgeLine, curve3, null, startPoint, closeShapeTool0, closeShapeTool1, list1, configuration0, list0.Count, ref leadPoint1, bool_0: false, ref bool0, ref bool1);
                                }
                                break;
                            }
                        case LineTool { ObjectType: CommonEnums.EShape.Line } previousEdgeLine:
                            flag2 = TryPlaceFormulaInnerLineLineLead(leadEdgeLine, previousEdgeLine, null, startPoint, closeShapeTool0, closeShapeTool1, list1, configuration0, list0.Count, ref leadPoint1, bool_0: false, ref bool0, ref bool1);
                            break;
                        default:
                            break;
                    }
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    flag2 = TryPlaceFormulaInnerCircleLead(circle, closeShapeTool0, closeShapeTool1, list1, configuration0, ref leadPoint1, ref bool0, ref bool1);
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    flag2 = TryPlaceFormulaInnerEllipseLead(ellipse, closeShapeTool0, closeShapeTool1, list1, configuration0, ref leadPoint1, ref bool0, ref bool1);
                    break;
                default:
                    break;
            }
            if (flag2 && drawObject2.ObjectType != CommonEnums.EShape.Circle)
            {
                int num = -1;
                num = (!closeShapeTool1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool1.CloseShapeParam.DrawingObjects.IndexOf(drawObject3) : closeShapeTool1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = [.. closeShapeTool1.CloseShapeParam.DrawingObjects.Skip(num)];
                list.AddRange(closeShapeTool1.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint1.DrawObjects.Clear();
                leadPoint1.DrawObjects.AddRange(list);
                if (!(flag2 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint1, bevelCuttingType0, bool2: false, bool3: false, bool4: false)))
                {
                    RestoreSavedEdgeEndpoints(list0);
                    closeShapeTool1.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool1.CloseShapeParam.DrawingObjects.AddRange(list0);
                    closeShapeTool0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool0.CloseShapeParam.DrawingObjects.AddRange(list0);
                    return flag2;
                }
            }
            if (flag2)
            {
                UpdatePiercingHole(leadPoint1, configuration0);
            }
            return flag2;
        }

        private static bool TryPlaceFormulaInnerLineLineLead(LineTool lineTool_0, LineTool lineTool_1, CurveTool? curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double num2;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (TryCopyModifiedState(leadPoint_1, MOldLeadPoint))
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.LineLine, LeadFormulas.Smethod1(configuration_0, bool_0: false), MExtraOffsetDistance, lineTool_0, lineTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num3;
                double num4;
                LineTool lineTool = (LineTool)lineTool_1.Clone();
                LineTool lineTool2 = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num5 = num3 + 90.0;
                double num6 = num4 + 180.0 + 90.0 - 45.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_0 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    double curveBisectorAngle = transition.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref transition, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateFormulaInnerLineLineLead(LineTool lineTool_0, LineTool lineTool_1, CurveTool? curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double num2;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool0: true, bool1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (TryCopyModifiedState(leadPoint_1, MOldLeadPoint))
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.LineLine, LeadFormulas.Smethod1(configuration_0, bool_0: false), MExtraOffsetDistance, lineTool_0, lineTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num3;
                double num4;
                LineTool lineTool = (LineTool)lineTool_1.Clone();
                LineTool lineTool2 = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num5 = num3 + 90.0;
                double num6 = num4 + 180.0 + 90.0 - 45.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_0 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    double curveBisectorAngle = transition.CurveParam.GetCurveBisectorAngle();
                    if (TryStartContourAtCornerArc(ref closeShapeTool_1, ref transition, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceFormulaInnerLineCurveLead(LineTool lineTool_0, CurveTool curveTool_0, CurveTool? curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double leadInRadius = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = num2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                double double_ = LeadFormulas.Smethod1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.LineArc, double_, MExtraOffsetDistance, lineTool_0, curveTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadOut.Radius;
                    num3 = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        _ = GetExtraOffsetDistance(curveTool_0, transitType);
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                        num3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        _ = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                }

                _ = (LineTool)lineTool_0.Clone();
                double num4;
                double num5;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                num5 = num4 + 90.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                if (num3 != 0.0 && num2 != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: false);
                    double num6 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                    double num7 = num6;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num3, num7, bool0: true);
                    leadPoint_1.LeadOutLength = num3;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_1 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateFormulaInnerLineCurveLead(LineTool lineTool_0, CurveTool curveTool_0, CurveTool? curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double num2 = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double num3;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.LineArc, num4, MExtraOffsetDistance, lineTool_0, curveTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    _ = leadFormulaOutput.LeadOut.Radius;
                    num3 = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        _ = num4 + extraOffsetDistance;
                    }
                }
                else
                {
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        _ = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                        _ = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                    num3 = num2;
                }
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                double num5;
                double num6;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                num6 = num5 + 90.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                if (num3 == 0.0)
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: false);
                    double num7 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                    double num8 = num7;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num3, num8, bool0: true);
                    leadPoint_1.LeadOutLength = num3;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_1 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceFormulaInnerCurveLineLead(CurveTool curveTool_0, LineTool lineTool_0, CurveTool? curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double leadInLength = 0.0;
            double num;
            double num2 = 0.0;
            double num3 = 0.0;
            double leadOutRadius = 0.0;
            leadPoint_1.LeadInRadius = num2;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcLine, num4, MExtraOffsetDistance, curveTool_0, lineTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num3 = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadIn.Radius;
                    num = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = (2.0 * num4) + extraOffsetDistance;
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        num3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    }
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double num6;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num3 != 0.0 && num2 != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
                    double num7 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                    double num8 = num7;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num8, bool0: true);
                    leadPoint_1.LeadInLength = leadInLength;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                num6 = num5 + 90.0 + 45.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool0: true);
                leadPoint_1.LeadOutLength = num;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0 && curveTool_1 is { } transition)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(transition);
                    if (TryStartContourAtTransitionArc(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateFormulaInnerCurveLineLead(CurveTool curveTool_0, LineTool lineTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double leadInLength = 0.0;
            double num;
            double num2 = 0.0;
            double num3 = 0.0;
            double leadOutRadius = 0.0;
            leadPoint_1.LeadInRadius = num2;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                double num4 = LeadFormulas.Smethod1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcLine, num4, MExtraOffsetDistance, curveTool_0, lineTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num3 = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadIn.Radius;
                    num = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = (2.0 * num4) + extraOffsetDistance;
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        num3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        leadInLength = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    }
                    num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                }
                double num5;
                double num6;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num3 != 0.0 && num2 != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
                    double num7 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                    double num8 = num7;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num8, bool0: true);
                    leadPoint_1.LeadInLength = leadInLength;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                num6 = num5 + 90.0 + 45.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool0: true);
                leadPoint_1.LeadOutLength = num;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceFormulaInnerCurveCurveLead(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double num4 = 0.0;
            leadPoint_1.LeadInRadius = num;
            leadPoint_1.LeadOutRadius = num3;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (TryCopyModifiedState(leadPoint_1, MOldLeadPoint))
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcArc, LeadFormulas.Smethod1(configuration_0, bool_0: false), MExtraOffsetDistance, curveTool_0, curveTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Radius;
                    num2 = leadFormulaOutput.LeadIn.Length;
                    num3 = leadFormulaOutput.LeadOut.Radius;
                    num4 = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    }
                    else if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    }
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        num3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                        num4 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        num4 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                }
                if (num2 != 0.0 && num != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool0: true);
                    double num5 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                    double num6 = num5;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool0: true);
                    leadPoint_1.LeadInLength = num2;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                if (num4 != 0.0 && num3 != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool0: false);
                    double num7 = lineSegmentFragmentFromCurve2.LineParam.Angle + 90.0 - 45.0;
                    double num8 = num7;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num8, bool0: true);
                    leadPoint_1.LeadOutLength = num4;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_1 = true;
                }
                if (bool_0 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_1 = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryUpdateFormulaInnerCurveCurveLead(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double num4 = 0.0;
            leadPoint_1.LeadInRadius = num;
            leadPoint_1.LeadOutRadius = num3;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (TryCopyModifiedState(leadPoint_1, MOldLeadPoint))
                {
                    LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.ArcArc, LeadFormulas.Smethod1(configuration_0, bool_0: false), MExtraOffsetDistance, curveTool_0, curveTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Radius;
                    num2 = leadFormulaOutput.LeadIn.Length;
                    num3 = leadFormulaOutput.LeadOut.Radius;
                    num4 = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    }
                    else if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                    }
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc)
                    {
                        num3 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                        num4 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                    else if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Line)
                    {
                        num4 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                    }
                }
                if (num2 != 0.0 && num != 0.0)
                {
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool0: false);
                        double num5 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                        double num6 = num5;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num6, bool0: true);
                        leadPoint_1.LeadOutLength = num4;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool0: true);
                        double num7 = lineSegmentFragmentFromCurve2.LineParam.Angle + 90.0;
                        double num8 = num7;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num8, bool0: true);
                        leadPoint_1.LeadOutLength = num4;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LeadOutPoint, leadPoint_1.LiloPointOnShape);
                    }
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                if (num4 != 0.0 && num3 != 0.0)
                {
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        LineTool lineSegmentFragmentFromCurve3 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool0: false);
                        double num9 = lineSegmentFragmentFromCurve3.LineParam.Angle + 90.0 - 45.0;
                        double num10 = num9;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num10, bool0: true);
                        leadPoint_1.LeadOutLength = num4;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        LineTool lineSegmentFragmentFromCurve4 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool0: false);
                        double num11 = lineSegmentFragmentFromCurve4.LineParam.Angle + 45.0;
                        double num12 = num11;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num12, bool0: true);
                        leadPoint_1.LeadOutLength = num4;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LeadOutPoint, leadPoint_1.LiloPointOnShape);
                    }
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                if (!flag)
                {
                    flag = false;
                    bool_1 = true;
                }
                if (bool_0 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_1 = true;
                    }
                }
            }
            return flag;
        }

        private static bool TryPlaceFormulaInnerCircleLead(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double num2 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double double_ = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            if (flag2)
            {
                LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.Circle, double_, MExtraOffsetDistance, circleTool_0, null, bool_2: false, configuration_0.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                num = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                num2 = leadFormulaOutput.LeadOut.Length;
                CircleParameter circleParameter = (CircleParameter)circleTool_0.ShapeParam;
                double num3 = circleParameter.Radius * 2.0;
                if (configuration_0.IsLaserMachine && num3 <= 3.0 * CommonConstants.MMScan)
                {
                    leadInRadius = circleParameter.Radius / 2.0;
                    num = Math.PI * 2.0 * leadInRadius / 2.0;
                }
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref num2);
                    ResetLeadOut(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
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
                    leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, bool0: true);
                    if (num != 0.0 && leadInRadius != 0.0)
                    {
                        int num8 = num4 + 180;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num8, bool0: true);
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    if (num2 != 0.0 && leadOutRadius != 0.0)
                    {
                        double num9 = num4 + 180 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num9, bool0: true);
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                    if (!flag)
                    {
                        flag = false;
                        bool_1 = true;
                    }
                    if (bool_0 && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            bool_1 = true;
                        }
                    }
                    if (flag)
                    {
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                        double num10 = (num4 + 180.0) % 360.0;
                        CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num10)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCCW,
                            IsGenerated = circleTool_0.CircleParam.IsGenerated,
                            IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal,
                            Bevel = circleTool_0.CircleParam.Bevel,
                            IsLastCut = circleTool_0.CircleParam.IsLastCut,
                            CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                        };
                        CurveParameter shapeParam = curveParameter;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                        CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num10, num4)
                        {
                            Direction = CommonEnums.EArc3PDirection.kCCW,
                            IsGenerated = circleTool_0.CircleParam.IsGenerated,
                            IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal,
                            Bevel = circleTool_0.CircleParam.Bevel,
                            IsLastCut = circleTool_0.CircleParam.IsLastCut,
                            CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                        };
                        CurveParameter shapeParam2 = curveParameter2;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                        leadPoint_1.DrawObjects.Clear();
                        leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                        if (flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, leadPoint_1.Type, bool2: false, bool3: false, bool4: false))
                        {
                            break;
                        }
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                        num4 += num5;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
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
            UpdatePiercingHole(leadPoint_1, configuration_0);
            return true;
        }

        private static bool TryUpdateFormulaInnerCircleLead(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double num2 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double double_ = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            if (flag2)
            {
                LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.Circle, double_, MExtraOffsetDistance, circleTool_0, null, bool_2: false, configuration_0.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                num = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                num2 = leadFormulaOutput.LeadOut.Length;
                CircleParameter circleParameter = (CircleParameter)circleTool_0.ShapeParam;
                double num3 = circleParameter.Radius * 2.0;
                if (configuration_0.IsLaserMachine && num3 <= 3.0 * CommonConstants.MMScan)
                {
                    leadInRadius = circleParameter.Radius / 2.0;
                    num = Math.PI * 2.0 * leadInRadius / 2.0;
                }
                if (configuration_0.IsLaserMachine)
                {
                    ResetValues(ref num2);
                    ResetLeadOut(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
            }
            double num4;
            num4 = LineHelper.LineAngle(circleTool_0.CircleParam.CenterPoint, leadPoint_1.LiloPointOnShape);
            if (num != 0.0 && leadInRadius != 0.0)
            {
                double num5 = num4 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
            }
            else
            {
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            if (num2 != 0.0 && leadOutRadius != 0.0)
            {
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    double num6 = num4 + 180.0 - 45.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                else
                {
                    double num7 = num4 - 180.0 + 45.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LeadOutPoint, leadPoint_1.LiloPointOnShape);
                }
            }
            else
            {
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
            if (!flag)
            {
                flag = false;
                bool_1 = true;
            }
            if (bool_0 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool_1 = true;
                }
            }
            if (flag)
            {
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                double num8 = (num4 + 180.0) % 360.0;
                CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num8)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW,
                    IsGenerated = circleTool_0.CircleParam.IsGenerated,
                    IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal,
                    Bevel = circleTool_0.CircleParam.Bevel,
                    IsLastCut = circleTool_0.CircleParam.IsLastCut,
                    CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter shapeParam = curveParameter;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam));
                CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num8, num4)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW,
                    IsGenerated = circleTool_0.CircleParam.IsGenerated,
                    IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal,
                    Bevel = circleTool_0.CircleParam.Bevel,
                    IsLastCut = circleTool_0.CircleParam.IsLastCut,
                    CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone()
                };
                CurveParameter shapeParam2 = curveParameter2;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                return flag;
            }
            return flag;
        }

        private static bool TryPlaceFormulaInnerEllipseLead(EllipseTool ellipseTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double num2;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
            double double_ = LeadFormulas.Smethod1(configuration_0, bool_0: false);
            if (flag2)
            {
                LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod5(new LeadFormulaInput(CommonEnums.LeadFormulaType.Ellipse, double_, MExtraOffsetDistance, ellipseTool_0, null, bool_2: false, configuration_0.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                num = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                num2 = leadFormulaOutput.LeadOut.Length;
            }
            else
            {
                leadInRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                leadOutRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                num2 = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
            }

            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool_0);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double num3 = (ellipseTool_0.EllipseParam.XRadius > ellipseTool_0.EllipseParam.YRadius) ? ellipseTool_0.EllipseParam.XRadius : ellipseTool_0.EllipseParam.YRadius;
            num3 += CommonConstants.MMScan;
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
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num3, ellipseTool_0.EllipseParam.CenterPoint, num4);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num5 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num5 != -1)
                        {
                            num5 = (num5 == 0) ? (list.Count - 1) : (num5 - 1);
                            drawObject = list[num5];
                        }
                        leadPoint_1.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                        UnitPoint unitPoint_ = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint_2 = drawObject.ShapeParam.Points[1];
                        _ = LineHelper.LineAngle(unitPoint_, unitPoint_2);
                        if (num != 0.0 && leadInRadius != 0.0)
                        {
                            int num6 = num4 + 180;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool0: true);
                            leadPoint_1.LeadInLength = num;
                            leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (leadOutRadius != 0.0 && num2 != 0.0)
                        {
                            double num7 = num4 + 180 - 45.0;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool0: true);
                            leadPoint_1.LeadOutLength = num2;
                            leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
                        if (!flag)
                        {
                            flag = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_1 = true;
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
            List<IDrawObject> list2 = [];
            int num8 = list.IndexOf(ellipsePolyLineAtAngle);
            list2.Add(ellipsePolyLineAtAngle);
            if (num8 != list.Count - 1)
            {
                list2.AddRange(list.Skip(num8 + 1));
            }
            if (num8 > 0)
            {
                list2.AddRange(list.Take(num8));
            }
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint_1, configuration_0);
            return true;
        }

        internal static bool TryApplyLeadBevels(LeadPoint leadPoint_1)
        {
            IDrawObject drawObject = leadPoint_1.DrawObjects.First();
            if (drawObject == null)
            {
                return false;
            }
            IDrawObject drawObject2 = leadPoint_1.DrawObjects.Last();
            if (drawObject2 == null)
            {
                return false;
            }
            IDrawObject? drawObject3 = LeadHelper.CreateLeadOutShape(leadPoint_1, bool_2: true);
            if (drawObject3 == null)
            {
                return false;
            }
            IDrawObject? drawObject4 = LeadHelper.CreateLeadOutShape(leadPoint_1, bool_2: false);
            if (drawObject4 == null)
            {
                return false;
            }
            IBevel? leadInBevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel);
            drawObject3.ShapeParam.Bevel = leadInBevel;
            if (leadInBevel != null)
            {
                leadPoint_1.LeadInCAxisStartAngle = leadInBevel.CAxisStartAngle;
                leadPoint_1.LeadInCAxisEndAngle = leadInBevel.CAxisStartAngle;
            }
            IBevel? leadOutBevel = BevelShapeHelper.CloneBevelParameters(drawObject2.ShapeParam.Bevel);
            drawObject4.ShapeParam.Bevel = leadOutBevel;
            if (leadOutBevel != null)
            {
                leadPoint_1.LeadOutCAxisStartAngle = leadOutBevel.CAxisEndAngle;
                leadPoint_1.LeadOutCAxisEndAngle = leadOutBevel.CAxisEndAngle;
            }
            return true;
        }

        internal static void ResetLeadOut(LeadPoint? leadPoint_1, double double_2 = 0.0, double double_3 = 0.0)
        {
            if (leadPoint_1 != null)
            {
                leadPoint_1.LeadOutRadius = double_2;
                leadPoint_1.LeadOutLength = double_3;
                leadPoint_1.LeadOutPoint = leadPoint_1.IsLiloPointOnShapeDifferent ? leadPoint_1.LoPointOnShape : leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LeadOutPoint;
            }
        }

        internal static void ResetValues(ref double double_2, double double_3 = 0.0)
        {
            double_2 = double_3;
        }

        internal static void ResetValues(ref double double_2, ref double double_3, double double_4 = 0.0)
        {
            double_2 = double_4;
            double_3 = double_4;
        }

        internal static void ResetValues(ref double double_2, ref double double_3, ref double double_4, double double_5 = 0.0)
        {
            double_2 = double_5;
            double_3 = double_5;
            double_4 = double_5;
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint_1, Configuration configuration_0)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint_1))
            {
                configuration_0 ??= Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint_1, LeadFormulas.Smethod1(configuration_0, leadPoint_1.IsOuterLead), configuration_0.IsLaserMachine);
            }
        }

        private static void SaveEdgeEndpoints(LineTool lineTool_0, LineTool lineTool_1)
        {
            class282_0 = new LeadEdgePair
            {
                Class283_0 = new LeadEdge
                {
                    IDrawObject_0 = lineTool_0,
                    StartPoint = lineTool_0.LineParam.StartPoint,
                    UnitPoint_0 = lineTool_0.LineParam.EndPoint
                },
                Class283_1 = new LeadEdge
                {
                    IDrawObject_0 = lineTool_1,
                    StartPoint = lineTool_1.LineParam.StartPoint,
                    UnitPoint_0 = lineTool_1.LineParam.EndPoint
                }
            };
        }

        private static void SaveEdgeEndpoints(LineTool lineTool_0, CurveTool curveTool_0)
        {
            class282_0 = new LeadEdgePair
            {
                Class283_0 = new LeadEdge
                {
                    IDrawObject_0 = lineTool_0,
                    StartPoint = lineTool_0.LineParam.StartPoint,
                    UnitPoint_0 = lineTool_0.LineParam.EndPoint
                },
                Class283_1 = new LeadEdge
                {
                    IDrawObject_0 = curveTool_0,
                    StartPoint = curveTool_0.CurveParam.StartPoint,
                    UnitPoint_0 = curveTool_0.CurveParam.EndPoint
                }
            };
        }

        private static void SaveEdgeEndpoints(CurveTool curveTool_0, LineTool lineTool_0)
        {
            class282_0 = new LeadEdgePair
            {
                Class283_0 = new LeadEdge
                {
                    IDrawObject_0 = curveTool_0,
                    StartPoint = curveTool_0.CurveParam.StartPoint,
                    UnitPoint_0 = curveTool_0.CurveParam.EndPoint
                },
                Class283_1 = new LeadEdge
                {
                    IDrawObject_0 = lineTool_0,
                    StartPoint = lineTool_0.LineParam.StartPoint,
                    UnitPoint_0 = lineTool_0.LineParam.EndPoint
                }
            };
        }

        private static void RestoreSavedEdgeEndpoints(IReadOnlyList<IDrawObject> list_0)
        {
            if (class282_0 != null && !list_0.IsNullOrEmpty())
            {
                RestoreEdgeEndpoints(class282_0.Class283_0);
                RestoreEdgeEndpoints(class282_0.Class283_1);
                ClearSavedEdgeEndpoints();
            }
        }

        private static void RestoreEdgeEndpoints(LeadEdge? class283_0)
        {
            if (class283_0 != null)
            {
                if (class283_0.IDrawObject_0.ObjectType == CommonEnums.EShape.Line)
                {
                    LineParameter lineParameter = class283_0.IDrawObject_0.ShapeParam as LineParameter
                        ?? throw new InvalidOperationException();
                    lineParameter.StartPoint = class283_0.StartPoint;
                    lineParameter.EndPoint = class283_0.UnitPoint_0;
                }
                else if (class283_0.IDrawObject_0.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveParameter curveParameter = class283_0.IDrawObject_0.ShapeParam as CurveParameter
                        ?? throw new InvalidOperationException();
                    curveParameter.StartPoint = class283_0.StartPoint;
                    curveParameter.EndPoint = class283_0.UnitPoint_0;
                }
            }
        }

        private static void ClearSavedEdgeEndpoints()
        {
            class282_0 = null;
        }

        private static bool TryUpdateOuterCurveLineLead(CurveTool curveTool_0, LineTool lineTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double leadInLength = 0.0;
            double double_ = 0.0;
            double leadInRadius = 0.0;
            double num;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                leadInLength = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                _ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                double num2 = LeadFormulas.Smethod1(configuration_0, bool_0: true);
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = TryCopyModifiedState(leadPoint_1, MOldLeadPoint);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (!bool_3 && flag2 && !leadPoint_1.IsModified)
                {
                    num = (2.0 * num2) + MExtraOffsetDistance;
                    leadInRadius = curveTool_0.CurveParam.Radius;
                    double_ = (1.5 * num2) + MExtraOffsetDistance;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = (2.0 * num2) + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        ResetValues(ref double_, ref double_2, ref double_3);
                        ResetLeadOut(leadPoint_1);
                    }
                }
                else
                {
                    if (MOldLeadPoint?.LeadInObject?.ObjectType == CommonEnums.EShape.Arc && leadPoint_1.IsLeadInAsArcSelected)
                    {
                        num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: false);
                        leadInRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: false);
                    }
                    else
                    {
                        num = (2.0 * num2) + MExtraOffsetDistance;
                        leadInRadius = curveTool_0.CurveParam.Radius;
                    }
                    if (MOldLeadPoint?.LeadOutObject?.ObjectType == CommonEnums.EShape.Arc && leadPoint_1.IsLeadOutAsArcSelected)
                    {
                        num = (MOldLeadPoint ?? leadPoint_1).MeasureLeadLength(leadOut: true);
                        leadInRadius = (MOldLeadPoint ?? leadPoint_1).MeasureLeadArcRadius(leadOut: true);
                    }
                    else
                    {
                        double_ = double_ = (1.5 * num2) + MExtraOffsetDistance;
                    }
                }
                double num3;
                double num4;
                LineTool lineTool = (LineTool)lineTool_0.Clone();
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    double num5;
                    num5 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        double num6 = num5;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num6, bool0: true);
                        leadPoint_1.LeadInLength = leadInLength;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        double num7 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadInRadius, bool0: false);
                        double leadInAngle = num5 - num7 + 180.0;
                        if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            leadInAngle = Math.Abs(num5 + num7) + 180.0;
                        }
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInRadius = leadInRadius;
                        leadPoint_1.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadInAsArcSelected = false;
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                num4 = num3 + 180.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num4, bool0: true);
                leadPoint_1.LeadOutLength = double_;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, double_, leadInRadius, double_2, ref leadPoint_1, num2);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        public static void GetLeadInOutObjectValuesFromOldLeadPoint(LeadPoint leadPoint1, IReadOnlyList<IDrawObject> list0, ref double double2, ref double double3, ref double double4, ref double double5, ref double double6, ref double double7, ref double double8, ref double double9)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            if (leadPoint1.LeadInObject != null)
            {
                switch (leadPoint1.RequireLeadInObject().ObjectType)
                {
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter lineParameter = leadPoint1.RequireLeadInObject().ShapeParam as LineParameter
                                ?? throw new InvalidOperationException();
                            double4 = lineParameter.Length;
                            IDrawObject? drawObject = null;
                            ArgumentNullException.ThrowIfNull(list0);
                            for (int i = 0; i < list0.Count; i++)
                            {
                                bool flag = false;
                                IDrawObject drawObject2 = list0[i];
                                UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                                for (int j = 0; j < polylinePoints.Length - 1; j++)
                                {
                                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], leadPoint1.LiloPointOnShape, 3.0))
                                    {
                                        drawObject = drawObject2;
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
                                double5 = num;
                            }
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = leadPoint1.RequireLeadInObject().ShapeParam as ArcParameter
                                ?? throw new InvalidOperationException();
                            double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                            double2 = arcParameter.Radius;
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
            if (leadPoint1.LeadOutObject == null)
            {
                return;
            }
            switch (leadPoint1.RequireLeadOutObject().ObjectType)
            {
                case CommonEnums.EShape.Line:
                    {
                        LineParameter lineParameter2 = leadPoint1.RequireLeadOutObject().ShapeParam as LineParameter
                            ?? throw new InvalidOperationException();
                        double8 = lineParameter2.Length;
                        ArgumentNullException.ThrowIfNull(list0);
                        IDrawObject? drawObject3 = null;
                        for (int k = 0; k < list0.Count; k++)
                        {
                            bool flag2 = false;
                            IDrawObject drawObject4 = list0[k];
                            UnitPoint[] polylinePoints2 = drawObject4.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < polylinePoints2.Length - 1; l++)
                            {
                                if (LineHelper.IsFloatingPointInLine(polylinePoints2[l], polylinePoints2[l + 1], leadPoint1.LiloPointOnShape, 3.0))
                                {
                                    drawObject3 = drawObject4;
                                    flag2 = true;
                                    break;
                                }
                            }
                            if (flag2)
                            {
                                break;
                            }
                        }
                        if (drawObject3 != null && drawObject3.ObjectType == CommonEnums.EShape.Line)
                        {
                            double angle2 = ((drawObject3.ShapeParam as LineParameter)
                                ?? throw new InvalidOperationException()).Angle;
                            double num2 = 0.0 - angle2 + lineParameter2.Angle;
                            double9 = num2;
                        }
                        break;
                    }
                case CommonEnums.EShape.Arc:
                    {
                        ArcParameter arcParameter2 = leadPoint1.RequireLeadOutObject().ShapeParam as ArcParameter
                            ?? throw new InvalidOperationException();
                        double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                        double6 = arcParameter2.Radius;
                        double7 = arcLenght2;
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

        public static void GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(LeadPoint leadPoint1, ref double double2, ref double double3, ref double double4, ref double double5, ref double double6, ref double double7)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            if (leadPoint1.LeadInObject != null)
            {
                switch (leadPoint1.RequireLeadInObject().ObjectType)
                {
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter lineParameter = leadPoint1.RequireLeadInObject().ShapeParam as LineParameter
                                ?? throw new InvalidOperationException();
                            double4 = lineParameter.Length;
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = leadPoint1.RequireLeadInObject().ShapeParam as ArcParameter
                                ?? throw new InvalidOperationException();
                            double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                            double2 = arcParameter.Radius;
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
            if (leadPoint1.LeadOutObject != null)
            {
                switch (leadPoint1.RequireLeadOutObject().ObjectType)
                {
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter lineParameter2 = leadPoint1.RequireLeadOutObject().ShapeParam as LineParameter
                                ?? throw new InvalidOperationException();
                            double7 = lineParameter2.Length;
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter2 = leadPoint1.RequireLeadOutObject().ShapeParam as ArcParameter
                                ?? throw new InvalidOperationException();
                            double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                            double5 = arcParameter2.Radius;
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
