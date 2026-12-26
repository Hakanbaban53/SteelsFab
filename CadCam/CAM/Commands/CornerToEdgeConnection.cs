using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CornerToEdgeConnection(CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput1) : ConnectionStrategy(cornerToEdgeConnectionStrategyInput1)
    {
        private readonly CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput = cornerToEdgeConnectionStrategyInput1;

        private UnitPoint unitPoint_0 = UnitPoint.Empty;

        protected override bool TryConnect(out CAMShapeTool? resultCamshape)
        {
            resultCamshape = ConnectShapesForCornerToNonCorner(cornerToEdgeConnectionStrategyInput);
            return resultCamshape != null;
        }

        public CAMShapeTool? ConnectShapesForCornerToNonCorner(CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput1)
        {
            ArgumentNullException.ThrowIfNull(cornerToEdgeConnectionStrategyInput1);
            CAMShapeTool camShape = cornerToEdgeConnectionStrategyInput1.CamShape1;
            CAMShapeTool camShape2 = cornerToEdgeConnectionStrategyInput1.CamShape2;
            ConnectingResult connectingResult = cornerToEdgeConnectionStrategyInput1.ConnectingResult1;
            ConnectingResult connectingResult2 = cornerToEdgeConnectionStrategyInput1.ConnectingResult2;
            UnitPoint cornerConnectingPoint = cornerToEdgeConnectionStrategyInput1.CornerConnectingPoint1;
            UnitPoint point = cornerToEdgeConnectionStrategyInput1.Point2;
            unitPoint_0 = cornerToEdgeConnectionStrategyInput1.CornerConnectingPoint1;
            double lineOffset = cornerToEdgeConnectionStrategyInput1.LineOffset;
            double hitWidth = GetHitWidth(cornerToEdgeConnectionStrategyInput1.CamCanvas);
            int connectionIndex = cornerToEdgeConnectionStrategyInput1.ConnectionIndex;
            CamCanvas camCanvas = cornerToEdgeConnectionStrategyInput1.CamCanvas;
            LineTool? lineTool = null;
            LineTool? line = null;
            List<IDrawObject> list_ = [];
            IList<IDrawObject>? effectingAndCornerShapes = GetEffectingAndCornerShapes(connectingResult, unitPoint_0, hitWidth);
            if (effectingAndCornerShapes == null)
            {
                return null;
            }
            IDrawObject otherDrawObject = effectingAndCornerShapes.First();
            IDrawObject thirdDrawObject = effectingAndCornerShapes.Last();
            bool bool_ = true;
            if (otherDrawObject is LineTool && thirdDrawObject is LineTool)
            {
                LineTool firstLine = (LineTool)otherDrawObject;
                LineTool secondLine = (LineTool)thirdDrawObject;
                if (ExtendObjectForLineLine(firstLine, secondLine) == UnitPoint.Null)
                {
                    return null;
                }
                LineParameter lineParam = secondLine.LineParam;
                LineParameter lineParam2 = firstLine.LineParam;
                List<LineTool>? list = BuildConnectingLines(cornerConnectingPoint, point, lineOffset, lineParam.StartPoint, lineParam.EndPoint, lineParam2.EndPoint, lineParam2.StartPoint, lineParam.Angle, lineParam2.Angle, effectingAndCornerShapes, out list_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects, out bool_);
                if (list.IsNullOrEmpty())
                {
                    return null;
                }
                lineTool = list[0];
                line = list[1];
            }
            else if (otherDrawObject is CurveTool && thirdDrawObject is LineTool)
            {
                CurveTool curveTool = (CurveTool)otherDrawObject;
                LineTool otherLine = (LineTool)thirdDrawObject;
                if (ExtendObjectForCurveLine(curveTool, otherLine) == UnitPoint.Null)
                {
                    return null;
                }
                LineParameter lineParam3 = otherLine.LineParam;
                CurveParameter curveParam = curveTool.CurveParam;
                LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveParam.ArcCenter, unitPoint_0));
                List<LineTool>? connectingLines = BuildConnectingLines(cornerConnectingPoint, point, lineOffset, lineParam3.StartPoint, lineParam3.EndPoint, shape.LineParam.EndPoint, shape.LineParam.StartPoint, lineParam3.Angle, shape.LineParam.Angle, effectingAndCornerShapes, out list_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects, out bool_);
                if (connectingLines.IsNullOrEmpty())
                {
                    return null;
                }
                lineTool = connectingLines[0];
                line = connectingLines[1];
            }
            else if (thirdDrawObject is CurveTool && otherDrawObject is LineTool)
            {
                LineTool thirdLine = (LineTool)otherDrawObject;
                CurveTool curve = (CurveTool)thirdDrawObject;
                if (ExtendObjectForLineCurve(thirdLine, curve) == UnitPoint.Null)
                {
                    return null;
                }
                CurveParameter curveParam2 = curve.CurveParam;
                LineParameter lineParam4 = thirdLine.LineParam;
                LineTool otherShape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveParam2.ArcCenter, unitPoint_0));
                List<LineTool>? lines = BuildConnectingLines(cornerConnectingPoint, point, lineOffset, otherShape.LineParam.EndPoint, otherShape.LineParam.StartPoint, lineParam4.EndPoint, lineParam4.StartPoint, lineParam4.Angle, otherShape.LineParam.Angle, effectingAndCornerShapes, out list_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects, out bool_);
                if (lines.IsNullOrEmpty())
                {
                    return null;
                }
                lineTool = lines[0];
                line = lines[1];
            }
            if (lineTool is { } connectionLine && line is { } connectionLine2 && list_.Count != 0)
            {
                if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(camCanvas, camShape, camShape2, connectionLine, connectionLine2))
                {
                    return null;
                }
                ConnectionData otherConnectionData = new()
                {
                    ConnectionLine1 = connectionLine,
                    ConnectionLine2 = connectionLine2,
                    ShapeData1 =
                    {
                        CamShapeId = camShape.Id
                    },
                    ShapeData2 =
                    {
                        CamShapeId = camShape2.Id
                    }
                };
                otherDrawObject = effectingAndCornerShapes.First();
                thirdDrawObject = effectingAndCornerShapes.Last();
                if (!IsPossibleValidCornerConnectionBetween(effectingAndCornerShapes))
                {
                    return null;
                }
                otherConnectionData.ShapeData1.EffectiveObject1 = otherDrawObject.CloneDrawingObjectWithSameId();
                otherConnectionData.ShapeData1.EffectiveObject2 = thirdDrawObject.CloneDrawingObjectWithSameId();
                otherConnectionData.ShapeData2.EffectiveObject1 = list_.First().CloneDrawingObjectWithSameId();
                if (!otherConnectionData.ShapeData2.EffectiveObject1.Id.Equals(list_.Last().Id, StringComparison.Ordinal))
                {
                    otherConnectionData.ShapeData2.EffectiveObject2 = list_.Last().CloneDrawingObjectWithSameId();
                }
                if (otherConnectionData.ShapeData2.EffectiveObject2 == null)
                {
                    Merge merge2 = new()
                    {
                        ConnectionPoint1 = line.LineParam.StartPoint,
                        ConnectionPoint2 = lineTool.LineParam.EndPoint
                    };
                    Merge revertConnectionType2 = merge2;
                    otherConnectionData.ShapeData2.RevertConnectionType = revertConnectionType2;
                }
                if (!IsValidConnectionData(otherConnectionData, camShape, camShape2))
                {
                    return null;
                }
                List<IDrawObject> drawObjects = [];
                List<IDrawObject> otherDrawObjects = [];
                IDrawObject? fourthDrawObject = null;
                drawObjects = connectingResult.OuterCloseShapeDrawObjects;
                otherDrawObjects = connectingResult2.OuterCloseShapeDrawObjects;
                int int_ = drawObjects.FindIndex(drawObject3 => drawObject3.Id.Equals(otherConnectionData.ShapeData1.EffectiveObject1.Id, StringComparison.Ordinal));
                int int_2 = drawObjects.FindIndex(drawObject3 => drawObject3.Id.Equals(otherConnectionData.ShapeData1.EffectiveObject2.Id, StringComparison.Ordinal));
                List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawObjects, int_, int_2);
                List<IDrawObject>? objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(drawObjects, int_2, int_);
                if (connectingResult.IsGeneratedObject)
                {
                    fourthDrawObject = drawObjects[connectingResult.ObjectIndex];
                }
                if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && fourthDrawObject != null)
                {
                    if (objectsBetweenIndexes.Any(drawObject3 => drawObject3.Id.Equals(fourthDrawObject.Id, StringComparison.Ordinal)))
                    {
                        otherConnectionData.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                    }
                    if (objectsBetweenIndexes2.Any(drawObject3 => drawObject3.Id.Equals(fourthDrawObject.Id, StringComparison.Ordinal)))
                    {
                        otherConnectionData.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                    }
                }
                int index = drawObjects.FindIndex(drawObject3 => drawObject3.Id.Equals(thirdDrawObject.Id, StringComparison.Ordinal));
                IDrawObject drawObject = drawObjects[index];
                drawObjects.RemoveAt(index);
                drawObjects.Insert(index, thirdDrawObject);
                int index2 = drawObjects.FindIndex(drawObject3 => drawObject3.Id.Equals(otherDrawObject.Id, StringComparison.Ordinal));
                IDrawObject previousEdge = drawObjects[index2];
                drawObjects.RemoveAt(index2);
                drawObjects.Insert(index2, otherDrawObject);
                UnitPoint unitPoint = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
                UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
                UnitPoint otherUnitPoint = UnitPoint.Null;
                UnitPoint otherPoint = UnitPoint.Null;
                IReadOnlyList<PossibleConnectionObject> pointOnShapeV = FindIntersectionsOnShapes(unitPoint, unitPoint_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects);
                if (!pointOnShapeV.IsNullOrEmpty())
                {
                    otherUnitPoint = pointOnShapeV[0].IntersectingPoint;
                    otherPoint = pointOnShapeV[^1].IntersectingPoint;
                }
                ShapeData cornerData = otherConnectionData.ShapeData1;
                IDrawObject firstUpdate = bool_ ? cornerData.EffectiveObject2 : cornerData.EffectiveObject1;
                IDrawObject secondUpdate = bool_ ? cornerData.EffectiveObject1 : cornerData.EffectiveObject2;
                drawObjects = ConnectPartCommandHelper.UpdateCloseShapeForCorner(drawObjects, firstUpdate, secondUpdate,
                    connectionLine, connectionLine2, 0.01, bool_, bool1: true, objectsBetweenIndexes,
                    objectsBetweenIndexes2, otherUnitPoint, ref otherConnectionData);
                if (cornerData.RevertConnectionType is not Meet meeting)
                {
                    return null;
                }
                UpdateMeetingPoints(cornerData, meeting, previousEdge, drawObject);
                RemoveDegenerateEdges(drawObjects);
                otherDrawObjects = ConnectPartCommandHelper.UpdateCloseShape(connectingResult2.OuterCloseShapeDrawObjects, otherConnectionData.ShapeData2.RequireEffectiveObject1(), otherConnectionData.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, otherPoint, bool0: false, ref otherConnectionData);
                drawObjects.AddRange(otherDrawObjects);
                drawObjects.Add(connectionLine);
                drawObjects.Add(connectionLine2);
                CAMShapeTool? cAMShapeTool = CreateLightCamShape(drawObjects);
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
                    otherConnectionData.ConnectionIndex = connectionIndex;
                    otherConnectionData.ParticipantCamShapes.Add(camShape);
                    otherConnectionData.ParticipantCamShapes.Add(camShape2);
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer
                    {
                        ConnectionsList = [otherConnectionData]
                    };
                }
                else
                {
                    otherConnectionData.ConnectionIndex = connectionIndex;
                    ConnectionData connectionData = otherConnectionData;
                    if (camShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        otherConnectionData.ParticipantCamShapes.Add(camShape);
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
                        otherConnectionData.ParticipantCamShapes.Add(camShape2);
                    }
                    else
                    {
                        ConnectionData? connectionData3 = camShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                        if (connectionData3 != null)
                        {
                            connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                        }
                    }
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(otherConnectionData);
                }
                return cAMShapeTool;
            }
            return null;
        }

        private List<LineTool>? BuildConnectingLines(UnitPoint cornerConnectingPoint, UnitPoint point, double lineOffset, UnitPoint firstStartPoint, UnitPoint firstEndPoint, UnitPoint secondEndPoint, UnitPoint secondStartPoint, double double_1, double double_2, IList<IDrawObject> effectingAndCornerShapes, out List<IDrawObject> drawObjects, List<IDrawObject> firstOuterCloseShapeDrawObjects, List<IDrawObject> secondOuterCloseShapeDrawObjects, out bool bool_0)
        {
            bool_0 = true;
            drawObjects = [];
            double degree = LineHelper.LineAngle(cornerConnectingPoint, point);
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(cornerConnectingPoint, point));
            double num = LineHelper.AngleBetweenTwoLines(firstStartPoint, firstEndPoint, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            double num2 = LineHelper.AngleBetweenTwoLines(secondEndPoint, secondStartPoint, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            UnitPoint p3 = UnitPoint.Empty;
            UnitPoint p4 = UnitPoint.Empty;
            double length = PointHelper.Distance(cornerConnectingPoint, point);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_0, 0.0, length, roundToWhole: false);
            if (num > num2)
            {
                double double_4 = ConversionHelper.DegressToRadians(double_2);
                double double_5 = ConversionHelper.DegressToRadians(90.0);
                p = HitUtil.LineEndpointFloating(unitPoint_0, double_4, 0.0, roundToWhole: false);
                p2 = HitUtil.LineEndpointFloating(unitPoint, double_4, 0.0, roundToWhole: false);
                p3 = HitUtil.LineEndpointFloating(unitPoint, double_5, lineOffset, roundToWhole: false);
                p4 = HitUtil.LineEndpointFloating(unitPoint_0, double_5, lineOffset, roundToWhole: false);
            }
            else if (num < num2)
            {
                double double_4 = ConversionHelper.DegressToRadians(double_1);
                double double_5 = ConversionHelper.DegressToRadians(-90.0);
                p = HitUtil.LineEndpointFloating(unitPoint_0, double_4, 0.0, roundToWhole: false);
                p2 = HitUtil.LineEndpointFloating(unitPoint, double_4, 0.0, roundToWhole: false);
                p3 = HitUtil.LineEndpointFloating(unitPoint, double_5, lineOffset, roundToWhole: false);
                p4 = HitUtil.LineEndpointFloating(unitPoint_0, double_5, lineOffset, roundToWhole: false);
            }
            else if (num.EqualsInPrecision4(num2))
            {
                double double_4 = ConversionHelper.DegressToRadians(double_1);
                double double_5 = ConversionHelper.DegressToRadians(-90.0);
                p = HitUtil.LineEndpointFloating(unitPoint_0, double_4, 0.0, roundToWhole: false);
                p2 = HitUtil.LineEndpointFloating(unitPoint, double_4, 0.0, roundToWhole: false);
                p3 = HitUtil.LineEndpointFloating(unitPoint, double_5, lineOffset, roundToWhole: false);
                p4 = HitUtil.LineEndpointFloating(unitPoint_0, double_5, lineOffset, roundToWhole: false);
            }
            LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p, p2));
            LineTool line = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p3, p4));
            shape.RotateShape(degree, unitPoint_0);
            line.RotateShape(degree, unitPoint_0);
            _ = effectingAndCornerShapes.First();
            _ = effectingAndCornerShapes.Last();
            PossibleConnectionObject? possibleConnectionObject = Method2(shape, secondOuterCloseShapeDrawObjects, cornerConnectingPoint);
            if (possibleConnectionObject == null)
            {
                return null;
            }
            PossibleConnectionObject possibleConnectionObject2 = possibleConnectionObject;
            LineParameter p5 = new(cornerConnectingPoint, possibleConnectionObject2.IntersectingPoint);
            IReadOnlyList<PossibleConnectionObject> pointOnShapeV = FindIntersectionsOnShapes(line.LineParam.EndPoint, line.LineParam.StartPoint, firstOuterCloseShapeDrawObjects, secondOuterCloseShapeDrawObjects);
            if (pointOnShapeV.Count != 0)
            {
                PossibleConnectionObject possibleConnectionObject3 = pointOnShapeV[0];
                PossibleConnectionObject possibleConnectionObject4 = pointOnShapeV[^1];
                IDrawObject secondDrawObject;
                if (num > num2)
                {
                    drawObjects.Add(possibleConnectionObject2.DrawObject);
                    drawObjects.Add(possibleConnectionObject4.DrawObject);
                    IDrawObject drawObject = possibleConnectionObject3.DrawObject;
                    effectingAndCornerShapes[0] = drawObject;
                    IReadOnlyList<LineTool>? list = CreateConnectionLines(line, drawObjects.Last(), drawObject, point, cornerConnectingPoint);
                    if (list == null)
                    {
                        return null;
                    }
                    line = list[0];
                    bool_0 = false;
                }
                else if (num < num2)
                {
                    secondDrawObject = possibleConnectionObject3.DrawObject;
                    drawObjects.Add(possibleConnectionObject2.DrawObject);
                    drawObjects.Add(possibleConnectionObject4.DrawObject);
                    effectingAndCornerShapes[1] = secondDrawObject;
                    IReadOnlyList<LineTool>? connectionLines = CreateConnectionLines(line, drawObjects.Last(), secondDrawObject, point, cornerConnectingPoint);
                    if (connectionLines == null)
                    {
                        return null;
                    }
                    line = connectionLines[0];
                    bool_0 = true;
                }
                else if (num.EqualsInPrecision4(num2))
                {
                    secondDrawObject = possibleConnectionObject3.DrawObject;
                    drawObjects.Add(possibleConnectionObject2.DrawObject);
                    drawObjects.Add(possibleConnectionObject4.DrawObject);
                    effectingAndCornerShapes[1] = secondDrawObject;
                    IReadOnlyList<LineTool>? otherConnectionLines = CreateConnectionLines(line, drawObjects.First(), secondDrawObject, point, cornerConnectingPoint);
                    if (otherConnectionLines == null)
                    {
                        return null;
                    }
                    line = otherConnectionLines[0];
                    bool_0 = true;
                }
                shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p5));
                if (!shape.LineParam.StartPoint.EqualsInPrecision4(line.LineParam.EndPoint) && !shape.LineParam.EndPoint.EqualsInPrecision4(line.LineParam.StartPoint))
                {
                    List<LineTool> lines = [shape, line];
                    return lines;
                }
                return null;
            }
            return null;
        }

        private PossibleConnectionObject? Method2(LineTool line, List<IDrawObject> drawObjects, UnitPoint cornerConnectingPoint)
        {
            LineParameter lineParam = new(line.LineParam.StartPoint, line.LineParam.EndPoint);
            List<PossibleConnectionObject> list = [];
            List<PossibleConnectionObject> possibleConnectionObjects = [];
            using (List<IDrawObject>.Enumerator enumerator = drawObjects.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    IDrawObject drawObject = enumerator.Current;
                    List<UnitPoint> intersectingPoint = [.. GetIntersectingPoint(drawObject, lineParam)
                        .Where(point => ShapeHelper.IsPointOnGeometry(drawObject, point, GetHitWidth()))];
                    if (intersectingPoint.Count > 0)
                    {
                        UnitPoint unitPoint = intersectingPoint.OrderBy(unitPoint2 => PointHelper.Distance(cornerConnectingPoint.XWhole, cornerConnectingPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, bool0: false)).ToList().First();
                        possibleConnectionObjects.Add(new PossibleConnectionObject(drawObject, unitPoint));
                    }
                }
            }
            if (possibleConnectionObjects.Count == 0)
            {
                return null;
            }
            PossibleConnectionObject possibleConnectionObject = possibleConnectionObjects.OrderBy(possibleConnectionObject_0 => PointHelper.Distance(cornerConnectingPoint.XWhole, cornerConnectingPoint.YWhole, possibleConnectionObject_0.IntersectingPoint.XWhole, possibleConnectionObject_0.IntersectingPoint.YWhole, bool0: true)).ToList().First();
            list.Add(possibleConnectionObject);
            return possibleConnectionObject;
        }
    }
}
