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
                CAMShapeTool cAMShapeTool = camShapes[i];
                for (int j = 0; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
                {
                    CloseShapeTool closeShapeTool_ = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
                    List<CAMShapeTool> list = Method3(closeShapeTool_, camShapes);
                    if (list.Count > 0)
                    {
                        groups.Add(list);
                        list.ForEach(camShape =>
                        {
                            _ = camShapes.Remove(camShape);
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

        private static List<CAMShapeTool> Method3(CloseShapeTool closeShape, List<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> list =
            [
                .. camShapes.Where(shape => shape.CAMShapeParam.RequireClosedShapeOuterLayer().PolylinePoints is [var point, ..] &&
                    closeShape.IsPointInside(point)),
            ];
            for (int num = 0; num < list.Count; num++)
            {
                UnitPoint unitPoint = list[num].CAMShapeParam.RequireClosedShapeOuterLayer().PolylinePoints.First();
                if (list.Skip(num + 1).Any(camShape => camShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint)))
                {
                    list.RemoveAt(num);
                    num--;
                }
            }
            return list;
        }

        private static void Method4(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, List<IDrawObject>? firstDrawObjects, out List<IDrawObject> secondDrawObjects, out List<IDrawObject> thirdDrawObjects)
        {
            if (firstDrawObjects != null && firstDrawObjects.Count != 0)
            {
                RectangleF rectangleF = RectangleF.Union(RectangleHelper.GetBoundingRectangle(firstDrawObjects), secondCloseShape.GetBoundingRect());
                foreach (IDrawObject drawingObject in firstCloseShape.CloseShapeParam.DrawingObjects)
                {
                    RectangleF boundingRect = drawingObject.GetBoundingRect();
                    if (boundingRect.Width == 0.0)
                    {
                        boundingRect.Width = 0.1;
                    }
                    if (boundingRect.Height == 0.0)
                    {
                        boundingRect.Height = 0.1;
                    }
                    if ((rectangleF.IntersectsWith(boundingRect) || rectangleF.Contains(boundingRect)) && !firstDrawObjects.Contains(drawingObject))
                    {
                        firstDrawObjects.Add(drawingObject);
                    }
                }
            }
            else
            {
                firstDrawObjects = [.. firstCloseShape.CloseShapeParam.DrawingObjects];
            }
            secondDrawObjects = [.. firstDrawObjects];
            thirdDrawObjects = [.. secondCloseShape.CloseShapeParam.DrawingObjects];
        }

        private List<CAMShapeTool> Method5(List<CAMShapeTool> camShapes)
        {
            List<CAMShapeTool> list = [camShapes[0]];
            camShapes.RemoveAt(0);
            double lineOffset = LineOffset;
            while (camShapes.Count > 0)
            {
                CAMShapeTool cAMShapeTool = list.Last();
                UnitPoint centerOfGravityPoint = cAMShapeTool.CenterOfGravityPoint;
                CAMShapeTool? cAMShapeTool2 = null;
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool cAMShapeTool3 = camShapes[i];
                    UnitPoint centerOfGravityPoint2 = cAMShapeTool3.CenterOfGravityPoint;
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(centerOfGravityPoint, centerOfGravityPoint2));
                    RectangleF boundingRect = drawObject.GetBoundingRect();
                    if (boundingRect.Width == 0.0)
                    {
                        boundingRect.Width = 0.1;
                    }
                    if (boundingRect.Height == 0.0)
                    {
                        boundingRect.Height = 0.1;
                    }
                    bool flag = false;
                    IReadOnlyList<LineTool> connectingLinesFromPoints = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(centerOfGravityPoint, centerOfGravityPoint2, lineOffset);
                    double distanceBetweenShapes = CurrentCanvas.ConfigurationSettings.DistanceBetweenShapes;
                    IReadOnlyList<LineTool> connectingLinesFromPoints2 = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(centerOfGravityPoint, centerOfGravityPoint2, lineOffset + (distanceBetweenShapes * 2.0));
                    for (int j = 0; j < camShapes.Count; j++)
                    {
                        CAMShapeTool cAMShapeTool4 = camShapes[j];
                        if (cAMShapeTool3 == cAMShapeTool4 || cAMShapeTool == cAMShapeTool4)
                        {
                            continue;
                        }
                        List<IDrawObject> drawingObjects = cAMShapeTool4.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        for (int k = 0; k < drawingObjects.Count; k++)
                        {
                            IDrawObject firstDrawObject = drawingObjects[k];
                            RectangleF boundingRect2 = firstDrawObject.GetBoundingRect();
                            if (boundingRect2.Width == 0.0)
                            {
                                boundingRect2.Width = 0.1;
                            }
                            if (boundingRect2.Height == 0.0)
                            {
                                boundingRect2.Height = 0.1;
                            }
                            if (IntersectionHelper.CheckIntersection(firstDrawObject, connectingLinesFromPoints[0]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection }
                                || IntersectionHelper.CheckIntersection(firstDrawObject, connectingLinesFromPoints[1]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection }
                                || IntersectionHelper.CheckIntersection(firstDrawObject, connectingLinesFromPoints2[0]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection }
                                || IntersectionHelper.CheckIntersection(firstDrawObject, connectingLinesFromPoints2[1]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection })
                            {
                                flag = true;
                                break;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                    }
                    if (!flag)
                    {
                        cAMShapeTool2 = cAMShapeTool3;
                        break;
                    }
                }
                if (cAMShapeTool2 == null)
                {
                    list.Add(camShapes[0]);
                    camShapes.RemoveAt(0);
                }
                else
                {
                    list.Add(cAMShapeTool2);
                    _ = camShapes.Remove(cAMShapeTool2);
                }
            }
            return list;
        }

        private static bool Method7(CAMShapeTool camShape, List<CloseShapeTool> firstCloseShapes, List<CloseShapeTool> secondCloseShapes, List<CloseShapeTool> thirdCloseShapes, List<IDrawObject> drawObjects, bool bool_3)
        {
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            if (closeShapes != null && closeShapes.Count != 0)
            {
                camShape.CAMShapeParam.ClosedShapeInnerObjects.Clear();
                camShape.CAMShapeParam.OpenShapes.Clear();
                camShape.CAMShapeParam.MarkingShapes.Clear();
                camShape.CAMShapeParam.CommonCutObjects.Clear();
                camShape.CAMShapeParam.ClosedShapeOuterLayer = closeShapes[0];
                camShape.CAMShapeParam.ClosedShapeInnerObjects.AddRange([.. firstCloseShapes]);
                camShape.CAMShapeParam.OpenShapes.AddRange(secondCloseShapes);
                camShape.CAMShapeParam.MarkingShapes.AddRange(thirdCloseShapes);
                camShape.CAMShapeParam.CommonCutObjects.AddRange(drawObjects);
                if (bool_3)
                {
                    firstCloseShapes.Clear();
                    secondCloseShapes.Clear();
                    thirdCloseShapes.Clear();
                    drawObjects.Clear();
                }
                camShape.InvalidateOverlayGeometry();
                return true;
            }
            return false;
        }

        private static List<IDrawObject> Method8(CAMShapeTool camShape, List<LineTool> lines, UnitPoint boundingBoxCenter)
        {
            List<IDrawObject> drawObjects = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
            List<IDrawObject> list = [.. drawObjects.Where(idrawObject_0 => lines.Any(line => line.FamilyId == idrawObject_0.FamilyId))];
            List<int> source = [.. from idrawObject_0 in list
                                select drawObjects.IndexOf(idrawObject_0) into int_0
                                orderby int_0
                                select int_0];
            if (source.Count == 0)
            {
                return [.. drawObjects];
            }
            List<IDrawObject> collection = [.. drawObjects.Take(source[0])];
            List<IDrawObject> otherDrawObjects = [.. drawObjects.Skip(source[^1] + 1)];
            otherDrawObjects.AddRange(collection);
            List<IDrawObject> thirdDrawObjects = [.. drawObjects];
            otherDrawObjects.ForEach(idrawObject_0 =>
            {
                _ = thirdDrawObjects.Remove(idrawObject_0);
            });
            list.ForEach(idrawObject_0 =>
            {
                _ = thirdDrawObjects.Remove(idrawObject_0);
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(otherDrawObjects);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            return unitPoint.IsConnected(boundingBoxCenter) ? otherDrawObjects : thirdDrawObjects;
        }

        private void ConnectGroup(List<CAMShapeTool> list_2, NestingTaskContext taskContext)
        {
            if (list_2.Count < 2 || CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            CAMShapeTool? cAMShapeTool = null;
            List<ConnectedGroup> completed = [];
            List<CAMShapeTool> camShapes = [];
            List<LineTool> guides = [];
            int count = list_2.Count;
            double projectionLength = wPFCamCanvas.ConfigurationSettings.SheetWidth;
            List<IDrawObject>? firstDrawObjects = null;
            list_2 = Method5(list_2);
            List<CloseShapeTool> firstCloseShapes = [];
            List<CloseShapeTool> secondCloseShapes = [];
            List<CloseShapeTool> thirdCloseShapes = [];
            List<IDrawObject> drawObjects = [];
            Dictionary<string, UndoRedoPartConnectionData>? dictionary = null;
            HashSet<int> hashSet = [];
            for (int i = 0; i < list_2.Count - 1; i++)
            {
                taskContext.CancellationToken.ThrowIfCancellationRequested();
                CAMShapeTool cAMShapeTool2 = list_2[i];
                CAMShapeTool cAMShapeTool3 = list_2[i + 1];
                if (!hashSet.Contains(cAMShapeTool3.CommoncutGroupId) && !ConnectPartCommandHelper.IsSameCommonCutGroupId(cAMShapeTool2, cAMShapeTool3))
                {
                    if (camShapes.Count == 0)
                    {
                        camShapes.Add(list_2[i]);
                        firstCloseShapes.Clear();
                        secondCloseShapes.Clear();
                        thirdCloseShapes.Clear();
                        drawObjects.Clear();
                        firstDrawObjects = null;
                        firstCloseShapes.AddRange(cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Select(closeShapeTool_0 => (CloseShapeTool)closeShapeTool_0.Clone()));
                        secondCloseShapes.AddRange(cAMShapeTool2.CAMShapeParam.OpenShapes.Select(closeShapeTool_0 => (CloseShapeTool)closeShapeTool_0.Clone()));
                        thirdCloseShapes.AddRange(cAMShapeTool2.CAMShapeParam.MarkingShapes.Select(closeShapeTool_0 => (CloseShapeTool)closeShapeTool_0.Clone()));
                        drawObjects.AddRange(cAMShapeTool2.CAMShapeParam.CommonCutObjects.Select(shape => shape.Clone()));
                    }
                    CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer();
                    CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer();
                    Method4(closedShapeOuterLayer, closedShapeOuterLayer2, firstDrawObjects, out List<IDrawObject> firstEdges, out List<IDrawObject> secondEdges);
                    (CAMShapeTool Shape, LineTool First, LineTool Second)? candidate =
                        FindConnectionCandidate(wPFCamCanvas, cAMShapeTool2, cAMShapeTool3, firstEdges, secondEdges, camShapes, projectionLength);
                    CAMShapeTool? camShape = candidate is { } attempt
                        ? IConnectionStrategy.CreateValidShape(cAMShapeTool2, cAMShapeTool3, attempt.Shape)
                        : null;
                    if (candidate is { } connection && camShape != null)
                    {
                        firstCloseShapes.AddRange(cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects.Select(shape => (CloseShapeTool)shape.Clone()));
                        secondCloseShapes.AddRange(cAMShapeTool3.CAMShapeParam.OpenShapes.Select(shape => (CloseShapeTool)shape.Clone()));
                        thirdCloseShapes.AddRange(cAMShapeTool3.CAMShapeParam.MarkingShapes.Select(shape => (CloseShapeTool)shape.Clone()));
                        drawObjects.AddRange(cAMShapeTool3.CAMShapeParam.CommonCutObjects.Select(shape => shape.Clone()));

                        ConnectPartCommandHelper.SetOuterCloseShapeDirection(ref camShape);
                        cAMShapeTool = camShape;
                        List<LineTool> lines = [connection.First, connection.Second];
                        guides.AddRange(lines);
                        if (cAMShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            _ = hashSet.Add(cAMShapeTool2.CommoncutGroupId);
                        }
                        if (cAMShapeTool3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            _ = hashSet.Add(cAMShapeTool3.CommoncutGroupId);
                        }
                        if (cAMShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            dictionary ??= [];
                            CaptureCommonCutGroup(wPFCamCanvas, cAMShapeTool2, dictionary);
                        }
                        if (cAMShapeTool3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            dictionary ??= [];
                            CaptureCommonCutGroup(wPFCamCanvas, cAMShapeTool3, dictionary);
                        }
                        camShape.CommoncutGroupId = (cAMShapeTool2.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId) ? cAMShapeTool2.CommoncutGroupId : cAMShapeTool3.CommoncutGroupId;
                        if (camShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && hashSet.Contains(camShape.CommoncutGroupId))
                        {
                            Dictionary<string, UndoRedoPartConnectionData>? dictionary2 = completed.Select(group => group.CommonCutSnapshot)
                                .FirstOrDefault(snapshot => snapshot != null && snapshot.Values.Any(entry => entry.CommonCutGroupId == camShape.CommoncutGroupId));
                            if (!dictionary2.IsNullOrEmpty())
                            {
                                IEnumerable<int> ienumerable_0 = from keyValuePair_0 in dictionary2
                                                                 select keyValuePair_0.Value into undoRedoPartConnectionData_0
                                                                 select undoRedoPartConnectionData_0.CommonCutGroupId into num4
                                                                 where num4 != CommonConstants.DefaultCommonCutGroupId
                                                                 select num4;
                                if (!ienumerable_0.IsNullOrEmpty())
                                {
                                    ienumerable_0 = ienumerable_0.Distinct();
                                    CAMShapeTool? cAMShapeTool5 = completed.Select(group => group.Shape).FirstOrDefault(shape => ienumerable_0.Contains(shape.CommoncutGroupId));
                                    if (cAMShapeTool5 != null)
                                    {
                                        camShape.CommoncutGroupId = cAMShapeTool5.CommoncutGroupId;
                                    }
                                }
                            }
                        }
                        list_2.RemoveRange(i, 2);
                        if (list_2.Count > i)
                        {
                            list_2.Insert(i, camShape);
                        }
                        else
                        {
                            list_2.Add(camShape);
                        }
                        i--;
                        camShapes.Add(cAMShapeTool3);
                        firstDrawObjects = Method8(camShape, lines, cAMShapeTool3.BoundingBoxCenter);
                    }
                    else
                    {
                        if (cAMShapeTool != null)
                        {
                            _ = Method7(cAMShapeTool2, firstCloseShapes, secondCloseShapes, thirdCloseShapes, drawObjects, bool_3: true);
                            completed.Add(new ConnectedGroup(cAMShapeTool, [.. camShapes], [.. guides], dictionary));
                            dictionary = null;
                        }
                        camShapes.Clear();
                        guides.Clear();
                        cAMShapeTool = null;
                        firstDrawObjects = null;
                    }
                    taskContext.ReportProgress((count - list_2.Count) / (double)count * 100.0, string.Empty, string.Empty);
                }
                else if (cAMShapeTool != null)
                {
                    completed.Add(new ConnectedGroup(cAMShapeTool, [.. camShapes], [.. guides], dictionary));
                    dictionary = null;
                    camShapes.Clear();
                    guides.Clear();
                    cAMShapeTool = null;
                }
            }
            if (camShapes.Count > 0 && cAMShapeTool != null)
            {
                completed.Add(new ConnectedGroup(cAMShapeTool, camShapes, guides, dictionary));
            }

            taskContext.CancellationToken.ThrowIfCancellationRequested();
            foreach (ConnectedGroup group in completed)
            {
                foreach (CAMShapeTool part in group.Parts)
                {
                    ConnectPartCommandHelper.DeleteFromCanvas(wPFCamCanvas, part);
                    wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(part);
                }
            }
            foreach (ConnectedGroup group in completed)
            {
                ConnectPartCommandHelper.AddToCanavs(wPFCamCanvas, group.Shape);
                if (group.CommonCutSnapshot is { } snapshot &&
                    group.Parts.Any(part => part.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId))
                {
                    HashSet<int> groupIds = [.. snapshot.Values.Select(entry => entry.CommonCutGroupId)
                        .Where(id => id != CommonConstants.DefaultCommonCutGroupId)];
                    foreach (CAMShapeTool part in wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>())
                    {
                        if (groupIds.Contains(part.CommoncutGroupId))
                        {
                            part.CommoncutGroupId = group.Shape.CommoncutGroupId;
                        }
                    }
                }
                RegisterConnection(wPFCamCanvas, group.Shape, group.Parts, group.Guides, group.CommonCutSnapshot);
            }
            wPFCamCanvas.DataModel.RemoveSelectedObjects();
            CommonCanvas.Dispatcher.EnsureUIThread(wPFCamCanvas.DoInvalidate);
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

        private static void CaptureCommonCutGroup(CamCanvas camCanvas, CAMShapeTool camShape, Dictionary<string, UndoRedoPartConnectionData> dictionary)
        {
            IEnumerable<CAMShapeTool> enumerable = from cAMShapeTool in camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                   where cAMShapeTool.CommoncutGroupId == camShape.CommoncutGroupId
                                                   select cAMShapeTool;
            foreach (CAMShapeTool item in enumerable)
            {
                if (!dictionary.ContainsKey(item.UniqueID))
                {
                    dictionary[item.UniqueID] = new UndoRedoPartConnectionData
                    {
                        Camshape = item,
                        CommonCutGroupId = item.CommoncutGroupId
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
            Method15(obstacles, firstShape);
            Method15(obstacles, secondShape);
            group.ForEach(part => Method15(obstacles, part));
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

        private static void Method15(List<CAMShapeTool> camShapes, CAMShapeTool camShape)
        {
            if (camShapes.Contains(camShape))
            {
                _ = camShapes.Remove(camShape);
            }
            else if (!camShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camShape.CAMShapeParam.ConnectionDataContainer.RequireParticipantCamShapes().ForEach(item =>
                {
                    _ = camShapes.Remove(item);
                });
            }
        }

        private static void RegisterConnection(CamCanvas canvas, CAMShapeTool shape, List<CAMShapeTool> camShapes, List<LineTool> guides, Dictionary<string, UndoRedoPartConnectionData>? commonCutSnapshot)
        {
            string fileName = (string)(shape.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
            _ = new CCAImportExport().Save([shape], fileName);
            List<LineTool> collection = [];
            List<CAMShapeTool> list = [];
            foreach (CAMShapeTool item in camShapes)
            {
                list.AddRange(ConnectPartCommandHelper.GetRealParts(canvas, item, ref collection));
            }
            List<LineTool> lines = [.. collection, .. guides];
            canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnectionAutomatically(camShapes, shape, commonCutSnapshot));
            shape.IsSelected = false;
            CAMShapeTool camShape = (CAMShapeTool)shape.Clone();
            ConnectedPartInfo connectedPart = PartPanelHelper.CreateConnectedPart(camShape, list, lines, canvas);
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
            if (Method18(first, second, out UnitPoint firstContact, out UnitPoint secondContact))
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

        private static bool Method18(LineTool firstLine, LineTool secondLine, out UnitPoint firstUnitPoint, out UnitPoint secondUnitPoint)
        {
            UnitPoint unitPoint = Method20(firstLine, secondLine, bool_3: true);
            if (!unitPoint.IsNullOrEmpty())
            {
                firstUnitPoint = firstLine.LineParam.StartPoint;
                secondUnitPoint = unitPoint;
                return true;
            }
            unitPoint = Method20(firstLine, secondLine, bool_3: false);
            if (!unitPoint.IsNullOrEmpty())
            {
                firstUnitPoint = firstLine.LineParam.EndPoint;
                secondUnitPoint = unitPoint;
                return true;
            }
            unitPoint = Method20(secondLine, firstLine, bool_3: true);
            if (!unitPoint.IsNullOrEmpty())
            {
                firstUnitPoint = unitPoint;
                secondUnitPoint = secondLine.LineParam.StartPoint;
                return true;
            }
            unitPoint = Method20(secondLine, firstLine, bool_3: false);
            if (!unitPoint.IsNullOrEmpty())
            {
                firstUnitPoint = unitPoint;
                secondUnitPoint = secondLine.LineParam.EndPoint;
                return true;
            }
            double double_ = LineHelper.LineAngle(firstLine.LineParam.StartPoint, secondLine.LineParam.StartPoint);
            if (Method19(firstLine.LineParam.Angle, secondLine.LineParam.Angle) && Method19(firstLine.LineParam.Angle, double_))
            {
                firstUnitPoint = firstLine.LineParam.StartPoint;
                secondUnitPoint = secondLine.LineParam.StartPoint;
                double num = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
                double distance = PointHelper.Distance(firstLine.LineParam.StartPoint, secondLine.LineParam.EndPoint);
                if (distance < num)
                {
                    firstUnitPoint = firstLine.LineParam.StartPoint;
                    secondUnitPoint = secondLine.LineParam.EndPoint;
                    num = distance;
                }
                distance = PointHelper.Distance(firstLine.LineParam.EndPoint, secondLine.LineParam.StartPoint);
                if (distance < num)
                {
                    firstUnitPoint = firstLine.LineParam.EndPoint;
                    secondUnitPoint = secondLine.LineParam.StartPoint;
                    num = distance;
                }
                distance = PointHelper.Distance(firstLine.LineParam.EndPoint, secondLine.LineParam.EndPoint);
                if (distance < num)
                {
                    firstUnitPoint = firstLine.LineParam.EndPoint;
                    secondUnitPoint = secondLine.LineParam.EndPoint;
                }
                return true;
            }
            firstUnitPoint = UnitPoint.Empty;
            secondUnitPoint = UnitPoint.Empty;
            return false;
        }

        private static bool Method19(double angle, double double_2)
        {
            return (angle % 180.0).EqualsInPrecision(double_2 % 180.0, 0.1);
        }

        private static UnitPoint Method20(LineTool firstLine, LineTool secondLine, bool bool_3)
        {
            double num = ConversionHelper.DegressToRadians(firstLine.LineParam.Angle + 90.0);
            double double_ = 1.0;
            UnitPoint p = bool_3 ? firstLine.LineParam.StartPoint : firstLine.LineParam.EndPoint;
            UnitPoint p2 = HitUtil.LineEndpointFloating(p, num, double_, roundToWhole: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, p2));
            return LineHelper.FindApparentIntersectPoint(line, secondLine, bool0: true, bool1: false);
        }

        private static UnitPoint GetLineMidpoint(LineParameter line)
        {
            return new UnitPoint(LineHelper.LineMidpointWhole(line.StartPoint, line.EndPoint));
        }

        private static UnitPoint GetCirclePointToConnect(CircleParameter circleParam, UnitPoint referancePoint)
        {
            double double_ = LineHelper.LineAngleR(circleParam.CenterPoint, referancePoint, 0.0);
            return CircleHelper.PointOnCircle(circleParam.CenterPoint, circleParam.Radius, double_);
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
                double double_ = ConversionHelper.DegressToRadians(angle);
                return CircleHelper.PointOnCircle(arcParam.CenterPoint, arcParam.Radius, double_);
            }
            return arcParam.ArcCenter;
        }

        private static UnitPoint GetCurvePointToConnect(CurveParameter curveParam, UnitPoint referancePoint)
        {
            double angle = LineHelper.LineAngle(curveParam.CenterPoint, referancePoint);
            if (curveParam.IsAngleOnCurve(angle, 0.1))
            {
                double double_ = ConversionHelper.DegressToRadians(angle);
                return CircleHelper.PointOnCircle(curveParam.CenterPoint, curveParam.Radius, double_);
            }
            return curveParam.ArcCenter;
        }

        private static UnitPoint GetLinePointToConnect(LineParameter lineParam, UnitPoint referancePoint, double lineAngleR, double projectionLength)
        {
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(referancePoint, lineAngleR, projectionLength, roundToWhole: false);
            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(referancePoint, lineAngleR, -projectionLength, roundToWhole: false);
            UnitPoint result = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, lineParam.StartPoint, lineParam.EndPoint);
            return result.IsEmpty ? LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint) : result;
        }

        private static UnitPoint GetPolyLinePointToConnect(PolyLineParameter polylinePram, UnitPoint referancePoint)
        {
            List<UnitPoint> points = polylinePram.PolylinePoints;
            return points.Count == 0
                ? UnitPoint.Null
                : points.MinBy(point => PointHelper.Distance(point, referancePoint));
        }

        private static UnitPoint GetPolyLinePointToConnect(PolyLineParameter polylinePram, IDrawObject object2)
        {
            UnitPoint[] samples = object2.GetPolylinePoints(isAllPoints: false);
            List<UnitPoint> polylinePoints = polylinePram.PolylinePoints;
            if (polylinePoints.Count == 0 || samples.Length == 0)
            {
                return UnitPoint.Null;
            }
            UnitPoint result = polylinePoints[0];
            double num = PointHelper.Distance(result, samples[0]);
            for (int i = 0; i < polylinePoints.Count; i++)
            {
                UnitPoint unitPoint = polylinePoints[i];
                foreach (UnitPoint sample in samples)
                {
                    double distance = PointHelper.Distance(unitPoint, sample);
                    if (distance < num)
                    {
                        num = distance;
                        result = unitPoint;
                    }
                }
            }
            return result;
        }
    }
}
