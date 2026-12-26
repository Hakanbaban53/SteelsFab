using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ConnectPartsAutomaticallyCommand : BaseCommand
    {

        private sealed record ConnectedGroup(CAMShapeTool Shape, List<CAMShapeTool> Parts, List<LineTool> Guides,
            Dictionary<string, UndoRedoPartConnectionData>? CommonCutSnapshot);

        public NestingTaskContext? ConnectPartTaskContext { get; set; }

        public double LineOffset { get; set; }

        public IReadOnlyList<CAMShapeTool> SelectedShapes { get; init; } = [];

        public override async void Execute()
        {
            if (!CanExecute() || ConnectPartTaskContext is not { } taskContext)
            {
                return;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            LineOffset = await ConnectPartCommandHelper.GetLineOffset(CurrentCanvas).ConfigureAwait(true);
            if (LineOffset == -1.0)
            {
                taskContext.StartNestingTask(taskContext.CancelTask);
                return;
            }
            taskContext.ShowProgressbar();
            List<CAMShapeTool> shapes = [.. SelectedShapes.Where(shape => !BevelShapeHelper.HasAnyBevelCloseShape(shape))];
            List<CAMShapeTool> orderedShapes = CuttingOrderHelper.SetShapesInOrder(shapes, Configuration.GetConfiguration());
            taskContext.ReportProgress(0.0, CommonFunction.GetUIMessage("PART_CONNECTION_IN_PROGRESS"), CommonFunction.GetUIMessage("PLEASE_WAIT"));
            taskContext.StartNestingTask(() => ConnectGroups(orderedShapes, taskContext));
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "INPUT_THE_CONNECTION_WIDTH"));
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas && SelectedShapes.Count > 0;
        }

        private void ConnectGroups(List<CAMShapeTool> shapes, NestingTaskContext taskContext)
        {
            foreach (List<CAMShapeTool> group in GroupNestedParts(shapes))
            {
                ConnectGroup(group, taskContext);
            }
        }

        private static List<List<CAMShapeTool>> GroupNestedParts(List<CAMShapeTool> camShapes)
        {
            List<List<CAMShapeTool>> groups = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool outerPart = camShapes[i];
                for (int j = 0; j < outerPart.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
                {
                    CloseShapeTool innerContour = outerPart.CAMShapeParam.ClosedShapeInnerObjects[j];
                    List<CAMShapeTool> nested = FindPartsInside(innerContour, camShapes);
                    if (nested.Count > 0)
                    {
                        groups.Add(nested);
                        nested.ForEach(part =>
                        {
                            _ = camShapes.Remove(part);
                        });
                    }
                }
            }
            if (camShapes.Count > 0)
            {
                groups.Add(camShapes);
            }
            return groups;
        }

        private static List<CAMShapeTool> FindPartsInside(CloseShapeTool closeShape, List<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> inside =
            [
                .. camShapes.Where(shape => shape.CAMShapeParam.RequireClosedShapeOuterLayer().PolylinePoints is [var point, ..] &&
                    closeShape.IsPointInside(point)),
            ];
            for (int i = 0; i < inside.Count; i++)
            {
                UnitPoint point = inside[i].CAMShapeParam.RequireClosedShapeOuterLayer().PolylinePoints.First();
                if (inside.Skip(i + 1).Any(other => other.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(point)))
                {
                    inside.RemoveAt(i);
                    i--;
                }
            }
            return inside;
        }

        private static void CollectConnectionEdges(CloseShapeTool firstContour, CloseShapeTool secondContour, List<IDrawObject>? collectedEdges, out List<IDrawObject> firstEdges, out List<IDrawObject> secondEdges)
        {
            if (collectedEdges != null && collectedEdges.Count != 0)
            {
                RectangleF area = RectangleF.Union(RectangleHelper.GetBoundingRectangle(collectedEdges), secondContour.GetBoundingRect());
                foreach (IDrawObject edge in firstContour.CloseShapeParam.DrawingObjects)
                {
                    RectangleF edgeBounds = edge.GetBoundingRect();
                    if (edgeBounds.Width == 0.0)
                    {
                        edgeBounds.Width = 0.1;
                    }
                    if (edgeBounds.Height == 0.0)
                    {
                        edgeBounds.Height = 0.1;
                    }
                    if ((area.IntersectsWith(edgeBounds) || area.Contains(edgeBounds)) && !collectedEdges.Contains(edge))
                    {
                        collectedEdges.Add(edge);
                    }
                }
            }
            else
            {
                collectedEdges = [.. firstContour.CloseShapeParam.DrawingObjects];
            }
            firstEdges = [.. collectedEdges];
            secondEdges = [.. secondContour.CloseShapeParam.DrawingObjects];
        }

        private List<CAMShapeTool> OrderByClearPath(List<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> ordered = [camShapes[0]];
            camShapes.RemoveAt(0);
            double lineOffset = LineOffset;
            while (camShapes.Count > 0)
            {
                CAMShapeTool current = ordered.Last();
                UnitPoint from = current.CenterOfGravityPoint;
                CAMShapeTool? next = null;
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool candidate = camShapes[i];
                    UnitPoint to = candidate.CenterOfGravityPoint;
                    IDrawObject centerLine = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(from, to));
                    RectangleF boundingRect = centerLine.GetBoundingRect();
                    if (boundingRect.Width == 0.0)
                    {
                        boundingRect.Width = 0.1;
                    }
                    if (boundingRect.Height == 0.0)
                    {
                        boundingRect.Height = 0.1;
                    }
                    bool blocked = false;
                    IReadOnlyList<LineTool> guideLines = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(from, to, lineOffset);
                    double distanceBetweenShapes = CurrentCanvas.ConfigurationSettings.DistanceBetweenShapes;
                    IReadOnlyList<LineTool> clearanceLines = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(from, to, lineOffset + (distanceBetweenShapes * 2.0));
                    for (int j = 0; j < camShapes.Count; j++)
                    {
                        CAMShapeTool other = camShapes[j];
                        if (candidate == other || current == other)
                        {
                            continue;
                        }
                        List<IDrawObject> edges = other.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        for (int k = 0; k < edges.Count; k++)
                        {
                            IDrawObject edge = edges[k];
                            RectangleF edgeBounds = edge.GetBoundingRect();
                            if (edgeBounds.Width == 0.0)
                            {
                                edgeBounds.Width = 0.1;
                            }
                            if (edgeBounds.Height == 0.0)
                            {
                                edgeBounds.Height = 0.1;
                            }
                            if (IntersectionHelper.CheckIntersection(edge, guideLines[0]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection }
                                || IntersectionHelper.CheckIntersection(edge, guideLines[1]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection }
                                || IntersectionHelper.CheckIntersection(edge, clearanceLines[0]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection }
                                || IntersectionHelper.CheckIntersection(edge, clearanceLines[1]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection })
                            {
                                blocked = true;
                                break;
                            }
                        }
                        if (blocked)
                        {
                            break;
                        }
                    }
                    if (!blocked)
                    {
                        next = candidate;
                        break;
                    }
                }
                if (next == null)
                {
                    ordered.Add(camShapes[0]);
                    camShapes.RemoveAt(0);
                }
                else
                {
                    ordered.Add(next);
                    _ = camShapes.Remove(next);
                }
            }
            return ordered;
        }

        private static bool ReplaceShapeContents(CAMShapeTool camShape, List<CloseShapeTool> innerContours, List<CloseShapeTool> openShapes, List<CloseShapeTool> markingShapes, List<IDrawObject> commonCutObjects, bool clearSources)
        {
            List<CloseShapeTool> contours = ConnectPartCommandHelper.GetCloseShapes(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            if (contours != null && contours.Count != 0)
            {
                camShape.CAMShapeParam.ClosedShapeInnerObjects.Clear();
                camShape.CAMShapeParam.OpenShapes.Clear();
                camShape.CAMShapeParam.MarkingShapes.Clear();
                camShape.CAMShapeParam.CommonCutObjects.Clear();
                camShape.CAMShapeParam.ClosedShapeOuterLayer = contours[0];
                camShape.CAMShapeParam.ClosedShapeInnerObjects.AddRange([.. innerContours]);
                camShape.CAMShapeParam.OpenShapes.AddRange(openShapes);
                camShape.CAMShapeParam.MarkingShapes.AddRange(markingShapes);
                camShape.CAMShapeParam.CommonCutObjects.AddRange(commonCutObjects);
                if (clearSources)
                {
                    innerContours.Clear();
                    openShapes.Clear();
                    markingShapes.Clear();
                    commonCutObjects.Clear();
                }
                camShape.InvalidateOverlayGeometry();
                return true;
            }
            return false;
        }

        private static List<IDrawObject> GetRemainingEdges(CAMShapeTool camShape, List<LineTool> guides, UnitPoint boundingBoxCenter)
        {
            List<IDrawObject> edges = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
            List<IDrawObject> guideEdges = [.. edges.Where(edge => guides.Any(line => line.FamilyId == edge.FamilyId))];
            List<int> guideIndexes = [.. from edge in guideEdges
                                select edges.IndexOf(edge) into index
                                orderby index
                                select index];
            if (guideIndexes.Count == 0)
            {
                return [.. edges];
            }
            List<IDrawObject> beforeGuides = [.. edges.Take(guideIndexes[0])];
            List<IDrawObject> outside = [.. edges.Skip(guideIndexes[^1] + 1)];
            outside.AddRange(beforeGuides);
            List<IDrawObject> between = [.. edges];
            outside.ForEach(edge =>
            {
                _ = between.Remove(edge);
            });
            guideEdges.ForEach(edge =>
            {
                _ = between.Remove(edge);
            });
            RectangleF outsideBounds = RectangleHelper.GetBoundingRectangle(outside);
            UnitPoint outsideCenter = RectangleHelper.RectangleCenterPoint(outsideBounds);
            return outsideCenter.IsConnected(boundingBoxCenter) ? outside : between;
        }

        private void ConnectGroup(List<CAMShapeTool> parts, NestingTaskContext taskContext)
        {
            if (parts.Count < 2 || CurrentCanvas is not CamCanvas canvas)
            {
                return;
            }
            CAMShapeTool? connectedShape = null;
            List<ConnectedGroup> completed = [];
            List<CAMShapeTool> groupParts = [];
            List<LineTool> guides = [];
            int count = parts.Count;
            double projectionLength = canvas.ConfigurationSettings.SheetWidth;
            List<IDrawObject>? collectedEdges = null;
            parts = OrderByClearPath(parts);
            List<CloseShapeTool> innerContours = [];
            List<CloseShapeTool> openShapes = [];
            List<CloseShapeTool> markingShapes = [];
            List<IDrawObject> commonCutObjects = [];
            Dictionary<string, UndoRedoPartConnectionData>? snapshot = null;
            HashSet<int> usedGroupIds = [];
            for (int i = 0; i < parts.Count - 1; i++)
            {
                taskContext.CancellationToken.ThrowIfCancellationRequested();
                CAMShapeTool first = parts[i];
                CAMShapeTool second = parts[i + 1];
                if (!usedGroupIds.Contains(second.CommoncutGroupId) && !ConnectPartCommandHelper.IsSameCommonCutGroupId(first, second))
                {
                    if (groupParts.Count == 0)
                    {
                        groupParts.Add(parts[i]);
                        innerContours.Clear();
                        openShapes.Clear();
                        markingShapes.Clear();
                        commonCutObjects.Clear();
                        collectedEdges = null;
                        innerContours.AddRange(first.CAMShapeParam.ClosedShapeInnerObjects.Select(contour => (CloseShapeTool)contour.Clone()));
                        openShapes.AddRange(first.CAMShapeParam.OpenShapes.Select(contour => (CloseShapeTool)contour.Clone()));
                        markingShapes.AddRange(first.CAMShapeParam.MarkingShapes.Select(contour => (CloseShapeTool)contour.Clone()));
                        commonCutObjects.AddRange(first.CAMShapeParam.CommonCutObjects.Select(shape => shape.Clone()));
                    }
                    CloseShapeTool firstContour = first.CAMShapeParam.RequireClosedShapeOuterLayer();
                    CloseShapeTool secondContour = second.CAMShapeParam.RequireClosedShapeOuterLayer();
                    CollectConnectionEdges(firstContour, secondContour, collectedEdges, out List<IDrawObject> firstEdges, out List<IDrawObject> secondEdges);
                    (CAMShapeTool Shape, LineTool First, LineTool Second)? candidate =
                        FindConnectionCandidate(canvas, first, second, firstEdges, secondEdges, groupParts, projectionLength);
                    CAMShapeTool? merged = candidate is { } attempt
                        ? IConnectionStrategy.CreateValidShape(first, second, attempt.Shape)
                        : null;
                    if (candidate is { } connection && merged != null)
                    {
                        innerContours.AddRange(second.CAMShapeParam.ClosedShapeInnerObjects.Select(shape => (CloseShapeTool)shape.Clone()));
                        openShapes.AddRange(second.CAMShapeParam.OpenShapes.Select(shape => (CloseShapeTool)shape.Clone()));
                        markingShapes.AddRange(second.CAMShapeParam.MarkingShapes.Select(shape => (CloseShapeTool)shape.Clone()));
                        commonCutObjects.AddRange(second.CAMShapeParam.CommonCutObjects.Select(shape => shape.Clone()));

                        ConnectPartCommandHelper.SetOuterCloseShapeDirection(ref merged);
                        connectedShape = merged;
                        List<LineTool> connectionLines = [connection.First, connection.Second];
                        guides.AddRange(connectionLines);
                        if (first.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            _ = usedGroupIds.Add(first.CommoncutGroupId);
                        }
                        if (second.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            _ = usedGroupIds.Add(second.CommoncutGroupId);
                        }
                        if (first.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            snapshot ??= [];
                            CaptureCommonCutGroup(canvas, first, snapshot);
                        }
                        if (second.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            snapshot ??= [];
                            CaptureCommonCutGroup(canvas, second, snapshot);
                        }
                        merged.CommoncutGroupId = (first.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId) ? first.CommoncutGroupId : second.CommoncutGroupId;
                        if (merged.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && usedGroupIds.Contains(merged.CommoncutGroupId))
                        {
                            Dictionary<string, UndoRedoPartConnectionData>? earlierSnapshot = completed.Select(group => group.CommonCutSnapshot)
                                .FirstOrDefault(snapshot => snapshot != null && snapshot.Values.Any(entry => entry.CommonCutGroupId == merged.CommoncutGroupId));
                            if (!earlierSnapshot.IsNullOrEmpty())
                            {
                                IEnumerable<int> earlierGroupIds = from pair in earlierSnapshot
                                                                   select pair.Value into data
                                                                   select data.CommonCutGroupId into id
                                                                   where id != CommonConstants.DefaultCommonCutGroupId
                                                                   select id;
                                if (!earlierGroupIds.IsNullOrEmpty())
                                {
                                    earlierGroupIds = earlierGroupIds.Distinct();
                                    CAMShapeTool? earlierShape = completed.Select(group => group.Shape).FirstOrDefault(shape => earlierGroupIds.Contains(shape.CommoncutGroupId));
                                    if (earlierShape != null)
                                    {
                                        merged.CommoncutGroupId = earlierShape.CommoncutGroupId;
                                    }
                                }
                            }
                        }
                        parts.RemoveRange(i, 2);
                        if (parts.Count > i)
                        {
                            parts.Insert(i, merged);
                        }
                        else
                        {
                            parts.Add(merged);
                        }
                        i--;
                        groupParts.Add(second);
                        collectedEdges = GetRemainingEdges(merged, connectionLines, second.BoundingBoxCenter);
                    }
                    else
                    {
                        if (connectedShape != null)
                        {
                            _ = ReplaceShapeContents(first, innerContours, openShapes, markingShapes, commonCutObjects, clearSources: true);
                            completed.Add(new ConnectedGroup(connectedShape, [.. groupParts], [.. guides], snapshot));
                            snapshot = null;
                        }
                        groupParts.Clear();
                        guides.Clear();
                        connectedShape = null;
                        collectedEdges = null;
                    }
                    taskContext.ReportProgress((count - parts.Count) / (double)count * 100.0, string.Empty, string.Empty);
                }
                else if (connectedShape != null)
                {
                    completed.Add(new ConnectedGroup(connectedShape, [.. groupParts], [.. guides], snapshot));
                    snapshot = null;
                    groupParts.Clear();
                    guides.Clear();
                    connectedShape = null;
                }
            }
            if (groupParts.Count > 0 && connectedShape != null)
            {
                completed.Add(new ConnectedGroup(connectedShape, groupParts, guides, snapshot));
            }

            taskContext.CancellationToken.ThrowIfCancellationRequested();
            foreach (ConnectedGroup group in completed)
            {
                foreach (CAMShapeTool part in group.Parts)
                {
                    ConnectPartCommandHelper.DeleteFromCanvas(canvas, part);
                    canvas.ToolPath.DeleteAllLeadsOfCamShape(part);
                }
            }
            foreach (ConnectedGroup group in completed)
            {
                ConnectPartCommandHelper.AddToCanavs(canvas, group.Shape);
                if (group.CommonCutSnapshot is { } groupSnapshot &&
                    group.Parts.Any(part => part.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId))
                {
                    HashSet<int> groupIds = [.. groupSnapshot.Values.Select(entry => entry.CommonCutGroupId)
                        .Where(id => id != CommonConstants.DefaultCommonCutGroupId)];
                    foreach (CAMShapeTool part in canvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>())
                    {
                        if (groupIds.Contains(part.CommoncutGroupId))
                        {
                            part.CommoncutGroupId = group.Shape.CommoncutGroupId;
                        }
                    }
                }
                RegisterConnection(canvas, group.Shape, group.Parts, group.Guides, group.CommonCutSnapshot);
            }
            canvas.DataModel.RemoveSelectedObjects();
            CommonCanvas.Dispatcher.EnsureUIThread(canvas.DoInvalidate);
        }

        private static List<IDrawObject> OrderByNearestConnection(List<IDrawObject> edges, List<IDrawObject> otherEdges, double projectionLength)
        {
            return [.. edges.OrderBy(edge => otherEdges
                .Select(other => GetConnectionDistance(edge, other, projectionLength))
                .DefaultIfEmpty(double.PositiveInfinity).Min())];
        }

        private static double GetConnectionDistance(IDrawObject first, IDrawObject second, double projectionLength)
        {
            return FindConnectionPoints(first, second, projectionLength) is (var start, var end)
                ? PointHelper.Distance(start, end)
                : double.PositiveInfinity;
        }

        private static void CaptureCommonCutGroup(CamCanvas camCanvas, CAMShapeTool camShape, Dictionary<string, UndoRedoPartConnectionData> snapshot)
        {
            IEnumerable<CAMShapeTool> sameGroup = from part in camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                  where part.CommoncutGroupId == camShape.CommoncutGroupId
                                                  select part;
            foreach (CAMShapeTool part in sameGroup)
            {
                if (!snapshot.ContainsKey(part.UniqueID))
                {
                    snapshot[part.UniqueID] = new UndoRedoPartConnectionData
                    {
                        Camshape = part,
                        CommonCutGroupId = part.CommoncutGroupId
                    };
                }
            }
        }

        private (CAMShapeTool Shape, LineTool First, LineTool Second)? FindConnectionCandidate(CamCanvas canvas,
            CAMShapeTool firstShape, CAMShapeTool secondShape, List<IDrawObject> firstEdges, List<IDrawObject> secondEdges,
            List<CAMShapeTool> group, double projectionLength)
        {
            List<IDrawObject> orderedFirstEdges = OrderByNearestConnection(firstEdges, secondEdges, projectionLength);
            foreach (IDrawObject firstEdge in orderedFirstEdges)
            {
                if (firstEdge.OperationMode.Mode != CommonEnums.EOperationMode.Cutting)
                {
                    continue;
                }
                // Keep the last ordering for distance ties, matching the stable sort of successive candidates.
                secondEdges = [.. secondEdges.OrderBy(edge => GetConnectionDistance(firstEdge, edge, projectionLength))];
                foreach (IDrawObject secondEdge in secondEdges)
                {
                    if (secondEdge.OperationMode.Mode == CommonEnums.EOperationMode.Cutting &&
                        FindConnectionPoints(firstEdge, secondEdge, projectionLength) is (var from, var to) &&
                        TryCreateConnection(canvas, firstShape, secondShape, firstEdge, secondEdge, from, to, group) is { } result)
                    {
                        result.Shape.DrawingFillColor = firstShape.DrawingFillColor;
                        return result;
                    }
                }
            }
            return null;
        }

        private (CAMShapeTool Shape, LineTool First, LineTool Second)? TryCreateConnection(CamCanvas canvas,
            CAMShapeTool firstShape, CAMShapeTool secondShape, IDrawObject firstEdge, IDrawObject secondEdge,
            UnitPoint from, UnitPoint to, List<CAMShapeTool> group)
        {
            LineParameter center = new(from, to);
            bool bothLines = firstEdge is LineTool && secondEdge is LineTool;
            if (IntersectsOtherEdges(firstShape, firstEdge, center, bothLines) ||
                IntersectsOtherEdges(secondShape, secondEdge, center, bothLines))
            {
                return null;
            }

            List<CAMShapeTool> obstacles = [.. canvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()];
            RemoveFromObstacles(obstacles, firstShape);
            RemoveFromObstacles(obstacles, secondShape);
            group.ForEach(part => RemoveFromObstacles(obstacles, part));
            IReadOnlyList<LineTool> guideLines = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(from, to, LineOffset);
            foreach (CAMShapeTool obstacle in obstacles)
            {
                List<IDrawObject> edges = obstacle.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                if (IsLineSelfIntersecting(edges, guideLines[0].LineParam) || IsLineSelfIntersecting(edges, guideLines[1].LineParam))
                {
                    return null;
                }
            }

            CAMShapeTool? shape = IConnectionStrategy.PerformConnection(canvas, firstShape, secondShape, from, to, LineOffset, group);
            return shape?.CAMShapeParam.ConnectionDataContainer?.ConnectionsList.LastOrDefault() is
            { ConnectionLine1: { } first, ConnectionLine2: { } second }
                ? (shape, first, second)
                : null;
        }

        private static bool IntersectsOtherEdges(CAMShapeTool shape, IDrawObject contact, LineParameter line, bool skipNeighbors)
        {
            List<IDrawObject> edges = [.. shape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            if (skipNeighbors)
            {
                IDrawObject? previous = ShapeHelper.GetPreviousNonLoopShape(contact, edges);
                IDrawObject? next = ShapeHelper.GetNextNonLoopShape(contact, edges);
                if (previous != null)
                {
                    _ = edges.Remove(previous);
                }
                if (next != null)
                {
                    _ = edges.Remove(next);
                }
            }
            _ = edges.Remove(contact);
            return IsLineSelfIntersecting(edges, line);
        }

        private static void RemoveFromObstacles(List<CAMShapeTool> obstacles, CAMShapeTool camShape)
        {
            if (obstacles.Contains(camShape))
            {
                _ = obstacles.Remove(camShape);
            }
            else if (!camShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camShape.CAMShapeParam.ConnectionDataContainer.RequireParticipantCamShapes().ForEach(participant =>
                {
                    _ = obstacles.Remove(participant);
                });
            }
        }

        private static void RegisterConnection(CamCanvas canvas, CAMShapeTool shape, List<CAMShapeTool> parts, List<LineTool> guides, Dictionary<string, UndoRedoPartConnectionData>? commonCutSnapshot)
        {
            string fileName = (string)(shape.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
            _ = new CCAImportExport().Save([shape], fileName);
            List<LineTool> partLines = [];
            List<CAMShapeTool> realParts = [];
            foreach (CAMShapeTool part in parts)
            {
                realParts.AddRange(ConnectPartCommandHelper.GetRealParts(canvas, part, ref partLines));
            }
            List<LineTool> allLines = [.. partLines, .. guides];
            canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnectionAutomatically(parts, shape, commonCutSnapshot));
            shape.IsSelected = false;
            CAMShapeTool clone = (CAMShapeTool)shape.Clone();
            ConnectedPartInfo connectedPart = PartPanelHelper.CreateConnectedPart(clone, realParts, allLines, canvas);
            connectedPart.NestedParts = 1;
            CommonCanvas.Dispatcher.EnsureUIThread(() =>
            {
                canvas.PartsCollection.Add(connectedPart);
            });
        }

        private static bool IsLineSelfIntersecting(IEnumerable<IDrawObject> drawingObjects, LineParameter line)
        {
            foreach (IDrawObject edge in drawingObjects)
            {
                CollisionStatus collision = edge switch
                {
                    { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter fixedLine } =>
                        ShapeIntersectionHelper.LineLineIntersection(fixedLine, line, CommonConstants.LineIntersectionTestTolerance),
                    { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } =>
                        ShapeIntersectionHelper.LineCurveIntersection(line, curve, CommonConstants.IntersectionTestTolerance),
                    { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle } =>
                        ShapeIntersectionHelper.LineCircleIntersection(line, circle, CommonConstants.IntersectionTestTolerance),
                    { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc } =>
                        ShapeIntersectionHelper.LineCurveIntersection(line, arc.GetCurveParameter(), CommonConstants.IntersectionTestTolerance),
                    PolyLineTool polyline => IntersectSegments(polyline.PolyLineParam.PolylinePoints, line),
                    _ => IntersectSegments(edge.GetPolylinePoints(isAllPoints: true), line)
                };
                if (collision.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                {
                    return true;
                }
            }
            return false;
        }

        private static CollisionStatus IntersectSegments(IReadOnlyList<UnitPoint> points, LineParameter line)
        {
            for (int index = 1; index < points.Count; index++)
            {
                LineParameter segment = new(points[index - 1], points[index]);
                CollisionStatus collision = ShapeIntersectionHelper.LineLineIntersection(segment, line, CommonConstants.LineIntersectionTestTolerance);
                if (collision.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                {
                    return collision;
                }
            }
            return new CollisionStatus();
        }

        internal static (UnitPoint First, UnitPoint Second)? FindConnectionPoints(IDrawObject first, IDrawObject second, double projectionLength)
        {
            if (first is LineTool firstLine && second is LineTool secondLine)
            {
                return FindLineConnectionPoints(firstLine, secondLine, projectionLength);
            }

            IShapeParameter firstShape = first.ShapeParam;
            IShapeParameter secondShape = second.ShapeParam;
            UnitPoint firstPoint;
            UnitPoint secondPoint;
            switch (firstShape, secondShape)
            {
                case (LineParameter line, _):
                    firstPoint = GetLineMidpoint(line);
                    secondPoint = ProjectToward(secondShape, firstPoint);
                    break;
                case (_, LineParameter line):
                    secondPoint = GetLineMidpoint(line);
                    firstPoint = ProjectToward(firstShape, secondPoint);
                    break;
                case (PolyLineParameter polyline, _):
                    firstPoint = GetPolyLinePointToConnect(polyline, second);
                    secondPoint = ProjectToward(secondShape, firstPoint);
                    break;
                case (_, PolyLineParameter polyline):
                    secondPoint = GetPolyLinePointToConnect(polyline, first);
                    firstPoint = ProjectToward(firstShape, secondPoint);
                    break;
                default:
                    UnitPoint firstCenter = GetRadialCenter(firstShape);
                    UnitPoint secondCenter = GetRadialCenter(secondShape);
                    if (firstCenter.IsNullOrEmpty() || secondCenter.IsNullOrEmpty())
                    {
                        return null;
                    }

                    if (secondShape is CircleParameter && firstShape is CircleParameter or EllipseParameter)
                    {
                        firstPoint = ProjectToward(firstShape, secondCenter);
                        secondPoint = ProjectToward(secondShape, firstCenter);
                    }
                    else if (firstShape is ArcParameter or CurveParameter)
                    {
                        firstPoint = ProjectToward(firstShape, secondCenter);
                        secondPoint = ProjectToward(secondShape, firstPoint);
                    }
                    else
                    {
                        secondPoint = ProjectToward(secondShape, firstCenter);
                        firstPoint = ProjectToward(firstShape, secondPoint);
                    }
                    break;
            }
            return firstPoint.IsNullOrEmpty() || secondPoint.IsNullOrEmpty() ? null : (firstPoint, secondPoint);
        }

        private static UnitPoint GetRadialCenter(IShapeParameter shape)
        {
            return shape switch
            {
                ArcParameter arc => arc.CenterPoint,
                CurveParameter curve => curve.CenterPoint,
                CircleParameter circle => circle.CenterPoint,
                EllipseParameter ellipse => ellipse.CenterPoint,
                _ => UnitPoint.Null
            };
        }

        private static UnitPoint ProjectToward(IShapeParameter shape, UnitPoint target)
        {
            return target.IsNullOrEmpty()
                ? UnitPoint.Null
                : shape switch
                {
                    ArcParameter arc => GetArcPointToConnect(arc, target),
                    CurveParameter curve => GetCurvePointToConnect(curve, target),
                    CircleParameter circle => GetCirclePointToConnect(circle, target),
                    EllipseParameter ellipse => GetEllipsePointToConnect(ellipse, target),
                    PolyLineParameter polyline => GetPolyLinePointToConnect(polyline, target),
                    _ => UnitPoint.Null
                };
        }

        private static (UnitPoint First, UnitPoint Second)? FindLineConnectionPoints(LineTool first, LineTool second, double projectionLength)
        {
            if (FindLineContactPoints(first, second, out UnitPoint firstContact, out UnitPoint secondContact))
            {
                return (firstContact, secondContact);
            }

            LineParameter firstLine = first.LineParam;
            LineParameter secondLine = second.LineParam;
            UnitPoint firstMidpoint = GetLineMidpoint(firstLine);
            double firstNormal = LineHelper.LineAngleR(firstLine.StartPoint, firstLine.EndPoint, 0.0) + (Math.PI / 2.0);
            UnitPoint secondPoint = GetLinePointToConnect(secondLine, firstMidpoint, firstNormal, projectionLength);
            double angle = LineHelper.LineAngle(firstMidpoint, secondPoint) % 180.0;
            if (!angle.EqualsInPrecision4(ConversionHelper.RadiansToDegrees(firstNormal) % 180.0))
            {
                UnitPoint secondMidpoint = GetLineMidpoint(secondLine);
                double secondNormal = LineHelper.LineAngleR(secondLine.StartPoint, secondLine.EndPoint, 0.0) + (Math.PI / 2.0);
                UnitPoint firstPoint = GetLinePointToConnect(firstLine, secondMidpoint, secondNormal, projectionLength);
                double alternateAngle = LineHelper.LineAngle(firstPoint, secondMidpoint) % 180.0;
                if (alternateAngle.EqualsInPrecision4(ConversionHelper.RadiansToDegrees(secondNormal) % 180.0))
                {
                    return (firstPoint, secondMidpoint);
                }
            }
            return firstMidpoint.IsNullOrEmpty() || secondPoint.IsNullOrEmpty() ? null : (firstMidpoint, secondPoint);
        }

        private static bool FindLineContactPoints(LineTool firstLine, LineTool secondLine, out UnitPoint firstPoint, out UnitPoint secondPoint)
        {
            UnitPoint contact = FindPerpendicularContact(firstLine, secondLine, fromStart: true);
            if (!contact.IsNullOrEmpty())
            {
                firstPoint = firstLine.LineParam.StartPoint;
                secondPoint = contact;
                return true;
            }
            contact = FindPerpendicularContact(firstLine, secondLine, fromStart: false);
            if (!contact.IsNullOrEmpty())
            {
                firstPoint = firstLine.LineParam.EndPoint;
                secondPoint = contact;
                return true;
            }
            contact = FindPerpendicularContact(secondLine, firstLine, fromStart: true);
            if (!contact.IsNullOrEmpty())
            {
                firstPoint = contact;
                secondPoint = secondLine.LineParam.StartPoint;
                return true;
            }
            contact = FindPerpendicularContact(secondLine, firstLine, fromStart: false);
            if (!contact.IsNullOrEmpty())
            {
                firstPoint = contact;
                secondPoint = secondLine.LineParam.EndPoint;
                return true;
            }
            double startAngle = LineHelper.LineAngle(firstLine.LineParam.StartPoint, secondLine.LineParam.StartPoint);
            if (IsSameDirection(firstLine.LineParam.Angle, secondLine.LineParam.Angle) && IsSameDirection(firstLine.LineParam.Angle, startAngle))
            {
                firstPoint = firstLine.LineParam.StartPoint;
                secondPoint = secondLine.LineParam.StartPoint;
                double shortest = PointHelper.Distance(firstPoint, secondPoint);
                double distance = PointHelper.Distance(firstLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
                if (distance < shortest)
                {
                    firstPoint = firstLine.LineParam.StartPoint;
                    secondPoint = secondLine.LineParam.EndPoint;
                    shortest = distance;
                }
                distance = PointHelper.Distance(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint);
                if (distance < shortest)
                {
                    firstPoint = firstLine.LineParam.EndPoint;
                    secondPoint = secondLine.LineParam.StartPoint;
                    shortest = distance;
                }
                distance = PointHelper.Distance(firstLine.LineParam.EndPoint, secondLine.LineParam.EndPoint);
                if (distance < shortest)
                {
                    firstPoint = firstLine.LineParam.EndPoint;
                    secondPoint = secondLine.LineParam.EndPoint;
                }
                return true;
            }
            firstPoint = UnitPoint.Empty;
            secondPoint = UnitPoint.Empty;
            return false;
        }

        private static bool IsSameDirection(double angle, double otherAngle)
        {
            return (angle % 180.0).EqualsInPrecision(otherAngle % 180.0, 0.1);
        }

        private static UnitPoint FindPerpendicularContact(LineTool firstLine, LineTool secondLine, bool fromStart)
        {
            double angle = ConversionHelper.DegressToRadians(firstLine.LineParam.Angle + 90.0);
            double length = 1.0;
            UnitPoint origin = fromStart ? firstLine.LineParam.StartPoint : firstLine.LineParam.EndPoint;
            UnitPoint end = HitUtil.LineEndpointFloating(origin, angle, length, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(origin, end));
            return LineHelper.FindApparentIntersectPoint(line, secondLine, bool0: true, bool1: false);
        }

        private static UnitPoint GetLineMidpoint(LineParameter line)
        {
            return new UnitPoint(LineHelper.LineMidpointWhole(line.StartPoint, line.EndPoint));
        }

        private static UnitPoint GetCirclePointToConnect(CircleParameter circleParam, UnitPoint referancePoint)
        {
            double angle = LineHelper.LineAngleR(circleParam.CenterPoint, referancePoint, 0.0);
            return CircleHelper.PointOnCircle(circleParam.CenterPoint, circleParam.Radius, angle);
        }

        private static UnitPoint GetEllipsePointToConnect(EllipseParameter ellipseParam, UnitPoint referancePoint)
        {
            double angleR = LineHelper.LineAngleR(ellipseParam.CenterPoint, referancePoint, 0.0);
            return EllipseHelper.GetPointOnEllipseUsingLinearEqn(ellipseParam, angleR);
        }

        private static UnitPoint GetArcPointToConnect(ArcParameter arcParam, UnitPoint referancePoint)
        {
            double angle = LineHelper.LineAngle(arcParam.CenterPoint, referancePoint);
            if (arcParam.IsAngleOnArc(angle, 0.1))
            {
                double radians = ConversionHelper.DegressToRadians(angle);
                return CircleHelper.PointOnCircle(arcParam.CenterPoint, arcParam.Radius, radians);
            }
            return arcParam.ArcCenter;
        }

        private static UnitPoint GetCurvePointToConnect(CurveParameter curveParam, UnitPoint referancePoint)
        {
            double angle = LineHelper.LineAngle(curveParam.CenterPoint, referancePoint);
            if (curveParam.IsAngleOnCurve(angle, 0.1))
            {
                double radians = ConversionHelper.DegressToRadians(angle);
                return CircleHelper.PointOnCircle(curveParam.CenterPoint, curveParam.Radius, radians);
            }
            return curveParam.ArcCenter;
        }

        private static UnitPoint GetLinePointToConnect(LineParameter lineParam, UnitPoint referancePoint, double lineAngleR, double projectionLength)
        {
            UnitPoint forward = HitUtil.LineEndpointFloating(referancePoint, lineAngleR, projectionLength, roundToWhole: false);
            UnitPoint backward = HitUtil.LineEndpointFloating(referancePoint, lineAngleR, -projectionLength, roundToWhole: false);
            UnitPoint result = LineHelper.LinesIntersectPoint(forward, backward, lineParam.StartPoint, lineParam.EndPoint);
            return result.IsEmpty ? LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint) : result;
        }

        private static UnitPoint GetPolyLinePointToConnect(PolyLineParameter polylinePram, UnitPoint referancePoint)
        {
            List<UnitPoint> points = polylinePram.PolylinePoints;
            return points.Count == 0
                ? UnitPoint.Null
                : points.MinBy(point => PointHelper.Distance(point, referancePoint));
        }

        private static UnitPoint GetPolyLinePointToConnect(PolyLineParameter polylinePram, IDrawObject target)
        {
            UnitPoint[] samples = target.GetPolylinePoints(isAllPoints: false);
            List<UnitPoint> polylinePoints = polylinePram.PolylinePoints;
            if (polylinePoints.Count == 0 || samples.Length == 0)
            {
                return UnitPoint.Null;
            }
            UnitPoint result = polylinePoints[0];
            double shortest = PointHelper.Distance(result, samples[0]);
            for (int i = 0; i < polylinePoints.Count; i++)
            {
                UnitPoint point = polylinePoints[i];
                foreach (UnitPoint sample in samples)
                {
                    double distance = PointHelper.Distance(point, sample);
                    if (distance < shortest)
                    {
                        shortest = distance;
                        result = point;
                    }
                }
            }
            return result;
        }
    }
}
