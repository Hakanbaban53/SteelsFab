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
        public static bool GetOuterCloseShapeLeadPoint(LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> camShapes, ref bool isAllowedToValidate, Func<bool>? func4, bool canUseAlternativeLeadSettings, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            bool flag = LoopHelper.HasLoops(leadPoint.DrawObjects);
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
            bool flag9 = false;
            List<IDrawObject> list = [];
            List<LoopDetails> otherLoopDetails = [];
            if (flag)
            {
                otherLoopDetails = LeadHelper.GetLoopDetails(closeShape);
                LeadHelper.RemoveLoops(otherLoopDetails, closeShape.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(otherLoopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(otherLoopDetails, drawObjects);
            }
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
                        loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(unitPoint, otherLoopDetails);
                        if (num == 0)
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
                    int otherDrawObjectIndex = closeShape.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                    if (flag && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(unitPoint))
                    {
                        loopDetails = null;
                        LeadStrategyHelper.RestoreLoops(otherLoopDetails, closeShape, closeShapeTool, drawObjects);
                        otherDrawObjectIndex = closeShape.CloseShapeParam.DrawingObjects.IndexOf(drawObject);
                    }
                    bool outerCloseShapeLeadPoint;
                    if (outerCloseShapeLeadPoint = GetOuterCloseShapeLeadPoint(drawObjects, otherDrawObjectIndex, closeShapeTool, closeShape, camShapes, ref leadPoint, ref isAllowedToValidate, ref flag9, leadLocationStrategy0, tryLeadAt0))
                    {
                        break;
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
                    if (flag)
                    {
                        LeadStrategyHelper.RestoreLoops(otherLoopDetails, closeShape, closeShapeTool, drawObjects);
                    }
                    if (flag9 && num == count - 1 && canUseAlternativeLeadSettings && func4 != null)
                    {
                        _ = func4();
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

        public static bool GetOuterCloseShapeLeadPoint(IList<IDrawObject> drawObjects, int otherDrawObjectIndex, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, IReadOnlyList<CAMShapeTool> camShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool bool1, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(drawObjects);
            ArgumentNullException.ThrowIfNull(secondCloseShape);
            IDrawObject drawObject = drawObjects[otherDrawObjectIndex];
            UnitPoint preferredLeadPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy0, drawObject, tryLeadAt0);
            return TryPlaceLeadsAtPoint(drawObjects, otherDrawObjectIndex, preferredLeadPoint, firstCloseShape, secondCloseShape, camShapes, ref leadPoint, ref isAllowedToValidate, ref bool1, leadLocationStrategy0, tryLeadAt0);
        }

        public static bool GetOuterCloseShapeLeadPoint(LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> camShapes, double hitWidth, int shapeIndexAtPoint, UnitPoint unitPoint0, ref bool isAllowedToValidate, Func<bool>? func4, bool canUseAlternativeLeadSettings, bool isClickedOnLoop, CommonEnums.TryLeadAt tryLeadAt0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            bool flag = LoopHelper.HasLoops(leadPoint.DrawObjects);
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
            int num = shapeIndexAtPoint;
            UnitPoint unitPoint = unitPoint0;
            if (isClickedOnLoop && flag)
            {
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShape);
                LoopDetails? loopDetails2 = LeadHelper.FindLoopBasedOnPoint(unitPoint0, loopDetails, hitWidth);
                if (loopDetails2 == null)
                {
                    return false;
                }
                LeadHelper.RemoveLoop(loopDetails2, closeShape.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoop(loopDetails2, drawObjects);
                closeShapeTool.InvalidateContourRegion();
                unitPoint0 = loopDetails2.MeetPoint;
                shapeIndexAtPoint = ShapeHelper.FindShapeIndexAtPoint(drawObjects, unitPoint0);
                if (shapeIndexAtPoint == -1)
                {
                    shapeIndexAtPoint = num;
                    unitPoint0 = unitPoint;
                    LeadHelper.AddLoop(loopDetails2, closeShape.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoop(loopDetails2, drawObjects);
                    closeShapeTool.InvalidateContourRegion();
                    if (drawObjects[shapeIndexAtPoint].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                }
            }
            bool flag9 = false;
            bool flag2 = TryPlaceLeadsAtPoint(drawObjects, shapeIndexAtPoint, unitPoint0, closeShapeTool, closeShape, camShapes, ref leadPoint, ref isAllowedToValidate, ref flag9, CuttingOrderHelper.GetDefaultLeadLocation(), tryLeadAt0);
            if (!flag2)
            {
                if (flag9 && canUseAlternativeLeadSettings)
                {
                    ArgumentNullException.ThrowIfNull(func4);
                    if (!func4())
                    {
                        throw new LeadPointFailedException();
                    }
                    isAllowedToValidate = false;
                }
                throw new LeadPointFailedException();
            }
            return true;
        }

        public static bool UpdateOuterCloseShapeLeadInOrLeadOut(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool closeShape, Configuration configuration0, IReadOnlyList<CAMShapeTool> camShapes, bool bool0, bool isAllowedToValidate, ref bool leadRejected, bool useAlternativeSettings, CommonEnums.LeadLocationStrategy leadLocationStrategy0, CommonEnums.TryLeadAt tryLeadAt0)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(configuration0);
            bool flag9 = false;
            LeadSettings leadSettings = useAlternativeSettings ? configuration0.AlternativeLeadSettings : configuration0.DefaultLeadSettings;
            ApplyLeadSettings(leadPoint, leadSettings, bool0);
            bool flag;
            _ = bool0
                ? TryPlaceLeadInOnLine(leadPoint, drawObject, leadPoint.LiloPointOnShape, closeShape, ref flag9, leadLocationStrategy0, tryLeadAt0)
                : TryPlaceLeadOutOnLine(leadPoint, drawObject, leadPoint.LiloPointOnShape, closeShape, ref flag9, leadLocationStrategy0, tryLeadAt0);
            flag = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShape, ref leadPoint, bool0: false);
            if (!flag)
            {
                flag = false;
                leadRejected = true;
            }
            if (isAllowedToValidate && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    leadRejected = true;
                }
            }
            return flag;
        }

        private static bool TryPlaceLeadsAtPoint(IList<IDrawObject> drawObjects, int otherDrawObjectIndex, UnitPoint liloPointOnShape, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, IReadOnlyList<CAMShapeTool> camShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool flag10, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
        {
            int previousIndex = ShapeHelper.GetPreviousIndex(otherDrawObjectIndex, drawObjects.Count);
            int nextIndex = ShapeHelper.GetNextIndex(otherDrawObjectIndex, drawObjects.Count);
            IDrawObject drawObject = drawObjects[previousIndex];
            IDrawObject otherDrawObject = drawObjects[otherDrawObjectIndex];
            IDrawObject thirdDrawObject = drawObjects[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag = false;
            bool flag2 = true;
            double value6 = 0.01;
            if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve && !otherDrawObject.ShapeParam.IsGeneratedObject())
            {
                switch (tryLeadAt)
                {
                    case CommonEnums.TryLeadAt.PointAt315Angle:
                        {
                            UnitPoint unitPoint = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy, otherDrawObject);
                            if (unitPoint != UnitPoint.Empty && !ShapeHelper.IsStartOrEndPoint(otherDrawObject, unitPoint, value6) && liloPointOnShape.EqualsInPrecision4(unitPoint))
                            {
                                flag2 = false;
                            }
                            break;
                        }
                    case CommonEnums.TryLeadAt.MidPoint:
                        if (liloPointOnShape.EqualsInPrecision4(((CurveTool)otherDrawObject).CurveParam.ArcCenter))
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
            if (otherDrawObject.ObjectType != CommonEnums.EShape.Circle && flag2)
            {
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter
                                ?? throw new InvalidOperationException();
                            if (liloPointOnShape.IsConnected(curveParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter lineParameter = drawObject.ShapeParam as LineParameter
                                ?? throw new InvalidOperationException();
                            if (liloPointOnShape.IsConnected(lineParameter.EndPoint, connectionTolerance))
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
                    IDrawObject fourthDrawObject = otherDrawObject;
                    otherDrawObject = thirdDrawObject;
                    drawObject = fourthDrawObject;
                    otherDrawObjectIndex = drawObjects.IndexOf(otherDrawObject);
                    liloPointOnShape = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy, otherDrawObject, tryLeadAt);
                    nextIndex = ShapeHelper.GetNextIndex(otherDrawObjectIndex, drawObjects.Count);
                    thirdDrawObject = drawObjects[nextIndex];
                }
            }
            List<IDrawObject> list = [];
            if (flag2)
            {
                if (otherDrawObject.ShapeParam.IsGeneratedObject())
                {
                    otherDrawObjectIndex = drawObjects.IndexOf(otherDrawObject);
                    nextIndex = ShapeHelper.GetNextIndex(otherDrawObjectIndex, drawObjects.Count);
                    thirdDrawObject = drawObjects[nextIndex];
                    list.Add(otherDrawObject);
                    otherDrawObject = thirdDrawObject;
                    otherDrawObjectIndex = drawObjects.IndexOf(otherDrawObject);
                }
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    previousIndex = drawObjects.IndexOf(drawObject);
                    previousIndex = ShapeHelper.GetPreviousIndex(previousIndex, drawObjects.Count);
                    IDrawObject drawObject5 = drawObjects[previousIndex];
                    list.Add(drawObject);
                    drawObject = drawObject5;
                    previousIndex = drawObjects.IndexOf(drawObject);
                }
            }
            IDrawObject? drawObject2 = null;
            IDrawObject? drawObject3 = null;
            List<UnitPoint> unitPoints = [];
            if (list != null && list.Count > 0)
            {
                drawObject2 = drawObject;
                drawObject3 = otherDrawObject;
                if (!ExtendObjects(otherDrawObject, drawObject, unitPoints))
                {
                    return false;
                }
                liloPointOnShape = ShapeHelper.GetStartPoint(otherDrawObject);
            }
            bool flag11 = false;
            bool flag3 = false;
            if (otherDrawObject.ObjectType == CommonEnums.EShape.Circle)
            {
                flag3 = TryPlaceLeadsOnCircleAtPoint(leadPoint, otherDrawObject, liloPointOnShape, firstCloseShape, secondCloseShape, camShapes, ref flag11, ref isAllowedToValidate, ref flag10, leadLocationStrategy);
            }
            else
            {
                bool flag4 = TryPlaceLeadInOnLine(leadPoint, otherDrawObject, liloPointOnShape, firstCloseShape, ref flag11, leadLocationStrategy, tryLeadAt);
                bool flag5 = false;
                flag5 = (!flag11) ? TryPlaceLeadOutOnLine(leadPoint, drawObject, liloPointOnShape, firstCloseShape, ref flag11, leadLocationStrategy, tryLeadAt) : TryPlaceLeadOutOnLine(leadPoint, otherDrawObject, liloPointOnShape, firstCloseShape, ref flag11, leadLocationStrategy, tryLeadAt);
                if (!flag4 && !flag5)
                {
                    return false;
                }
                flag3 = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(firstCloseShape, ref leadPoint, bool0: false);
                if (!flag3)
                {
                    flag3 = false;
                    flag10 = true;
                }
                if (isAllowedToValidate && flag3)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                    {
                        flag3 = true;
                    }
                    else
                    {
                        flag3 = false;
                        flag10 = true;
                    }
                }
                if (flag3)
                {
                    if (list != null && list.Count > 0)
                    {
                        list.ForEach(item =>
                        {
                            _ = secondCloseShape.CloseShapeParam.DrawingObjects.Remove(item);
                        });
                        otherDrawObjectIndex = secondCloseShape.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                    }
                    if (flag11)
                    {
                        List<IDrawObject> otherDrawObjects = ShapeHelper.SplitObject(liloPointOnShape, otherDrawObject);
                        if (otherDrawObjects.Count > 1)
                        {
                            secondCloseShape.CloseShapeParam.DrawingObjects.InsertRange(otherDrawObjectIndex, otherDrawObjects);
                            _ = secondCloseShape.CloseShapeParam.DrawingObjects.Remove(otherDrawObject);
                            otherDrawObjectIndex = ShapeHelper.GetNextIndex(otherDrawObjectIndex, secondCloseShape.CloseShapeParam.DrawingObjects.Count);
                        }
                    }
                    List<IDrawObject> collection = ShapeHelper.ReOrderShapes(otherDrawObjectIndex, secondCloseShape.CloseShapeParam.DrawingObjects);
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(collection);
                    UpdatePiercingHole(leadPoint);
                }
                else if (!unitPoints.IsNullOrEmpty())
                {
                    ReverseExtendObject(drawObject2, unitPoints[0], unitPoints[1]);
                    ReverseExtendObject(drawObject3, unitPoints[2], unitPoints[3]);
                }
            }
            return flag3;
        }

        private static bool TryPlaceLeadInOnLine(LeadPoint leadPoint, IDrawObject drawObject, UnitPoint liloPointOnShape, CloseShapeTool closeShape, ref bool flag9, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
        {
            if (leadPoint != null && drawObject != null && !(liloPointOnShape == UnitPoint.Empty))
            {
                leadPoint.LiloPointOnShape = liloPointOnShape;
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = drawObject as LineTool ?? throw new InvalidOperationException();
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    if (!flag9)
                    {
                        flag9 = liloPointOnShape.Equals(unitPoint);
                    }
                    if (leadPoint.IsLeadInAsArcSelected)
                    {
                        if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                            double num = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadInRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint.LiloPointOnShape);
                            double value6 = num2 - num;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadPoint.LeadInRadius, value6, bool0: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                        }
                    }
                    else if (leadPoint.LeadInLength == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool);
                        double value7 = shapeAngle2 + 180.0 - leadPoint.LeadInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, value7, bool0: true);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    if (!flag9)
                    {
                        switch (tryLeadAt)
                        {
                            case CommonEnums.TryLeadAt.PointAt315Angle:
                                {
                                    UnitPoint cornerPointByStrategy = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy, curveTool);
                                    if (!cornerPointByStrategy.IsEmpty || cornerPointByStrategy != UnitPoint.Empty)
                                    {
                                        flag9 = !ShapeHelper.IsStartOrEndPoint(curveTool, cornerPointByStrategy) && liloPointOnShape.EqualsInPrecision4(cornerPointByStrategy);
                                    }
                                    break;
                                }
                            case CommonEnums.TryLeadAt.MidPoint:
                                flag9 = liloPointOnShape.EqualsInPrecision4(curveTool.CurveParam.ArcCenter);
                                break;
                            case CommonEnums.TryLeadAt.StartPoint:
                            case CommonEnums.TryLeadAt.EndPoint:
                            case CommonEnums.TryLeadAt.IntersectionPoint:
                            default:
                                break;
                        }
                    }
                    if (leadPoint.IsLeadInAsArcSelected)
                    {
                        if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), leadPoint.LeadInRadius, bool0: false);
                            double value8 = num4 - num3 + 180.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadPoint.LeadInRadius, value8, bool0: true);
                            leadPoint.LeadInArcCenterPoint = otherLeadInArcCenterPoint;
                        }
                    }
                    else if (leadPoint.LeadInLength == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double value9 = num5 + 90.0 - leadPoint.LeadInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, value9, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadOutOnLine(LeadPoint leadPoint, IDrawObject drawObject, UnitPoint liloPointOnShape, CloseShapeTool closeShape, ref bool flag9, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
        {
            if (leadPoint != null && drawObject != null && !(liloPointOnShape == UnitPoint.Empty))
            {
                leadPoint.LiloPointOnShape = liloPointOnShape;
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = drawObject as LineTool ?? throw new InvalidOperationException();
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    if (!flag9)
                    {
                        flag9 = liloPointOnShape.Equals(unitPoint);
                    }
                    if (leadPoint.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                            double num = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadOutRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                            double value6 = num2 + num;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, value6, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                        }
                    }
                    else if (leadPoint.LeadOutLength == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool);
                        double value7 = shapeAngle2 + leadPoint.LeadOutAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, value7, bool0: true);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    if (!flag9)
                    {
                        switch (tryLeadAt)
                        {
                            case CommonEnums.TryLeadAt.PointAt315Angle:
                                {
                                    UnitPoint cornerPointByStrategy = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy, curveTool);
                                    if (!cornerPointByStrategy.IsEmpty || cornerPointByStrategy != UnitPoint.Empty)
                                    {
                                        flag9 = !ShapeHelper.IsStartOrEndPoint(curveTool, cornerPointByStrategy) && liloPointOnShape.EqualsInPrecision4(cornerPointByStrategy);
                                    }
                                    break;
                                }
                            case CommonEnums.TryLeadAt.MidPoint:
                                flag9 = liloPointOnShape.EqualsInPrecision4(curveTool.CurveParam.ArcCenter);
                                break;
                            case CommonEnums.TryLeadAt.StartPoint:
                            case CommonEnums.TryLeadAt.EndPoint:
                            case CommonEnums.TryLeadAt.IntersectionPoint:
                            default:
                                break;
                        }
                    }
                    if (leadPoint.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), leadPoint.LeadOutRadius, bool0: false);
                            double value8 = num4 + num3 + 180.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadPoint.LeadOutRadius, value8, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                        }
                    }
                    else if (leadPoint.LeadOutLength == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double value9 = num5 - 90.0 + leadPoint.LeadOutAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, value9, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadsOnCircleAtPoint(LeadPoint leadPoint, IDrawObject drawObject, UnitPoint liloPointOnShape, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, IReadOnlyList<CAMShapeTool> camShapes, ref bool flag9, ref bool isAllowedToValidate, ref bool flag11, CommonEnums.LeadLocationStrategy leadLocationStrategy)
        {
            if (leadPoint != null && drawObject != null && !(liloPointOnShape == UnitPoint.Empty))
            {
                flag9 = false;
                leadPoint.LiloPointOnShape = liloPointOnShape;
                CircleTool circleTool = drawObject as CircleTool ?? throw new InvalidOperationException();
                int num = -45;
                int num2 = 45;
                int num3 = 8;
                switch (leadLocationStrategy)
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
                        leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, bool0: true);
                        if (leadPoint.IsLeadInAsArcSelected)
                        {
                            if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double num5 = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                                num5 = num + 180 - num5;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadPoint.LeadInRadius, bool0: false);
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, num5, bool0: true);
                                leadPoint.LeadInArcCenterPoint = unitPoint;
                            }
                        }
                        else if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double value6 = num + 90 - leadPoint.LeadInAngle;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, value6, bool0: true);
                        }
                        if (leadPoint.IsLeadOutAsArcSelected)
                        {
                            if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double num6 = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                                num6 = num - 180 + num6;
                                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadPoint.LeadOutRadius, bool0: false);
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, num6, bool0: true);
                                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                            }
                        }
                        else if (leadPoint.LeadOutLength == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double value7 = num - 90 + leadPoint.LeadOutAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, value7, bool0: true);
                        }
                        bool flag = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(firstCloseShape, ref leadPoint, bool0: false);
                        if (!flag)
                        {
                            flag = false;
                            flag11 = true;
                        }
                        if (isAllowedToValidate && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                flag11 = true;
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
                secondCloseShape.CloseShapeParam.DrawingObjects.Clear();
                double endAngle = num + 180.0;
                CurveParameter curveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, endAngle)
                {
                    Direction = CommonEnums.EArc3PDirection.kCW
                };
                CurveParameter curveParameter2 = curveParameter;
                CurveTool curve = CurveTool.GetCurve(curveParameter2);
                secondCloseShape.CloseShapeParam.DrawingObjects.Add(curve);
                CurveParameter otherCurveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, endAngle, num)
                {
                    Direction = CommonEnums.EArc3PDirection.kCW
                };
                CurveParameter thirdCurveParameter = otherCurveParameter;
                CurveTool curve2 = CurveTool.GetCurve(thirdCurveParameter);
                secondCloseShape.CloseShapeParam.DrawingObjects.Add(curve2);
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(secondCloseShape.CloseShapeParam.DrawingObjects);
                UpdatePiercingHole(leadPoint);
                return true;
            }
            return false;
        }

        public static bool GetInnerCloseShapeLeadPoint(LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> camShapes, bool isAllowedToValidate, bool canUseAlternativeLeadSettings, Func<bool>? func4, bool hasSideAndBevelTransition = false)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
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
            List<IDrawObject> otherDrawObjects = [];
            otherDrawObjects = CuttingOrderHelper.GetRightBottomObjects(drawObjects);
            otherDrawObjects = [.. otherDrawObjects.Where(drawObject => !LeadHelper.HasMicroJoint(drawObject))];
            if (otherDrawObjects.Count == 0)
            {
                otherDrawObjects = drawObjects;
            }
            bool flag9 = false;
            int count = otherDrawObjects.Count;
            int index3 = 0;
            while (true)
            {
                if (index3 < count)
                {
                    int index = closeShape.CloseShapeParam.DrawingObjects.FindIndex(drawObject2 => drawObject2.Id == otherDrawObjects[index3].Id);
                    bool flag = TryPlaceLeadsAtShape(drawObjects, index, closeShapeTool, closeShape, camShapes, ref leadPoint, ref isAllowedToValidate, ref flag9);
                    if (hasSideAndBevelTransition && flag)
                    {
                        List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: false, bool3: false);
                        if (list == null)
                        {
                            flag = false;
                        }
                        if (flag && list is not null)
                        {
                            leadPoint.DrawObjects.Clear();
                            leadPoint.DrawObjects.AddRange(list);
                            flag = LeadStrategyHelper.TryApplyLeadBevels(leadPoint);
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
                    if (!flag)
                    {
                        leadPoint.DrawObjects.Clear();
                        leadPoint.DrawObjects.AddRange(drawObjects);
                        closeShape.CloseShapeParam.DrawingObjects.Clear();
                        closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                    }
                    if (flag9 && index3 == count - 1 && canUseAlternativeLeadSettings && func4 != null)
                    {
                        _ = func4();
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

        private static bool TryPlaceLeadsAtShape(List<IDrawObject> drawObjects, int index, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, IReadOnlyList<CAMShapeTool> camShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool flag9)
        {
            IDrawObject drawObject = drawObjects[index];
            bool flag;
            if (drawObject.ObjectType == CommonEnums.EShape.Circle)
            {
                flag = TryPlaceLeadsOnCircle(leadPoint, drawObject, firstCloseShape, secondCloseShape, camShapes, ref isAllowedToValidate, ref flag9);
            }
            else
            {
                bool flag2 = TryPlaceLeadInAtLineMiddle(leadPoint, drawObject, firstCloseShape);
                bool flag3 = TryPlaceLeadOutAtLineMiddle(leadPoint, drawObject, firstCloseShape);
                if (!flag2 && !flag3)
                {
                    return false;
                }
                flag = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(firstCloseShape, ref leadPoint, bool0: true);
                if (!flag)
                {
                    flag = false;
                    flag9 = true;
                }
                if (isAllowedToValidate && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        flag9 = true;
                    }
                }
                if (flag)
                {
                    List<IDrawObject> list = ShapeHelper.SplitObject(leadPoint.LiloPointOnShape, drawObject);
                    if (list.Count > 1)
                    {
                        secondCloseShape.CloseShapeParam.DrawingObjects.InsertRange(index, list);
                        _ = secondCloseShape.CloseShapeParam.DrawingObjects.Remove(drawObject);
                        index = ShapeHelper.GetNextIndex(index, secondCloseShape.CloseShapeParam.DrawingObjects.Count);
                    }
                    List<IDrawObject> collection = ShapeHelper.ReOrderShapes(index, secondCloseShape.CloseShapeParam.DrawingObjects);
                    leadPoint.DrawObjects.Clear();
                    leadPoint.DrawObjects.AddRange(collection);
                    UpdatePiercingHole(leadPoint);
                }
            }
            return flag;
        }

        internal static bool TryPlaceLeadsAtShapeStart(List<IDrawObject> drawObjects, int index3, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, ref LeadPoint leadPoint)
        {
            if (index3 < 0)
            {
                return false;
            }
            IDrawObject drawObject = drawObjects[index3];
            if (drawObject == null)
            {
                return false;
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                LineTool lineTool = drawObject as LineTool ?? throw new InvalidOperationException();
                leadPoint.LiloPointOnShape = lineTool.LineParam.StartPoint;
                if (leadPoint.IsLeadInAsArcSelected)
                {
                    if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                        double num = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadInRadius, bool0: false);
                        double num2 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                        double value6 = num2 - num;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, value6, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                    }
                }
                else if (leadPoint.LeadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool);
                    double value7 = shapeAngle2 + 180.0 - leadPoint.LeadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, value7, bool0: true);
                }
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curveTool = (CurveTool)drawObject;
                leadPoint.LiloPointOnShape = curveTool.CurveParam.StartPoint;
                if (leadPoint.IsLeadInAsArcSelected)
                {
                    if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double num3 = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                        double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(firstCloseShape, curveTool))
                        {
                            num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180.0), leadPoint.LeadInRadius, bool0: false);
                        double value8 = num4 - num3;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadPoint.LeadInRadius, value8, bool0: true);
                        leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                    }
                }
                else if (leadPoint.LeadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(firstCloseShape, curveTool))
                    {
                        num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                    }
                    double value9 = num5 - 90.0 - leadPoint.LeadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, value9, bool0: true);
                }
            }
            if (drawObject.ObjectType == CommonEnums.EShape.Line)
            {
                LineTool line = drawObject as LineTool ?? throw new InvalidOperationException();
                leadPoint.LiloPointOnShape = line.LineParam.StartPoint;
                if (leadPoint.IsLeadOutAsArcSelected)
                {
                    if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle3 = ShapeHelper.GetShapeAngle(line);
                        double num6 = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                        UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle3 + 90.0), leadPoint.LeadOutRadius, bool0: false);
                        double num7 = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                        double value10 = num7 + num6;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, value10, bool0: true);
                        leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                    }
                }
                else if (leadPoint.LeadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double shapeAngle4 = ShapeHelper.GetShapeAngle(line);
                    double value11 = shapeAngle4 + leadPoint.LeadOutAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, value11, bool0: true);
                }
            }
            else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
            {
                CurveTool curve = (CurveTool)drawObject;
                leadPoint.LiloPointOnShape = curve.CurveParam.StartPoint;
                if (leadPoint.IsLeadOutAsArcSelected)
                {
                    if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double num8 = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                        double num9 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(firstCloseShape, curve))
                        {
                            num9 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                        }
                        UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num9 + 180.0), leadPoint.LeadOutRadius, bool0: false);
                        double value12 = num9 + num8;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadPoint.LeadOutRadius, value12, bool0: true);
                        leadPoint.LeadOutArcCenterPoint = otherLeadOutArcCenterPoint;
                    }
                }
                else if (leadPoint.LeadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    double num10 = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(firstCloseShape, curve))
                    {
                        num10 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double value13 = num10 + 90.0 + leadPoint.LeadOutAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, value13, bool0: true);
                }
            }
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(secondCloseShape.CloseShapeParam.DrawingObjects);
            UpdatePiercingHole(leadPoint);
            return true;
        }

        private static bool TryPlaceLeadInAtLineMiddle(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool closeShape)
        {
            if (leadPoint != null && drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = drawObject as LineTool ?? throw new InvalidOperationException();
                    leadPoint.LiloPointOnShape = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    if (leadPoint.IsLeadInAsArcSelected)
                    {
                        if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                            double num = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadInRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            double value6 = num2 - num;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, value6, bool0: true);
                            leadPoint.LeadInArcCenterPoint = unitPoint;
                        }
                    }
                    else if (leadPoint.LeadInLength == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool);
                        double value7 = shapeAngle2 + 180.0 - leadPoint.LeadInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, value7, bool0: true);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    leadPoint.LiloPointOnShape = curveTool.CurveParam.ArcCenter;
                    if (leadPoint.IsLeadInAsArcSelected)
                    {
                        if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180.0), leadPoint.LeadInRadius, bool0: false);
                            double value8 = num4 - num3;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadPoint.LeadInRadius, value8, bool0: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                        }
                    }
                    else if (leadPoint.LeadInLength == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double value9 = num5 - 90.0 - leadPoint.LeadInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, value9, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadOutAtLineMiddle(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool closeShape)
        {
            if (leadPoint != null && drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = drawObject as LineTool ?? throw new InvalidOperationException();
                    leadPoint.LiloPointOnShape = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    if (leadPoint.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                            double num = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadOutRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            double value6 = num2 + num;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadOutRadius, value6, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = unitPoint;
                        }
                    }
                    else if (leadPoint.LeadOutLength == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(lineTool);
                        double value7 = shapeAngle2 + leadPoint.LeadOutAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, value7, bool0: true);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    leadPoint.LiloPointOnShape = curveTool.CurveParam.ArcCenter;
                    if (leadPoint.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180.0), leadPoint.LeadOutRadius, bool0: false);
                            double value8 = num4 + num3;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, value8, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                        }
                    }
                    else if (leadPoint.LeadOutLength == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double value9 = num5 + 90.0 + leadPoint.LeadOutAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, value9, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadsOnCircle(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, IReadOnlyList<CAMShapeTool> camShapes, ref bool isAllowedToValidate, ref bool flag9)
        {
            if (leadPoint != null && drawObject != null)
            {
                CircleTool circleTool = drawObject as CircleTool ?? throw new InvalidOperationException();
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
                        leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, bool0: true);
                        if (leadPoint.IsLeadInAsArcSelected)
                        {
                            if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double num5 = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                                num5 = num - num5;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180), leadPoint.LeadInRadius, bool0: false);
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, num5, bool0: true);
                                leadPoint.LeadInArcCenterPoint = unitPoint;
                            }
                        }
                        else if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double value6 = num - 90 - leadPoint.LeadInAngle;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, value6, bool0: true);
                        }
                        if (leadPoint.IsLeadOutAsArcSelected)
                        {
                            if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                            {
                                leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double num6 = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                                num6 = num + num6;
                                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180), leadPoint.LeadOutRadius, bool0: false);
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, num6, bool0: true);
                                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                            }
                        }
                        else if (leadPoint.LeadOutLength == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LiloPointOnShape;
                        }
                        else
                        {
                            double value7 = num + 90 + leadPoint.LeadOutAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, value7, bool0: true);
                        }
                        bool flag = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(firstCloseShape, ref leadPoint, bool0: true);
                        if (!flag)
                        {
                            flag = false;
                            flag9 = true;
                        }
                        if (isAllowedToValidate && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                flag9 = true;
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
                secondCloseShape.CloseShapeParam.DrawingObjects.Clear();
                double endAngle = num + 180.0;
                CurveParameter curveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, endAngle)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW
                };
                CurveParameter curveParameter2 = curveParameter;
                CurveTool curve = CurveTool.GetCurve(curveParameter2);
                secondCloseShape.CloseShapeParam.DrawingObjects.Add(curve);
                CurveParameter otherCurveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, endAngle, num)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW
                };
                CurveParameter thirdCurveParameter = otherCurveParameter;
                CurveTool curve2 = CurveTool.GetCurve(thirdCurveParameter);
                secondCloseShape.CloseShapeParam.DrawingObjects.Add(curve2);
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(secondCloseShape.CloseShapeParam.DrawingObjects);
                UpdatePiercingHole(leadPoint);
                return true;
            }
            return false;
        }

        public static bool GetMicroJointCloseShapeLeadPoint(LeadPoint leadPoint, CloseShapeTool? closeShape, IReadOnlyList<CAMShapeTool> camShapes, ref bool isAllowedToValidate, bool bool2)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list = [.. drawingObjects];
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(list);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            list = [.. list.Where(drawObject => !LeadHelper.HasMicroJoint(drawObject))];
            bool flag9 = false;
            return TryPlaceMicroJointLeadsAtEnds(list, closeShape, camShapes, ref leadPoint, ref isAllowedToValidate, ref flag9, bool2);
        }

        public static bool GetMicroJointLeadForCutEdgeNotCutEdge(LeadPoint leadPoint, CloseShapeTool? closeShape, IReadOnlyList<CAMShapeTool> camShapes, ref bool allowValidation, bool bool2)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            CloseShapeTool? closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool is null)
            {
                return false;
            }
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list = [.. drawingObjects];
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(list);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            list = [.. list.Where(drawObject => !LeadHelper.HasMicroJoint(drawObject))];
            bool flag9 = false;
            return TryPlaceCutEdgeLeadsAtEnds(list, closeShape, camShapes, ref leadPoint, ref allowValidation, ref flag9, bool2);
        }

        public static bool UpdateMicroJointCloseShapeLeadInOrLeadOut(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool? closeShape, Configuration configuration0, IReadOnlyList<CAMShapeTool> camShapes, bool bool0, bool isAllowedToValidate, ref bool bool2, bool canUseAlternativeLeadSettings)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(configuration0);
            LeadSettings leadSettings = canUseAlternativeLeadSettings ? configuration0.AlternativeLeadSettings : configuration0.DefaultLeadSettings;
            ApplyLeadSettings(leadPoint, leadSettings, bool0);
            bool flag;
            _ = bool0
                ? TryPlaceLeadInAtStart(leadPoint, drawObject, closeShape, flag9: true)
                : TryPlaceLeadOutAtEnd(leadPoint, drawObject, closeShape, flag9: true);
            flag = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShape, ref leadPoint, bool0: false);
            if (!flag)
            {
                flag = false;
                bool2 = true;
            }
            if (isAllowedToValidate && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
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

        private static bool TryPlaceMicroJointLeadsAtEnds(List<IDrawObject> drawObjects, CloseShapeTool? closeShape, IReadOnlyList<CAMShapeTool> camShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool flag9, bool flag10)
        {
            IDrawObject drawObject = drawObjects.First();
            IDrawObject otherDrawObject = drawObjects.Last();
            if (drawObject != null && otherDrawObject != null)
            {
                bool flag = TryPlaceLeadInAtStart(leadPoint, drawObject, closeShape, flag10);
                bool flag2 = TryPlaceLeadOutAtEnd(leadPoint, otherDrawObject, closeShape, flag10);
                if (!flag && !flag2)
                {
                    return false;
                }
                bool flag3 = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShape, ref leadPoint, !flag10);
                if (!flag3)
                {
                    flag3 = false;
                    flag9 = true;
                }
                if (isAllowedToValidate && flag3)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                    {
                        flag3 = true;
                    }
                    else
                    {
                        flag3 = false;
                        flag9 = true;
                    }
                }
                UpdatePiercingHole(leadPoint);
                return flag3;
            }
            return false;
        }

        private static bool TryPlaceCutEdgeLeadsAtEnds(List<IDrawObject> drawObjects, CloseShapeTool? closeShape, IReadOnlyList<CAMShapeTool> camShapes, ref LeadPoint leadPoint, ref bool allowValidation, ref bool flag9, bool flag10)
        {
            IDrawObject drawObject = drawObjects.First();
            IDrawObject otherDrawObject = drawObjects.Last();
            if (drawObject != null && otherDrawObject != null)
            {
                bool flag = TryPlaceLeadInAtStart(leadPoint, drawObject, closeShape, flag10);
                bool flag2 = TryPlaceLeadOutAtEnd(leadPoint, otherDrawObject, closeShape, flag10);
                if (!flag && !flag2)
                {
                    return false;
                }
                bool flag3 = !allowValidation || LeadValidationHelper.IsValidLeadInOutPoints(closeShape, ref leadPoint, !flag10);
                if (!flag3)
                {
                    flag3 = false;
                    flag9 = true;
                    LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                }
                if (allowValidation && flag3)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                    {
                    }
                    else
                    {
                        flag9 = true;
                    }
                }
                UpdatePiercingHole(leadPoint);
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadInAtStart(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool? closeShape, bool flag9)
        {
            if (leadPoint != null && drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool line = drawObject as LineTool ?? throw new InvalidOperationException();
                    leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(line);
                    if (leadPoint.IsLeadInAsArcSelected)
                    {
                        if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(line);
                            double num = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadInRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                            double value6 = num2 - num;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, value6, bool0: true);
                            leadPoint.LeadInArcCenterPoint = unitPoint;
                        }
                    }
                    else if (leadPoint.LeadInLength == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(line);
                        double value7 = shapeAngle2 + 180.0 - leadPoint.LeadInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, value7, bool0: true);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(curveTool);
                    if (leadPoint.IsLeadInAsArcSelected)
                    {
                        if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                        {
                            leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                            leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint.LiPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, flag9 ? ConversionHelper.DegressToRadians(num4) : ConversionHelper.DegressToRadians(num4 + 180.0), leadPoint.LeadInRadius, bool0: false);
                            double value8 = flag9 ? (num4 - num3 + 180.0) : (num4 - num3);
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadPoint.LeadInRadius, value8, bool0: true);
                            leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                        }
                    }
                    else if (leadPoint.LeadInLength == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint.LiPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double value9 = flag9 ? (num5 + 90.0 - leadPoint.LeadInAngle) : (num5 - 90.0 - leadPoint.LeadInAngle);
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, value9, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadOutAtEnd(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool? closeShape, bool flag9)
        {
            if (leadPoint != null && drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool line = drawObject as LineTool ?? throw new InvalidOperationException();
                    leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(line);
                    if (leadPoint.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                        }
                        else
                        {
                            double shapeAngle = ShapeHelper.GetShapeAngle(line);
                            double num = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadOutRadius, bool0: false);
                            double num2 = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                            double value6 = num2 + num;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadOutRadius, value6, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = unitPoint;
                        }
                    }
                    else if (leadPoint.LeadOutLength == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                    }
                    else
                    {
                        double shapeAngle2 = ShapeHelper.GetShapeAngle(line);
                        double value7 = shapeAngle2 + leadPoint.LeadOutAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadPoint.LeadOutLength, value7, bool0: true);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(curveTool);
                    if (leadPoint.IsLeadOutAsArcSelected)
                    {
                        if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                        {
                            leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                            leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                        }
                        else
                        {
                            double num3 = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                            double num4 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                num4 = LineHelper.LineAngle(leadPoint.LoPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, flag9 ? ConversionHelper.DegressToRadians(num4) : ConversionHelper.DegressToRadians(num4 + 180.0), leadPoint.LeadOutRadius, bool0: false);
                            double value8 = flag9 ? (num4 + num3 + 180.0) : (num4 + num3);
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, value8, bool0: true);
                            leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                        }
                    }
                    else if (leadPoint.LeadOutLength == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                    }
                    else
                    {
                        double num5 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            num5 = LineHelper.LineAngle(leadPoint.LoPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double value9 = flag9 ? (num5 - 90.0 + leadPoint.LeadOutAngle) : (num5 + 90.0 + leadPoint.LeadOutAngle);
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadPoint.LeadOutLength, value9, bool0: true);
                    }
                }
                return true;
            }
            return false;
        }

        public static bool ExtendObjects(IDrawObject firstDrawObject, IDrawObject secondDrawObject, IList<UnitPoint>? unitPoints = null)
        {
            if (firstDrawObject != null && secondDrawObject != null)
            {
                if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = firstDrawObject as LineTool ?? throw new InvalidOperationException();
                    LineTool firstLine = secondDrawObject as LineTool ?? throw new InvalidOperationException();
                    UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(firstLine, lineTool, bool0: true, bool1: true);
                    if (unitPoint == UnitPoint.Empty)
                    {
                        return false;
                    }
                    if (unitPoints != null)
                    {
                        unitPoints.Add(firstLine.LineParam.StartPoint);
                        unitPoints.Add(firstLine.LineParam.EndPoint);
                        unitPoints.Add(lineTool.LineParam.StartPoint);
                        unitPoints.Add(lineTool.LineParam.EndPoint);
                    }
                    firstLine.LineParam.EndPoint = unitPoint;
                    lineTool.LineParam.StartPoint = unitPoint;
                }
                else if (firstDrawObject.ObjectType == CommonEnums.EShape.Line && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    LineTool line = firstDrawObject as LineTool ?? throw new InvalidOperationException();
                    CurveTool curveTool = (CurveTool)secondDrawObject;
                    UnitPoint firstUnitPoint2 = UnitPoint.Empty;
                    UnitPoint secondUnitPoint = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool, line, ref firstUnitPoint2, ref secondUnitPoint, nearLineEnd: false) == 0)
                    {
                        return false;
                    }
                    UnitPoint otherUnitPoint = firstUnitPoint2;
                    if (unitPoints != null)
                    {
                        unitPoints.Add(curveTool.CurveParam.StartPoint);
                        unitPoints.Add(curveTool.CurveParam.EndPoint);
                        unitPoints.Add(line.LineParam.StartPoint);
                        unitPoints.Add(line.LineParam.EndPoint);
                    }
                    curveTool.CurveParam.EndPoint = otherUnitPoint;
                    line.LineParam.StartPoint = otherUnitPoint;
                }
                else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    CurveTool curve = (CurveTool)firstDrawObject;
                    LineTool otherLine = secondDrawObject as LineTool ?? throw new InvalidOperationException();
                    UnitPoint firstUnitPoint = UnitPoint.Empty;
                    UnitPoint otherSecondUnitPoint = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curve, otherLine, ref firstUnitPoint, ref otherSecondUnitPoint, nearLineEnd: true) == 0)
                    {
                        return false;
                    }
                    UnitPoint thirdUnitPoint = firstUnitPoint;
                    otherLine.LineParam.EndPoint = thirdUnitPoint;
                    curve.CurveParam.StartPoint = thirdUnitPoint;
                }
                else if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve && secondDrawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool otherCurve = (CurveTool)firstDrawObject;
                    CurveTool thirdCurve = (CurveTool)secondDrawObject;
                    UnitPoint otherFirstUnitPoint = UnitPoint.Empty;
                    UnitPoint thirdSecondUnitPoint = UnitPoint.Empty;
                    if (IntersectionHelper.CurveCurveIntersectionByConsideringCircles(thirdCurve, otherCurve, ref otherFirstUnitPoint, ref thirdSecondUnitPoint) == 0 || otherFirstUnitPoint == UnitPoint.Empty)
                    {
                        return false;
                    }
                    UnitPoint fourthUnitPoint = otherFirstUnitPoint;
                    if (ShapeHelper.IsObjectsConnected(thirdCurve, otherCurve))
                    {
                        double value6 = 0.01;
                        UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(thirdCurve, otherCurve, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint != UnitPoint.Empty)
                        {
                            if (otherFirstUnitPoint.EqualsInPrecision(connectionPoint, value6) && !thirdSecondUnitPoint.EqualsInPrecision(connectionPoint, value6))
                            {
                                fourthUnitPoint = thirdSecondUnitPoint;
                            }
                            else if (thirdSecondUnitPoint.EqualsInPrecision(connectionPoint, value6) && !thirdSecondUnitPoint.EqualsInPrecision(connectionPoint, value6))
                            {
                                fourthUnitPoint = otherFirstUnitPoint;
                            }
                        }
                        else
                        {
                            fourthUnitPoint = IntersectionHelper.ChooseCurveCurveIntersection(thirdCurve, otherCurve, otherFirstUnitPoint, thirdSecondUnitPoint);
                        }
                    }
                    else
                    {
                        fourthUnitPoint = IntersectionHelper.ChooseCurveCurveIntersection(thirdCurve, otherCurve, otherFirstUnitPoint, thirdSecondUnitPoint);
                    }
                    if (fourthUnitPoint == UnitPoint.Empty)
                    {
                        return false;
                    }
                    if (unitPoints != null)
                    {
                        unitPoints.Add(thirdCurve.CurveParam.StartPoint);
                        unitPoints.Add(thirdCurve.CurveParam.EndPoint);
                        unitPoints.Add(otherCurve.CurveParam.StartPoint);
                        unitPoints.Add(otherCurve.CurveParam.EndPoint);
                    }
                    thirdCurve.CurveParam.EndPoint = fourthUnitPoint;
                    otherCurve.CurveParam.StartPoint = fourthUnitPoint;
                }
                return true;
            }
            return false;
        }

        public static void ReverseExtendObject(IDrawObject? drawObject, UnitPoint startPoint, UnitPoint endPoint)
        {
            if (drawObject != null)
            {
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = drawObject as LineTool ?? throw new InvalidOperationException();
                    lineTool.LineParam.EndPoint = endPoint;
                    lineTool.LineParam.StartPoint = startPoint;
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    curveTool.CurveParam.EndPoint = endPoint;
                    curveTool.CurveParam.StartPoint = startPoint;
                }
            }
        }

        private static void ApplyLeadSettings(LeadPoint leadPoint, LeadSettings leadSettings, bool flag9)
        {
            if (flag9)
            {
                leadPoint.LeadInAngle = LeadPoint.NormalizeAngle(leadSettings.OuterLeadInAngle);
                leadPoint.LeadInRadius = leadSettings.OuterLeadInArcRadius;
                leadPoint.LeadInLength = leadSettings.OuterLeadInLength;
                leadPoint.IsLeadInAsArcSelected = leadSettings.IsOuterLeadInAsArcSelected;
                if (leadPoint.IsLeadInAsArcSelected)
                {
                    leadPoint.LeadInLength = leadSettings.OuterLeadInArcLength;
                }
            }
            else
            {
                leadPoint.LeadOutAngle = LeadPoint.NormalizeAngle(leadSettings.OuterLeadOutAngle);
                leadPoint.LeadOutRadius = leadSettings.OuterLeadOutArcRadius;
                leadPoint.LeadOutLength = leadSettings.OuterLeadOutLength;
                leadPoint.IsLeadOutAsArcSelected = leadSettings.IsOuterLeadOutAsArcSelected;
                if (leadPoint.IsLeadOutAsArcSelected)
                {
                    leadPoint.LeadOutLength = leadSettings.OuterLeadOutArcLength;
                }
            }
        }

        private static void UpdatePiercingHole(LeadPoint leadPoint)
        {
            if (LeadHelper.HasLeadInPoint(leadPoint))
            {
                Configuration configuration = Configuration.GetConfiguration();
                LeadHelper.SetPiercingHoleForLead(leadPoint, LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead), configuration.IsLaserMachine);
            }
        }

    }
}
