using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal abstract class ConnectionStrategy(ConnectionStrategyInput input)
    {

        private static int lastConnectionIndex;

        protected ConnectionStrategyInput ConnectionStrategyInput { get; set; } = input;

        public static CAMShapeTool? PerformConnection(CamCanvas canvas, CAMShapeTool firstShape, CAMShapeTool secondShape, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double lineOffset, IReadOnlyList<CAMShapeTool>? addedCamShapes = null)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            ArgumentNullException.ThrowIfNull(firstShape);
            ArgumentNullException.ThrowIfNull(secondShape);
            if (firstShape.CAMShapeParam?.ClosedShapeOuterLayer is not { } || secondShape.CAMShapeParam?.ClosedShapeOuterLayer is not { })
            {
                return null;
            }

            ConnectingResult firstResult = FindConnectingPoint(canvas, firstUnitPoint, firstShape);
            ConnectingResult secondResult = FindConnectingPoint(canvas, secondUnitPoint, secondShape);
            ConnectionStrategyInput connectionStrategyInput = new()
            {
                ConnectionIndex = ++lastConnectionIndex,
                CamShape1 = firstShape,
                CamShape2 = secondShape,
                Point1 = firstUnitPoint,
                Point2 = secondUnitPoint,
                ConnectingResult1 = firstResult,
                ConnectingResult2 = secondResult,
                LineOffset = lineOffset,
                CamCanvas = canvas,
                AddedCamShapes = addedCamShapes
            };
            return Connect(connectionStrategyInput);
        }

        public static CAMShapeTool? CreateValidShape(CAMShapeTool firstShape, CAMShapeTool secondShape, CAMShapeTool mergedShape)
        {
            ArgumentNullException.ThrowIfNull(firstShape);
            List<CloseShapeTool> innerShapes = [.. firstShape.CAMShapeParam.ClosedShapeInnerObjects];
            ArgumentNullException.ThrowIfNull(secondShape);
            innerShapes.AddRange([.. secondShape.CAMShapeParam.ClosedShapeInnerObjects]);
            List<CloseShapeTool> markingShapes = [.. firstShape.CAMShapeParam.MarkingShapes];
            markingShapes.AddRange([.. secondShape.CAMShapeParam.MarkingShapes]);
            List<CloseShapeTool> openShapes = [.. firstShape.CAMShapeParam.OpenShapes];
            openShapes.AddRange([.. secondShape.CAMShapeParam.OpenShapes]);
            List<IDrawObject> commonCutObjects = [.. firstShape.CAMShapeParam.CommonCutObjects];
            commonCutObjects.AddRange([.. secondShape.CAMShapeParam.CommonCutObjects]);
            ArgumentNullException.ThrowIfNull(mergedShape);
            List<IDrawObject> drawingObjects = mergedShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(drawingObjects);
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            closeShapes.AddRange(innerShapes);
            CAMShapeTool? result = CAMShapeTool.CreateCAMShape(closeShapes, markingShapes, openShapes, commonCutObjects);
            if (result == null)
            {
                return null;
            }
            result.UniqueID = IDrawObject.GenerateNewID("UID");
            result.DrawingFillColor = firstShape.DrawingFillColor;
            result.CAMShapeParam.ConnectionDataContainer = mergedShape.CAMShapeParam.ConnectionDataContainer;
            return result;
        }

        private static CAMShapeTool? Connect(ConnectionStrategyInput connectionStrategyInput)
        {
            bool isFirstCorner = connectionStrategyInput.ConnectingResult1.IsClickedOnSPorEP;
            bool isSecondCorner = connectionStrategyInput.ConnectingResult2.IsClickedOnSPorEP;
            double hitWidth = GetHitWidth(connectionStrategyInput.CamCanvas);
            ConnectionStrategy connectionStrategy;
            if (isFirstCorner && isSecondCorner)
            {
                CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput = new(connectionStrategyInput);
                cornerToCornerConnectionStrategyInput.CornerConnectingPoint1 = FindCornerPoint(cornerToCornerConnectionStrategyInput.Point1, hitWidth, cornerToCornerConnectionStrategyInput.ConnectingResult1);
                cornerToCornerConnectionStrategyInput.CornerConnectingPoint2 = FindCornerPoint(cornerToCornerConnectionStrategyInput.Point2, hitWidth, cornerToCornerConnectionStrategyInput.ConnectingResult2);
                connectionStrategy = new CornerToCornerConnection(cornerToCornerConnectionStrategyInput);
            }
            else if (isFirstCorner)
            {
                CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput = new(connectionStrategyInput);
                cornerToEdgeConnectionStrategyInput.CornerConnectingPoint1 = FindCornerPoint(cornerToEdgeConnectionStrategyInput.Point1, hitWidth, cornerToEdgeConnectionStrategyInput.ConnectingResult1);
                connectionStrategy = new CornerToEdgeConnection(cornerToEdgeConnectionStrategyInput);
            }
            else
            {
                connectionStrategy = new EdgeToEdgeConnection(connectionStrategyInput);
            }
            bool connected = connectionStrategy.TryConnect(out CAMShapeTool? resultCamshape);
            ConnectionData? connection = resultCamshape?.CAMShapeParam.ConnectionDataContainer?.ConnectionsList.LastOrDefault();
            return connected && connection != null && IsPlausibleConnection(connection) ? resultCamshape : null;
        }

        protected abstract bool TryConnect(out CAMShapeTool? resultCamshape);

        private static bool IsPlausibleConnection(ConnectionData connectionData)
        {
            UnitPoint outerStart = connectionData.RequireConnectionLine1().LineParam.StartPoint;
            UnitPoint outerEnd = connectionData.RequireConnectionLine2().LineParam.EndPoint;
            LineTool outerLine = LineTool.GetLine(new LineParameter(outerStart, outerEnd));
            RectangleF outerBounds = outerLine.GetRectangle();
            double margin = CommonConstants.MMScan;
            outerBounds.Inflate(margin, margin);
            UnitPoint innerStart = connectionData.RequireConnectionLine1().LineParam.EndPoint;
            UnitPoint innerEnd = connectionData.RequireConnectionLine2().LineParam.StartPoint;
            LineTool innerLine = LineTool.GetLine(new LineParameter(innerStart, innerEnd));
            RectangleF innerBounds = innerLine.GetRectangle();
            innerBounds.Inflate(margin, margin);
            List<IDrawObject> removed = [.. connectionData.ShapeData1.RequireRemovedObjects()];
            if (!removed.IsNullOrEmpty())
            {
                foreach (IDrawObject edge in removed)
                {
                    RectangleF bounds = edge.GetRectangle();
                    if (!outerBounds.IntersectsWith(bounds) && !outerBounds.Contains(bounds) && !innerBounds.IntersectsWith(bounds) && !innerBounds.Contains(bounds))
                    {
                        return false;
                    }
                }
            }
            List<IDrawObject> otherRemoved = [.. connectionData.ShapeData2.RequireRemovedObjects()];
            if (!otherRemoved.IsNullOrEmpty())
            {
                foreach (IDrawObject edge in otherRemoved)
                {
                    RectangleF bounds = edge.GetRectangle();
                    if (!outerBounds.IntersectsWith(bounds) && !outerBounds.Contains(bounds) && !innerBounds.IntersectsWith(bounds) && !innerBounds.Contains(bounds))
                    {
                        return false;
                    }
                }
            }
            LineTool connectionLine = connectionData.RequireConnectionLine1();
            LineTool otherConnectionLine = connectionData.RequireConnectionLine2();
            double gap = PointHelper.Distance(connectionLine.LineParam.StartPoint, otherConnectionLine.LineParam.EndPoint);
            double otherGap = PointHelper.Distance(connectionLine.LineParam.EndPoint, otherConnectionLine.LineParam.StartPoint);
            if (gap > otherGap)
            {
                gap = otherGap;
            }
            double maxLength = Math.PI * gap * 180.0 / 360.0;
            removed = connectionData.ShapeData1.RequireRemovedObjects();
            if (!removed.IsNullOrEmpty())
            {
                double length = Utils.CalculatePerimeter(removed, CommonEnums.EOperationMode.Cutting);
                if (length > maxLength)
                {
                    return false;
                }
            }
            otherRemoved = connectionData.ShapeData2.RequireRemovedObjects();
            if (!otherRemoved.IsNullOrEmpty())
            {
                double length = Utils.CalculatePerimeter(otherRemoved, CommonEnums.EOperationMode.Cutting);
                if (length > maxLength)
                {
                    return false;
                }
            }
            return true;
        }

        private static ConnectingResult FindConnectingPoint(CamCanvas camCanvas, UnitPoint unitPoint, CAMShapeTool camShape)
        {
            ConnectingResult initial = new()
            {
                IsClickedOnSPorEP = false,
                ObjectIndex = -1,
                OuterCloseShapeDrawObjects = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects
            };
            ConnectingResult result = initial;
            List<IDrawObject> edges = [.. camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            if (edges.Count == 1 && edges[0] is EllipseTool ellipse)
            {
                edges = [.. EllipseHelper.ConvertEllipseToLines(ellipse).Cast<IDrawObject>()];
                if (edges.Count != 0)
                {
                    List<IDrawObject> outerCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(edges, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                    result.OuterCloseShapeDrawObjects = outerCloseShapeDrawObjects;
                }
            }
            try
            {
                CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint))
                {
                    return result;
                }
                double hitWidth = GetHitWidth(camCanvas);
                if (hitWidth > 3.0)
                {
                    hitWidth = 3.0;
                }
                CloseShapeTool closeShapeTool = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloneWithSameId();
                List<IDrawObject> drawObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                int objectIndex = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint, hitWidth);
                if (objectIndex == -1)
                {
                    return result;
                }
                if (drawObjects.Count == 1 && drawObjects[0] is EllipseTool pickedEllipse)
                {
                    drawObjects = [.. EllipseHelper.ConvertEllipseToLines(pickedEllipse).Cast<IDrawObject>()];
                    if (drawObjects.Count != 0)
                    {
                        drawObjects = result.OuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                        int index = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint, hitWidth);
                        objectIndex = index;
                    }
                }
                else
                {
                    List<IDrawObject> arranged = ShapeHelper.ArrangeShapesInContinuousOrder(drawObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(arranged);
                    int index = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint, hitWidth);
                    objectIndex = index;
                    result.OuterCloseShapeDrawObjects = arranged;
                }
                objectIndex = SnapToGeneratedSegment(closeShapeTool, objectIndex, unitPoint, hitWidth);
                IDrawObject drawObject = drawObjects[objectIndex];
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    ConnectingResult generated = new()
                    {
                        IsClickedOnSPorEP = true,
                        ObjectIndex = objectIndex,
                        OuterCloseShapeDrawObjects = drawObjects
                    };
                    result = generated;
                }
                else
                {
                    UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                    UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                    bool isClickedOnSPorEP = false;
                    if (startPoint.IsConnected(unitPoint, hitWidth))
                    {
                        int previousIndex = ShapeHelper.GetPreviousIndex(objectIndex, drawObjects.Count);
                        IDrawObject previous = drawObjects[previousIndex];
                        if (ShapeHelper.GetEndPoint(previous).IsConnected(endPoint))
                        {
                            IDrawObject previousClone = drawObjects[previousIndex].CloneDrawingObjectWithSameId();
                            IDrawObject currentClone = drawObject.CloneDrawingObjectWithSameId();
                            if (previousClone is LineTool previousLine && currentClone is LineTool currentLine && LineHelper.FindApparentIntersectPoint(currentLine, previousLine, requireOnFirst: true, requireOnSecond: true).IsNaN)
                            {
                                result.IsClickedOnSPorEP = false;
                                return result;
                            }
                            if ((previousClone is CurveTool && currentClone is LineTool) || (currentClone is CurveTool && previousClone is LineTool))
                            {
                                result.IsClickedOnSPorEP = false;
                                return result;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    else if (endPoint.IsConnected(unitPoint, hitWidth))
                    {
                        int nextIndex = ShapeHelper.GetNextIndex(objectIndex, drawObjects.Count);
                        IDrawObject next = drawObjects[nextIndex];
                        if (ShapeHelper.GetStartPoint(next).IsConnected(endPoint, hitWidth))
                        {
                            IDrawObject nextClone = drawObjects[nextIndex].CloneDrawingObjectWithSameId();
                            IDrawObject currentClone = drawObject.CloneDrawingObjectWithSameId();
                            if (currentClone is LineTool currentLine && nextClone is LineTool nextLine && LineHelper.FindApparentIntersectPoint(nextLine, currentLine, requireOnFirst: true, requireOnSecond: true).IsNaN)
                            {
                                result.IsClickedOnSPorEP = false;
                                return result;
                            }
                            if ((currentClone is CurveTool && nextClone is LineTool) || (nextClone is CurveTool && currentClone is LineTool))
                            {
                                result.IsClickedOnSPorEP = false;
                                return result;
                            }
                            if (currentClone is CurveTool outgoing && nextClone is CurveTool incoming && !IntersectionHelper.CurveCurveIntersectionOrConnected(outgoing.CurveParam, incoming.CurveParam))
                            {
                                result.IsClickedOnSPorEP = false;
                                result.ObjectIndex = objectIndex;
                                return result;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    ConnectingResult picked = new()
                    {
                        IsClickedOnSPorEP = isClickedOnSPorEP,
                        ObjectIndex = objectIndex,
                        OuterCloseShapeDrawObjects = drawObjects
                    };
                    result = picked;
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return result;
        }

        private static int SnapToGeneratedSegment(CloseShapeTool closeShape, int objectIndex, UnitPoint unitPoint, double hitWidth)
        {
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            IDrawObject current = drawingObjects[objectIndex];
            if (IsGeneratedCurve(current))
            {
                return objectIndex;
            }
            int previousIndex = (objectIndex == 0) ? (drawingObjects.Count - 1) : (objectIndex - 1);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(current);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(current);
            double startDistance = PointHelper.Distance(startPoint, unitPoint);
            double endDistance = PointHelper.Distance(endPoint, unitPoint);
            bool isAtEndpoint = false;
            if (startPoint.IsConnected(unitPoint, hitWidth))
            {
                isAtEndpoint = true;
            }
            else if (!isAtEndpoint && endPoint.IsConnected(unitPoint, hitWidth))
            {
                isAtEndpoint = true;
            }
            if (!isAtEndpoint)
            {
                return objectIndex;
            }
            if (startDistance < endDistance)
            {
                IDrawObject previous = drawingObjects[previousIndex];
                _ = IsGeneratedCurve(previous);
                return previousIndex;
            }
            int nextIndex = ShapeHelper.GetNextIndex(objectIndex, drawingObjects.Count);
            IDrawObject next = drawingObjects[nextIndex];
            return IsGeneratedCurve(next) ? nextIndex : objectIndex;
        }

        private static bool IsGeneratedCurve(IDrawObject drawObject)
        {
            return drawObject.ShapeParam.IsGeneratedObject() && (drawObject is CurveTool || drawObject is ArcTool);
        }

        private static UnitPoint FindCornerPoint(UnitPoint unitPoint, double hitWidth, ConnectingResult connectingResult)
        {
            int objectIndex = connectingResult.ObjectIndex;
            if (objectIndex.Equals(-1))
            {
                return UnitPoint.Empty;
            }
            if (connectingResult.OuterCloseShapeDrawObjects.Count == 0)
            {
                return UnitPoint.Empty;
            }
            List<IDrawObject> outerCloseShapeDrawObjects = connectingResult.OuterCloseShapeDrawObjects;
            IDrawObject drawObject = outerCloseShapeDrawObjects[objectIndex];
            IDrawObject? before = null;
            IDrawObject? after = null;
            if (drawObject.ShapeParam.IsGeneratedObject())
            {
                int previousIndex = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                if (previousIndex < 0)
                {
                    return UnitPoint.Empty;
                }
                int nextIndex = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                if (nextIndex < 0)
                {
                    return UnitPoint.Empty;
                }
                before = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
                after = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
            }
            else
            {
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                if (startPoint.IsConnected(unitPoint, hitWidth))
                {
                    int previousIndex = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    if (previousIndex < 0)
                    {
                        return UnitPoint.Empty;
                    }
                    IDrawObject previous = outerCloseShapeDrawObjects[previousIndex];
                    if (ShapeHelper.GetEndPoint(previous).IsConnected(endPoint))
                    {
                        before = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
                        after = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                else
                {
                    if (!endPoint.IsConnected(unitPoint, hitWidth))
                    {
                        return UnitPoint.Empty;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    IDrawObject next = outerCloseShapeDrawObjects[nextIndex];
                    if (ShapeHelper.GetStartPoint(next).IsConnected(endPoint, CommonConstants.MeetTolerance))
                    {
                        after = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
                        before = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
            }
            return (before, after) switch
            {
                (LineTool first, LineTool second) => ExtendObjectForLineLine(first, second),
                (CurveTool curve, LineTool line) => ExtendObjectForCurveLine(curve, line),
                (LineTool line, CurveTool curve) => ExtendObjectForLineCurve(line, curve),
                _ => UnitPoint.Empty
            };
        }

        protected static CAMShapeTool? CreateLightCamShape(IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return drawObjects.Count == 0
                ? null
                : CAMShapeTool.CreateCAMShape([
                    CloseShapeTool.CreateCloseShapeFromShapes([.. drawObjects])
                        ?? throw new InvalidOperationException("A connection must contain drawing objects.")
                ], null, null);
        }

        protected bool IsValidConnectionData(ConnectionData connectionData, CAMShapeTool firstShape, CAMShapeTool secondShape)
        {
            ArgumentNullException.ThrowIfNull(connectionData);
            LineTool? connectionLine = connectionData.ConnectionLine1;
            LineTool? otherConnectionLine = connectionData.ConnectionLine2;
            if (connectionLine != null && otherConnectionLine != null)
            {
                ArgumentNullException.ThrowIfNull(firstShape);
                if (firstShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count > 1)
                {
                    List<IDrawObject> firstEdges = [.. firstShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                    if (connectionData.ShapeData1.EffectiveObject1 != null)
                    {
                        _ = firstEdges.RemoveAll(edge => edge.Id == connectionData.ShapeData1.EffectiveObject1.Id);
                    }
                    if (connectionData.ShapeData1.EffectiveObject2 != null)
                    {
                        _ = firstEdges.RemoveAll(edge => edge.Id == connectionData.ShapeData1.EffectiveObject2.Id);
                    }
                    if (IsLineIntersecting(firstEdges, connectionLine.LineParam) || IsLineIntersecting(firstEdges, otherConnectionLine.LineParam))
                    {
                        return false;
                    }
                }
                ArgumentNullException.ThrowIfNull(secondShape);
                if (secondShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count > 1)
                {
                    List<IDrawObject> secondEdges = [.. secondShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                    if (connectionData.ShapeData2.EffectiveObject1 != null)
                    {
                        _ = secondEdges.RemoveAll(edge => edge.Id == connectionData.ShapeData2.EffectiveObject1.Id);
                    }
                    if (connectionData.ShapeData2.EffectiveObject2 != null)
                    {
                        _ = secondEdges.RemoveAll(edge => edge.Id == connectionData.ShapeData2.EffectiveObject2.Id);
                    }
                    if (IsLineIntersecting(secondEdges, connectionLine.LineParam) || IsLineIntersecting(secondEdges, otherConnectionLine.LineParam))
                    {
                        return false;
                    }
                }
                List<IDrawObject> innerEdges = [.. firstShape.CAMShapeParam.ClosedShapeInnerObjects.SelectMany(inner => inner.CloseShapeParam.DrawingObjects)];
                innerEdges.AddRange([.. secondShape.CAMShapeParam.ClosedShapeInnerObjects.SelectMany(inner => inner.CloseShapeParam.DrawingObjects)]);
                if (!IsLineIntersecting(innerEdges, connectionLine.LineParam) && !IsLineIntersecting(innerEdges, otherConnectionLine.LineParam))
                {
                    List<CAMShapeTool> camShapes = [.. ConnectionStrategyInput.CamCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()];
                    RemoveParticipantShapes(camShapes, firstShape);
                    RemoveParticipantShapes(camShapes, secondShape);
                    foreach (CAMShapeTool addedPart in ConnectionStrategyInput.AddedCamShapes ?? [])
                    {
                        RemoveParticipantShapes(camShapes, addedPart);
                    }
                    int i = 0;
                    while (true)
                    {
                        if (i < camShapes.Count)
                        {
                            List<IDrawObject> drawingObjects = camShapes[i].CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                            if (IsLineIntersecting(drawingObjects, connectionLine.LineParam) || IsLineIntersecting(drawingObjects, otherConnectionLine.LineParam))
                            {
                                break;
                            }
                            i++;
                            continue;
                        }
                        return true;
                    }
                    return false;
                }
                return false;
            }
            return false;
        }

        /// <summary>
        /// Gives the merged shape the connection history of both parts and records the new connection.
        /// </summary>
        protected static void AttachConnectionData(CAMShapeTool merged, ConnectionData connection, CAMShapeTool first, CAMShapeTool second, int connectionIndex)
        {
            ConnectionDataContainer? firstHistory = first.CAMShapeParam.ConnectionDataContainer;
            ConnectionDataContainer? secondHistory = second.CAMShapeParam.ConnectionDataContainer;
            if (!firstHistory.IsNullOrEmpty())
            {
                merged.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. firstHistory.ConnectionsList]);
            }
            if (!secondHistory.IsNullOrEmpty())
            {
                if (merged.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    merged.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. secondHistory.ConnectionsList]);
                }
                else
                {
                    merged.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. secondHistory.ConnectionsList]);
                }
            }
            connection.ConnectionIndex = connectionIndex;
            AddParticipants(connection, first);
            AddParticipants(connection, second);
            if (merged.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                merged.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([connection]);
            }
            else
            {
                merged.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connection);
            }
        }

        private static void AddParticipants(ConnectionData connection, CAMShapeTool part)
        {
            ConnectionDataContainer? history = part.CAMShapeParam.ConnectionDataContainer;
            if (history.IsNullOrEmpty())
            {
                connection.ParticipantCamShapes.Add(part);
            }
            else if (history.ConnectionsList.LastOrDefault() is { } last)
            {
                connection.ParticipantCamShapes.AddRange(last.ParticipantCamShapes);
            }
        }

        private static bool IsLineIntersecting(IEnumerable<IDrawObject> drawingObjects, LineParameter lineParameter)
        {
            foreach (IDrawObject edge in drawingObjects)
            {
                CollisionStatus.IntersectionStatus status = edge switch
                {
                    { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } =>
                        ShapeIntersectionHelper.LineCurveIntersection(lineParameter, curve, CommonConstants.IntersectionTestTolerance).Intersection,
                    { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } =>
                        ShapeIntersectionHelper.LineLineIntersection(line, lineParameter, CommonConstants.LineIntersectionTestTolerance).Intersection,
                    { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle } =>
                        ShapeIntersectionHelper.LineCircleIntersection(lineParameter, circle, CommonConstants.IntersectionTestTolerance).Intersection,
                    { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc } =>
                        ShapeIntersectionHelper.LineCurveIntersection(lineParameter, arc.GetCurveParameter(), CommonConstants.IntersectionTestTolerance).Intersection,
                    PolyLineTool { ObjectType: CommonEnums.EShape.PolyLine } polyline =>
                        IntersectPolyline(polyline.PolyLineParam.PolylinePoints, lineParameter),
                    _ => IntersectPolyline(edge.GetPolylinePoints(isAllPoints: true), lineParameter)
                };
                if (status == CollisionStatus.IntersectionStatus.Intersection)
                {
                    return true;
                }
            }
            return false;
        }

        private static CollisionStatus.IntersectionStatus IntersectPolyline(IReadOnlyList<UnitPoint> points, LineParameter line)
        {
            for (int index = 1; index < points.Count; index++)
            {
                LineParameter segment = new(points[index - 1], points[index]);
                if (ShapeIntersectionHelper.LineLineIntersection(segment, line, CommonConstants.LineIntersectionTestTolerance).Intersection
                    == CollisionStatus.IntersectionStatus.Intersection)
                {
                    return CollisionStatus.IntersectionStatus.Intersection;
                }
            }
            return CollisionStatus.IntersectionStatus.NoIntersection;
        }

        private static void RemoveParticipantShapes(List<CAMShapeTool> camShapes, CAMShapeTool camShape)
        {
            if (camShapes.Contains(camShape))
            {
                _ = camShapes.Remove(camShape);
            }
            else if (!camShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camShape.CAMShapeParam.ConnectionDataContainer.RequireParticipantCamShapes().ForEach(item =>
                {
                    _ = camShapes.Remove(item);
                });
            }
        }

        protected IReadOnlyList<PossibleConnectionObject> FindIntersectionsOnShapes(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint,
            IReadOnlyList<IDrawObject> firstDrawObjects, IReadOnlyList<IDrawObject> secondDrawObjects)
        {
            ArgumentNullException.ThrowIfNull(firstDrawObjects);
            ArgumentNullException.ThrowIfNull(secondDrawObjects);
            double hitWidth = GetHitWidth();
            LineParameter line = new(firstUnitPoint, secondUnitPoint);
            PossibleConnectionObject? first = FindClosestIntersection(firstDrawObjects, line, secondUnitPoint, hitWidth);
            if (first == null)
            {
                return [];
            }

            PossibleConnectionObject? second = FindClosestIntersection(secondDrawObjects, line, first.IntersectingPoint, hitWidth);
            return second == null ? [] : [first, second];
        }

        private static PossibleConnectionObject? FindClosestIntersection(
            IReadOnlyList<IDrawObject> drawing, LineParameter line, UnitPoint near, double hitWidth)
        {
            PossibleConnectionObject? closest = null;
            double closestDistance = double.PositiveInfinity;
            foreach (IDrawObject edge in drawing)
            {
                foreach (UnitPoint hit in GetIntersectingPoint(edge, line))
                {
                    if (!ShapeHelper.IsPointOnGeometry(edge, hit, hitWidth))
                    {
                        continue;
                    }

                    double distance = PointHelper.Distance(near.XWhole, near.YWhole, hit.XWhole, hit.YWhole, isRounded: true);
                    if (closest == null || distance.CompareTo(closestDistance) < 0)
                    {
                        closest = new PossibleConnectionObject(edge, hit);
                        closestDistance = distance;
                    }
                }
            }
            return closest;
        }

        protected static IReadOnlyList<UnitPoint> GetIntersectingPoint(IDrawObject drawObject, LineParameter lineParam)
        {
            return ConnectPartCommandHelper.FindBoundaryIntersections(drawObject, lineParam);
        }

        protected static double GetHitWidth(CommonCanvas canvas)
        {
            double hitWidth = 1.0;
            CommonCanvas.Dispatcher.EnsureUIThreadSync(() =>
            {
                hitWidth = canvas.CoOrdinateSys.GetHitWidth();
            });
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            return hitWidth;
        }

        protected double GetHitWidth()
        {
            return GetHitWidth(ConnectionStrategyInput.CamCanvas);
        }

        protected static IList<IDrawObject>? GetEffectingAndCornerShapes(ConnectingResult connectingResult, UnitPoint unitPoint, double hitWidth)
        {
            ArgumentNullException.ThrowIfNull(connectingResult);
            int objectIndex = connectingResult.ObjectIndex;
            if (objectIndex.Equals(-1))
            {
                return null;
            }
            if (connectingResult.OuterCloseShapeDrawObjects.Count == 0)
            {
                return null;
            }
            List<IDrawObject> outerCloseShapeDrawObjects = connectingResult.OuterCloseShapeDrawObjects;
            IDrawObject drawObject = outerCloseShapeDrawObjects[objectIndex];
            List<IDrawObject>? result = null;
            if (drawObject.ShapeParam.IsGeneratedObject())
            {
                int previousIndex = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                if (previousIndex < 0)
                {
                    return null;
                }
                int nextIndex = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                if (nextIndex < 0)
                {
                    return null;
                }
                IDrawObject before = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
                IDrawObject after = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
                if (before != null && after != null)
                {
                    List<IDrawObject> neighbours = [before, after];
                    result = neighbours;
                }
            }
            else
            {
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                IDrawObject? first = null;
                IDrawObject? second = null;
                if (startPoint.IsConnected(unitPoint, hitWidth))
                {
                    int previousIndex = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    if (previousIndex < 0)
                    {
                        return null;
                    }
                    IDrawObject previous = outerCloseShapeDrawObjects[previousIndex];
                    if (ShapeHelper.GetEndPoint(previous).IsConnected(endPoint, hitWidth))
                    {
                        first = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
                        second = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                else
                {
                    if (!endPoint.IsConnected(unitPoint, hitWidth))
                    {
                        return null;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    IDrawObject next = outerCloseShapeDrawObjects[nextIndex];
                    if (ShapeHelper.GetStartPoint(next).IsConnected(endPoint, hitWidth))
                    {
                        second = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
                        first = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                if (first != null && second != null)
                {
                    List<IDrawObject> corner = [first, second];
                    result = corner;
                }
            }
            return result;
        }

        protected static UnitPoint ExtendObjectForLineLine(LineTool firstLine, LineTool secondLine, bool trim = true)
        {
            if (secondLine != null && firstLine != null)
            {
                LineParameter firstParam = firstLine.LineParam;
                LineParameter secondParam = secondLine.LineParam;
                UnitPoint otherIntersection = LineHelper.FindApparentIntersectPoint(secondLine, firstLine, requireOnFirst: true, requireOnSecond: true);
                if (otherIntersection.IsNaN)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = otherIntersection;
                if (trim)
                {
                    firstParam.EndPoint = otherIntersection;
                    secondParam.StartPoint = otherIntersection;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected static UnitPoint ExtendObjectForLineCurve(LineTool line, CurveTool curve, bool trim = true)
        {
            UnitPoint intersection = UnitPoint.Empty;
            UnitPoint otherIntersection = UnitPoint.Empty;
            if (line != null && curve != null)
            {
                if (IntersectionHelper.CurveLineIntersection(curve, line, ref intersection, ref otherIntersection, nearLineEnd: false) == 0)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = intersection;
                CurveParameter curveParameter = curve.CurveParam;
                LineParameter lineParameter = line.LineParam;
                if (trim)
                {
                    curveParameter.StartPoint = intersection;
                    lineParameter.EndPoint = intersection;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected static UnitPoint ExtendObjectForCurveLine(CurveTool curve, LineTool line, bool trim = true)
        {
            UnitPoint intersection = UnitPoint.Empty;
            UnitPoint otherIntersection = UnitPoint.Empty;
            if (curve != null && line != null)
            {
                if (IntersectionHelper.CurveLineIntersection(curve, line, ref intersection, ref otherIntersection, nearLineEnd: false) == 0)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = intersection;
                CurveParameter curveParameter = curve.CurveParam;
                LineParameter lineParameter = line.LineParam;
                if (trim)
                {
                    curveParameter.EndPoint = intersection;
                    lineParameter.StartPoint = intersection;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected static bool IsPossibleValidCornerConnectionBetween(IList<IDrawObject> drawObjects)
        {
            IDrawObject first = drawObjects.First();
            IDrawObject last = drawObjects.Last();
            UnitPoint intersection;
            if (first is LineTool firstLine && last is LineTool lastLine)
            {
                intersection = ExtendObjectForLineLine(firstLine, lastLine, trim: false);
                if (intersection == UnitPoint.Null)
                {
                    return false;
                }
            }
            else if (first is CurveTool firstCurve && last is LineTool otherLastLine)
            {
                intersection = ExtendObjectForCurveLine(firstCurve, otherLastLine, trim: false);
                if (intersection == UnitPoint.Null)
                {
                    return false;
                }
            }
            else if (last is CurveTool lastCurve && first is LineTool otherFirstLine)
            {
                intersection = ExtendObjectForLineCurve(otherFirstLine, lastCurve, trim: false);
                if (intersection == UnitPoint.Null)
                {
                    return false;
                }
            }
            return true;
        }

        protected static double GetRoundedSweepAngle(double sweepAngle)
        {
            return sweepAngle.RoundToSmallPrecision() % 360.0;
        }

        internal static void UpdateMeetingPoints(ShapeData shape, Meet meeting, IDrawObject previousEdge, IDrawObject nextEdge)
        {
            if (previousEdge is LineTool previousLine)
            {
                meeting.MeetingPoint1 = previousLine.LineParam.EndPoint;
            }
            else if (previousEdge is CurveTool previousCurve)
            {
                meeting.MeetingPoint1 = previousCurve.CurveParam.EndPoint;
                shape.EffectiveObject1 = previousCurve;
            }

            if (nextEdge is LineTool nextLine)
            {
                meeting.MeetingPoint2 = nextLine.LineParam.StartPoint;
            }
            else if (nextEdge is CurveTool nextCurve)
            {
                meeting.MeetingPoint2 = nextCurve.CurveParam.StartPoint;
                shape.EffectiveObject2 = nextCurve;
            }
        }

        internal static void RemoveDegenerateEdges(List<IDrawObject> edges)
        {
            _ = edges.RemoveAll(edge => edges.FirstOrDefault(candidate => candidate is LineTool line &&
                line.LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(edge.Id, StringComparison.Ordinal) ?? false);
            _ = edges.RemoveAll(edge => edges.FirstOrDefault(candidate => candidate is CurveTool curve &&
                GetRoundedSweepAngle(curve.CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(edge.Id, StringComparison.Ordinal) ?? false);
        }

        protected static IReadOnlyList<LineTool>? CreateConnectionLines(LineTool line, IDrawObject firstDrawObject, IDrawObject secondDrawObject, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            ArgumentNullException.ThrowIfNull(line);
            LineParameter lineToConnect = ConnectPartCommandHelper.GetLineToConnect(firstDrawObject, secondDrawObject, line.LineParam, firstUnitPoint, secondUnitPoint);
            if (!lineToConnect.StartPoint.IsEmpty && !lineToConnect.EndPoint.IsEmpty)
            {
                LineTool item = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineToConnect);
                List<LineTool> list = [item];
                return list;
            }
            return null;
        }

    }
}
