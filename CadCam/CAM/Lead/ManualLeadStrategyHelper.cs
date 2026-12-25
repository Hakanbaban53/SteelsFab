using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class ManualLeadStrategyHelper
    {
        public static bool GetOuterCloseShapeLeadPoint(LeadPoint leadPoint1, IReadOnlyList<CAMShapeTool> list0, ref bool bool0, Func<bool>? func4, bool bool1, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            bool flag = LoopHelper.HasLoops(leadPoint1.DrawObjects);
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
            bool bool_3 = false;
            List<IDrawObject> list = [];
            List<LoopDetails> list_2 = [];
            if (flag)
            {
                list_2 = LeadHelper.GetLoopDetails(closeShapeTool2);
                LeadHelper.RemoveLoops(list_2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, list_1);
            }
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
            int count = list.Count;
            int num = 0;
            while (true)
            {
                if (num < count)
                {
                    IDrawObject drawObject = list[num];
                    LoopDetails? loopDetails = null;
                    UnitPoint unitPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, drawObject, tryLeadAt0);
                    if (flag)
                    {
                        loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(unitPoint, list_2);
                        if (num == 0)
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
                    int int_ = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                    if (flag && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(unitPoint))
                    {
                        loopDetails = null;
                        LeadStrategyHelper.RestoreLoops(list_2, closeShapeTool2, closeShapeTool, list_1);
                        int_ = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                    }
                    bool outerCloseShapeLeadPoint;
                    if (outerCloseShapeLeadPoint = GetOuterCloseShapeLeadPoint(list_1, int_, closeShapeTool, closeShapeTool2, list0, ref leadPoint1, ref bool0, ref bool_3, leadLocationStrategy0, tryLeadAt0))
                    {
                        break;
                    }
                    if (!outerCloseShapeLeadPoint)
                    {
                        leadPoint1.DrawObjects.Clear();
                        leadPoint1.DrawObjects.AddRange(list_1);
                        closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                    }
                    if (flag)
                    {
                        LeadStrategyHelper.RestoreLoops(list_2, closeShapeTool2, closeShapeTool, list_1);
                    }
                    if (bool_3 && num == count - 1 && bool1 && func4 != null)
                    {
                        _ = func4();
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

        public static bool GetOuterCloseShapeLeadPoint(IList<IDrawObject> list0, int int0, CloseShapeTool closeShapeTool0, CloseShapeTool closeShapeTool1, IReadOnlyList<CAMShapeTool> list1, ref LeadPoint leadPoint1, ref bool bool0, ref bool bool1, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            ArgumentNullException.ThrowIfNull(list0);
            ArgumentNullException.ThrowIfNull(closeShapeTool1);
            IDrawObject idrawObject_ = list0[int0];
            UnitPoint unitPoint_ = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, idrawObject_, tryLeadAt0);
            return TryPlaceLeadsAtPoint(list0, int0, unitPoint_, closeShapeTool0, closeShapeTool1, list1, ref leadPoint1, ref bool0, ref bool1, leadLocationStrategy0, tryLeadAt0);
        }

        public static bool GetOuterCloseShapeLeadPoint(LeadPoint leadPoint1, IReadOnlyList<CAMShapeTool> list0, double double0, int int0, UnitPoint unitPoint0, ref bool bool0, Func<bool>? func4, bool bool1, bool bool2, CommonEnums.TryLeadAt tryLeadAt0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            bool flag = LoopHelper.HasLoops(leadPoint1.DrawObjects);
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
            int num = int0;
            UnitPoint unitPoint = unitPoint0;
            if (bool2 && flag)
            {
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShapeTool2);
                LoopDetails? loopDetails2 = LeadHelper.FindLoopBasedOnPoint(unitPoint0, loopDetails, double0);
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
                    if (list_1[int0].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                }
            }
            bool bool_4 = false;
            bool flag2 = TryPlaceLeadsAtPoint(list_1, int0, unitPoint0, closeShapeTool, closeShapeTool2, list0, ref leadPoint1, ref bool0, ref bool_4, CuttingOrderHelper.GetDefaultLeadLocation(), tryLeadAt0);
            if (!flag2)
            {
                if (bool_4 && bool1)
                {
                    ArgumentNullException.ThrowIfNull(func4);
                    if (!func4())
                    {
                        throw new LeadPointFailedException();
                    }
                    bool0 = false;
                }
                throw new LeadPointFailedException();
            }
            return true;
        }

        public static bool UpdateOuterCloseShapeLeadInOrLeadOut(LeadPoint leadPoint1, IDrawObject idrawObject0, CloseShapeTool closeShapeTool0, Configuration configuration0, IReadOnlyList<CAMShapeTool> list0, bool bool0, bool bool1, ref bool bool2, bool bool3, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            ArgumentNullException.ThrowIfNull(configuration0);
            bool bool_4 = false;
            LeadSettings leadSettings_ = bool3 ? configuration0.AlternativeLeadSettings : configuration0.DefaultLeadSettings;
            ApplyLeadSettings(leadPoint1, leadSettings_, bool0);
            bool flag;
            _ = bool0
                ? TryPlaceLeadInOnLine(leadPoint1, idrawObject0, leadPoint1.LiloPointOnShape, closeShapeTool0, ref bool_4, leadLocationStrategy0, tryLeadAt0)
                : TryPlaceLeadOutOnLine(leadPoint1, idrawObject0, leadPoint1.LiloPointOnShape, closeShapeTool0, ref bool_4, leadLocationStrategy0, tryLeadAt0);
            flag = !bool1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool0, ref leadPoint1, bool0: false);
            if (!flag)
            {
                flag = false;
                bool2 = true;
            }
            if (bool1 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint1, list0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool2 = true;
                }
            }
            return flag;
        }

        private static bool TryPlaceLeadsAtPoint(IList<IDrawObject> list_0, int int_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0)
        {
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag = false;
            bool flag2 = true;
            double double_ = 0.01;
            if (drawObject2.ObjectType == CommonEnums.EShape.Curve && !drawObject2.ShapeParam.IsGeneratedObject())
            {
                switch (tryLeadAt_0)
                {
                    case CommonEnums.TryLeadAt.PointAt315Angle:
                        {
                            UnitPoint unitPoint = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy_0, drawObject2);
                            if (unitPoint != UnitPoint.Empty && !ShapeHelper.IsStartOrEndPoint(drawObject2, unitPoint, double_) && unitPoint_0.EqualsInPrecision4(unitPoint))
                            {
                                flag2 = false;
                            }
                            break;
                        }
                    case CommonEnums.TryLeadAt.MidPoint:
                        if (unitPoint_0.EqualsInPrecision4(((CurveTool)drawObject2).CurveParam.ArcCenter))
                        {
                            flag2 = false;
                        }
                        break;
                    case CommonEnums.TryLeadAt.StartPoint:
                    case CommonEnums.TryLeadAt.EndPoint:
                    case CommonEnums.TryLeadAt.IntersectionPoint:
                    default:
                        break;
                }
            }
            if (drawObject2.ObjectType != CommonEnums.EShape.Circle && flag2)
            {
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter
                                ?? throw new InvalidOperationException();
                            if (unitPoint_0.IsConnected(curveParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter lineParameter = drawObject.ShapeParam as LineParameter
                                ?? throw new InvalidOperationException();
                            if (unitPoint_0.IsConnected(lineParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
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
                        break;
                }
                if (!flag)
                {
                    IDrawObject drawObject4 = drawObject2;
                    drawObject2 = drawObject3;
                    drawObject = drawObject4;
                    int_0 = list_0.IndexOf(drawObject2);
                    unitPoint_0 = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy_0, drawObject2, tryLeadAt_0);
                    nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
                    drawObject3 = list_0[nextIndex];
                }
            }
            List<IDrawObject> list = [];
            if (flag2)
            {
                if (drawObject2.ShapeParam.IsGeneratedObject())
                {
                    int_0 = list_0.IndexOf(drawObject2);
                    nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
                    drawObject3 = list_0[nextIndex];
                    list.Add(drawObject2);
                    drawObject2 = drawObject3;
                    int_0 = list_0.IndexOf(drawObject2);
                }
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    previousIndex = list_0.IndexOf(drawObject);
                    previousIndex = ShapeHelper.GetPreviousIndex(previousIndex, list_0.Count);
                    IDrawObject drawObject5 = list_0[previousIndex];
                    list.Add(drawObject);
                    drawObject = drawObject5;
                    previousIndex = list_0.IndexOf(drawObject);
                }
            }
            IDrawObject? idrawObject_ = null;
            IDrawObject? idrawObject_2 = null;
            List<UnitPoint> list2 = [];
            if (list != null && list.Count > 0)
            {
                idrawObject_ = drawObject;
                idrawObject_2 = drawObject2;
                if (!ExtendObjects(drawObject2, drawObject, list2))
                {
                    return false;
                }
                unitPoint_0 = ShapeHelper.GetStartPoint(drawObject2);
            }
            bool bool_4 = false;
            bool flag3 = false;
            if (drawObject2.ObjectType == CommonEnums.EShape.Circle)
            {
                flag3 = TryPlaceLeadsOnCircleAtPoint(leadPoint_1, drawObject2, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, ref bool_4, ref bool_0, ref bool_1, leadLocationStrategy_0);
            }
            else
            {
                bool flag4 = TryPlaceLeadInOnLine(leadPoint_1, drawObject2, unitPoint_0, closeShapeTool_0, ref bool_4, leadLocationStrategy_0, tryLeadAt_0);
                bool flag5 = false;
                flag5 = (!bool_4) ? TryPlaceLeadOutOnLine(leadPoint_1, drawObject, unitPoint_0, closeShapeTool_0, ref bool_4, leadLocationStrategy_0, tryLeadAt_0) : TryPlaceLeadOutOnLine(leadPoint_1, drawObject2, unitPoint_0, closeShapeTool_0, ref bool_4, leadLocationStrategy_0, tryLeadAt_0);
                if (!flag4 && !flag5)
                {
                    return false;
                }
                flag3 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: false);
                if (!flag3)
                {
                    flag3 = false;
                    bool_1 = true;
                }
                if (bool_0 && flag3)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                    {
                        flag3 = true;
                    }
                    else
                    {
                        flag3 = false;
                        bool_1 = true;
                    }
                }
                if (flag3)
                {
                    if (list != null && list.Count > 0)
                    {
                        list.ForEach(item =>
                        {
                            _ = closeShapeTool_1.CloseShapeParam.DrawingObjects.Remove(item);
                        });
                        int_0 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                    }
                    if (bool_4)
                    {
                        List<IDrawObject> list3 = ShapeHelper.SplitObject(unitPoint_0, drawObject2);
                        if (list3.Count > 1)
                        {
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.InsertRange(int_0, list3);
                            _ = closeShapeTool_1.CloseShapeParam.DrawingObjects.Remove(drawObject2);
                            int_0 = ShapeHelper.GetNextIndex(int_0, closeShapeTool_1.CloseShapeParam.DrawingObjects.Count);
                        }
                    }
                    List<IDrawObject> collection = ShapeHelper.ReOrderShapes(int_0, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(collection);
                    UpdatePiercingHole(leadPoint_1);
                }
                else if (!list2.IsNullOrEmpty())
                {
                    ReverseExtendObject(idrawObject_, list2[0], list2[1]);
                    ReverseExtendObject(idrawObject_2, list2[2], list2[3]);
                }
            }
            return flag3;
        }

        private static bool TryPlaceLeadInOnLine(LeadPoint leadPoint_1, IDrawObject idrawObject_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, ref bool bool_0, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0)
        {
            if (leadPoint_1 != null && idrawObject_0 != null && !(unitPoint_0 == UnitPoint.Empty))
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = idrawObject_0 as LineTool ?? throw new InvalidOperationException();
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    if (!bool_0)
                    {
                        bool_0 = unitPoint_0.Equals(unitPoint);
                    }
                    if (leadPoint_1.IsLeadInAsArcSelected)
                    {
                        if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                            double num = leadPoint_1.LeadInLength / (Math.PI * 2.0 * leadPoint_1.LeadInRadius) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint_1.LeadInRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                            double double_ = num2 - num;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadPoint_1.LeadInRadius, double_, bool0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                        }
                    }
                    else if (leadPoint_1.LeadInLength == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool);
                        double double_2 = shapeAngle2 + 180.0 - leadPoint_1.LeadInAngle;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInLength, double_2, bool0: true);
                    }
                }
                else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)idrawObject_0;
                    if (!bool_0)
                    {
                        switch (tryLeadAt_0)
                        {
                            case CommonEnums.TryLeadAt.PointAt315Angle:
                                {
                                    UnitPoint unitPoint3 = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy_0, curveTool);
                                    if (!unitPoint3.IsEmpty || unitPoint3 != UnitPoint.Empty)
                                    {
                                        bool_0 = !ShapeHelper.IsStartOrEndPoint(curveTool, unitPoint3) && unitPoint_0.EqualsInPrecision4(unitPoint3);
                                    }
                                    break;
                                }
                            case CommonEnums.TryLeadAt.MidPoint:
                                bool_0 = unitPoint_0.EqualsInPrecision4(curveTool.CurveParam.ArcCenter);
                                break;
                            case CommonEnums.TryLeadAt.StartPoint:
                            case CommonEnums.TryLeadAt.EndPoint:
                            case CommonEnums.TryLeadAt.IntersectionPoint:
                            default:
                                break;
                        }
                    }
                    if (leadPoint_1.IsLeadInAsArcSelected)
                    {
                        if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint_1.LeadInLength / (Math.PI * 2.0 * leadPoint_1.LeadInRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), leadPoint_1.LeadInRadius, bool0: false);
                            double double_3 = num4 - num3 + 180.0;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, leadPoint_1.LeadInRadius, double_3, bool0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint4;
                        }
                    }
                    else if (leadPoint_1.LeadInLength == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double double_4 = num5 + 90.0 - leadPoint_1.LeadInAngle;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInLength, double_4, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadOutOnLine(LeadPoint leadPoint_1, IDrawObject idrawObject_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, ref bool bool_0, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0)
        {
            if (leadPoint_1 != null && idrawObject_0 != null && !(unitPoint_0 == UnitPoint.Empty))
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = idrawObject_0 as LineTool ?? throw new InvalidOperationException();
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    if (!bool_0)
                    {
                        bool_0 = unitPoint_0.Equals(unitPoint);
                    }
                    if (leadPoint_1.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint_1.LeadOutLength == 0.0 && leadPoint_1.LeadOutRadius == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                            double num = leadPoint_1.LeadOutLength / (Math.PI * 2.0 * leadPoint_1.LeadOutRadius) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint_1.LeadOutRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                            double double_ = num2 + num;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadPoint_1.LeadOutRadius, double_, bool0: true);
                            leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                        }
                    }
                    else if (leadPoint_1.LeadOutLength == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool);
                        double double_2 = shapeAngle2 + leadPoint_1.LeadOutAngle;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutLength, double_2, bool0: true);
                    }
                }
                else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)idrawObject_0;
                    if (!bool_0)
                    {
                        switch (tryLeadAt_0)
                        {
                            case CommonEnums.TryLeadAt.PointAt315Angle:
                                {
                                    UnitPoint unitPoint3 = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy_0, curveTool);
                                    if (!unitPoint3.IsEmpty || unitPoint3 != UnitPoint.Empty)
                                    {
                                        bool_0 = !ShapeHelper.IsStartOrEndPoint(curveTool, unitPoint3) && unitPoint_0.EqualsInPrecision4(unitPoint3);
                                    }
                                    break;
                                }
                            case CommonEnums.TryLeadAt.MidPoint:
                                bool_0 = unitPoint_0.EqualsInPrecision4(curveTool.CurveParam.ArcCenter);
                                break;
                            case CommonEnums.TryLeadAt.StartPoint:
                            case CommonEnums.TryLeadAt.EndPoint:
                            case CommonEnums.TryLeadAt.IntersectionPoint:
                            default:
                                break;
                        }
                    }
                    if (leadPoint_1.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint_1.LeadOutLength == 0.0 && leadPoint_1.LeadOutRadius == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint_1.LeadOutLength / (Math.PI * 2.0 * leadPoint_1.LeadOutRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), leadPoint_1.LeadOutRadius, bool0: false);
                            double double_3 = num4 + num3 + 180.0;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, leadPoint_1.LeadOutRadius, double_3, bool0: true);
                            leadPoint_1.LeadOutArcCenterPoint = unitPoint4;
                        }
                    }
                    else if (leadPoint_1.LeadOutLength == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double double_4 = num5 - 90.0 + leadPoint_1.LeadOutAngle;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutLength, double_4, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadsOnCircleAtPoint(LeadPoint leadPoint_1, IDrawObject idrawObject_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, ref bool bool_0, ref bool bool_1, ref bool bool_2, CommonEnums.LeadLocationStrategy leadLocationStrategy_0)
        {
            if (leadPoint_1 != null && idrawObject_0 != null && !(unitPoint_0 == UnitPoint.Empty))
            {
                bool_0 = false;
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                CircleTool circleTool = idrawObject_0 as CircleTool ?? throw new InvalidOperationException();
                int num = -45;
                int num2 = 45;
                int num3 = 8;
                switch (leadLocationStrategy_0)
                {
                    case CommonEnums.LeadLocationStrategy.BottomRight:
                    case CommonEnums.LeadLocationStrategy.RightBottom:
                        num = -45;
                        break;
                    case CommonEnums.LeadLocationStrategy.BottomLeft:
                    case CommonEnums.LeadLocationStrategy.LeftBottom:
                        num = 225;
                        break;
                    case CommonEnums.LeadLocationStrategy.TopLeft:
                    case CommonEnums.LeadLocationStrategy.LeftTop:
                        num = 135;
                        break;
                    case CommonEnums.LeadLocationStrategy.TopRight:
                    case CommonEnums.LeadLocationStrategy.RightTop:
                        num = 45;
                        break;
                    default:
                        break;
                }
                int num4 = 0;
                while (true)
                {
                    if (num4 < num3)
                    {
                        if (num == -45)
                        {
                            num = 315;
                        }
                        leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, bool0: true);
                        if (leadPoint_1.IsLeadInAsArcSelected)
                        {
                            if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num5 = leadPoint_1.LeadInLength / (Math.PI * 2.0 * leadPoint_1.LeadInRadius) * 360.0;
                                num5 = num + 180 - num5;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadPoint_1.LeadInRadius, bool0: false);
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_1.LeadInRadius, num5, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint;
                            }
                        }
                        else if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double double_ = num + 90 - leadPoint_1.LeadInAngle;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInLength, double_, bool0: true);
                        }
                        if (leadPoint_1.IsLeadOutAsArcSelected)
                        {
                            if (leadPoint_1.LeadOutLength == 0.0 && leadPoint_1.LeadOutRadius == 0.0)
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num6 = leadPoint_1.LeadOutLength / (Math.PI * 2.0 * leadPoint_1.LeadOutRadius) * 360.0;
                                num6 = num - 180 + num6;
                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadPoint_1.LeadOutRadius, bool0: false);
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadPoint_1.LeadOutRadius, num6, bool0: true);
                                leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                            }
                        }
                        else if (leadPoint_1.LeadOutLength == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double double_2 = num - 90 + leadPoint_1.LeadOutAngle;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutLength, double_2, bool0: true);
                        }
                        bool flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: false);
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
                            break;
                        }
                        if (num == 315)
                        {
                            num = -45;
                        }
                        num += num2;
                        num4++;
                        continue;
                    }
                    return false;
                }
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                double num7 = num + 180.0;
                CurveParameter curveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, num7)
                {
                    Direction = CommonEnums.EArc3PDirection.kCW
                };
                CurveParameter curveParameter_ = curveParameter;
                CurveTool curve = CurveTool.GetCurve(curveParameter_);
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(curve);
                CurveParameter curveParameter2 = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num7, num)
                {
                    Direction = CommonEnums.EArc3PDirection.kCW
                };
                CurveParameter curveParameter_2 = curveParameter2;
                CurveTool curve2 = CurveTool.GetCurve(curveParameter_2);
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(curve2);
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                UpdatePiercingHole(leadPoint_1);
                return true;
            }
            return false;
        }

        public static bool GetInnerCloseShapeLeadPoint(LeadPoint leadPoint1, IReadOnlyList<CAMShapeTool> list0, bool bool0, bool bool1, Func<bool>? func4, bool bool2 = false)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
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
            List<IDrawObject> list_2 = [];
            list_2 = CuttingOrderHelper.GetRightBottomObjects(list_1);
            list_2 = [.. list_2.Where(idrawObject_0 => !LeadHelper.HasMicroJoint(idrawObject_0))];
            if (list_2.Count == 0)
            {
                list_2 = list_1;
            }
            bool bool_3 = false;
            int count = list_2.Count;
            int int_0 = 0;
            while (true)
            {
                if (int_0 < count)
                {
                    int int_1 = closeShapeTool2.CloseShapeParam.DrawingObjects.FindIndex(idrawObject_0 => idrawObject_0.Id == list_2[int_0].Id);
                    bool flag = TryPlaceLeadsAtShape(list_1, int_1, closeShapeTool, closeShapeTool2, list0, ref leadPoint1, ref bool0, ref bool_3);
                    if (bool2 && flag)
                    {
                        List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint1.DrawObjects, leadPoint1.CuttingDirection, bool2: false, bool3: false);
                        if (list == null)
                        {
                            flag = false;
                        }
                        if (flag && list is not null)
                        {
                            leadPoint1.DrawObjects.Clear();
                            leadPoint1.DrawObjects.AddRange(list);
                            flag = LeadStrategyHelper.TryApplyLeadBevels(leadPoint1);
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
                    if (!flag)
                    {
                        leadPoint1.DrawObjects.Clear();
                        leadPoint1.DrawObjects.AddRange(list_1);
                        closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                    }
                    if (bool_3 && int_0 == count - 1 && bool1 && func4 != null)
                    {
                        _ = func4();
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

        private static bool TryPlaceLeadsAtShape(List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            IDrawObject drawObject = list_0[int_0];
            bool flag;
            if (drawObject.ObjectType == CommonEnums.EShape.Circle)
            {
                flag = TryPlaceLeadsOnCircle(leadPoint_1, drawObject, closeShapeTool_0, closeShapeTool_1, list_1, ref bool_0, ref bool_1);
            }
            else
            {
                bool flag2 = TryPlaceLeadInAtLineMiddle(leadPoint_1, drawObject, closeShapeTool_0);
                bool flag3 = TryPlaceLeadOutAtLineMiddle(leadPoint_1, drawObject, closeShapeTool_0);
                if (!flag2 && !flag3)
                {
                    return false;
                }
                flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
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
                if (flag)
                {
                    List<IDrawObject> list = ShapeHelper.SplitObject(leadPoint_1.LiloPointOnShape, drawObject);
                    if (list.Count > 1)
                    {
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.InsertRange(int_0, list);
                        _ = closeShapeTool_1.CloseShapeParam.DrawingObjects.Remove(drawObject);
                        int_0 = ShapeHelper.GetNextIndex(int_0, closeShapeTool_1.CloseShapeParam.DrawingObjects.Count);
                    }
                    List<IDrawObject> collection = ShapeHelper.ReOrderShapes(int_0, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(collection);
                    UpdatePiercingHole(leadPoint_1);
                }
            }
            return flag;
        }

        internal static bool TryPlaceLeadsAtShapeStart(List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref LeadPoint leadPoint_1)
        {
            if (int_0 < 0)
            {
                return false;
            }
            IDrawObject drawObject = list_0[int_0];
            if (drawObject == null)
            {
                return false;
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                LineTool lineTool = drawObject as LineTool ?? throw new InvalidOperationException();
                leadPoint_1.LiloPointOnShape = lineTool.LineParam.StartPoint;
                if (leadPoint_1.IsLeadInAsArcSelected)
                {
                    if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                        double num = leadPoint_1.LeadInLength / (Math.PI * 2.0 * leadPoint_1.LeadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint_1.LeadInRadius, bool0: false);
                        double num2 = LineHelper.LineAngle(unitPoint, leadPoint_1.LiloPointOnShape);
                        double double_ = num2 - num;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_1.LeadInRadius, double_, bool0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                    }
                }
                else if (leadPoint_1.LeadInLength == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool);
                    double double_2 = shapeAngle2 + 180.0 - leadPoint_1.LeadInAngle;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInLength, double_2, bool0: true);
                }
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool = (CurveTool)drawObject;
                leadPoint_1.LiloPointOnShape = curveTool.CurveParam.StartPoint;
                if (leadPoint_1.IsLeadInAsArcSelected)
                {
                    if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num3 = leadPoint_1.LeadInLength / (Math.PI * 2.0 * leadPoint_1.LeadInRadius) * 360.0;
                        double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                        {
                            num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180.0), leadPoint_1.LeadInRadius, bool0: false);
                        double double_3 = num4 - num3;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadPoint_1.LeadInRadius, double_3, bool0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                    }
                }
                else if (leadPoint_1.LeadInLength == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                    {
                        num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                    }
                    double double_4 = num5 - 90.0 - leadPoint_1.LeadInAngle;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInLength, double_4, bool0: true);
                }
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                LineTool lineTool2 = drawObject as LineTool ?? throw new InvalidOperationException();
                leadPoint_1.LiloPointOnShape = lineTool2.LineParam.StartPoint;
                if (leadPoint_1.IsLeadOutAsArcSelected)
                {
                    if (leadPoint_1.LeadOutLength == 0.0 && leadPoint_1.LeadOutRadius == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle3 = ShapeHelper.GetShapeAngle(lineTool2);
                        double num6 = leadPoint_1.LeadOutLength / (Math.PI * 2.0 * leadPoint_1.LeadOutRadius) * 360.0;
                        UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle3 + 90.0), leadPoint_1.LeadOutRadius, bool0: false);
                        double num7 = LineHelper.LineAngle(unitPoint3, leadPoint_1.LiloPointOnShape);
                        double double_5 = num7 + num6;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, leadPoint_1.LeadOutRadius, double_5, bool0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint3;
                    }
                }
                else if (leadPoint_1.LeadOutLength == 0.0)
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double shapeAngle4 = ShapeHelper.GetShapeAngle(lineTool2);
                    double double_6 = shapeAngle4 + leadPoint_1.LeadOutAngle;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutLength, double_6, bool0: true);
                }
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool2 = (CurveTool)drawObject;
                leadPoint_1.LiloPointOnShape = curveTool2.CurveParam.StartPoint;
                if (leadPoint_1.IsLeadOutAsArcSelected)
                {
                    if (leadPoint_1.LeadOutLength == 0.0 && leadPoint_1.LeadOutRadius == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num8 = leadPoint_1.LeadOutLength / (Math.PI * 2.0 * leadPoint_1.LeadOutRadius) * 360.0;
                        double num9 = LineHelper.LineAngle(curveTool2.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool2))
                        {
                            num9 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool2.CurveParam.CenterPoint);
                        }
                        UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num9 + 180.0), leadPoint_1.LeadOutRadius, bool0: false);
                        double double_7 = num9 + num8;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, leadPoint_1.LeadOutRadius, double_7, bool0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint4;
                    }
                }
                else if (leadPoint_1.LeadOutLength == 0.0)
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num10 = LineHelper.LineAngle(curveTool2.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool2))
                    {
                        num10 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool2.CurveParam.CenterPoint);
                    }
                    double double_8 = num10 + 90.0 + leadPoint_1.LeadOutAngle;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutLength, double_8, bool0: true);
                }
            }
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint_1);
            return true;
        }

        private static bool TryPlaceLeadInAtLineMiddle(LeadPoint leadPoint_1, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0)
        {
            if (leadPoint_1 != null && idrawObject_0 != null)
            {
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = idrawObject_0 as LineTool ?? throw new InvalidOperationException();
                    leadPoint_1.LiloPointOnShape = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    if (leadPoint_1.IsLeadInAsArcSelected)
                    {
                        if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                            double num = leadPoint_1.LeadInLength / (Math.PI * 2.0 * leadPoint_1.LeadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint_1.LeadInRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(unitPoint, leadPoint_1.LiloPointOnShape);
                            double double_ = num2 - num;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_1.LeadInRadius, double_, bool0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        }
                    }
                    else if (leadPoint_1.LeadInLength == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool);
                        double double_2 = shapeAngle2 + 180.0 - leadPoint_1.LeadInAngle;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInLength, double_2, bool0: true);
                    }
                }
                else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)idrawObject_0;
                    leadPoint_1.LiloPointOnShape = curveTool.CurveParam.ArcCenter;
                    if (leadPoint_1.IsLeadInAsArcSelected)
                    {
                        if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint_1.LeadInLength / (Math.PI * 2.0 * leadPoint_1.LeadInRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180.0), leadPoint_1.LeadInRadius, bool0: false);
                            double double_3 = num4 - num3;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadPoint_1.LeadInRadius, double_3, bool0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                        }
                    }
                    else if (leadPoint_1.LeadInLength == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double double_4 = num5 - 90.0 - leadPoint_1.LeadInAngle;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInLength, double_4, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadOutAtLineMiddle(LeadPoint leadPoint_1, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0)
        {
            if (leadPoint_1 != null && idrawObject_0 != null)
            {
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = idrawObject_0 as LineTool ?? throw new InvalidOperationException();
                    leadPoint_1.LiloPointOnShape = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    if (leadPoint_1.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint_1.LeadOutLength == 0.0 && leadPoint_1.LeadOutRadius == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                            double num = leadPoint_1.LeadOutLength / (Math.PI * 2.0 * leadPoint_1.LeadOutRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint_1.LeadOutRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(unitPoint, leadPoint_1.LiloPointOnShape);
                            double double_ = num2 + num;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_1.LeadOutRadius, double_, bool0: true);
                            leadPoint_1.LeadOutArcCenterPoint = unitPoint;
                        }
                    }
                    else if (leadPoint_1.LeadOutLength == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool);
                        double double_2 = shapeAngle2 + leadPoint_1.LeadOutAngle;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutLength, double_2, bool0: true);
                    }
                }
                else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)idrawObject_0;
                    leadPoint_1.LiloPointOnShape = curveTool.CurveParam.ArcCenter;
                    if (leadPoint_1.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint_1.LeadOutLength == 0.0 && leadPoint_1.LeadOutRadius == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint_1.LeadOutLength / (Math.PI * 2.0 * leadPoint_1.LeadOutRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180.0), leadPoint_1.LeadOutRadius, bool0: false);
                            double double_3 = num4 + num3;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadPoint_1.LeadOutRadius, double_3, bool0: true);
                            leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                        }
                    }
                    else if (leadPoint_1.LeadOutLength == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double double_4 = num5 + 90.0 + leadPoint_1.LeadOutAngle;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutLength, double_4, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadsOnCircle(LeadPoint leadPoint_1, IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IReadOnlyList<CAMShapeTool> list_0, ref bool bool_0, ref bool bool_1)
        {
            if (leadPoint_1 != null && idrawObject_0 != null)
            {
                CircleTool circleTool = idrawObject_0 as CircleTool ?? throw new InvalidOperationException();
                int num = -45;
                int num2 = 45;
                int num3 = 8;
                int num4 = 0;
                while (true)
                {
                    if (num4 < num3)
                    {
                        if (num == -45)
                        {
                            num = 315;
                        }
                        leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, bool0: true);
                        if (leadPoint_1.IsLeadInAsArcSelected)
                        {
                            if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num5 = leadPoint_1.LeadInLength / (Math.PI * 2.0 * leadPoint_1.LeadInRadius) * 360.0;
                                num5 = num - num5;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180), leadPoint_1.LeadInRadius, bool0: false);
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_1.LeadInRadius, num5, bool0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint;
                            }
                        }
                        else if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double double_ = num - 90 - leadPoint_1.LeadInAngle;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInLength, double_, bool0: true);
                        }
                        if (leadPoint_1.IsLeadOutAsArcSelected)
                        {
                            if (leadPoint_1.LeadOutLength == 0.0 && leadPoint_1.LeadOutRadius == 0.0)
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num6 = leadPoint_1.LeadOutLength / (Math.PI * 2.0 * leadPoint_1.LeadOutRadius) * 360.0;
                                num6 = num + num6;
                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180), leadPoint_1.LeadOutRadius, bool0: false);
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadPoint_1.LeadOutRadius, num6, bool0: true);
                                leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                            }
                        }
                        else if (leadPoint_1.LeadOutLength == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double double_2 = num + 90 + leadPoint_1.LeadOutAngle;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutLength, double_2, bool0: true);
                        }
                        bool flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool0: true);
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
                        if (num == 315)
                        {
                            num = -45;
                        }
                        num += num2;
                        num4++;
                        continue;
                    }
                    return false;
                }
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                double num7 = num + 180.0;
                CurveParameter curveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, num7)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW
                };
                CurveParameter curveParameter_ = curveParameter;
                CurveTool curve = CurveTool.GetCurve(curveParameter_);
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(curve);
                CurveParameter curveParameter2 = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num7, num)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW
                };
                CurveParameter curveParameter_2 = curveParameter2;
                CurveTool curve2 = CurveTool.GetCurve(curveParameter_2);
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(curve2);
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                UpdatePiercingHole(leadPoint_1);
                return true;
            }
            return false;
        }

        public static bool GetMicroJointCloseShapeLeadPoint(LeadPoint leadPoint1, CloseShapeTool? closeShapeTool0, IReadOnlyList<CAMShapeTool> list0, ref bool bool0, bool bool2)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list = [.. drawingObjects];
            leadPoint1.DrawObjects.Clear();
            leadPoint1.DrawObjects.AddRange(list);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            list = [.. list.Where(idrawObject_0 => !LeadHelper.HasMicroJoint(idrawObject_0))];
            bool bool_3 = false;
            return TryPlaceMicroJointLeadsAtEnds(list, closeShapeTool0, list0, ref leadPoint1, ref bool0, ref bool_3, bool2);
        }

        public static bool GetMicroJointLeadForCutEdgeNotCutEdge(LeadPoint leadPoint1, CloseShapeTool? closeShapeTool0, IReadOnlyList<CAMShapeTool> list0, ref bool bool0, bool bool2)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint1.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list = [.. drawingObjects];
            leadPoint1.DrawObjects.Clear();
            leadPoint1.DrawObjects.AddRange(list);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            list = [.. list.Where(idrawObject_0 => !LeadHelper.HasMicroJoint(idrawObject_0))];
            bool bool_3 = false;
            return TryPlaceCutEdgeLeadsAtEnds(list, closeShapeTool0, list0, ref leadPoint1, ref bool0, ref bool_3, bool2);
        }

        public static bool UpdateMicroJointCloseShapeLeadInOrLeadOut(LeadPoint leadPoint1, IDrawObject idrawObject0, CloseShapeTool? closeShapeTool0, Configuration configuration0, IReadOnlyList<CAMShapeTool> list0, bool bool0, bool bool1, ref bool bool2, bool bool3)
        {
            ArgumentNullException.ThrowIfNull(leadPoint1);
            ArgumentNullException.ThrowIfNull(configuration0);
            LeadSettings leadSettings_ = bool3 ? configuration0.AlternativeLeadSettings : configuration0.DefaultLeadSettings;
            ApplyLeadSettings(leadPoint1, leadSettings_, bool0);
            bool flag;
            _ = bool0
                ? TryPlaceLeadInAtStart(leadPoint1, idrawObject0, closeShapeTool0, bool_0: true)
                : TryPlaceLeadOutAtEnd(leadPoint1, idrawObject0, closeShapeTool0, bool_0: true);
            flag = !bool1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool0, ref leadPoint1, bool0: false);
            if (!flag)
            {
                flag = false;
                bool2 = true;
            }
            if (bool1 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint1, list0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool2 = true;
                }
            }
            return flag;
        }

        private static bool TryPlaceMicroJointLeadsAtEnds(List<IDrawObject> list_0, CloseShapeTool? closeShapeTool_0, IReadOnlyList<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_3)
        {
            IDrawObject drawObject = list_0.First();
            IDrawObject drawObject2 = list_0.Last();
            if (drawObject != null && drawObject2 != null)
            {
                bool flag = TryPlaceLeadInAtStart(leadPoint_1, drawObject, closeShapeTool_0, bool_3);
                bool flag2 = TryPlaceLeadOutAtEnd(leadPoint_1, drawObject2, closeShapeTool_0, bool_3);
                if (!flag && !flag2)
                {
                    return false;
                }
                bool flag3 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, !bool_3);
                if (!flag3)
                {
                    flag3 = false;
                    bool_1 = true;
                }
                if (bool_0 && flag3)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                    {
                        flag3 = true;
                    }
                    else
                    {
                        flag3 = false;
                        bool_1 = true;
                    }
                }
                UpdatePiercingHole(leadPoint_1);
                return flag3;
            }
            return false;
        }

        private static bool TryPlaceCutEdgeLeadsAtEnds(List<IDrawObject> list_0, CloseShapeTool? closeShapeTool_0, IReadOnlyList<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_3)
        {
            IDrawObject drawObject = list_0.First();
            IDrawObject drawObject2 = list_0.Last();
            if (drawObject != null && drawObject2 != null)
            {
                bool flag = TryPlaceLeadInAtStart(leadPoint_1, drawObject, closeShapeTool_0, bool_3);
                bool flag2 = TryPlaceLeadOutAtEnd(leadPoint_1, drawObject2, closeShapeTool_0, bool_3);
                if (!flag && !flag2)
                {
                    return false;
                }
                bool flag3 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, !bool_3);
                if (!flag3)
                {
                    flag3 = false;
                    bool_1 = true;
                    LeadHelper.SetLeadDistortionWarning(bool_2: true);
                }
                if (bool_0 && flag3)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                    {
                    }
                    else
                    {
                        bool_1 = true;
                    }
                }
                UpdatePiercingHole(leadPoint_1);
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadInAtStart(LeadPoint leadPoint_1, IDrawObject idrawObject_0, CloseShapeTool? closeShapeTool_0, bool bool_0)
        {
            if (leadPoint_1 != null && idrawObject_0 != null)
            {
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool idrawObject_1 = idrawObject_0 as LineTool ?? throw new InvalidOperationException();
                    leadPoint_1.LiPointOnShape = ShapeHelper.GetStartPoint(idrawObject_1);
                    if (leadPoint_1.IsLeadInAsArcSelected)
                    {
                        if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_1);
                            double num = leadPoint_1.LeadInLength / (Math.PI * 2.0 * leadPoint_1.LeadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint_1.LeadInRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(unitPoint, leadPoint_1.LiPointOnShape);
                            double double_ = num2 - num;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_1.LeadInRadius, double_, bool0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        }
                    }
                    else if (leadPoint_1.LeadInLength == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_1);
                        double double_2 = shapeAngle2 + 180.0 - leadPoint_1.LeadInAngle;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiPointOnShape, leadPoint_1.LeadInLength, double_2, bool0: true);
                    }
                }
                else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)idrawObject_0;
                    leadPoint_1.LiPointOnShape = ShapeHelper.GetStartPoint(curveTool);
                    if (leadPoint_1.IsLeadInAsArcSelected)
                    {
                        if (leadPoint_1.LeadInLength == 0.0 && leadPoint_1.LeadInRadius == 0.0)
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint_1.LeadInLength / (Math.PI * 2.0 * leadPoint_1.LeadInRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint_1.LiPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiPointOnShape, bool_0 ? ConversionHelper.DegressToRadians(num4) : ConversionHelper.DegressToRadians(num4 + 180.0), leadPoint_1.LeadInRadius, bool0: false);
                            double double_3 = bool_0 ? (num4 - num3 + 180.0) : (num4 - num3);
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadPoint_1.LeadInRadius, double_3, bool0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                        }
                    }
                    else if (leadPoint_1.LeadInLength == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LiPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint_1.LiPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double double_4 = bool_0 ? (num5 + 90.0 - leadPoint_1.LeadInAngle) : (num5 - 90.0 - leadPoint_1.LeadInAngle);
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiPointOnShape, leadPoint_1.LeadInLength, double_4, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadOutAtEnd(LeadPoint leadPoint_1, IDrawObject idrawObject_0, CloseShapeTool? closeShapeTool_0, bool bool_0)
        {
            if (leadPoint_1 != null && idrawObject_0 != null)
            {
                if (idrawObject_0.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool idrawObject_1 = idrawObject_0 as LineTool ?? throw new InvalidOperationException();
                    leadPoint_1.LoPointOnShape = ShapeHelper.GetEndPoint(idrawObject_1);
                    if (leadPoint_1.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint_1.LeadOutLength == 0.0 && leadPoint_1.LeadOutRadius == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LoPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LoPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_1);
                            double num = leadPoint_1.LeadOutLength / (Math.PI * 2.0 * leadPoint_1.LeadOutRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint_1.LeadOutRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(unitPoint, leadPoint_1.LoPointOnShape);
                            double double_ = num2 + num;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_1.LeadOutRadius, double_, bool0: true);
                            leadPoint_1.LeadOutArcCenterPoint = unitPoint;
                        }
                    }
                    else if (leadPoint_1.LeadOutLength == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LoPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LoPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_1);
                        double double_2 = shapeAngle2 + leadPoint_1.LeadOutAngle;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LoPointOnShape, leadPoint_1.LeadOutLength, double_2, bool0: true);
                    }
                }
                else if (idrawObject_0.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)idrawObject_0;
                    leadPoint_1.LoPointOnShape = ShapeHelper.GetEndPoint(curveTool);
                    if (leadPoint_1.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint_1.LeadOutLength == 0.0 && leadPoint_1.LeadOutRadius == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LoPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LoPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint_1.LeadOutLength / (Math.PI * 2.0 * leadPoint_1.LeadOutRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LoPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint_1.LoPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LoPointOnShape, bool_0 ? ConversionHelper.DegressToRadians(num4) : ConversionHelper.DegressToRadians(num4 + 180.0), leadPoint_1.LeadOutRadius, bool0: false);
                            double double_3 = bool_0 ? (num4 + num3 + 180.0) : (num4 + num3);
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadPoint_1.LeadOutRadius, double_3, bool0: true);
                            leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                        }
                    }
                    else if (leadPoint_1.LeadOutLength == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LoPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LoPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_1.LoPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint_1.LoPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double double_4 = bool_0 ? (num5 - 90.0 + leadPoint_1.LeadOutAngle) : (num5 + 90.0 + leadPoint_1.LeadOutAngle);
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LoPointOnShape, leadPoint_1.LeadOutLength, double_4, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        public static bool ExtendObjects(IDrawObject idrawObject0, IDrawObject idrawObject1, IList<UnitPoint>? list0 = null)
        {
            if (idrawObject0 != null && idrawObject1 != null)
            {
                if (idrawObject0.ObjectType == CommonEnums.EShape.Line && idrawObject1.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = idrawObject0 as LineTool ?? throw new InvalidOperationException();
                    LineTool lineTool2 = idrawObject1 as LineTool ?? throw new InvalidOperationException();
                    UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool2, lineTool, bool0: true, bool1: true);
                    if (unitPoint == UnitPoint.Empty)
                    {
                        return false;
                    }
                    if (list0 != null)
                    {
                        list0.Add(lineTool2.LineParam.StartPoint);
                        list0.Add(lineTool2.LineParam.EndPoint);
                        list0.Add(lineTool.LineParam.StartPoint);
                        list0.Add(lineTool.LineParam.EndPoint);
                    }
                    lineTool2.LineParam.EndPoint = unitPoint;
                    lineTool.LineParam.StartPoint = unitPoint;
                }
                else if (idrawObject0.ObjectType == CommonEnums.EShape.Line && idrawObject1.ObjectType == CommonEnums.EShape.Curve)
                {
                    LineTool lineTool3 = idrawObject0 as LineTool ?? throw new InvalidOperationException();
                    CurveTool curveTool = (CurveTool)idrawObject1;
                    UnitPoint unitPoint_ = UnitPoint.Empty;
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool, lineTool3, ref unitPoint_, ref unitPoint_2, bool0: false) == 0)
                    {
                        return false;
                    }
                    UnitPoint unitPoint2 = unitPoint_;
                    if (list0 != null)
                    {
                        list0.Add(curveTool.CurveParam.StartPoint);
                        list0.Add(curveTool.CurveParam.EndPoint);
                        list0.Add(lineTool3.LineParam.StartPoint);
                        list0.Add(lineTool3.LineParam.EndPoint);
                    }
                    curveTool.CurveParam.EndPoint = unitPoint2;
                    lineTool3.LineParam.StartPoint = unitPoint2;
                }
                else if (idrawObject0.ObjectType == CommonEnums.EShape.Curve && idrawObject1.ObjectType == CommonEnums.EShape.Line)
                {
                    CurveTool curveTool2 = (CurveTool)idrawObject0;
                    LineTool lineTool4 = idrawObject1 as LineTool ?? throw new InvalidOperationException();
                    UnitPoint unitPoint_3 = UnitPoint.Empty;
                    UnitPoint unitPoint_4 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool2, lineTool4, ref unitPoint_3, ref unitPoint_4, bool0: true) == 0)
                    {
                        return false;
                    }
                    UnitPoint unitPoint3 = unitPoint_3;
                    lineTool4.LineParam.EndPoint = unitPoint3;
                    curveTool2.CurveParam.StartPoint = unitPoint3;
                }
                else if (idrawObject0.ObjectType == CommonEnums.EShape.Curve && idrawObject1.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool3 = (CurveTool)idrawObject0;
                    CurveTool curveTool4 = (CurveTool)idrawObject1;
                    UnitPoint unitPoint_5 = UnitPoint.Empty;
                    UnitPoint unitPoint_6 = UnitPoint.Empty;
                    if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(curveTool4, curveTool3, ref unitPoint_5, ref unitPoint_6) == 0 || unitPoint_5 == UnitPoint.Empty)
                    {
                        return false;
                    }
                    UnitPoint unitPoint4 = unitPoint_5;
                    if (ShapeHelper.IsObjectsConnected(curveTool4, curveTool3))
                    {
                        double double_ = 0.01;
                        UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(curveTool4, curveTool3, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint != UnitPoint.Empty)
                        {
                            if (unitPoint_5.EqualsInPrecision(connectionPoint, double_) && !unitPoint_6.EqualsInPrecision(connectionPoint, double_))
                            {
                                unitPoint4 = unitPoint_6;
                            }
                            else if (unitPoint_6.EqualsInPrecision(connectionPoint, double_) && !unitPoint_6.EqualsInPrecision(connectionPoint, double_))
                            {
                                unitPoint4 = unitPoint_5;
                            }
                        }
                        else
                        {
                            unitPoint4 = IntersectionHelper.ChooseCurveCurveIntersection(curveTool4, curveTool3, unitPoint_5, unitPoint_6);
                        }
                    }
                    else
                    {
                        unitPoint4 = IntersectionHelper.ChooseCurveCurveIntersection(curveTool4, curveTool3, unitPoint_5, unitPoint_6);
                    }
                    if (unitPoint4 == UnitPoint.Empty)
                    {
                        return false;
                    }
                    if (list0 != null)
                    {
                        list0.Add(curveTool4.CurveParam.StartPoint);
                        list0.Add(curveTool4.CurveParam.EndPoint);
                        list0.Add(curveTool3.CurveParam.StartPoint);
                        list0.Add(curveTool3.CurveParam.EndPoint);
                    }
                    curveTool4.CurveParam.EndPoint = unitPoint4;
                    curveTool3.CurveParam.StartPoint = unitPoint4;
                }
                return true;
            }
            return false;
        }

        public static void ReverseExtendObject(IDrawObject? idrawObject0, UnitPoint unitPoint0, UnitPoint unitPoint1)
        {
            if (idrawObject0 != null)
            {
                if (idrawObject0.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = idrawObject0 as LineTool ?? throw new InvalidOperationException();
                    lineTool.LineParam.EndPoint = unitPoint1;
                    lineTool.LineParam.StartPoint = unitPoint0;
                }
                else if (idrawObject0.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)idrawObject0;
                    curveTool.CurveParam.EndPoint = unitPoint1;
                    curveTool.CurveParam.StartPoint = unitPoint0;
                }
            }
        }

        private static void ApplyLeadSettings(LeadPoint leadPoint_1, LeadSettings leadSettings_0, bool bool_0)
        {
            if (bool_0)
            {
                leadPoint_1.LeadInAngle = LeadPoint.NormalizeAngle(leadSettings_0.OuterLeadInAngle);
                leadPoint_1.LeadInRadius = leadSettings_0.OuterLeadInArcRadius;
                leadPoint_1.LeadInLength = leadSettings_0.OuterLeadInLength;
                leadPoint_1.IsLeadInAsArcSelected = leadSettings_0.IsOuterLeadInAsArcSelected;
                if (leadPoint_1.IsLeadInAsArcSelected)
                {
                    leadPoint_1.LeadInLength = leadSettings_0.OuterLeadInArcLength;
                }
            }
            else
            {
                leadPoint_1.LeadOutAngle = LeadPoint.NormalizeAngle(leadSettings_0.OuterLeadOutAngle);
                leadPoint_1.LeadOutRadius = leadSettings_0.OuterLeadOutArcRadius;
                leadPoint_1.LeadOutLength = leadSettings_0.OuterLeadOutLength;
                leadPoint_1.IsLeadOutAsArcSelected = leadSettings_0.IsOuterLeadOutAsArcSelected;
                if (leadPoint_1.IsLeadOutAsArcSelected)
                {
                    leadPoint_1.LeadOutLength = leadSettings_0.OuterLeadOutArcLength;
                }
            }
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint_1)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint_1))
            {
                Configuration configuration = Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint_1, LeadFormulas.Smethod1(configuration, leadPoint_1.IsOuterLead), configuration.IsLaserMachine);
            }
        }

    }
}
