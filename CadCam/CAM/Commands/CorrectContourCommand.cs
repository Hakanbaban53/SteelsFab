using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Nesting;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CorrectContourCommand(IBusyIndicator busyIndicatorService) : BaseCommand
    {
        public delegate void DelAssignContourNodes(int contourCount, int nodesCount);

        public DelAssignContourNodes? HandleAssignContourNodes { get; set; }

        private Avalonia.Controls.Window? window;

        private readonly IBusyIndicator busyIndicator = busyIndicatorService;
        private List<List<IDrawObject>> foundContours = [];

        public NestingTaskContext? CorrectContourTaskContext { get; set; }

        public double Tolerance { get; set; } = 1.0;

        private Avalonia.Controls.Window? ParentWindow
        {
            get
            {
                if (window != null)
                {
                    return window;
                }
                if (CurrentCanvas == null)
                {
                    return null;
                }
                window = CurrentCanvas.GetOwnerWindow();
                return window;
            }
        }

        public int ContourCount { get; private set; }

        public int NodesCount { get; private set; }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                busyIndicator.IsBusy = true;
                NestingTaskContext taskContext = CorrectContourTaskContext ?? throw new UnreachableException("CorrectContourTaskContext has no value.");
                taskContext.ReportProgress(0.0, null, null);
                if (CurrentCanvas.DataModel.SelectedCount == 0)
                {
                    taskContext.StartNestingTask(() =>
                    {
                        AnalyzeContours();
                    });
                }
                else
                {
                    taskContext.StartNestingTask(() =>
                    {
                        AnalyzeContours([.. CurrentCanvas.DataModel.SelectedObjects]);
                    });
                }
            }
            else
            {
                busyIndicator.IsBusy = true;
                NestingTaskContext taskContext = CorrectContourTaskContext ?? throw new UnreachableException("CorrectContourTaskContext has no value.");
                taskContext.ReportProgress(0.0, null, null);
                taskContext.StartNestingTask(() =>
                {
                    _ = ReduceNodes();
                });
                CurrentCanvas.SetCommand(new NoneCommand());
                ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("REDUCENODE",
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "INPUT_TOLERANCE_VALUE"),
                (CommandEnums.CommandStatusExtended.Step2, "INPUT_TOLERANCE_VALUE"));
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.DrawingObjects.Count == 0)
            {
                _ = DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
                return false;
            }
            return true;
        }

        public void CalculateContoursAndNodes()
        {
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                AnalyzeContours();
            }
            else
            {
                AnalyzeContours([.. CurrentCanvas.DataModel.SelectedObjects]);
            }
        }

        public static List<IDrawObject> CorrectShapesForCam(IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return CorrectPolyLines(drawObjects);
        }

        private static List<IDrawObject> CorrectPolyLines(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> result = [];
            foreach (IDrawObject source in drawObjects)
            {
                if (source.ObjectType == CommonEnums.EShape.PolyLine)
                {
                    List<IDrawObject> single = [source];
                    List<IDrawObject> simplified = SimplifyContours(single, CommonConstants.CamCorrectCountourTolerance, null, null);
                    if (simplified.IsNullOrEmpty())
                    {
                        result.Add(source);
                        continue;
                    }
                    simplified.ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = source.OperationMode.Mode;
                        drawObject.IsSelected = false;
                    });
                    result.AddRange(simplified);
                }
                else
                {
                    result.Add(source);
                }
            }
            return result;
        }

        private bool ReduceNodes()
        {
            int oldNodesCount = NodesCount;
            try
            {
                List<IDrawObject> targets = (CurrentCanvas.DataModel.SelectedCount != 0) ? [.. CurrentCanvas.DataModel.SelectedObjects] : CurrentCanvas.DataModel.DrawingObjects;
                if (targets.Count == 0)
                {
                    return false;
                }
                List<IDrawObject> excluded = [.. targets.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Text || drawObject.ObjectType == CommonEnums.EShape.Insert || drawObject.ObjectType == CommonEnums.EShape.Dimension || drawObject.ObjectType == CommonEnums.EShape.MText || drawObject.ObjectType == CommonEnums.EShape.ErrorTool || drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Marking || drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)];
                excluded.ForEach(CurrentCanvas.DataModel.RemoveFromSelectedObjectList);
                List<IDrawObject> simplified = SimplifyContours(targets, Tolerance, foundContours, CorrectContourTaskContext);
                AnalyzeContours(simplified);
                CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                targets.ForEach(CurrentCanvas.DataModel.DeleteObject);
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, simplified);
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                Shared.Canvases.CommonCanvas.Dispatcher.EnsureUIThread(() =>
                {
                    _ = DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("CORRECT_CONTOUR_FAIL"), CommonFunction.GetUIMessage("REDUCE_NODES"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                });
                return false;
            }
            CurrentCanvas.DataModel.DeselectedAllShapes();
            CurrentCanvas.DoInvalidate();
            Shared.Canvases.CommonCanvas.Dispatcher.EnsureUIThread(() =>
            {
                _ = DialogHelper.ShowMessage(ParentWindow, string.Format(System.Globalization.CultureInfo.CurrentCulture, System.Text.CompositeFormat.Parse(CommonFunction.GetUIMessage("NODES_REDUCED_FROM_TO")), oldNodesCount, NodesCount), CommonFunction.GetUIMessage("REDUCE_NODES"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            });
            return true;
        }

        private static void ThrowIfCancelled(NestingTaskContext? nestingTaskContext, ProgressReport? progress)
        {
            if (nestingTaskContext != null && nestingTaskContext.CancellationToken.IsCancellationRequested)
            {
                nestingTaskContext.CancellationToken.ThrowIfCancellationRequested();
                if (progress != null)
                {
                    nestingTaskContext.ReportProgress(progress.Percent, progress.Detail, progress.Message);
                }
            }
        }

        private static List<IDrawObject> SimplifyContours(List<IDrawObject> drawObjects, double tolerance, List<List<IDrawObject>>? contours, NestingTaskContext? nestingTaskContext)
        {
            return SimplifyContoursCore(drawObjects, tolerance, contours, nestingTaskContext);
        }

        private static List<IDrawObject> SimplifyContoursCore(List<IDrawObject> drawObjects, double tolerance, List<List<IDrawObject>>? contours, NestingTaskContext? nestingTaskContext)
        {
            drawObjects = drawObjects.ExcludeDrawingObjects(CommonEnums.EShape.Text, CommonEnums.EShape.Insert, CommonEnums.EShape.Dimension, CommonEnums.EShape.MText, CommonEnums.EShape.ErrorTool);
            List<IDrawObject> simplified = [];
            float finalTolerance = (float)tolerance;
            double joinTolerance = 0.1 * CommonConstants.MMScan;
            float firstPassTolerance = Convert.ToSingle(0.1 * CommonConstants.MMScan);
            if (tolerance < (double)firstPassTolerance)
            {
                firstPassTolerance = finalTolerance;
            }
            if (contours.IsNullOrEmpty())
            {
                contours = FindContours(drawObjects, nestingTaskContext);
            }
            contours.ForEach(contour =>
            {
                simplified.AddRange(DouglasPeucker.DouglasPeuckerSimplify(contour, firstPassTolerance));
            });
            simplified = RemoveOverlappingObjects(simplified, nestingTaskContext);
            contours = ChainContours(simplified, joinTolerance, nestingTaskContext);
            simplified.Clear();
            simplified = [];
            contours.ForEach(contour =>
            {
                simplified.AddRange(DouglasPeucker.DouglasPeuckerSimplify(contour, finalTolerance));
            });
            return simplified;
        }

        private static List<List<IDrawObject>> ChainContours(List<IDrawObject> drawObjects, double tolerance, NestingTaskContext? nestingTaskContext)
        {
            return ChainContoursCore(drawObjects, tolerance, nestingTaskContext);
        }

        private static List<List<IDrawObject>> ChainContoursCore(List<IDrawObject> drawObjects, double tolerance, NestingTaskContext? nestingTaskContext)
        {
            string detail = CommonFunction.GetUIMessage("ContourAndNodeCount");
            string message = CommonFunction.GetUIMessage("PLEASE_WAIT");
            List<List<IDrawObject>> contours = [];
            int totalCount = drawObjects.Count;
            while (drawObjects.Count > 0)
            {
                ThrowIfCancelled(nestingTaskContext, new ProgressReport((totalCount - drawObjects.Count) * 100 / totalCount, message, detail));
                List<IDrawObject> contour = [];
                IDrawObject first = drawObjects[0];
                UnitPoint start = first.ShapeParam.Points.First();
                UnitPoint end = first.ShapeParam.Points.Last();
                drawObjects.RemoveAt(0);
                contour.Add(first);
                if (end.IsConnected(start))
                {
                    contours.Add(contour);
                    continue;
                }
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    ThrowIfCancelled(nestingTaskContext, null);
                    IDrawObject next = drawObjects[i];
                    UnitPoint nextStart = next.ShapeParam.Points.First();
                    UnitPoint nextEnd = next.ShapeParam.Points.Last();
                    if (end.IsConnected(nextStart, tolerance))
                    {
                        end = nextEnd;
                        contour.Add(next);
                        drawObjects.RemoveAt(i);
                        i = -1;
                    }
                    else if (end.IsConnected(nextEnd, tolerance))
                    {
                        end = nextStart;
                        next.ShapeParam.ChangeParameterOrder();
                        contour.Add(next);
                        drawObjects.RemoveAt(i);
                        i = -1;
                    }
                    else if (start.IsConnected(nextStart, tolerance))
                    {
                        start = nextEnd;
                        next.ShapeParam.ChangeParameterOrder();
                        contour.Insert(0, next);
                        drawObjects.RemoveAt(i);
                        i = -1;
                    }
                    else if (start.IsConnected(nextEnd, tolerance))
                    {
                        start = nextStart;
                        contour.Insert(0, next);
                        drawObjects.RemoveAt(i);
                        i = -1;
                    }
                }
                if (contour.Count == 1)
                {
                    IDrawObject only = contour[0];
                    if (only is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } && line.Length - tolerance <= 0.0)
                    {
                        continue;
                    }
                }
                contours.Add(contour);
            }
            return contours;
        }

        private static List<IDrawObject> RemoveOverlappingObjects(List<IDrawObject> drawObjects, NestingTaskContext? nestingTaskContext)
        {
            return RemoveOverlappingObjectsCore(drawObjects, nestingTaskContext);
        }

        private static List<IDrawObject> RemoveOverlappingObjectsCore(List<IDrawObject> drawObjects, NestingTaskContext? nestingTaskContext)
        {
            drawObjects = SortByLength(drawObjects);
            double tolerance = 0.1 * CommonConstants.MMScan;
            int totalCount = drawObjects.Count;
            string detail = CommonFunction.GetUIMessage("RemovingOverlappingObjects");
            string message = CommonFunction.GetUIMessage("PLEASE_WAIT");
            List<List<UnitPoint>> polylines = [];
            foreach (IDrawObject item in drawObjects)
            {
                polylines.Add([.. item.GetPolylinePoints(isAllPoints: false)]);
            }
            for (int i = 0; i < drawObjects.Count; i++)
            {
                ThrowIfCancelled(nestingTaskContext, new ProgressReport((totalCount - drawObjects.Count) * 100 / totalCount, message, detail));
                IDrawObject drawObject = drawObjects[i];
                List<UnitPoint> points = polylines[i];
                for (int j = 0; j < points.Count; j++)
                {
                    bool keep = true;
                    UnitPoint point = points[j];
                    for (int k = 0; k < drawObjects.Count; k++)
                    {
                        if (i == k)
                        {
                            continue;
                        }
                        IDrawObject other = drawObjects[k];
                        if (j == 0 && drawObject.ObjectType == other.ObjectType && points.All(candidate => IsPointOnContourSegment(other, candidate, tolerance)))
                        {
                            UnitPoint midpoint = LineHelper.LineMidpointWhole(points[0], points[1]);
                            if (IsPointOnContourSegment(other, midpoint, tolerance))
                            {
                                drawObjects.RemoveAt(i);
                                polylines.RemoveAt(i);
                                keep = false;
                                i--;
                                break;
                            }
                        }
                        if (IsPointOnContourSegment(other, point, tolerance))
                        {
                            UnitPoint[] polylinePoints = other.GetPolylinePoints(isAllPoints: false);
                            if (!polylinePoints.First().EqualsInPrecision(point, 1.0) && !polylinePoints.Last().EqualsInPrecision(point, 1.0))
                            {
                                drawObjects.RemoveAt(i);
                                polylines.RemoveAt(i);
                                keep = false;
                                i--;
                                break;
                            }
                        }
                    }
                    if (!keep)
                    {
                        break;
                    }
                }
            }
            return drawObjects;
        }

        private static bool IsPointOnContourSegment(IDrawObject shape, UnitPoint point, double tolerance)
        {
            return (shape.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Curve or CommonEnums.EShape.Arc or CommonEnums.EShape.PolyLine) &&
                ShapeHelper.IsPointOnGeometry(shape, point, tolerance);
        }

        private static List<IDrawObject> SortByLength(IEnumerable<IDrawObject> drawObjects)
        {
            Dictionary<IDrawObject, double> lengths = drawObjects.ToDictionary(drawObject => drawObject, GetPolylineLength);
            return [.. from entry in lengths
                    orderby entry.Value
                    select entry.Key];
        }

        private static double GetPolylineLength(IDrawObject drawObject)
        {
            UnitPoint[] points = drawObject.GetPolylinePoints(isAllPoints: false);
            double length = 0.0;
            for (int i = 0; i < points.Length - 1; i++)
            {
                length += PointHelper.Distance(points[i], points[i + 1]);
            }
            return length;
        }

        private void AnalyzeContours(List<IDrawObject>? selection = null)
        {
            List<IDrawObject> targets = selection ?? [.. CurrentCanvas.DataModel.DrawingObjects];
            if (targets.Count != 0)
            {
                List<IDrawObject> annotations = [.. targets.Where(shape => shape.ObjectType is CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.ErrorTool or CommonEnums.EShape.MText)];
                annotations.ForEach(CurrentCanvas.DataModel.RemoveFromSelectedObjectList);
                _ = targets.RemoveAll(shape => shape.ObjectType is CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.MText or CommonEnums.EShape.ErrorTool);
                List<List<IDrawObject>> contours = FindContours([.. targets], CorrectContourTaskContext);
                ContourCount = contours.Count;
                NodesCount = CountNodes(targets);
                _ = $"Contour = {ContourCount},  Nodes = {NodesCount}";
                foundContours = contours;
                HandleAssignContourNodes?.Invoke(ContourCount, NodesCount);
            }
        }

        private static List<List<IDrawObject>> FindContours(List<IDrawObject> drawObjects, NestingTaskContext? nestingTaskContext)
        {
            double tolerance = 0.1 * CommonConstants.MMScan;
            return ChainContours(drawObjects, tolerance, nestingTaskContext);
        }

        private static int CountNodes(List<IDrawObject> drawObjects)
        {
            int count = 0;
            foreach (IDrawObject item in drawObjects)
            {
                switch (item)
                {
                    case SplineTool spline when spline.ObjectType == CommonEnums.EShape.Spline:
                        count += spline.SplineParam.ControlPoints.Count;
                        break;
                    case { ObjectType: CommonEnums.EShape.Line }:
                    case { ObjectType: CommonEnums.EShape.Arc }:
                    case { ObjectType: CommonEnums.EShape.Curve }:
                        count++;
                        break;
                    case { ObjectType: CommonEnums.EShape.Rectangle }:
                        count += 4;
                        break;
                    default:
                        count += item.ShapeParam.Points.Length - 1;
                        break;
                    case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.EShape.PolyLine:
                        count += polyLine.PolyLineParam.PolylinePoints.Count - 1;
                        break;
                    case PolygonTool polygon when polygon.ObjectType == CommonEnums.EShape.Polygon:
                        count += polygon.PolygonParam.Sides;
                        break;
                    case { ObjectType: CommonEnums.EShape.Circle }:
                        break;
                }
            }
            return count;
        }
    }
}
