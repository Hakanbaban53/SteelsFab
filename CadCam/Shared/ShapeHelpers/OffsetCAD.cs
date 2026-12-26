using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class OffsetCAD
    {
        /// <summary>Which ends of two consecutive shapes meet.</summary>
        private enum Ends
        {
            StartStart,
            StartEnd,
            EndStart,
            EndEnd
        }

        public static void ProcessOffsetSharpCorner(CommonCanvas commonCanvas, CAMShapeTool camShapeTool, OffsetShape? offsetShape)
        {
            if (offsetShape == null)
            {
                return;
            }
            if (camShapeTool == null)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                return;
            }
            CAMShapeTool? offsetCopy = OffsetShapeCopy(camShapeTool, offsetShape.OffsetBy, offsetShape.OffsetInside);
            if (offsetCopy == null)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPE_FOR_OFFSET"), CommonFunction.GetUIMessage("Offset_Failure_Warning"));
                return;
            }
            ArgumentNullException.ThrowIfNull(commonCanvas);
            commonCanvas.DataModel.AddObjects(commonCanvas.DataModel.ActiveLayer, offsetCopy.GetDrawingObjects());
            if (!offsetShape.KeepOriginalShape)
            {
                commonCanvas.DataModel.DeleteObjects(commonCanvas.DataModel.SelectedObjects);
            }
        }

        /// <summary>The shape with all its contours offset, or null when any contour cannot be offset.</summary>
        internal static CAMShapeTool? OffsetShapeCopy(CAMShapeTool shape, double distance, bool inside)
        {
            if (distance == 0.0)
            {
                return shape;
            }
            CloseShapeTool outer = (CloseShapeTool)shape.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            CAMShapeTool? offsetCopy = BuildOffsetShape(shape, distance, inside, outer);
            if (offsetCopy != null)
            {
                offsetCopy.Data = shape.Data;
            }
            return offsetCopy;
        }

        private static CAMShapeTool? BuildOffsetShape(CAMShapeTool camShape, double distance, bool offsetInside, CloseShapeTool outer)
        {
            if (!TryOffsetContour(distance, offsetInside, outer))
            {
                return null;
            }
            List<CloseShapeTool> list = [];
            bool otherOffsetInside = !offsetInside;
            for (int i = 0; i < camShape.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShape = camShape.CAMShapeParam.ClosedShapeInnerObjects[i];
                closeShape.IsOuterShape = camShape.CAMShapeParam.ClosedShapeInnerObjects.Count > 1 && camShape.CAMShapeParam.ClosedShapeInnerObjects[i].IsOuterShape;
                CloseShapeTool otherOuter = (CloseShapeTool)closeShape.Clone();
                if (!TryOffsetContour(distance, otherOffsetInside, otherOuter)
                    || new CAMShapeTool(otherOuter.CloseShapeParam.DrawingObjects).CAMShapeParam.ClosedShapeOuterLayer == null)
                {
                    return null;
                }
                list.Add(otherOuter);
            }
            CAMShapeTool camShapeTool = CAMShapeTool.New(camShape.Id, outer, list, camShape.CAMShapeParam.MarkingShapes, camShape.CAMShapeParam.OpenShapes);
            camShapeTool.Id = camShape.Id;
            camShapeTool.UniqueID = camShape.UniqueID;
            CAMShapeTool otherCamShapeTool = (CAMShapeTool)camShapeTool.Clone();
            List<CloseShapeTool> closeShapes = [otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), .. otherCamShapeTool.CAMShapeParam.ClosedShapeInnerObjects];
            CAMShapeTool? secondCamShapeTool = TryCreateShapeTool(closeShapes, otherCamShapeTool.CAMShapeParam.MarkingShapes, otherCamShapeTool.CAMShapeParam.OpenShapes);
            return secondCamShapeTool != null ? camShapeTool : null;
        }

        private static bool TryOffsetContour(double offsetBy, bool offsetInside, CloseShapeTool outer)
        {
            OffsetShape offsetShape = new()
            {
                OffsetBy = offsetBy,
                OffsetInside = offsetInside
            };
            OffsetShape otherOffsetShape = offsetShape;
            CloseShapeTool? closeShape = OffsetContour((CloseShapeTool)outer.Clone(), otherOffsetShape);
            if (closeShape != null)
            {
                List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        drawingObjects[i] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                    }
                }
                outer.CloseShapeParam.DrawingObjects.Clear();
                outer.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                return true;
            }
            return false;
        }

        private static CloseShapeTool? OffsetContour(CloseShapeTool closeShape, OffsetShape offsetShape)
        {
            double offsetBy = offsetShape.OffsetBy;
            bool offsetInside = offsetShape.OffsetInside;
            List<IDrawObject> shapes = closeShape.CloseShapeParam.DrawingObjects;
            if (shapes is [{ IsCloseShape: true, ObjectType: not (CommonEnums.EShape.Rectangle or CommonEnums.EShape.Polygon or CommonEnums.EShape.PolyLine) } only])
            {
                IDrawObject? drawObject = only.Offset(offsetBy, offsetInside, closeShape);
                if (drawObject == null)
                {
                    return null;
                }
                shapes[0] = drawObject;
                return closeShape;
            }
            List<IDrawObject>? list = Offset(offsetShape, closeShape);
            if (list == null)
            {
                return null;
            }
            closeShape.CloseShapeParam.DrawingObjects = list;
            return closeShape;
        }

        private static List<IDrawObject>? Offset(OffsetShape offsetShape, CloseShapeTool closeShape)
        {
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            List<IDrawObject> secondDrawObjects = ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawingObjects, convertFullEllipses: false);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(secondDrawObjects);
            if (closedShapes.Count == 0)
            {
                return null;
            }
            CloseShapeTool closeShapeTool = closedShapes.First();
            secondDrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            for (int i = 0; i < secondDrawObjects.Count; i++)
            {
                IDrawObject drawObject = secondDrawObjects[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    ArcTool arcTool = (ArcTool)drawObject;
                    if (ArcHelper.GetArcLenght(arcTool.ArcParam) < 0.01)
                    {
                        secondDrawObjects.RemoveAt(i);
                        i--;
                    }
                    else
                    {
                        drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                        secondDrawObjects[i] = drawObject;
                    }
                }
            }
            AlignDirections(ref secondDrawObjects);
            IEnumerable<UnitPoint> enumerable = GetOutlinePoints(secondDrawObjects);
            IEnumerable<UnitPoint> otherPoints = enumerable.First().IsEqual(enumerable.Last()) ? enumerable.Take(enumerable.Count() - 1) : enumerable;
            CommonEnums.EArc3PDirection eArc3PDirection = GetArcDirection(otherPoints);
            if (offsetShape.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseContour(ref secondDrawObjects);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseContour(ref secondDrawObjects);
            }
            List<IDrawObject> list = [];
            for (int j = 0; j < secondDrawObjects.Count; j++)
            {
                list.Add(secondDrawObjects[j].Clone());
            }
            closeShape = CloseShapeTool.CreateCloseShapeFromShapes([.. secondDrawObjects])
                ?? throw new InvalidOperationException("The offset contour must contain drawing objects.");
            for (int k = 0; k < secondDrawObjects.Count; k++)
            {
                switch (secondDrawObjects[k].ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter shapeParam = (CurveParameter)secondDrawObjects[k].ShapeParam;
                            shapeParam = OffsetHelper.OffsetCurve(shapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, eArc3PDirection);
                            if (shapeParam.Radius > 0.0)
                            {
                                secondDrawObjects[k].ShapeParam = shapeParam;
                                break;
                            }
                            LineTool lineTool = (LineTool)(secondDrawObjects[k] = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)list[k]));
                            list[k] = lineTool.Clone();
                            k--;
                            break;
                        }
                    case CommonEnums.EShape.Ellipse:
                        {
                            EllipseTool ellipseTool = (EllipseTool)secondDrawObjects[k];
                            IDrawObject? otherDrawObject = ellipseTool.Offset(offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
                            if (otherDrawObject is EllipseTool ellipse)
                            {
                                ellipseTool.EllipseParam.XRadius = ellipse.EllipseParam.XRadius;
                                ellipseTool.EllipseParam.YRadius = ellipse.EllipseParam.YRadius;
                            }
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        secondDrawObjects[k].ShapeParam = OffsetHelper.OffsetLine((LineParameter)secondDrawObjects[k].ShapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
                        break;
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or
                        CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                        CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or
                        CommonEnums.EShape.Arc3 or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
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
            if (secondDrawObjects.Count < 2)
            {
                return null;
            }
            if (secondDrawObjects.Count == 2)
            {
                IDrawObject thirdDrawObject = secondDrawObjects[0];
                IDrawObject fourthDrawObject = secondDrawObjects[1];
                if (thirdDrawObject.ObjectType == CommonEnums.EShape.Line && fourthDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? secondDrawObject = null;
            List<IDrawObject> drawObjects = [];
            List<IDrawObject>? otherDrawObjects = null;
            int num = 0;
            while (true)
            {
                if (num < secondDrawObjects.Count)
                {
                    int followingIndex = (num + 1) % secondDrawObjects.Count;
                    IDrawObject fifthDrawObject = secondDrawObjects[num];
                    IDrawObject sixthDrawObject = secondDrawObjects[followingIndex];
                    if (fifthDrawObject.ObjectType == CommonEnums.EShape.Line && sixthDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool secondShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, fifthDrawObject.ShapeParam);
                        LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, sixthDrawObject.ShapeParam);
                        LineParameter lineParameter = (LineParameter)list[num].ShapeParam;
                        otherDrawObjects = JoinLineToLine(secondShape, shape, offsetShape.OffsetBy, offsetShape.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (fifthDrawObject.ObjectType == CommonEnums.EShape.Line && sixthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool line = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, fifthDrawObject.ShapeParam);
                        CurveTool fifthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, sixthDrawObject.ShapeParam);
                        LineParameter otherLineParameter = (LineParameter)list[num].ShapeParam;
                        otherDrawObjects = JoinLineToCurve(line, fifthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherLineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (fifthDrawObject.ObjectType == CommonEnums.EShape.Curve && sixthDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, fifthDrawObject.ShapeParam);
                        LineTool otherShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, sixthDrawObject.ShapeParam);
                        CurveParameter curveParameter = (CurveParameter)list[num].ShapeParam;
                        otherDrawObjects = JoinCurveToLine(secondDrawObject as CurveTool ?? curve, otherShape, offsetShape.OffsetBy, offsetShape.OffsetInside, curveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (fifthDrawObject.ObjectType == CommonEnums.EShape.Curve && sixthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool thirdShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, fifthDrawObject.ShapeParam);
                        CurveTool fourthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, sixthDrawObject.ShapeParam);
                        CurveParameter otherCurveParameter = (CurveParameter)list[num].ShapeParam;
                        otherDrawObjects = JoinCurveToCurve(thirdShape, fourthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (fifthDrawObject.ObjectType == CommonEnums.EShape.Circle && sixthDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        otherDrawObjects ??= [];
                        otherDrawObjects.Add(fifthDrawObject);
                        otherDrawObjects.Add(sixthDrawObject);
                    }
                    if (otherDrawObjects == null || otherDrawObjects.Count <= 0)
                    {
                        break;
                    }
                    if (num > 0 && secondDrawObject != null)
                    {
                        UnitPoint[] points = otherDrawObjects[0].ShapeParam.Points;
                        if (fifthDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)fifthDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            points =
                            [
                                secondDrawObject.ShapeParam.Points[2],
                                points[1],
                                points[0]
                            ];
                            otherDrawObjects[0].ShapeParam.Points = points;
                        }
                        else
                        {
                            ref UnitPoint reference = ref points[0];
                            reference = secondDrawObject.ShapeParam.Points[0];
                            otherDrawObjects[0].ShapeParam.Points = points;
                        }
                    }
                    if (otherDrawObjects.Count == 2)
                    {
                        drawObjects.Add(otherDrawObjects[0]);
                    }
                    else if (otherDrawObjects.Count > 2)
                    {
                        for (int l = 0; l < otherDrawObjects.Count - 1; l++)
                        {
                            drawObjects.Add(otherDrawObjects[l]);
                        }
                    }
                    secondDrawObject = otherDrawObjects.Last();
                    if (followingIndex == 0)
                    {
                        IDrawObject seventhDrawObject = drawObjects.First();
                        UnitPoint[] secondPoints = seventhDrawObject.ShapeParam.Points;
                        if (seventhDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)seventhDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            secondPoints =
                            [
                                secondDrawObject.ShapeParam.Points[2],
                                secondPoints[1],
                                secondPoints[0]
                            ];
                            seventhDrawObject.ShapeParam.Points = secondPoints;
                        }
                        else
                        {
                            ref UnitPoint otherReference = ref secondPoints[0];
                            otherReference = secondDrawObject.ShapeParam.Points[0];
                            seventhDrawObject.ShapeParam.Points = secondPoints;
                        }
                    }
                    num++;
                    continue;
                }
                ShapeOffsetHelper.ResolveLoops(drawObjects);
                for (int m = 0; m < drawObjects.Count; m++)
                {
                    IDrawObject eighthDrawObject = drawObjects[m];
                    if (eighthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter thirdCurveParameter = (CurveParameter)eighthDrawObject.ShapeParam;
                        if (thirdCurveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            thirdCurveParameter.ChangeParameterOrder();
                        }
                        drawObjects[m] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(thirdCurveParameter.CenterPoint, thirdCurveParameter.Radius, thirdCurveParameter.StartAngle, thirdCurveParameter.EndAngle));
                    }
                }
                return drawObjects;
            }
            return null;
        }

        private static List<IDrawObject> JoinLineToLine(LineTool firstLine, LineTool secondLine, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection)
        {
            List<IDrawObject> list = [];
            if (firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                firstLine.LineParam.EndPoint = secondLine.LineParam.StartPoint;
                list.Add(firstLine);
                list.Add(secondLine);
                return list;
            }
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            bool flag = LineHelper.LinesIntersect(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, ref secondUnitPoint, requireOnFirst: true, requireOnSecond: true);
            UnitPoint firstUnitPoint = (PointHelper.Distance(firstLine.LineParam.StartPoint, secondUnitPoint) < PointHelper.Distance(firstLine.LineParam.EndPoint, secondUnitPoint)) ? firstLine.LineParam.StartPoint : firstLine.LineParam.EndPoint;
            UnitPoint unitPoint = (PointHelper.Distance(secondLine.LineParam.StartPoint, secondUnitPoint) < PointHelper.Distance(secondLine.LineParam.EndPoint, secondUnitPoint)) ? secondLine.LineParam.StartPoint : secondLine.LineParam.EndPoint;
            if (PointHelper.Distance(firstUnitPoint, secondUnitPoint) > firstLine.LineParam.Length || PointHelper.Distance(unitPoint, secondUnitPoint) > secondLine.LineParam.Length)
            {
                flag = false;
            }
            if (flag)
            {
                firstLine.LineParam.EndPoint = secondUnitPoint;
                secondLine.LineParam.StartPoint = secondUnitPoint;
                list.Add(firstLine);
                list.Add(secondLine);
            }
            else
            {
                UnitPoint p = ShapeOffsetHelper.FindOffsetCenterPoint(firstLine, secondLine, offsetBy, useInternalJoin, endPoint, eArc3PDirection);
                Bridge(list, firstLine, secondLine, new CurveParameter(firstLine.LineParam.EndPoint, p, secondLine.LineParam.StartPoint), new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
            }
            return list;
        }

        private static List<IDrawObject> JoinLineToCurve(LineTool line, CurveTool curve, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection)
        {
            List<IDrawObject> list = [];
            if (line.LineParam.EndPoint.IsConnected(curve.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                line.LineParam.EndPoint = curve.CurveParam.StartPoint;
                list.Add(line);
                list.Add(curve);
                return list;
            }
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius, line.LineParam.StartPoint.X, line.LineParam.StartPoint.Y, line.LineParam.EndPoint.X, line.LineParam.EndPoint.Y, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                LineTool lineTool = GetEndTangentLine(curve, atStart: true);
                UnitPoint p = ShapeOffsetHelper.FindOffsetCenterPoint(line, lineTool, offsetBy, useInternalJoin, endPoint, eArc3PDirection);
                Bridge(list, line, curve, new CurveParameter(line.LineParam.EndPoint, p, curve.CurveParam.StartPoint), new LineParameter(line.LineParam.EndPoint, lineTool.LineParam.StartPoint));
            }
            else
            {
                UnitPoint unitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                if (num == 2)
                {
                    unitPoint = ChooseLineIntersection(line, unitPoint, secondUnitPoint, useStart: true);
                }
                bool flag = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, unitPoint, CommonConstants.PointTolerance);
                if (flag && !isPointOnCurve)
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    list.Add(line);
                    list.Add(shape);
                    list.Add(curve);
                }
                else
                {
                    line.LineParam.EndPoint = unitPoint;
                    curve.CurveParam.StartPoint = unitPoint;
                    list.Add(line);
                    list.Add(curve);
                }
            }
            return list;
        }

        private static List<IDrawObject> JoinCurveToLine(CurveTool curve, LineTool line, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection)
        {
            List<IDrawObject> list = [];
            if (curve.CurveParam.EndPoint.IsConnected(line.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curve.CurveParam.EndPoint = line.LineParam.StartPoint;
                list.Add(curve);
                list.Add(line);
                return list;
            }
            double firstX = 0.0;
            double firstY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curve.CurveParam.CenterPoint.X, curve.CurveParam.CenterPoint.Y, curve.CurveParam.Radius, line.LineParam.StartPoint.X, line.LineParam.StartPoint.Y, line.LineParam.EndPoint.X, line.LineParam.EndPoint.Y, ref firstX, ref firstY, ref secondX, ref secondY);
            if (num == 0)
            {
                LineTool lineTool = GetEndTangentLine(curve, atStart: false);
                UnitPoint p = ShapeOffsetHelper.FindOffsetCenterPoint(lineTool, line, offsetBy, useInternalJoin, endPoint, eArc3PDirection);
                Bridge(list, curve, line, new CurveParameter(curve.CurveParam.EndPoint, p, line.LineParam.StartPoint), new LineParameter(lineTool.LineParam.EndPoint, line.LineParam.StartPoint));
            }
            else
            {
                UnitPoint unitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                if (num == 2)
                {
                    unitPoint = ChooseLineIntersection(line, unitPoint, secondUnitPoint, useStart: false);
                }
                line.LineParam.StartPoint = unitPoint;
                curve.CurveParam.EndPoint = unitPoint;
                list.Add(curve);
                list.Add(line);
            }
            return list;
        }

        private static List<IDrawObject> JoinCurveToCurve(CurveTool firstCurve, CurveTool secondCurve, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection)
        {
            List<IDrawObject> list = [];
            if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                firstCurve.CurveParam.EndPoint = secondCurve.CurveParam.StartPoint;
                list.Add(firstCurve);
                list.Add(secondCurve);
                return list;
            }
            double hitX = 0.0;
            double hitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            if (CircleHelper.CircleCirlceIntersection(firstCurve.CurveParam.CenterPoint.X, firstCurve.CurveParam.CenterPoint.Y, firstCurve.CurveParam.Radius, secondCurve.CurveParam.CenterPoint.X, secondCurve.CurveParam.CenterPoint.Y, secondCurve.CurveParam.Radius, ref hitX, ref hitY, ref secondX, ref secondY) == 0)
            {
                LineTool lineTool = GetEndTangentLine(firstCurve, atStart: false);
                LineTool endTangentLine = GetEndTangentLine(secondCurve, atStart: true);
                UnitPoint p = ShapeOffsetHelper.FindOffsetCenterPoint(lineTool, endTangentLine, offsetBy, useInternalJoin, endPoint, eArc3PDirection);
                Bridge(list, firstCurve, secondCurve, new CurveParameter(firstCurve.CurveParam.EndPoint, p, secondCurve.CurveParam.StartPoint), new LineParameter(lineTool.LineParam.EndPoint, endTangentLine.LineParam.StartPoint));
            }
            else
            {
                UnitPoint unitPoint = new(hitX, hitY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                unitPoint = ChooseCurveIntersection(firstCurve, secondCurve, unitPoint, secondUnitPoint);
                bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, unitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, unitPoint, CommonConstants.PointTolerance);
                if (flag && isPointOnCurve)
                {
                    firstCurve.CurveParam.EndPoint = unitPoint;
                    secondCurve.CurveParam.StartPoint = unitPoint;
                    list.Add(firstCurve);
                    list.Add(secondCurve);
                }
                else if (!flag && !isPointOnCurve)
                {
                    LineTool line = GetEndTangentLine(firstCurve, atStart: false);
                    LineTool otherEndTangentLine = GetEndTangentLine(secondCurve, atStart: true);
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, otherEndTangentLine.LineParam.StartPoint));
                    list.Add(firstCurve);
                    list.Add(shape);
                    list.Add(secondCurve);
                }
                else
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstCurve.CurveParam.EndPoint, secondCurve.CurveParam.StartPoint));
                    list.Add(firstCurve);
                    list.Add(drawObject);
                    list.Add(secondCurve);
                }
            }
            return list;
        }

        /// <summary>Joins two segments that do not meet with an arc, or with a line when the points give no arc.</summary>
        private static void Bridge(List<IDrawObject> joined, IDrawObject first, IDrawObject second, CurveParameter arc, LineParameter line)
        {
            joined.Add(first);
            joined.Add(arc.CenterPoint.IsNaN
                ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, line)
                : ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc));
            joined.Add(second);
        }

        private static UnitPoint ChooseCurveIntersection(CurveTool firstCurve, CurveTool secondCurve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool isPointOnCurve = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool isFirstOnBoth = flag && isPointOnCurve;
            bool isSecondOnFirst = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool isSecondOnSecond = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool isSecondOnBoth = isSecondOnFirst && isSecondOnSecond;
            return isFirstOnBoth && isSecondOnBoth
                ? (PointHelper.Distance(firstCurve.CurveParam.EndPoint, firstUnitPoint) < PointHelper.Distance(firstCurve.CurveParam.EndPoint, secondUnitPoint)) ? firstUnitPoint : secondUnitPoint
                : isFirstOnBoth
                ? firstUnitPoint
                : isSecondOnBoth
                ? secondUnitPoint
                : !flag && !isPointOnCurve
                ? !isSecondOnFirst && !isSecondOnSecond
                    ? (PointHelper.Distance(firstCurve.CurveParam.EndPoint, firstUnitPoint) < PointHelper.Distance(firstCurve.CurveParam.EndPoint, secondUnitPoint)) ? firstUnitPoint : secondUnitPoint
                    : secondUnitPoint
                : firstUnitPoint;
        }

        private static LineTool GetEndTangentLine(CurveTool curve, bool atStart)
        {
            UnitPoint[] polylinePoints = curve.GetPolylinePoints(isAllPoints: false);
            List<UnitPoint> list = atStart ? [.. polylinePoints.Take(2)] : [.. polylinePoints.Skip(polylinePoints.Length - 2)];
            return (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(list[0], list[1]));
        }

        private static UnitPoint ChooseLineIntersection(LineTool line, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, bool useStart)
        {
            UnitPoint anchor = useStart ? line.LineParam.EndPoint : line.LineParam.StartPoint;
            return PointHelper.Distance(anchor, firstUnitPoint) > PointHelper.Distance(anchor, secondUnitPoint) ? secondUnitPoint : firstUnitPoint;
        }

        private static CommonEnums.EArc3PDirection GetArcDirection(IEnumerable<UnitPoint> unitPoints)
        {
            CommonEnums.ERotationDirection direction = HitUtil.GetDirection([.. unitPoints]);
            return direction != CommonEnums.ERotationDirection.CW ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
        }

        private static List<UnitPoint> GetOutlinePoints(List<IDrawObject> drawObjects)
        {
            List<UnitPoint> list = [];
            foreach (UnitPoint[] item in drawObjects.Select(drawObject => drawObject.GetPolylinePoints(isAllPoints: true)))
            {
                if (list.Count > 0)
                {
                    list.AddRange(list.Last().IsEqual(item.First()) ? item.Skip(1) : item);
                }
                else
                {
                    list.AddRange(item);
                }
            }
            return list;
        }

        private static void ReverseContour(ref List<IDrawObject> drawObjects)
        {
            drawObjects.Reverse();
            for (int i = 0; i < drawObjects.Count; i++)
            {
                drawObjects[i].ShapeParam.ChangeParameterOrder();
            }
        }

        private static void AlignDirections(ref List<IDrawObject> drawObjects)
        {
            for (int i = 0; i < drawObjects.Count - 1; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                IDrawObject otherDrawObject = drawObjects[i + 1];
                if (drawObject.ObjectType == CommonEnums.EShape.Circle || otherDrawObject.ObjectType == CommonEnums.EShape.Circle)
                {
                    continue;
                }
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    if (otherDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        AlignLines((LineTool)drawObject, (LineTool)otherDrawObject);
                    }
                    else if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        AlignLineAndCurve((LineTool)drawObject, (CurveTool)otherDrawObject);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (otherDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        AlignCurveAndLine((CurveTool)drawObject, (LineTool)otherDrawObject);
                    }
                    else if (otherDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        AlignCurves((CurveTool)drawObject, (CurveTool)otherDrawObject);
                    }
                }
            }
        }

        private static Ends? FindNearestEnds(UnitPoint firstStart, UnitPoint firstEnd, UnitPoint secondStart, UnitPoint secondEnd)
        {
            Ends? nearest = null;
            double nearestDistance = double.MaxValue;
            // On equal distances the first pair wins.
            foreach ((Ends ends, UnitPoint first, UnitPoint second) in new[]
            {
                (Ends.StartEnd, firstStart, secondEnd),
                (Ends.StartStart, firstStart, secondStart),
                (Ends.EndEnd, firstEnd, secondEnd),
                (Ends.EndStart, firstEnd, secondStart)
            })
            {
                double distance = double.NaN;
                if (first.IsConnected(second, CommonConstants.ArrangeTolerance, ref distance) && distance < nearestDistance)
                {
                    nearest = ends;
                    nearestDistance = distance;
                }
            }
            return nearest;
        }

        private static void AlignLines(LineTool first, LineTool second)
        {
            LineParameter a = first.LineParam;
            LineParameter b = second.LineParam;
            Ends? ends = a.EndPoint.IsConnected(b.EndPoint) ? Ends.EndEnd
                : a.EndPoint.IsConnected(b.StartPoint) ? Ends.EndStart
                : a.StartPoint.IsConnected(b.StartPoint) ? Ends.StartStart
                : a.StartPoint.IsConnected(b.EndPoint) ? Ends.StartEnd
                : FindNearestEnds(a.StartPoint, a.EndPoint, b.StartPoint, b.EndPoint);
            if (ends is Ends.StartStart or Ends.StartEnd)
            {
                a.ChangeParameterOrder();
            }
            if (ends is Ends.EndEnd or Ends.StartEnd)
            {
                b.ChangeParameterOrder();
            }
        }

        private static void AlignLineAndCurve(LineTool lineTool, CurveTool curveTool)
        {
            LineParameter line = lineTool.LineParam;
            CurveParameter curve = curveTool.CurveParam;
            Ends? ends = line.EndPoint.IsConnected(curve.StartPoint) ? Ends.EndStart
                : line.StartPoint.IsConnected(curve.EndPoint) ? Ends.StartEnd
                : line.StartPoint.IsConnected(curve.StartPoint) ? Ends.StartStart
                : line.EndPoint.IsConnected(curve.EndPoint) ? Ends.EndEnd
                : null;
            if (ends == null)
            {
                ends = FindNearestEnds(line.StartPoint, line.EndPoint, curve.StartPoint, curve.EndPoint);
                // Only nearly touching at the start: keep the line if its end is on the arc.
                if (ends == Ends.StartStart && ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, line.EndPoint, CommonConstants.ArrangeTolerance, curve.Direction))
                {
                    return;
                }
            }
            if (ends is Ends.StartStart or Ends.StartEnd)
            {
                line.ChangeParameterOrder();
            }
            if (ends is Ends.EndEnd or Ends.StartEnd)
            {
                curve.ChangeParameterOrder();
            }
        }

        private static void AlignCurveAndLine(CurveTool curveTool, LineTool lineTool)
        {
            CurveParameter curve = curveTool.CurveParam;
            LineParameter line = lineTool.LineParam;
            Ends? ends = curve.StartPoint.IsConnected(line.EndPoint) ? Ends.StartEnd
                : curve.StartPoint.IsConnected(line.StartPoint) ? Ends.StartStart
                : curve.EndPoint.IsConnected(line.EndPoint) ? Ends.EndEnd
                : curve.EndPoint.IsConnected(line.StartPoint) ? Ends.EndStart
                : null;
            if (ends == null)
            {
                ends = FindNearestEnds(curve.StartPoint, curve.EndPoint, line.StartPoint, line.EndPoint);
                if (ends == Ends.EndStart)
                {
                    double distance = double.NaN;
                    if (!curve.StartPoint.IsConnected(line.EndPoint, CommonConstants.ArrangeTolerance, ref distance)
                        && ArcHelper.IsPointInCurve(curve.CenterPoint, curve.Radius, curve.StartAngle, curve.EndAngle, line.EndPoint, CommonConstants.ArrangeTolerance, curve.Direction))
                    {
                        line.ChangeParameterOrder();
                    }
                    return;
                }
            }
            if (ends is Ends.StartStart or Ends.StartEnd)
            {
                curve.ChangeParameterOrder();
            }
            if (ends is Ends.EndEnd or Ends.StartEnd)
            {
                line.ChangeParameterOrder();
            }
        }

        private static void AlignCurves(CurveTool first, CurveTool second)
        {
            CurveParameter a = first.CurveParam;
            CurveParameter b = second.CurveParam;
            Ends? ends = a.StartPoint.IsConnected(b.EndPoint) ? Ends.StartEnd
                : a.StartPoint.IsConnected(b.StartPoint) ? Ends.StartStart
                : a.EndPoint.IsConnected(b.EndPoint) ? Ends.EndEnd
                : a.EndPoint.IsConnected(b.StartPoint) ? Ends.EndStart
                : FindNearestEnds(a.StartPoint, a.EndPoint, b.StartPoint, b.EndPoint);
            if (ends is Ends.StartStart or Ends.StartEnd)
            {
                a.ChangeParameterOrder();
            }
            if (ends is Ends.EndEnd or Ends.StartEnd)
            {
                b.ChangeParameterOrder();
            }
        }

        private static CAMShapeTool? TryCreateShapeTool(List<CloseShapeTool> closeShapes, IEnumerable<CloseShapeTool> markingShapes, IEnumerable<CloseShapeTool> openShapes)
        {
            if (closeShapes.Count == 0)
            {
                return null;
            }
            try
            {
                CAMShapeTool cAMShapeTool = new(closeShapes, markingShapes, openShapes);
                return cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null ? cAMShapeTool : null;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return null;
            }
        }
    }
}
