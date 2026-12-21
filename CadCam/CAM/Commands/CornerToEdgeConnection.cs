using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class CornerToEdgeConnection(CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput1) : IConnectionStrategy(cornerToEdgeConnectionStrategyInput1)
    {
        private readonly CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput_0 = cornerToEdgeConnectionStrategyInput1;

        private UnitPoint unitPoint_0 = UnitPoint.Empty;

        protected override bool PerfromConnection(out CAMShapeTool resultCamshape)
        {
            resultCamshape = ConnectShapesForCornerToNonCorner(cornerToEdgeConnectionStrategyInput_0);
            return resultCamshape != null;
        }

        public CAMShapeTool ConnectShapesForCornerToNonCorner(CornerToEdgeConnectionStrategyInput cornerToEdgeConnectionStrategyInput1)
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
            List<IDrawObject> list_2 = GetEffectingAndCornerShapes(connectingResult, unitPoint_0, hitWidth);
            if (list_2 == null)
            {
                return null;
            }
            IDrawObject idrawObject_0 = list_2.First();
            IDrawObject idrawObject_1 = list_2.Last();
            bool bool_ = true;
            if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
            {
                LineTool lineTool3 = (LineTool)idrawObject_0;
                LineTool lineTool4 = (LineTool)idrawObject_1;
                if (ExtendObjectForLineLine(lineTool3, lineTool4) == UnitPoint.Null)
                {
                    return null;
                }
                LineParameter lineParam = lineTool4.LineParam;
                LineParameter lineParam2 = lineTool3.LineParam;
                List<LineTool>? list = method_1(cornerConnectingPoint, point, lineOffset, lineParam.StartPoint, lineParam.EndPoint, lineParam2.EndPoint, lineParam2.StartPoint, lineParam.Angle, lineParam2.Angle, ref list_2, out list_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects, out bool_);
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
                LineTool lineTool6 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParam.ArcCenter, unitPoint_0));
                List<LineTool>? list2 = method_1(cornerConnectingPoint, point, lineOffset, lineParam3.StartPoint, lineParam3.EndPoint, lineTool6.LineParam.EndPoint, lineTool6.LineParam.StartPoint, lineParam3.Angle, lineTool6.LineParam.Angle, ref list_2, out list_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects, out bool_);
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
                CurveTool curveTool2 = (CurveTool)idrawObject_1;
                if (ExtendObjectForLineCurve(lineTool7, curveTool2) == UnitPoint.Null)
                {
                    return null;
                }
                CurveParameter curveParam2 = curveTool2.CurveParam;
                LineParameter lineParam4 = lineTool7.LineParam;
                LineTool lineTool8 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParam2.ArcCenter, unitPoint_0));
                List<LineTool>? list3 = method_1(cornerConnectingPoint, point, lineOffset, lineTool8.LineParam.EndPoint, lineTool8.LineParam.StartPoint, lineParam4.EndPoint, lineParam4.StartPoint, lineParam4.Angle, lineTool8.LineParam.Angle, ref list_2, out list_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects, out bool_);
                if (list3.IsNullOrEmpty())
                {
                    return null;
                }
                lineTool = list3[0];
                lineTool2 = list3[1];
            }
            if (!list_2.IsNullOrEmpty() && !list_.IsNullOrEmpty())
            {
                if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(camCanvas, camShape, camShape2, lineTool, lineTool2))
                {
                    return null;
                }
                ConnectionData connectionData_0 = new()
                {
                    ConnectionLine1 = lineTool,
                    ConnectionLine2 = lineTool2,
                    ShapeData1 =
                    {
                        CamShapeId = camShape.Id
                    },
                    ShapeData2 =
                    {
                        CamShapeId = camShape2.Id
                    }
                };
                idrawObject_0 = list_2.First();
                idrawObject_1 = list_2.Last();
                if (!IsPossibleValidCornerConnectionBetween(list_2))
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
                if (connectionData_0.ShapeData1.EffectiveObject2 == null)
                {
                    Merge merge = new()
                    {
                        ConnectionPoint1 = lineTool.LineParam.StartPoint,
                        ConnectionPoint2 = lineTool2.LineParam.EndPoint
                    };
                    Merge revertConnectionType = merge;
                    connectionData_0.ShapeData1.RevertConnectionType = revertConnectionType;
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
                List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_, int_2);
                List<IDrawObject> objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_2, int_);
                if (connectingResult.IsGeneratedObject)
                {
                    idrawObject_2 = list_3[connectingResult.ObjectIndex];
                }
                if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_2 != null)
                {
                    if (objectsBetweenIndexes.Any(drawObject3 => drawObject3.Id.Equals(idrawObject_2.Id, StringComparison.Ordinal)))
                    {
                        connectionData_0.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes.CloneWithSameId());
                    }
                    if (objectsBetweenIndexes2.Any(drawObject3 => drawObject3.Id.Equals(idrawObject_2.Id, StringComparison.Ordinal)))
                    {
                        connectionData_0.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes2.CloneWithSameId());
                    }
                }
                int index = list_3.FindIndex(drawObject3 => drawObject3.Id.Equals(idrawObject_1.Id, StringComparison.Ordinal));
                IDrawObject drawObject = list_3[index];
                list_3.RemoveAt(index);
                list_3.Insert(index, idrawObject_1);
                int index2 = list_3.FindIndex(drawObject3 => drawObject3.Id.Equals(idrawObject_0.Id, StringComparison.Ordinal));
                IDrawObject drawObject2 = list_3[index2];
                list_3.RemoveAt(index2);
                list_3.Insert(index2, idrawObject_0);
                LineTool connectionLine = connectionData_0.ConnectionLine1;
                LineTool connectionLine2 = connectionData_0.ConnectionLine2;
                UnitPoint unitPoint = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
                UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
                UnitPoint unitPoint2 = UnitPoint.Null;
                UnitPoint unitPoint3 = UnitPoint.Null;
                List<PossibleConnectionObject> pointOnShapeV = GetPointOnShapeV2(unitPoint, unitPoint_, connectingResult.OuterCloseShapeDrawObjects, connectingResult2.OuterCloseShapeDrawObjects);
                if (!pointOnShapeV.IsNullOrEmpty())
                {
                    unitPoint2 = pointOnShapeV.First().IntersectingPoint;
                    unitPoint3 = pointOnShapeV.Last().IntersectingPoint;
                }
                if (bool_)
                {
                    list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, connectionData_0.ShapeData1.EffectiveObject2, connectionData_0.ShapeData1.EffectiveObject1, connectionLine, connectionLine2, 0.01, bool_, bool1: true, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint2, ref connectionData_0);
                    if (drawObject2 is LineTool)
                    {
                        (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as LineParameter).EndPoint;
                    }
                    else if (drawObject2 is CurveTool)
                    {
                        (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as CurveParameter).EndPoint;
                        connectionData_0.ShapeData1.EffectiveObject1 = drawObject2;
                    }
                    if (drawObject is LineTool)
                    {
                        (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as LineParameter).StartPoint;
                    }
                    else if (drawObject is CurveTool)
                    {
                        (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as CurveParameter).StartPoint;
                        connectionData_0.ShapeData1.EffectiveObject2 = drawObject;
                    }
                }
                else
                {
                    list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, connectionData_0.ShapeData1.EffectiveObject1, connectionData_0.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, bool_, bool1: true, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint2, ref connectionData_0);
                    if (drawObject is LineTool)
                    {
                        (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as LineParameter).StartPoint;
                    }
                    else if (drawObject is CurveTool)
                    {
                        (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as CurveParameter).StartPoint;
                        connectionData_0.ShapeData1.EffectiveObject2 = drawObject;
                    }
                    if (drawObject2 is LineTool)
                    {
                        (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as LineParameter).EndPoint;
                    }
                    else if (drawObject2 is CurveTool)
                    {
                        (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as CurveParameter).EndPoint;
                        connectionData_0.ShapeData1.EffectiveObject1 = drawObject2;
                    }
                }
                if (list_3 == null)
                {
                    return null;
                }
                _ = list_3.RemoveAll(drawObject3 => list_3.FirstOrDefault(drawObject4 => drawObject4 is LineTool && (drawObject4 as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject3.Id, StringComparison.Ordinal) ?? false);
                _ = list_3.RemoveAll(drawObject3 => list_3.FirstOrDefault(drawObject4 => drawObject4 is CurveTool && GetRoundedSweepAngle((drawObject4 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject3.Id, StringComparison.Ordinal) ?? false);
                list4 = ConnectPartCommandHelper.UpdateCloseShape(connectingResult2.OuterCloseShapeDrawObjects, connectionData_0.ShapeData2.EffectiveObject1, connectionData_0.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint3, bool0: false, ref connectionData_0);
                list_3.AddRange(list4);
                list_3.Add(connectionLine);
                list_3.Add(connectionLine2);
                CAMShapeTool cAMShapeTool = CreateLightCamShape(list_3);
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

        private List<LineTool>? method_1(UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_0, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, UnitPoint unitPoint_6, double double_1, double double_2, ref List<IDrawObject> list_0, out List<IDrawObject> list_1, List<IDrawObject> list_2, List<IDrawObject> list_3, out bool bool_0)
        {
            bool_0 = true;
            list_1 = [];
            double degree = LineHelper.LineAngle(unitPoint_1, unitPoint_2);
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_1, unitPoint_2));
            double num = LineHelper.AngleBetweenTwoLines(unitPoint_3, unitPoint_4, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            double num2 = LineHelper.AngleBetweenTwoLines(unitPoint_5, unitPoint_6, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            UnitPoint p3 = UnitPoint.Empty;
            UnitPoint p4 = UnitPoint.Empty;
            double double_3 = PointHelper.Distance(unitPoint_1, unitPoint_2);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_0, 0.0, double_3, bool0: false);
            if (num > num2)
            {
                double double_4 = ConversionHelper.DegressToRadians(double_2);
                double double_5 = ConversionHelper.DegressToRadians(90.0);
                p = HitUtil.LineEndpointFloating(unitPoint_0, double_4, 0.0, bool0: false);
                p2 = HitUtil.LineEndpointFloating(unitPoint, double_4, 0.0, bool0: false);
                p3 = HitUtil.LineEndpointFloating(unitPoint, double_5, double_0, bool0: false);
                p4 = HitUtil.LineEndpointFloating(unitPoint_0, double_5, double_0, bool0: false);
            }
            else if (num < num2)
            {
                double double_4 = ConversionHelper.DegressToRadians(double_1);
                double double_5 = ConversionHelper.DegressToRadians(-90.0);
                p = HitUtil.LineEndpointFloating(unitPoint_0, double_4, 0.0, bool0: false);
                p2 = HitUtil.LineEndpointFloating(unitPoint, double_4, 0.0, bool0: false);
                p3 = HitUtil.LineEndpointFloating(unitPoint, double_5, double_0, bool0: false);
                p4 = HitUtil.LineEndpointFloating(unitPoint_0, double_5, double_0, bool0: false);
            }
            else if (num.EqualsInPrecision4(num2))
            {
                double double_4 = ConversionHelper.DegressToRadians(double_1);
                double double_5 = ConversionHelper.DegressToRadians(-90.0);
                p = HitUtil.LineEndpointFloating(unitPoint_0, double_4, 0.0, bool0: false);
                p2 = HitUtil.LineEndpointFloating(unitPoint, double_4, 0.0, bool0: false);
                p3 = HitUtil.LineEndpointFloating(unitPoint, double_5, double_0, bool0: false);
                p4 = HitUtil.LineEndpointFloating(unitPoint_0, double_5, double_0, bool0: false);
            }
            LineTool lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2));
            LineTool lineTool3 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p3, p4));
            lineTool2.RotateShape(degree, unitPoint_0);
            lineTool3.RotateShape(degree, unitPoint_0);
            _ = list_0.First();
            _ = list_0.Last();
            PossibleConnectionObject? possibleConnectionObject = Method2(lineTool2, list_3, unitPoint_1);
            if (possibleConnectionObject == null)
            {
                return null;
            }
            PossibleConnectionObject possibleConnectionObject2 = possibleConnectionObject;
            LineParameter p5 = new(unitPoint_1, possibleConnectionObject2.IntersectingPoint);
            List<PossibleConnectionObject> pointOnShapeV = GetPointOnShapeV2(lineTool3.LineParam.EndPoint, lineTool3.LineParam.StartPoint, list_2, list_3);
            if (pointOnShapeV != null && pointOnShapeV.Count != 0)
            {
                if (!pointOnShapeV.IsNullOrEmpty())
                {
                    PossibleConnectionObject possibleConnectionObject3 = pointOnShapeV.First();
                    PossibleConnectionObject possibleConnectionObject4 = pointOnShapeV.Last();
                    IDrawObject drawObject2;
                    if (num > num2)
                    {
                        list_1.Add(possibleConnectionObject2.DrawObject);
                        list_1.Add(possibleConnectionObject4.DrawObject);
                        IDrawObject drawObject = possibleConnectionObject3.DrawObject;
                        list_0[0] = drawObject;
                        List<LineTool> list = CreateConnectionLines(lineTool3, list_1.Last(), drawObject, unitPoint_2, unitPoint_1);
                        lineTool3 = list[0];
                        bool_0 = false;
                    }
                    else if (num < num2)
                    {
                        drawObject2 = possibleConnectionObject3.DrawObject;
                        list_1.Add(possibleConnectionObject2.DrawObject);
                        list_1.Add(possibleConnectionObject4.DrawObject);
                        list_0[1] = drawObject2;
                        List<LineTool> list2 = CreateConnectionLines(lineTool3, list_1.Last(), drawObject2, unitPoint_2, unitPoint_1);
                        lineTool3 = list2[0];
                        bool_0 = true;
                    }
                    else if (num.EqualsInPrecision4(num2))
                    {
                        drawObject2 = possibleConnectionObject3.DrawObject;
                        list_1.Add(possibleConnectionObject2.DrawObject);
                        list_1.Add(possibleConnectionObject4.DrawObject);
                        list_0[1] = drawObject2;
                        List<LineTool> list3 = CreateConnectionLines(lineTool3, list_1.First(), drawObject2, unitPoint_2, unitPoint_1);
                        lineTool3 = list3[0];
                        bool_0 = true;
                    }
                }
                lineTool2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p5));
                if (!lineTool2.LineParam.StartPoint.EqualsInPrecision4(lineTool3.LineParam.EndPoint) && !lineTool2.LineParam.EndPoint.EqualsInPrecision4(lineTool3.LineParam.StartPoint))
                {
                    List<LineTool> list4 = [lineTool2, lineTool3];
                    return list4;
                }
                return null;
            }
            return null;
        }

        private PossibleConnectionObject? Method2(LineTool lineTool_0, List<IDrawObject> list_0, UnitPoint unitPoint_1)
        {
            LineParameter lineParam = new(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            List<PossibleConnectionObject> list = [];
            List<PossibleConnectionObject> list2 = [];
            using (List<IDrawObject>.Enumerator enumerator = list_0.GetEnumerator())
            {
                while (enumerator.MoveNext())
                {
                    Predicate<UnitPoint>? predicate = null;
                    IDrawObject idrawObject_0 = enumerator.Current;
                    List<UnitPoint> intersectingPoint = GetIntersectingPoint(idrawObject_0, lineParam);
                    predicate = unitPoint2 => !ShapeHelper.Smethod105(idrawObject_0, unitPoint2, GetHitWidth());
                    _ = intersectingPoint.RemoveAll(predicate);
                    if (intersectingPoint.Count > 0)
                    {
                        UnitPoint unitPoint = intersectingPoint.OrderBy(unitPoint2 => PointHelper.Distance(unitPoint_1.XWhole, unitPoint_1.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, bool0: false)).ToList().First();
                        list2.Add(new PossibleConnectionObject(idrawObject_0, unitPoint));
                    }
                }
            }
            if (list2.Count == 0)
            {
                return null;
            }
            PossibleConnectionObject possibleConnectionObject = list2.OrderBy(possibleConnectionObject_0 => PointHelper.Distance(unitPoint_1.XWhole, unitPoint_1.YWhole, possibleConnectionObject_0.IntersectingPoint.XWhole, possibleConnectionObject_0.IntersectingPoint.YWhole, bool0: true)).ToList().First();
            list.Add(possibleConnectionObject);
            return possibleConnectionObject;
        }
    }
}
