using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CornerToCornerConnection(CornerToCornerConnectionStrategyInput input) : ConnectionStrategy(input)
    {
        private readonly CornerToCornerConnectionStrategyInput cornerInput = input;

        protected override bool TryConnect(out CAMShapeTool? resultCamshape)
        {
            resultCamshape = ConnectCorners(cornerInput);
            return resultCamshape != null;
        }

        private CAMShapeTool? ConnectCorners(CornerToCornerConnectionStrategyInput strategy)
        {
            CAMShapeTool firstShape = strategy.CamShape1;
            CAMShapeTool secondShape = strategy.CamShape2;
            ConnectingResult firstSelection = strategy.ConnectingResult1;
            ConnectingResult secondSelection = strategy.ConnectingResult2;
            double hitWidth = GetHitWidth(strategy.CamCanvas);

            if (GetEffectingAndCornerShapes(secondSelection, strategy.Point2, hitWidth)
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

            strategy.CornerConnectingPoint2 = secondPoint;
            if (GetEffectingAndCornerShapes(firstSelection, strategy.CornerConnectingPoint1, hitWidth)
                is not { Count: >= 2 } firstCorner)
            {
                return null;
            }

            UnitPoint firstPoint;
            IReadOnlyList<LineTool>? connectingLines;
            bool keepFirstEdge;
            double lineOffset = strategy.LineOffset;
            if (firstCorner[0] is LineTool previousLine && firstCorner[^1] is LineTool nextLine)
            {
                firstPoint = ExtendObjectForLineLine(previousLine, nextLine);
                if (firstPoint == UnitPoint.Null)
                {
                    return null;
                }
                LineParameter previous = previousLine.LineParam;
                LineParameter next = nextLine.LineParam;
                connectingLines = GetCornerConnectingLines(firstPoint, secondPoint, lineOffset,
                    next.StartPoint, next.EndPoint, previous.EndPoint, previous.StartPoint, next.Angle, previous.Angle,
                    firstCorner, secondCorner, firstSelection.OuterCloseShapeDrawObjects, secondSelection.OuterCloseShapeDrawObjects, out keepFirstEdge);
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
                connectingLines = GetCornerConnectingLines(firstPoint, secondPoint, lineOffset,
                    next.StartPoint, next.EndPoint, radius.EndPoint, radius.StartPoint, next.Angle, radius.Angle,
                    firstCorner, secondCorner, firstSelection.OuterCloseShapeDrawObjects, secondSelection.OuterCloseShapeDrawObjects, out keepFirstEdge);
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
                connectingLines = GetCornerConnectingLines(firstPoint, secondPoint, lineOffset,
                    radius.EndPoint, radius.StartPoint, previous.EndPoint, previous.StartPoint, previous.Angle, radius.Angle,
                    firstCorner, secondCorner, firstSelection.OuterCloseShapeDrawObjects, secondSelection.OuterCloseShapeDrawObjects, out keepFirstEdge);
            }
            else
            {
                return null;
            }

            strategy.CornerConnectingPoint1 = firstPoint;
            if (connectingLines == null ||
                !IsPossibleValidCornerConnectionBetween(firstCorner) ||
                !IsPossibleValidCornerConnectionBetween(secondCorner))
            {
                return null;
            }

            LineTool firstLine = connectingLines[0];
            LineTool secondLine = connectingLines[1];
            IDrawObject firstPrevious = firstCorner[0];
            IDrawObject firstNext = firstCorner[^1];
            IDrawObject secondPrevious = secondCorner[0];
            IDrawObject secondNext = secondCorner[^1];
            ConnectionData connection = new()
            {
                ConnectionLine1 = firstLine,
                ConnectionLine2 = secondLine
            };
            connection.ShapeData1.CamShapeId = strategy.CamShape1.UniqueID;
            connection.ShapeData1.EffectiveObject1 = firstPrevious.CloneDrawingObjectWithSameId();
            connection.ShapeData1.EffectiveObject2 = firstNext.CloneDrawingObjectWithSameId();
            connection.ShapeData2.CamShapeId = strategy.CamShape2.UniqueID;
            connection.ShapeData2.EffectiveObject1 = secondPrevious.CloneDrawingObjectWithSameId();
            connection.ShapeData2.EffectiveObject2 = secondNext.CloneDrawingObjectWithSameId();
            if (!IsValidConnectionData(connection, firstShape, secondShape))
            {
                return null;
            }
            IDrawObject? firstGenerated = null;
            List<IDrawObject> firstEdges = firstSelection.OuterCloseShapeDrawObjects;
            List<IDrawObject> secondEdges = secondSelection.OuterCloseShapeDrawObjects;
            int fromIndex = firstEdges.FindIndex(edge => edge.Id.Equals(connection.ShapeData1.EffectiveObject1.Id, StringComparison.Ordinal));
            int toIndex = firstEdges.FindIndex(edge => edge.Id.Equals(connection.ShapeData1.EffectiveObject2.Id, StringComparison.Ordinal));
            List<IDrawObject>? forward = ShapeHelper.GetObjectsBetweenIndexes(firstEdges, fromIndex, toIndex);
            List<IDrawObject>? backward = ShapeHelper.GetObjectsBetweenIndexes(firstEdges, toIndex, fromIndex);
            if (strategy.ConnectingResult1.IsGeneratedObject)
            {
                firstGenerated = firstEdges[strategy.ConnectingResult1.ObjectIndex];
            }
            if (forward != null && backward != null && firstGenerated != null)
            {
                if (forward.Any(edge => edge.Id.Equals(firstGenerated.Id, StringComparison.Ordinal)))
                {
                    connection.ShapeData1.RequireRemovedObjects().AddRange(forward.CloneWithSameId());
                }
                if (backward.Any(edge => edge.Id.Equals(firstGenerated.Id, StringComparison.Ordinal)))
                {
                    connection.ShapeData1.RequireRemovedObjects().AddRange(backward.CloneWithSameId());
                }
            }
            int nextIndex = firstEdges.FindIndex(edge => edge.Id.Equals(firstNext.Id, StringComparison.Ordinal));
            IDrawObject originalNext = firstEdges[nextIndex];
            firstEdges.RemoveAt(nextIndex);
            firstEdges.Insert(nextIndex, firstNext);
            int previousIndex = firstEdges.FindIndex(edge => edge.Id.Equals(firstPrevious.Id, StringComparison.Ordinal));
            IDrawObject originalPrevious = firstEdges[previousIndex];
            firstEdges.RemoveAt(previousIndex);
            firstEdges.Insert(previousIndex, firstPrevious);
            UnitPoint fromMid = LineHelper.LineMidpoint(firstLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
            UnitPoint toMid = LineHelper.LineMidpoint(secondLine.LineParam.StartPoint, firstLine.LineParam.EndPoint);
            UnitPoint firstHit = UnitPoint.Null;
            UnitPoint secondHit = UnitPoint.Null;
            IReadOnlyList<PossibleConnectionObject> hits = FindIntersectionsOnShapes(fromMid, toMid, strategy.ConnectingResult1.OuterCloseShapeDrawObjects, strategy.ConnectingResult2.OuterCloseShapeDrawObjects);
            if (!hits.IsNullOrEmpty())
            {
                firstHit = hits[0].IntersectingPoint;
                secondHit = hits[^1].IntersectingPoint;
            }
            IDrawObject firstUpdate1 = keepFirstEdge ? connection.ShapeData1.EffectiveObject2 : connection.ShapeData1.EffectiveObject1;
            IDrawObject secondUpdate1 = keepFirstEdge ? connection.ShapeData1.EffectiveObject1 : connection.ShapeData1.EffectiveObject2;
            firstEdges = ConnectPartCommandHelper.UpdateCloseShapeForCorner(firstEdges, firstUpdate1, secondUpdate1, firstLine, secondLine, 0.01, keepFirstEdge, bool1: true, forward, backward, firstHit, ref connection);
            if (connection.ShapeData1.RevertConnectionType is not Meet meeting1)
            {
                return null;
            }
            UpdateMeetingPoints(connection.ShapeData1, meeting1, originalPrevious, originalNext);
            RemoveDegenerateEdges(firstEdges);
            IDrawObject? secondGenerated = null;
            fromIndex = secondEdges.FindIndex(edge => edge.Id.Equals(connection.ShapeData2.RequireEffectiveObject1().Id, StringComparison.Ordinal));
            toIndex = secondEdges.FindIndex(edge => edge.Id.Equals(connection.ShapeData2.RequireEffectiveObject2().Id, StringComparison.Ordinal));
            forward = ShapeHelper.GetObjectsBetweenIndexes(secondEdges, fromIndex, toIndex);
            backward = ShapeHelper.GetObjectsBetweenIndexes(secondEdges, toIndex, fromIndex);
            if (strategy.ConnectingResult2.IsGeneratedObject)
            {
                secondGenerated = secondEdges[strategy.ConnectingResult2.ObjectIndex];
            }
            if (forward != null && backward != null && secondGenerated != null)
            {
                if (forward.Any(edge => edge.Id.Equals(secondGenerated.Id, StringComparison.Ordinal)))
                {
                    connection.ShapeData2.RequireRemovedObjects().AddRange(forward.CloneWithSameId());
                }
                if (backward.Any(edge => edge.Id.Equals(secondGenerated.Id, StringComparison.Ordinal)))
                {
                    connection.ShapeData2.RequireRemovedObjects().AddRange(backward.CloneWithSameId());
                }
            }
            int nextIndex2 = secondEdges.FindIndex(edge => edge.Id.Equals(secondNext.Id, StringComparison.Ordinal));
            IDrawObject originalSecondNext = secondEdges[nextIndex2];
            secondEdges.RemoveAt(nextIndex2);
            secondEdges.Insert(nextIndex2, secondNext);
            int previousIndex2 = secondEdges.FindIndex(edge => edge.Id.Equals(secondPrevious.Id, StringComparison.Ordinal));
            IDrawObject originalSecondPrevious = secondEdges[previousIndex2];
            secondEdges.RemoveAt(previousIndex2);
            secondEdges.Insert(previousIndex2, secondPrevious);
            IDrawObject firstUpdate2 = keepFirstEdge ? connection.ShapeData2.RequireEffectiveObject1() : connection.ShapeData2.RequireEffectiveObject2();
            IDrawObject secondUpdate2 = keepFirstEdge ? connection.ShapeData2.RequireEffectiveObject2() : connection.ShapeData2.RequireEffectiveObject1();
            secondEdges = ConnectPartCommandHelper.UpdateCloseShapeForCorner(secondEdges, firstUpdate2, secondUpdate2, firstLine, secondLine, 0.01, !keepFirstEdge, bool1: false, forward, backward, secondHit, ref connection);
            if (connection.ShapeData2.RevertConnectionType is not Meet meeting2)
            {
                return null;
            }
            UpdateMeetingPoints(connection.ShapeData2, meeting2, originalSecondPrevious, originalSecondNext);
            RemoveDegenerateEdges(secondEdges);
            firstEdges.AddRange(secondEdges);
            firstEdges.Add(firstLine);
            firstEdges.Add(secondLine);
            CAMShapeTool? merged = CreateLightCamShape(firstEdges);
            if (merged == null)
            {
                return null;
            }
            merged.UniqueID = IDrawObject.GenerateNewID("UID");
            merged.DrawingFillColor = strategy.CamShape1.DrawingFillColor;
            if (!strategy.CamShape1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                merged.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. strategy.CamShape1.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
            }
            if (!strategy.CamShape2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                if (merged.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    merged.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. strategy.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
                else
                {
                    merged.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. strategy.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
            }
            if (merged.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                connection.ConnectionIndex = strategy.ConnectionIndex;
                connection.ParticipantCamShapes.Add(strategy.CamShape1);
                connection.ParticipantCamShapes.Add(strategy.CamShape2);
                merged.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer
                {
                    ConnectionsList = [connection]
                };
            }
            else
            {
                connection.ConnectionIndex = strategy.ConnectionIndex;
                ConnectionData connectionData = connection;
                if (strategy.CamShape1.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connection.ParticipantCamShapes.Add(strategy.CamShape1);
                }
                else
                {
                    ConnectionData? connectionData2 = strategy.CamShape1.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData2 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
                    }
                }
                if (strategy.CamShape2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connection.ParticipantCamShapes.Add(strategy.CamShape2);
                }
                else
                {
                    ConnectionData? connectionData3 = strategy.CamShape2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData3 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                    }
                }
                merged.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connection);
            }
            return merged;
        }

        public IReadOnlyList<LineTool>? GetCornerConnectingLines(UnitPoint from, UnitPoint to, double width,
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
