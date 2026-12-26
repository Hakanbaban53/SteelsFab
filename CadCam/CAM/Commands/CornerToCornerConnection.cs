using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CornerToCornerConnection(CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput1) : ConnectionStrategy(cornerToCornerConnectionStrategyInput1)
    {
        private readonly CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput_0 = cornerToCornerConnectionStrategyInput1;

        protected override bool TryConnect(out CAMShapeTool? resultCamshape)
        {
            resultCamshape = ConnectCorners(cornerToCornerConnectionStrategyInput_0);
            return resultCamshape != null;
        }

        private CAMShapeTool? ConnectCorners(CornerToCornerConnectionStrategyInput cornerToCornerConnectionStrategyInput)
        {
            CAMShapeTool camShape = cornerToCornerConnectionStrategyInput.CamShape1;
            CAMShapeTool camShape2 = cornerToCornerConnectionStrategyInput.CamShape2;
            ConnectingResult firstSelection = cornerToCornerConnectionStrategyInput.ConnectingResult1;
            ConnectingResult secondSelection = cornerToCornerConnectionStrategyInput.ConnectingResult2;
            double hitWidth = GetHitWidth(cornerToCornerConnectionStrategyInput.CamCanvas);

            if (GetEffectingAndCornerShapes(secondSelection, cornerToCornerConnectionStrategyInput.Point2, hitWidth)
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

            cornerToCornerConnectionStrategyInput.CornerConnectingPoint2 = secondPoint;
            if (GetEffectingAndCornerShapes(firstSelection, cornerToCornerConnectionStrategyInput.CornerConnectingPoint1, hitWidth)
                is not { Count: >= 2 } firstCorner)
            {
                return null;
            }

            UnitPoint firstPoint;
            IReadOnlyList<LineTool>? connectingLines;
            bool bool_;
            double lineOffset = cornerToCornerConnectionStrategyInput.LineOffset;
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

            cornerToCornerConnectionStrategyInput.CornerConnectingPoint1 = firstPoint;
            if (connectingLines == null ||
                !IsPossibleValidCornerConnectionBetween(firstCorner) ||
                !IsPossibleValidCornerConnectionBetween(secondCorner))
            {
                return null;
            }

            LineTool connectionLine = connectingLines[0];
            LineTool connectionLine2 = connectingLines[1];
            IDrawObject otherDrawObject = firstCorner[0];
            IDrawObject thirdDrawObject = firstCorner[^1];
            IDrawObject fourthDrawObject = secondCorner[0];
            IDrawObject idrawObject_1 = secondCorner[^1];
            ConnectionData otherConnectionData = new()
            {
                ConnectionLine1 = connectionLine,
                ConnectionLine2 = connectionLine2
            };
            otherConnectionData.ShapeData1.CamShapeId = cornerToCornerConnectionStrategyInput.CamShape1.UniqueID;
            otherConnectionData.ShapeData1.EffectiveObject1 = otherDrawObject.CloneDrawingObjectWithSameId();
            otherConnectionData.ShapeData1.EffectiveObject2 = thirdDrawObject.CloneDrawingObjectWithSameId();
            otherConnectionData.ShapeData2.CamShapeId = cornerToCornerConnectionStrategyInput.CamShape2.UniqueID;
            otherConnectionData.ShapeData2.EffectiveObject1 = fourthDrawObject.CloneDrawingObjectWithSameId();
            otherConnectionData.ShapeData2.EffectiveObject2 = idrawObject_1.CloneDrawingObjectWithSameId();
            if (!IsValidConnectionData(otherConnectionData, camShape, camShape2))
            {
                return null;
            }
            IDrawObject? idrawObject_4 = null;
            List<IDrawObject> drawObjects = firstSelection.OuterCloseShapeDrawObjects;
            List<IDrawObject> otherDrawObjects = secondSelection.OuterCloseShapeDrawObjects;
            int int_ = drawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(otherConnectionData.ShapeData1.EffectiveObject1.Id, StringComparison.Ordinal));
            int int_2 = drawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(otherConnectionData.ShapeData1.EffectiveObject2.Id, StringComparison.Ordinal));
            List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawObjects, int_, int_2);
            List<IDrawObject>? objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(drawObjects, int_2, int_);
            if (cornerToCornerConnectionStrategyInput.ConnectingResult1.IsGeneratedObject)
            {
                idrawObject_4 = drawObjects[cornerToCornerConnectionStrategyInput.ConnectingResult1.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_4 != null)
            {
                if (objectsBetweenIndexes.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_4.Id, StringComparison.Ordinal)))
                {
                    otherConnectionData.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_4.Id, StringComparison.Ordinal)))
                {
                    otherConnectionData.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            int index = drawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(thirdDrawObject.Id, StringComparison.Ordinal));
            IDrawObject drawObject = drawObjects[index];
            drawObjects.RemoveAt(index);
            drawObjects.Insert(index, thirdDrawObject);
            int index2 = drawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(otherDrawObject.Id, StringComparison.Ordinal));
            IDrawObject previousEdge = drawObjects[index2];
            drawObjects.RemoveAt(index2);
            drawObjects.Insert(index2, otherDrawObject);
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            UnitPoint secondUnitPoint = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
            UnitPoint unitPoint = UnitPoint.Null;
            UnitPoint otherUnitPoint = UnitPoint.Null;
            IReadOnlyList<PossibleConnectionObject> pointOnShapeV = FindIntersectionsOnShapes(unitPoint_, secondUnitPoint, cornerToCornerConnectionStrategyInput.ConnectingResult1.OuterCloseShapeDrawObjects, cornerToCornerConnectionStrategyInput.ConnectingResult2.OuterCloseShapeDrawObjects);
            if (!pointOnShapeV.IsNullOrEmpty())
            {
                unitPoint = pointOnShapeV[0].IntersectingPoint;
                otherUnitPoint = pointOnShapeV[^1].IntersectingPoint;
            }
            IDrawObject firstUpdate1 = bool_ ? otherConnectionData.ShapeData1.EffectiveObject2 : otherConnectionData.ShapeData1.EffectiveObject1;
            IDrawObject secondUpdate1 = bool_ ? otherConnectionData.ShapeData1.EffectiveObject1 : otherConnectionData.ShapeData1.EffectiveObject2;
            drawObjects = ConnectPartCommandHelper.UpdateCloseShapeForCorner(drawObjects, firstUpdate1, secondUpdate1, connectionLine, connectionLine2, 0.01, bool_, bool1: true, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint, ref otherConnectionData);
            if (otherConnectionData.ShapeData1.RevertConnectionType is not Meet meeting1)
            {
                return null;
            }
            UpdateMeetingPoints(otherConnectionData.ShapeData1, meeting1, previousEdge, drawObject);
            RemoveDegenerateEdges(drawObjects);
            IDrawObject? idrawObject_5 = null;
            int_ = otherDrawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(otherConnectionData.ShapeData2.RequireEffectiveObject1().Id, StringComparison.Ordinal));
            int_2 = otherDrawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(otherConnectionData.ShapeData2.RequireEffectiveObject2().Id, StringComparison.Ordinal));
            objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(otherDrawObjects, int_, int_2);
            objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(otherDrawObjects, int_2, int_);
            if (cornerToCornerConnectionStrategyInput.ConnectingResult2.IsGeneratedObject)
            {
                idrawObject_5 = otherDrawObjects[cornerToCornerConnectionStrategyInput.ConnectingResult2.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_5 != null)
            {
                if (objectsBetweenIndexes.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_5.Id, StringComparison.Ordinal)))
                {
                    otherConnectionData.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_5.Id, StringComparison.Ordinal)))
                {
                    otherConnectionData.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            int index3 = otherDrawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(idrawObject_1.Id, StringComparison.Ordinal));
            IDrawObject nextEdge = otherDrawObjects[index3];
            otherDrawObjects.RemoveAt(index3);
            otherDrawObjects.Insert(index3, idrawObject_1);
            int index4 = otherDrawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(fourthDrawObject.Id, StringComparison.Ordinal));
            IDrawObject otherPreviousEdge = otherDrawObjects[index4];
            otherDrawObjects.RemoveAt(index4);
            otherDrawObjects.Insert(index4, fourthDrawObject);
            IDrawObject firstUpdate2 = bool_ ? otherConnectionData.ShapeData2.RequireEffectiveObject1() : otherConnectionData.ShapeData2.RequireEffectiveObject2();
            IDrawObject secondUpdate2 = bool_ ? otherConnectionData.ShapeData2.RequireEffectiveObject2() : otherConnectionData.ShapeData2.RequireEffectiveObject1();
            otherDrawObjects = ConnectPartCommandHelper.UpdateCloseShapeForCorner(otherDrawObjects, firstUpdate2, secondUpdate2, connectionLine, connectionLine2, 0.01, !bool_, bool1: false, objectsBetweenIndexes, objectsBetweenIndexes2, otherUnitPoint, ref otherConnectionData);
            if (otherConnectionData.ShapeData2.RevertConnectionType is not Meet meeting2)
            {
                return null;
            }
            UpdateMeetingPoints(otherConnectionData.ShapeData2, meeting2, otherPreviousEdge, nextEdge);
            RemoveDegenerateEdges(otherDrawObjects);
            drawObjects.AddRange(otherDrawObjects);
            drawObjects.Add(connectionLine);
            drawObjects.Add(connectionLine2);
            CAMShapeTool? cAMShapeTool = CreateLightCamShape(drawObjects);
            if (cAMShapeTool == null)
            {
                return null;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = cornerToCornerConnectionStrategyInput.CamShape1.DrawingFillColor;
            if (!cornerToCornerConnectionStrategyInput.CamShape1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. cornerToCornerConnectionStrategyInput.CamShape1.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
            }
            if (!cornerToCornerConnectionStrategyInput.CamShape2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. cornerToCornerConnectionStrategyInput.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
                else
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. cornerToCornerConnectionStrategyInput.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
            }
            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                otherConnectionData.ConnectionIndex = cornerToCornerConnectionStrategyInput.ConnectionIndex;
                otherConnectionData.ParticipantCamShapes.Add(cornerToCornerConnectionStrategyInput.CamShape1);
                otherConnectionData.ParticipantCamShapes.Add(cornerToCornerConnectionStrategyInput.CamShape2);
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer
                {
                    ConnectionsList = [otherConnectionData]
                };
            }
            else
            {
                otherConnectionData.ConnectionIndex = cornerToCornerConnectionStrategyInput.ConnectionIndex;
                ConnectionData connectionData = otherConnectionData;
                if (cornerToCornerConnectionStrategyInput.CamShape1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    otherConnectionData.ParticipantCamShapes.Add(cornerToCornerConnectionStrategyInput.CamShape1);
                }
                else
                {
                    ConnectionData? connectionData2 = cornerToCornerConnectionStrategyInput.CamShape1.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData2 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
                    }
                }
                if (cornerToCornerConnectionStrategyInput.CamShape2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    otherConnectionData.ParticipantCamShapes.Add(cornerToCornerConnectionStrategyInput.CamShape2);
                }
                else
                {
                    ConnectionData? connectionData3 = cornerToCornerConnectionStrategyInput.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData3 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                    }
                }
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(otherConnectionData);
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

            IReadOnlyList<PossibleConnectionObject> contacts = FindIntersectionsOnShapes(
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
