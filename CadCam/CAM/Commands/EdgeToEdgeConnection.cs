using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class EdgeToEdgeConnection : IConnectionStrategy
    {
        public EdgeToEdgeConnection(ConnectionStrategyInput connectionStrategyInput_1)
            : base(connectionStrategyInput_1)
        {
        }

        protected override bool PerfromConnection(out CAMShapeTool resultCamshape)
        {
            resultCamshape = method_1(ConnectionStrategyInput);
            return resultCamshape != null;
        }

        private CAMShapeTool method_1(ConnectionStrategyInput connectionStrategyInput_1)
        {
            int connectionIndex = connectionStrategyInput_1.ConnectionIndex;
            CamCanvas camCanvas = connectionStrategyInput_1.CamCanvas;
            CAMShapeTool camShape = connectionStrategyInput_1.CamShape1;
            CAMShapeTool camShape2 = connectionStrategyInput_1.CamShape2;
            ConnectingResult connectingResult = connectionStrategyInput_1.ConnectingResult1;
            ConnectingResult connectingResult2 = connectionStrategyInput_1.ConnectingResult2;
            UnitPoint point = connectionStrategyInput_1.Point1;
            UnitPoint point2 = connectionStrategyInput_1.Point2;
            ConnectionData connectionData_ = method_2(point, point2, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects);
            if (connectionData_ == null)
            {
                return null;
            }
            if (connectionData_.ConnectionLine1 != null && connectionData_.ConnectionLine2 != null)
            {
                LineTool connectionLine = connectionData_.ConnectionLine1;
                LineTool connectionLine2 = connectionData_.ConnectionLine2;
                if (!method_3(camShape, camShape2, connectionData_))
                {
                    return null;
                }
                if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(camCanvas, camShape, camShape2, connectionLine, connectionLine2))
                {
                    return null;
                }
                UnitPoint unitPoint_ = UnitPoint.Null;
                UnitPoint unitPoint_2 = UnitPoint.Null;
                List<PossibleConnectionObject> pointOnShapeV = GetPointOnShapeV2(point, point2, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects);
                if (!pointOnShapeV.IsNullOrEmpty())
                {
                    unitPoint_ = pointOnShapeV.First().IntersectingPoint;
                    unitPoint_2 = pointOnShapeV.Last().IntersectingPoint;
                }
                List<IDrawObject> list = ConnectPartCommandHelper.UpdateCloseShape(connectingResult.OuterCloseShapeDrawObjects, connectionData_.ShapeData1.EffectiveObject1, connectionData_.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint_, bool_0: true, ref connectionData_);
                List<IDrawObject> collection = ConnectPartCommandHelper.UpdateCloseShape(connectingResult2.OuterCloseShapeDrawObjects, connectionData_.ShapeData2.EffectiveObject1, connectionData_.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint_2, bool_0: false, ref connectionData_);
                list.AddRange(collection);
                list.Add(connectionLine);
                list.Add(connectionLine2);
                CAMShapeTool cAMShapeTool = CreateLightCamShape(list);
                cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
                cAMShapeTool.DrawingFillColor = camShape.DrawingFillColor;
                if (!camShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(camShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
                }
                if (!camShape2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(camShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
                    }
                    else
                    {
                        cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange(new List<ConnectionData>(camShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList));
                    }
                }
                if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connectionData_.ConnectionIndex = connectionIndex;
                    connectionData_.ParticipantCamShapes.Add(camShape);
                    connectionData_.ParticipantCamShapes.Add(camShape2);
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(new List<ConnectionData> { connectionData_ });
                }
                else
                {
                    connectionData_.ConnectionIndex = connectionIndex;
                    ConnectionData connectionData = connectionData_;
                    if (camShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        connectionData_.ParticipantCamShapes.Add(camShape);
                    }
                    else
                    {
                        ConnectionData connectionData2 = camShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                        if (connectionData2 != null)
                        {
                            connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
                        }
                    }
                    if (camShape2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        connectionData_.ParticipantCamShapes.Add(camShape2);
                    }
                    else
                    {
                        ConnectionData connectionData3 = camShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                        if (connectionData3 != null)
                        {
                            connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                        }
                    }
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_);
                }
                return cAMShapeTool;
            }
            return null;
        }

        private ConnectionData method_2(UnitPoint unitPoint_0, UnitPoint unitPoint_1, List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            double lineOffset = ConnectionStrategyInput.LineOffset;
            ConnectionData connectionData = new();
            connectionData.ShapeData1.CamShapeId = ConnectionStrategyInput.CamShape1.UniqueID;
            connectionData.ShapeData2.CamShapeId = ConnectionStrategyInput.CamShape2.UniqueID;
            ConnectionData connectionData2 = connectionData;
            List<LineTool> connectingLinesFromPoints = GetConnectingLinesFromPoints(unitPoint_0, unitPoint_1, lineOffset);
            LineTool lineTool = connectingLinesFromPoints[0];
            LineTool lineTool2 = connectingLinesFromPoints[1];
            List<PossibleConnectionObject> pointOnShapeV = GetPointOnShapeV2(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, list_0, list_1);
            if (pointOnShapeV.IsNullOrEmpty())
            {
                return null;
            }
            LineParameter lineParameter = null;
            if (pointOnShapeV.Any())
            {
                PossibleConnectionObject possibleConnectionObject = pointOnShapeV.First();
                PossibleConnectionObject possibleConnectionObject2 = pointOnShapeV.Last();
                connectionData2.ShapeData1.EffectiveObject1 = possibleConnectionObject.DrawObject.CloneDrawingObjectWithSameId();
                connectionData2.ShapeData2.EffectiveObject1 = possibleConnectionObject2.DrawObject.CloneDrawingObjectWithSameId();
                lineParameter = new LineParameter(possibleConnectionObject.IntersectingPoint, possibleConnectionObject2.IntersectingPoint);
            }
            List<PossibleConnectionObject> pointOnShapeV2 = GetPointOnShapeV2(lineTool2.LineParam.EndPoint, lineTool2.LineParam.StartPoint, list_0, list_1);
            if (pointOnShapeV2.IsNullOrEmpty())
            {
                return null;
            }
            if (pointOnShapeV2.Any())
            {
                PossibleConnectionObject possibleConnectionObject3 = pointOnShapeV2.First();
                PossibleConnectionObject possibleConnectionObject4 = pointOnShapeV2.Last();
                if (!connectionData2.ShapeData1.EffectiveObject1.Id.Equals(possibleConnectionObject3.DrawObject.Id))
                {
                    connectionData2.ShapeData1.EffectiveObject2 = possibleConnectionObject3.DrawObject.CloneDrawingObjectWithSameId();
                }
                if (!connectionData2.ShapeData2.EffectiveObject1.Id.Equals(possibleConnectionObject4.DrawObject.Id))
                {
                    connectionData2.ShapeData2.EffectiveObject2 = possibleConnectionObject4.DrawObject.CloneDrawingObjectWithSameId();
                }
                LineParameter lineParameter2 = new(possibleConnectionObject4.IntersectingPoint, possibleConnectionObject3.IntersectingPoint);
                LineTool connectionLine = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter) as LineTool;
                LineTool connectionLine2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2) as LineTool;
                connectionData2.ConnectionLine1 = connectionLine;
                connectionData2.ConnectionLine2 = connectionLine2;
                if (connectionData2.ShapeData1.EffectiveObject2 == null)
                {
                    Merge merge = new();
                    merge.ConnectionPoint1 = lineParameter.StartPoint;
                    merge.ConnectionPoint2 = lineParameter2.EndPoint;
                    Merge revertConnectionType = merge;
                    connectionData2.ShapeData1.RevertConnectionType = revertConnectionType;
                }
                if (connectionData2.ShapeData2.EffectiveObject2 == null)
                {
                    Merge merge2 = new();
                    merge2.ConnectionPoint1 = lineParameter2.StartPoint;
                    merge2.ConnectionPoint2 = lineParameter.EndPoint;
                    Merge revertConnectionType2 = merge2;
                    connectionData2.ShapeData2.RevertConnectionType = revertConnectionType2;
                }
            }
            return connectionData2;
        }

        public static List<LineTool> GetConnectingLinesFromPoints(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0)
        {
            double num = LineHelper.LineAngle(unitPoint_0, unitPoint_1);
            double_0 /= 2.0;
            double double_1 = ConversionHelper.DegressToRadians(num + 90.0);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_0, double_1, double_0, bool_0: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_1, double_1, double_0, bool_0: false);
            double double_2 = ConversionHelper.DegressToRadians(num - 90.0);
            UnitPoint p3 = HitUtil.LineEndpointFloating(unitPoint_1, double_2, double_0, bool_0: false);
            UnitPoint p4 = HitUtil.LineEndpointFloating(unitPoint_0, double_2, double_0, bool_0: false);
            LineTool item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2)) as LineTool;
            LineTool item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p3, p4)) as LineTool;
            List<LineTool> list = new();
            list.Add(item);
            list.Add(item2);
            return list;
        }

        private bool method_3(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, ConnectionData connectionData_0)
        {
            return IsValidConnectionData(connectionData_0, camshapeTool_0, camshapeTool_1);
        }
    }
}
