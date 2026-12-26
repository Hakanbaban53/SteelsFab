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
        public static bool GetOuterCloseShapeLeadPoint(LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> camShapes, ref bool isAllowedToValidate, Func<bool>? func, bool canUseAlternativeLeadSettings, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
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
            bool useAlternative = false;
            List<IDrawObject> list = [];
            List<LoopDetails> otherLoopDetails = [];
            if (flag)
            {
                otherLoopDetails = LeadHelper.GetLoopDetails(closeShape);
                LeadHelper.RemoveLoops(otherLoopDetails, closeShape.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(otherLoopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(otherLoopDetails, drawObjects);
            }
            if (leadLocationStrategy != CuttingOrderHelper.GetDefaultLeadLocation())
            {
                list = CuttingOrderHelper.ArrangeObjectsByLeadLocation(leadLocationStrategy, drawObjects);
            }
            else
            {
                list = CuttingOrderHelper.GetRightBottomObjects(drawObjects);
                list = [.. list.Where(otherDrawObject => !LeadHelper.HasMicroJoint(otherDrawObject))];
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
                    UnitPoint unitPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy, drawObject, tryLeadAt);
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
                    if (outerCloseShapeLeadPoint = GetOuterCloseShapeLeadPoint(drawObjects, otherDrawObjectIndex, closeShapeTool, closeShape, camShapes, ref leadPoint, ref isAllowedToValidate, ref useAlternative, leadLocationStrategy, tryLeadAt))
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
                    if (useAlternative && num == count - 1 && canUseAlternativeLeadSettings && func != null)
                    {
                        _ = func();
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

        public static bool GetOuterCloseShapeLeadPoint(IList<IDrawObject> drawObjects, int otherDrawObjectIndex, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, IReadOnlyList<CAMShapeTool> camShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool allowValidation, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(drawObjects);
            ArgumentNullException.ThrowIfNull(secondCloseShape);
            IDrawObject drawObject = drawObjects[otherDrawObjectIndex];
            UnitPoint preferredLeadPoint = CuttingOrderHelper.GetPreferredLeadPoint(leadLocationStrategy, drawObject, tryLeadAt);
            return TryPlaceLeadsAtPoint(drawObjects, otherDrawObjectIndex, preferredLeadPoint, firstCloseShape, secondCloseShape, camShapes, ref leadPoint, ref isAllowedToValidate, ref allowValidation, leadLocationStrategy, tryLeadAt);
        }

        public static bool GetOuterCloseShapeLeadPoint(LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> camShapes, double hitWidth, int shapeIndexAtPoint, UnitPoint clickedPoint, ref bool isAllowedToValidate, Func<bool>? func, bool canUseAlternativeLeadSettings, bool isClickedOnLoop, CommonEnums.TryLeadAt tryLeadAt)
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
            UnitPoint unitPoint = clickedPoint;
            if (isClickedOnLoop && flag)
            {
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShape);
                LoopDetails? otherLoopDetails = LeadHelper.FindLoopBasedOnPoint(clickedPoint, loopDetails, hitWidth);
                if (otherLoopDetails == null)
                {
                    return false;
                }
                LeadHelper.RemoveLoop(otherLoopDetails, closeShape.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoop(otherLoopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoop(otherLoopDetails, drawObjects);
                closeShapeTool.InvalidateContourRegion();
                clickedPoint = otherLoopDetails.MeetPoint;
                shapeIndexAtPoint = ShapeHelper.FindShapeIndexAtPoint(drawObjects, clickedPoint);
                if (shapeIndexAtPoint == -1)
                {
                    shapeIndexAtPoint = num;
                    clickedPoint = unitPoint;
                    LeadHelper.AddLoop(otherLoopDetails, closeShape.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoop(otherLoopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoop(otherLoopDetails, drawObjects);
                    closeShapeTool.InvalidateContourRegion();
                    if (drawObjects[shapeIndexAtPoint].OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        return false;
                    }
                }
            }
            bool useAlternative = false;
            bool placed = TryPlaceLeadsAtPoint(drawObjects, shapeIndexAtPoint, clickedPoint, closeShapeTool, closeShape, camShapes, ref leadPoint, ref isAllowedToValidate, ref useAlternative, CuttingOrderHelper.GetDefaultLeadLocation(), tryLeadAt);
            if (!placed)
            {
                if (useAlternative && canUseAlternativeLeadSettings)
                {
                    ArgumentNullException.ThrowIfNull(func);
                    if (!func())
                    {
                        throw new LeadPointFailedException();
                    }
                    isAllowedToValidate = false;
                }
                throw new LeadPointFailedException();
            }
            return true;
        }

        public static bool UpdateOuterCloseShapeLeadInOrLeadOut(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool closeShape, Configuration configuration, IReadOnlyList<CAMShapeTool> camShapes, bool isLeadOut, bool isAllowedToValidate, ref bool leadRejected, bool useAlternativeSettings, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(configuration);
            bool isOnPoint = false;
            LeadSettings leadSettings = useAlternativeSettings ? configuration.AlternativeLeadSettings : configuration.DefaultLeadSettings;
            ApplyLeadSettings(leadPoint, leadSettings, isLeadOut);
            bool flag;
            _ = isLeadOut
                ? TryPlaceLeadInOnLine(leadPoint, drawObject, leadPoint.LiloPointOnShape, closeShape, ref isOnPoint, leadLocationStrategy, tryLeadAt)
                : TryPlaceLeadOutOnLine(leadPoint, drawObject, leadPoint.LiloPointOnShape, closeShape, ref isOnPoint, leadLocationStrategy, tryLeadAt);
            flag = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShape, ref leadPoint, allowIntersection: false);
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

        private static bool TryPlaceLeadsAtPoint(IList<IDrawObject> drawObjects, int otherDrawObjectIndex, UnitPoint liloPointOnShape, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, IReadOnlyList<CAMShapeTool> camShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool rejected, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
        {
            int previousIndex = ShapeHelper.GetPreviousIndex(otherDrawObjectIndex, drawObjects.Count);
            int nextIndex = ShapeHelper.GetNextIndex(otherDrawObjectIndex, drawObjects.Count);
            IDrawObject drawObject = drawObjects[previousIndex];
            IDrawObject otherDrawObject = drawObjects[otherDrawObjectIndex];
            IDrawObject thirdDrawObject = drawObjects[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag = false;
            bool isWideAngle = true;
            double pointTolerance = 0.01;
            if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve && !otherDrawObject.ShapeParam.IsGeneratedObject())
            {
                switch (tryLeadAt)
                {
                    case CommonEnums.TryLeadAt.PointAt315Angle:
                        {
                            UnitPoint unitPoint = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy, otherDrawObject);
                            if (unitPoint != UnitPoint.Empty && !ShapeHelper.IsStartOrEndPoint(otherDrawObject, unitPoint, pointTolerance) && liloPointOnShape.EqualsInPrecision4(unitPoint))
                            {
                                isWideAngle = false;
                            }
                            break;
                        }
                    case CommonEnums.TryLeadAt.MidPoint:
                        if (liloPointOnShape.EqualsInPrecision4(((CurveTool)otherDrawObject).CurveParam.ArcCenter))
                        {
                            isWideAngle = false;
                        }
                        break;
                    case CommonEnums.TryLeadAt.StartPoint:
                    case CommonEnums.TryLeadAt.EndPoint:
                    case CommonEnums.TryLeadAt.IntersectionPoint:
                    default:
                        break;
                }
            }
            if (otherDrawObject.ObjectType != CommonEnums.EShape.Circle && isWideAngle)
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
            if (isWideAngle)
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
                    IDrawObject secondDrawObject = drawObjects[previousIndex];
                    list.Add(drawObject);
                    drawObject = secondDrawObject;
                    previousIndex = drawObjects.IndexOf(drawObject);
                }
            }
            IDrawObject? fifthDrawObject = null;
            IDrawObject? sixthDrawObject = null;
            List<UnitPoint> unitPoints = [];
            if (list != null && list.Count > 0)
            {
                fifthDrawObject = drawObject;
                sixthDrawObject = otherDrawObject;
                if (!ExtendObjects(otherDrawObject, drawObject, unitPoints))
                {
                    return false;
                }
                liloPointOnShape = ShapeHelper.GetStartPoint(otherDrawObject);
            }
            bool ignoreOutCheck = false;
            bool circlePlaced = false;
            if (otherDrawObject.ObjectType == CommonEnums.EShape.Circle)
            {
                circlePlaced = TryPlaceLeadsOnCircleAtPoint(leadPoint, otherDrawObject, liloPointOnShape, firstCloseShape, secondCloseShape, camShapes, ref ignoreOutCheck, ref isAllowedToValidate, ref rejected, leadLocationStrategy);
            }
            else
            {
                bool leadInPlaced = TryPlaceLeadInOnLine(leadPoint, otherDrawObject, liloPointOnShape, firstCloseShape, ref ignoreOutCheck, leadLocationStrategy, tryLeadAt);
                bool leadOutPlaced = false;
                leadOutPlaced = (!ignoreOutCheck) ? TryPlaceLeadOutOnLine(leadPoint, drawObject, liloPointOnShape, firstCloseShape, ref ignoreOutCheck, leadLocationStrategy, tryLeadAt) : TryPlaceLeadOutOnLine(leadPoint, otherDrawObject, liloPointOnShape, firstCloseShape, ref ignoreOutCheck, leadLocationStrategy, tryLeadAt);
                if (!leadInPlaced && !leadOutPlaced)
                {
                    return false;
                }
                circlePlaced = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(firstCloseShape, ref leadPoint, allowIntersection: false);
                if (!circlePlaced)
                {
                    circlePlaced = false;
                    rejected = true;
                }
                if (isAllowedToValidate && circlePlaced)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                    {
                        circlePlaced = true;
                    }
                    else
                    {
                        circlePlaced = false;
                        rejected = true;
                    }
                }
                if (circlePlaced)
                {
                    if (list != null && list.Count > 0)
                    {
                        list.ForEach(item =>
                        {
                            _ = secondCloseShape.CloseShapeParam.DrawingObjects.Remove(item);
                        });
                        otherDrawObjectIndex = secondCloseShape.CloseShapeParam.DrawingObjects.IndexOf(otherDrawObject);
                    }
                    if (ignoreOutCheck)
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
                    ReverseExtendObject(fifthDrawObject, unitPoints[0], unitPoints[1]);
                    ReverseExtendObject(sixthDrawObject, unitPoints[2], unitPoints[3]);
                }
            }
            return circlePlaced;
        }

        private static bool TryPlaceLeadInOnLine(LeadPoint leadPoint, IDrawObject drawObject, UnitPoint liloPointOnShape, CloseShapeTool closeShape, ref bool isAtPoint, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
        {
            if (leadPoint != null && drawObject != null && !(liloPointOnShape == UnitPoint.Empty))
            {
                leadPoint.LiloPointOnShape = liloPointOnShape;
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = drawObject as LineTool ?? throw new InvalidOperationException();
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    if (!isAtPoint)
                    {
                        isAtPoint = liloPointOnShape.Equals(unitPoint);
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
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadInRadius, isRounded: false);
                            double centerAngle = LineHelper.LineAngle(leadInArcCenterPoint, leadPoint.LiloPointOnShape);
                            double startAngle = centerAngle - num;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadPoint.LeadInRadius, startAngle, isDegrees: true);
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
                        double otherShapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                        double lineAngle = otherShapeAngle + 180.0 - leadPoint.LeadInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, lineAngle, isDegrees: true);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    if (!isAtPoint)
                    {
                        switch (tryLeadAt)
                        {
                            case CommonEnums.TryLeadAt.PointAt315Angle:
                                {
                                    UnitPoint cornerPointByStrategy = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy, curveTool);
                                    if (!cornerPointByStrategy.IsEmpty || cornerPointByStrategy != UnitPoint.Empty)
                                    {
                                        isAtPoint = !ShapeHelper.IsStartOrEndPoint(curveTool, cornerPointByStrategy) && liloPointOnShape.EqualsInPrecision4(cornerPointByStrategy);
                                    }
                                    break;
                                }
                            case CommonEnums.TryLeadAt.MidPoint:
                                isAtPoint = liloPointOnShape.EqualsInPrecision4(curveTool.CurveParam.ArcCenter);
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
                            double sweepAngle = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                            double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint otherLeadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle), leadPoint.LeadInRadius, isRounded: false);
                            double arcStartAngle = radialAngle - sweepAngle + 180.0;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(otherLeadInArcCenterPoint, leadPoint.LeadInRadius, arcStartAngle, isDegrees: true);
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
                        double tangentAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            tangentAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double arcLineAngle = tangentAngle + 90.0 - leadPoint.LeadInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, arcLineAngle, isDegrees: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadOutOnLine(LeadPoint leadPoint, IDrawObject drawObject, UnitPoint liloPointOnShape, CloseShapeTool closeShape, ref bool isAtPoint, CommonEnums.LeadLocationStrategy leadLocationStrategy, CommonEnums.TryLeadAt tryLeadAt)
        {
            if (leadPoint != null && drawObject != null && !(liloPointOnShape == UnitPoint.Empty))
            {
                leadPoint.LiloPointOnShape = liloPointOnShape;
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool lineTool = drawObject as LineTool ?? throw new InvalidOperationException();
                    UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                    if (!isAtPoint)
                    {
                        isAtPoint = liloPointOnShape.Equals(unitPoint);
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
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadOutRadius, isRounded: false);
                            double centerAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                            double endAngle = centerAngle + num;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, endAngle, isDegrees: true);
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
                        double otherShapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                        double lineAngle = otherShapeAngle + leadPoint.LeadOutAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, lineAngle, isDegrees: true);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    if (!isAtPoint)
                    {
                        switch (tryLeadAt)
                        {
                            case CommonEnums.TryLeadAt.PointAt315Angle:
                                {
                                    UnitPoint cornerPointByStrategy = CuttingOrderHelper.GetCornerPointByStrategy(leadLocationStrategy, curveTool);
                                    if (!cornerPointByStrategy.IsEmpty || cornerPointByStrategy != UnitPoint.Empty)
                                    {
                                        isAtPoint = !ShapeHelper.IsStartOrEndPoint(curveTool, cornerPointByStrategy) && liloPointOnShape.EqualsInPrecision4(cornerPointByStrategy);
                                    }
                                    break;
                                }
                            case CommonEnums.TryLeadAt.MidPoint:
                                isAtPoint = liloPointOnShape.EqualsInPrecision4(curveTool.CurveParam.ArcCenter);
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
                            double sweepAngle = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                            double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle), leadPoint.LeadOutRadius, isRounded: false);
                            double arcEndAngle = radialAngle + sweepAngle + 180.0;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadPoint.LeadOutRadius, arcEndAngle, isDegrees: true);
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
                        double tangentAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            tangentAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double arcLineAngle = tangentAngle - 90.0 + leadPoint.LeadOutAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, arcLineAngle, isDegrees: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadsOnCircleAtPoint(LeadPoint leadPoint, IDrawObject drawObject, UnitPoint liloPointOnShape, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, IReadOnlyList<CAMShapeTool> camShapes, ref bool isPlaced, ref bool isAllowedToValidate, ref bool skipValidation, CommonEnums.LeadLocationStrategy leadLocationStrategy)
        {
            if (leadPoint != null && drawObject != null && !(liloPointOnShape == UnitPoint.Empty))
            {
                isPlaced = false;
                leadPoint.LiloPointOnShape = liloPointOnShape;
                CircleTool circleTool = drawObject as CircleTool ?? throw new InvalidOperationException();
                int num = -45;
                int angleStep = 45;
                int maxAttempts = 8;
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
                int attemptCount = 0;
                while (true)
                {
                    if (attemptCount < maxAttempts)
                    {
                        if (num == -45)
                        {
                            num = 315;
                        }
                        leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, isDegrees: true);
                        if (leadPoint.IsLeadInAsArcSelected)
                        {
                            if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double sweepAngle = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                                sweepAngle = num + 180 - sweepAngle;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadPoint.LeadInRadius, isRounded: false);
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, sweepAngle, isDegrees: true);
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
                            double lineAngle = num + 90 - leadPoint.LeadInAngle;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, lineAngle, isDegrees: true);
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
                                double outSweepAngle = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                                outSweepAngle = num - 180 + outSweepAngle;
                                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num), leadPoint.LeadOutRadius, isRounded: false);
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, outSweepAngle, isDegrees: true);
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
                            double outLineAngle = num - 90 + leadPoint.LeadOutAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, outLineAngle, isDegrees: true);
                        }
                        bool flag = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(firstCloseShape, ref leadPoint, allowIntersection: false);
                        if (!flag)
                        {
                            flag = false;
                            skipValidation = true;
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
                                skipValidation = true;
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
                        num += angleStep;
                        attemptCount++;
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
                CurveParameter secondCurveParameter = curveParameter;
                CurveTool curve = CurveTool.GetCurve(secondCurveParameter);
                secondCloseShape.CloseShapeParam.DrawingObjects.Add(curve);
                CurveParameter otherCurveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, endAngle, num)
                {
                    Direction = CommonEnums.EArc3PDirection.kCW
                };
                CurveParameter thirdCurveParameter = otherCurveParameter;
                CurveTool otherCurve = CurveTool.GetCurve(thirdCurveParameter);
                secondCloseShape.CloseShapeParam.DrawingObjects.Add(otherCurve);
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(secondCloseShape.CloseShapeParam.DrawingObjects);
                UpdatePiercingHole(leadPoint);
                return true;
            }
            return false;
        }

        public static bool GetInnerCloseShapeLeadPoint(LeadPoint leadPoint, IReadOnlyList<CAMShapeTool> camShapes, bool isAllowedToValidate, bool canUseAlternativeLeadSettings, Func<bool>? func, bool hasSideAndBevelTransition = false)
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
            bool useAlternative = false;
            int count = otherDrawObjects.Count;
            int otherIndex = 0;
            while (true)
            {
                if (otherIndex < count)
                {
                    int index = closeShape.CloseShapeParam.DrawingObjects.FindIndex(otherDrawObject => otherDrawObject.Id == otherDrawObjects[otherIndex].Id);
                    bool flag = TryPlaceLeadsAtShape(drawObjects, index, closeShapeTool, closeShape, camShapes, ref leadPoint, ref isAllowedToValidate, ref useAlternative);
                    if (hasSideAndBevelTransition && flag)
                    {
                        List<IDrawObject>? list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint.DrawObjects, leadPoint.CuttingDirection, isOuterShape: false, isPreview: false);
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
                    if (useAlternative && otherIndex == count - 1 && canUseAlternativeLeadSettings && func != null)
                    {
                        _ = func();
                        if (LeadPartCheckState.AllowPiercingOverlap)
                        {
                            otherIndex = -1;
                            isAllowedToValidate = false;
                        }
                    }
                    otherIndex++;
                    continue;
                }
                throw new LeadPointFailedException();
            }
            return true;
        }

        private static bool TryPlaceLeadsAtShape(List<IDrawObject> drawObjects, int index, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, IReadOnlyList<CAMShapeTool> camShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool isPlaced)
        {
            IDrawObject drawObject = drawObjects[index];
            bool flag;
            if (drawObject.ObjectType == CommonEnums.EShape.Circle)
            {
                flag = TryPlaceLeadsOnCircle(leadPoint, drawObject, firstCloseShape, secondCloseShape, camShapes, ref isAllowedToValidate, ref isPlaced);
            }
            else
            {
                bool leadInPlaced = TryPlaceLeadInAtLineMiddle(leadPoint, drawObject, firstCloseShape);
                bool leadOutPlaced = TryPlaceLeadOutAtLineMiddle(leadPoint, drawObject, firstCloseShape);
                if (!leadInPlaced && !leadOutPlaced)
                {
                    return false;
                }
                flag = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(firstCloseShape, ref leadPoint, allowIntersection: true);
                if (!flag)
                {
                    flag = false;
                    isPlaced = true;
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
                        isPlaced = true;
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

        internal static bool TryPlaceLeadsAtShapeStart(List<IDrawObject> drawObjects, int index, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, ref LeadPoint leadPoint)
        {
            if (index < 0)
            {
                return false;
            }
            IDrawObject drawObject = drawObjects[index];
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
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadInRadius, isRounded: false);
                        double centerAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                        double startAngle = centerAngle - num;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, startAngle, isDegrees: true);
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
                    double otherShapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                    double lineAngle = otherShapeAngle + 180.0 - leadPoint.LeadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, lineAngle, isDegrees: true);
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
                        double sweepAngle = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                        double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(firstCloseShape, curveTool))
                        {
                            radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle + 180.0), leadPoint.LeadInRadius, isRounded: false);
                        double arcStartAngle = radialAngle - sweepAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadPoint.LeadInRadius, arcStartAngle, isDegrees: true);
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
                    double tangentAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(firstCloseShape, curveTool))
                    {
                        tangentAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                    }
                    double arcLineAngle = tangentAngle - 90.0 - leadPoint.LeadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, arcLineAngle, isDegrees: true);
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
                        double secondShapeAngle = ShapeHelper.GetShapeAngle(line);
                        double outSweep = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                        UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(secondShapeAngle + 90.0), leadPoint.LeadOutRadius, isRounded: false);
                        double outCenterAngle = LineHelper.LineAngle(leadOutArcCenterPoint, leadPoint.LiloPointOnShape);
                        double outEndAngle = outCenterAngle + outSweep;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, outEndAngle, isDegrees: true);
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
                    double thirdShapeAngle = ShapeHelper.GetShapeAngle(line);
                    double outLineAngle = thirdShapeAngle + leadPoint.LeadOutAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, outLineAngle, isDegrees: true);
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
                        double curveOutSweep = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                        double curveRadialAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(firstCloseShape, curve))
                        {
                            curveRadialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                        }
                        UnitPoint otherLeadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(curveRadialAngle + 180.0), leadPoint.LeadOutRadius, isRounded: false);
                        double curveEndAngle = curveRadialAngle + curveOutSweep;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(otherLeadOutArcCenterPoint, leadPoint.LeadOutRadius, curveEndAngle, isDegrees: true);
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
                    double curveTangentAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(firstCloseShape, curve))
                    {
                        curveTangentAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double curveLineAngle = curveTangentAngle + 90.0 + leadPoint.LeadOutAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, curveLineAngle, isDegrees: true);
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
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadInRadius, isRounded: false);
                            double centerAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            double startAngle = centerAngle - num;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, startAngle, isDegrees: true);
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
                        double otherShapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                        double lineAngle = otherShapeAngle + 180.0 - leadPoint.LeadInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, lineAngle, isDegrees: true);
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
                            double sweepAngle = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                            double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle + 180.0), leadPoint.LeadInRadius, isRounded: false);
                            double arcStartAngle = radialAngle - sweepAngle;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadPoint.LeadInRadius, arcStartAngle, isDegrees: true);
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
                        double tangentAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            tangentAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double arcLineAngle = tangentAngle - 90.0 - leadPoint.LeadInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, arcLineAngle, isDegrees: true);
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
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadOutRadius, isRounded: false);
                            double centerAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                            double endAngle = centerAngle + num;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadOutRadius, endAngle, isDegrees: true);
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
                        double otherShapeAngle = ShapeHelper.GetShapeAngle(lineTool);
                        double lineAngle = otherShapeAngle + leadPoint.LeadOutAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, lineAngle, isDegrees: true);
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
                            double sweepAngle = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                            double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                radialAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(radialAngle + 180.0), leadPoint.LeadOutRadius, isRounded: false);
                            double arcEndAngle = radialAngle + sweepAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, arcEndAngle, isDegrees: true);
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
                        double tangentAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            tangentAngle = LineHelper.LineAngle(leadPoint.LiloPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double arcLineAngle = tangentAngle + 90.0 + leadPoint.LeadOutAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, arcLineAngle, isDegrees: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadsOnCircle(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, IReadOnlyList<CAMShapeTool> camShapes, ref bool isAllowedToValidate, ref bool isPlaced)
        {
            if (leadPoint != null && drawObject != null)
            {
                CircleTool circleTool = drawObject as CircleTool ?? throw new InvalidOperationException();
                int num = -45;
                int angleStep = 45;
                int maxAttempts = 8;
                int attemptCount = 0;
                while (true)
                {
                    if (attemptCount < maxAttempts)
                    {
                        if (num == -45)
                        {
                            num = 315;
                        }
                        leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num, isDegrees: true);
                        if (leadPoint.IsLeadInAsArcSelected)
                        {
                            if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                            {
                                leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                                leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                            }
                            else
                            {
                                double sweepAngle = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                                sweepAngle = num - sweepAngle;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180), leadPoint.LeadInRadius, isRounded: false);
                                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, sweepAngle, isDegrees: true);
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
                            double lineAngle = num - 90 - leadPoint.LeadInAngle;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, lineAngle, isDegrees: true);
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
                                double outSweepAngle = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                                outSweepAngle = num + outSweepAngle;
                                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180), leadPoint.LeadOutRadius, isRounded: false);
                                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, outSweepAngle, isDegrees: true);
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
                            double outLineAngle = num + 90 + leadPoint.LeadOutAngle;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadOutLength, outLineAngle, isDegrees: true);
                        }
                        bool flag = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(firstCloseShape, ref leadPoint, allowIntersection: true);
                        if (!flag)
                        {
                            flag = false;
                            isPlaced = true;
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
                                isPlaced = true;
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
                        num += angleStep;
                        attemptCount++;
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
                CurveParameter secondCurveParameter = curveParameter;
                CurveTool curve = CurveTool.GetCurve(secondCurveParameter);
                secondCloseShape.CloseShapeParam.DrawingObjects.Add(curve);
                CurveParameter otherCurveParameter = new(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, endAngle, num)
                {
                    Direction = CommonEnums.EArc3PDirection.kCCW
                };
                CurveParameter thirdCurveParameter = otherCurveParameter;
                CurveTool otherCurve = CurveTool.GetCurve(thirdCurveParameter);
                secondCloseShape.CloseShapeParam.DrawingObjects.Add(otherCurve);
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(secondCloseShape.CloseShapeParam.DrawingObjects);
                UpdatePiercingHole(leadPoint);
                return true;
            }
            return false;
        }

        public static bool GetMicroJointCloseShapeLeadPoint(LeadPoint leadPoint, CloseShapeTool? closeShape, IReadOnlyList<CAMShapeTool> camShapes, ref bool isAllowedToValidate, bool allowValidation)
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
            bool isPlaced = false;
            return TryPlaceMicroJointLeadsAtEnds(list, closeShape, camShapes, ref leadPoint, ref isAllowedToValidate, ref isPlaced, allowValidation);
        }

        public static bool GetMicroJointLeadForCutEdgeNotCutEdge(LeadPoint leadPoint, CloseShapeTool? closeShape, IReadOnlyList<CAMShapeTool> camShapes, ref bool allowValidation, bool isEndPlacement)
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
            bool isPlaced = false;
            return TryPlaceCutEdgeLeadsAtEnds(list, closeShape, camShapes, ref leadPoint, ref allowValidation, ref isPlaced, isEndPlacement);
        }

        public static bool UpdateMicroJointCloseShapeLeadInOrLeadOut(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool? closeShape, Configuration configuration, IReadOnlyList<CAMShapeTool> camShapes, bool isLeadOut, bool isAllowedToValidate, ref bool isUpdated, bool canUseAlternativeLeadSettings)
        {
            ArgumentNullException.ThrowIfNull(leadPoint);
            ArgumentNullException.ThrowIfNull(configuration);
            LeadSettings leadSettings = canUseAlternativeLeadSettings ? configuration.AlternativeLeadSettings : configuration.DefaultLeadSettings;
            ApplyLeadSettings(leadPoint, leadSettings, isLeadOut);
            bool flag;
            _ = isLeadOut
                ? TryPlaceLeadInAtStart(leadPoint, drawObject, closeShape, isOuter: true)
                : TryPlaceLeadOutAtEnd(leadPoint, drawObject, closeShape, isOuter: true);
            flag = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShape, ref leadPoint, allowIntersection: false);
            if (!flag)
            {
                flag = false;
                isUpdated = true;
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
                    isUpdated = true;
                }
            }
            return flag;
        }

        private static bool TryPlaceMicroJointLeadsAtEnds(List<IDrawObject> drawObjects, CloseShapeTool? closeShape, IReadOnlyList<CAMShapeTool> camShapes, ref LeadPoint leadPoint, ref bool isAllowedToValidate, ref bool isPlaced, bool useArc)
        {
            IDrawObject drawObject = drawObjects.First();
            IDrawObject otherDrawObject = drawObjects.Last();
            if (drawObject != null && otherDrawObject != null)
            {
                bool flag = TryPlaceLeadInAtStart(leadPoint, drawObject, closeShape, useArc);
                bool leadOutPlaced = TryPlaceLeadOutAtEnd(leadPoint, otherDrawObject, closeShape, useArc);
                if (!flag && !leadOutPlaced)
                {
                    return false;
                }
                bool isValid = !isAllowedToValidate || LeadValidationHelper.IsValidLeadInOutPoints(closeShape, ref leadPoint, !useArc);
                if (!isValid)
                {
                    isValid = false;
                    isPlaced = true;
                }
                if (isAllowedToValidate && isValid)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                    {
                        isValid = true;
                    }
                    else
                    {
                        isValid = false;
                        isPlaced = true;
                    }
                }
                UpdatePiercingHole(leadPoint);
                return isValid;
            }
            return false;
        }

        private static bool TryPlaceCutEdgeLeadsAtEnds(List<IDrawObject> drawObjects, CloseShapeTool? closeShape, IReadOnlyList<CAMShapeTool> camShapes, ref LeadPoint leadPoint, ref bool allowValidation, ref bool isPlaced, bool useArc)
        {
            IDrawObject drawObject = drawObjects.First();
            IDrawObject otherDrawObject = drawObjects.Last();
            if (drawObject != null && otherDrawObject != null)
            {
                bool flag = TryPlaceLeadInAtStart(leadPoint, drawObject, closeShape, useArc);
                bool leadOutPlaced = TryPlaceLeadOutAtEnd(leadPoint, otherDrawObject, closeShape, useArc);
                if (!flag && !leadOutPlaced)
                {
                    return false;
                }
                bool isValid = !allowValidation || LeadValidationHelper.IsValidLeadInOutPoints(closeShape, ref leadPoint, !useArc);
                if (!isValid)
                {
                    isValid = false;
                    isPlaced = true;
                    LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: true);
                }
                if (allowValidation && isValid)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                    {
                    }
                    else
                    {
                        isPlaced = true;
                    }
                }
                UpdatePiercingHole(leadPoint);
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadInAtStart(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool? closeShape, bool isOuter)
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
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadInRadius, isRounded: false);
                            double centerAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                            double startAngle = centerAngle - num;
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, startAngle, isDegrees: true);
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
                        double otherShapeAngle = ShapeHelper.GetShapeAngle(line);
                        double lineAngle = otherShapeAngle + 180.0 - leadPoint.LeadInAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, lineAngle, isDegrees: true);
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
                            double sweepAngle = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                            double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                radialAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, isOuter ? ConversionHelper.DegressToRadians(radialAngle) : ConversionHelper.DegressToRadians(radialAngle + 180.0), leadPoint.LeadInRadius, isRounded: false);
                            double arcStartAngle = isOuter ? (radialAngle - sweepAngle + 180.0) : (radialAngle - sweepAngle);
                            leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadPoint.LeadInRadius, arcStartAngle, isDegrees: true);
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
                        double tangentAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            tangentAngle = LineHelper.LineAngle(leadPoint.LiPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double arcLineAngle = isOuter ? (tangentAngle + 90.0 - leadPoint.LeadInAngle) : (tangentAngle - 90.0 - leadPoint.LeadInAngle);
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, arcLineAngle, isDegrees: true);
                    }
                }
                return true;
            }
            return false;
        }

        private static bool TryPlaceLeadOutAtEnd(LeadPoint leadPoint, IDrawObject drawObject, CloseShapeTool? closeShape, bool isOuter)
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
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadPoint.LeadOutRadius, isRounded: false);
                            double centerAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                            double endAngle = centerAngle + num;
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadOutRadius, endAngle, isDegrees: true);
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
                        double otherShapeAngle = ShapeHelper.GetShapeAngle(line);
                        double lineAngle = otherShapeAngle + leadPoint.LeadOutAngle;
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadPoint.LeadOutLength, lineAngle, isDegrees: true);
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
                            double sweepAngle = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                            double radialAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                            {
                                radialAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curveTool.CurveParam.CenterPoint);
                            }
                            UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, isOuter ? ConversionHelper.DegressToRadians(radialAngle) : ConversionHelper.DegressToRadians(radialAngle + 180.0), leadPoint.LeadOutRadius, isRounded: false);
                            double arcEndAngle = isOuter ? (radialAngle + sweepAngle + 180.0) : (radialAngle + sweepAngle);
                            leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadPoint.LeadOutRadius, arcEndAngle, isDegrees: true);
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
                        double tangentAngle = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShape, curveTool))
                        {
                            tangentAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curveTool.CurveParam.CenterPoint);
                        }
                        double arcLineAngle = isOuter ? (tangentAngle - 90.0 + leadPoint.LeadOutAngle) : (tangentAngle + 90.0 + leadPoint.LeadOutAngle);
                        leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadPoint.LeadOutLength, arcLineAngle, isDegrees: true);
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
                    UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(firstLine, lineTool, requireOnFirst: true, requireOnSecond: true);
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
                    UnitPoint secondFirstUnitPoint = UnitPoint.Empty;
                    UnitPoint secondUnitPoint = UnitPoint.Empty;
                    if (IntersectionHelper.CurveLineIntersection(curveTool, line, ref secondFirstUnitPoint, ref secondUnitPoint, nearLineEnd: false) == 0)
                    {
                        return false;
                    }
                    UnitPoint otherUnitPoint = secondFirstUnitPoint;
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
                        double pointTolerance = 0.01;
                        UnitPoint connectionPoint = ShapeHelper.GetConnectionPoint(thirdCurve, otherCurve, CommonConstants.CamCorrectCountourTolerance);
                        if (connectionPoint != UnitPoint.Empty)
                        {
                            if (otherFirstUnitPoint.EqualsInPrecision(connectionPoint, pointTolerance) && !thirdSecondUnitPoint.EqualsInPrecision(connectionPoint, pointTolerance))
                            {
                                fourthUnitPoint = thirdSecondUnitPoint;
                            }
                            else if (thirdSecondUnitPoint.EqualsInPrecision(connectionPoint, pointTolerance) && !thirdSecondUnitPoint.EqualsInPrecision(connectionPoint, pointTolerance))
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

        private static void ApplyLeadSettings(LeadPoint leadPoint, LeadSettings leadSettings, bool isLeadOut)
        {
            if (isLeadOut)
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
