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
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("INPUT_THE_CONNECTION_WIDTH");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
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

        private static List<List<CAMShapeTool>> GroupNestedParts(List<CAMShapeTool> list_2)
        {
            List<List<CAMShapeTool>> groups = [];
            for (int i = 0; i < list_2.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_2[i];
                for (int j = 0; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
                {
                    CloseShapeTool closeShapeTool_ = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
                    List<CAMShapeTool> list = Method3(closeShapeTool_, list_2);
                    if (list.Count > 0)
                    {
                        groups.Add(list);
                        list.ForEach(camshapeTool_0 =>
                        {
                            _ = list_2.Remove(camshapeTool_0);
                        });
                    }
                }
            }
            if (list_2.Count > 0)
            {
                groups.Add(list_2);
            }
            return groups;
        }

        private static List<CAMShapeTool> Method3(CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_2)
        {
            List<CAMShapeTool> list =
            [
                .. list_2.Where(shape => shape.CAMShapeParam.RequireClosedShapeOuterLayer().PolylinePoints is [var point, ..] &&
                    closeShapeTool_0.IsPointInside(point)),
            ];
            for (int num = 0; num < list.Count; num++)
            {
                UnitPoint unitPoint_0 = list[num].CAMShapeParam.RequireClosedShapeOuterLayer().PolylinePoints.First();
                if (list.Skip(num + 1).Any(camshapeTool_0 => camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(unitPoint_0)))
                {
                    list.RemoveAt(num);
                    num--;
                }
            }
            return list;
        }

        private static void Method4(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<IDrawObject>? list_2, out List<IDrawObject> list_3, out List<IDrawObject> list_4)
        {
            if (list_2 != null && list_2.Count != 0)
            {
                RectangleF rectangleF = RectangleF.Union(RectangleHelper.GetBoundingRectangle(list_2), closeShapeTool_1.GetBoundingRect());
                foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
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
                    if ((rectangleF.IntersectsWith(boundingRect) || rectangleF.Contains(boundingRect)) && !list_2.Contains(drawingObject))
                    {
                        list_2.Add(drawingObject);
                    }
                }
            }
            else
            {
                list_2 = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects];
            }
            list_3 = [.. list_2];
            list_4 = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects];
        }

        private List<CAMShapeTool> Method5(List<CAMShapeTool> list_2)
        {
            List<CAMShapeTool> list = [list_2[0]];
            list_2.RemoveAt(0);
            double lineOffset = LineOffset;
            while (list_2.Count > 0)
            {
                CAMShapeTool cAMShapeTool = list.Last();
                UnitPoint centerOfGravityPoint = cAMShapeTool.CenterOfGravityPoint;
                CAMShapeTool? cAMShapeTool2 = null;
                for (int i = 0; i < list_2.Count; i++)
                {
                    CAMShapeTool cAMShapeTool3 = list_2[i];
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
                    for (int j = 0; j < list_2.Count; j++)
                    {
                        CAMShapeTool cAMShapeTool4 = list_2[j];
                        if (cAMShapeTool3 == cAMShapeTool4 || cAMShapeTool == cAMShapeTool4)
                        {
                            continue;
                        }
                        List<IDrawObject> drawingObjects = cAMShapeTool4.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
                        for (int k = 0; k < drawingObjects.Count; k++)
                        {
                            IDrawObject drawObject2 = drawingObjects[k];
                            RectangleF boundingRect2 = drawObject2.GetBoundingRect();
                            if (boundingRect2.Width == 0.0)
                            {
                                boundingRect2.Width = 0.1;
                            }
                            if (boundingRect2.Height == 0.0)
                            {
                                boundingRect2.Height = 0.1;
                            }
                            if (IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints[0]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection }
                                || IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints[1]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection }
                                || IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints2[0]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection }
                                || IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints2[1]) is null or { Intersection: CollisionStatus.IntersectionStatus.Intersection })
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
                    list.Add(list_2[0]);
                    list_2.RemoveAt(0);
                }
                else
                {
                    list.Add(cAMShapeTool2);
                    _ = list_2.Remove(cAMShapeTool2);
                }
            }
            return list;
        }

        private static bool Method7(CAMShapeTool camshapeTool_0, List<CloseShapeTool> list_2, List<CloseShapeTool> list_3, List<CloseShapeTool> list_4, List<IDrawObject> list_5, bool bool_3)
        {
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            if (closeShapes != null && closeShapes.Count != 0)
            {
                camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Clear();
                camshapeTool_0.CAMShapeParam.OpenShapes.Clear();
                camshapeTool_0.CAMShapeParam.MarkingShapes.Clear();
                camshapeTool_0.CAMShapeParam.CommonCutObjects.Clear();
                camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer = closeShapes[0];
                camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.AddRange([.. list_2]);
                camshapeTool_0.CAMShapeParam.OpenShapes.AddRange(list_3);
                camshapeTool_0.CAMShapeParam.MarkingShapes.AddRange(list_4);
                camshapeTool_0.CAMShapeParam.CommonCutObjects.AddRange(list_5);
                if (bool_3)
                {
                    list_2.Clear();
                    list_3.Clear();
                    list_4.Clear();
                    list_5.Clear();
                }
                camshapeTool_0.InvalidateOverlayGeometry();
                return true;
            }
            return false;
        }

        private static List<IDrawObject> Method8(CAMShapeTool camshapeTool_0, List<LineTool> list_2, UnitPoint unitPoint_1)
        {
            List<IDrawObject> list_3 = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects;
            List<IDrawObject> list = [.. list_3.Where(idrawObject_0 => list_2.Any(lineTool_0 => lineTool_0.FamilyId == idrawObject_0.FamilyId))];
            List<int> source = [.. from idrawObject_0 in list
                                select list_3.IndexOf(idrawObject_0) into int_0
                                orderby int_0
                                select int_0];
            if (source.Count == 0)
            {
                return [.. list_3];
            }
            List<IDrawObject> collection = [.. list_3.Take(source[0])];
            List<IDrawObject> list2 = [.. list_3.Skip(source[^1] + 1)];
            list2.AddRange(collection);
            List<IDrawObject> list_4 = [.. list_3];
            list2.ForEach(idrawObject_0 =>
            {
                _ = list_4.Remove(idrawObject_0);
            });
            list.ForEach(idrawObject_0 =>
            {
                _ = list_4.Remove(idrawObject_0);
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            return unitPoint.IsConnected(unitPoint_1) ? list2 : list_4;
        }

        private void ConnectGroup(List<CAMShapeTool> list_2, NestingTaskContext taskContext)
        {
            if (list_2.Count < 2 || CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            CAMShapeTool? cAMShapeTool = null;
            List<ConnectedGroup> completed = [];
            List<CAMShapeTool> list3 = [];
            List<LineTool> list4 = [];
            int count = list_2.Count;
            double projectionLength = wPFCamCanvas.ConfigurationSettings.SheetWidth;
            List<IDrawObject>? list_4 = null;
            list_2 = Method5(list_2);
            List<CloseShapeTool> list5 = [];
            List<CloseShapeTool> list6 = [];
            List<CloseShapeTool> list7 = [];
            List<IDrawObject> list8 = [];
            Dictionary<string, UndoRedoPartConnectionData>? dictionary = null;
            HashSet<int> hashSet = [];
            for (int i = 0; i < list_2.Count - 1; i++)
            {
                taskContext.CancellationToken.ThrowIfCancellationRequested();
                CAMShapeTool cAMShapeTool2 = list_2[i];
                CAMShapeTool cAMShapeTool3 = list_2[i + 1];
                if (!hashSet.Contains(cAMShapeTool3.CommoncutGroupId) && !ConnectPartCommandHelper.IsSameCommonCutGroupId(cAMShapeTool2, cAMShapeTool3))
                {
                    if (list3.Count == 0)
                    {
                        list3.Add(list_2[i]);
                        list5.Clear();
                        list6.Clear();
                        list7.Clear();
                        list8.Clear();
                        list_4 = null;
                        list5.AddRange(cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Select(closeShapeTool_0 => (CloseShapeTool)closeShapeTool_0.Clone()));
                        list6.AddRange(cAMShapeTool2.CAMShapeParam.OpenShapes.Select(closeShapeTool_0 => (CloseShapeTool)closeShapeTool_0.Clone()));
                        list7.AddRange(cAMShapeTool2.CAMShapeParam.MarkingShapes.Select(closeShapeTool_0 => (CloseShapeTool)closeShapeTool_0.Clone()));
                        list8.AddRange(cAMShapeTool2.CAMShapeParam.CommonCutObjects.Select(shape => shape.Clone()));
                    }
                    CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer();
                    CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer();
                    Method4(closedShapeOuterLayer, closedShapeOuterLayer2, list_4, out List<IDrawObject> firstEdges, out List<IDrawObject> secondEdges);
                    (CAMShapeTool Shape, LineTool First, LineTool Second)? candidate =
                        FindConnectionCandidate(wPFCamCanvas, cAMShapeTool2, cAMShapeTool3, firstEdges, secondEdges, list3, projectionLength);
                    CAMShapeTool? camshapeTool_2 = candidate is { } attempt
                        ? IConnectionStrategy.CreateValidShape(cAMShapeTool2, cAMShapeTool3, attempt.Shape)
                        : null;
                    if (candidate is { } connection && camshapeTool_2 != null)
                    {
                        list5.AddRange(cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects.Select(shape => (CloseShapeTool)shape.Clone()));
                        list6.AddRange(cAMShapeTool3.CAMShapeParam.OpenShapes.Select(shape => (CloseShapeTool)shape.Clone()));
                        list7.AddRange(cAMShapeTool3.CAMShapeParam.MarkingShapes.Select(shape => (CloseShapeTool)shape.Clone()));
                        list8.AddRange(cAMShapeTool3.CAMShapeParam.CommonCutObjects.Select(shape => shape.Clone()));

                        ConnectPartCommandHelper.SetOuterCloseShapeDirection(ref camshapeTool_2);
                        cAMShapeTool = camshapeTool_2;
                        List<LineTool> list12 = [connection.First, connection.Second];
                        list4.AddRange(list12);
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
                        camshapeTool_2.CommoncutGroupId = (cAMShapeTool2.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId) ? cAMShapeTool2.CommoncutGroupId : cAMShapeTool3.CommoncutGroupId;
                        if (camshapeTool_2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && hashSet.Contains(camshapeTool_2.CommoncutGroupId))
                        {
                            Dictionary<string, UndoRedoPartConnectionData>? dictionary2 = completed.Select(group => group.CommonCutSnapshot)
                                .FirstOrDefault(snapshot => snapshot != null && snapshot.Values.Any(entry => entry.CommonCutGroupId == camshapeTool_2.CommoncutGroupId));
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
                                        camshapeTool_2.CommoncutGroupId = cAMShapeTool5.CommoncutGroupId;
                                    }
                                }
                            }
                        }
                        list_2.RemoveRange(i, 2);
                        if (list_2.Count > i)
                        {
                            list_2.Insert(i, camshapeTool_2);
                        }
                        else
                        {
                            list_2.Add(camshapeTool_2);
                        }
                        i--;
                        list3.Add(cAMShapeTool3);
                        list_4 = Method8(camshapeTool_2, list12, cAMShapeTool3.BoundingBoxCenter);
                    }
                    else
                    {
                        if (cAMShapeTool != null)
                        {
                            _ = Method7(cAMShapeTool2, list5, list6, list7, list8, bool_3: true);
                            completed.Add(new ConnectedGroup(cAMShapeTool, [.. list3], [.. list4], dictionary));
                            dictionary = null;
                        }
                        list3.Clear();
                        list4.Clear();
                        cAMShapeTool = null;
                        list_4 = null;
                    }
                    taskContext.ReportProgress((count - list_2.Count) / (double)count * 100.0, string.Empty, string.Empty);
                }
                else if (cAMShapeTool != null)
                {
                    completed.Add(new ConnectedGroup(cAMShapeTool, [.. list3], [.. list4], dictionary));
                    dictionary = null;
                    list3.Clear();
                    list4.Clear();
                    cAMShapeTool = null;
                }
            }
            if (list3.Count > 0 && cAMShapeTool != null)
            {
                completed.Add(new ConnectedGroup(cAMShapeTool, list3, list4, dictionary));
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

        private static void CaptureCommonCutGroup(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
        {
            IEnumerable<CAMShapeTool> enumerable = from cAMShapeTool in wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                   where cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId
                                                   select cAMShapeTool;
            foreach (CAMShapeTool item in enumerable)
            {
                if (!dictionary_0.ContainsKey(item.UniqueID))
                {
                    dictionary_0[item.UniqueID] = new UndoRedoPartConnectionData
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
                IDrawObject? previous = ShapeHelper.Smethod64(contact, edges);
                IDrawObject? next = ShapeHelper.Smethod65(contact, edges);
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

        private static void Method15(List<CAMShapeTool> list_2, CAMShapeTool camshapeTool_0)
        {
            if (list_2.Contains(camshapeTool_0))
            {
                _ = list_2.Remove(camshapeTool_0);
            }
            else if (!camshapeTool_0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camshapeTool_0.CAMShapeParam.ConnectionDataContainer.RequireParticipantCamShapes().ForEach(item =>
                {
                    _ = list_2.Remove(item);
                });
            }
        }

        private static void RegisterConnection(CamCanvas canvas, CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_2, List<LineTool> list_3, Dictionary<string, UndoRedoPartConnectionData>? dictionary_0)
        {
            string fileName = (string)(camshapeTool_0.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
            _ = new CCAImportExport().Save([camshapeTool_0], fileName);
            List<LineTool> collection = [];
            List<CAMShapeTool> list = [];
            foreach (CAMShapeTool item in list_2)
            {
                list.AddRange(ConnectPartCommandHelper.GetRealParts(canvas, item, ref collection));
            }
            List<LineTool> list2 = [.. collection, .. list_3];
            canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnectionAutomatically(list_2, camshapeTool_0, dictionary_0));
            camshapeTool_0.IsSelected = false;
            CAMShapeTool camshapeTool_1 = (CAMShapeTool)camshapeTool_0.Clone();
            ConnectedPartInfo connectedPartInfo_0 = PartPanelHelper.CreateConnectedPart(camshapeTool_1, list, list2, canvas);
            connectedPartInfo_0.NestedParts = 1;
            CommonCanvas.Dispatcher.EnsureUIThread(() =>
            {
                canvas.PartsCollection.Add(connectedPartInfo_0);
            });
        }

        private static bool IsLineSelfIntersecting(IEnumerable<IDrawObject> drawingObjects, LineParameter line)
        {
            foreach (IDrawObject edge in drawingObjects)
            {
                CollisionStatus collision = edge switch
                {
                    { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter fixedLine } =>
                        ShapeIntersectionHelperExtended.LineLineIntersection(fixedLine, line, CommonConstants.LineIntersectionTestTolerance),
                    { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve } =>
                        ShapeIntersectionHelperExtended.LineCurveIntersection(line, curve, CommonConstants.IntersectionTestTolerance),
                    { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circle } =>
                        ShapeIntersectionHelperExtended.LineCircleIntersection(line, circle, CommonConstants.IntersectionTestTolerance),
                    { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc } =>
                        ShapeIntersectionHelperExtended.LineCurveIntersection(line, arc.GetCurveParameter(), CommonConstants.IntersectionTestTolerance),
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
                CollisionStatus collision = ShapeIntersectionHelperExtended.LineLineIntersection(segment, line, CommonConstants.LineIntersectionTestTolerance);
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

        private static bool Method18(LineTool lineTool_1, LineTool lineTool_2, out UnitPoint unitPoint_1, out UnitPoint unitPoint_2)
        {
            UnitPoint unitPoint = Method20(lineTool_1, lineTool_2, bool_3: true);
            if (!unitPoint.IsNullOrEmpty())
            {
                unitPoint_1 = lineTool_1.LineParam.StartPoint;
                unitPoint_2 = unitPoint;
                return true;
            }
            unitPoint = Method20(lineTool_1, lineTool_2, bool_3: false);
            if (!unitPoint.IsNullOrEmpty())
            {
                unitPoint_1 = lineTool_1.LineParam.EndPoint;
                unitPoint_2 = unitPoint;
                return true;
            }
            unitPoint = Method20(lineTool_2, lineTool_1, bool_3: true);
            if (!unitPoint.IsNullOrEmpty())
            {
                unitPoint_1 = unitPoint;
                unitPoint_2 = lineTool_2.LineParam.StartPoint;
                return true;
            }
            unitPoint = Method20(lineTool_2, lineTool_1, bool_3: false);
            if (!unitPoint.IsNullOrEmpty())
            {
                unitPoint_1 = unitPoint;
                unitPoint_2 = lineTool_2.LineParam.EndPoint;
                return true;
            }
            double double_ = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_2.LineParam.StartPoint);
            if (Method19(lineTool_1.LineParam.Angle, lineTool_2.LineParam.Angle) && Method19(lineTool_1.LineParam.Angle, double_))
            {
                unitPoint_1 = lineTool_1.LineParam.StartPoint;
                unitPoint_2 = lineTool_2.LineParam.StartPoint;
                double num = PointHelper.Distance(unitPoint_1, unitPoint_2);
                double num2 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, lineTool_2.LineParam.EndPoint);
                if (num2 < num)
                {
                    unitPoint_1 = lineTool_1.LineParam.StartPoint;
                    unitPoint_2 = lineTool_2.LineParam.EndPoint;
                    num = num2;
                }
                num2 = PointHelper.Distance(lineTool_1.LineParam.EndPoint, lineTool_2.LineParam.StartPoint);
                if (num2 < num)
                {
                    unitPoint_1 = lineTool_1.LineParam.EndPoint;
                    unitPoint_2 = lineTool_2.LineParam.StartPoint;
                    num = num2;
                }
                num2 = PointHelper.Distance(lineTool_1.LineParam.EndPoint, lineTool_2.LineParam.EndPoint);
                if (num2 < num)
                {
                    unitPoint_1 = lineTool_1.LineParam.EndPoint;
                    unitPoint_2 = lineTool_2.LineParam.EndPoint;
                }
                return true;
            }
            unitPoint_1 = UnitPoint.Empty;
            unitPoint_2 = UnitPoint.Empty;
            return false;
        }

        private static bool Method19(double double_1, double double_2)
        {
            return (double_1 % 180.0).EqualsInPrecision(double_2 % 180.0, 0.1);
        }

        private static UnitPoint Method20(LineTool lineTool_1, LineTool lineTool_2, bool bool_3)
        {
            double num = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle + 90.0);
            double double_ = 1.0;
            UnitPoint p = bool_3 ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint;
            UnitPoint p2 = HitUtil.LineEndpointFloating(p, num, double_, bool0: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, p2));
            return LineHelper.FindApparentIntersectPoint(line, lineTool_2, bool0: true, bool1: false);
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
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(referancePoint, lineAngleR, projectionLength, bool0: false);
            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(referancePoint, lineAngleR, -projectionLength, bool0: false);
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
                    double num2 = PointHelper.Distance(unitPoint, sample);
                    if (num2 < num)
                    {
                        num = num2;
                        result = unitPoint;
                    }
                }
            }
            return result;
        }
    }
}
