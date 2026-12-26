using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class EdgeToEdgeConnection(ConnectionStrategyInput connectionStrategyInput1) : ConnectionStrategy(connectionStrategyInput1)
    {
        protected override bool TryConnect(out CAMShapeTool? resultCamshape)
        {
            resultCamshape = Method_1(ConnectionStrategyInput);
            return resultCamshape != null;
        }

        private CAMShapeTool? Method_1(ConnectionStrategyInput connectionStrategyInput)
        {
            int connectionIndex = connectionStrategyInput.ConnectionIndex;
            CamCanvas camCanvas = connectionStrategyInput.CamCanvas;
            CAMShapeTool camShape = connectionStrategyInput.CamShape1;
            CAMShapeTool camShape2 = connectionStrategyInput.CamShape2;
            ConnectingResult connectingResult = connectionStrategyInput.ConnectingResult1;
            ConnectingResult connectingResult2 = connectionStrategyInput.ConnectingResult2;
            UnitPoint point = connectionStrategyInput.Point1;
            UnitPoint secondUnitPoint = connectionStrategyInput.Point2;
            ConnectionData? connectionData_ = Method2(point, secondUnitPoint, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects);
            if (connectionData_ == null)
            {
                return null;
            }
            if (connectionData_.ConnectionLine1 != null && connectionData_.ConnectionLine2 != null)
            {
                LineTool connectionLine = connectionData_.ConnectionLine1;
                LineTool connectionLine2 = connectionData_.ConnectionLine2;
                if (!Method3(camShape, camShape2, connectionData_))
                {
                    return null;
                }
                if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(camCanvas, camShape, camShape2, connectionLine, connectionLine2))
                {
                    return null;
                }
                UnitPoint unitPoint_ = UnitPoint.Null;
                UnitPoint unitPoint = UnitPoint.Null;
                IReadOnlyList<PossibleConnectionObject> pointOnShapeV = FindIntersectionsOnShapes(point, secondUnitPoint, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects);
                if (!pointOnShapeV.IsNullOrEmpty())
                {
                    unitPoint_ = pointOnShapeV[0].IntersectingPoint;
                    unitPoint = pointOnShapeV[^1].IntersectingPoint;
                }
                List<IDrawObject> list = ConnectPartCommandHelper.UpdateCloseShape(connectingResult.OuterCloseShapeDrawObjects, connectionData_.ShapeData1.RequireEffectiveObject1(), connectionData_.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint_, bool0: true, ref connectionData_);
                List<IDrawObject> collection = ConnectPartCommandHelper.UpdateCloseShape(connectingResult2.OuterCloseShapeDrawObjects, connectionData_.ShapeData2.RequireEffectiveObject1(), connectionData_.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint, bool0: false, ref connectionData_);
                list.AddRange(collection);
                list.Add(connectionLine);
                list.Add(connectionLine2);
                CAMShapeTool? cAMShapeTool = CreateLightCamShape(list);
                if (cAMShapeTool == null)
                {
                    return null;
                }
                cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
                cAMShapeTool.DrawingFillColor = camShape.DrawingFillColor;
                if (!camShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. camShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
                if (!camShape2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. camShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                    }
                    else
                    {
                        cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. camShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                    }
                }
                if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connectionData_.ConnectionIndex = connectionIndex;
                    connectionData_.ParticipantCamShapes.Add(camShape);
                    connectionData_.ParticipantCamShapes.Add(camShape2);
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([connectionData_]);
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
                        ConnectionData? connectionData2 = camShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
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
                        ConnectionData? connectionData3 = camShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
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

        private ConnectionData? Method2(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            double lineOffset = ConnectionStrategyInput.LineOffset;
            ConnectionData connectionData = new();
            connectionData.ShapeData1.CamShapeId = ConnectionStrategyInput.CamShape1.UniqueID;
            connectionData.ShapeData2.CamShapeId = ConnectionStrategyInput.CamShape2.UniqueID;
            ConnectionData connectionData2 = connectionData;
            IReadOnlyList<LineTool> connectingLinesFromPoints = GetConnectingLinesFromPoints(firstUnitPoint, secondUnitPoint, lineOffset);
            LineTool lineTool = connectingLinesFromPoints[0];
            LineTool line = connectingLinesFromPoints[1];
            IReadOnlyList<PossibleConnectionObject> pointOnShapeV = FindIntersectionsOnShapes(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, firstDrawObjects, secondDrawObjects);
            if (pointOnShapeV.IsNullOrEmpty())
            {
                return null;
            }
            PossibleConnectionObject possibleConnectionObject = pointOnShapeV[0];
            PossibleConnectionObject possibleConnectionObject2 = pointOnShapeV[^1];
            connectionData2.ShapeData1.EffectiveObject1 = possibleConnectionObject.DrawObject.CloneDrawingObjectWithSameId();
            connectionData2.ShapeData2.EffectiveObject1 = possibleConnectionObject2.DrawObject.CloneDrawingObjectWithSameId();
            LineParameter lineParameter = new(possibleConnectionObject.IntersectingPoint, possibleConnectionObject2.IntersectingPoint);
            IReadOnlyList<PossibleConnectionObject> pointOnShapeV2 = FindIntersectionsOnShapes(line.LineParam.EndPoint, line.LineParam.StartPoint, firstDrawObjects, secondDrawObjects);
            if (pointOnShapeV2.IsNullOrEmpty())
            {
                return null;
            }
            PossibleConnectionObject possibleConnectionObject3 = pointOnShapeV2[0];
            PossibleConnectionObject possibleConnectionObject4 = pointOnShapeV2[^1];
            if (!connectionData2.ShapeData1.EffectiveObject1.Id.Equals(possibleConnectionObject3.DrawObject.Id, System.StringComparison.Ordinal))
            {
                connectionData2.ShapeData1.EffectiveObject2 = possibleConnectionObject3.DrawObject.CloneDrawingObjectWithSameId();
            }
            if (!connectionData2.ShapeData2.EffectiveObject1.Id.Equals(possibleConnectionObject4.DrawObject.Id, System.StringComparison.Ordinal))
            {
                connectionData2.ShapeData2.EffectiveObject2 = possibleConnectionObject4.DrawObject.CloneDrawingObjectWithSameId();
            }
            LineParameter shapeParam = new(possibleConnectionObject4.IntersectingPoint, possibleConnectionObject3.IntersectingPoint);
            LineTool connectionLine = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
            LineTool connectionLine2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, shapeParam);
            connectionData2.ConnectionLine1 = connectionLine;
            connectionData2.ConnectionLine2 = connectionLine2;
            if (connectionData2.ShapeData1.EffectiveObject2 == null)
            {
                Merge merge = new()
                {
                    ConnectionPoint1 = lineParameter.StartPoint,
                    ConnectionPoint2 = shapeParam.EndPoint
                };
                Merge revertConnectionType = merge;
                connectionData2.ShapeData1.RevertConnectionType = revertConnectionType;
            }
            if (connectionData2.ShapeData2.EffectiveObject2 == null)
            {
                Merge merge2 = new()
                {
                    ConnectionPoint1 = shapeParam.StartPoint,
                    ConnectionPoint2 = lineParameter.EndPoint
                };
                Merge revertConnectionType2 = merge2;
                connectionData2.ShapeData2.RevertConnectionType = revertConnectionType2;
            }
            return connectionData2;
        }

        public static IReadOnlyList<LineTool> GetConnectingLinesFromPoints(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double lineOffset)
        {
            double num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
            lineOffset /= 2.0;
            double double_1 = ConversionHelper.DegressToRadians(num + 90.0);
            UnitPoint p = HitUtil.LineEndpointFloating(firstUnitPoint, double_1, lineOffset, roundToWhole: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(secondUnitPoint, double_1, lineOffset, roundToWhole: false);
            double double_2 = ConversionHelper.DegressToRadians(num - 90.0);
            UnitPoint p3 = HitUtil.LineEndpointFloating(secondUnitPoint, double_2, lineOffset, roundToWhole: false);
            UnitPoint p4 = HitUtil.LineEndpointFloating(firstUnitPoint, double_2, lineOffset, roundToWhole: false);
            LineTool item = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p, p2));
            LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p3, p4));
            List<LineTool> list = [item, shape];
            return list;
        }

        private bool Method3(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, ConnectionData connectionData)
        {
            return IsValidConnectionData(connectionData, firstCamShape, secondCamShape);
        }
    }
}
