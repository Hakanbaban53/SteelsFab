using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command
{
    public abstract class IConnectionStrategy
    {
        [CompilerGenerated]
        private sealed class Class798
        {
            private sealed class Class799
            {
                public Class798 class798_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.Id == idrawObject_0.Id;
                }
            }

            private sealed class Class800
            {
                public Class798 class798_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.Id == idrawObject_0.Id;
                }
            }

            public List<CAMShapeTool> list_0;

            public List<IDrawObject> list_1;

            public List<IDrawObject> list_2;

            public bool method_0(IDrawObject idrawObject_0)
            {
                return list_1.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id);
            }

            public bool method_1(IDrawObject idrawObject_0)
            {
                return list_2.Any((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id);
            }
        }

        private static int int_0;

        [CompilerGenerated]
        private ConnectionStrategyInput connectionStrategyInput_0;

        protected ConnectionStrategyInput ConnectionStrategyInput
        {
            [CompilerGenerated]
            get
            {
                return connectionStrategyInput_0;
            }
            [CompilerGenerated]
            set
            {
                connectionStrategyInput_0 = value;
            }
        }

        public IConnectionStrategy(ConnectionStrategyInput connectionStrategyInput_1)
        {
            ConnectionStrategyInput = connectionStrategyInput_1;
        }

        public static CAMShapeTool PerformConnection(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0, List<CAMShapeTool> list_0 = null)
        {
            GetHitWidth(wpfcamCanvas_0);
            ConnectingResult connectingResult = smethod_2(wpfcamCanvas_0, unitPoint_0, camshapeTool_0);
            ConnectingResult connectingResult2 = smethod_2(wpfcamCanvas_0, unitPoint_1, camshapeTool_1);
            ConnectionStrategyInput connectionStrategyInput = new();
            connectionStrategyInput.ConnectionIndex = ++int_0;
            connectionStrategyInput.CamShape1 = camshapeTool_0;
            connectionStrategyInput.CamShape2 = camshapeTool_1;
            connectionStrategyInput.Point1 = unitPoint_0;
            connectionStrategyInput.Point2 = unitPoint_1;
            connectionStrategyInput.ConnectingResult1 = connectingResult;
            connectionStrategyInput.ConnectingResult2 = connectingResult2;
            connectionStrategyInput.LineOffset = double_0;
            connectionStrategyInput.CamCanvas = wpfcamCanvas_0;
            connectionStrategyInput.AddedCamShapes = list_0;
            ConnectionStrategyInput connectionStrategyInput_ = connectionStrategyInput;
            return smethod_0(connectionStrategyInput_);
        }

        public static CAMShapeTool CreateValidShape(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, CAMShapeTool camshapeTool_2)
        {
            List<CloseShapeTool> list = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ToList();
            list.AddRange(camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.ToList());
            List<CloseShapeTool> list2 = camshapeTool_0.CAMShapeParam.MarkingShapes.ToList();
            list2.AddRange(camshapeTool_1.CAMShapeParam.MarkingShapes.ToList());
            List<CloseShapeTool> list3 = camshapeTool_0.CAMShapeParam.OpenShapes.ToList();
            list3.AddRange(camshapeTool_1.CAMShapeParam.OpenShapes.ToList());
            List<IDrawObject> list4 = camshapeTool_0.CAMShapeParam.CommonCutObjects.ToList();
            list4.AddRange(camshapeTool_1.CAMShapeParam.CommonCutObjects.ToList());
            List<IDrawObject> drawingObjects = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(drawingObjects);
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            closeShapes.AddRange(list);
            CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, list2, list3, list4);
            if (cAMShapeTool == null)
            {
                return null;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = camshapeTool_0.DrawingFillColor;
            cAMShapeTool.CAMShapeParam.ConnectionDataContainer = camshapeTool_2.CAMShapeParam.ConnectionDataContainer;
            return cAMShapeTool;
        }

        private static CAMShapeTool smethod_0(ConnectionStrategyInput connectionStrategyInput_1)
        {
            bool isClickedOnSPorEP = connectionStrategyInput_1.ConnectingResult1.IsClickedOnSPorEP;
            bool isClickedOnSPorEP2 = connectionStrategyInput_1.ConnectingResult2.IsClickedOnSPorEP;
            double hitWidth = GetHitWidth(connectionStrategyInput_1.CamCanvas);
            IConnectionStrategy connectionStrategy;
            if (isClickedOnSPorEP && isClickedOnSPorEP2)
            {
                CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput = new(connectionStrategyInput_1);
                cornerToCornerConnectionStrategyInput.CornerConnectingPoint1 = smethod_5(cornerToCornerConnectionStrategyInput.Point1, hitWidth, cornerToCornerConnectionStrategyInput.ConnectingResult1);
                cornerToCornerConnectionStrategyInput.CornerConnectingPoint2 = smethod_5(cornerToCornerConnectionStrategyInput.Point2, hitWidth, cornerToCornerConnectionStrategyInput.ConnectingResult2);
                connectionStrategy = new CornerToCornerConnection(cornerToCornerConnectionStrategyInput);
            }
            else if (isClickedOnSPorEP)
            {
                CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput = new(connectionStrategyInput_1);
                cornerToEdgeConnectionStrategyInput.CornerConnectingPoint1 = smethod_5(cornerToEdgeConnectionStrategyInput.Point1, hitWidth, cornerToEdgeConnectionStrategyInput.ConnectingResult1);
                connectionStrategy = new CornerToEdgeConnection(cornerToEdgeConnectionStrategyInput);
            }
            else
            {
                connectionStrategy = new EdgeToEdgeConnection(connectionStrategyInput_1);
            }
            CAMShapeTool resultCamshape;
            connectionStrategy.PerfromConnection(out resultCamshape);
            if (resultCamshape != null)
            {
                ConnectionData connectionData_ = resultCamshape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Last();
                if (!smethod_1(connectionData_))
                {
                    resultCamshape = null;
                }
            }
            return resultCamshape;
        }

        protected abstract bool PerfromConnection(out CAMShapeTool resultCamshape);

        private static bool smethod_1(ConnectionData connectionData_0)
        {
            UnitPoint startPoint = connectionData_0.ConnectionLine1.LineParam.StartPoint;
            UnitPoint endPoint = connectionData_0.ConnectionLine2.LineParam.EndPoint;
            LineTool line = LineTool.GetLine(new LineParameter(startPoint, endPoint));
            RectangleF rectangle = line.GetRectangle();
            double mMScan = CommonConstants.MMScan;
            rectangle.Inflate(mMScan, mMScan);
            UnitPoint endPoint2 = connectionData_0.ConnectionLine1.LineParam.EndPoint;
            UnitPoint startPoint2 = connectionData_0.ConnectionLine2.LineParam.StartPoint;
            LineTool line2 = LineTool.GetLine(new LineParameter(endPoint2, startPoint2));
            RectangleF rectangle2 = line2.GetRectangle();
            rectangle2.Inflate(mMScan, mMScan);
            List<IDrawObject> list = connectionData_0.ShapeData1.ListOfRemovedObjects.ToList();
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
            List<IDrawObject> list2 = connectionData_0.ShapeData2.ListOfRemovedObjects.ToList();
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
            LineTool connectionLine = connectionData_0.ConnectionLine1;
            LineTool connectionLine2 = connectionData_0.ConnectionLine2;
            double num = PointHelper.Distance(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            double num2 = PointHelper.Distance(connectionLine.LineParam.EndPoint, connectionLine2.LineParam.StartPoint);
            if (num > num2)
            {
                num = num2;
            }
            double num3 = Math.PI * num * 180.0 / 360.0;
            list = connectionData_0.ShapeData1.ListOfRemovedObjects;
            if (!list.IsNullOrEmpty())
            {
                double num4 = Utils.CalculatePerimeter(list, CommonEnums.eOperationMode.Cutting);
                if (num4 > num3)
                {
                    return false;
                }
            }
            list2 = connectionData_0.ShapeData2.ListOfRemovedObjects;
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

        private static ConnectingResult smethod_2(CamCanvas wpfcamCanvas_0, UnitPoint unitPoint_0, CAMShapeTool camshapeTool_0)
        {
            ConnectingResult connectingResult = new();
            connectingResult.IsClickedOnSPorEP = false;
            connectingResult.ObjectIndex = -1;
            connectingResult.OuterCloseShapeDrawObjects = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
            ConnectingResult connectingResult2 = connectingResult;
            List<IDrawObject> list = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
            if (list.Count == 1 && list[0] is EllipseTool)
            {
                list = EllipseHelper.ConvertEllipseToLines(list[0] as EllipseTool).Cast<IDrawObject>().ToList();
                if (list.Any())
                {
                    List<IDrawObject> outerCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                    connectingResult2.OuterCloseShapeDrawObjects = outerCloseShapeDrawObjects;
                }
            }
            try
            {
                CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
                if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint_0))
                {
                    return connectingResult2;
                }
                double num = GetHitWidth(wpfcamCanvas_0);
                if (num > 3.0)
                {
                    num = 3.0;
                }
                CloseShapeTool closeShapeTool = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloneWithSameId();
                List<IDrawObject> list2 = closeShapeTool.CloseShapeParam.DrawingObjects;
                int num2 = ShapeFinder.smethod_8(closeShapeTool, unitPoint_0, num);
                if (num2 == -1)
                {
                    return connectingResult2;
                }
                if (list2.Count == 1 && list2[0] is EllipseTool)
                {
                    list2 = EllipseHelper.ConvertEllipseToLines(list2[0] as EllipseTool).Cast<IDrawObject>().ToList();
                    if (list2.Any())
                    {
                        list2 = connectingResult2.OuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(list2, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list2);
                        int num3 = ShapeFinder.smethod_8(closeShapeTool, unitPoint_0, num);
                        num2 = num3;
                    }
                }
                else
                {
                    List<IDrawObject> list4 = ShapeHelper.ArrangeShapesInContinuousOrder(list2, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list4);
                    int num4 = ShapeFinder.smethod_8(closeShapeTool, unitPoint_0, num);
                    num2 = num4;
                    connectingResult2.OuterCloseShapeDrawObjects = list4;
                }
                num2 = smethod_3(closeShapeTool, num2, unitPoint_0, num);
                IDrawObject drawObject = list2[num2];
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    ConnectingResult connectingResult3 = new();
                    connectingResult3.IsClickedOnSPorEP = true;
                    connectingResult3.ObjectIndex = num2;
                    connectingResult3.OuterCloseShapeDrawObjects = list2;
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
                            if (drawObject2 is LineTool && drawObject3 is LineTool && LineHelper.FindApparentIntersectPoint(drawObject3 as LineTool, drawObject2 as LineTool, bool_0: true, bool_1: true).IsNaN)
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
                            if (drawObject5 is LineTool && drawObject4 is LineTool && LineHelper.FindApparentIntersectPoint(drawObject4 as LineTool, drawObject5 as LineTool, bool_0: true, bool_1: true).IsNaN)
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                            if ((drawObject5 is CurveTool && drawObject4 is LineTool) || (drawObject4 is CurveTool && drawObject5 is LineTool))
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                            if (drawObject5 is CurveTool && drawObject4 is CurveTool && !IntersectionHelper.CurveCurveIntersectionOrConnected(drawObject5.ShapeParam as CurveParameter, drawObject4.ShapeParam as CurveParameter))
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                connectingResult2.ObjectIndex = num2;
                                return connectingResult2;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    ConnectingResult connectingResult4 = new();
                    connectingResult4.IsClickedOnSPorEP = isClickedOnSPorEP;
                    connectingResult4.ObjectIndex = num2;
                    connectingResult4.OuterCloseShapeDrawObjects = list2;
                    connectingResult2 = connectingResult4;
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return connectingResult2;
        }

        private static int smethod_3(CloseShapeTool closeShapeTool_0, int int_1, UnitPoint unitPoint_0, double double_0)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            IDrawObject idrawObject_ = drawingObjects[int_1];
            if (smethod_4(idrawObject_))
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
                smethod_4(idrawObject_2);
                return num;
            }
            int nextIndex = ShapeHelper.GetNextIndex(int_1, drawingObjects.Count);
            IDrawObject idrawObject_3 = drawingObjects[nextIndex];
            if (smethod_4(idrawObject_3))
            {
                return nextIndex;
            }
            return int_1;
        }

        private static bool smethod_4(IDrawObject idrawObject_0)
        {
            if (!idrawObject_0.ShapeParam.IsGeneratedObject())
            {
                return false;
            }
            if (!(idrawObject_0 is CurveTool))
            {
                return idrawObject_0 is ArcTool;
            }
            return true;
        }

        private static UnitPoint smethod_5(UnitPoint unitPoint_0, double double_0, ConnectingResult connectingResult_0)
        {
            int objectIndex = connectingResult_0.ObjectIndex;
            if (objectIndex.Equals(-1))
            {
                return UnitPoint.Empty;
            }
            if (!connectingResult_0.OuterCloseShapeDrawObjects.Any())
            {
                return UnitPoint.Empty;
            }
            List<IDrawObject> outerCloseShapeDrawObjects = connectingResult_0.OuterCloseShapeDrawObjects;
            IDrawObject drawObject = outerCloseShapeDrawObjects[objectIndex];
            IDrawObject drawObject2 = null;
            IDrawObject drawObject3 = null;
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
            if (drawObject2 is LineTool && drawObject3 is LineTool)
            {
                return ExtendObjectForLineLine(drawObject2 as LineTool, drawObject3 as LineTool);
            }
            if (drawObject2 is CurveTool && drawObject3 is LineTool)
            {
                return ExtendObjectForCurveLine(drawObject2 as CurveTool, drawObject3 as LineTool);
            }
            if (drawObject2 is LineTool && drawObject3 is CurveTool)
            {
                return ExtendObjectForLineCurve(drawObject2 as LineTool, drawObject3 as CurveTool);
            }
            return UnitPoint.Empty;
        }

        protected CAMShapeTool CreateLightCamShape(List<IDrawObject> list_0)
        {
            CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
            List<CloseShapeTool> list = new();
            list.Add(item);
            return CAMShapeTool.CreateCAMShape(list, null, null);
        }

        protected bool IsValidConnectionData(ConnectionData connectionData_0, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1)
        {
            LineTool connectionLine = connectionData_0.ConnectionLine1;
            LineTool connectionLine2 = connectionData_0.ConnectionLine2;
            if (connectionLine != null && connectionLine2 != null)
            {
                if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count > 1)
                {
                    List<IDrawObject> list = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
                    if (connectionData_0.ShapeData1.EffectiveObject1 != null)
                    {
                        list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.Id == connectionData_0.ShapeData1.EffectiveObject1.Id);
                    }
                    if (connectionData_0.ShapeData1.EffectiveObject2 != null)
                    {
                        list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.Id == connectionData_0.ShapeData1.EffectiveObject2.Id);
                    }
                    if (IsLineIntersecting(list, connectionLine.LineParam) || IsLineIntersecting(list, connectionLine2.LineParam))
                    {
                        return false;
                    }
                }
                if (camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count > 1)
                {
                    List<IDrawObject> list2 = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
                    if (connectionData_0.ShapeData2.EffectiveObject1 != null)
                    {
                        list2.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.Id == connectionData_0.ShapeData2.EffectiveObject1.Id);
                    }
                    if (connectionData_0.ShapeData2.EffectiveObject2 != null)
                    {
                        list2.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.Id == connectionData_0.ShapeData2.EffectiveObject2.Id);
                    }
                    if (IsLineIntersecting(list2, connectionLine.LineParam) || IsLineIntersecting(list2, connectionLine2.LineParam))
                    {
                        return false;
                    }
                }
                List<IDrawObject> list3 = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList();
                list3.AddRange(camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList());
                if (!IsLineIntersecting(list3, connectionLine.LineParam) && !IsLineIntersecting(list3, connectionLine2.LineParam))
                {
                    List<CAMShapeTool> list_0 = ConnectionStrategyInput.CamCanvas.DataModel.DrawingObjects.Cast<CAMShapeTool>().ToList();
                    method_0(list_0, camshapeTool_0);
                    method_0(list_0, camshapeTool_1);
                    if (!ConnectionStrategyInput.AddedCamShapes.IsNullOrEmpty())
                    {
                        ConnectionStrategyInput.AddedCamShapes.ForEach((CAMShapeTool camshapeTool_2) =>
                        {
                            method_0(list_0, camshapeTool_2);
                        });
                    }
                    int num = 0;
                    while (true)
                    {
                        if (num < list_0.Count)
                        {
                            List<IDrawObject> drawingObjects = list_0[num].CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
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

        private bool IsLineIntersecting(IEnumerable<IDrawObject> drawingObjects, LineParameter lineParameter)
        {
            CollisionStatus collisionStatus = new();
            foreach (IDrawObject drawingObject in drawingObjects)
            {
                switch (drawingObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        collisionStatus = ShapeIntersectionHelperExtended.LineCurveIntersection(lineParameter, drawingObject.ShapeParam as CurveParameter, CommonConstants.IntersectionTestTolerance);
                        break;
                    case CommonEnums.eShape.Line:
                        collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersection(drawingObject.ShapeParam as LineParameter, lineParameter, CommonConstants.LineIntersectionTestTolerance);
                        break;
                    case CommonEnums.eShape.Circle:
                        collisionStatus = ShapeIntersectionHelperExtended.LineCircleIntersection(lineParameter, drawingObject.ShapeParam as CircleParameter, CommonConstants.IntersectionTestTolerance);
                        break;
                    case CommonEnums.eShape.Arc:
                        {
                            CurveParameter curveParameter = (drawingObject.ShapeParam as ArcParameter).GetCurveParameter();
                            collisionStatus = ShapeIntersectionHelperExtended.LineCurveIntersection(lineParameter, curveParameter, CommonConstants.IntersectionTestTolerance);
                            break;
                        }
                    default:
                        {
                            UnitPoint[] polylinePoints2 = drawingObject.GetPolylinePoints(isAllPoints: true);
                            for (int j = 0; j < polylinePoints2.Length - 1; j++)
                            {
                                LineParameter fixedLine2 = new(polylinePoints2[j], polylinePoints2[j + 1]);
                                collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersection(fixedLine2, lineParameter, CommonConstants.LineIntersectionTestTolerance);
                                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                                {
                                    break;
                                }
                            }
                            break;
                        }
                    case CommonEnums.eShape.PolyLine:
                        {
                            PolyLineTool polyLineTool = drawingObject as PolyLineTool;
                            List<UnitPoint> polylinePoints = polyLineTool.PolyLineParam.PolylinePoints;
                            for (int i = 0; i < polylinePoints.Count - 1; i++)
                            {
                                LineParameter fixedLine = new(polylinePoints[i], polylinePoints[i + 1]);
                                collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersection(fixedLine, lineParameter, CommonConstants.LineIntersectionTestTolerance);
                                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                                {
                                    break;
                                }
                            }
                            break;
                        }
                }
                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                {
                    break;
                }
            }
            return collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection;
        }

        private void method_0(List<CAMShapeTool> list_0, CAMShapeTool camshapeTool_0)
        {
            if (list_0.Contains(camshapeTool_0))
            {
                list_0.Remove(camshapeTool_0);
            }
            else if (!camshapeTool_0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camshapeTool_0.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes.ForEach((CAMShapeTool item) =>
                {
                    list_0.Remove(item);
                });
            }
        }

        protected List<PossibleConnectionObject> GetPointOnShapeV2(UnitPoint unitPoint_0, UnitPoint unitPoint_1, List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            double double_0 = GetHitWidth();
            LineParameter lineParam = new(unitPoint_0, unitPoint_1);
            List<PossibleConnectionObject> list = new();
            List<PossibleConnectionObject> list2 = new();
            using (List<IDrawObject>.Enumerator enumerator = list_0.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Predicate<UnitPoint> predicate = null;
                    IDrawObject idrawObject_0 = enumerator.Current;
                    List<UnitPoint> intersectingPoint = GetIntersectingPoint(idrawObject_0, lineParam);
                    predicate = (UnitPoint unitPoint_5) => !ShapeHelper.smethod_105(idrawObject_0, unitPoint_5, double_0);
                    intersectingPoint.RemoveAll(predicate);
                    if (intersectingPoint.Count > 0)
                    {
                        UnitPoint unitPoint_2 = intersectingPoint.OrderBy((UnitPoint unitPoint) => PointHelper.Distance(unitPoint_1.XWhole, unitPoint_1.YWhole, unitPoint.XWhole, unitPoint.YWhole, bool_0: true)).ToList().First();
                        list2.Add(new PossibleConnectionObject(idrawObject_0, unitPoint_2));
                    }
                }
            }
            if (list2.Count == 0)
            {
                return null;
            }
            PossibleConnectionObject possibleConnectionObject = list2.OrderBy((PossibleConnectionObject possibleConnectionObject_0) => PointHelper.Distance(unitPoint_1.XWhole, unitPoint_1.YWhole, possibleConnectionObject_0.IntersectingPoint.XWhole, possibleConnectionObject_0.IntersectingPoint.YWhole, bool_0: true)).ToList().First();
            UnitPoint unitPoint_3 = possibleConnectionObject.IntersectingPoint;
            list.Add(possibleConnectionObject);
            list2.Clear();
            using (List<IDrawObject>.Enumerator enumerator2 = list_1.GetEnumerator())
            {
                while (enumerator2.MoveNext())
                {
                    Predicate<UnitPoint> predicate2 = null;
                    IDrawObject idrawObject_1 = enumerator2.Current;
                    List<UnitPoint> intersectingPoint2 = GetIntersectingPoint(idrawObject_1, lineParam);
                    predicate2 = (UnitPoint unitPoint_5) => !ShapeHelper.smethod_105(idrawObject_1, unitPoint_5, double_0);
                    intersectingPoint2.RemoveAll(predicate2);
                    if (intersectingPoint2.Count > 0)
                    {
                        UnitPoint unitPoint_4 = intersectingPoint2.OrderBy((UnitPoint unitPoint) => PointHelper.Distance(unitPoint_3.XWhole, unitPoint_3.YWhole, unitPoint.XWhole, unitPoint.YWhole, bool_0: true)).First();
                        list2.Add(new PossibleConnectionObject(idrawObject_1, unitPoint_4));
                    }
                }
            }
            if (list2.Count == 0)
            {
                return null;
            }
            PossibleConnectionObject item = list2.OrderBy((PossibleConnectionObject possibleConnectionObject_0) => PointHelper.Distance(unitPoint_3.XWhole, unitPoint_3.YWhole, possibleConnectionObject_0.IntersectingPoint.XWhole, possibleConnectionObject_0.IntersectingPoint.YWhole, bool_0: true)).First();
            list.Add(item);
            return list;
        }

        protected static List<UnitPoint> GetIntersectingPoint(IDrawObject drawObject, LineParameter lineParam)
        {
            List<UnitPoint> list_0 = new();
            LightLineParameter lightLineParameter = new(lineParam);
            switch (drawObject.ObjectType)
            {
                case CommonEnums.eShape.Line:
                    {
                        LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
                        UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParam.StartPoint, lineParam.EndPoint, bool_0: false, bool_1: true);
                        if (!(unitPoint3 == UnitPoint.Empty))
                        {
                            list_0.Add(unitPoint3);
                        }
                        break;
                    }
                case CommonEnums.eShape.Circle:
                    {
                        double double_ = 0.0;
                        double double_2 = 0.0;
                        double double_3 = 0.0;
                        double double_4 = 0.0;
                        CircleParameter circleParameter = drawObject.ShapeParam as CircleParameter;
                        int num3 = CircleHelper.CircleLineIntersects(circleParameter.CenterPoint.XWhole, circleParameter.CenterPoint.YWhole, circleParameter.Radius, lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, ref double_, ref double_2, ref double_3, ref double_4);
                        if (num3 > 0)
                        {
                            list_0.Add(new UnitPoint(double_, double_2));
                            list_0.Add(new UnitPoint(double_3, double_4));
                        }
                        break;
                    }
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Curve:
                    {
                        LightCurveParameter curve;
                        if (drawObject.ObjectType == CommonEnums.eShape.Arc)
                        {
                            curve = (drawObject as ArcTool).ArcParam.GetLightCurveParameter();
                        }
                        else
                        {
                            CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
                            curve = new LightCurveParameter(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
                        }
                        UnitPoint iP = UnitPoint.Empty;
                        UnitPoint iP2 = UnitPoint.Empty;
                        double num = LineHelper.LineAngleR(lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, 0.0);
                        UnitPoint unitPoint = HitUtil.LineEndpointFloating(lineParam.StartPoint, num, 10000.0, bool_0: false);
                        UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(lineParam.StartPoint, num + Math.PI, 10000.0, bool_0: false);
                        LightLineParameter line = new(unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole);
                        int num2 = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
                        if (num2 > 0)
                        {
                            list_0.Add(iP);
                            list_0.Add(iP2);
                        }
                        break;
                    }
                case CommonEnums.eShape.Ellipse:
                    {
                        EllipseTool ellipseTool_ = drawObject as EllipseTool;
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipseTool_, LineTool.GetLine(lineParam), bool_0: true, bool_1: true);
                        if (intersectionPoint.Count > 0)
                        {
                            UnitPoint item = intersectionPoint.OrderBy((UnitPoint unitPoint_0) => PointHelper.Distance(lineParam.StartPoint, unitPoint_0)).First();
                            list_0.Add(item);
                        }
                        break;
                    }
                case CommonEnums.eShape.PolyLine:
                    {
                        PolyLineTool polyLineTool = drawObject as PolyLineTool;
                        List<UnitPoint> list_1 = polyLineTool.PolyLineParam.PolylinePoints;
                        Parallel.For(0, list_1.Count - 1, (int int_0) =>
                        {
                            UnitPoint unitPoint_ = UnitPoint.Empty;
                            LineHelper.LinesIntersect(list_1[int_0], list_1[int_0 + 1], lineParam.StartPoint, lineParam.EndPoint, ref unitPoint_, bool_0: false, bool_1: true);
                            if (!unitPoint_.IsEmpty)
                            {
                                list_0.Add(unitPoint_);
                            }
                        });
                        break;
                    }
            }
            return list_0;
        }

        protected static double GetHitWidth(CommonCanvas wpfcommonCanvas_0)
        {
            double double_0 = 1.0;
            wpfcommonCanvas_0.Dispatcher.EnsureUIThreadSync(() =>
            {
                double_0 = wpfcommonCanvas_0.CoOrdinateSys.GetHitWidth();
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

        protected List<IDrawObject> GetEffectingAndCornerShapes(ConnectingResult connectingResult_0, UnitPoint unitPoint_0, double double_0)
        {
            int objectIndex = connectingResult_0.ObjectIndex;
            if (objectIndex.Equals(-1))
            {
                return null;
            }
            if (!connectingResult_0.OuterCloseShapeDrawObjects.Any())
            {
                return null;
            }
            List<IDrawObject> outerCloseShapeDrawObjects = connectingResult_0.OuterCloseShapeDrawObjects;
            IDrawObject drawObject = outerCloseShapeDrawObjects[objectIndex];
            List<IDrawObject> result = null;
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
                    List<IDrawObject> list = new();
                    list.Add(drawObject2);
                    list.Add(drawObject3);
                    result = list;
                }
            }
            else
            {
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                IDrawObject drawObject4 = null;
                IDrawObject drawObject5 = null;
                if (startPoint.IsConnected(unitPoint_0, double_0))
                {
                    int previousIndex2 = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    if (previousIndex2 < 0)
                    {
                        return null;
                    }
                    IDrawObject idrawObject_ = outerCloseShapeDrawObjects[previousIndex2];
                    if (ShapeHelper.GetEndPoint(idrawObject_).IsConnected(endPoint, double_0))
                    {
                        drawObject4 = outerCloseShapeDrawObjects[previousIndex2].CloneDrawingObjectWithSameId();
                        drawObject5 = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                else
                {
                    if (!endPoint.IsConnected(unitPoint_0, double_0))
                    {
                        return null;
                    }
                    int nextIndex2 = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
                    IDrawObject idrawObject_2 = outerCloseShapeDrawObjects[nextIndex2];
                    if (ShapeHelper.GetStartPoint(idrawObject_2).IsConnected(endPoint, double_0))
                    {
                        drawObject5 = outerCloseShapeDrawObjects[nextIndex2].CloneDrawingObjectWithSameId();
                        drawObject4 = drawObject.CloneDrawingObjectWithSameId();
                    }
                }
                if (drawObject4 != null && drawObject5 != null)
                {
                    List<IDrawObject> list2 = new();
                    list2.Add(drawObject4);
                    list2.Add(drawObject5);
                    result = list2;
                }
            }
            return result;
        }

        protected static UnitPoint ExtendObjectForLineLine(LineTool lineTool_0, LineTool lineTool_1, bool bool_0 = true)
        {
            if (lineTool_1 != null && lineTool_0 != null)
            {
                LineParameter lineParam = lineTool_0.LineParam;
                LineParameter lineParam2 = lineTool_1.LineParam;
                UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
                if (unitPoint.IsNaN)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = unitPoint;
                if (bool_0)
                {
                    lineParam.EndPoint = unitPoint;
                    lineParam2.StartPoint = unitPoint;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected static UnitPoint ExtendObjectForLineCurve(LineTool lineTool_0, CurveTool curveTool_0, bool bool_0 = true)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            if (lineTool_0 != null && curveTool_0 != null)
            {
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_, ref unitPoint_2, bool_0: false) == 0)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = unitPoint_;
                CurveParameter curveParameter = curveTool_0.CurveParam;
                LineParameter lineParameter = lineTool_0.LineParam;
                if (bool_0)
                {
                    curveParameter.StartPoint = unitPoint_;
                    lineParameter.EndPoint = unitPoint_;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected static UnitPoint ExtendObjectForCurveLine(CurveTool curveTool_0, LineTool lineTool_0, bool bool_0 = true)
        {
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            if (curveTool_0 != null && lineTool_0 != null)
            {
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_, ref unitPoint_2, bool_0: false) == 0)
                {
                    return UnitPoint.Null;
                }
                UnitPoint result = unitPoint_;
                CurveParameter curveParameter = curveTool_0.CurveParam;
                LineParameter lineParameter = lineTool_0.LineParam;
                if (bool_0)
                {
                    curveParameter.EndPoint = unitPoint_;
                    lineParameter.StartPoint = unitPoint_;
                }
                return result;
            }
            return UnitPoint.Null;
        }

        protected bool IsPossibleValidCornerConnectionBetween(List<IDrawObject> list_0)
        {
            IDrawObject drawObject = list_0.First();
            IDrawObject drawObject2 = list_0.Last();
            UnitPoint empty;
            if (drawObject is LineTool && drawObject2 is LineTool)
            {
                empty = ExtendObjectForLineLine(drawObject as LineTool, drawObject2 as LineTool, bool_0: false);
                if (empty == UnitPoint.Null)
                {
                    return false;
                }
            }
            else if (drawObject is CurveTool && drawObject2 is LineTool)
            {
                empty = ExtendObjectForCurveLine(drawObject as CurveTool, drawObject2 as LineTool, bool_0: false);
                if (empty == UnitPoint.Null)
                {
                    return false;
                }
            }
            else if (drawObject2 is CurveTool && drawObject is LineTool)
            {
                empty = ExtendObjectForLineCurve(drawObject as LineTool, drawObject2 as CurveTool, bool_0: false);
                if (empty == UnitPoint.Null)
                {
                    return false;
                }
            }
            return true;
        }

        protected double GetRoundedSweepAngle(double double_0)
        {
            return double_0.RoundToSmallPrecision() % 360.0;
        }

        protected List<LineTool> CreateConnectionLines(LineTool lineTool_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            LineParameter lineToConnect = ConnectPartCommandHelper.GetLineToConnect(idrawObject_0, idrawObject_1, lineTool_0.LineParam, unitPoint_0, unitPoint_1);
            if (!lineToConnect.StartPoint.IsEmpty && !lineToConnect.EndPoint.IsEmpty)
            {
                LineTool item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect) as LineTool;
                List<LineTool> list = new();
                list.Add(item);
                return list;
            }
            return null;
        }

    }
}
