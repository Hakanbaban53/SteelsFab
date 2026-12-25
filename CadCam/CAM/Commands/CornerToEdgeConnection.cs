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
    internal class CornerToEdgeConnection(CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput1) : IConnectionStrategy(cornerToEdgeConnectionStrategyInput1)
    {
        private readonly CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput_0 = cornerToEdgeConnectionStrategyInput1;

        private UnitPoint unitPoint_0 = UnitPoint.Empty;

        protected override bool PerfromConnection(out CAMShapeTool? resultCamshape)
        {
            resultCamshape = ConnectShapesForCornerToNonCorner(cornerToEdgeConnectionStrategyInput_0);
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
            LineTool? lineTool2 = null;
            List<IDrawObject> list_ = [];
            IList<IDrawObject>? effectingAndCornerShapes = GetEffectingAndCornerShapes(connectingResult, unitPoint_0, hitWidth);
            if (effectingAndCornerShapes == null)
            {
                return null;
            }
            IDrawObject idrawObject_0 = effectingAndCornerShapes.First();
            IDrawObject idrawObject_1 = effectingAndCornerShapes.Last();
            bool bool_ = true;
            if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
            {
                LineTool firstLine = (LineTool)idrawObject_0;
                LineTool secondLine = (LineTool)idrawObject_1;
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
                lineTool2 = list[1];
            }
            else if (idrawObject_0 is CurveTool && idrawObject_1 is LineTool)
            {
                CurveTool curveTool = (CurveTool)idrawObject_0;
                LineTool lineTool5 = (LineTool)idrawObject_1;
                if (ExtendObjectForCurveLine(curveTool, lineTool5) == UnitPoint.Null)
                {
                    return null;
                }
                LineParameter lineParam3 = lineTool5.LineParam;
                CurveParameter curveParam = curveTool.CurveParam;
                LineTool lineTool6 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveParam.ArcCenter, unitPoint_0));
                List<LineTool>? list2 = BuildConnectingLines(cornerConnectingPoint, point, lineOffset, lineParam3.StartPoint, lineParam3.EndPoint, lineTool6.LineParam.EndPoint, lineTool6.LineParam.StartPoint, lineParam3.Angle, lineTool6.LineParam.Angle, effectingAndCornerShapes, out list_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects, out bool_);
                if (list2.IsNullOrEmpty())
                {
                    return null;
                }
                lineTool = list2[0];
                lineTool2 = list2[1];
            }
            else if (idrawObject_1 is CurveTool && idrawObject_0 is LineTool)
            {
                LineTool lineTool7 = (LineTool)idrawObject_0;
                CurveTool curve = (CurveTool)idrawObject_1;
                if (ExtendObjectForLineCurve(lineTool7, curve) == UnitPoint.Null)
                {
                    return null;
                }
                CurveParameter curveParam2 = curve.CurveParam;
                LineParameter lineParam4 = lineTool7.LineParam;
                LineTool lineTool8 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveParam2.ArcCenter, unitPoint_0));
                List<LineTool>? list3 = BuildConnectingLines(cornerConnectingPoint, point, lineOffset, lineTool8.LineParam.EndPoint, lineTool8.LineParam.StartPoint, lineParam4.EndPoint, lineParam4.StartPoint, lineParam4.Angle, lineTool8.LineParam.Angle, effectingAndCornerShapes, out list_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects, out bool_);
                if (list3.IsNullOrEmpty())
                {
                    return null;
                }
                lineTool = list3[0];
                lineTool2 = list3[1];
            }
            if (lineTool is { } connectionLine && lineTool2 is { } connectionLine2 && list_.Count != 0)
            {
                if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(camCanvas, camShape, camShape2, connectionLine, connectionLine2))
                {
                    return null;
                }
                ConnectionData connectionData_0 = new()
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
                idrawObject_0 = effectingAndCornerShapes.First();
                idrawObject_1 = effectingAndCornerShapes.Last();
                if (!IsPossibleValidCornerConnectionBetween(effectingAndCornerShapes))
                {
                    return null;
                }
                connectionData_0.ShapeData1.EffectiveObject1 = idrawObject_0.CloneDrawingObjectWithSameId();
                connectionData_0.ShapeData1.EffectiveObject2 = idrawObject_1.CloneDrawingObjectWithSameId();
                connectionData_0.ShapeData2.EffectiveObject1 = list_.First().CloneDrawingObjectWithSameId();
                if (!connectionData_0.ShapeData2.EffectiveObject1.Id.Equals(list_.Last().Id, StringComparison.Ordinal))
                {
                    connectionData_0.ShapeData2.EffectiveObject2 = list_.Last().CloneDrawingObjectWithSameId();
                }
                if (connectionData_0.ShapeData2.EffectiveObject2 == null)
                {
                    Merge merge2 = new()
                    {
                        ConnectionPoint1 = lineTool2.LineParam.StartPoint,
                        ConnectionPoint2 = lineTool.LineParam.EndPoint
                    };
                    Merge revertConnectionType2 = merge2;
                    connectionData_0.ShapeData2.RevertConnectionType = revertConnectionType2;
                }
                if (!IsValidConnectionData(connectionData_0, camShape, camShape2))
                {
                    return null;
                }
                List<IDrawObject> list_3 = [];
                List<IDrawObject> list4 = [];
                IDrawObject? idrawObject_2 = null;
                list_3 = connectingResult.OuterCloseShapeDrawObjects;
                list4 = connectingResult2.OuterCloseShapeDrawObjects;
                int int_ = list_3.FindIndex(drawObject3 => drawObject3.Id.Equals(connectionData_0.ShapeData1.EffectiveObject1.Id, StringComparison.Ordinal));
                int int_2 = list_3.FindIndex(drawObject3 => drawObject3.Id.Equals(connectionData_0.ShapeData1.EffectiveObject2.Id, StringComparison.Ordinal));
                List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_, int_2);
                List<IDrawObject>? objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_2, int_);
                if (connectingResult.IsGeneratedObject)
                {
                    idrawObject_2 = list_3[connectingResult.ObjectIndex];
                }
                if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_2 != null)
                {
                    if (objectsBetweenIndexes.Any(drawObject3 => drawObject3.Id.Equals(idrawObject_2.Id, StringComparison.Ordinal)))
                    {
                        connectionData_0.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                    }
                    if (objectsBetweenIndexes2.Any(drawObject3 => drawObject3.Id.Equals(idrawObject_2.Id, StringComparison.Ordinal)))
                    {
                        connectionData_0.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                    }
                }
                int index = list_3.FindIndex(drawObject3 => drawObject3.Id.Equals(idrawObject_1.Id, StringComparison.Ordinal));
                IDrawObject drawObject = list_3[index];
                list_3.RemoveAt(index);
                list_3.Insert(index, idrawObject_1);
                int index2 = list_3.FindIndex(drawObject3 => drawObject3.Id.Equals(idrawObject_0.Id, StringComparison.Ordinal));
                IDrawObject previousEdge = list_3[index2];
                list_3.RemoveAt(index2);
                list_3.Insert(index2, idrawObject_0);
                UnitPoint unitPoint = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
                UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
                UnitPoint unitPoint2 = UnitPoint.Null;
                UnitPoint unitPoint3 = UnitPoint.Null;
                IReadOnlyList<PossibleConnectionObject> pointOnShapeV = GetPointOnShapeV2(unitPoint, unitPoint_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects);
                if (!pointOnShapeV.IsNullOrEmpty())
                {
                    unitPoint2 = pointOnShapeV[0].IntersectingPoint;
                    unitPoint3 = pointOnShapeV[^1].IntersectingPoint;
                }
                ShapeData cornerData = connectionData_0.ShapeData1;
                IDrawObject firstUpdate = bool_ ? cornerData.EffectiveObject2 : cornerData.EffectiveObject1;
                IDrawObject secondUpdate = bool_ ? cornerData.EffectiveObject1 : cornerData.EffectiveObject2;
                list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, firstUpdate, secondUpdate,
                    connectionLine, connectionLine2, 0.01, bool_, bool1: true, objectsBetweenIndexes,
                    objectsBetweenIndexes2, unitPoint2, ref connectionData_0);
                if (cornerData.RevertConnectionType is not Meet meeting)
                {
                    return null;
                }
                UpdateMeetingPoints(cornerData, meeting, previousEdge, drawObject);
                RemoveDegenerateEdges(list_3);
                list4 = ConnectPartCommandHelper.UpdateCloseShape(connectingResult2.OuterCloseShapeDrawObjects, connectionData_0.ShapeData2.RequireEffectiveObject1(), connectionData_0.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint3, bool0: false, ref connectionData_0);
                list_3.AddRange(list4);
                list_3.Add(connectionLine);
                list_3.Add(connectionLine2);
                CAMShapeTool? cAMShapeTool = CreateLightCamShape(list_3);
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
                    connectionData_0.ConnectionIndex = connectionIndex;
                    connectionData_0.ParticipantCamShapes.Add(camShape);
                    connectionData_0.ParticipantCamShapes.Add(camShape2);
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer
                    {
                        ConnectionsList = [connectionData_0]
                    };
                }
                else
                {
                    connectionData_0.ConnectionIndex = connectionIndex;
                    ConnectionData connectionData = connectionData_0;
                    if (camShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                    {
                        connectionData_0.ParticipantCamShapes.Add(camShape);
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
                        connectionData_0.ParticipantCamShapes.Add(camShape2);
                    }
                    else
                    {
                        ConnectionData? connectionData3 = camShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                        if (connectionData3 != null)
                        {
                            connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                        }
                    }
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_0);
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
            LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p, p2));
            LineTool lineTool3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p3, p4));
            lineTool2.RotateShape(degree, unitPoint_0);
            lineTool3.RotateShape(degree, unitPoint_0);
            _ = effectingAndCornerShapes.First();
            _ = effectingAndCornerShapes.Last();
            PossibleConnectionObject? possibleConnectionObject = Method2(lineTool2, secondOuterCloseShapeDrawObjects, cornerConnectingPoint);
            if (possibleConnectionObject == null)
            {
                return null;
            }
            PossibleConnectionObject possibleConnectionObject2 = possibleConnectionObject;
            LineParameter p5 = new(cornerConnectingPoint, possibleConnectionObject2.IntersectingPoint);
            IReadOnlyList<PossibleConnectionObject> pointOnShapeV = GetPointOnShapeV2(lineTool3.LineParam.EndPoint, lineTool3.LineParam.StartPoint, firstOuterCloseShapeDrawObjects, secondOuterCloseShapeDrawObjects);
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
                    IReadOnlyList<LineTool>? list = CreateConnectionLines(lineTool3, drawObjects.Last(), drawObject, point, cornerConnectingPoint);
                    if (list == null)
                    {
                        return null;
                    }
                    lineTool3 = list[0];
                    bool_0 = false;
                }
                else if (num < num2)
                {
                    secondDrawObject = possibleConnectionObject3.DrawObject;
                    drawObjects.Add(possibleConnectionObject2.DrawObject);
                    drawObjects.Add(possibleConnectionObject4.DrawObject);
                    effectingAndCornerShapes[1] = secondDrawObject;
                    IReadOnlyList<LineTool>? list2 = CreateConnectionLines(lineTool3, drawObjects.Last(), secondDrawObject, point, cornerConnectingPoint);
                    if (list2 == null)
                    {
                        return null;
                    }
                    lineTool3 = list2[0];
                    bool_0 = true;
                }
                else if (num.EqualsInPrecision4(num2))
                {
                    secondDrawObject = possibleConnectionObject3.DrawObject;
                    drawObjects.Add(possibleConnectionObject2.DrawObject);
                    drawObjects.Add(possibleConnectionObject4.DrawObject);
                    effectingAndCornerShapes[1] = secondDrawObject;
                    IReadOnlyList<LineTool>? list3 = CreateConnectionLines(lineTool3, drawObjects.First(), secondDrawObject, point, cornerConnectingPoint);
                    if (list3 == null)
                    {
                        return null;
                    }
                    lineTool3 = list3[0];
                    bool_0 = true;
                }
                lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p5));
                if (!lineTool2.LineParam.StartPoint.EqualsInPrecision4(lineTool3.LineParam.EndPoint) && !lineTool2.LineParam.EndPoint.EqualsInPrecision4(lineTool3.LineParam.StartPoint))
                {
                    List<LineTool> lines = [lineTool2, lineTool3];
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
