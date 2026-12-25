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
    internal abstract class IConnectionStrategy(ConnectionStrategyInput connectionStrategyInput1)
    {

        private static int int_0;

        protected ConnectionStrategyInput ConnectionStrategyInput { get; set; } = connectionStrategyInput1;

        public static CAMShapeTool? PerformConnection(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double lineOffset, IReadOnlyList<CAMShapeTool>? addedCamShapes = null)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            if (camshapeTool0.CAMShapeParam?.ClosedShapeOuterLayer is not { } || camshapeTool1.CAMShapeParam?.ClosedShapeOuterLayer is not { })
            {
                return null;
            }

            ConnectingResult connectingResult = Smethod2(wpfcamCanvas0, firstUnitPoint, camshapeTool0);
            ConnectingResult connectingResult2 = Smethod2(wpfcamCanvas0, secondUnitPoint, camshapeTool1);
            ConnectionStrategyInput connectionStrategyInput = new()
            {
                ConnectionIndex = ++int_0,
                CamShape1 = camshapeTool0,
                CamShape2 = camshapeTool1,
                Point1 = firstUnitPoint,
                Point2 = secondUnitPoint,
                ConnectingResult1 = connectingResult,
                ConnectingResult2 = connectingResult2,
                LineOffset = lineOffset,
                CamCanvas = wpfcamCanvas0,
                AddedCamShapes = addedCamShapes
            };
            return Smethod0(connectionStrategyInput);
        }

        public static CAMShapeTool? CreateValidShape(CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, CAMShapeTool camshapeTool2)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            List<CloseShapeTool> list = [.. camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects];
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            list.AddRange([.. camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects]);
            List<CloseShapeTool> otherCloseShapes = [.. camshapeTool0.CAMShapeParam.MarkingShapes];
            otherCloseShapes.AddRange([.. camshapeTool1.CAMShapeParam.MarkingShapes]);
            List<CloseShapeTool> thirdCloseShapes = [.. camshapeTool0.CAMShapeParam.OpenShapes];
            thirdCloseShapes.AddRange([.. camshapeTool1.CAMShapeParam.OpenShapes]);
            List<IDrawObject> drawObjects = [.. camshapeTool0.CAMShapeParam.CommonCutObjects];
            drawObjects.AddRange([.. camshapeTool1.CAMShapeParam.CommonCutObjects]);
            ArgumentNullException.ThrowIfNull(camshapeTool2);
            List<IDrawObject> drawingObjects = camshapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(drawingObjects);
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            closeShapes.AddRange(list);
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, otherCloseShapes, thirdCloseShapes, drawObjects);
            if (cAMShapeTool == null)
            {
                return null;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = camshapeTool0.DrawingFillColor;
            cAMShapeTool.CAMShapeParam.ConnectionDataContainer = camshapeTool2.CAMShapeParam.ConnectionDataContainer;
            return cAMShapeTool;
        }

        private static CAMShapeTool? Smethod0(ConnectionStrategyInput connectionStrategyInput)
        {
            bool isClickedOnSPorEP = connectionStrategyInput.ConnectingResult1.IsClickedOnSPorEP;
            bool isClickedOnSPorEP2 = connectionStrategyInput.ConnectingResult2.IsClickedOnSPorEP;
            double hitWidth = GetHitWidth(connectionStrategyInput.CamCanvas);
            IConnectionStrategy connectionStrategy;
            if (isClickedOnSPorEP && isClickedOnSPorEP2)
            {
                CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput = new(connectionStrategyInput);
                cornerToCornerConnectionStrategyInput.CornerConnectingPoint1 = Smethod5(cornerToCornerConnectionStrategyInput.Point1, hitWidth, cornerToCornerConnectionStrategyInput.ConnectingResult1);
                cornerToCornerConnectionStrategyInput.CornerConnectingPoint2 = Smethod5(cornerToCornerConnectionStrategyInput.Point2, hitWidth, cornerToCornerConnectionStrategyInput.ConnectingResult2);
                connectionStrategy = new CornerToCornerConnection(cornerToCornerConnectionStrategyInput);
            }
            else if (isClickedOnSPorEP)
            {
                CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput = new(connectionStrategyInput);
                cornerToEdgeConnectionStrategyInput.CornerConnectingPoint1 = Smethod5(cornerToEdgeConnectionStrategyInput.Point1, hitWidth, cornerToEdgeConnectionStrategyInput.ConnectingResult1);
                connectionStrategy = new CornerToEdgeConnection(cornerToEdgeConnectionStrategyInput);
            }
            else
            {
                connectionStrategy = new EdgeToEdgeConnection(connectionStrategyInput);
            }
            bool connected = connectionStrategy.PerfromConnection(out CAMShapeTool? resultCamshape);
            ConnectionData? connection = resultCamshape?.CAMShapeParam.ConnectionDataContainer?.ConnectionsList.LastOrDefault();
            return connected && connection != null && Smethod1(connection) ? resultCamshape : null;
        }

        protected abstract bool PerfromConnection(out CAMShapeTool? resultCamshape);

        private static bool Smethod1(ConnectionData connectionData)
        {
            UnitPoint startPoint = connectionData.RequireConnectionLine1().LineParam.StartPoint;
            UnitPoint endPoint = connectionData.RequireConnectionLine2().LineParam.EndPoint;
            LineTool line = LineTool.GetLine(new LineParameter(startPoint, endPoint));
            RectangleF rectangle = line.GetRectangle();
            double mMScan = CommonConstants.MMScan;
            rectangle.Inflate(mMScan, mMScan);
            UnitPoint endPoint2 = connectionData.RequireConnectionLine1().LineParam.EndPoint;
            UnitPoint startPoint2 = connectionData.RequireConnectionLine2().LineParam.StartPoint;
            LineTool line2 = LineTool.GetLine(new LineParameter(endPoint2, startPoint2));
            RectangleF rectangleF = line2.GetRectangle();
            rectangleF.Inflate(mMScan, mMScan);
            List<IDrawObject> list = [.. connectionData.ShapeData1.RequireRemovedObjects()];
            if (!list.IsNullOrEmpty())
            {
                foreach (IDrawObject item in list)
                {
                    RectangleF otherRectangle = item.GetRectangle();
                    if (!rectangle.IntersectsWith(otherRectangle) && !rectangle.Contains(otherRectangle) && !rectangleF.IntersectsWith(otherRectangle) && !rectangleF.Contains(otherRectangle))
                    {
                        return false;
                    }
                }
            }
            List<IDrawObject> drawObjects = [.. connectionData.ShapeData2.RequireRemovedObjects()];
            if (!drawObjects.IsNullOrEmpty())
            {
                foreach (IDrawObject drawObject in drawObjects)
                {
                    RectangleF thirdRectangle = drawObject.GetRectangle();
                    if (!rectangle.IntersectsWith(thirdRectangle) && !rectangle.Contains(thirdRectangle) && !rectangleF.IntersectsWith(thirdRectangle) && !rectangleF.Contains(thirdRectangle))
                    {
                        return false;
                    }
                }
            }
            LineTool connectionLine = connectionData.RequireConnectionLine1();
            LineTool connectionLine2 = connectionData.RequireConnectionLine2();
            double num = PointHelper.Distance(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            double distance = PointHelper.Distance(connectionLine.LineParam.EndPoint, connectionLine2.LineParam.StartPoint);
            if (num > distance)
            {
                num = distance;
            }
            double num3 = Math.PI * num * 180.0 / 360.0;
            list = connectionData.ShapeData1.RequireRemovedObjects();
            if (!list.IsNullOrEmpty())
            {
                double num4 = Utils.CalculatePerimeter(list, CommonEnums.EOperationMode.Cutting);
                if (num4 > num3)
                {
                    return false;
                }
            }
            drawObjects = connectionData.ShapeData2.RequireRemovedObjects();
            if (!drawObjects.IsNullOrEmpty())
            {
                double num5 = Utils.CalculatePerimeter(drawObjects, CommonEnums.EOperationMode.Cutting);
                if (num5 > num3)
                {
                    return false;
                }
            }
            return true;
        }

        private static ConnectingResult Smethod2(CamCanvas camCanvas, UnitPoint unitPoint, CAMShapeTool camShape)
        {
            ConnectingResult connectingResult = new()
            {
                IsClickedOnSPorEP = false,
                ObjectIndex = -1,
                OuterCloseShapeDrawObjects = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects
            };
            ConnectingResult connectingResult2 = connectingResult;
            List<IDrawObject> list = [.. camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            if (list.Count == 1 && list[0] is EllipseTool ellipse)
            {
                list = [.. EllipseHelper.ConvertEllipseToLines(ellipse).Cast<IDrawObject>()];
                if (list.Count != 0)
                {
                    List<IDrawObject> outerCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW, bool0: true);
                    connectingResult2.OuterCloseShapeDrawObjects = outerCloseShapeDrawObjects;
                }
            }
            try
            {
                CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint))
                {
                    return connectingResult2;
                }
                double num = GetHitWidth(camCanvas);
                if (num > 3.0)
                {
                    num = 3.0;
                }
                CloseShapeTool closeShapeTool = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloneWithSameId();
                List<IDrawObject> drawObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                int objectIndex = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint, num);
                if (objectIndex == -1)
                {
                    return connectingResult2;
                }
                if (drawObjects.Count == 1 && drawObjects[0] is EllipseTool pickedEllipse)
                {
                    drawObjects = [.. EllipseHelper.ConvertEllipseToLines(pickedEllipse).Cast<IDrawObject>()];
                    if (drawObjects.Count != 0)
                    {
                        drawObjects = connectingResult2.OuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                        int num3 = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint, num);
                        objectIndex = num3;
                    }
                }
                else
                {
                    List<IDrawObject> otherOuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(otherOuterCloseShapeDrawObjects);
                    int num4 = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint, num);
                    objectIndex = num4;
                    connectingResult2.OuterCloseShapeDrawObjects = otherOuterCloseShapeDrawObjects;
                }
                objectIndex = Smethod3(closeShapeTool, objectIndex, unitPoint, num);
                IDrawObject drawObject = drawObjects[objectIndex];
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    ConnectingResult connectingResult3 = new()
                    {
                        IsClickedOnSPorEP = true,
                        ObjectIndex = objectIndex,
                        OuterCloseShapeDrawObjects = drawObjects
                    };
                    connectingResult2 = connectingResult3;
                }
                else
                {
                    UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                    UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                    bool isClickedOnSPorEP = false;
                    if (startPoint.IsConnected(unitPoint, num))
                    {
                        int previousIndex = ShapeHelper.GetPreviousIndex(objectIndex, drawObjects.Count);
                        IDrawObject idrawObject_ = drawObjects[previousIndex];
                        if (ShapeHelper.GetEndPoint(idrawObject_).IsConnected(endPoint))
                        {
                            IDrawObject otherDrawObject = drawObjects[previousIndex].CloneDrawingObjectWithSameId();
                            IDrawObject thirdDrawObject = drawObject.CloneDrawingObjectWithSameId();
                            if (otherDrawObject is LineTool line3 && thirdDrawObject is LineTool line4 && LineHelper.FindApparentIntersectPoint(line4, line3, bool0: true, bool1: true).IsNaN)
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                            if ((otherDrawObject is CurveTool && thirdDrawObject is LineTool) || (thirdDrawObject is CurveTool && otherDrawObject is LineTool))
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    else if (endPoint.IsConnected(unitPoint, num))
                    {
                        int nextIndex = ShapeHelper.GetNextIndex(objectIndex, drawObjects.Count);
                        IDrawObject fourthDrawObject = drawObjects[nextIndex];
                        if (ShapeHelper.GetStartPoint(fourthDrawObject).IsConnected(endPoint, num))
                        {
                            IDrawObject drawObject4 = drawObjects[nextIndex].CloneDrawingObjectWithSameId();
                            IDrawObject drawObject5 = drawObject.CloneDrawingObjectWithSameId();
                            if (drawObject5 is LineTool line5 && drawObject4 is LineTool line6 && LineHelper.FindApparentIntersectPoint(line6, line5, bool0: true, bool1: true).IsNaN)
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                            if ((drawObject5 is CurveTool && drawObject4 is LineTool) || (drawObject4 is CurveTool && drawObject5 is LineTool))
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                            if (drawObject5 is CurveTool outgoing && drawObject4 is CurveTool incoming && !IntersectionHelper.CurveCurveIntersectionOrConnected(outgoing.CurveParam, incoming.CurveParam))
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                connectingResult2.ObjectIndex = objectIndex;
                                return connectingResult2;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    ConnectingResult connectingResult4 = new()
                    {
                        IsClickedOnSPorEP = isClickedOnSPorEP,
                        ObjectIndex = objectIndex,
                        OuterCloseShapeDrawObjects = drawObjects
                    };
                    connectingResult2 = connectingResult4;
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return connectingResult2;
        }

        private static int Smethod3(CloseShapeTool closeShape, int objectIndex, UnitPoint unitPoint, double double_0)
        {
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            IDrawObject idrawObject_ = drawingObjects[objectIndex];
            if (Smethod4(idrawObject_))
            {
                return objectIndex;
            }
            int num = (objectIndex == 0) ? (drawingObjects.Count - 1) : (objectIndex - 1);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_);
            double num2 = PointHelper.Distance(startPoint, unitPoint);
            double num3 = PointHelper.Distance(endPoint, unitPoint);
            bool flag = false;
            if (startPoint.IsConnected(unitPoint, double_0))
            {
                flag = true;
            }
            else if (!flag && endPoint.IsConnected(unitPoint, double_0))
            {
                flag = true;
            }
            if (!flag)
            {
                return objectIndex;
            }
            if (num2 < num3)
            {
                IDrawObject drawObject = drawingObjects[num];
                _ = Smethod4(drawObject);
                return num;
            }
            int nextIndex = ShapeHelper.GetNextIndex(objectIndex, drawingObjects.Count);
            IDrawObject otherDrawObject = drawingObjects[nextIndex];
            return Smethod4(otherDrawObject) ? nextIndex : objectIndex;
        }

        private static bool Smethod4(IDrawObject drawObject)
        {
            return drawObject.ShapeParam.IsGeneratedObject() && (drawObject is CurveTool || drawObject is ArcTool);
        }

        private static UnitPoint Smethod5(UnitPoint unitPoint, double hitWidth, ConnectingResult connectingResult)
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
            IDrawObject? otherDrawObject = null;
            IDrawObject? thirdDrawObject = null;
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
                otherDrawObject = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
                thirdDrawObject = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
            }
            else
            {
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                if (startPoint.IsConnected(unitPoint, hitWidth))
                {
                    int previousIndex2 = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    if (previousIndex2 < 0)
                    {
                        return UnitPoint.Empty;
                    }
                    IDrawObject idrawObject_ = outerCloseShapeDrawObjects[previousIndex2];
                    if (ShapeHelper.GetEndPoint(idrawObject_).IsConnected(endPoint))
                    {
                        otherDrawObject = outerCloseShapeDrawObjects[previousIndex2].CloneDrawingObjectWithSameId();
                        thirdDrawObject = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                else
                {
                    if (!endPoint.IsConnected(unitPoint, hitWidth))
                    {
                        return UnitPoint.Empty;
                    }
                    int nextIndex2 = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    IDrawObject fourthDrawObject = outerCloseShapeDrawObjects[nextIndex2];
                    if (ShapeHelper.GetStartPoint(fourthDrawObject).IsConnected(endPoint, CommonConstants.MeetTolerance))
                    {
                        thirdDrawObject = outerCloseShapeDrawObjects[nextIndex2].CloneDrawingObjectWithSameId();
                        otherDrawObject = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
            }
            return (otherDrawObject, thirdDrawObject) switch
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

        protected bool IsValidConnectionData(ConnectionData connectionData0, CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1)
        {
            ArgumentNullException.ThrowIfNull(connectionData0);
            LineTool? connectionLine = connectionData0.ConnectionLine1;
            LineTool? connectionLine2 = connectionData0.ConnectionLine2;
            if (connectionLine != null && connectionLine2 != null)
            {
                ArgumentNullException.ThrowIfNull(camshapeTool0);
                if (camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count > 1)
                {
                    List<IDrawObject> list = [.. camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                    if (connectionData0.ShapeData1.EffectiveObject1 != null)
                    {
                        _ = list.RemoveAll(idrawObject_0 => idrawObject_0.Id == connectionData0.ShapeData1.EffectiveObject1.Id);
                    }
                    if (connectionData0.ShapeData1.EffectiveObject2 != null)
                    {
                        _ = list.RemoveAll(idrawObject_0 => idrawObject_0.Id == connectionData0.ShapeData1.EffectiveObject2.Id);
                    }
                    if (IsLineIntersecting(list, connectionLine.LineParam) || IsLineIntersecting(list, connectionLine2.LineParam))
                    {
                        return false;
                    }
                }
                ArgumentNullException.ThrowIfNull(camshapeTool1);
                if (camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Count > 1)
                {
                    List<IDrawObject> drawObjects = [.. camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                    if (connectionData0.ShapeData2.EffectiveObject1 != null)
                    {
                        _ = drawObjects.RemoveAll(idrawObject_0 => idrawObject_0.Id == connectionData0.ShapeData2.EffectiveObject1.Id);
                    }
                    if (connectionData0.ShapeData2.EffectiveObject2 != null)
                    {
                        _ = drawObjects.RemoveAll(idrawObject_0 => idrawObject_0.Id == connectionData0.ShapeData2.EffectiveObject2.Id);
                    }
                    if (IsLineIntersecting(drawObjects, connectionLine.LineParam) || IsLineIntersecting(drawObjects, connectionLine2.LineParam))
                    {
                        return false;
                    }
                }
                List<IDrawObject> otherDrawingObjects = [.. camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.SelectMany(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)];
                otherDrawingObjects.AddRange([.. camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects.SelectMany(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)]);
                if (!IsLineIntersecting(otherDrawingObjects, connectionLine.LineParam) && !IsLineIntersecting(otherDrawingObjects, connectionLine2.LineParam))
                {
                    List<CAMShapeTool> camShapes = [.. ConnectionStrategyInput.CamCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()];
                    RemoveParticipantShapes(camShapes, camshapeTool0);
                    RemoveParticipantShapes(camShapes, camshapeTool1);
                    foreach (CAMShapeTool addedPart in ConnectionStrategyInput.AddedCamShapes ?? [])
                    {
                        RemoveParticipantShapes(camShapes, addedPart);
                    }
                    int num = 0;
                    while (true)
                    {
                        if (num < camShapes.Count)
                        {
                            List<IDrawObject> drawingObjects = camShapes[num].CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                            if (IsLineIntersecting(drawingObjects, connectionLine.LineParam) || IsLineIntersecting(drawingObjects, connectionLine2.LineParam))
                            {
                                break;
                            }
                            num++;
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

        protected IReadOnlyList<PossibleConnectionObject> GetPointOnShapeV2(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint,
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

                    double distance = PointHelper.Distance(near.XWhole, near.YWhole, hit.XWhole, hit.YWhole, bool0: true);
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

        protected static double GetHitWidth(CommonCanvas wpfcommonCanvas0)
        {
            double hitWidth = 1.0;
            CommonCanvas.Dispatcher.EnsureUIThreadSync(() =>
            {
                hitWidth = wpfcommonCanvas0.CoOrdinateSys.GetHitWidth();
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

        protected static IList<IDrawObject>? GetEffectingAndCornerShapes(ConnectingResult connectingResult0, UnitPoint unitPoint, double hitWidth)
        {
            ArgumentNullException.ThrowIfNull(connectingResult0);
            int objectIndex = connectingResult0.ObjectIndex;
            if (objectIndex.Equals(-1))
            {
                return null;
            }
            if (connectingResult0.OuterCloseShapeDrawObjects.Count == 0)
            {
                return null;
            }
            List<IDrawObject> outerCloseShapeDrawObjects = connectingResult0.OuterCloseShapeDrawObjects;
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
                IDrawObject otherDrawObject = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
                IDrawObject thirdDrawObject = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
                if (otherDrawObject != null && thirdDrawObject != null)
                {
                    List<IDrawObject> list = [otherDrawObject, thirdDrawObject];
                    result = list;
                }
            }
            else
            {
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                IDrawObject? fourthDrawObject = null;
                IDrawObject? drawObject5 = null;
                if (startPoint.IsConnected(unitPoint, hitWidth))
                {
                    int previousIndex2 = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    if (previousIndex2 < 0)
                    {
                        return null;
                    }
                    IDrawObject idrawObject_ = outerCloseShapeDrawObjects[previousIndex2];
                    if (ShapeHelper.GetEndPoint(idrawObject_).IsConnected(endPoint, hitWidth))
                    {
                        fourthDrawObject = outerCloseShapeDrawObjects[previousIndex2].CloneDrawingObjectWithSameId();
                        drawObject5 = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                else
                {
                    if (!endPoint.IsConnected(unitPoint, hitWidth))
                    {
                        return null;
                    }
                    int nextIndex2 = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    IDrawObject idrawObject_2 = outerCloseShapeDrawObjects[nextIndex2];
                    if (ShapeHelper.GetStartPoint(idrawObject_2).IsConnected(endPoint, hitWidth))
                    {
                        drawObject5 = outerCloseShapeDrawObjects[nextIndex2].CloneDrawingObjectWithSameId();
                        fourthDrawObject = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                if (fourthDrawObject != null && drawObject5 != null)
                {
                    List<IDrawObject> drawObjects = [fourthDrawObject, drawObject5];
                    result = drawObjects;
                }
            }
            return result;
        }

        protected static UnitPoint ExtendObjectForLineLine(LineTool firstLine, LineTool secondLine, bool bool0 = true)
        {
            if (secondLine != null && firstLine != null)
            {
                LineParameter lineParam = firstLine.LineParam;
                LineParameter lineParam2 = secondLine.LineParam;
                UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(secondLine, firstLine, bool0: true, bool1: true);
                if (unitPoint.IsNaN)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = unitPoint;
                if (bool0)
                {
                    lineParam.EndPoint = unitPoint;
                    lineParam2.StartPoint = unitPoint;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected static UnitPoint ExtendObjectForLineCurve(LineTool line, CurveTool curve, bool bool0 = true)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint = UnitPoint.Empty;
            if (line != null && curve != null)
            {
                if (IntersectionHelper.CurveLineIntersection(curve, line, ref unitPoint_, ref unitPoint, nearLineEnd: false) == 0)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = unitPoint_;
                CurveParameter curveParameter = curve.CurveParam;
                LineParameter lineParameter = line.LineParam;
                if (bool0)
                {
                    curveParameter.StartPoint = unitPoint_;
                    lineParameter.EndPoint = unitPoint_;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected static UnitPoint ExtendObjectForCurveLine(CurveTool curve, LineTool line, bool bool0 = true)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint = UnitPoint.Empty;
            if (curve != null && line != null)
            {
                if (IntersectionHelper.CurveLineIntersection(curve, line, ref unitPoint_, ref unitPoint, nearLineEnd: false) == 0)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = unitPoint_;
                CurveParameter curveParameter = curve.CurveParam;
                LineParameter lineParameter = line.LineParam;
                if (bool0)
                {
                    curveParameter.EndPoint = unitPoint_;
                    lineParameter.StartPoint = unitPoint_;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected static bool IsPossibleValidCornerConnectionBetween(IList<IDrawObject> drawObjects)
        {
            IDrawObject drawObject = drawObjects.First();
            IDrawObject otherDrawObject = drawObjects.Last();
            UnitPoint empty;
            if (drawObject is LineTool line7 && otherDrawObject is LineTool line8)
            {
                empty = ExtendObjectForLineLine(line7, line8, bool0: false);
                if (empty == UnitPoint.Null)
                {
                    return false;
                }
            }
            else if (drawObject is CurveTool curve2 && otherDrawObject is LineTool line9)
            {
                empty = ExtendObjectForCurveLine(curve2, line9, bool0: false);
                if (empty == UnitPoint.Null)
                {
                    return false;
                }
            }
            else if (otherDrawObject is CurveTool curve3 && drawObject is LineTool line10)
            {
                empty = ExtendObjectForLineCurve(line10, curve3, bool0: false);
                if (empty == UnitPoint.Null)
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
