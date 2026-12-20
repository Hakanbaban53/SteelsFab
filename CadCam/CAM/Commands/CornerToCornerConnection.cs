using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class CornerToCornerConnection : IConnectionStrategy
    {
        private CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput_0;

        public CornerToCornerConnection(CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput_1)
            : base(cornerToCornerConnectionStrategyInput_1)
        {
            cornerToCornerConnectionStrategyInput_0 = cornerToCornerConnectionStrategyInput_1;
        }

        protected override bool PerfromConnection(out CAMShapeTool resultCamshape)
        {
            resultCamshape = method_1(cornerToCornerConnectionStrategyInput_0);
            return resultCamshape != null;
        }

        private CAMShapeTool method_1(CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput_1)
        {
            CAMShapeTool camShape = cornerToCornerConnectionStrategyInput_1.CamShape1;
            CAMShapeTool camShape2 = cornerToCornerConnectionStrategyInput_1.CamShape2;
            _ = cornerToCornerConnectionStrategyInput_1.ConnectingResult1;
            _ = cornerToCornerConnectionStrategyInput_1.ConnectingResult2;
            _ = cornerToCornerConnectionStrategyInput_1.Point1;
            UnitPoint point = cornerToCornerConnectionStrategyInput_1.Point2;
            _ = cornerToCornerConnectionStrategyInput_1.LineOffset;
            double hitWidth = GetHitWidth(cornerToCornerConnectionStrategyInput_1.CamCanvas);
            _ = cornerToCornerConnectionStrategyInput_1.ConnectionIndex;
            CamCanvas camCanvas = cornerToCornerConnectionStrategyInput_1.CamCanvas;
            UnitPoint unitPoint = UnitPoint.Null;
            UnitPoint unitPoint2 = UnitPoint.Null;
            LineTool lineTool = null;
            LineTool lineTool2 = null;
            List<IDrawObject> list_ = GetEffectingAndCornerShapes(cornerToCornerConnectionStrategyInput_1.ConnectingResult2, point, hitWidth);
            if (list_.IsNullOrEmpty())
            {
                return null;
            }
            IDrawObject idrawObject_0 = list_.First();
            IDrawObject idrawObject_1 = list_.Last();
            if (idrawObject_0 is CurveTool && idrawObject_1 is CurveTool)
            {
                return null;
            }
            if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
            {
                unitPoint2 = ExtendObjectForLineLine(idrawObject_0 as LineTool, idrawObject_1 as LineTool);
                if (unitPoint2 == UnitPoint.Null)
                {
                    return null;
                }
            }
            else if (idrawObject_0 is CurveTool && idrawObject_1 is LineTool)
            {
                unitPoint2 = ExtendObjectForCurveLine(idrawObject_0 as CurveTool, idrawObject_1 as LineTool);
                if (unitPoint2 == UnitPoint.Null)
                {
                    return null;
                }
            }
            else if (idrawObject_1 is CurveTool && idrawObject_0 is LineTool)
            {
                unitPoint2 = ExtendObjectForLineCurve(idrawObject_0 as LineTool, idrawObject_1 as CurveTool);
                if (unitPoint2 == UnitPoint.Null)
                {
                    return null;
                }
            }
            cornerToCornerConnectionStrategyInput_1.CornerConnectingPoint2 = unitPoint2;
            new List<IDrawObject>();
            List<IDrawObject> list_2 = GetEffectingAndCornerShapes(cornerToCornerConnectionStrategyInput_1.ConnectingResult1, cornerToCornerConnectionStrategyInput_1.CornerConnectingPoint1, hitWidth);
            if (list_2.IsNullOrEmpty())
            {
                return null;
            }
            IDrawObject idrawObject_2 = list_2.First();
            IDrawObject idrawObject_3 = list_2.Last();
            if (idrawObject_2 is CurveTool && idrawObject_3 is CurveTool)
            {
                return null;
            }
            bool bool_ = true;
            if (idrawObject_2 is LineTool && idrawObject_3 is LineTool)
            {
                unitPoint = ExtendObjectForLineLine(idrawObject_2 as LineTool, idrawObject_3 as LineTool);
                if (unitPoint == UnitPoint.Null)
                {
                    return null;
                }
                cornerToCornerConnectionStrategyInput_1.CornerConnectingPoint1 = unitPoint;
                LineParameter lineParam = (idrawObject_3 as LineTool).LineParam;
                LineParameter lineParam2 = (idrawObject_2 as LineTool).LineParam;
                List<LineTool> connectingLinesFromPointsV = GetConnectingLinesFromPointsV3(unitPoint, unitPoint2, cornerToCornerConnectionStrategyInput_1.LineOffset, lineParam.StartPoint, lineParam.EndPoint, lineParam2.EndPoint, lineParam2.StartPoint, lineParam.Angle, lineParam2.Angle, ref list_2, ref list_, cornerToCornerConnectionStrategyInput_1.ConnectingResult1.OuterCloseShapeDrawObjects, cornerToCornerConnectionStrategyInput_1.ConnectingResult2.OuterCloseShapeDrawObjects, out bool_);
                if (connectingLinesFromPointsV.IsNullOrEmpty())
                {
                    return null;
                }
                lineTool = connectingLinesFromPointsV[0];
                lineTool2 = connectingLinesFromPointsV[1];
            }
            else if (idrawObject_2 is CurveTool && idrawObject_3 is LineTool)
            {
                unitPoint = ExtendObjectForCurveLine(idrawObject_2 as CurveTool, idrawObject_3 as LineTool);
                if (unitPoint == UnitPoint.Null)
                {
                    return null;
                }
                cornerToCornerConnectionStrategyInput_1.CornerConnectingPoint1 = unitPoint;
                LineParameter lineParam3 = (idrawObject_3 as LineTool).LineParam;
                CurveParameter curveParam = (idrawObject_2 as CurveTool).CurveParam;
                LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParam.ArcCenter, unitPoint)) as LineTool;
                List<LineTool> connectingLinesFromPointsV2 = GetConnectingLinesFromPointsV3(unitPoint, unitPoint2, cornerToCornerConnectionStrategyInput_1.LineOffset, lineParam3.StartPoint, lineParam3.EndPoint, lineTool3.LineParam.EndPoint, lineTool3.LineParam.StartPoint, lineParam3.Angle, lineTool3.LineParam.Angle, ref list_2, ref list_, cornerToCornerConnectionStrategyInput_1.ConnectingResult1.OuterCloseShapeDrawObjects, cornerToCornerConnectionStrategyInput_1.ConnectingResult2.OuterCloseShapeDrawObjects, out bool_);
                if (connectingLinesFromPointsV2.IsNullOrEmpty())
                {
                    return null;
                }
                lineTool = connectingLinesFromPointsV2[0];
                lineTool2 = connectingLinesFromPointsV2[1];
            }
            else if (idrawObject_3 is CurveTool && idrawObject_2 is LineTool)
            {
                unitPoint = ExtendObjectForLineCurve(idrawObject_2 as LineTool, idrawObject_3 as CurveTool);
                if (unitPoint == UnitPoint.Null)
                {
                    return null;
                }
                cornerToCornerConnectionStrategyInput_1.CornerConnectingPoint1 = unitPoint;
                CurveParameter curveParam2 = (idrawObject_3 as CurveTool).CurveParam;
                LineParameter lineParam4 = (idrawObject_2 as LineTool).LineParam;
                LineTool lineTool4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParam2.ArcCenter, unitPoint)) as LineTool;
                List<LineTool> connectingLinesFromPointsV3 = GetConnectingLinesFromPointsV3(unitPoint, unitPoint2, cornerToCornerConnectionStrategyInput_1.LineOffset, lineTool4.LineParam.EndPoint, lineTool4.LineParam.StartPoint, lineParam4.EndPoint, lineParam4.StartPoint, lineParam4.Angle, lineTool4.LineParam.Angle, ref list_2, ref list_, cornerToCornerConnectionStrategyInput_1.ConnectingResult1.OuterCloseShapeDrawObjects, cornerToCornerConnectionStrategyInput_1.ConnectingResult2.OuterCloseShapeDrawObjects, out bool_);
                if (connectingLinesFromPointsV3.IsNullOrEmpty())
                {
                    return null;
                }
                lineTool = connectingLinesFromPointsV3[0];
                lineTool2 = connectingLinesFromPointsV3[1];
            }
            idrawObject_2 = list_2.First();
            idrawObject_3 = list_2.Last();
            if (!IsPossibleValidCornerConnectionBetween(list_2))
            {
                return null;
            }
            idrawObject_0 = list_.First();
            idrawObject_1 = list_.Last();
            if (!IsPossibleValidCornerConnectionBetween(list_))
            {
                return null;
            }
            ConnectionData connectionData_0 = new()
            {
                ConnectionLine1 = lineTool,
                ConnectionLine2 = lineTool2
            };
            connectionData_0.ShapeData1.CamShapeId = cornerToCornerConnectionStrategyInput_1.CamShape1.UniqueID;
            connectionData_0.ShapeData1.EffectiveObject1 = idrawObject_2.CloneDrawingObjectWithSameId();
            connectionData_0.ShapeData1.EffectiveObject2 = idrawObject_3.CloneDrawingObjectWithSameId();
            connectionData_0.ShapeData2.CamShapeId = cornerToCornerConnectionStrategyInput_1.CamShape2.UniqueID;
            connectionData_0.ShapeData2.EffectiveObject1 = idrawObject_0.CloneDrawingObjectWithSameId();
            connectionData_0.ShapeData2.EffectiveObject2 = idrawObject_1.CloneDrawingObjectWithSameId();
            if (!IsValidConnectionData(connectionData_0, camShape, camShape2))
            {
                return null;
            }
            List<IDrawObject> list_3 = new();
            List<IDrawObject> list_4 = new();
            IDrawObject idrawObject_4 = null;
            list_3 = cornerToCornerConnectionStrategyInput_1.ConnectingResult1.OuterCloseShapeDrawObjects;
            list_4 = cornerToCornerConnectionStrategyInput_1.ConnectingResult2.OuterCloseShapeDrawObjects;
            int int_ = list_3.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(connectionData_0.ShapeData1.EffectiveObject1.Id));
            int int_2 = list_3.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(connectionData_0.ShapeData1.EffectiveObject2.Id));
            List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_, int_2);
            List<IDrawObject> objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_2, int_);
            if (cornerToCornerConnectionStrategyInput_1.ConnectingResult1.IsGeneratedObject)
            {
                idrawObject_4 = list_3[cornerToCornerConnectionStrategyInput_1.ConnectingResult1.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_4 != null)
            {
                if (objectsBetweenIndexes.Any((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_4.Id)))
                {
                    connectionData_0.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_4.Id)))
                {
                    connectionData_0.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            int index = list_3.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_3.Id));
            IDrawObject drawObject = list_3[index];
            list_3.RemoveAt(index);
            list_3.Insert(index, idrawObject_3);
            int index2 = list_3.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_2.Id));
            IDrawObject drawObject2 = list_3[index2];
            list_3.RemoveAt(index2);
            list_3.Insert(index2, idrawObject_2);
            LineTool connectionLine = connectionData_0.ConnectionLine1;
            LineTool connectionLine2 = connectionData_0.ConnectionLine2;
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            UnitPoint unitPoint_2 = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
            UnitPoint unitPoint_3 = UnitPoint.Null;
            UnitPoint unitPoint_4 = UnitPoint.Null;
            List<PossibleConnectionObject> pointOnShapeV = GetPointOnShapeV2(unitPoint_, unitPoint_2, cornerToCornerConnectionStrategyInput_1.ConnectingResult1.OuterCloseShapeDrawObjects, cornerToCornerConnectionStrategyInput_1.ConnectingResult2.OuterCloseShapeDrawObjects);
            if (!pointOnShapeV.IsNullOrEmpty())
            {
                unitPoint_3 = pointOnShapeV.First().IntersectingPoint;
                unitPoint_4 = pointOnShapeV.Last().IntersectingPoint;
            }
            if (bool_)
            {
                list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, connectionData_0.ShapeData1.EffectiveObject2, connectionData_0.ShapeData1.EffectiveObject1, connectionLine, connectionLine2, 0.01, bool_, bool_1: true, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint_3, ref connectionData_0);
                if (drawObject2 is LineTool)
                {
                    (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as LineParameter).EndPoint;
                }
                if (drawObject is LineTool)
                {
                    (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as LineParameter).StartPoint;
                }
                if (drawObject2 is CurveTool)
                {
                    (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as CurveParameter).EndPoint;
                    connectionData_0.ShapeData1.EffectiveObject1 = drawObject2;
                }
                if (drawObject is CurveTool)
                {
                    (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as CurveParameter).StartPoint;
                    connectionData_0.ShapeData1.EffectiveObject2 = drawObject;
                }
            }
            else
            {
                list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, connectionData_0.ShapeData1.EffectiveObject1, connectionData_0.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, bool_, bool_1: true, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint_3, ref connectionData_0);
                if (drawObject is LineTool)
                {
                    (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as LineParameter).StartPoint;
                }
                if (drawObject2 is LineTool)
                {
                    (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as LineParameter).EndPoint;
                }
                if (drawObject is CurveTool)
                {
                    (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as CurveParameter).StartPoint;
                    connectionData_0.ShapeData1.EffectiveObject2 = drawObject;
                }
                if (drawObject2 is CurveTool)
                {
                    (connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as CurveParameter).EndPoint;
                    connectionData_0.ShapeData1.EffectiveObject1 = drawObject2;
                }
            }
            if (list_3 != null)
            {
                list_3.RemoveAll((IDrawObject drawObject5) => list_3.FirstOrDefault((IDrawObject drawObject6) => drawObject6 is LineTool && (drawObject6 as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id) ?? false);
                list_3.RemoveAll((IDrawObject drawObject5) => list_3.FirstOrDefault((IDrawObject drawObject6) => drawObject6 is CurveTool && GetRoundedSweepAngle((drawObject6 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id) ?? false);
            }
            IDrawObject idrawObject_5 = null;
            int_ = list_4.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(connectionData_0.ShapeData2.EffectiveObject1.Id));
            int_2 = list_4.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(connectionData_0.ShapeData2.EffectiveObject2.Id));
            objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_4, int_, int_2);
            objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_4, int_2, int_);
            if (cornerToCornerConnectionStrategyInput_1.ConnectingResult2.IsGeneratedObject)
            {
                idrawObject_5 = list_4[cornerToCornerConnectionStrategyInput_1.ConnectingResult2.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_5 != null)
            {
                if (objectsBetweenIndexes.Any((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_5.Id)))
                {
                    connectionData_0.ShapeData2.ListOfRemovedObjects.AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_5.Id)))
                {
                    connectionData_0.ShapeData2.ListOfRemovedObjects.AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            int index3 = list_4.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_1.Id));
            IDrawObject drawObject3 = list_4[index3];
            list_4.RemoveAt(index3);
            list_4.Insert(index3, idrawObject_1);
            int index4 = list_4.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_0.Id));
            IDrawObject drawObject4 = list_4[index4];
            list_4.RemoveAt(index4);
            list_4.Insert(index4, idrawObject_0);
            if (bool_)
            {
                list_4 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_4, connectionData_0.ShapeData2.EffectiveObject1, connectionData_0.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, !bool_, bool_1: false, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint_4, ref connectionData_0);
                if (drawObject3 is LineTool)
                {
                    (connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint2 = (drawObject3.ShapeParam as LineParameter).StartPoint;
                }
                if (drawObject4 is LineTool)
                {
                    (connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint1 = (drawObject4.ShapeParam as LineParameter).EndPoint;
                }
                if (drawObject3 is CurveTool)
                {
                    (connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint2 = (drawObject3.ShapeParam as CurveParameter).StartPoint;
                    connectionData_0.ShapeData2.EffectiveObject2 = drawObject3;
                }
                if (drawObject4 is CurveTool)
                {
                    (connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint1 = (drawObject4.ShapeParam as CurveParameter).EndPoint;
                    connectionData_0.ShapeData2.EffectiveObject1 = drawObject4;
                }
            }
            else
            {
                list_4 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_4, connectionData_0.ShapeData2.EffectiveObject2, connectionData_0.ShapeData2.EffectiveObject1, connectionLine, connectionLine2, 0.01, !bool_, bool_1: false, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint_4, ref connectionData_0);
                if (drawObject3 is LineTool)
                {
                    (connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint2 = (drawObject3.ShapeParam as LineParameter).StartPoint;
                }
                if (drawObject4 is LineTool)
                {
                    (connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint1 = (drawObject4.ShapeParam as LineParameter).EndPoint;
                }
                if (drawObject3 is CurveTool)
                {
                    (connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint2 = (drawObject3.ShapeParam as CurveParameter).StartPoint;
                    connectionData_0.ShapeData2.EffectiveObject2 = drawObject3;
                }
                if (drawObject4 is CurveTool)
                {
                    (connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint1 = (drawObject4.ShapeParam as CurveParameter).EndPoint;
                    connectionData_0.ShapeData2.EffectiveObject1 = drawObject4;
                }
            }
            if (list_4 != null)
            {
                list_4.RemoveAll((IDrawObject drawObject5) => list_4.FirstOrDefault((IDrawObject drawObject6) => drawObject6 is LineTool && (drawObject6 as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id) ?? false);
                list_4.RemoveAll((IDrawObject drawObject5) => list_4.FirstOrDefault((IDrawObject drawObject6) => drawObject6 is CurveTool && GetRoundedSweepAngle((drawObject6 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id) ?? false);
            }
            list_3.AddRange(list_4);
            list_3.Add(lineTool);
            list_3.Add(lineTool2);
            CAMShapeTool cAMShapeTool = CreateLightCamShape(list_3);
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = cornerToCornerConnectionStrategyInput_1.CamShape1.DrawingFillColor;
            if (!cornerToCornerConnectionStrategyInput_1.CamShape1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(cornerToCornerConnectionStrategyInput_1.CamShape1.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
            }
            if (!cornerToCornerConnectionStrategyInput_1.CamShape2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(cornerToCornerConnectionStrategyInput_1.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
                }
                else
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange(new List<ConnectionData>(cornerToCornerConnectionStrategyInput_1.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList));
                }
            }
            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                connectionData_0.ConnectionIndex = cornerToCornerConnectionStrategyInput_1.ConnectionIndex;
                connectionData_0.ParticipantCamShapes.Add(cornerToCornerConnectionStrategyInput_1.CamShape1);
                connectionData_0.ParticipantCamShapes.Add(cornerToCornerConnectionStrategyInput_1.CamShape2);
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer();
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList = new List<ConnectionData> { connectionData_0 };
            }
            else
            {
                connectionData_0.ConnectionIndex = cornerToCornerConnectionStrategyInput_1.ConnectionIndex;
                ConnectionData connectionData = connectionData_0;
                if (cornerToCornerConnectionStrategyInput_1.CamShape1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connectionData_0.ParticipantCamShapes.Add(cornerToCornerConnectionStrategyInput_1.CamShape1);
                }
                else
                {
                    ConnectionData connectionData2 = cornerToCornerConnectionStrategyInput_1.CamShape1.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData2 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
                    }
                }
                if (cornerToCornerConnectionStrategyInput_1.CamShape2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connectionData_0.ParticipantCamShapes.Add(cornerToCornerConnectionStrategyInput_1.CamShape2);
                }
                else
                {
                    ConnectionData connectionData3 = cornerToCornerConnectionStrategyInput_1.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData3 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                    }
                }
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_0);
            }
            return cAMShapeTool;
        }

        public List<LineTool> GetConnectingLinesFromPointsV3(UnitPoint unitPoint_0, UnitPoint unitPoint_1, double double_0, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, double double_1, double double_2, ref List<IDrawObject> list_0, ref List<IDrawObject> list_1, List<IDrawObject> list_2, List<IDrawObject> list_3, out bool bool_0)
        {
            bool_0 = true;
            LineTool lineTool = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_0, unitPoint_1)) as LineTool;
            double num = LineHelper.AngleBetweenTwoLines(unitPoint_2, unitPoint_3, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            double num2 = LineHelper.AngleBetweenTwoLines(unitPoint_4, unitPoint_5, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            UnitPoint p3 = UnitPoint.Empty;
            UnitPoint p4 = UnitPoint.Empty;
            double angle = lineTool.LineParam.Angle;
            double length = lineTool.LineParam.Length;
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_0, 0.0, length, bool_0: false);
            if (num > num2)
            {
                ConversionHelper.DegressToRadians(double_2);
                double double_3 = ConversionHelper.DegressToRadians(90.0);
                p = unitPoint_0;
                p2 = unitPoint;
                p3 = HitUtil.LineEndpointFloating(unitPoint, double_3, double_0, bool_0: false);
                p4 = HitUtil.LineEndpointFloating(unitPoint_0, double_3, double_0, bool_0: false);
            }
            else if (num < num2)
            {
                ConversionHelper.DegressToRadians(double_1);
                double double_3 = ConversionHelper.DegressToRadians(-90.0);
                p = unitPoint_0;
                p2 = unitPoint;
                p3 = HitUtil.LineEndpointFloating(unitPoint, double_3, double_0, bool_0: false);
                p4 = HitUtil.LineEndpointFloating(unitPoint_0, double_3, double_0, bool_0: false);
            }
            else if (num.EqualsInPrecision4(num2))
            {
                double num3 = ConversionHelper.DegressToRadians(double_1);
                double double_3 = ConversionHelper.DegressToRadians(-90.0);
                p = HitUtil.LineEndpointFloating(unitPoint_0, num3, 0.0, bool_0: false);
                p2 = HitUtil.LineEndpointFloating(unitPoint, num3, 0.0, bool_0: false);
                p3 = HitUtil.LineEndpointFloating(unitPoint, double_3, double_0, bool_0: false);
                p4 = HitUtil.LineEndpointFloating(unitPoint_0, double_3, double_0, bool_0: false);
            }
            LineTool lineTool2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2)) as LineTool;
            LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p3, p4)) as LineTool;
            lineTool2.RotateShape(angle, unitPoint_0);
            lineTool3.RotateShape(angle, unitPoint_0);
            list_0.First();
            list_0.Last();
            list_1.First();
            list_1.Last();
            List<PossibleConnectionObject> pointOnShapeV = GetPointOnShapeV2(lineTool3.LineParam.EndPoint, lineTool3.LineParam.StartPoint, list_2, list_3);
            if (pointOnShapeV != null && pointOnShapeV.Any())
            {
                if (pointOnShapeV != null || pointOnShapeV.Any())
                {
                    PossibleConnectionObject possibleConnectionObject = pointOnShapeV.First();
                    PossibleConnectionObject possibleConnectionObject2 = pointOnShapeV.Last();
                    IDrawObject drawObject2;
                    IDrawObject drawObject3;
                    if (num > num2)
                    {
                        IDrawObject drawObject4 = possibleConnectionObject2.DrawObject;
                        IDrawObject drawObject = possibleConnectionObject.DrawObject;
                        list_1[1] = drawObject4;
                        list_0[0] = drawObject;
                        List<LineTool> list = CreateConnectionLines(lineTool3, drawObject4, drawObject, unitPoint_1, unitPoint_0);
                        lineTool3 = list[0];
                        bool_0 = false;
                    }
                    else if (num < num2)
                    {
                        drawObject2 = possibleConnectionObject.DrawObject;
                        drawObject3 = possibleConnectionObject2.DrawObject;
                        list_1[0] = drawObject3;
                        list_0[1] = drawObject2;
                        List<LineTool> list2 = CreateConnectionLines(lineTool3, drawObject3, drawObject2, unitPoint_1, unitPoint_0);
                        lineTool3 = list2[0];
                        bool_0 = true;
                    }
                    else if (num.EqualsInPrecision4(num2))
                    {
                        drawObject2 = possibleConnectionObject.DrawObject;
                        drawObject3 = possibleConnectionObject2.DrawObject;
                        list_1[0] = drawObject3;
                        list_0[1] = drawObject2;
                        List<LineTool> list3 = CreateConnectionLines(lineTool3, drawObject3, drawObject2, unitPoint_1, unitPoint_0);
                        lineTool3 = list3[0];
                        bool_0 = true;
                    }
                }
                if (!lineTool2.LineParam.StartPoint.EqualsInPrecision4(lineTool3.LineParam.EndPoint) && !lineTool2.LineParam.EndPoint.EqualsInPrecision4(lineTool3.LineParam.StartPoint))
                {
                    List<LineTool> list4 = new();
                    list4.Add(lineTool2);
                    list4.Add(lineTool3);
                    return list4;
                }
                return null;
            }
            return null;
        }
    }
}
