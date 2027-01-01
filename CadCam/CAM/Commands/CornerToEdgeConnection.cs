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
    internal class CornerToEdgeConnection(CornerToEdgeConnectionStrategyInput input) : ConnectionStrategy(input)
    {
        private readonly CornerToEdgeConnectionStrategyInput cornerInput = input;

        private UnitPoint corner = UnitPoint.Empty;

        protected override bool TryConnect(out CAMShapeTool? resultCamshape)
        {
            resultCamshape = ConnectShapesForCornerToNonCorner(cornerInput);
            return resultCamshape != null;
        }

        public CAMShapeTool? ConnectShapesForCornerToNonCorner(CornerToEdgeConnectionStrategyInput strategy)
        {
            ArgumentNullException.ThrowIfNull(strategy);
            CAMShapeTool firstShape = strategy.CamShape1;
            CAMShapeTool secondShape = strategy.CamShape2;
            ConnectingResult firstResult = strategy.ConnectingResult1;
            ConnectingResult secondResult = strategy.ConnectingResult2;
            UnitPoint cornerConnectingPoint = strategy.CornerConnectingPoint1;
            UnitPoint point = strategy.Point2;
            corner = strategy.CornerConnectingPoint1;
            double lineOffset = strategy.LineOffset;
            double hitWidth = ConnectPartCommandHelper.GetHitWidth(strategy.CamCanvas);
            int connectionIndex = strategy.ConnectionIndex;
            CamCanvas camCanvas = strategy.CamCanvas;
            LineTool? firstGuide = null;
            LineTool? secondGuide = null;
            List<IDrawObject> edgeHits = [];
            IList<IDrawObject>? cornerShapes = GetEffectingAndCornerShapes(firstResult, corner, hitWidth);
            if (cornerShapes == null)
            {
                return null;
            }
            IDrawObject previous = cornerShapes.First();
            IDrawObject next = cornerShapes.Last();
            bool keepFirstEdge = true;
            if (previous is LineTool && next is LineTool)
            {
                LineTool firstLine = (LineTool)previous;
                LineTool secondLine = (LineTool)next;
                if (ExtendObjectForLineLine(firstLine, secondLine) == UnitPoint.Null)
                {
                    return null;
                }
                LineParameter nextParam = secondLine.LineParam;
                LineParameter previousParam = firstLine.LineParam;
                List<LineTool>? lines = BuildConnectingLines(cornerConnectingPoint, point, lineOffset, nextParam.StartPoint, nextParam.EndPoint, previousParam.EndPoint, previousParam.StartPoint, nextParam.Angle, previousParam.Angle, cornerShapes, out edgeHits, firstResult.OuterCloseShapeDrawObjects, secondResult.OuterCloseShapeDrawObjects, out keepFirstEdge);
                if (lines.IsNullOrEmpty())
                {
                    return null;
                }
                firstGuide = lines[0];
                secondGuide = lines[1];
            }
            else if (previous is CurveTool && next is LineTool)
            {
                CurveTool previousCurve = (CurveTool)previous;
                LineTool straight = (LineTool)next;
                if (ExtendObjectForCurveLine(previousCurve, straight) == UnitPoint.Null)
                {
                    return null;
                }
                LineParameter straightParam = straight.LineParam;
                CurveParameter curveParam = previousCurve.CurveParam;
                LineTool radius = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(curveParam.ArcCenter, corner));
                List<LineTool>? otherLines = BuildConnectingLines(cornerConnectingPoint, point, lineOffset, straightParam.StartPoint, straightParam.EndPoint, radius.LineParam.EndPoint, radius.LineParam.StartPoint, straightParam.Angle, radius.LineParam.Angle, cornerShapes, out edgeHits, firstResult.OuterCloseShapeDrawObjects, secondResult.OuterCloseShapeDrawObjects, out keepFirstEdge);
                if (otherLines.IsNullOrEmpty())
                {
                    return null;
                }
                firstGuide = otherLines[0];
                secondGuide = otherLines[1];
            }
            else if (next is CurveTool && previous is LineTool)
            {
                LineTool previousStraight = (LineTool)previous;
                CurveTool nextCurve = (CurveTool)next;
                if (ExtendObjectForLineCurve(previousStraight, nextCurve) == UnitPoint.Null)
                {
                    return null;
                }
                CurveParameter nextCurveParam = nextCurve.CurveParam;
                LineParameter previousStraightParam = previousStraight.LineParam;
                LineTool otherRadius = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(nextCurveParam.ArcCenter, corner));
                List<LineTool>? secondLines = BuildConnectingLines(cornerConnectingPoint, point, lineOffset, otherRadius.LineParam.EndPoint, otherRadius.LineParam.StartPoint, previousStraightParam.EndPoint, previousStraightParam.StartPoint, previousStraightParam.Angle, otherRadius.LineParam.Angle, cornerShapes, out edgeHits, firstResult.OuterCloseShapeDrawObjects, secondResult.OuterCloseShapeDrawObjects, out keepFirstEdge);
                if (secondLines.IsNullOrEmpty())
                {
                    return null;
                }
                firstGuide = secondLines[0];
                secondGuide = secondLines[1];
            }
            if (firstGuide is { } leading && secondGuide is { } trailing && edgeHits.Count != 0)
            {
                if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(camCanvas, firstShape, secondShape, leading, trailing))
                {
                    return null;
                }
                ConnectionData connection = new()
                {
                    ConnectionLine1 = leading,
                    ConnectionLine2 = trailing,
                    ShapeData1 =
                    {
                        CamShapeId = firstShape.Id
                    },
                    ShapeData2 =
                    {
                        CamShapeId = secondShape.Id
                    }
                };
                previous = cornerShapes.First();
                next = cornerShapes.Last();
                if (!IsPossibleValidCornerConnectionBetween(cornerShapes))
                {
                    return null;
                }
                connection.ShapeData1.EffectiveObject1 = previous.CloneDrawingObjectWithSameId();
                connection.ShapeData1.EffectiveObject2 = next.CloneDrawingObjectWithSameId();
                connection.ShapeData2.EffectiveObject1 = edgeHits.First().CloneDrawingObjectWithSameId();
                if (!connection.ShapeData2.EffectiveObject1.Id.Equals(edgeHits.Last().Id, StringComparison.Ordinal))
                {
                    connection.ShapeData2.EffectiveObject2 = edgeHits.Last().CloneDrawingObjectWithSameId();
                }
                if (connection.ShapeData2.EffectiveObject2 == null)
                {
                    Merge merge = new()
                    {
                        ConnectionPoint1 = secondGuide.LineParam.StartPoint,
                        ConnectionPoint2 = firstGuide.LineParam.EndPoint
                    };
                    Merge revert = merge;
                    connection.ShapeData2.RevertConnectionType = revert;
                }
                if (!IsValidConnectionData(connection, firstShape, secondShape))
                {
                    return null;
                }
                IDrawObject? generated = null;
                List<IDrawObject> firstEdges = firstResult.OuterCloseShapeDrawObjects;
                int fromIndex = firstEdges.FindIndex(edge => edge.Id.Equals(connection.ShapeData1.EffectiveObject1.Id, StringComparison.Ordinal));
                int toIndex = firstEdges.FindIndex(edge => edge.Id.Equals(connection.ShapeData1.EffectiveObject2.Id, StringComparison.Ordinal));
                List<IDrawObject>? forward = ShapeHelper.GetObjectsBetweenIndexes(firstEdges, fromIndex, toIndex);
                List<IDrawObject>? backward = ShapeHelper.GetObjectsBetweenIndexes(firstEdges, toIndex, fromIndex);
                if (firstResult.IsGeneratedObject)
                {
                    generated = firstEdges[firstResult.ObjectIndex];
                }
                if (forward != null && backward != null && generated != null)
                {
                    if (forward.Any(edge => edge.Id.Equals(generated.Id, StringComparison.Ordinal)))
                    {
                        connection.ShapeData1.RequireRemovedObjects().AddRange(forward.CloneWithSameId());
                    }
                    if (backward.Any(edge => edge.Id.Equals(generated.Id, StringComparison.Ordinal)))
                    {
                        connection.ShapeData1.RequireRemovedObjects().AddRange(backward.CloneWithSameId());
                    }
                }
                int nextIndex = firstEdges.FindIndex(edge => edge.Id.Equals(next.Id, StringComparison.Ordinal));
                IDrawObject originalNext = firstEdges[nextIndex];
                firstEdges.RemoveAt(nextIndex);
                firstEdges.Insert(nextIndex, next);
                int previousIndex = firstEdges.FindIndex(edge => edge.Id.Equals(previous.Id, StringComparison.Ordinal));
                IDrawObject originalPrevious = firstEdges[previousIndex];
                firstEdges.RemoveAt(previousIndex);
                firstEdges.Insert(previousIndex, previous);
                UnitPoint fromMid = LineHelper.LineMidpoint(leading.LineParam.StartPoint, trailing.LineParam.EndPoint);
                UnitPoint toMid = LineHelper.LineMidpoint(trailing.LineParam.StartPoint, leading.LineParam.EndPoint);
                UnitPoint firstHit = UnitPoint.Null;
                UnitPoint secondHit = UnitPoint.Null;
                IReadOnlyList<PossibleConnectionObject> hits = FindIntersectionsOnShapes(fromMid, toMid, firstResult.OuterCloseShapeDrawObjects, secondResult.OuterCloseShapeDrawObjects);
                if (!hits.IsNullOrEmpty())
                {
                    firstHit = hits[0].IntersectingPoint;
                    secondHit = hits[^1].IntersectingPoint;
                }
                ShapeData cornerData = connection.ShapeData1;
                IDrawObject firstUpdate = keepFirstEdge ? cornerData.EffectiveObject2 : cornerData.EffectiveObject1;
                IDrawObject secondUpdate = keepFirstEdge ? cornerData.EffectiveObject1 : cornerData.EffectiveObject2;
                firstEdges = ConnectPartCommandHelper.UpdateCloseShapeForCorner(firstEdges, firstUpdate, secondUpdate,
                    leading, trailing, 0.01, keepFirstEdge, isCorner: true, forward,
                    backward, firstHit, ref connection);
                if (cornerData.RevertConnectionType is not Meet meeting)
                {
                    return null;
                }
                UpdateMeetingPoints(cornerData, meeting, originalPrevious, originalNext);
                RemoveDegenerateEdges(firstEdges);
                List<IDrawObject> secondEdges = ConnectPartCommandHelper.UpdateCloseShape(secondResult.OuterCloseShapeDrawObjects, connection.ShapeData2.RequireEffectiveObject1(), connection.ShapeData2.EffectiveObject2, leading, trailing, 0.01, secondHit, includeArcs: false, ref connection);
                firstEdges.AddRange(secondEdges);
                firstEdges.Add(leading);
                firstEdges.Add(trailing);
                CAMShapeTool? merged = CreateLightCamShape(firstEdges);
                if (merged == null)
                {
                    return null;
                }
                merged.UniqueID = IDrawObject.GenerateNewID("UID");
                merged.DrawingFillColor = firstShape.DrawingFillColor;
                AttachConnectionData(merged, connection, firstShape, secondShape, connectionIndex);
                return merged;
            }
            return null;
        }

        private List<LineTool>? BuildConnectingLines(UnitPoint cornerConnectingPoint, UnitPoint point, double lineOffset, UnitPoint firstStartPoint, UnitPoint firstEndPoint, UnitPoint secondEndPoint, UnitPoint secondStartPoint, double nextAngle, double previousAngle, IList<IDrawObject> cornerShapes, out List<IDrawObject> edgeHits, List<IDrawObject> firstOuterCloseShapeDrawObjects, List<IDrawObject> secondOuterCloseShapeDrawObjects, out bool keepFirstEdge)
        {
            keepFirstEdge = true;
            edgeHits = [];
            double centerAngle = LineHelper.LineAngle(cornerConnectingPoint, point);
            LineTool center = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(cornerConnectingPoint, point));
            double angleToNext = LineHelper.AngleBetweenTwoLines(firstStartPoint, firstEndPoint, center.LineParam.StartPoint, center.LineParam.EndPoint);
            double angleToPrevious = LineHelper.AngleBetweenTwoLines(secondEndPoint, secondStartPoint, center.LineParam.StartPoint, center.LineParam.EndPoint);
            UnitPoint start = UnitPoint.Empty;
            UnitPoint end = UnitPoint.Empty;
            UnitPoint guideEnd = UnitPoint.Empty;
            UnitPoint guideStart = UnitPoint.Empty;
            double length = PointHelper.Distance(cornerConnectingPoint, point);
            UnitPoint far = HitUtil.LineEndpointFloating(corner, 0.0, length, roundToWhole: false);
            if (angleToNext > angleToPrevious)
            {
                double along = ConversionHelper.DegressToRadians(previousAngle);
                double across = ConversionHelper.DegressToRadians(90.0);
                start = HitUtil.LineEndpointFloating(corner, along, 0.0, roundToWhole: false);
                end = HitUtil.LineEndpointFloating(far, along, 0.0, roundToWhole: false);
                guideEnd = HitUtil.LineEndpointFloating(far, across, lineOffset, roundToWhole: false);
                guideStart = HitUtil.LineEndpointFloating(corner, across, lineOffset, roundToWhole: false);
            }
            else if (angleToNext < angleToPrevious || angleToNext.EqualsInPrecision4(angleToPrevious))
            {
                double along = ConversionHelper.DegressToRadians(nextAngle);
                double across = ConversionHelper.DegressToRadians(-90.0);
                start = HitUtil.LineEndpointFloating(corner, along, 0.0, roundToWhole: false);
                end = HitUtil.LineEndpointFloating(far, along, 0.0, roundToWhole: false);
                guideEnd = HitUtil.LineEndpointFloating(far, across, lineOffset, roundToWhole: false);
                guideStart = HitUtil.LineEndpointFloating(corner, across, lineOffset, roundToWhole: false);
            }
            LineTool firstLine = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(start, end));
            LineTool guide = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(guideEnd, guideStart));
            firstLine.RotateShape(centerAngle, corner);
            guide.RotateShape(centerAngle, corner);
            PossibleConnectionObject? nearest = FindNearestIntersection(firstLine, secondOuterCloseShapeDrawObjects, cornerConnectingPoint);
            if (nearest == null)
            {
                return null;
            }
            LineParameter firstParam = new(cornerConnectingPoint, nearest.IntersectingPoint);
            IReadOnlyList<PossibleConnectionObject> hits = FindIntersectionsOnShapes(guide.LineParam.EndPoint, guide.LineParam.StartPoint, firstOuterCloseShapeDrawObjects, secondOuterCloseShapeDrawObjects);
            if (hits.Count != 0)
            {
                PossibleConnectionObject firstContact = hits[0];
                PossibleConnectionObject lastContact = hits[^1];
                IDrawObject edge;
                if (angleToNext > angleToPrevious)
                {
                    edgeHits.Add(nearest.DrawObject);
                    edgeHits.Add(lastContact.DrawObject);
                    IDrawObject firstEdge = firstContact.DrawObject;
                    cornerShapes[0] = firstEdge;
                    IReadOnlyList<LineTool>? trimmed = CreateConnectionLines(guide, edgeHits.Last(), firstEdge, point, cornerConnectingPoint);
                    if (trimmed == null)
                    {
                        return null;
                    }
                    guide = trimmed[0];
                    keepFirstEdge = false;
                }
                else if (angleToNext < angleToPrevious)
                {
                    edge = firstContact.DrawObject;
                    edgeHits.Add(nearest.DrawObject);
                    edgeHits.Add(lastContact.DrawObject);
                    cornerShapes[1] = edge;
                    IReadOnlyList<LineTool>? otherTrimmed = CreateConnectionLines(guide, edgeHits.Last(), edge, point, cornerConnectingPoint);
                    if (otherTrimmed == null)
                    {
                        return null;
                    }
                    guide = otherTrimmed[0];
                    keepFirstEdge = true;
                }
                else if (angleToNext.EqualsInPrecision4(angleToPrevious))
                {
                    edge = firstContact.DrawObject;
                    edgeHits.Add(nearest.DrawObject);
                    edgeHits.Add(lastContact.DrawObject);
                    cornerShapes[1] = edge;
                    IReadOnlyList<LineTool>? secondTrimmed = CreateConnectionLines(guide, edgeHits.First(), edge, point, cornerConnectingPoint);
                    if (secondTrimmed == null)
                    {
                        return null;
                    }
                    guide = secondTrimmed[0];
                    keepFirstEdge = true;
                }
                firstLine = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(firstParam));
                if (!firstLine.LineParam.StartPoint.EqualsInPrecision4(guide.LineParam.EndPoint) && !firstLine.LineParam.EndPoint.EqualsInPrecision4(guide.LineParam.StartPoint))
                {
                    List<LineTool> lines = [firstLine, guide];
                    return lines;
                }
                return null;
            }
            return null;
        }

        private PossibleConnectionObject? FindNearestIntersection(LineTool line, List<IDrawObject> drawObjects, UnitPoint cornerConnectingPoint)
        {
            LineParameter lineParam = new(line.LineParam.StartPoint, line.LineParam.EndPoint);
            List<PossibleConnectionObject> candidates = [];
            foreach (IDrawObject drawObject in drawObjects)
            {
                List<UnitPoint> points = [.. GetIntersectingPoint(drawObject, lineParam)
                    .Where(point => ShapeHelper.IsPointOnGeometry(drawObject, point, GetHitWidth()))];
                if (points.Count > 0)
                {
                    UnitPoint closest = points.OrderBy(point => PointHelper.Distance(cornerConnectingPoint.XWhole, cornerConnectingPoint.YWhole, point.XWhole, point.YWhole, isRounded: false)).First();
                    candidates.Add(new PossibleConnectionObject(drawObject, closest));
                }
            }
            return candidates.OrderBy(candidate => PointHelper.Distance(cornerConnectingPoint.XWhole, cornerConnectingPoint.YWhole, candidate.IntersectingPoint.XWhole, candidate.IntersectingPoint.YWhole, isRounded: true)).FirstOrDefault();
        }
    }
}
