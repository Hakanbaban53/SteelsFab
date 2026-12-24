using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Connections;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal abstract class IConnectionStrategy(ConnectionStrategyInput connectionStrategyInput1)
    {

        private static int int_0;

        [field: CompilerGenerated]
        protected ConnectionStrategyInput ConnectionStrategyInput
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = connectionStrategyInput1;

        public static CAMShapeTool? PerformConnection(CamCanvas wpfcamCanvas0, CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, UnitPoint unitPoint0, UnitPoint unitPoint1, double double0, IReadOnlyList<CAMShapeTool>? list0 = null)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            if (camshapeTool0.CAMShapeParam?.ClosedShapeOuterLayer is not { } || camshapeTool1.CAMShapeParam?.ClosedShapeOuterLayer is not { })
            {
                return null;
            }

            ConnectingResult connectingResult = Smethod2(wpfcamCanvas0, unitPoint0, camshapeTool0);
            ConnectingResult connectingResult2 = Smethod2(wpfcamCanvas0, unitPoint1, camshapeTool1);
            ConnectionStrategyInput connectionStrategyInput = new()
            {
                ConnectionIndex = ++int_0,
                CamShape1 = camshapeTool0,
                CamShape2 = camshapeTool1,
                Point1 = unitPoint0,
                Point2 = unitPoint1,
                ConnectingResult1 = connectingResult,
                ConnectingResult2 = connectingResult2,
                LineOffset = double0,
                CamCanvas = wpfcamCanvas0,
                AddedCamShapes = list0
            };
            return Smethod0(connectionStrategyInput);
        }

        public static CAMShapeTool? CreateValidShape(CAMShapeTool camshapeTool0, CAMShapeTool camshapeTool1, CAMShapeTool camshapeTool2)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            List<CloseShapeTool> list = [.. camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects];
            ArgumentNullException.ThrowIfNull(camshapeTool1);
            list.AddRange([.. camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects]);
            List<CloseShapeTool> list2 = [.. camshapeTool0.CAMShapeParam.MarkingShapes];
            list2.AddRange([.. camshapeTool1.CAMShapeParam.MarkingShapes]);
            List<CloseShapeTool> list3 = [.. camshapeTool0.CAMShapeParam.OpenShapes];
            list3.AddRange([.. camshapeTool1.CAMShapeParam.OpenShapes]);
            List<IDrawObject> list4 = [.. camshapeTool0.CAMShapeParam.CommonCutObjects];
            list4.AddRange([.. camshapeTool1.CAMShapeParam.CommonCutObjects]);
            ArgumentNullException.ThrowIfNull(camshapeTool2);
            List<IDrawObject> drawingObjects = camshapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(drawingObjects);
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            closeShapes.AddRange(list);
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, list2, list3, list4);
            if (cAMShapeTool == null)
            {
                return null;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = camshapeTool0.DrawingFillColor;
            cAMShapeTool.CAMShapeParam.ConnectionDataContainer = camshapeTool2.CAMShapeParam.ConnectionDataContainer;
            return cAMShapeTool;
        }

        private static CAMShapeTool? Smethod0(ConnectionStrategyInput connectionStrategyInput_1)
        {
            bool isClickedOnSPorEP = connectionStrategyInput_1.ConnectingResult1.IsClickedOnSPorEP;
            bool isClickedOnSPorEP2 = connectionStrategyInput_1.ConnectingResult2.IsClickedOnSPorEP;
            double hitWidth = GetHitWidth(connectionStrategyInput_1.CamCanvas);
            IConnectionStrategy connectionStrategy;
            if (isClickedOnSPorEP && isClickedOnSPorEP2)
            {
                CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput = new(connectionStrategyInput_1);
                cornerToCornerConnectionStrategyInput.CornerConnectingPoint1 = Smethod5(cornerToCornerConnectionStrategyInput.Point1, hitWidth, cornerToCornerConnectionStrategyInput.ConnectingResult1);
                cornerToCornerConnectionStrategyInput.CornerConnectingPoint2 = Smethod5(cornerToCornerConnectionStrategyInput.Point2, hitWidth, cornerToCornerConnectionStrategyInput.ConnectingResult2);
                connectionStrategy = new CornerToCornerConnection(cornerToCornerConnectionStrategyInput);
            }
            else if (isClickedOnSPorEP)
            {
                CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput = new(connectionStrategyInput_1);
                cornerToEdgeConnectionStrategyInput.CornerConnectingPoint1 = Smethod5(cornerToEdgeConnectionStrategyInput.Point1, hitWidth, cornerToEdgeConnectionStrategyInput.ConnectingResult1);
                connectionStrategy = new CornerToEdgeConnection(cornerToEdgeConnectionStrategyInput);
            }
            else
            {
                connectionStrategy = new EdgeToEdgeConnection(connectionStrategyInput_1);
            }
            bool connected = connectionStrategy.PerfromConnection(out CAMShapeTool? resultCamshape);
            ConnectionData? connection = resultCamshape?.CAMShapeParam.ConnectionDataContainer?.ConnectionsList.LastOrDefault();
            return connected && connection != null && Smethod1(connection) ? resultCamshape : null;
        }

        protected abstract bool PerfromConnection(out CAMShapeTool? resultCamshape);

        private static bool Smethod1(ConnectionData connectionData_0)
        {
            UnitPoint startPoint = connectionData_0.RequireConnectionLine1().LineParam.StartPoint;
            UnitPoint endPoint = connectionData_0.RequireConnectionLine2().LineParam.EndPoint;
            LineTool line = LineTool.GetLine(new LineParameter(startPoint, endPoint));
            RectangleF rectangle = line.GetRectangle();
            double mMScan = CommonConstants.MMScan;
            rectangle.Inflate(mMScan, mMScan);
            UnitPoint endPoint2 = connectionData_0.RequireConnectionLine1().LineParam.EndPoint;
            UnitPoint startPoint2 = connectionData_0.RequireConnectionLine2().LineParam.StartPoint;
            LineTool line2 = LineTool.GetLine(new LineParameter(endPoint2, startPoint2));
            RectangleF rectangle2 = line2.GetRectangle();
            rectangle2.Inflate(mMScan, mMScan);
            List<IDrawObject> list = [.. connectionData_0.ShapeData1.RequireRemovedObjects()];
            if (!list.IsNullOrEmpty())
            {
                foreach (IDrawObject item in list)
                {
                    RectangleF rectangle3 = item.GetRectangle();
                    if (!rectangle.IntersectsWith(rectangle3) && !rectangle.Contains(rectangle3) && !rectangle2.IntersectsWith(rectangle3) && !rectangle2.Contains(rectangle3))
                    {
                        return false;
                    }
                }
            }
            List<IDrawObject> list2 = [.. connectionData_0.ShapeData2.RequireRemovedObjects()];
            if (!list2.IsNullOrEmpty())
            {
                foreach (IDrawObject item2 in list2)
                {
                    RectangleF rectangle4 = item2.GetRectangle();
                    if (!rectangle.IntersectsWith(rectangle4) && !rectangle.Contains(rectangle4) && !rectangle2.IntersectsWith(rectangle4) && !rectangle2.Contains(rectangle4))
                    {
                        return false;
                    }
                }
            }
            LineTool connectionLine = connectionData_0.RequireConnectionLine1();
            LineTool connectionLine2 = connectionData_0.RequireConnectionLine2();
            double num = PointHelper.Distance(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            double num2 = PointHelper.Distance(connectionLine.LineParam.EndPoint, connectionLine2.LineParam.StartPoint);
            if (num > num2)
            {
                num = num2;
            }
            double num3 = Math.PI * num * 180.0 / 360.0;
            list = connectionData_0.ShapeData1.RequireRemovedObjects();
            if (!list.IsNullOrEmpty())
            {
                double num4 = Utils.CalculatePerimeter(list, CommonEnums.eOperationMode.Cutting);
                if (num4 > num3)
                {
                    return false;
                }
            }
            list2 = connectionData_0.ShapeData2.RequireRemovedObjects();
            if (!list2.IsNullOrEmpty())
            {
                double num5 = Utils.CalculatePerimeter(list2, CommonEnums.eOperationMode.Cutting);
                if (num5 > num3)
                {
                    return false;
                }
            }
            return true;
        }

        private static ConnectingResult Smethod2(CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0, CAMShapeTool camshapeTool_0)
        {
            ConnectingResult connectingResult = new()
            {
                IsClickedOnSPorEP = false,
                ObjectIndex = -1,
                OuterCloseShapeDrawObjects = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects
            };
            ConnectingResult connectingResult2 = connectingResult;
            List<IDrawObject> list = [.. camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            if (list.Count == 1 && list[0] is EllipseTool ellipse)
            {
                list = [.. EllipseHelper.ConvertEllipseToLines(ellipse).Cast<IDrawObject>()];
                if (list.Count != 0)
                {
                    List<IDrawObject> outerCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW, bool0: true);
                    connectingResult2.OuterCloseShapeDrawObjects = outerCloseShapeDrawObjects;
                }
            }
            try
            {
                CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
                if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint_0))
                {
                    return connectingResult2;
                }
                double num = GetHitWidth(wpfcamCanvas_0);
                if (num > 3.0)
                {
                    num = 3.0;
                }
                CloseShapeTool closeShapeTool = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloneWithSameId();
                List<IDrawObject> list2 = closeShapeTool.CloseShapeParam.DrawingObjects;
                int num2 = ShapeFinder.Smethod8(closeShapeTool, unitPoint_0, num);
                if (num2 == -1)
                {
                    return connectingResult2;
                }
                if (list2.Count == 1 && list2[0] is EllipseTool pickedEllipse)
                {
                    list2 = [.. EllipseHelper.ConvertEllipseToLines(pickedEllipse).Cast<IDrawObject>()];
                    if (list2.Count != 0)
                    {
                        list2 = connectingResult2.OuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(list2, CommonEnums.eArc3PDirection.kCW, bool0: true);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list2);
                        int num3 = ShapeFinder.Smethod8(closeShapeTool, unitPoint_0, num);
                        num2 = num3;
                    }
                }
                else
                {
                    List<IDrawObject> list4 = ShapeHelper.ArrangeShapesInContinuousOrder(list2, CommonEnums.eArc3PDirection.kCW, bool0: true);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list4);
                    int num4 = ShapeFinder.Smethod8(closeShapeTool, unitPoint_0, num);
                    num2 = num4;
                    connectingResult2.OuterCloseShapeDrawObjects = list4;
                }
                num2 = Smethod3(closeShapeTool, num2, unitPoint_0, num);
                IDrawObject drawObject = list2[num2];
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    ConnectingResult connectingResult3 = new()
                    {
                        IsClickedOnSPorEP = true,
                        ObjectIndex = num2,
                        OuterCloseShapeDrawObjects = list2
                    };
                    connectingResult2 = connectingResult3;
                }
                else
                {
                    UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                    UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                    bool isClickedOnSPorEP = false;
                    if (startPoint.IsConnected(unitPoint_0, num))
                    {
                        int previousIndex = ShapeHelper.GetPreviousIndex(num2, list2.Count);
                        IDrawObject idrawObject_ = list2[previousIndex];
                        if (ShapeHelper.GetEndPoint(idrawObject_).IsConnected(endPoint))
                        {
                            IDrawObject drawObject2 = list2[previousIndex].CloneDrawingObjectWithSameId();
                            IDrawObject drawObject3 = drawObject.CloneDrawingObjectWithSameId();
                            if (drawObject2 is LineTool line3 && drawObject3 is LineTool line4 && LineHelper.FindApparentIntersectPoint(line4, line3, bool0: true, bool1: true).IsNaN)
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                            if ((drawObject2 is CurveTool && drawObject3 is LineTool) || (drawObject3 is CurveTool && drawObject2 is LineTool))
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    else if (endPoint.IsConnected(unitPoint_0, num))
                    {
                        int nextIndex = ShapeHelper.GetNextIndex(num2, list2.Count);
                        IDrawObject idrawObject_2 = list2[nextIndex];
                        if (ShapeHelper.GetStartPoint(idrawObject_2).IsConnected(endPoint, num))
                        {
                            IDrawObject drawObject4 = list2[nextIndex].CloneDrawingObjectWithSameId();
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
                                connectingResult2.ObjectIndex = num2;
                                return connectingResult2;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    ConnectingResult connectingResult4 = new()
                    {
                        IsClickedOnSPorEP = isClickedOnSPorEP,
                        ObjectIndex = num2,
                        OuterCloseShapeDrawObjects = list2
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

        private static int Smethod3(CloseShapeTool closeShapeTool_0, int int_1, UnitPoint unitPoint_0, double double_0)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            IDrawObject idrawObject_ = drawingObjects[int_1];
            if (Smethod4(idrawObject_))
            {
                return int_1;
            }
            int num = (int_1 == 0) ? (drawingObjects.Count - 1) : (int_1 - 1);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_);
            double num2 = PointHelper.Distance(startPoint, unitPoint_0);
            double num3 = PointHelper.Distance(endPoint, unitPoint_0);
            bool flag = false;
            if (startPoint.IsConnected(unitPoint_0, double_0))
            {
                flag = true;
            }
            else if (!flag && endPoint.IsConnected(unitPoint_0, double_0))
            {
                flag = true;
            }
            if (!flag)
            {
                return int_1;
            }
            if (num2 < num3)
            {
                IDrawObject idrawObject_2 = drawingObjects[num];
                _ = Smethod4(idrawObject_2);
                return num;
            }
            int nextIndex = ShapeHelper.GetNextIndex(int_1, drawingObjects.Count);
            IDrawObject idrawObject_3 = drawingObjects[nextIndex];
            return Smethod4(idrawObject_3) ? nextIndex : int_1;
        }

        private static bool Smethod4(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ShapeParam.IsGeneratedObject() && (idrawObject_0 is CurveTool || idrawObject_0 is ArcTool);
        }

        private static UnitPoint Smethod5(UnitPoint unitPoint_0, double double_0, ConnectingResult connectingResult_0)
        {
            int objectIndex = connectingResult_0.ObjectIndex;
            if (objectIndex.Equals(-1))
            {
                return UnitPoint.Empty;
            }
            if (connectingResult_0.OuterCloseShapeDrawObjects.Count == 0)
            {
                return UnitPoint.Empty;
            }
            List<IDrawObject> outerCloseShapeDrawObjects = connectingResult_0.OuterCloseShapeDrawObjects;
            IDrawObject drawObject = outerCloseShapeDrawObjects[objectIndex];
            IDrawObject? drawObject2 = null;
            IDrawObject? drawObject3 = null;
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
                drawObject2 = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
                drawObject3 = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
            }
            else
            {
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                if (startPoint.IsConnected(unitPoint_0, double_0))
                {
                    int previousIndex2 = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    if (previousIndex2 < 0)
                    {
                        return UnitPoint.Empty;
                    }
                    IDrawObject idrawObject_ = outerCloseShapeDrawObjects[previousIndex2];
                    if (ShapeHelper.GetEndPoint(idrawObject_).IsConnected(endPoint))
                    {
                        drawObject2 = outerCloseShapeDrawObjects[previousIndex2].CloneDrawingObjectWithSameId();
                        drawObject3 = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                else
                {
                    if (!endPoint.IsConnected(unitPoint_0, double_0))
                    {
                        return UnitPoint.Empty;
                    }
                    int nextIndex2 = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    IDrawObject idrawObject_2 = outerCloseShapeDrawObjects[nextIndex2];
                    if (ShapeHelper.GetStartPoint(idrawObject_2).IsConnected(endPoint, CommonConstants.MeetTolerance))
                    {
                        drawObject3 = outerCloseShapeDrawObjects[nextIndex2].CloneDrawingObjectWithSameId();
                        drawObject2 = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
            }
            return (drawObject2, drawObject3) switch
            {
                (LineTool first, LineTool second) => ExtendObjectForLineLine(first, second),
                (CurveTool curve, LineTool line) => ExtendObjectForCurveLine(curve, line),
                (LineTool line, CurveTool curve) => ExtendObjectForLineCurve(line, curve),
                _ => UnitPoint.Empty
            };
        }

        protected static CAMShapeTool? CreateLightCamShape(IReadOnlyList<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            return list0.Count == 0
                ? null
                : CAMShapeTool.CreateCAMShape([
                    CloseShapeTool.CreateCloseShapeFromShapes([.. list0])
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
                    List<IDrawObject> list2 = [.. camshapeTool1.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
                    if (connectionData0.ShapeData2.EffectiveObject1 != null)
                    {
                        _ = list2.RemoveAll(idrawObject_0 => idrawObject_0.Id == connectionData0.ShapeData2.EffectiveObject1.Id);
                    }
                    if (connectionData0.ShapeData2.EffectiveObject2 != null)
                    {
                        _ = list2.RemoveAll(idrawObject_0 => idrawObject_0.Id == connectionData0.ShapeData2.EffectiveObject2.Id);
                    }
                    if (IsLineIntersecting(list2, connectionLine.LineParam) || IsLineIntersecting(list2, connectionLine2.LineParam))
                    {
                        return false;
                    }
                }
                List<IDrawObject> list3 = [.. camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.SelectMany(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)];
                list3.AddRange([.. camshapeTool1.CAMShapeParam.ClosedShapeInnerObjects.SelectMany(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects)]);
                if (!IsLineIntersecting(list3, connectionLine.LineParam) && !IsLineIntersecting(list3, connectionLine2.LineParam))
                {
                    List<CAMShapeTool> list_0 = [.. ConnectionStrategyInput.CamCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()];
                    RemoveParticipantShapes(list_0, camshapeTool0);
                    RemoveParticipantShapes(list_0, camshapeTool1);
                    foreach (CAMShapeTool addedPart in ConnectionStrategyInput.AddedCamShapes ?? [])
                    {
                        RemoveParticipantShapes(list_0, addedPart);
                    }
                    int num = 0;
                    while (true)
                    {
                        if (num < list_0.Count)
                        {
                            List<IDrawObject> drawingObjects = list_0[num].CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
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
                    { ObjectType: CommonEnums.eShape.Curve, ShapeParam: CurveParameter curve } =>
                        ShapeIntersectionHelperExtended.LineCurveIntersection(lineParameter, curve, CommonConstants.IntersectionTestTolerance).Intersection,
                    { ObjectType: CommonEnums.eShape.Line, ShapeParam: LineParameter line } =>
                        ShapeIntersectionHelperExtended.LineLineIntersection(line, lineParameter, CommonConstants.LineIntersectionTestTolerance).Intersection,
                    { ObjectType: CommonEnums.eShape.Circle, ShapeParam: CircleParameter circle } =>
                        ShapeIntersectionHelperExtended.LineCircleIntersection(lineParameter, circle, CommonConstants.IntersectionTestTolerance).Intersection,
                    { ObjectType: CommonEnums.eShape.Arc, ShapeParam: ArcParameter arc } =>
                        ShapeIntersectionHelperExtended.LineCurveIntersection(lineParameter, arc.GetCurveParameter(), CommonConstants.IntersectionTestTolerance).Intersection,
                    PolyLineTool { ObjectType: CommonEnums.eShape.PolyLine } polyline =>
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
                if (ShapeIntersectionHelperExtended.LineLineIntersection(segment, line, CommonConstants.LineIntersectionTestTolerance).Intersection
                    == CollisionStatus.IntersectionStatus.Intersection)
                {
                    return CollisionStatus.IntersectionStatus.Intersection;
                }
            }
            return CollisionStatus.IntersectionStatus.NoIntersection;
        }

        private static void RemoveParticipantShapes(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0)
        {
            if (list_0.Contains(camshapeTool_0))
            {
                _ = list_0.Remove(camshapeTool_0);
            }
            else if (!camshapeTool_0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camshapeTool_0.CAMShapeParam.ConnectionDataContainer.RequireParticipantCamShapes().ForEach(item =>
                {
                    _ = list_0.Remove(item);
                });
            }
        }

        protected IReadOnlyList<PossibleConnectionObject> GetPointOnShapeV2(UnitPoint unitPoint0, UnitPoint unitPoint1,
            IReadOnlyList<IDrawObject> list0, IReadOnlyList<IDrawObject> list1)
        {
            ArgumentNullException.ThrowIfNull(list0);
            ArgumentNullException.ThrowIfNull(list1);
            double hitWidth = GetHitWidth();
            LineParameter line = new(unitPoint0, unitPoint1);
            PossibleConnectionObject? first = FindClosestIntersection(list0, line, unitPoint1, hitWidth);
            if (first == null)
            {
                return [];
            }

            PossibleConnectionObject? second = FindClosestIntersection(list1, line, first.IntersectingPoint, hitWidth);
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
            double double_0 = 1.0;
            CommonCanvas.Dispatcher.EnsureUIThreadSync(() =>
            {
                double_0 = wpfcommonCanvas0.CoOrdinateSys.GetHitWidth();
            });
            if (double_0 > 3.0)
            {
                double_0 = 3.0;
            }
            return double_0;
        }

        protected double GetHitWidth()
        {
            return GetHitWidth(ConnectionStrategyInput.CamCanvas);
        }

        protected static IList<IDrawObject>? GetEffectingAndCornerShapes(ConnectingResult connectingResult0, UnitPoint unitPoint0, double double0)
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
                IDrawObject drawObject2 = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
                IDrawObject drawObject3 = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
                if (drawObject2 != null && drawObject3 != null)
                {
                    List<IDrawObject> list = [drawObject2, drawObject3];
                    result = list;
                }
            }
            else
            {
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                IDrawObject? drawObject4 = null;
                IDrawObject? drawObject5 = null;
                if (startPoint.IsConnected(unitPoint0, double0))
                {
                    int previousIndex2 = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    if (previousIndex2 < 0)
                    {
                        return null;
                    }
                    IDrawObject idrawObject_ = outerCloseShapeDrawObjects[previousIndex2];
                    if (ShapeHelper.GetEndPoint(idrawObject_).IsConnected(endPoint, double0))
                    {
                        drawObject4 = outerCloseShapeDrawObjects[previousIndex2].CloneDrawingObjectWithSameId();
                        drawObject5 = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                else
                {
                    if (!endPoint.IsConnected(unitPoint0, double0))
                    {
                        return null;
                    }
                    int nextIndex2 = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    IDrawObject idrawObject_2 = outerCloseShapeDrawObjects[nextIndex2];
                    if (ShapeHelper.GetStartPoint(idrawObject_2).IsConnected(endPoint, double0))
                    {
                        drawObject5 = outerCloseShapeDrawObjects[nextIndex2].CloneDrawingObjectWithSameId();
                        drawObject4 = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                if (drawObject4 != null && drawObject5 != null)
                {
                    List<IDrawObject> list2 = [drawObject4, drawObject5];
                    result = list2;
                }
            }
            return result;
        }

        protected static UnitPoint ExtendObjectForLineLine(LineTool lineTool0, LineTool lineTool1, bool bool0 = true)
        {
            if (lineTool1 != null && lineTool0 != null)
            {
                LineParameter lineParam = lineTool0.LineParam;
                LineParameter lineParam2 = lineTool1.LineParam;
                UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool1, lineTool0, bool0: true, bool1: true);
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

        protected static UnitPoint ExtendObjectForLineCurve(LineTool lineTool0, CurveTool curveTool0, bool bool0 = true)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            if (lineTool0 != null && curveTool0 != null)
            {
                if (IntersectionHelper.CurveLineIntersection(curveTool0, lineTool0, ref unitPoint_, ref unitPoint_2, bool0: false) == 0)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = unitPoint_;
                CurveParameter curveParameter = curveTool0.CurveParam;
                LineParameter lineParameter = lineTool0.LineParam;
                if (bool0)
                {
                    curveParameter.StartPoint = unitPoint_;
                    lineParameter.EndPoint = unitPoint_;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected static UnitPoint ExtendObjectForCurveLine(CurveTool curveTool0, LineTool lineTool0, bool bool0 = true)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            if (curveTool0 != null && lineTool0 != null)
            {
                if (IntersectionHelper.CurveLineIntersection(curveTool0, lineTool0, ref unitPoint_, ref unitPoint_2, bool0: false) == 0)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = unitPoint_;
                CurveParameter curveParameter = curveTool0.CurveParam;
                LineParameter lineParameter = lineTool0.LineParam;
                if (bool0)
                {
                    curveParameter.EndPoint = unitPoint_;
                    lineParameter.StartPoint = unitPoint_;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected static bool IsPossibleValidCornerConnectionBetween(IList<IDrawObject> list0)
        {
            IDrawObject drawObject = list0.First();
            IDrawObject drawObject2 = list0.Last();
            UnitPoint empty;
            if (drawObject is LineTool line7 && drawObject2 is LineTool line8)
            {
                empty = ExtendObjectForLineLine(line7, line8, bool0: false);
                if (empty == UnitPoint.Null)
                {
                    return false;
                }
            }
            else if (drawObject is CurveTool curve2 && drawObject2 is LineTool line9)
            {
                empty = ExtendObjectForCurveLine(curve2, line9, bool0: false);
                if (empty == UnitPoint.Null)
                {
                    return false;
                }
            }
            else if (drawObject2 is CurveTool curve3 && drawObject is LineTool line10)
            {
                empty = ExtendObjectForLineCurve(line10, curve3, bool0: false);
                if (empty == UnitPoint.Null)
                {
                    return false;
                }
            }
            return true;
        }

        protected static double GetRoundedSweepAngle(double double0)
        {
            return double0.RoundToSmallPrecision() % 360.0;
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

        protected static IReadOnlyList<LineTool>? CreateConnectionLines(LineTool lineTool0, IDrawObject idrawObject0, IDrawObject idrawObject1, UnitPoint unitPoint0, UnitPoint unitPoint1)
        {
            ArgumentNullException.ThrowIfNull(lineTool0);
            LineParameter lineToConnect = ConnectPartCommandHelper.GetLineToConnect(idrawObject0, idrawObject1, lineTool0.LineParam, unitPoint0, unitPoint1);
            if (!lineToConnect.StartPoint.IsEmpty && !lineToConnect.EndPoint.IsEmpty)
            {
                LineTool item = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect);
                List<LineTool> list = [item];
                return list;
            }
            return null;
        }

    }
}
