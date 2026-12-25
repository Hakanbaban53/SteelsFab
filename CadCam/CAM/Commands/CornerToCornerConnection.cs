using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CornerToCornerConnection(CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput1) : IConnectionStrategy(cornerToCornerConnectionStrategyInput1)
    {
        private readonly CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput_0 = cornerToCornerConnectionStrategyInput1;

        protected override bool PerfromConnection(out CAMShapeTool? resultCamshape)
        {
            resultCamshape = ConnectCorners(cornerToCornerConnectionStrategyInput_0);
            return resultCamshape != null;
        }

        private CAMShapeTool? ConnectCorners(CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput_1)
        {
            CAMShapeTool camShape = cornerToCornerConnectionStrategyInput_1.CamShape1;
            CAMShapeTool camShape2 = cornerToCornerConnectionStrategyInput_1.CamShape2;
            ConnectingResult firstSelection = cornerToCornerConnectionStrategyInput_1.ConnectingResult1;
            ConnectingResult secondSelection = cornerToCornerConnectionStrategyInput_1.ConnectingResult2;
            double hitWidth = GetHitWidth(cornerToCornerConnectionStrategyInput_1.CamCanvas);

            if (GetEffectingAndCornerShapes(secondSelection, cornerToCornerConnectionStrategyInput_1.Point2, hitWidth)
                is not { Count: >= 2 } secondCorner)
            {
                return null;
            }

            UnitPoint secondPoint = (secondCorner[0], secondCorner[^1]) switch
            {
                (LineTool first, LineTool second) => ExtendObjectForLineLine(first, second),
                (CurveTool first, LineTool second) => ExtendObjectForCurveLine(first, second),
                (LineTool first, CurveTool second) => ExtendObjectForLineCurve(first, second),
                _ => UnitPoint.Null
            };
            if (secondPoint == UnitPoint.Null)
            {
                return null;
            }

            cornerToCornerConnectionStrategyInput_1.CornerConnectingPoint2 = secondPoint;
            if (GetEffectingAndCornerShapes(firstSelection, cornerToCornerConnectionStrategyInput_1.CornerConnectingPoint1, hitWidth)
                is not { Count: >= 2 } firstCorner)
            {
                return null;
            }

            UnitPoint firstPoint;
            IReadOnlyList<LineTool>? connectingLines;
            bool bool_;
            double lineOffset = cornerToCornerConnectionStrategyInput_1.LineOffset;
            if (firstCorner[0] is LineTool previousLine && firstCorner[^1] is LineTool nextLine)
            {
                firstPoint = ExtendObjectForLineLine(previousLine, nextLine);
                if (firstPoint == UnitPoint.Null)
                {
                    return null;
                }
                LineParameter previous = previousLine.LineParam;
                LineParameter next = nextLine.LineParam;
                connectingLines = GetConnectingLinesFromPointsV3(firstPoint, secondPoint, lineOffset,
                    next.StartPoint, next.EndPoint, previous.EndPoint, previous.StartPoint, next.Angle, previous.Angle,
                    firstCorner, secondCorner, firstSelection.OuterCloseShapeDrawObjects, secondSelection.OuterCloseShapeDrawObjects, out bool_);
            }
            else if (firstCorner[0] is CurveTool previousCurve && firstCorner[^1] is LineTool nextStraightEdge)
            {
                firstPoint = ExtendObjectForCurveLine(previousCurve, nextStraightEdge);
                if (firstPoint == UnitPoint.Null)
                {
                    return null;
                }
                LineParameter next = nextStraightEdge.LineParam;
                LineParameter radius = new(previousCurve.CurveParam.ArcCenter, firstPoint);
                connectingLines = GetConnectingLinesFromPointsV3(firstPoint, secondPoint, lineOffset,
                    next.StartPoint, next.EndPoint, radius.EndPoint, radius.StartPoint, next.Angle, radius.Angle,
                    firstCorner, secondCorner, firstSelection.OuterCloseShapeDrawObjects, secondSelection.OuterCloseShapeDrawObjects, out bool_);
            }
            else if (firstCorner[0] is LineTool previousStraightEdge && firstCorner[^1] is CurveTool nextCurve)
            {
                firstPoint = ExtendObjectForLineCurve(previousStraightEdge, nextCurve);
                if (firstPoint == UnitPoint.Null)
                {
                    return null;
                }
                LineParameter previous = previousStraightEdge.LineParam;
                LineParameter radius = new(nextCurve.CurveParam.ArcCenter, firstPoint);
                connectingLines = GetConnectingLinesFromPointsV3(firstPoint, secondPoint, lineOffset,
                    radius.EndPoint, radius.StartPoint, previous.EndPoint, previous.StartPoint, previous.Angle, radius.Angle,
                    firstCorner, secondCorner, firstSelection.OuterCloseShapeDrawObjects, secondSelection.OuterCloseShapeDrawObjects, out bool_);
            }
            else
            {
                return null;
            }

            cornerToCornerConnectionStrategyInput_1.CornerConnectingPoint1 = firstPoint;
            if (connectingLines == null ||
                !IsPossibleValidCornerConnectionBetween(firstCorner) ||
                !IsPossibleValidCornerConnectionBetween(secondCorner))
            {
                return null;
            }

            LineTool connectionLine = connectingLines[0];
            LineTool connectionLine2 = connectingLines[1];
            IDrawObject idrawObject_2 = firstCorner[0];
            IDrawObject idrawObject_3 = firstCorner[^1];
            IDrawObject idrawObject_0 = secondCorner[0];
            IDrawObject idrawObject_1 = secondCorner[^1];
            ConnectionData connectionData_0 = new()
            {
                ConnectionLine1 = connectionLine,
                ConnectionLine2 = connectionLine2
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
            IDrawObject? idrawObject_4 = null;
            List<IDrawObject> list_3 = firstSelection.OuterCloseShapeDrawObjects;
            List<IDrawObject> list_4 = secondSelection.OuterCloseShapeDrawObjects;
            int int_ = list_3.FindIndex(drawObject5 => drawObject5.Id.Equals(connectionData_0.ShapeData1.EffectiveObject1.Id, StringComparison.Ordinal));
            int int_2 = list_3.FindIndex(drawObject5 => drawObject5.Id.Equals(connectionData_0.ShapeData1.EffectiveObject2.Id, StringComparison.Ordinal));
            List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_, int_2);
            List<IDrawObject>? objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_2, int_);
            if (cornerToCornerConnectionStrategyInput_1.ConnectingResult1.IsGeneratedObject)
            {
                idrawObject_4 = list_3[cornerToCornerConnectionStrategyInput_1.ConnectingResult1.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_4 != null)
            {
                if (objectsBetweenIndexes.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_4.Id, StringComparison.Ordinal)))
                {
                    connectionData_0.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_4.Id, StringComparison.Ordinal)))
                {
                    connectionData_0.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            int index = list_3.FindIndex(drawObject5 => drawObject5.Id.Equals(idrawObject_3.Id, StringComparison.Ordinal));
            IDrawObject drawObject = list_3[index];
            list_3.RemoveAt(index);
            list_3.Insert(index, idrawObject_3);
            int index2 = list_3.FindIndex(drawObject5 => drawObject5.Id.Equals(idrawObject_2.Id, StringComparison.Ordinal));
            IDrawObject drawObject2 = list_3[index2];
            list_3.RemoveAt(index2);
            list_3.Insert(index2, idrawObject_2);
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            UnitPoint unitPoint_2 = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
            UnitPoint unitPoint_3 = UnitPoint.Null;
            UnitPoint unitPoint_4 = UnitPoint.Null;
            IReadOnlyList<PossibleConnectionObject> pointOnShapeV = GetPointOnShapeV2(unitPoint_, unitPoint_2, cornerToCornerConnectionStrategyInput_1.ConnectingResult1.OuterCloseShapeDrawObjects, cornerToCornerConnectionStrategyInput_1.ConnectingResult2.OuterCloseShapeDrawObjects);
            if (!pointOnShapeV.IsNullOrEmpty())
            {
                unitPoint_3 = pointOnShapeV[0].IntersectingPoint;
                unitPoint_4 = pointOnShapeV[^1].IntersectingPoint;
            }
            IDrawObject firstUpdate1 = bool_ ? connectionData_0.ShapeData1.EffectiveObject2 : connectionData_0.ShapeData1.EffectiveObject1;
            IDrawObject secondUpdate1 = bool_ ? connectionData_0.ShapeData1.EffectiveObject1 : connectionData_0.ShapeData1.EffectiveObject2;
            list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, firstUpdate1, secondUpdate1, connectionLine, connectionLine2, 0.01, bool_, bool1: true, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint_3, ref connectionData_0);
            if (connectionData_0.ShapeData1.RevertConnectionType is not Meet meeting1)
            {
                return null;
            }
            UpdateMeetingPoints(connectionData_0.ShapeData1, meeting1, drawObject2, drawObject);
            RemoveDegenerateEdges(list_3);
            IDrawObject? idrawObject_5 = null;
            int_ = list_4.FindIndex(drawObject5 => drawObject5.Id.Equals(connectionData_0.ShapeData2.RequireEffectiveObject1().Id, StringComparison.Ordinal));
            int_2 = list_4.FindIndex(drawObject5 => drawObject5.Id.Equals(connectionData_0.ShapeData2.RequireEffectiveObject2().Id, StringComparison.Ordinal));
            objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_4, int_, int_2);
            objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_4, int_2, int_);
            if (cornerToCornerConnectionStrategyInput_1.ConnectingResult2.IsGeneratedObject)
            {
                idrawObject_5 = list_4[cornerToCornerConnectionStrategyInput_1.ConnectingResult2.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_5 != null)
            {
                if (objectsBetweenIndexes.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_5.Id, StringComparison.Ordinal)))
                {
                    connectionData_0.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_5.Id, StringComparison.Ordinal)))
                {
                    connectionData_0.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            int index3 = list_4.FindIndex(drawObject5 => drawObject5.Id.Equals(idrawObject_1.Id, StringComparison.Ordinal));
            IDrawObject drawObject3 = list_4[index3];
            list_4.RemoveAt(index3);
            list_4.Insert(index3, idrawObject_1);
            int index4 = list_4.FindIndex(drawObject5 => drawObject5.Id.Equals(idrawObject_0.Id, StringComparison.Ordinal));
            IDrawObject drawObject4 = list_4[index4];
            list_4.RemoveAt(index4);
            list_4.Insert(index4, idrawObject_0);
            IDrawObject firstUpdate2 = bool_ ? connectionData_0.ShapeData2.RequireEffectiveObject1() : connectionData_0.ShapeData2.RequireEffectiveObject2();
            IDrawObject secondUpdate2 = bool_ ? connectionData_0.ShapeData2.RequireEffectiveObject2() : connectionData_0.ShapeData2.RequireEffectiveObject1();
            list_4 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_4, firstUpdate2, secondUpdate2, connectionLine, connectionLine2, 0.01, !bool_, bool1: false, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint_4, ref connectionData_0);
            if (connectionData_0.ShapeData2.RevertConnectionType is not Meet meeting2)
            {
                return null;
            }
            UpdateMeetingPoints(connectionData_0.ShapeData2, meeting2, drawObject4, drawObject3);
            RemoveDegenerateEdges(list_4);
            list_3.AddRange(list_4);
            list_3.Add(connectionLine);
            list_3.Add(connectionLine2);
            CAMShapeTool? cAMShapeTool = CreateLightCamShape(list_3);
            if (cAMShapeTool == null)
            {
                return null;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = cornerToCornerConnectionStrategyInput_1.CamShape1.DrawingFillColor;
            if (!cornerToCornerConnectionStrategyInput_1.CamShape1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. cornerToCornerConnectionStrategyInput_1.CamShape1.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
            }
            if (!cornerToCornerConnectionStrategyInput_1.CamShape2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. cornerToCornerConnectionStrategyInput_1.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
                else
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. cornerToCornerConnectionStrategyInput_1.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
            }
            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                connectionData_0.ConnectionIndex = cornerToCornerConnectionStrategyInput_1.ConnectionIndex;
                connectionData_0.ParticipantCamShapes.Add(cornerToCornerConnectionStrategyInput_1.CamShape1);
                connectionData_0.ParticipantCamShapes.Add(cornerToCornerConnectionStrategyInput_1.CamShape2);
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer
                {
                    ConnectionsList = [connectionData_0]
                };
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
                    ConnectionData? connectionData2 = cornerToCornerConnectionStrategyInput_1.CamShape1.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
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
                    ConnectionData? connectionData3 = cornerToCornerConnectionStrategyInput_1.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData3 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                    }
                }
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_0);
            }
            return cAMShapeTool;
        }

        public IReadOnlyList<LineTool>? GetConnectingLinesFromPointsV3(UnitPoint from, UnitPoint to, double width,
            UnitPoint nextStart, UnitPoint nextEnd, UnitPoint previousStart, UnitPoint previousEnd,
            double nextAngle, double previousAngle, IList<IDrawObject> firstCorner, IList<IDrawObject> secondCorner,
            IReadOnlyList<IDrawObject> firstContour, IReadOnlyList<IDrawObject> secondContour, out bool keepFirstEdge)
        {
            ArgumentNullException.ThrowIfNull(firstCorner);
            ArgumentNullException.ThrowIfNull(secondCorner);
            ArgumentNullException.ThrowIfNull(firstContour);
            ArgumentNullException.ThrowIfNull(secondContour);
            keepFirstEdge = true;
            if (firstCorner.Count < 2 || secondCorner.Count < 2)
            {
                return null;
            }

            LineParameter center = new(from, to);
            double angleToNext = LineHelper.AngleBetweenTwoLines(nextStart, nextEnd, center.StartPoint, center.EndPoint);
            double angleToPrevious = LineHelper.AngleBetweenTwoLines(previousStart, previousEnd, center.StartPoint, center.EndPoint);
            if (double.IsNaN(angleToNext) || double.IsNaN(angleToPrevious))
            {
                return null;
            }

            bool reversed = angleToNext > angleToPrevious;
            double across = ConversionHelper.DegressToRadians(reversed ? 90.0 : -90.0);
            UnitPoint far = HitUtil.LineEndpointFloating(from, 0.0, center.Length, roundToWhole: false);
            double along = ConversionHelper.DegressToRadians(reversed ? previousAngle : nextAngle);
            UnitPoint start = HitUtil.LineEndpointFloating(from, along, 0.0, roundToWhole: false);
            UnitPoint end = HitUtil.LineEndpointFloating(far, along, 0.0, roundToWhole: false);
            LineTool firstLine = LineTool.GetLine(new LineParameter(start, end));
            LineTool guide = LineTool.GetLine(new LineParameter(
                HitUtil.LineEndpointFloating(far, across, width, roundToWhole: false),
                HitUtil.LineEndpointFloating(from, across, width, roundToWhole: false)));
            firstLine.RotateShape(center.Angle, from);
            guide.RotateShape(center.Angle, from);

            IReadOnlyList<PossibleConnectionObject> contacts = GetPointOnShapeV2(
                guide.LineParam.EndPoint, guide.LineParam.StartPoint, firstContour, secondContour);
            if (contacts.Count != 2)
            {
                return null;
            }

            IDrawObject firstEdge = contacts[0].DrawObject;
            IDrawObject secondEdge = contacts[1].DrawObject;
            IReadOnlyList<LineTool>? trimmedLines = CreateConnectionLines(guide, secondEdge, firstEdge, to, from);
            if (trimmedLines == null)
            {
                return null;
            }
            LineTool secondLine = trimmedLines[0];
            if (firstLine.LineParam.StartPoint.EqualsInPrecision4(secondLine.LineParam.EndPoint) ||
                firstLine.LineParam.EndPoint.EqualsInPrecision4(secondLine.LineParam.StartPoint))
            {
                return null;
            }

            keepFirstEdge = !reversed;
            firstCorner[reversed ? 0 : 1] = firstEdge;
            secondCorner[reversed ? 1 : 0] = secondEdge;
            return [firstLine, secondLine];
        }
    }
}
