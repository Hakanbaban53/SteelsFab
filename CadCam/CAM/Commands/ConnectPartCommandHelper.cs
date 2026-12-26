using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ConnectPartCommandHelper
    {

        private double connectOffset = Configuration.GetConfiguration().ConnectPartOffset;

        [LocalizedDisplayName("CONNECT_WIDTH")]
        [LocalizedDescription("CONNECTION_LINE_WIDTH")]
        public double ConnectWidth
        {
            get => connectOffset; set => connectOffset = (value <= 0.0) ? Configuration.GetConfiguration().ConnectPartOffset : value;
        }

        internal static async Task<double> GetLineOffset(CommonCanvas canvas)
        {
            ConnectPartCommandHelper settings = new();
            if (!await canvas.EditProperties(CommonEnums.PropertyGridUserControlType.ConnectPartManually, settings).ConfigureAwait(true))
            {
                return -1.0;
            }

            double connectWidth = settings.ConnectWidth;
            canvas.ConfigurationSettings.ConnectPartOffset = connectWidth;
            Configuration.Save(canvas.ConfigurationSettings);
            Configuration.ReadAndUpdateLastJobConfig();
            return connectWidth;
        }

        public static void ConnectPartManuallyOnPartConnected(CamCanvas camCanvas, PartConnectionEventArgs partConnectionEventArgs)
        {
            if (partConnectionEventArgs == null || partConnectionEventArgs.ConnectedShape == null || partConnectionEventArgs.PartData == null || partConnectionEventArgs.PartData.Count == 0)
            {
                return;
            }
            if (partConnectionEventArgs.IsNewPart)
            {
                CAMShapeTool camShape = (CAMShapeTool)partConnectionEventArgs.ConnectedShape.Clone();
                ConnectedPartInfo connectedPart = PartPanelHelper.CreateConnectedPart(camShape, partConnectionEventArgs.RealShapesToConnect, partConnectionEventArgs.ConnectingLines, camCanvas);
                connectedPart.NestedParts = 1;
                CommonCanvas.Dispatcher.EnsureUIThread(() =>
                {
                    camCanvas.PartsCollection.Add(connectedPart);
                });
            }
            else
            {
                ArgumentNullException.ThrowIfNull(camCanvas);
                int num = camCanvas.PartsCollection.Count - 1;
                while (num >= 0)
                {
                    if (camCanvas.PartsCollection[num] is not ConnectedPartInfo connectedPartInfo)
                    {
                        num--;
                        continue;
                    }
                    ConnectedPartInfo otherConnectedPartInfo = connectedPartInfo;
                    otherConnectedPartInfo.UpdateTotalPartsQuantity();
                    break;
                }
            }
            ArgumentNullException.ThrowIfNull(camCanvas);
            double connectPartOffset = camCanvas.ConfigurationSettings.ConnectPartOffset;
            ConnectPartsManuallyCommand connectPartsManuallyCommand = new()
            {
                LineOffset = connectPartOffset,
                CurrentCanvas = camCanvas,
                CurrentOperationStatus = CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManuallySelectShape1
            };
            ConnectPartsManuallyCommand otherConnectPartsManuallyCommand = connectPartsManuallyCommand;
            camCanvas.SetCommand(otherConnectPartsManuallyCommand);
            otherConnectPartsManuallyCommand.Execute();
        }

        public static LineParameter GetLineToConnect(IDrawObject firstDrawObject, IDrawObject secondDrawObject, LineParameter lineParameter, UnitPoint pointOnShape, UnitPoint otherPointOnShape)
        {
            UnitPoint intersectionPoint = UnitPoint.Empty;
            UnitPoint otherIntersectionPoint = UnitPoint.Empty;
            if (!GetIntersectingPoint(firstDrawObject, lineParameter, pointOnShape, ref intersectionPoint) || !GetIntersectingPoint(secondDrawObject, lineParameter, otherPointOnShape, ref otherIntersectionPoint))
            {
                intersectionPoint = pointOnShape;
                otherIntersectionPoint = otherPointOnShape;
            }
            return new LineParameter(intersectionPoint, otherIntersectionPoint);
        }

        public static bool GetIntersectingPoint(IDrawObject drawObject, LineParameter lineParam, UnitPoint clickedPoint, ref UnitPoint intersectionPoint)
        {
            IReadOnlyList<UnitPoint> intersections = FindBoundaryIntersections(drawObject, lineParam);
            if (intersections.Count == 0)
            {
                return false;
            }

            intersectionPoint = intersections.Count == 1
                ? intersections[0]
                : intersections.MinBy(point => PointHelper.Distance(clickedPoint, point));
            return true;
        }

        internal static IReadOnlyList<UnitPoint> FindBoundaryIntersections(IDrawObject drawObject, LineParameter lineParam)
        {
            List<UnitPoint> intersections = [];
            ArgumentNullException.ThrowIfNull(lineParam);
            LightLineParameter lightLineParameter = new(lineParam);
            ArgumentNullException.ThrowIfNull(drawObject);
            switch (drawObject)
            {
                case { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter lineParameter }:
                    {
                        UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParam.StartPoint, lineParam.EndPoint, requireOnFirst: false, requireOnSecond: true);
                        if (!(apparentIntersectPoint == UnitPoint.Empty))
                        {
                            intersections.Add(apparentIntersectPoint);
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circleParameter }:
                    {
                        double firstX = 0.0;
                        double firstY = 0.0;
                        double secondX = 0.0;
                        double secondY = 0.0;
                        int hitCount = CircleHelper.CircleLineIntersects(circleParameter.CenterPoint.XWhole, circleParameter.CenterPoint.YWhole, circleParameter.Radius, lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, ref firstX, ref firstY, ref secondX, ref secondY);
                        if (hitCount > 0)
                        {
                            intersections.Add(new UnitPoint(firstX, firstY));
                            intersections.Add(new UnitPoint(secondX, secondY));
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc }:
                    AddCurveIntersections(arc.GetLightCurveParameter());
                    break;
                case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve }:
                    AddCurveIntersections(new LightCurveParameter(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole,
                        curve.Radius, curve.StartPoint.XWhole, curve.StartPoint.YWhole, curve.EndPoint.XWhole,
                        curve.EndPoint.YWhole, curve.StartAngle, curve.EndAngle, curve.Direction));
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    {
                        EllipseTool ellipseTool = ellipse;
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipseTool, LineTool.GetLine(lineParam), onEllipseOnly: true, onShapeOnly: true);
                        if (intersectionPoint.Count > 0)
                        {
                            UnitPoint item = intersectionPoint.OrderBy(secondUnitPoint => PointHelper.Distance(lineParam.StartPoint, secondUnitPoint)).First();
                            intersections.Add(item);
                        }
                        break;
                    }
                case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.EShape.PolyLine:
                    {
                        List<UnitPoint> points = polyLine.PolyLineParam.PolylinePoints;
                        for (int i = 1; i < points.Count; i++)
                        {
                            UnitPoint intersection = UnitPoint.Empty;
                            _ = LineHelper.LinesIntersect(points[i - 1], points[i], lineParam.StartPoint,
                                lineParam.EndPoint, ref intersection, requireOnFirst: false, requireOnSecond: true);
                            if (!intersection.IsEmpty)
                            {
                                intersections.Add(intersection);
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
            return intersections;

            void AddCurveIntersections(LightCurveParameter boundary)
            {
                UnitPoint iP = UnitPoint.Empty;
                UnitPoint iP2 = UnitPoint.Empty;
                double num = LineHelper.LineAngleR(lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, 0.0);
                UnitPoint unitPoint = HitUtil.LineEndpointFloating(lineParam.StartPoint, num, 10000.0, roundToWhole: false);
                UnitPoint otherUnitPoint = HitUtil.LineEndpointFloating(lineParam.StartPoint, num + Math.PI, 10000.0, roundToWhole: false);
                LightLineParameter line = new(unitPoint.XWhole, unitPoint.YWhole, otherUnitPoint.XWhole, otherUnitPoint.YWhole);
                int intersectionCount = ShapeIntersectionHelper.CurveLineIntersectionExtended(boundary, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                if (intersectionCount > 0)
                {
                    intersections.Add(iP);
                    intersections.Add(iP2);
                }
            }
        }

        internal static List<IDrawObject> UpdateShape(CloseShapeTool closeShape, IDrawObject drawObject, LineTool firstLine, LineTool secondLine)
        {
            return SplitShapeAtConnection(closeShape, drawObject, firstLine, secondLine, 0.01);
        }

        private static List<IDrawObject> SplitShapeAtConnection(CloseShapeTool closeShape, IDrawObject drawObject, LineTool firstLine, LineTool secondLine, double tolerance)
        {
            List<IDrawObject> collection = [];
            switch (drawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    collection = SplitCurve(curve, firstLine, secondLine, tolerance);
                    break;
                case LineTool { ObjectType: CommonEnums.EShape.Line } line:
                    collection = SplitAroundConnection(line, firstLine, secondLine, tolerance);
                    break;
                case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                    collection = SplitCircle(circle, firstLine, secondLine, tolerance);
                    break;
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    collection = SplitArc(arc, firstLine, secondLine, tolerance);
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    collection = SplitEllipse(ellipse, firstLine, secondLine);
                    break;
                case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.EShape.PolyLine:
                    collection = SplitPolyLine(polyLine, firstLine, secondLine);
                    break;
                default:
                    break;
            }
            List<IDrawObject> list = [.. closeShape.CloseShapeParam.DrawingObjects];
            int index = list.IndexOf(drawObject);
            list.RemoveAt(index);
            list.AddRange(collection);
            return list;
        }

        private static List<IDrawObject> ReplaceConnectionBoundary(IReadOnlyList<IDrawObject> drawObjects, IDrawObject firstDrawObject, LineTool firstLine, LineTool secondLine, double tolerance)
        {
            List<IDrawObject> collection = firstDrawObject switch
            {
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => SplitCurve(curve, firstLine, secondLine, tolerance),
                LineTool { ObjectType: CommonEnums.EShape.Line } line => SplitAroundConnection(line, firstLine, secondLine, tolerance),
                CircleTool { ObjectType: CommonEnums.EShape.Circle } circle => SplitCircle(circle, firstLine, secondLine, tolerance),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => SplitArc(arc, firstLine, secondLine, tolerance),
                EllipseTool { ObjectType: CommonEnums.EShape.Ellipse } ellipse => SplitEllipse(ellipse, firstLine, secondLine),
                PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyline => SplitPolyLine(polyline, firstLine, secondLine),
                _ => []
            };
            List<IDrawObject> list = [.. drawObjects];
            int index = list.FindIndex(drawObject => drawObject.Id.Equals(firstDrawObject.Id, StringComparison.Ordinal));
            list.RemoveAt(index);
            list.AddRange(collection);
            return list;
        }

        internal static List<IDrawObject> UpdateCloseShape(List<IDrawObject> outerCloseShapeDrawObjects, IDrawObject firstDrawObject, IDrawObject? secondDrawObject, LineTool firstLine, LineTool secondLine, double tolerance, UnitPoint point, bool includeArcs, ref ConnectionData connectionData)
        {
            List<IDrawObject> list = [];
            if (secondDrawObject != null)
            {
                ArgumentNullException.ThrowIfNull(outerCloseShapeDrawObjects);
                int num = outerCloseShapeDrawObjects.FindIndex(drawObject => drawObject.Id.Equals(firstDrawObject.Id, StringComparison.Ordinal));
                int index = outerCloseShapeDrawObjects.FindIndex(drawObject => drawObject.Id.Equals(secondDrawObject.Id, StringComparison.Ordinal));
                List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(outerCloseShapeDrawObjects, num, index);
                List<IDrawObject>? otherObjectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(outerCloseShapeDrawObjects, index, num);
                if (objectsBetweenIndexes is null || otherObjectsBetweenIndexes is null)
                {
                    return list;
                }
                Tuple<List<IDrawObject>, List<IDrawObject>> tuple = UpdateEffectiveObjects(firstDrawObject, secondDrawObject, firstLine, secondLine, tolerance, objectsBetweenIndexes, otherObjectsBetweenIndexes, out UnitPoint firstUnitPoint, out UnitPoint secondUnitPoint);
                List<IDrawObject> drawObjects = [.. tuple.Item1];
                List<IDrawObject> otherDrawObjects = [.. tuple.Item2];
                if (drawObjects.Count != 0 && otherDrawObjects.Count != 0)
                {
                    bool flag = false;
                    bool innerSegmentFound = false;
                    foreach (IDrawObject item in drawObjects)
                    {
                        if (ShapeHelper.IsPointOnGeometry(item, point, CommonConstants.MeetTolerance))
                        {
                            flag = true;
                            break;
                        }
                    }
                    foreach (IDrawObject shape in otherDrawObjects)
                    {
                        if (ShapeHelper.IsPointOnGeometry(shape, point, CommonConstants.MeetTolerance))
                        {
                            innerSegmentFound = true;
                            break;
                        }
                    }
                    if (flag)
                    {
                        if (includeArcs)
                        {
                            connectionData.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                        }
                        else
                        {
                            connectionData.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                        }
                        list = otherDrawObjects;
                    }
                    else if (innerSegmentFound)
                    {
                        if (includeArcs)
                        {
                            connectionData.ShapeData1.RequireRemovedObjects().AddRange(otherObjectsBetweenIndexes.CloneWithSameId());
                        }
                        else
                        {
                            connectionData.ShapeData2.RequireRemovedObjects().AddRange(otherObjectsBetweenIndexes.CloneWithSameId());
                        }
                        list = drawObjects;
                    }
                    if (!flag && !innerSegmentFound)
                    {
                        list = otherDrawObjects.Count != 0 ? otherDrawObjects : drawObjects;
                    }
                }
                else
                {
                    list = otherDrawObjects.Count != 0 ? otherDrawObjects : drawObjects;
                }
                if (!ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject))
                {
                    ResolveMeetPoint(list, ref firstUnitPoint, ref secondUnitPoint, firstDrawObject, secondDrawObject);
                }
                Meet meet = new()
                {
                    MeetingPoint1 = firstUnitPoint,
                    MeetingPoint2 = secondUnitPoint
                };
                Meet revertConnectionType = meet;
                if (!string.IsNullOrEmpty(connectionData.ShapeData1.CamShapeId) && connectionData.ShapeData1.RevertConnectionType == null)
                {
                    connectionData.ShapeData1.RevertConnectionType = revertConnectionType;
                }
                else if (!string.IsNullOrEmpty(connectionData.ShapeData2.CamShapeId) && connectionData.ShapeData2.RevertConnectionType == null)
                {
                    connectionData.ShapeData2.RevertConnectionType = revertConnectionType;
                }
            }
            else
            {
                list = ReplaceConnectionBoundary(outerCloseShapeDrawObjects, firstDrawObject, firstLine, secondLine, tolerance);
            }
            return list;
        }

        private static void ResolveMeetPoint(IReadOnlyList<IDrawObject> drawObjects, ref UnitPoint firstUnitPoint, ref UnitPoint secondUnitPoint, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            bool flag = false;
            bool meetsSecond = false;
            foreach (IDrawObject item in drawObjects)
            {
                if (!flag && ShapeHelper.IsPointOnGeometry(item, firstUnitPoint, CommonConstants.MeetTolerance))
                {
                    UnitPoint endPoint = ShapeHelper.GetEndPoint(firstDrawObject);
                    UnitPoint startPoint = ShapeHelper.GetStartPoint(firstDrawObject);
                    if (endPoint.EqualsInPrecision4(firstUnitPoint))
                    {
                        firstUnitPoint = startPoint;
                        flag = true;
                    }
                    else if (startPoint.EqualsInPrecision4(firstUnitPoint))
                    {
                        firstUnitPoint = endPoint;
                        flag = true;
                    }
                }
                if (!meetsSecond && ShapeHelper.IsPointOnGeometry(item, secondUnitPoint, CommonConstants.MeetTolerance))
                {
                    UnitPoint otherEndPoint = ShapeHelper.GetEndPoint(secondDrawObject);
                    UnitPoint otherStartPoint = ShapeHelper.GetStartPoint(secondDrawObject);
                    if (otherEndPoint.EqualsInPrecision4(secondUnitPoint))
                    {
                        secondUnitPoint = otherStartPoint;
                        meetsSecond = true;
                    }
                    else if (otherStartPoint.EqualsInPrecision4(secondUnitPoint))
                    {
                        secondUnitPoint = otherEndPoint;
                        meetsSecond = true;
                    }
                }
            }
        }

        private static Tuple<List<IDrawObject>, List<IDrawObject>> UpdateEffectiveObjects(IDrawObject firstDrawObject, IDrawObject secondDrawObject, LineTool firstLine, LineTool secondLine, double tolerance, IReadOnlyList<IDrawObject>? objectsBetweenIndexes, IReadOnlyList<IDrawObject>? thirdDrawObjects, out UnitPoint firstUnitPoint, out UnitPoint secondUnitPoint)
        {
            List<IDrawObject> firstDrawObjects = SplitBoundaryAtConnection(firstDrawObject, firstLine, secondLine, tolerance, out firstUnitPoint);
            Tuple<List<IDrawObject>, List<IDrawObject>> updatedShape = GetUpdatedShape(firstDrawObjects, objectsBetweenIndexes, thirdDrawObjects);
            List<IDrawObject> firstConnectionSide = updatedShape.Item1;
            List<IDrawObject> secondConnectionSide = updatedShape.Item2;
            firstDrawObjects = SplitBoundaryAtConnection(secondDrawObject, firstLine, secondLine, tolerance, out secondUnitPoint);
            Tuple<List<IDrawObject>, List<IDrawObject>> otherUpdatedShape = GetUpdatedShape(firstDrawObjects, objectsBetweenIndexes, thirdDrawObjects);
            List<IDrawObject> item = otherUpdatedShape.Item1;
            List<IDrawObject> drawObjects = otherUpdatedShape.Item2;
            List<IDrawObject> collection = [.. firstConnectionSide.Except(otherUpdatedShape.Item1)];
            item.AddRange(collection);
            List<IDrawObject> otherCollection = [.. secondConnectionSide.Except(otherUpdatedShape.Item2)];
            drawObjects.AddRange(otherCollection);
            return new Tuple<List<IDrawObject>, List<IDrawObject>>(item, drawObjects);
        }

        private static Tuple<List<IDrawObject>, List<IDrawObject>> GetUpdatedShape(List<IDrawObject> firstDrawObjects, IReadOnlyList<IDrawObject>? secondDrawObjects, IReadOnlyList<IDrawObject>? thirdDrawObjects)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> updatedSecondSide = [];
            ArgumentNullException.ThrowIfNull(firstDrawObjects);
            if (firstDrawObjects.Count != 0)
            {
                IDrawObject drawObject = firstDrawObjects[0];
                IDrawObject firstDrawObject = firstDrawObjects[^1];
                if (secondDrawObjects != null && secondDrawObjects.Count != 0)
                {
                    list.AddRange(secondDrawObjects);
                    IDrawObject secondDrawObject = secondDrawObjects[0];
                    IDrawObject otherSecondDrawObject = secondDrawObjects[^1];
                    bool connectedToSecond = false;
                    bool flag;
                    if (!(flag = ShapeHelper.IsObjectsConnected(drawObject, secondDrawObject)))
                    {
                        flag = ShapeHelper.IsObjectsConnected(drawObject, otherSecondDrawObject);
                    }
                    if (!flag && !(connectedToSecond = ShapeHelper.IsObjectsConnected(firstDrawObject, secondDrawObject)))
                    {
                        connectedToSecond = ShapeHelper.IsObjectsConnected(firstDrawObject, otherSecondDrawObject);
                    }
                    if (flag)
                    {
                        list.Add(drawObject);
                    }
                    if (connectedToSecond)
                    {
                        list.Add(firstDrawObject);
                    }
                }
                if (thirdDrawObjects != null && thirdDrawObjects.Count != 0)
                {
                    updatedSecondSide.AddRange(thirdDrawObjects);
                    IDrawObject thirdSecondDrawObject = thirdDrawObjects[0];
                    IDrawObject fourthSecondDrawObject = thirdDrawObjects[^1];
                    bool connectedToFourth = false;
                    bool connectedToThird;
                    if (!(connectedToThird = ShapeHelper.IsObjectsConnected(drawObject, thirdSecondDrawObject)))
                    {
                        connectedToThird = ShapeHelper.IsObjectsConnected(drawObject, fourthSecondDrawObject);
                    }
                    if (!connectedToThird && !(connectedToFourth = ShapeHelper.IsObjectsConnected(firstDrawObject, thirdSecondDrawObject)))
                    {
                        connectedToFourth = ShapeHelper.IsObjectsConnected(firstDrawObject, fourthSecondDrawObject);
                    }
                    if (connectedToThird)
                    {
                        updatedSecondSide.Add(drawObject);
                    }
                    if (connectedToFourth)
                    {
                        updatedSecondSide.Add(firstDrawObject);
                    }
                }
            }
            return new Tuple<List<IDrawObject>, List<IDrawObject>>(list, updatedSecondSide);
        }

        internal static List<IDrawObject> UpdateCloseShapeForCorner(IReadOnlyList<IDrawObject> drawObjects, IDrawObject firstDrawObject, IDrawObject? secondDrawObject, LineTool firstLine, LineTool secondLine, double tolerance, bool useShortPath, bool isCorner, List<IDrawObject>? objectsBetweenIndexes, List<IDrawObject>? secondDrawObjects, UnitPoint unitPoint, ref ConnectionData otherConnectionData)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> otherDrawObjects = [.. drawObjects];
            if (secondDrawObject != null)
            {
                list = ReplaceCornerBoundary(otherDrawObjects, firstDrawObject, firstLine, secondLine, tolerance, out UnitPoint otherUnitPoint, useShortPath);
                if (isCorner)
                {
                    List<IDrawObject>? removedObjects = PickShapesContaining(objectsBetweenIndexes, secondDrawObjects, unitPoint);
                    if (removedObjects != null)
                    {
                        using List<IDrawObject>.Enumerator enumerator = removedObjects.GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            Func<IDrawObject, bool>? func = null;
                            IDrawObject otherDrawObject = enumerator.Current;
                            List<IDrawObject> listOfRemovedObjects = otherConnectionData.ShapeData1.RequireRemovedObjects();
                            func = drawObject => drawObject.Id.Equals(otherDrawObject.Id, StringComparison.Ordinal);
                            if (!listOfRemovedObjects.Any(func))
                            {
                                otherConnectionData.ShapeData1.RequireRemovedObjects().Add(otherDrawObject.CloneDrawingObjectWithSameId());
                            }
                        }
                    }
                }
                else
                {
                    List<IDrawObject>? thirdDrawObjects = PickShapesContaining(objectsBetweenIndexes, secondDrawObjects, unitPoint);
                    if (thirdDrawObjects != null)
                    {
                        using List<IDrawObject>.Enumerator otherEnumerator = thirdDrawObjects.GetEnumerator();
                        while (otherEnumerator.MoveNext())
                        {
                            Func<IDrawObject, bool>? otherFunc = null;
                            IDrawObject thirdDrawObject = otherEnumerator.Current;
                            List<IDrawObject> otherListOfRemovedObjects = otherConnectionData.ShapeData2.RequireRemovedObjects();
                            otherFunc = drawObject => drawObject.Id.Equals(thirdDrawObject.Id, StringComparison.Ordinal);
                            if (!otherListOfRemovedObjects.Any(otherFunc))
                            {
                                otherConnectionData.ShapeData2.RequireRemovedObjects().Add(thirdDrawObject.CloneDrawingObjectWithSameId());
                            }
                        }
                    }
                }
                Meet meet = new()
                {
                    MeetingPoint1 = otherUnitPoint
                };
                Meet revertConnectionType = meet;
                if (!string.IsNullOrEmpty(otherConnectionData.ShapeData1.CamShapeId) && otherConnectionData.ShapeData1.RevertConnectionType == null)
                {
                    otherConnectionData.ShapeData1.RevertConnectionType = revertConnectionType;
                }
                else if (!string.IsNullOrEmpty(otherConnectionData.ShapeData2.CamShapeId) && otherConnectionData.ShapeData2.RevertConnectionType == null)
                {
                    otherConnectionData.ShapeData2.RevertConnectionType = revertConnectionType;
                }
                ConnectionData connectionData = otherConnectionData;
                _ = list.RemoveAll(drawObject => connectionData.ShapeData1.RequireRemovedObjects().Any(fourthDrawObject => fourthDrawObject.Id.Equals(drawObject.Id, StringComparison.Ordinal)));
                _ = list.RemoveAll(drawObject => connectionData.ShapeData2.RequireRemovedObjects().Any(fourthDrawObject => fourthDrawObject.Id.Equals(drawObject.Id, StringComparison.Ordinal)));
            }
            else
            {
                list = ReplaceConnectionBoundary(otherDrawObjects, firstDrawObject, firstLine, secondLine, tolerance);
            }
            return list;
        }

        private static List<IDrawObject>? PickShapesContaining(List<IDrawObject>? firstDrawObjects, List<IDrawObject>? secondDrawObjects, UnitPoint unitPoint)
        {
            if (!firstDrawObjects.IsNullOrEmpty() && !secondDrawObjects.IsNullOrEmpty())
            {
                bool flag = firstDrawObjects.Any(shape => ShapeHelper.IsPointOnGeometry(shape, unitPoint, CommonConstants.MeetTolerance));
                bool touchesSecond = secondDrawObjects.Any(shape => ShapeHelper.IsPointOnGeometry(shape, unitPoint, CommonConstants.MeetTolerance));
                if (flag)
                {
                    return firstDrawObjects;
                }
                if (touchesSecond)
                {
                    return secondDrawObjects;
                }
            }
            return null;
        }

        internal static List<IDrawObject> SplitBoundaryAtConnection(IDrawObject drawObject, LineTool firstLine, LineTool secondLine, double tolerance, out UnitPoint unitPoint)
        {
            unitPoint = UnitPoint.Null;
            return drawObject switch
            {
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => SplitCurveBetweenLines(curve, firstLine, secondLine, tolerance, out unitPoint),
                LineTool { ObjectType: CommonEnums.EShape.Line } line => SplitLineBetweenLines(line, firstLine, secondLine, tolerance, out unitPoint),
                CircleTool { ObjectType: CommonEnums.EShape.Circle } circle => SplitCircle(circle, firstLine, secondLine, tolerance),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => SplitArcAtConnection(arc, firstLine, secondLine, tolerance, out unitPoint),
                EllipseTool { ObjectType: CommonEnums.EShape.Ellipse } ellipse => SplitEllipse(ellipse, firstLine, secondLine),
                PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyline => SplitPolyLine(polyline, firstLine, secondLine),
                _ => []
            };
        }

        private static List<IDrawObject> ReplaceCornerBoundary(IReadOnlyList<IDrawObject> drawObjects, IDrawObject firstDrawObject, LineTool firstLine, LineTool secondLine, double tolerance, out UnitPoint unitPoint, bool keepStart)
        {
            unitPoint = UnitPoint.Null;
            List<IDrawObject> list = firstDrawObject switch
            {
                CurveTool { ObjectType: CommonEnums.EShape.Curve } curve => TrimCurveAtLine(curve, secondLine, tolerance, out unitPoint, keepStart),
                LineTool { ObjectType: CommonEnums.EShape.Line } line => TrimLineAtLine(line, secondLine, tolerance, out unitPoint, keepStart),
                CircleTool { ObjectType: CommonEnums.EShape.Circle } circle => SplitCircle(circle, firstLine, secondLine, tolerance),
                ArcTool { ObjectType: CommonEnums.EShape.Arc } arc => TrimArcAtLine(arc, secondLine, tolerance, out unitPoint, keepStart),
                EllipseTool { ObjectType: CommonEnums.EShape.Ellipse } ellipse => SplitEllipse(ellipse, firstLine, secondLine),
                PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyline => SplitPolyLine(polyline, firstLine, secondLine),
                _ => []
            };
            List<IDrawObject> otherDrawObjects = [.. drawObjects];
            if (list.IsNullOrEmpty())
            {
                return otherDrawObjects;
            }
            int index = otherDrawObjects.FindIndex(drawObject => drawObject.Id.Equals(firstDrawObject.Id, StringComparison.Ordinal));
            otherDrawObjects.RemoveAt(index);
            otherDrawObjects.AddRange(list);
            return otherDrawObjects;
        }

        private static List<IDrawObject> SplitPolyLine(PolyLineTool polyLine, LineTool firstLine, LineTool secondLine)
        {
            List<UnitPoint> polylinePoints = polyLine.PolyLineParam.PolylinePoints;
            bool flag = false;
            bool firstStartSplit = false;
            int num = -1;
            for (int i = 0; i < polylinePoints.Count - 1; i++)
            {
                if (!LineHelper.IsFloatingPointInLine(polylinePoints[i], polylinePoints[i + 1], firstLine.LineParam.StartPoint, 0.001))
                {
                    if (LineHelper.IsFloatingPointInLine(polylinePoints[i], polylinePoints[i + 1], firstLine.LineParam.EndPoint, 0.001))
                    {
                        firstStartSplit = true;
                        num = i;
                        break;
                    }
                    continue;
                }
                flag = true;
                num = i;
                break;
            }
            bool secondStartSplit = false;
            bool secondEndSplit = false;
            int splitEndIndex = -1;
            for (int j = 0; j < polylinePoints.Count - 1; j++)
            {
                if (!LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], secondLine.LineParam.StartPoint, 0.001))
                {
                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], secondLine.LineParam.EndPoint, 0.001))
                    {
                        secondEndSplit = true;
                        splitEndIndex = j;
                        break;
                    }
                    continue;
                }
                secondStartSplit = true;
                splitEndIndex = j;
                break;
            }
            List<IDrawObject> list = [];
            if ((flag || firstStartSplit) && (secondStartSplit || secondEndSplit))
            {
                List<UnitPoint> points = [];
                List<UnitPoint> unitPoints = [];
                if (num < splitEndIndex)
                {
                    points.AddRange(polylinePoints.Take(num));
                    unitPoints.AddRange(polylinePoints.Skip(splitEndIndex + 1));
                    if (points.Count > 0)
                    {
                        points.Add(flag ? firstLine.LineParam.StartPoint : firstLine.LineParam.EndPoint);
                        IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(points));
                        list.Add(item);
                    }
                    if (unitPoints.Count > 0)
                    {
                        unitPoints.Insert(0, secondStartSplit ? secondLine.LineParam.StartPoint : secondLine.LineParam.EndPoint);
                        IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(unitPoints));
                        list.Add(shape);
                    }
                    return list;
                }
                points.AddRange(polylinePoints.Take(splitEndIndex));
                unitPoints.AddRange(polylinePoints.Skip(num + 1));
                if (points.Count > 0)
                {
                    points.Add(secondStartSplit ? secondLine.LineParam.StartPoint : secondLine.LineParam.EndPoint);
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(points));
                    list.Add(drawObject);
                }
                if (unitPoints.Count > 0)
                {
                    unitPoints.Insert(0, flag ? firstLine.LineParam.StartPoint : firstLine.LineParam.EndPoint);
                    IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(unitPoints));
                    list.Add(otherShape);
                }
            }
            return list;
        }

        private static List<IDrawObject> SplitEllipse(EllipseTool ellipse, LineTool firstLine, LineTool secondLine)
        {
            double num = LineHelper.LineAngle(ellipse.EllipseParam.CenterPoint, firstLine.LineParam.StartPoint);
            double lineAngle = LineHelper.LineAngle(ellipse.EllipseParam.CenterPoint, secondLine.LineParam.EndPoint);
            UnitPoint startPoint = firstLine.LineParam.StartPoint;
            UnitPoint endPoint = secondLine.LineParam.EndPoint;
            List<UnitPoint> list = [];
            List<UnitPoint> unitPoints = [];
            if (num > lineAngle)
            {
                if (num - lineAngle > 90.0)
                {
                    for (double ellipseAngle = 5.0 - (lineAngle % 5.0) + lineAngle; ellipseAngle < num; ellipseAngle += 5.0)
                    {
                        UnitPoint pointOnEllipse = EllipseHelper.GetPointOnEllipse(ellipse, ellipseAngle);
                        list.Add(pointOnEllipse);
                    }
                    unitPoints.AddRange(list);
                    list.Insert(0, endPoint);
                    list.Add(startPoint);
                }
                else
                {
                    double wrapAngle = lineAngle + 360.0;
                    for (double ellipseAngleB = 5.0 - (num % 5.0) + num; ellipseAngleB < wrapAngle; ellipseAngleB += 5.0)
                    {
                        UnitPoint otherPointOnEllipse = EllipseHelper.GetPointOnEllipse(ellipse, ellipseAngleB);
                        list.Add(otherPointOnEllipse);
                    }
                    unitPoints.AddRange(list);
                    list.Insert(0, startPoint);
                    list.Add(endPoint);
                }
            }
            else if (lineAngle - num > 90.0)
            {
                for (double ellipseAngleC = 5.0 - (num % 5.0) + num; ellipseAngleC < lineAngle; ellipseAngleC += 5.0)
                {
                    UnitPoint secondPointOnEllipse = EllipseHelper.GetPointOnEllipse(ellipse, ellipseAngleC);
                    list.Add(secondPointOnEllipse);
                }
                unitPoints.AddRange(list);
                list.Insert(0, startPoint);
                list.Add(endPoint);
            }
            else
            {
                double wrapEndAngle = num + 360.0;
                for (double ellipseAngleD = 5.0 - (lineAngle % 5.0) + lineAngle; ellipseAngleD < wrapEndAngle; ellipseAngleD += 5.0)
                {
                    UnitPoint thirdPointOnEllipse = EllipseHelper.GetPointOnEllipse(ellipse, ellipseAngleD);
                    list.Add(thirdPointOnEllipse);
                }
                unitPoints.AddRange(list);
                list.Insert(0, endPoint);
                list.Add(startPoint);
            }
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.PolyLine, new PolyLineParameter(list));
            List<IDrawObject> drawObjects = [item];
            return drawObjects;
        }

        private static List<IDrawObject> SplitCircle(CircleTool circle, LineTool firstLine, LineTool secondLine, double tolerance)
        {
            CircleTool circleTool = (CircleTool)circle.Clone();
            UnitPoint centerPoint = circleTool.CircleParam.CenterPoint;
            double radius = circleTool.CircleParam.Radius;
            UnitPoint empty = !CircleHelper.IsPointInCircle(centerPoint, radius, firstLine.LineParam.StartPoint, tolerance) ? firstLine.LineParam.EndPoint : firstLine.LineParam.StartPoint;
            UnitPoint otherEmpty = !CircleHelper.IsPointInCircle(centerPoint, radius, secondLine.LineParam.StartPoint, tolerance) ? secondLine.LineParam.EndPoint : secondLine.LineParam.StartPoint;
            CurveParameter curveParameter = new(centerPoint, radius, empty, otherEmpty, CommonEnums.EArc3PDirection.kCCW);
            CurveParameter otherCurveParameter = new(centerPoint, radius, empty, otherEmpty, CommonEnums.EArc3PDirection.kCW);
            double curveLenght = ArcHelper.GetCurveLenght(curveParameter);
            double otherCurveLenght = ArcHelper.GetCurveLenght(otherCurveParameter);
            if (Math.Abs(otherCurveLenght) < Math.Abs(curveLenght))
            {
                otherCurveParameter = curveParameter;
            }
            List<IDrawObject> list = [ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherCurveParameter)];
            return list;
        }

        private static List<IDrawObject> SplitCurve(CurveTool curve, LineTool firstLine, LineTool secondLine, double tolerance)
        {
            CurveTool curveTool = (CurveTool)curve.Clone();
            UnitPoint empty = !ArcHelper.IsPointOnCurve(curveTool.CurveParam, firstLine.LineParam.StartPoint, tolerance) ? firstLine.LineParam.EndPoint : firstLine.LineParam.StartPoint;
            UnitPoint otherEmpty = !ArcHelper.IsPointOnCurve(curveTool.CurveParam, secondLine.LineParam.StartPoint, tolerance) ? secondLine.LineParam.EndPoint : secondLine.LineParam.StartPoint;
            UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
            double radius = curveTool.CurveParam.Radius;
            CurveParameter curveParameter = new(centerPoint, radius, curveTool.CurveParam.StartPoint, empty, curveTool.CurveParam.Direction);
            CurveParameter shapeParam = new(centerPoint, radius, otherEmpty, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
            if (ArcHelper.IsPointOnCurve(curveParameter, otherEmpty, tolerance))
            {
                curveParameter.EndPoint = otherEmpty;
                shapeParam.StartPoint = empty;
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter);
            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
            list.Add(item);
            list.Add(shape);
            return list;
        }

        private static List<IDrawObject> SplitCurveBetweenLines(CurveTool curve, LineTool firstLine, LineTool secondLine, double tolerance, out UnitPoint unitPoint)
        {
            CurveTool curveTool = (CurveTool)curve.Clone();
            UnitPoint empty = UnitPoint.Empty;
            unitPoint = UnitPoint.Null;
            CurveParameter? curveParameter = null;
            CurveParameter? shapeParam = null;
            UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
            double radius = curveTool.CurveParam.Radius;
            _ = LineHelper.LineAngle(centerPoint, empty);
            double startAngle = curveTool.CurveParam.StartAngle;
            double endAngle = curveTool.CurveParam.EndAngle;
            double num;
            if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, firstLine.LineParam.StartPoint, tolerance))
            {
                empty = firstLine.LineParam.StartPoint;
                num = LineHelper.LineAngle(centerPoint, empty);
                curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
                unitPoint = curveTool.CurveParam.EndPoint;
                _ = LineHelper.LineAngle(centerPoint, unitPoint);
                shapeParam = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
            }
            else if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, firstLine.LineParam.EndPoint, tolerance))
            {
                empty = firstLine.LineParam.EndPoint;
                num = LineHelper.LineAngle(centerPoint, empty);
                curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
                unitPoint = curveTool.CurveParam.StartPoint;
                _ = LineHelper.LineAngle(centerPoint, unitPoint);
                shapeParam = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
            }
            if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, secondLine.LineParam.StartPoint, tolerance))
            {
                empty = secondLine.LineParam.StartPoint;
                num = LineHelper.LineAngle(centerPoint, empty);
                curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
                unitPoint = curveTool.CurveParam.EndPoint;
                _ = LineHelper.LineAngle(centerPoint, unitPoint);
                shapeParam = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
            }
            else if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, secondLine.LineParam.EndPoint, tolerance))
            {
                empty = secondLine.LineParam.EndPoint;
                num = LineHelper.LineAngle(centerPoint, empty);
                curveParameter = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
                unitPoint = curveTool.CurveParam.StartPoint;
                _ = LineHelper.LineAngle(centerPoint, unitPoint);
                shapeParam = new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
            }
            curveParameter ??= curveTool.CurveParam;
            if (curveParameter.Direction != curveTool.CurveParam.Direction)
            {
                curveParameter.SwapDirection();
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter);
            if (shapeParam != null)
            {
                if (shapeParam.Direction != curveParameter.Direction)
                {
                    shapeParam.SwapDirection();
                }
                IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                list.Add(shape);
            }
            list.Add(item);
            return list;
        }

        private static List<IDrawObject> TrimCurveAtLine(CurveTool curve, LineTool line, double tolerance, out UnitPoint unitPoint, bool keepEndPart)
        {
            unitPoint = UnitPoint.Empty;
            CurveTool curveTool = (CurveTool)curve.Clone();
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, line.LineParam.StartPoint, tolerance))
            {
                secondUnitPoint = line.LineParam.StartPoint;
                unitPoint = keepEndPart ? curveTool.CurveParam.StartPoint : curveTool.CurveParam.EndPoint;
            }
            else if (ArcHelper.IsPointOnCurve(curveTool.CurveParam, line.LineParam.EndPoint, tolerance))
            {
                secondUnitPoint = line.LineParam.EndPoint;
                unitPoint = keepEndPart ? curveTool.CurveParam.StartPoint : curveTool.CurveParam.EndPoint;
            }
            UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
            double radius = curveTool.CurveParam.Radius;
            double num = LineHelper.LineAngle(centerPoint, secondUnitPoint);
            double startAngle = curveTool.CurveParam.StartAngle;
            double endAngle = curveTool.CurveParam.EndAngle;
            _ = new CurveParameter(centerPoint, radius, startAngle % 360.0, num);
            CurveParameter curveParameter = !keepEndPart ? new CurveParameter(centerPoint, radius, startAngle % 360.0, num) : new CurveParameter(centerPoint, radius, num, endAngle % 360.0);
            if (curveParameter.Direction != curveTool.CurveParam.Direction)
            {
                curveParameter.SwapDirection();
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, curveParameter);
            list.Add(item);
            return list;
        }

        private static List<IDrawObject> SplitArc(ArcTool arc, LineTool firstLine, LineTool secondLine, double tolerance)
        {
            ArcTool arcTool = (ArcTool)arc.Clone();
            UnitPoint empty = !ArcHelper.IsPointOnArc(arcTool.ArcParam, firstLine.LineParam.StartPoint, tolerance) ? firstLine.LineParam.EndPoint : firstLine.LineParam.StartPoint;
            UnitPoint otherEmpty = !ArcHelper.IsPointOnArc(arcTool.ArcParam, secondLine.LineParam.StartPoint, tolerance) ? secondLine.LineParam.EndPoint : secondLine.LineParam.StartPoint;
            UnitPoint centerPoint = arcTool.ArcParam.CenterPoint;
            double radius = arcTool.ArcParam.Radius;
            double num = LineHelper.LineAngle(centerPoint, empty);
            double sAngle = LineHelper.LineAngle(centerPoint, otherEmpty);
            double startAngle = arcTool.ArcParam.StartAngle;
            double endAngle = arcTool.ArcParam.EndAngle;
            if (num < startAngle % 360.0)
            {
                num += 360.0;
            }
            if (sAngle > endAngle)
            {
            }
            else if (startAngle > endAngle && arcTool.ArcParam.Direction == CommonEnums.EArc3PDirection.kCCW)
            {
            }
            if (sAngle < startAngle)
            {
                sAngle += 360.0;
            }
            ArcParameter arcParameter = new(centerPoint, radius, startAngle % 360.0, num);
            ArcParameter otherArcParameter = new(centerPoint, radius, sAngle, arcTool.ArcParam.EndAngle % 360.0);
            if (arcParameter.Direction != arcTool.ArcParam.Direction)
            {
                arcParameter.SwapDirection();
            }
            if (otherArcParameter.Direction != arcTool.ArcParam.Direction)
            {
                otherArcParameter.SwapDirection();
            }
            if (ArcHelper.IsPointOnArc(arcParameter, otherEmpty, tolerance))
            {
                arcParameter.EndAngle = sAngle;
                otherArcParameter.StartAngle = num;
                if (arcParameter.Direction != arcTool.ArcParam.Direction)
                {
                    arcParameter.SwapDirection();
                }
                if (otherArcParameter.Direction != arcTool.ArcParam.Direction)
                {
                    otherArcParameter.SwapDirection();
                }
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter);
            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, otherArcParameter);
            list.Add(item);
            list.Add(shape);
            return list;
        }

        private static List<IDrawObject> SplitArcAtConnection(ArcTool arc, LineTool firstGuide,
            LineTool secondGuide, double tolerance, out UnitPoint oppositeEnd)
        {
            ArcParameter boundary = arc.ArcParam;
            oppositeEnd = UnitPoint.Null;
            foreach (LineTool guide in new[] { secondGuide, firstGuide })
            {
                UnitPoint start = guide.LineParam.StartPoint;
                UnitPoint end = guide.LineParam.EndPoint;
                UnitPoint joint;
                if (ArcHelper.IsPointOnArc(boundary, start, tolerance))
                {
                    joint = start;
                    oppositeEnd = boundary.EndPoint;
                }
                else if (ArcHelper.IsPointOnArc(boundary, end, tolerance))
                {
                    joint = end;
                    oppositeEnd = boundary.StartPoint;
                }
                else
                {
                    continue;
                }

                UnitPoint center = boundary.CenterPoint;
                double angle = LineHelper.LineAngle(center, joint);
                ArcParameter first = new(center, boundary.Radius, boundary.StartAngle % 360.0, angle);
                if (first.Direction != boundary.Direction)
                {
                    first.SwapDirection();
                }
                ArcParameter second = new(center, boundary.Radius, angle, boundary.EndAngle % 360.0);
                return [ArcTool.GetArc(first), ArcTool.GetArc(second)];
            }
            return [];
        }

        private static List<IDrawObject> TrimArcAtLine(ArcTool arc, LineTool line, double tolerance, out UnitPoint unitPoint, bool keepEndPart)
        {
            ArcTool arcTool = (ArcTool)arc.Clone();
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            UnitPoint empty = UnitPoint.Empty;
            unitPoint = UnitPoint.Null;
            UnitPoint centerPoint = arcTool.ArcParam.CenterPoint;
            double radius = arcTool.ArcParam.Radius;
            if (ArcHelper.IsPointOnArc(arcTool.ArcParam, line.LineParam.StartPoint, tolerance))
            {
                secondUnitPoint = line.LineParam.StartPoint;
                unitPoint = keepEndPart ? arcTool.ArcParam.StartPoint : arcTool.ArcParam.EndPoint;
            }
            else if (ArcHelper.IsPointOnArc(arcTool.ArcParam, line.LineParam.EndPoint, tolerance))
            {
                secondUnitPoint = line.LineParam.EndPoint;
                unitPoint = keepEndPart ? arcTool.ArcParam.StartPoint : arcTool.ArcParam.EndPoint;
            }
            double num = LineHelper.LineAngle(centerPoint, secondUnitPoint);
            double lineAngle = LineHelper.LineAngle(centerPoint, empty);
            double startAngle = arcTool.ArcParam.StartAngle;
            double endAngle = arcTool.ArcParam.EndAngle;
            if (num < startAngle % 360.0)
            {
                num += 360.0;
            }
            if (lineAngle < startAngle)
            {
            }
            ArcParameter arcParameter = new(centerPoint, radius, startAngle % 360.0, num);
            if (arcParameter.Direction != arcTool.ArcParam.Direction)
            {
                arcParameter.SwapDirection();
            }
            arcParameter = (!keepEndPart) ? new ArcParameter(centerPoint, radius, startAngle % 360.0, num) : new ArcParameter(centerPoint, radius, num, endAngle % 360.0);
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, arcParameter);
            list.Add(item);
            return list;
        }

        private static List<IDrawObject> SplitAroundConnection(LineTool line, LineTool firstLine, LineTool secondLine, double halfLineWidth)
        {
            LineTool lineTool = (LineTool)line.Clone();
            UnitPoint empty = !LineHelper.IsFloatingPointInLine(lineTool.LineParam, firstLine.LineParam.StartPoint, halfLineWidth) ? firstLine.LineParam.EndPoint : firstLine.LineParam.StartPoint;
            UnitPoint otherEmpty = !LineHelper.IsFloatingPointInLine(lineTool.LineParam, secondLine.LineParam.StartPoint, halfLineWidth) ? secondLine.LineParam.EndPoint : secondLine.LineParam.StartPoint;
            LineParameter lineParameter = new(lineTool.LineParam.StartPoint, empty);
            LineParameter shapeParam = new(otherEmpty, lineTool.LineParam.EndPoint);
            if (LineHelper.IsFloatingPointInLine(lineParameter, otherEmpty, halfLineWidth))
            {
                lineParameter.EndPoint = otherEmpty;
                shapeParam.StartPoint = empty;
            }
            List<IDrawObject> list = [];
            IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
            IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam);
            list.Add(item);
            list.Add(shape);
            return list;
        }

        private static List<IDrawObject> SplitLineBetweenLines(LineTool line, LineTool firstLine, LineTool secondLine, double halfLineWidth, out UnitPoint unitPoint)
        {
            LineTool lineTool = (LineTool)line.Clone();
            unitPoint = UnitPoint.Null;
            LineParameter? shapeParam = null;
            LineParameter? lineParameter = null;
            UnitPoint empty;
            if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, firstLine.LineParam.StartPoint, halfLineWidth))
            {
                empty = firstLine.LineParam.StartPoint;
                shapeParam = new LineParameter(lineTool.LineParam.StartPoint, empty);
                unitPoint = lineTool.LineParam.EndPoint;
                lineParameter = new LineParameter(empty, unitPoint);
            }
            else if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, firstLine.LineParam.EndPoint, halfLineWidth))
            {
                empty = firstLine.LineParam.EndPoint;
                shapeParam = new LineParameter(empty, lineTool.LineParam.EndPoint);
                unitPoint = lineTool.LineParam.StartPoint;
                lineParameter = new LineParameter(empty, unitPoint);
            }
            if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, secondLine.LineParam.StartPoint, halfLineWidth))
            {
                empty = secondLine.LineParam.StartPoint;
                shapeParam = new LineParameter(lineTool.LineParam.StartPoint, empty);
                unitPoint = lineTool.LineParam.EndPoint;
                lineParameter = new LineParameter(empty, unitPoint);
            }
            else if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, secondLine.LineParam.EndPoint, halfLineWidth))
            {
                empty = secondLine.LineParam.EndPoint;
                shapeParam = new LineParameter(empty, lineTool.LineParam.EndPoint);
                unitPoint = lineTool.LineParam.StartPoint;
                lineParameter = new LineParameter(empty, unitPoint);
            }
            if (shapeParam == null)
            {
                return [];
            }
            List<IDrawObject> list = [LineTool.GetLine(shapeParam)];
            if (lineParameter != null)
            {
                IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                list.Add(shape);
            }
            return list;
        }

        private static List<IDrawObject> TrimLineAtLine(LineTool firstLine, LineTool secondLine, double halfLineWidth, out UnitPoint unitPoint, bool keepEndPart)
        {
            LineTool lineTool = (LineTool)firstLine.Clone();
            unitPoint = UnitPoint.Null;
            LineParameter? lineParameter = null;
            UnitPoint empty;
            if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, secondLine.LineParam.StartPoint, halfLineWidth))
            {
                empty = secondLine.LineParam.StartPoint;
                if (keepEndPart)
                {
                    lineParameter = new LineParameter(empty, lineTool.LineParam.EndPoint);
                    unitPoint = lineTool.LineParam.EndPoint;
                }
                else
                {
                    lineParameter = new LineParameter(empty, lineTool.LineParam.StartPoint);
                    unitPoint = lineTool.LineParam.StartPoint;
                }
            }
            else if (LineHelper.IsFloatingPointInLine(lineTool.LineParam, secondLine.LineParam.EndPoint, halfLineWidth))
            {
                empty = secondLine.LineParam.EndPoint;
                if (keepEndPart)
                {
                    lineParameter = new LineParameter(empty, lineTool.LineParam.EndPoint);
                    unitPoint = lineTool.LineParam.StartPoint;
                }
                else
                {
                    lineParameter = new LineParameter(empty, lineTool.LineParam.StartPoint);
                    unitPoint = lineTool.LineParam.EndPoint;
                }
            }
            List<IDrawObject> list = [];
            if (lineParameter != null)
            {
                IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                list.Add(item);
            }
            return list;
        }

        public static void AddToCanavs(ICanvas canvas, IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            canvas.DataModel.UndoRedoBuffer.CanCapture = false;
            canvas.DataModel.AddObject(drawObject);
            canvas.DataModel.UndoRedoBuffer.CanCapture = true;
        }

        public static void DeleteFromCanvas(ICanvas canvas, IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            canvas.DataModel.UndoRedoBuffer.CanCapture = false;
            canvas.DataModel.DeleteObject(drawObject);
            canvas.DataModel.UndoRedoBuffer.CanCapture = true;
        }

        public static bool IsValidConnection(LineTool firstLine, LineTool secondLine, CAMShapeTool camShapeTool, CAMShapeTool otherCamShapeTool, CamCanvas camCanvas)
        {
            if (IsSameCommonCutGroupId(camShapeTool, otherCamShapeTool))
            {
                return false;
            }
            ArgumentNullException.ThrowIfNull(camCanvas);
            IEnumerable<CAMShapeTool> enumerable = camCanvas.DataModel.DrawingObjects.Cast<CAMShapeTool>();
            foreach (CAMShapeTool item in enumerable)
            {
                ArgumentNullException.ThrowIfNull(camShapeTool);
                if (!string.Equals(item.UniqueID, camShapeTool.UniqueID, StringComparison.Ordinal) && !string.Equals(item.UniqueID, otherCamShapeTool.UniqueID, StringComparison.Ordinal) && (IsLineIntersectingWithShape(firstLine, item) || IsLineIntersectingWithShape(secondLine, item)))
                {
                    return false;
                }
            }
            return true;
        }

        public static bool IsLineIntersectingWithShape(LineTool line, CAMShapeTool camShapeTool)
        {
            ArgumentNullException.ThrowIfNull(line);
            LightLineParameter movingLine = new(line.LineParam);
            CollisionStatus collisionStatus = new();
            List<IShapeParameter> shapeParameters = [];
            ArgumentNullException.ThrowIfNull(camShapeTool);
            camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.ForEach(drawObject =>
            {
                shapeParameters.Add(drawObject.ShapeParam);
            });
            foreach (IShapeParameter item in shapeParameters)
            {
                if (item is CircleParameter circleParameter)
                {
                    collisionStatus = ShapeIntersectionHelper.CircleLineIntersectionOnly(circleParameter, movingLine);
                }
                else if (item is LineParameter lineParameter)
                {
                    LightLineParameter fixedLine = new(lineParameter);
                    collisionStatus = ShapeIntersectionHelper.LineLineIntersectionOnly(fixedLine, movingLine);
                }
                else if (item is CurveParameter or ArcParameter)
                {
                    CurveParameter? curveParameter = null;
                    if (item is CurveParameter)
                    {
                        curveParameter = item as CurveParameter;
                    }
                    else if (item is ArcParameter arcParameter)
                    {
                        curveParameter = arcParameter.GetCurveParameter();
                    }
                    if (curveParameter == null)
                    {
                        continue;
                    }
                    LightCurveParameter fixedCurve = new(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
                    collisionStatus = ShapeIntersectionHelper.CurveLineIntersectionOnly(fixedCurve, movingLine);
                }
                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                {
                    return true;
                }
            }
            return false;
        }

        internal static List<CAMShapeTool> GetRealParts(ICanvas otherCanvas, CAMShapeTool camShapeTool, ref List<LineTool> collection)
        {
            if (otherCanvas is not CamCanvas canvas)
            {
                return [];
            }
            IPartInfo? partInfo = canvas.PartsCollection.FirstOrDefault(part => Equals(part.Data, camShapeTool.Data));
            if (partInfo == null)
            {
                return [];
            }
            List<CAMShapeTool> list = [];
            if (partInfo is ConnectedPartInfo connectedPartInfo)
            {
                List<CAMShapeTool> camShapes = PlaceConnectedParts(camShapeTool, connectedPartInfo, out List<LineTool> lines);
                collection.AddRange(lines);
                foreach (CAMShapeTool item in camShapes)
                {
                    list.AddRange(GetRealParts(canvas, item, ref collection));
                }
            }
            else
            {
                list.Add((CAMShapeTool)camShapeTool.Clone());
            }
            return list;
        }

        private static List<CAMShapeTool> PlaceConnectedParts(CAMShapeTool camShape, ConnectedPartInfo connectedPartInfo, out List<LineTool> movedLines)
        {
            double rotationAngle = camShape.RotationAngle;
            _ = camShape.BoundingBox;
            List<CAMShapeTool> parts = [];
            connectedPartInfo.RealCamShapes.ForEach(cAMShapeTool =>
            {
                parts.Add((CAMShapeTool)cAMShapeTool.Clone());
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(parts);
            UnitPoint referencePoint = default;
            ref UnitPoint reference = ref referencePoint;
            reference = new UnitPoint(boundingRectangle.Left + (boundingRectangle.Width / 2.0), boundingRectangle.Top + (boundingRectangle.Height / 2.0));
            parts.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.RotateShape(rotationAngle, referencePoint);
            });
            parts.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.UpdateMeasurementsAndLocation();
            });
            boundingRectangle = RectangleHelper.GetBoundingRectangle(parts);
            UnitPoint unitPoint = default;
            ref UnitPoint otherReference = ref unitPoint;
            otherReference = new UnitPoint(camShape.BoundingBox.Left - boundingRectangle.Left, camShape.BoundingBox.Top - boundingRectangle.Top);
            parts.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.MoveShape(unitPoint);
            });
            parts.ForEach(cAMShapeTool =>
            {
                cAMShapeTool.UpdateMeasurementsAndLocation();
            });
            List<LineTool> lines = connectedPartInfo.Lines;
            List<LineTool> otherLines = [];
            lines.ForEach(line =>
            {
                otherLines.Add((LineTool)line.Clone());
            });
            otherLines.ForEach(line =>
            {
                line.RotateShape(rotationAngle, referencePoint);
            });
            otherLines.ForEach(line =>
            {
                line.Move(unitPoint);
            });
            movedLines = otherLines;
            return parts;
        }

        internal static List<CloseShapeTool> GetCloseShapes(List<IDrawObject> drawObjects)
        {
            return CloseShapeTool.GetClosedShape(drawObjects, 0.1, keepOpenShapes: true, keepOriginals: true);
        }

        public static void SetOuterCloseShapeDirection(ref CAMShapeTool camShapeTool)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            List<IDrawObject> drawObjects = [.. camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(drawObjects);
            if (direction != CommonEnums.EArc3PDirection.kCCW)
            {
                return;
            }
            drawObjects = ShapeOffsetHelper.ArrangeShapesInContinuousOrder(drawObjects, CommonEnums.EArc3PDirection.kCW);
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool curveTool = (CurveTool)drawObject;
                    drawObject = ArcHelper.ConvertCurveToArc(curveTool);
                }
                drawObjects[i] = drawObject;
            }
            camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Clear();
            camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            camShapeTool.InvalidateOverlayGeometry();
        }

        internal static List<CAMShapeTool> DeletePartConnection(CAMShapeTool camShapeTool, ConnectedPartInfo connectedPartInfo)
        {
            List<IDrawObject> connectedContour = BuildConnectedContour(camShapeTool, connectedPartInfo);
            List<CAMShapeTool> list = CreateParts(connectedContour);
            if (list.Count < 2)
            {
                return [];
            }
            double rotationAngle = camShapeTool.RotationAngle;
            List<CAMShapeTool> camShapes = [];
            connectedPartInfo.RealCamShapes.ForEach(otherCamShapeTool =>
            {
                camShapes.Add((CAMShapeTool)otherCamShapeTool.Clone());
            });
            List<IDrawObject> drawObjects = [];
            camShapes.ForEach(otherCamShapeTool =>
            {
                drawObjects.AddRange(otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(shape => shape.OperationMode.Mode != CommonEnums.EOperationMode.Loop));
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects);
            UnitPoint referencePoint = default;
            ref UnitPoint reference = ref referencePoint;
            reference = new UnitPoint(boundingRectangle.Left + (boundingRectangle.Width / 2.0), boundingRectangle.Top + (boundingRectangle.Height / 2.0));
            camShapes.ForEach(otherCamShapeTool =>
            {
                otherCamShapeTool.RotateShape(rotationAngle, referencePoint);
            });
            camShapes.ForEach(otherCamShapeTool =>
            {
                otherCamShapeTool.UpdateMeasurementsAndLocation();
            });
            boundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects);
            RectangleF otherBoundingRectangle = RectangleHelper.GetBoundingRectangle(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(shape => shape.OperationMode.Mode != CommonEnums.EOperationMode.Loop).ToList());
            UnitPoint unitPoint = default;
            ref UnitPoint otherReference = ref unitPoint;
            otherReference = new UnitPoint(otherBoundingRectangle.Left - boundingRectangle.Left, otherBoundingRectangle.Top - boundingRectangle.Top);
            camShapes.ForEach(otherCamShapeTool =>
            {
                otherCamShapeTool.MoveShape(unitPoint);
            });
            camShapes.ForEach(otherCamShapeTool =>
            {
                otherCamShapeTool.UpdateMeasurementsAndLocation();
            });
            List<CloseShapeTool> closeShapes = [.. camShapeTool.CAMShapeParam.ClosedShapeInnerObjects];
            for (int num = 0; num < list.Count; num++)
            {
                CAMShapeTool cAMShapeTool = list[num];
                for (int index = 0; index < closeShapes.Count; index++)
                {
                    CloseShapeTool closeShapeTool = closeShapes[index];
                    UnitPoint otherUnitPoint = closeShapeTool.PolylinePoints.First();
                    if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInsideExtended(otherUnitPoint))
                    {
                        cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool);
                        closeShapes.RemoveAt(index);
                        index--;
                    }
                }
                for (int shapeIndex = 0; shapeIndex < camShapes.Count; shapeIndex++)
                {
                    CAMShapeTool secondCamShapeTool = camShapes[shapeIndex];
                    bool flag = false;
                    UnitPoint thirdUnitPoint = secondCamShapeTool.GetPolylinePoints(isAllPoints: false).First();
                    if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(thirdUnitPoint))
                    {
                        flag = true;
                    }
                    if (flag)
                    {
                        cAMShapeTool.Data = secondCamShapeTool.Data;
                        cAMShapeTool.DrawingFillColor = secondCamShapeTool.DrawingFillColor;
                        cAMShapeTool.FamilyId = secondCamShapeTool.FamilyId;
                        cAMShapeTool.Id = secondCamShapeTool.Id;
                        cAMShapeTool.CommoncutGroupId = secondCamShapeTool.CommoncutGroupId;
                        cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange([.. secondCamShapeTool.CAMShapeParam.MarkingShapes]);
                        cAMShapeTool.CAMShapeParam.OpenShapes.AddRange([.. secondCamShapeTool.CAMShapeParam.OpenShapes]);
                        cAMShapeTool.CAMShapeParam.CommonCutObjects.AddRange([.. secondCamShapeTool.CAMShapeParam.CommonCutObjects]);
                        camShapes.RemoveAt(shapeIndex);
                        break;
                    }
                }
                cAMShapeTool.InvalidateOverlayGeometry();
                cAMShapeTool.UpdateMeasurementsAndLocation();
            }
            return list;
        }

        private static List<IDrawObject> BuildConnectedContour(CAMShapeTool camShape, ConnectedPartInfo connectedPartInfo)
        {
            List<LineTool> list = [.. connectedPartInfo.Lines.Select(line => (LineTool)line.Clone())];
            CAMShapeTool cAMShapeTool = (CAMShapeTool)connectedPartInfo.RequirePart().Clone();
            List<IDrawObject> secondDrawObjects = [.. camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(shape => shape.OperationMode.Mode != CommonEnums.EOperationMode.Loop)];
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(secondDrawObjects);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            List<IDrawObject> drawObjects = [.. cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Where(shape => shape.OperationMode.Mode != CommonEnums.EOperationMode.Loop)];
            RectangleF otherBoundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects);
            UnitPoint referencePoint = RectangleHelper.RectangleCenterPoint(otherBoundingRectangle);
            cAMShapeTool.RotateShape(camShape.RotationAngle, referencePoint);
            list.ForEach(shape =>
            {
                shape.RotateShape(camShape.RotationAngle, referencePoint);
            });
            UnitPoint offSet = unitPoint - referencePoint;
            list.ForEach(shape =>
            {
                shape.Move(offSet);
            });
            cAMShapeTool.Move(offSet);
            cAMShapeTool.UpdateMeasurementsAndLocation();
            List<IDrawObject> otherDrawObjects = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.CloneWithSameId();
            otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(otherDrawObjects);
            otherDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(otherDrawObjects, CommonEnums.EArc3PDirection.kCW);
            double halfLineWidth = 0.001;
            List<LineTool> lines = [];
            for (int num = 0; num < list.Count - 1; num += 2)
            {
                LineTool lineTool = list[num];
                LineTool otherLine = list[num + 1];
                for (int pairIndex = 0; pairIndex < list.Count - 1; pairIndex += 2)
                {
                    if (num != pairIndex)
                    {
                        LineTool drawObject = list[pairIndex];
                        LineTool otherDrawObject = list[pairIndex + 1];
                        UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                        UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                        UnitPoint otherStartPoint = ShapeHelper.GetStartPoint(otherDrawObject);
                        UnitPoint otherEndPoint = ShapeHelper.GetEndPoint(otherDrawObject);
                        bool flag;
                        if (!(flag = (LineHelper.IsFloatingPointInLine(lineTool.LineParam, startPoint, halfLineWidth) || LineHelper.IsFloatingPointInLine(lineTool.LineParam, endPoint, halfLineWidth)) && (LineHelper.IsFloatingPointInLine(lineTool.LineParam, otherStartPoint, halfLineWidth) || LineHelper.IsFloatingPointInLine(lineTool.LineParam, otherEndPoint, halfLineWidth))))
                        {
                            flag = (LineHelper.IsFloatingPointInLine(otherLine.LineParam, startPoint, halfLineWidth) || LineHelper.IsFloatingPointInLine(otherLine.LineParam, endPoint, halfLineWidth)) && (LineHelper.IsFloatingPointInLine(otherLine.LineParam, otherStartPoint, halfLineWidth) || LineHelper.IsFloatingPointInLine(otherLine.LineParam, otherEndPoint, halfLineWidth));
                        }
                        if (flag)
                        {
                            lines.Add(otherDrawObject);
                            lines.Add(drawObject);
                        }
                    }
                }
            }
            _ = list.RemoveAll(shape => lines.Any(secondDrawObject => secondDrawObject == shape));
            lines.Reverse();
            lines.AddRange(list);
            for (int index = 0; index + 1 < lines.Count; index += 2)
            {
                JoinAtConnectionLines(lines[index], lines[index + 1], ref otherDrawObjects);
            }
            return ShapeHelper.ConvertShapesToLinesAndCurves(otherDrawObjects);
        }

        private static List<CAMShapeTool> CreateParts(List<IDrawObject> drawObjects)
        {
            List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(drawObjects, Configuration.GetConfiguration().ToleranceValue, keepOpenShapes: false, keepOriginals: false);
            if (closedShape.Count == 0)
            {
                return [];
            }
            List<CAMShapeTool> list = [];
            for (int i = 0; i < closedShape.Count; i++)
            {
                CAMShapeTool? item = CAMShapeTool.CreateCAMShape(closedShape[i]);
                if (item == null)
                {
                    return [];
                }
                list.Add(item);
            }
            return list;
        }

        private static void JoinAtConnectionLines(LineTool firstLine, LineTool secondLine, ref List<IDrawObject> drawObjects)
        {
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            UnitPoint startPoint = ShapeHelper.GetStartPoint(firstLine);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(firstLine);
            UnitPoint otherStartPoint = ShapeHelper.GetStartPoint(secondLine);
            UnitPoint otherEndPoint = ShapeHelper.GetEndPoint(secondLine);
            IDrawObject? drawObject = null;
            IDrawObject? secondDrawObject = null;
            IDrawObject? firstDrawObject = null;
            IDrawObject? otherSecondDrawObject = null;
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject otherDrawObject = drawObjects[i];
                UnitPoint secondStartPoint = ShapeHelper.GetStartPoint(otherDrawObject);
                UnitPoint secondEndPoint = ShapeHelper.GetEndPoint(otherDrawObject);
                if (startPoint.IsConnected(secondStartPoint, connectionTolerance) || startPoint.IsConnected(secondEndPoint, connectionTolerance))
                {
                    if (endPoint.IsConnected(secondStartPoint, connectionTolerance) || endPoint.IsConnected(secondEndPoint, connectionTolerance))
                    {
                        drawObjects.RemoveAt(i);
                        i--;
                        continue;
                    }
                    drawObject = otherDrawObject;
                }
                if (endPoint.IsConnected(secondStartPoint, connectionTolerance) || endPoint.IsConnected(secondEndPoint, connectionTolerance))
                {
                    if (startPoint.IsConnected(secondStartPoint, connectionTolerance) || startPoint.IsConnected(secondEndPoint, connectionTolerance))
                    {
                        drawObjects.RemoveAt(i);
                        i--;
                        continue;
                    }
                    secondDrawObject = otherDrawObject;
                }
                if (otherStartPoint.IsConnected(secondStartPoint, connectionTolerance) || otherStartPoint.IsConnected(secondEndPoint, connectionTolerance))
                {
                    if (otherEndPoint.IsConnected(secondStartPoint, connectionTolerance) || otherEndPoint.IsConnected(secondEndPoint, connectionTolerance))
                    {
                        drawObjects.RemoveAt(i);
                        i--;
                        continue;
                    }
                    firstDrawObject = otherDrawObject;
                }
                if (otherEndPoint.IsConnected(secondStartPoint, connectionTolerance) || otherEndPoint.IsConnected(secondEndPoint, connectionTolerance))
                {
                    if (!otherStartPoint.IsConnected(secondStartPoint, connectionTolerance) && !otherStartPoint.IsConnected(secondEndPoint, connectionTolerance))
                    {
                        otherSecondDrawObject = otherDrawObject;
                        continue;
                    }
                    drawObjects.RemoveAt(i);
                    i--;
                }
            }
            if (drawObject != null && secondDrawObject != null && firstDrawObject != null && otherSecondDrawObject != null)
            {
                _ = TryMergeShapes(ref drawObjects, drawObject, otherSecondDrawObject);
                _ = TryMergeShapes(ref drawObjects, firstDrawObject, secondDrawObject);
            }
        }

        private static bool TryMergeShapes(ref List<IDrawObject> drawObjects, IDrawObject firstDrawObject, IDrawObject secondDrawObject)
        {
            if (firstDrawObject is LineTool lineTool && secondDrawObject is LineTool otherLine)
            {
                _ = ShapeHelper.GetStartPoint(firstDrawObject);
                _ = ShapeHelper.GetEndPoint(secondDrawObject);
                UnitPoint startPoint;
                UnitPoint endPoint;
                if (LineHelper.LineAngle(lineTool.LineParam.StartPoint, otherLine.LineParam.StartPoint).Round() == lineTool.LineParam.Angle.Round())
                {
                    startPoint = lineTool.LineParam.StartPoint;
                    endPoint = otherLine.LineParam.EndPoint;
                }
                else
                {
                    startPoint = otherLine.LineParam.StartPoint;
                    endPoint = lineTool.LineParam.EndPoint;
                }
                LineParameter lineParameter = new(startPoint, endPoint);
                LineTool line = LineTool.GetLine(lineParameter);
                int index = drawObjects.IndexOf(firstDrawObject);
                drawObjects.RemoveAt(index);
                drawObjects.Insert(index, line);
                _ = drawObjects.Remove(secondDrawObject);
                return true;
            }
            if (firstDrawObject is CurveTool curveTool && secondDrawObject is CurveTool otherCurve)
            {
                double radius = curveTool.CurveParam.Radius;
                UnitPoint centerPoint = curveTool.CurveParam.CenterPoint;
                int num;
                if (firstDrawObject == secondDrawObject)
                {
                    CircleTool circle = CircleTool.GetCircle(new CircleParameter(centerPoint, radius));
                    num = drawObjects.IndexOf(firstDrawObject);
                    drawObjects.RemoveAt(num);
                    drawObjects.Insert(num, circle);
                    _ = drawObjects.Remove(secondDrawObject);
                    return true;
                }
                CurveParameter curveParameter = new(centerPoint, radius, curveTool.CurveParam.StartPoint, otherCurve.CurveParam.EndPoint, curveTool.CurveParam.Direction);
                CurveTool curve = CurveTool.GetCurve(curveParameter);
                num = drawObjects.IndexOf(firstDrawObject);
                drawObjects.RemoveAt(num);
                drawObjects.Insert(num, curve);
                _ = drawObjects.Remove(secondDrawObject);
                return true;
            }
            (LineTool? thirdLine, CurveTool? thirdCurve) = (firstDrawObject, secondDrawObject) switch
            {
                (LineTool line, CurveTool curve) => (line, curve),
                (CurveTool curve, LineTool line) => (line, curve),
                _ => (null, null)
            };
            if (thirdLine != null && thirdCurve != null)
            {
                double firstX = 0.0;
                double firstY = 0.0;
                double secondX = 0.0;
                double secondY = 0.0;
                CurveParameter curveParam = thirdCurve.CurveParam;
                LineParameter lineParam = thirdLine.LineParam;
                if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref firstX, ref firstY, ref secondX, ref secondY) == 0)
                {
                    return false;
                }
                UnitPoint unitPoint = new(firstX, firstY);
                UnitPoint secondUnitPoint = new(secondX, secondY);
                UnitPoint otherStartPoint = ShapeHelper.GetStartPoint(secondDrawObject);
                UnitPoint otherUnitPoint = (PointHelper.Distance(otherStartPoint, unitPoint) < PointHelper.Distance(otherStartPoint, secondUnitPoint)) ? unitPoint : secondUnitPoint;
                if (ReferenceEquals(firstDrawObject, thirdLine))
                {
                    thirdLine.LineParam.EndPoint = otherUnitPoint;
                    thirdCurve.CurveParam.StartPoint = otherUnitPoint;
                }
                else
                {
                    thirdCurve.CurveParam.EndPoint = otherUnitPoint;
                    thirdLine.LineParam.StartPoint = otherUnitPoint;
                }
                return true;
            }
            return false;
        }

        public static double GetHitWidth(CommonCanvas commonCanvas)
        {
            double hitWidth = 1.0;
            CommonCanvas.Dispatcher.EnsureUIThreadSync(() =>
            {
                hitWidth = commonCanvas.CoOrdinateSys.GetHitWidth();
            });
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            return hitWidth;
        }

        public static bool IsConnectionOnAnotherConnectionOnCorner(CamCanvas camCanvas, UnitPoint unitPoint, ConnectionDataContainer connectionDataContainer)
        {
            if (connectionDataContainer != null && !connectionDataContainer.ConnectionsList.IsNullOrEmpty())
            {
                ConnectionData? connectionData = null;
                foreach (ConnectionData connections in connectionDataContainer.ConnectionsList)
                {
                    if (connections.RequireConnectionLine1().PointInObject(camCanvas, unitPoint) || connections.RequireConnectionLine2().PointInObject(camCanvas, unitPoint))
                    {
                        connectionData = connections;
                        break;
                    }
                }
                if (connectionData == null)
                {
                    return false;
                }
                double hitWidth = GetHitWidth(camCanvas);
                return unitPoint.IsConnected(connectionData.RequireConnectionLine1().LineParam.StartPoint, hitWidth) || unitPoint.IsConnected(connectionData.RequireConnectionLine1().LineParam.EndPoint, hitWidth) || unitPoint.IsConnected(connectionData.RequireConnectionLine2().LineParam.StartPoint, hitWidth) || unitPoint.IsConnected(connectionData.RequireConnectionLine2().LineParam.EndPoint, hitWidth);
            }
            return false;
        }

        public static bool IsvalidConnectionToConnection(CamCanvas camCanvas, CAMShapeTool camShapeTool, CAMShapeTool otherCamShapeTool, LineTool firstLine, LineTool secondLine)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            ArgumentNullException.ThrowIfNull(otherCamShapeTool);
            return AllowMultiCornerConnectingConnection(camCanvas, camShapeTool.CAMShapeParam.ConnectionDataContainer, firstLine, secondLine) && AllowMultiCornerConnectingConnection(camCanvas, otherCamShapeTool.CAMShapeParam.ConnectionDataContainer, firstLine, secondLine);
        }

        public static bool AllowMultiCornerConnectingConnection(CamCanvas camCanvas, ConnectionDataContainer? connectionDataContainer, LineTool firstLine, LineTool secondLine)
        {
            if (connectionDataContainer != null && !connectionDataContainer.ConnectionsList.IsNullOrEmpty())
            {
                ConnectionData? connectionData = null;
                ArgumentNullException.ThrowIfNull(firstLine);
                UnitPoint startPoint = firstLine.LineParam.StartPoint;
                UnitPoint endPoint = firstLine.LineParam.EndPoint;
                ArgumentNullException.ThrowIfNull(secondLine);
                UnitPoint otherStartPoint = secondLine.LineParam.StartPoint;
                UnitPoint otherEndPoint = secondLine.LineParam.EndPoint;
                bool flag = false;
                bool hasCornerData = false;
                bool hasEdgeData = false;
                bool hasMixedData = false;
                double hitWidth = GetHitWidth(camCanvas);
                foreach (ConnectionData connections in connectionDataContainer.ConnectionsList)
                {
                    if ((connections.ConnectionLine1 ?? throw new UnreachableException("ConnectionLine1 has no value.")).PointInObject(camCanvas, startPoint))
                    {
                        connectionData = connections;
                        flag = true;
                        if (startPoint.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || startPoint.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine1.PointInObject(camCanvas, endPoint))
                    {
                        connectionData = connections;
                        flag = true;
                        if (endPoint.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || endPoint.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if ((connections.ConnectionLine2 ?? throw new UnreachableException("ConnectionLine2 has no value.")).PointInObject(camCanvas, startPoint))
                    {
                        connectionData = connections;
                        hasEdgeData = true;
                        if (startPoint.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || startPoint.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine2.PointInObject(camCanvas, endPoint))
                    {
                        connectionData = connections;
                        hasEdgeData = true;
                        if (endPoint.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || endPoint.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine1.PointInObject(camCanvas, otherStartPoint))
                    {
                        connectionData = connections;
                        hasCornerData = true;
                        if (otherStartPoint.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || otherStartPoint.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine1.PointInObject(camCanvas, otherEndPoint))
                    {
                        connectionData = connections;
                        hasCornerData = true;
                        if (otherEndPoint.IsConnected(connections.ConnectionLine1.LineParam.StartPoint, hitWidth) || otherEndPoint.IsConnected(connections.ConnectionLine1.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine2.PointInObject(camCanvas, otherStartPoint))
                    {
                        connectionData = connections;
                        hasMixedData = true;
                        if (otherStartPoint.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || otherStartPoint.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                    if (connections.ConnectionLine2.PointInObject(camCanvas, otherEndPoint))
                    {
                        connectionData = connections;
                        hasMixedData = true;
                        if (otherEndPoint.IsConnected(connections.ConnectionLine2.LineParam.StartPoint, hitWidth) || otherEndPoint.IsConnected(connections.ConnectionLine2.LineParam.EndPoint, hitWidth))
                        {
                            return false;
                        }
                    }
                }
                return connectionData == null || (flag && hasCornerData && (!hasEdgeData || !hasMixedData));
            }
            return true;
        }

        public static void UpdateCommonCutGroupId(CamCanvas camCanvas, CAMShapeTool camShapeTool, CAMShapeTool otherCamShapeTool, CAMShapeTool secondCamShapeTool)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            ArgumentNullException.ThrowIfNull(otherCamShapeTool);
            ArgumentNullException.ThrowIfNull(secondCamShapeTool);
            camShapeTool.CommoncutGroupId = (otherCamShapeTool.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId) ? otherCamShapeTool.CommoncutGroupId : secondCamShapeTool.CommoncutGroupId;
            if (secondCamShapeTool.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId)
            {
                ArgumentNullException.ThrowIfNull(camCanvas);
                (from CAMShapeTool cAMShapeTool in camCanvas.DataModel.ActiveDrawingObjects
                 where cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && (cAMShapeTool.CommoncutGroupId == otherCamShapeTool.CommoncutGroupId || cAMShapeTool.CommoncutGroupId == secondCamShapeTool.CommoncutGroupId)
                 select cAMShapeTool).ToList().ForEach(cAMShapeTool =>
                 {
                     cAMShapeTool.CommoncutGroupId = camShapeTool.CommoncutGroupId;
                 });
            }
        }

        public static bool IsSameCommonCutGroupId(CAMShapeTool camShapeTool, CAMShapeTool otherCamShapeTool)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            ArgumentNullException.ThrowIfNull(otherCamShapeTool);
            return camShapeTool.CommoncutGroupId == otherCamShapeTool.CommoncutGroupId && camShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
        }

        internal static List<CAMShapeTool>? DeletePartConnectionV2(CAMShapeTool part, ConnectionData connection)
        {
            IReadOnlyList<CloseShapeTool>? contours = connection.RemoveConnection(part);
            if (contours is not { Count: >= 2 } || contours[0] is not { } first || contours[1] is not { } second)
            {
                return null;
            }

            CAMShapeTool firstPart = CAMShapeTool.CreateDirectCAMShape(first);
            CAMShapeTool secondPart = CAMShapeTool.CreateDirectCAMShape(second);
            List<ConnectionData> otherConnections = [.. (part.CAMShapeParam.ConnectionDataContainer ?? throw new UnreachableException("ConnectionDataContainer has no value.")).ConnectionsList];
            _ = otherConnections.Remove(connection);
            AssignConnections(firstPart, secondPart, otherConnections);
            List<CAMShapeTool> originalParts = ParticipantsOf(part);
            if (!TryGroupParticipants(originalParts, ref firstPart, ref secondPart))
            {
                return null;
            }
            firstPart.InvalidateOverlayGeometry();
            firstPart.UpdateMeasurementsAndLocation();
            secondPart.InvalidateOverlayGeometry();
            secondPart.UpdateMeasurementsAndLocation();
            EnsureGroupPartFile(firstPart);
            EnsureGroupPartFile(secondPart);
            return [firstPart, secondPart];
        }

        private static bool TryGroupParticipants(List<CAMShapeTool> camShapes, ref CAMShapeTool firstCamShape, ref CAMShapeTool secondCamShape)
        {
            if (camShapes.Count == 0)
            {
                return false;
            }
            List<CAMShapeTool> list = [];
            List<CAMShapeTool> participantCamShapes = [];
            foreach (CAMShapeTool item in camShapes)
            {
                UnitPoint firstUnitPoint = item.CAMShapeParam.RequireClosedShapeOuterLayer().PolylinePoints.First();
                UnitPoint secondUnitPoint = RectangleHelper.RectangleCenterPoint(item.CurrentLocation);
                double num = LineHelper.LineAngleR(firstUnitPoint, secondUnitPoint, 0.0);
                double mMScan = CommonConstants.MMScan;
                UnitPoint unitPoint = HitUtil.LineEndpointFloating(firstUnitPoint, num, mMScan, roundToWhole: false);
                if (!item.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint))
                {
                    unitPoint = HitUtil.LineEndpointFloating(firstUnitPoint, num + Math.PI, mMScan, roundToWhole: false);
                }
                if (firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint))
                {
                    MergeParts(firstCamShape, item);
                    list.Add(item);
                }
                else
                {
                    MergeParts(secondCamShape, item);
                    participantCamShapes.Add(item);
                }
            }
            if (!list.IsNullOrEmpty() && !participantCamShapes.IsNullOrEmpty())
            {
                if (firstCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    CloseShapeTool closedShapeOuterLayer = list[0].CAMShapeParam.RequireClosedShapeOuterLayer();
                    CloseShapeTool otherClosedShapeOuterLayer = firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    closedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange([.. otherClosedShapeOuterLayer.CloseShapeParam.DrawingObjects]);
                    firstCamShape = list[0];
                }
                else
                {
                    firstCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Last().ParticipantCamShapes = list;
                }
                if (secondCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    CloseShapeTool secondClosedShapeOuterLayer = participantCamShapes[0].CAMShapeParam.RequireClosedShapeOuterLayer();
                    CloseShapeTool thirdClosedShapeOuterLayer = secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                    secondClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    secondClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange([.. thirdClosedShapeOuterLayer.CloseShapeParam.DrawingObjects]);
                    secondCamShape = participantCamShapes[0];
                }
                else
                {
                    secondCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Last().ParticipantCamShapes = participantCamShapes;
                }
                return true;
            }
            return false;
        }

        private static void EnsureGroupPartFile(CAMShapeTool camShape)
        {
            if (camShape.Data == null)
            {
                string fileName = ApplicationExtensions.GetUniqueGroupPartFileName();
                camShape.Data = fileName;
                _ = new CCAImportExport().Save([camShape], fileName);
            }
        }

        private static void AssignConnections(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, List<ConnectionData> connectionDatas)
        {
            foreach (ConnectionData item in connectionDatas)
            {
                UnitPoint unitPoint = LineHelper.LineMidpointWhole(item.RequireConnectionLine1().LineParam.StartPoint, item.RequireConnectionLine1().LineParam.EndPoint);
                if (firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOn(unitPoint, isAllPoints: true))
                {
                    if (firstCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        firstCamShape.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer();
                    }
                    firstCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(item);
                }
                else
                {
                    if (secondCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        secondCamShape.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer();
                    }
                    secondCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(item);
                }
            }
        }

        private static void MergeParts(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape)
        {
            firstCamShape.CAMShapeParam.ClosedShapeInnerObjects.AddRange(secondCamShape.CAMShapeParam.ClosedShapeInnerObjects);
            firstCamShape.CAMShapeParam.MarkingShapes.AddRange(secondCamShape.CAMShapeParam.MarkingShapes);
            firstCamShape.CAMShapeParam.OpenShapes.AddRange(secondCamShape.CAMShapeParam.OpenShapes);
            firstCamShape.CAMShapeParam.CommonCutObjects.AddRange(secondCamShape.CAMShapeParam.CommonCutObjects);
            firstCamShape.DrawingFillColor = secondCamShape.DrawingFillColor;
        }

        private static List<CAMShapeTool> ParticipantsOf(CAMShapeTool camShape)
        {
            return (camShape.CAMShapeParam.ConnectionDataContainer ?? throw new UnreachableException("ConnectionDataContainer has no value.")).RequireParticipantCamShapes();
        }

    }
}
