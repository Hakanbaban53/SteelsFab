using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal static class ShapeOffsetHelper
    {
        public class VertexConnection
        {
            public enum ConnectionType
            {
                StartStart,
                StartEnd,
                EndStart,
                EndEnd
            }

            public ConnectionType Type { get; set; }

            public double Distance { get; set; }
        }

        public class VertexConnection2
        {
            public int Index { get; set; }

            public double Distance { get; set; }
        }

        public static CAMShapeTool? OffsetCamShape(double offsetBy, CAMShapeTool camShapeTool, bool cloneFirst = false, bool allowInnerCountChange = false)
        {
            if (offsetBy == 0.0)
            {
                return camShapeTool;
            }
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CAMShapeTool? cAMShapeTool = cloneFirst ? ((CAMShapeTool)camShapeTool.Clone()) : camShapeTool;
            CAMShapeTool? otherCamShapeTool = cAMShapeTool.Offset(offsetBy, isInsideOffset: false);
            if (otherCamShapeTool != null && (allowInnerCountChange || camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count == otherCamShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count))
            {
                otherCamShapeTool.Data = camShapeTool.Data;
                otherCamShapeTool.DrawingFillColor = camShapeTool.DrawingFillColor;
                return otherCamShapeTool;
            }
            return null;
        }

        public static CAMShapeTool OffsetCamShape(CAMShapeTool camShapeTool, double offsetBy, out bool isSuccessful, bool allowInnerCountChange = false)
        {
            if (offsetBy == 0.0)
            {
                isSuccessful = true;
                return camShapeTool;
            }
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CloseShapeTool closeShape = (CloseShapeTool)camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            if (camShapeTool.Offset(offsetBy, isInsideOffset: false, closeShape, canResolveLoops: false) is CAMShapeTool cAMShapeTool && (allowInnerCountChange || camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count == cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count))
            {
                cAMShapeTool.Data = camShapeTool.Data;
                cAMShapeTool.DrawingFillColor = camShapeTool.DrawingFillColor;
                isSuccessful = true;
                return cAMShapeTool;
            }
            isSuccessful = false;
            return camShapeTool;
        }

        public static CAMShapeTool OffsetCamShapeSharpCorner(CAMShapeTool camShapeTool, double num, bool offsetInside, out bool isSuccessful)
        {
            if (num == 0.0)
            {
                isSuccessful = true;
                return camShapeTool;
            }
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CloseShapeTool contour = (CloseShapeTool)camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            if (CAMShapeToolOffsetTestAlgo(camShapeTool, num, offsetInside, contour, canResolveLoop: true) is not CAMShapeTool cAMShapeTool)
            {
                isSuccessful = false;
                return camShapeTool;
            }
            cAMShapeTool.Data = camShapeTool.Data;
            isSuccessful = true;
            return cAMShapeTool;
        }

        public static CAMShapeTool OffsetCamShapeTest(CAMShapeTool camShapeTool, double num, out bool isSuccessful)
        {
            if (num == 0.0)
            {
                isSuccessful = true;
                return camShapeTool;
            }
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CloseShapeTool contour = (CloseShapeTool)camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            if (CAMShapeToolOffsetTestAlgo(camShapeTool, num, offsetInside: false, contour, canResolveLoop: false) is not CAMShapeTool cAMShapeTool)
            {
                isSuccessful = false;
                return camShapeTool;
            }
            cAMShapeTool.Data = camShapeTool.Data;
            isSuccessful = true;
            return cAMShapeTool;
        }

        public static IDrawObject? CAMShapeToolOffsetTestAlgo(CAMShapeTool camShapeTool, double num, bool offsetInside, CloseShapeTool closeShape, bool canResolveLoop)
        {
            if (CloseShapeOffsetTestAlgo(num, offsetInside, closeShape, canResolveLoop) is not CloseShapeTool closeShapeTool)
            {
                return null;
            }
            List<CloseShapeTool> list = [];
            bool innerOffsetInside = !offsetInside;
            ArgumentNullException.ThrowIfNull(camShapeTool);
            for (int i = 0; i < camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool otherCloseShape = camShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i];
                otherCloseShape.IsOuterShape = camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count > 1 && camShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i].IsOuterShape;
                CloseShapeTool thirdCloseShape = (CloseShapeTool)otherCloseShape.Clone();
                if (CloseShapeOffsetTestAlgo(num, innerOffsetInside, thirdCloseShape, canResolveLoop) is CloseShapeTool drawObject)
                {
                    CAMShapeTool cAMShapeTool = new(drawObject.CloseShapeParam.DrawingObjects);
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        list.Add(drawObject);
                    }
                }
            }
            CAMShapeTool otherCamShapeTool = CAMShapeTool.New(camShapeTool.Id, closeShapeTool, list, camShapeTool.CAMShapeParam.MarkingShapes, camShapeTool.CAMShapeParam.OpenShapes);
            otherCamShapeTool.Id = camShapeTool.Id;
            otherCamShapeTool.UniqueID = camShapeTool.UniqueID;
            CAMShapeTool secondCamShapeTool = (CAMShapeTool)otherCamShapeTool.Clone();
            List<CloseShapeTool> closeShapes = [secondCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()];
            List<CloseShapeTool> otherCloseShapes = closeShapes;
            otherCloseShapes.AddRange([.. secondCamShapeTool.CAMShapeParam.ClosedShapeInnerObjects]);
            CAMShapeTool? thirdCamShapeTool = TryCreatePart(otherCloseShapes, secondCamShapeTool.CAMShapeParam.MarkingShapes, secondCamShapeTool.CAMShapeParam.OpenShapes);
            return thirdCamShapeTool != null ? otherCamShapeTool : (IDrawObject?)null;
        }

        private static CAMShapeTool? TryCreatePart(List<CloseShapeTool> closeShapes, IEnumerable<CloseShapeTool> markingShapes, IEnumerable<CloseShapeTool> openShapes)
        {
            CAMShapeTool? result = null;
            if (closeShapes != null && closeShapes.Count > 0)
            {
                try
                {
                    CAMShapeTool cAMShapeTool = new(closeShapes, markingShapes, openShapes);
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        return cAMShapeTool;
                    }
                }
                catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
                {
                }
                return result;
            }
            return result;
        }

        public static IDrawObject? CloseShapeOffsetTestAlgo(double num, bool offsetInside, CloseShapeTool closeShape, bool canResolveLoop)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            if (!OffsetContourInPlace(num, offsetInside, closeShape, canResolveLoop))
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShape);
                if (cAMShapeTool == null)
                {
                    return null;
                }
            }
            return closeShape;
        }

        private static bool OffsetContourInPlace(double offsetBy, bool offsetInside, CloseShapeTool closeShape, bool canResolveLoop)
        {
            OffsetShape offsetShape = new()
            {
                OffsetBy = offsetBy,
                OffsetInside = offsetInside,
                CanResolveLoop = canResolveLoop
            };
            OffsetShape otherOffsetShape = offsetShape;
            CloseShapeTool? otherCloseShape = (CloseShapeTool)closeShape.Clone();
            OffsetCloseShape(ref otherCloseShape, otherOffsetShape);
            if (otherCloseShape != null)
            {
                List<IDrawObject> drawingObjects = otherCloseShape.CloseShapeParam.DrawingObjects;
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
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                return true;
            }
            return false;
        }

        public static void ArrangeShapesInStartEndFormat(ref List<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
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
                        ConnectLineToLine((LineTool)drawObject, (LineTool)otherDrawObject);
                    }
                    else
                    {
                        ConnectLineToCurve((LineTool)drawObject, (CurveTool)otherDrawObject, lineComesFirst: true);
                    }
                }
                else if (otherDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    ConnectLineToCurve((LineTool)otherDrawObject, (CurveTool)drawObject, lineComesFirst: false);
                }
                else
                {
                    AlignCurveToCurve((CurveTool)drawObject, (CurveTool)otherDrawObject);
                }
            }
        }

        internal static void ConnectLineToLine(LineTool firstLine, LineTool secondLine)
        {
            if (firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.EndPoint))
            {
                secondLine.LineParam.ChangeParameterOrder();
            }
            else
            {
                if (firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.StartPoint))
                {
                    return;
                }
                if (firstLine.LineParam.StartPoint.IsConnected(secondLine.LineParam.StartPoint))
                {
                    firstLine.LineParam.ChangeParameterOrder();
                    return;
                }
                if (firstLine.LineParam.StartPoint.IsConnected(secondLine.LineParam.EndPoint))
                {
                    firstLine.ShapeParam.ChangeParameterOrder();
                    secondLine.ShapeParam.ChangeParameterOrder();
                    return;
                }
                List<VertexConnection> vertexConnections = [];
                double naN = double.NaN;
                if (firstLine.LineParam.StartPoint.IsConnected(secondLine.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartEnd,
                        Distance = naN
                    });
                }
                if (firstLine.LineParam.StartPoint.IsConnected(secondLine.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartStart,
                        Distance = naN
                    });
                }
                if (firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndEnd,
                        Distance = naN
                    });
                }
                if (firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndStart,
                        Distance = naN
                    });
                }
                if (vertexConnections.Count == 0)
                {
                    return;
                }
                VertexConnection? vertexConnection = vertexConnections.FirstOrDefault(otherVertexConnection => otherVertexConnection.Distance == vertexConnections.Min(secondVertexConnection => secondVertexConnection.Distance));
                if (vertexConnection != null)
                {
                    switch (vertexConnection.Type)
                    {
                        case VertexConnection.ConnectionType.StartStart:
                            firstLine.LineParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.StartEnd:
                            firstLine.ShapeParam.ChangeParameterOrder();
                            secondLine.ShapeParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.EndEnd:
                            secondLine.LineParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.EndStart:
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        internal static void ConnectLineToCurve(LineTool line, CurveTool curve, bool lineComesFirst)
        {
            if (lineComesFirst)
            {
                if (line.LineParam.EndPoint.IsConnected(curve.CurveParam.StartPoint))
                {
                    return;
                }
                if (line.LineParam.StartPoint.IsConnected(curve.CurveParam.EndPoint))
                {
                    line.LineParam.ChangeParameterOrder();
                    curve.CurveParam.ChangeParameterOrder();
                    return;
                }
                if (line.LineParam.StartPoint.IsConnected(curve.CurveParam.StartPoint))
                {
                    line.LineParam.ChangeParameterOrder();
                    return;
                }
                if (line.LineParam.EndPoint.IsConnected(curve.CurveParam.EndPoint))
                {
                    curve.CurveParam.ChangeParameterOrder();
                    return;
                }
                List<VertexConnection> vertexConnections = [];
                double naN = double.NaN;
                if (line.LineParam.StartPoint.IsConnected(curve.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartEnd,
                        Distance = naN
                    });
                }
                if (line.LineParam.StartPoint.IsConnected(curve.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartStart,
                        Distance = naN
                    });
                }
                if (line.LineParam.EndPoint.IsConnected(curve.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndEnd,
                        Distance = naN
                    });
                }
                if (line.LineParam.EndPoint.IsConnected(curve.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndStart,
                        Distance = naN
                    });
                }
                if (vertexConnections.Count == 0)
                {
                    return;
                }
                VertexConnection? vertexConnection = vertexConnections.FirstOrDefault(otherVertexConnection => otherVertexConnection.Distance == vertexConnections.Min(secondVertexConnection => secondVertexConnection.Distance));
                if (vertexConnection == null)
                {
                    return;
                }
                switch (vertexConnection.Type)
                {
                    case VertexConnection.ConnectionType.StartStart:
                        {
                            CurveParameter curveParam = curve.CurveParam;
                            if (!ArcHelper.IsPointInCurve(curveParam.CenterPoint, curveParam.Radius, curveParam.StartAngle, curveParam.EndAngle, line.LineParam.EndPoint, CommonConstants.ArrangeTolerance, curveParam.Direction))
                            {
                                line.LineParam.ChangeParameterOrder();
                            }
                            break;
                        }
                    case VertexConnection.ConnectionType.StartEnd:
                        line.LineParam.ChangeParameterOrder();
                        curve.CurveParam.ChangeParameterOrder();
                        break;
                    case VertexConnection.ConnectionType.EndEnd:
                        curve.CurveParam.ChangeParameterOrder();
                        break;
                    case VertexConnection.ConnectionType.EndStart:
                        break;
                    default:
                        break;
                }
            }
            else if (curve.CurveParam.StartPoint.IsConnected(line.LineParam.EndPoint))
            {
                line.LineParam.ChangeParameterOrder();
                curve.CurveParam.ChangeParameterOrder();
            }
            else if (curve.CurveParam.StartPoint.IsConnected(line.LineParam.StartPoint))
            {
                curve.CurveParam.ChangeParameterOrder();
            }
            else if (curve.CurveParam.EndPoint.IsConnected(line.LineParam.EndPoint))
            {
                line.LineParam.ChangeParameterOrder();
            }
            else
            {
                if (curve.CurveParam.EndPoint.IsConnected(line.LineParam.StartPoint))
                {
                    return;
                }
                List<VertexConnection> otherVertexConnections = [];
                double distance = double.NaN;
                if (curve.CurveParam.StartPoint.IsConnected(line.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref distance))
                {
                    otherVertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartEnd,
                        Distance = distance
                    });
                }
                if (curve.CurveParam.StartPoint.IsConnected(line.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref distance))
                {
                    otherVertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartStart,
                        Distance = distance
                    });
                }
                if (curve.CurveParam.EndPoint.IsConnected(line.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref distance))
                {
                    otherVertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndEnd,
                        Distance = distance
                    });
                }
                if (curve.CurveParam.EndPoint.IsConnected(line.LineParam.StartPoint, CommonConstants.ArrangeTolerance, ref distance))
                {
                    otherVertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndStart,
                        Distance = distance
                    });
                }
                if (otherVertexConnections.Count == 0)
                {
                    return;
                }
                VertexConnection? thirdVertexConnection = otherVertexConnections.FirstOrDefault(fourthVertexConnection => fourthVertexConnection.Distance == otherVertexConnections.Min(secondVertexConnection => secondVertexConnection.Distance));
                if (thirdVertexConnection == null)
                {
                    return;
                }
                switch (thirdVertexConnection.Type)
                {
                    case VertexConnection.ConnectionType.StartStart:
                        curve.CurveParam.ChangeParameterOrder();
                        break;
                    case VertexConnection.ConnectionType.StartEnd:
                        line.LineParam.ChangeParameterOrder();
                        curve.CurveParam.ChangeParameterOrder();
                        break;
                    case VertexConnection.ConnectionType.EndStart:
                        if (!curve.CurveParam.StartPoint.IsConnected(line.LineParam.EndPoint, CommonConstants.ArrangeTolerance, ref distance))
                        {
                            CurveParameter otherCurveParam = curve.CurveParam;
                            if (ArcHelper.IsPointInCurve(otherCurveParam.CenterPoint, otherCurveParam.Radius, otherCurveParam.StartAngle, otherCurveParam.EndAngle, line.LineParam.EndPoint, CommonConstants.ArrangeTolerance, otherCurveParam.Direction))
                            {
                                line.LineParam.ChangeParameterOrder();
                            }
                        }
                        break;
                    case VertexConnection.ConnectionType.EndEnd:
                        line.LineParam.ChangeParameterOrder();
                        break;
                    default:
                        break;
                }
            }
        }

        private static void AlignCurveToCurve(CurveTool firstCurve, CurveTool secondCurve)
        {
            if (firstCurve.CurveParam.StartPoint.IsConnected(secondCurve.CurveParam.EndPoint))
            {
                firstCurve.CurveParam.ChangeParameterOrder();
                secondCurve.CurveParam.ChangeParameterOrder();
            }
            else if (firstCurve.CurveParam.StartPoint.IsConnected(secondCurve.CurveParam.StartPoint))
            {
                firstCurve.CurveParam.ChangeParameterOrder();
            }
            else if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.EndPoint))
            {
                secondCurve.CurveParam.ChangeParameterOrder();
            }
            else
            {
                if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.StartPoint))
                {
                    return;
                }
                List<VertexConnection> vertexConnections = [];
                double naN = double.NaN;
                if (firstCurve.CurveParam.StartPoint.IsConnected(secondCurve.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartEnd,
                        Distance = naN
                    });
                }
                if (firstCurve.CurveParam.StartPoint.IsConnected(secondCurve.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.StartStart,
                        Distance = naN
                    });
                }
                if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.EndPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndEnd,
                        Distance = naN
                    });
                }
                if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.StartPoint, CommonConstants.ArrangeTolerance, ref naN))
                {
                    vertexConnections.Add(new VertexConnection
                    {
                        Type = VertexConnection.ConnectionType.EndStart,
                        Distance = naN
                    });
                }
                if (vertexConnections.Count == 0)
                {
                    return;
                }
                VertexConnection? vertexConnection = vertexConnections.FirstOrDefault(otherVertexConnection => otherVertexConnection.Distance == vertexConnections.Min(secondVertexConnection => secondVertexConnection.Distance));
                if (vertexConnection != null)
                {
                    switch (vertexConnection.Type)
                    {
                        case VertexConnection.ConnectionType.StartStart:
                            firstCurve.CurveParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.StartEnd:
                            firstCurve.CurveParam.ChangeParameterOrder();
                            secondCurve.CurveParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.EndEnd:
                            secondCurve.CurveParam.ChangeParameterOrder();
                            break;
                        case VertexConnection.ConnectionType.EndStart:
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        public static List<IDrawObject> MeetLines(LineTool firstLine, LineTool secondLine, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(firstLine);
            ArgumentNullException.ThrowIfNull(secondLine);
            if (firstLine.LineParam.EndPoint.IsConnected(secondLine.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                firstLine.LineParam.EndPoint = secondLine.LineParam.StartPoint;
                list.Add(firstLine);
                list.Add(secondLine);
                return list;
            }
            UnitPoint unitPoint = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, ref unitPoint, requireOnFirst: true, requireOnSecond: true))
            {
                bool flag = LineHelper.IsPointInLine(firstLine.LineParam.StartPoint, firstLine.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool isPointInLine = LineHelper.IsPointInLine(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                if (flag && isPointInLine)
                {
                    firstLine.LineParam.EndPoint = unitPoint;
                    secondLine.LineParam.StartPoint = unitPoint;
                    list.Add(firstLine);
                    list.Add(secondLine);
                }
                else if (flag)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    list.Add(firstLine);
                    list.Add(item);
                    list.Add(secondLine);
                }
                else if (isPointInLine)
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    list.Add(firstLine);
                    list.Add(shape);
                    list.Add(secondLine);
                }
                else
                {
                    firstLine.LineParam.EndPoint = unitPoint;
                    secondLine.LineParam.StartPoint = unitPoint;
                    list.Add(firstLine);
                    list.Add(secondLine);
                }
            }
            else
            {
                UnitPoint p = FindOffsetCenterPoint(firstLine, secondLine, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter curveParameter = new(firstLine.LineParam.EndPoint, p, secondLine.LineParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter);
                    list.Add(firstLine);
                    list.Add(drawObject);
                    list.Add(secondLine);
                }
                else
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint));
                    list.Add(firstLine);
                    list.Add(otherShape);
                    list.Add(secondLine);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetLineCurve(LineTool line, CurveTool curve, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(line);
            ArgumentNullException.ThrowIfNull(curve);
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
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, fromStart: true);
                UnitPoint p = FindOffsetCenterPoint(line, lineSegmentFragmentFromCurve, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter curveParameter = new(line.LineParam.EndPoint, p, curve.CurveParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter);
                    list.Add(line);
                    list.Add(item);
                    list.Add(curve);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, lineSegmentFragmentFromCurve.LineParam.StartPoint));
                    list.Add(line);
                    list.Add(shape);
                    list.Add(curve);
                }
            }
            else
            {
                UnitPoint unitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                if (num == 2)
                {
                    unitPoint = SelectLineAndArcIntersectionPointExtended(line, curve, unitPoint, secondUnitPoint, preferLineEnd: true);
                }
                bool flag = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve;
                if ((isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, unitPoint, CommonConstants.PointTolerance)) && flag)
                {
                    line.LineParam.EndPoint = unitPoint;
                    curve.CurveParam.StartPoint = unitPoint;
                    list.Add(line);
                    list.Add(curve);
                }
                else if (isPointOnCurve)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    list.Add(line);
                    list.Add(drawObject);
                    list.Add(curve);
                }
                else if (flag)
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, curve.CurveParam.StartPoint));
                    list.Add(line);
                    list.Add(otherShape);
                    list.Add(curve);
                }
                else
                {
                    LineTool otherLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, fromStart: true);
                    UnitPoint p2 = FindOffsetCenterPoint(line, otherLineSegmentFragmentFromCurve, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                    _ = new CurveParameter(line.LineParam.EndPoint, p2, curve.CurveParam.StartPoint);
                    IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(line.LineParam.EndPoint, otherLineSegmentFragmentFromCurve.LineParam.StartPoint));
                    list.Add(line);
                    list.Add(thirdShape);
                    list.Add(curve);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveLine(CurveTool curve, LineTool line, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(curve);
            ArgumentNullException.ThrowIfNull(line);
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
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, fromStart: false);
                UnitPoint p = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, line, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter curveParameter = new(curve.CurveParam.EndPoint, p, line.LineParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter);
                    list.Add(curve);
                    list.Add(item);
                    list.Add(line);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, line.LineParam.StartPoint));
                    list.Add(curve);
                    list.Add(shape);
                    list.Add(line);
                }
            }
            else
            {
                UnitPoint unitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                if (num == 2)
                {
                    unitPoint = SelectLineAndArcIntersectionPointExtended(line, curve, unitPoint, secondUnitPoint, preferLineEnd: false);
                }
                bool flag = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, unitPoint, CommonConstants.PointTolerance);
                bool isPointOnCurve;
                if ((isPointOnCurve = ArcHelper.IsPointOnCurve(curve.CurveParam, unitPoint, CommonConstants.PointTolerance)) && flag)
                {
                    line.LineParam.StartPoint = unitPoint;
                    curve.CurveParam.EndPoint = unitPoint;
                    list.Add(curve);
                    list.Add(line);
                }
                else if (isPointOnCurve)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, line.LineParam.StartPoint));
                    list.Add(curve);
                    list.Add(drawObject);
                    list.Add(line);
                }
                else if (flag)
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curve.CurveParam.EndPoint, line.LineParam.StartPoint));
                    list.Add(curve);
                    list.Add(otherShape);
                    list.Add(line);
                }
                else
                {
                    LineTool otherLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(curve, fromStart: false);
                    UnitPoint p2 = FindOffsetCenterPoint(otherLineSegmentFragmentFromCurve, line, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                    _ = new CurveParameter(curve.CurveParam.EndPoint, p2, line.LineParam.StartPoint);
                    IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(otherLineSegmentFragmentFromCurve.LineParam.EndPoint, line.LineParam.StartPoint));
                    list.Add(curve);
                    list.Add(thirdShape);
                    list.Add(line);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveCurve(CurveTool firstCurve, CurveTool secondCurve, double offsetBy, bool useInternalJoin, UnitPoint endPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> list = [];
            ArgumentNullException.ThrowIfNull(firstCurve);
            ArgumentNullException.ThrowIfNull(secondCurve);
            if (firstCurve.CurveParam.EndPoint.IsConnected(secondCurve.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                firstCurve.CurveParam.EndPoint = secondCurve.CurveParam.StartPoint;
                list.Add(firstCurve);
                list.Add(secondCurve);
                return list;
            }
            double otherHitX = 0.0;
            double otherHitY = 0.0;
            double secondX = 0.0;
            double secondY = 0.0;
            if (CircleHelper.CircleCirlceIntersection(firstCurve.CurveParam.CenterPoint.X, firstCurve.CurveParam.CenterPoint.Y, firstCurve.CurveParam.Radius, secondCurve.CurveParam.CenterPoint.X, secondCurve.CurveParam.CenterPoint.Y, secondCurve.CurveParam.Radius, ref otherHitX, ref otherHitY, ref secondX, ref secondY) == 0)
            {
                LineTool lineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(firstCurve, fromStart: false);
                LineTool otherLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(secondCurve, fromStart: true);
                UnitPoint p = FindOffsetCenterPoint(lineSegmentFragmentFromCurve, otherLineSegmentFragmentFromCurve, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                CurveParameter curveParameter = new(firstCurve.CurveParam.EndPoint, p, secondCurve.CurveParam.StartPoint);
                if (!curveParameter.CenterPoint.IsNaN)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter);
                    list.Add(firstCurve);
                    list.Add(item);
                    list.Add(secondCurve);
                }
                else
                {
                    IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineSegmentFragmentFromCurve.LineParam.EndPoint, otherLineSegmentFragmentFromCurve.LineParam.StartPoint));
                    list.Add(firstCurve);
                    list.Add(shape);
                    list.Add(secondCurve);
                }
            }
            else
            {
                UnitPoint unitPoint = new(otherHitX, otherHitY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                unitPoint = SelectArcAndArcIntersectionPoint(firstCurve, secondCurve, unitPoint, secondUnitPoint);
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
                    LineTool secondLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(firstCurve, fromStart: false);
                    LineTool thirdLineSegmentFragmentFromCurve = GetLineSegmentFragmentFromCurve(secondCurve, fromStart: true);
                    UnitPoint p2 = FindOffsetCenterPoint(secondLineSegmentFragmentFromCurve, thirdLineSegmentFragmentFromCurve, offsetBy, useInternalJoin, endPoint, eArc3PDirection0);
                    _ = new CurveParameter(firstCurve.CurveParam.EndPoint, p2, secondCurve.CurveParam.StartPoint);
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(secondLineSegmentFragmentFromCurve.LineParam.EndPoint, thirdLineSegmentFragmentFromCurve.LineParam.StartPoint));
                    list.Add(firstCurve);
                    list.Add(drawObject);
                    list.Add(secondCurve);
                }
                else
                {
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstCurve.CurveParam.EndPoint, secondCurve.CurveParam.StartPoint));
                    list.Add(firstCurve);
                    list.Add(otherShape);
                    list.Add(secondCurve);
                }
            }
            return list;
        }

        public static UnitPoint SelectArcAndArcIntersectionPoint(CurveTool firstCurve, CurveTool secondCurve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            ArgumentNullException.ThrowIfNull(firstCurve);
            bool flag = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            ArgumentNullException.ThrowIfNull(secondCurve);
            bool isPointOnCurve = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance);
            bool isFirstOnBoth = flag && isPointOnCurve;
            bool isSecondOnFirst = ArcHelper.IsPointOnCurve(firstCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool isSecondOnSecond = ArcHelper.IsPointOnCurve(secondCurve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance);
            bool isSecondOnBoth = isSecondOnFirst && isSecondOnSecond;
            return isFirstOnBoth && isSecondOnBoth
                ? (PointHelper.Distance(firstCurve.CurveParam.EndPoint, firstUnitPoint) < PointHelper.Distance(firstCurve.CurveParam.EndPoint, secondUnitPoint)) ? firstUnitPoint : secondUnitPoint
                : isFirstOnBoth ? firstUnitPoint : isSecondOnBoth ? secondUnitPoint : !flag && !isPointOnCurve ? !isSecondOnFirst && !isSecondOnSecond ? firstUnitPoint : secondUnitPoint : firstUnitPoint;
        }

        public static UnitPoint FindOffsetCenterPoint(LineTool firstLine, LineTool secondLine, double length, bool useInternalJoin, UnitPoint unitPoint, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            bool flag = false;
            double num;
            double lineAngle;
            if (eArc3PDirection0 == CommonEnums.EArc3PDirection.kCW && !useInternalJoin)
            {
                ArgumentNullException.ThrowIfNull(firstLine);
                num = LineHelper.LineAngle(firstLine.LineParam.EndPoint, firstLine.LineParam.StartPoint);
                ArgumentNullException.ThrowIfNull(secondLine);
                lineAngle = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
                flag = true;
            }
            else
            {
                ArgumentNullException.ThrowIfNull(secondLine);
                num = LineHelper.LineAngle(secondLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
                ArgumentNullException.ThrowIfNull(firstLine);
                lineAngle = LineHelper.LineAngle(firstLine.LineParam.EndPoint, firstLine.LineParam.StartPoint);
            }
            if (lineAngle < num)
            {
                lineAngle += 360.0;
            }
            double bisectorAngle = ((lineAngle - num) / 2.0) + num;
            if (num == lineAngle)
            {
                bisectorAngle = num + 90.0;
            }
            if (flag)
            {
                bisectorAngle += 180.0;
            }
            if (bisectorAngle > 360.0)
            {
                bisectorAngle -= 360.0;
            }
            return HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(bisectorAngle), length, roundToWhole: false);
        }

        public static LineTool GetLineSegmentFragmentFromCurve(CurveTool curve, bool fromStart)
        {
            ArgumentNullException.ThrowIfNull(curve);
            UnitPoint[] polylinePoints = curve.GetPolylinePoints(isAllPoints: true);
            List<UnitPoint> list = fromStart ? [.. polylinePoints.Take(2)] : [.. polylinePoints.Skip(polylinePoints.Length - 2)];
            return (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(list[0], list[1]));
        }

        public static UnitPoint SelectLineAndArcIntersectionPointExtended(LineTool line, CurveTool curve, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, bool preferLineEnd)
        {
            ArgumentNullException.ThrowIfNull(line);
            bool flag = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, firstUnitPoint, 0.0);
            bool isFirstOnArcCopy;
            ArgumentNullException.ThrowIfNull(curve);
            bool isFirstOnArc = (isFirstOnArcCopy = ArcHelper.IsPointOnCurve(curve.CurveParam, firstUnitPoint, CommonConstants.PointTolerance)) && flag;
            bool isPointInLine = LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, secondUnitPoint, 0.0);
            bool isSecondOnArcCopy;
            bool isSecondOnArc = (isSecondOnArcCopy = ArcHelper.IsPointOnCurve(curve.CurveParam, secondUnitPoint, CommonConstants.PointTolerance)) && isPointInLine;
            if (isFirstOnArc && isSecondOnArc)
            {
                UnitPoint result = (!preferLineEnd) ? ((PointHelper.Distance(line.LineParam.StartPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.StartPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint) : ((PointHelper.Distance(line.LineParam.EndPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.EndPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint);
                return result;
            }
            if (isFirstOnArc)
            {
                return firstUnitPoint;
            }
            if (isSecondOnArc)
            {
                return secondUnitPoint;
            }
            if (isFirstOnArcCopy && isSecondOnArcCopy)
            {
                UnitPoint startSideResult = (!preferLineEnd) ? ((PointHelper.Distance(line.LineParam.StartPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.StartPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint) : ((PointHelper.Distance(line.LineParam.EndPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.EndPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint);
                return startSideResult;
            }
            if (isFirstOnArcCopy)
            {
                return firstUnitPoint;
            }
            if (isSecondOnArcCopy)
            {
                return secondUnitPoint;
            }
            if (flag && isPointInLine)
            {
                UnitPoint endSideResult = (!preferLineEnd) ? ((PointHelper.Distance(line.LineParam.StartPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.StartPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint) : ((PointHelper.Distance(line.LineParam.EndPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.EndPoint, secondUnitPoint)) ? secondUnitPoint : firstUnitPoint);
                return endSideResult;
            }
            return flag
                ? firstUnitPoint
                : isPointInLine
                ? secondUnitPoint
                : preferLineEnd
                ? (PointHelper.Distance(line.LineParam.StartPoint, firstUnitPoint) > PointHelper.Distance(line.LineParam.EndPoint, firstUnitPoint)) ? firstUnitPoint : secondUnitPoint
                : (PointHelper.Distance(line.LineParam.StartPoint, firstUnitPoint) < PointHelper.Distance(line.LineParam.EndPoint, firstUnitPoint)) ? firstUnitPoint : secondUnitPoint;
        }

        internal static void ResolveLoops(List<IDrawObject> drawObjects)
        {
            UnitPoint intersection = UnitPoint.Empty;
            UnitPoint unitPoint = UnitPoint.Empty;
            ArgumentNullException.ThrowIfNull(drawObjects);
            bool flag = false;
            for (int i = 0; i < drawObjects.Count - 1; i++)
            {
                IDrawObject first = drawObjects[i];
                for (int j = i + 1; j < drawObjects.Count; j++)
                {
                    flag = false;
                    IDrawObject second = drawObjects[j];
                    HitUtil.ResolveIntersectionStatus resolveIntersectionStatus =
                        HitUtil.GetContourIntersection(first, second, ref intersection, ref unitPoint);
                    switch (resolveIntersectionStatus)
                    {
                        case HitUtil.ResolveIntersectionStatus.ShapeClosed:
                            return;
                        case HitUtil.ResolveIntersectionStatus.NonIntersecting:
                        default:
                            continue;
                        case HitUtil.ResolveIntersectionStatus.Shape1InsideShape2:
                            drawObjects.RemoveAt(i);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.Parallel:
                        case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
                            drawObjects.RemoveAt(j);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.IsIntersecting:
                        case HitUtil.ResolveIntersectionStatus.Overlaps:
                            if (IsRunBetweenShorterThanRest(drawObjects, i, j))
                            {
                                ShapeHelper.SetContourEndpoint(first, intersection, atStart: false);
                                ShapeHelper.SetContourEndpoint(second, intersection, atStart: true);
                                for (int k = i + 1; k < j; k++)
                                {
                                    drawObjects.RemoveAt(i + 1);
                                }
                            }
                            else
                            {
                                ShapeHelper.SetContourEndpoint(first, intersection, atStart: true);
                                ShapeHelper.SetContourEndpoint(second, intersection, atStart: false);
                                KeepShapesBetween(drawObjects, i, j);
                            }
                            flag = true;
                            break;
                    }
                    break;
                }
                if (flag)
                {
                    i = -1;
                }
            }
        }

        private static void KeepShapesBetween(List<IDrawObject> drawObjects, int firstIndex, int lastIndex)
        {
            int count = drawObjects.Count;
            for (int i = lastIndex + 1; i < count; i++)
            {
                drawObjects.RemoveAt(lastIndex + 1);
            }
            for (int j = 0; j < firstIndex; j++)
            {
                drawObjects.RemoveAt(0);
            }
        }

        /// <summary>Whether the objects strictly between the two indexes are shorter than the others.</summary>
        internal static bool IsRunBetweenShorterThanRest(List<IDrawObject> drawObjects, int first, int last)
        {
            if (first + 1 == last)
            {
                return true;
            }
            double between = 0.0;
            double rest = 0.0;
            for (int i = 0; i < drawObjects.Count; i++)
            {
                if (i > first && i < last)
                {
                    between += Length(drawObjects[i]);
                }
                else if (i < first || i > last)
                {
                    rest += Length(drawObjects[i]);
                }
            }
            return between < rest;

            static double Length(IDrawObject drawObject)
            {
                return drawObject is CurveTool curve && curve.ObjectType == CommonEnums.EShape.Curve
                    ? Math.Abs(Math.PI * 2.0 * curve.CurveParam.Radius * curve.CurveParam.SweepAngle / 360.0)
                    : drawObject.ObjectType == CommonEnums.EShape.Line
                        ? PointHelper.Distance(((LineTool)drawObject).LineParam.StartPoint, ((LineTool)drawObject).LineParam.EndPoint)
                        : 0.0;
            }
        }

        public static void OffsetCloseShape(ref CloseShapeTool? closeShape, OffsetShape offsetShape)
        {
            ArgumentNullException.ThrowIfNull(offsetShape);
            double offsetBy = offsetShape.OffsetBy;
            bool offsetInside = offsetShape.OffsetInside;
            ArgumentNullException.ThrowIfNull(closeShape);
            _ = closeShape.BoundingBox;
            if (closeShape.CloseShapeParam.DrawingObjects.Count == 1 && closeShape.CloseShapeParam.DrawingObjects[0].IsCloseShape && closeShape.CloseShapeParam.DrawingObjects[0].ObjectType != CommonEnums.EShape.Rectangle)
            {
                IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects[0].Offset(offsetBy, offsetInside, closeShape);
                if (drawObject == null)
                {
                    closeShape = null;
                }
                else
                {
                    closeShape.CloseShapeParam.DrawingObjects[0] = drawObject;
                }
                return;
            }
            List<IDrawObject>? list = Offset(offsetShape, closeShape);
            if (list == null)
            {
                closeShape = null;
                return;
            }
            _ = RectangleHelper.GetBoundingRectangle(list);
            closeShape.CloseShapeParam.DrawingObjects = list;
        }

        public static List<IDrawObject>? Offset(OffsetShape offsetShape, List<IDrawObject> drawObjects)
        {
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(drawObjects);
            return closedShapes.Count == 0 ? null : Offset(offsetShape, closedShapes.First());
        }

        public static List<IDrawObject>? Offset(OffsetShape offsetShape, CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            List<IDrawObject> secondDrawObjects = [];
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                IDrawObject drawObject = drawingObjects[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] otherPolylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            if (otherPolylinePoints[0] == otherPolylinePoints[^1])
                            {
                                List<UnitPoint> unitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(otherPolylinePoints[0]);
                                otherPolylinePoints = [.. unitPoints];
                            }
                            else
                            {
                                otherPolylinePoints = [.. otherPolylinePoints.Distinct()];
                            }
                            secondDrawObjects.AddRange(PolyLineTool.GetLines(otherPolylinePoints));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject;
                            if (arcTool.ArcParam.SweepAngle < 0.001)
                            {
                                break;
                            }
                            drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, new CurveParameter(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartPoint, arcTool.ArcParam.EndPoint, arcTool.ArcParam.Direction));
                            secondDrawObjects.Add(drawObject);
                            break;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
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
                        secondDrawObjects.Add(drawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list.Add(polylinePoints[0]);
                                polylinePoints = [.. list];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            secondDrawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            ArrangeShapesInStartEndFormat(ref secondDrawObjects);
            CommonEnums.EArc3PDirection eArc3PDirection = ShapeHelper.GetDirection(secondDrawObjects);
            ArgumentNullException.ThrowIfNull(offsetShape);
            if (offsetShape.OffsetInside)
            {
                if (eArc3PDirection == CommonEnums.EArc3PDirection.kCW)
                {
                    eArc3PDirection = CommonEnums.EArc3PDirection.kCCW;
                    ReverseShapes(ref secondDrawObjects);
                }
            }
            else if (eArc3PDirection == CommonEnums.EArc3PDirection.kCCW)
            {
                eArc3PDirection = CommonEnums.EArc3PDirection.kCW;
                ReverseShapes(ref secondDrawObjects);
            }
            List<IDrawObject> drawObjects = [];
            for (int j = 0; j < secondDrawObjects.Count; j++)
            {
                drawObjects.Add(secondDrawObjects[j].Clone());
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
                            LineTool lineTool = (LineTool)(secondDrawObjects[k] = ArcHelper.GetTangentLineAtBisectorAngle((CurveTool)drawObjects[k]));
                            drawObjects[k] = lineTool.Clone();
                            k--;
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        secondDrawObjects[k].ShapeParam = OffsetHelper.OffsetLine((LineParameter)secondDrawObjects[k].ShapeParam, offsetShape.OffsetBy, offsetShape.OffsetInside, closeShape);
                        break;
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
            }
            if (secondDrawObjects.Count < 2)
            {
                return null;
            }
            if (secondDrawObjects.Count == 2)
            {
                IDrawObject otherDrawObject = secondDrawObjects[0];
                IDrawObject thirdDrawObject = secondDrawObjects[1];
                if (otherDrawObject.ObjectType == CommonEnums.EShape.Line && thirdDrawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    return null;
                }
            }
            IDrawObject? fourthDrawObject = null;
            List<IDrawObject> otherDrawObjects = [];
            List<IDrawObject>? thirdDrawObjects = null;
            int num = 0;
            while (true)
            {
                if (num < secondDrawObjects.Count)
                {
                    int nextIndex = (num + 1) % secondDrawObjects.Count;
                    IDrawObject secondDrawObject = secondDrawObjects[num];
                    IDrawObject fifthDrawObject = secondDrawObjects[nextIndex];
                    if (secondDrawObject.ObjectType == CommonEnums.EShape.Line && fifthDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        LineTool secondShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, secondDrawObject.ShapeParam);
                        LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, fifthDrawObject.ShapeParam);
                        LineParameter lineParameter = (LineParameter)drawObjects[num].ShapeParam;
                        thirdDrawObjects = MeetLines(secondShape, shape, offsetShape.OffsetBy, offsetShape.OffsetInside, lineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (secondDrawObject.ObjectType == CommonEnums.EShape.Line && fifthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        LineTool line = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, secondDrawObject.ShapeParam);
                        CurveTool fifthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, fifthDrawObject.ShapeParam);
                        LineParameter otherLineParameter = (LineParameter)drawObjects[num].ShapeParam;
                        thirdDrawObjects = MeetLineCurve(line, fifthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherLineParameter.EndPoint, eArc3PDirection);
                    }
                    else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve && fifthDrawObject.ObjectType == CommonEnums.EShape.Line)
                    {
                        CurveTool curve = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, secondDrawObject.ShapeParam);
                        LineTool otherShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, fifthDrawObject.ShapeParam);
                        CurveParameter curveParameter = (CurveParameter)drawObjects[num].ShapeParam;
                        thirdDrawObjects = MeetCurveLine(fourthDrawObject as CurveTool ?? curve, otherShape, offsetShape.OffsetBy, offsetShape.OffsetInside, curveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve && fifthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveTool thirdShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, secondDrawObject.ShapeParam);
                        CurveTool fourthShape = (CurveTool)ShapeFactory.CreateShape(CommonEnums.EShape.Curve, fifthDrawObject.ShapeParam);
                        CurveParameter otherCurveParameter = (CurveParameter)drawObjects[num].ShapeParam;
                        thirdDrawObjects = MeetCurveCurve(thirdShape, fourthShape, offsetShape.OffsetBy, offsetShape.OffsetInside, otherCurveParameter.EndPoint, eArc3PDirection);
                    }
                    else if (secondDrawObject.ObjectType == CommonEnums.EShape.Circle && fifthDrawObject.ObjectType == CommonEnums.EShape.Circle)
                    {
                        thirdDrawObjects ??= [];
                        thirdDrawObjects.Add(secondDrawObject);
                        thirdDrawObjects.Add(fifthDrawObject);
                    }
                    if (thirdDrawObjects == null || thirdDrawObjects.Count <= 0)
                    {
                        break;
                    }
                    if (num > 0 && fourthDrawObject != null)
                    {
                        UnitPoint[] array = thirdDrawObjects[0].ShapeParam.Points;
                        if (secondDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)secondDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            array =
                            [
                                fourthDrawObject.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = fourthDrawObject.ShapeParam.Points[0];
                        }
                        thirdDrawObjects[0].ShapeParam.Points = array;
                    }
                    if (thirdDrawObjects.Count == 2)
                    {
                        otherDrawObjects.Add(thirdDrawObjects[0]);
                    }
                    else if (thirdDrawObjects.Count > 2)
                    {
                        for (int l = 0; l < thirdDrawObjects.Count - 1; l++)
                        {
                            otherDrawObjects.Add(thirdDrawObjects[l]);
                        }
                    }
                    fourthDrawObject = thirdDrawObjects.Last();
                    if (nextIndex == 0)
                    {
                        IDrawObject sixthDrawObject = otherDrawObjects.First();
                        UnitPoint[] points = sixthDrawObject.ShapeParam.Points;
                        if (sixthDrawObject.ObjectType == CommonEnums.EShape.Curve && ((CurveParameter)sixthDrawObject.ShapeParam).Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            points =
                            [
                                fourthDrawObject.ShapeParam.Points[2],
                                points[1],
                                points[0]
                            ];
                        }
                        else
                        {
                            ref UnitPoint otherReference = ref points[0];
                            otherReference = fourthDrawObject.ShapeParam.Points[0];
                        }
                        sixthDrawObject.ShapeParam.Points = points;
                    }
                    num++;
                    continue;
                }
                if (offsetShape.CanResolveLoop)
                {
                    ResolveLoops(otherDrawObjects);
                }
                for (int m = 0; m < otherDrawObjects.Count; m++)
                {
                    IDrawObject seventhDrawObject = otherDrawObjects[m];
                    if (seventhDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter thirdCurveParameter = (CurveParameter)seventhDrawObject.ShapeParam;
                        if (thirdCurveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            thirdCurveParameter.ChangeParameterOrder();
                        }
                        otherDrawObjects[m] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(thirdCurveParameter.CenterPoint, thirdCurveParameter.Radius, thirdCurveParameter.StartAngle, thirdCurveParameter.EndAngle));
                    }
                }
                return otherDrawObjects;
            }
            return null;
        }

        public static List<IDrawObject> ArrangeShapesInContinuousOrder(IReadOnlyList<IDrawObject> drawObjects, CommonEnums.EArc3PDirection eArc3PDirection0)
        {
            List<IDrawObject> otherDrawObjects = [];
            ArgumentNullException.ThrowIfNull(drawObjects);
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject;
                            drawObject = ArcHelper.ConvertArcToCurve(arcTool);
                            otherDrawObjects.Add(drawObject);
                            break;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Ellipse or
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
                        otherDrawObjects.Add(drawObject);
                        break;
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.PolyLine:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            if (polylinePoints[0] == polylinePoints[^1])
                            {
                                List<UnitPoint> list = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list.Add(polylinePoints[0]);
                                polylinePoints = [.. list];
                            }
                            else
                            {
                                polylinePoints = [.. polylinePoints.Distinct()];
                            }
                            otherDrawObjects.AddRange(PolyLineTool.GetLines(polylinePoints));
                            break;
                        }
                }
            }
            ArrangeShapesInStartEndFormat(ref otherDrawObjects);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(otherDrawObjects);
            if (eArc3PDirection0 != direction)
            {
                ReverseShapes(ref otherDrawObjects);
            }
            return otherDrawObjects;
        }

        public static void ReverseShapes(ref List<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            drawObjects.Reverse();
            for (int i = 0; i < drawObjects.Count; i++)
            {
                drawObjects[i].ShapeParam.ChangeParameterOrder();
            }
        }

    }
}
