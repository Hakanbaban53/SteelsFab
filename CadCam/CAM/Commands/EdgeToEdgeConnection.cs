using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class EdgeToEdgeConnection(ConnectionStrategyInput input) : ConnectionStrategy(input)
    {
        protected override bool TryConnect(out CAMShapeTool? resultCamshape)
        {
            resultCamshape = BuildConnectedShape(ConnectionStrategyInput);
            return resultCamshape != null;
        }

        private CAMShapeTool? BuildConnectedShape(ConnectionStrategyInput connectionStrategyInput)
        {
            int connectionIndex = connectionStrategyInput.ConnectionIndex;
            CamCanvas camCanvas = connectionStrategyInput.CamCanvas;
            CAMShapeTool firstShape = connectionStrategyInput.CamShape1;
            CAMShapeTool secondShape = connectionStrategyInput.CamShape2;
            ConnectingResult firstResult = connectionStrategyInput.ConnectingResult1;
            ConnectingResult secondResult = connectionStrategyInput.ConnectingResult2;
            UnitPoint firstUnitPoint = connectionStrategyInput.Point1;
            UnitPoint secondUnitPoint = connectionStrategyInput.Point2;
            ConnectionData? connection = CreateConnectionData(firstUnitPoint, secondUnitPoint, firstResult.OuterCloseShapeDrawObjects, secondResult.OuterCloseShapeDrawObjects);
            if (connection == null)
            {
                return null;
            }
            if (connection.ConnectionLine1 != null && connection.ConnectionLine2 != null)
            {
                LineTool connectionLine = connection.ConnectionLine1;
                LineTool connectionLine2 = connection.ConnectionLine2;
                if (!IsValid(firstShape, secondShape, connection))
                {
                    return null;
                }
                if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(camCanvas, firstShape, secondShape, connectionLine, connectionLine2))
                {
                    return null;
                }
                UnitPoint firstHit = UnitPoint.Null;
                UnitPoint lastHit = UnitPoint.Null;
                IReadOnlyList<PossibleConnectionObject> hits = FindIntersectionsOnShapes(firstUnitPoint, secondUnitPoint, firstResult.OuterCloseShapeDrawObjects, secondResult.OuterCloseShapeDrawObjects);
                if (!hits.IsNullOrEmpty())
                {
                    firstHit = hits[0].IntersectingPoint;
                    lastHit = hits[^1].IntersectingPoint;
                }
                List<IDrawObject> edges = ConnectPartCommandHelper.UpdateCloseShape(firstResult.OuterCloseShapeDrawObjects, connection.ShapeData1.RequireEffectiveObject1(), connection.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, firstHit, bool0: true, ref connection);
                List<IDrawObject> secondEdges = ConnectPartCommandHelper.UpdateCloseShape(secondResult.OuterCloseShapeDrawObjects, connection.ShapeData2.RequireEffectiveObject1(), connection.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, lastHit, bool0: false, ref connection);
                edges.AddRange(secondEdges);
                edges.Add(connectionLine);
                edges.Add(connectionLine2);
                CAMShapeTool? merged = CreateLightCamShape(edges);
                if (merged == null)
                {
                    return null;
                }
                merged.UniqueID = IDrawObject.GenerateNewID("UID");
                merged.DrawingFillColor = firstShape.DrawingFillColor;
                if (!firstShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    merged.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. firstShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
                if (!secondShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    if (merged.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        merged.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. secondShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                    }
                    else
                    {
                        merged.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. secondShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                    }
                }
                if (merged.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connection.ConnectionIndex = connectionIndex;
                    connection.ParticipantCamShapes.Add(firstShape);
                    connection.ParticipantCamShapes.Add(secondShape);
                    merged.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([connection]);
                }
                else
                {
                    connection.ConnectionIndex = connectionIndex;
                    ConnectionData target = connection;
                    if (firstShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        connection.ParticipantCamShapes.Add(firstShape);
                    }
                    else
                    {
                        ConnectionData? previousFirst = firstShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                        if (previousFirst != null)
                        {
                            target.ParticipantCamShapes.AddRange(previousFirst.ParticipantCamShapes);
                        }
                    }
                    if (secondShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        connection.ParticipantCamShapes.Add(secondShape);
                    }
                    else
                    {
                        ConnectionData? previousSecond = secondShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                        if (previousSecond != null)
                        {
                            target.ParticipantCamShapes.AddRange(previousSecond.ParticipantCamShapes);
                        }
                    }
                    merged.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connection);
                }
                return merged;
            }
            return null;
        }

        private ConnectionData? CreateConnectionData(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, List<IDrawObject> firstDrawObjects, List<IDrawObject> secondDrawObjects)
        {
            double lineOffset = ConnectionStrategyInput.LineOffset;
            ConnectionData initial = new();
            initial.ShapeData1.CamShapeId = ConnectionStrategyInput.CamShape1.UniqueID;
            initial.ShapeData2.CamShapeId = ConnectionStrategyInput.CamShape2.UniqueID;
            ConnectionData connection = initial;
            IReadOnlyList<LineTool> guides = GetConnectingLinesFromPoints(firstUnitPoint, secondUnitPoint, lineOffset);
            LineTool firstGuide = guides[0];
            LineTool secondGuide = guides[1];
            IReadOnlyList<PossibleConnectionObject> firstHits = FindIntersectionsOnShapes(firstGuide.LineParam.StartPoint, firstGuide.LineParam.EndPoint, firstDrawObjects, secondDrawObjects);
            if (firstHits.IsNullOrEmpty())
            {
                return null;
            }
            PossibleConnectionObject firstStart = firstHits[0];
            PossibleConnectionObject firstEnd = firstHits[^1];
            connection.ShapeData1.EffectiveObject1 = firstStart.DrawObject.CloneDrawingObjectWithSameId();
            connection.ShapeData2.EffectiveObject1 = firstEnd.DrawObject.CloneDrawingObjectWithSameId();
            LineParameter firstParam = new(firstStart.IntersectingPoint, firstEnd.IntersectingPoint);
            IReadOnlyList<PossibleConnectionObject> secondHits = FindIntersectionsOnShapes(secondGuide.LineParam.EndPoint, secondGuide.LineParam.StartPoint, firstDrawObjects, secondDrawObjects);
            if (secondHits.IsNullOrEmpty())
            {
                return null;
            }
            PossibleConnectionObject secondStart = secondHits[0];
            PossibleConnectionObject secondEnd = secondHits[^1];
            if (!connection.ShapeData1.EffectiveObject1.Id.Equals(secondStart.DrawObject.Id, System.StringComparison.Ordinal))
            {
                connection.ShapeData1.EffectiveObject2 = secondStart.DrawObject.CloneDrawingObjectWithSameId();
            }
            if (!connection.ShapeData2.EffectiveObject1.Id.Equals(secondEnd.DrawObject.Id, System.StringComparison.Ordinal))
            {
                connection.ShapeData2.EffectiveObject2 = secondEnd.DrawObject.CloneDrawingObjectWithSameId();
            }
            LineParameter secondParam = new(secondEnd.IntersectingPoint, secondStart.IntersectingPoint);
            LineTool connectionLine = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, firstParam);
            LineTool connectionLine2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, secondParam);
            connection.ConnectionLine1 = connectionLine;
            connection.ConnectionLine2 = connectionLine2;
            if (connection.ShapeData1.EffectiveObject2 == null)
            {
                Merge merge = new()
                {
                    ConnectionPoint1 = firstParam.StartPoint,
                    ConnectionPoint2 = secondParam.EndPoint
                };
                Merge firstMerge = merge;
                connection.ShapeData1.RevertConnectionType = firstMerge;
            }
            if (connection.ShapeData2.EffectiveObject2 == null)
            {
                Merge merge2 = new()
                {
                    ConnectionPoint1 = secondParam.StartPoint,
                    ConnectionPoint2 = firstParam.EndPoint
                };
                Merge secondMerge = merge2;
                connection.ShapeData2.RevertConnectionType = secondMerge;
            }
            return connection;
        }

        public static IReadOnlyList<LineTool> GetConnectingLinesFromPoints(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double lineOffset)
        {
            double angle = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
            lineOffset /= 2.0;
            double leftAngle = ConversionHelper.DegressToRadians(angle + 90.0);
            UnitPoint firstLeft = HitUtil.LineEndpointFloating(firstUnitPoint, leftAngle, lineOffset, roundToWhole: false);
            UnitPoint secondLeft = HitUtil.LineEndpointFloating(secondUnitPoint, leftAngle, lineOffset, roundToWhole: false);
            double rightAngle = ConversionHelper.DegressToRadians(angle - 90.0);
            UnitPoint secondRight = HitUtil.LineEndpointFloating(secondUnitPoint, rightAngle, lineOffset, roundToWhole: false);
            UnitPoint firstRight = HitUtil.LineEndpointFloating(firstUnitPoint, rightAngle, lineOffset, roundToWhole: false);
            LineTool left = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstLeft, secondLeft));
            LineTool right = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(secondRight, firstRight));
            List<LineTool> lines = [left, right];
            return lines;
        }

        private bool IsValid(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, ConnectionData connectionData)
        {
            return IsValidConnectionData(connectionData, firstCamShape, secondCamShape);
        }
    }
}
