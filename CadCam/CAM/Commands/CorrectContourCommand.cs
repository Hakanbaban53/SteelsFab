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
    internal class CorrectContourCommand(IBusyIndicator ibusyIndicator1) : BaseCommand
    {
        public delegate void DelAssignContourNodes(int int0, int int1);

        public DelAssignContourNodes? HandleAssignContourNodes { get; set; }

        private Avalonia.Controls.Window? window;

        private readonly IBusyIndicator busyIndicator = ibusyIndicator1;
        private List<List<IDrawObject>> list_0 = [];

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
                        Method_1();
                    });
                }
                else
                {
                    taskContext.StartNestingTask(() =>
                    {
                        Method_1([.. CurrentCanvas.DataModel.SelectedObjects]);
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
                    _ = Method0();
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
                Method_1();
            }
            else
            {
                Method_1([.. CurrentCanvas.DataModel.SelectedObjects]);
            }
        }

        public static List<IDrawObject> CorrectShapesForCam(IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            return Smethod0(drawObjects);
        }

        private static List<IDrawObject> Smethod0(IReadOnlyList<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject otherDrawObject in drawObjects)
            {
                if (otherDrawObject.ObjectType == CommonEnums.EShape.PolyLine)
                {
                    List<IDrawObject> firstDrawObjects = [otherDrawObject];
                    List<IDrawObject> otherDrawObjects = Smethod2(firstDrawObjects, CommonConstants.CamCorrectCountourTolerance, null, null);
                    if (otherDrawObjects.IsNullOrEmpty())
                    {
                        list.Add(otherDrawObject);
                        continue;
                    }
                    otherDrawObjects.ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = otherDrawObject.OperationMode.Mode;
                        drawObject.IsSelected = false;
                    });
                    list.AddRange(otherDrawObjects);
                }
                else
                {
                    list.Add(otherDrawObject);
                }
            }
            return list;
        }

        private bool Method0()
        {
            int int_0 = NodesCount;
            try
            {
                List<IDrawObject> list = (CurrentCanvas.DataModel.SelectedCount != 0) ? [.. CurrentCanvas.DataModel.SelectedObjects] : CurrentCanvas.DataModel.DrawingObjects;
                if (list.Count == 0)
                {
                    return false;
                }
                List<IDrawObject> drawObjects = [.. list.Where(drawObject => drawObject.ObjectType == CommonEnums.EShape.Text || drawObject.ObjectType == CommonEnums.EShape.Insert || drawObject.ObjectType == CommonEnums.EShape.Dimension || drawObject.ObjectType == CommonEnums.EShape.MText || drawObject.ObjectType == CommonEnums.EShape.ErrorTool || drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Marking || drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)];
                drawObjects.ForEach(CurrentCanvas.DataModel.RemoveFromSelectedObjectList);
                List<IDrawObject> drawobjects = Smethod2(list, Tolerance, list_0, CorrectContourTaskContext);
                Method_1(drawobjects);
                CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                list.ForEach(CurrentCanvas.DataModel.DeleteObject);
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, drawobjects);
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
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
                _ = DialogHelper.ShowMessage(ParentWindow, string.Format(System.Globalization.CultureInfo.CurrentCulture, System.Text.CompositeFormat.Parse(CommonFunction.GetUIMessage("NODES_REDUCED_FROM_TO")), int_0, NodesCount), CommonFunction.GetUIMessage("REDUCE_NODES"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            });
            return true;
        }

        private static void Smethod1(NestingTaskContext? nestingTaskContext, ProgressReport? class2047_0)
        {
            if (nestingTaskContext != null && nestingTaskContext.CancellationToken.IsCancellationRequested)
            {
                nestingTaskContext.CancellationToken.ThrowIfCancellationRequested();
                if (class2047_0 != null)
                {
                    nestingTaskContext.ReportProgress(class2047_0.Percent, class2047_0.Detail, class2047_0.Message);
                }
            }
        }

        private static List<IDrawObject> Smethod2(List<IDrawObject> firstDrawObjects, double double_1, List<List<IDrawObject>>? secondDrawObjects, NestingTaskContext? nestingTaskContext)
        {
            return Smethod3(firstDrawObjects, double_1, secondDrawObjects, nestingTaskContext);
        }

        private static List<IDrawObject> Smethod3(List<IDrawObject> firstDrawObjects, double double_1, List<List<IDrawObject>>? secondDrawObjects, NestingTaskContext? nestingTaskContext)
        {
            firstDrawObjects = firstDrawObjects.ExcludeDrawingObjects(CommonEnums.EShape.Text, CommonEnums.EShape.Insert, CommonEnums.EShape.Dimension, CommonEnums.EShape.MText, CommonEnums.EShape.ErrorTool);
            List<IDrawObject> drawObjects = [];
            float float_0 = (float)double_1;
            double double_2 = 0.1 * CommonConstants.MMScan;
            float float_1 = Convert.ToSingle(0.1 * CommonConstants.MMScan);
            if (double_1 < (double)float_1)
            {
                float_1 = float_0;
            }
            if (secondDrawObjects.IsNullOrEmpty())
            {
                secondDrawObjects = Smethod11(firstDrawObjects, nestingTaskContext);
            }
            secondDrawObjects.ForEach(list =>
            {
                drawObjects.AddRange(DouglasPeucker.DouglasPeuckerSimplify(list, float_1));
            });
            drawObjects = Smethod6(drawObjects, nestingTaskContext);
            secondDrawObjects = Smethod4(drawObjects, double_2, nestingTaskContext);
            drawObjects.Clear();
            drawObjects = [];
            secondDrawObjects.ForEach(list =>
            {
                drawObjects.AddRange(DouglasPeucker.DouglasPeuckerSimplify(list, float_0));
            });
            return drawObjects;
        }

        private static List<List<IDrawObject>> Smethod4(List<IDrawObject> drawObjects, double double_1, NestingTaskContext? nestingTaskContext)
        {
            return Smethod5(drawObjects, double_1, nestingTaskContext);
        }

        private static List<List<IDrawObject>> Smethod5(List<IDrawObject> drawObjects, double double_1, NestingTaskContext? nestingTaskContext)
        {
            string uIMessage = CommonFunction.GetUIMessage("ContourAndNodeCount");
            string uIMessage2 = CommonFunction.GetUIMessage("PLEASE_WAIT");
            List<List<IDrawObject>> list = [];
            int count = drawObjects.Count;
            while (drawObjects.Count > 0)
            {
                Smethod1(nestingTaskContext, new ProgressReport((count - drawObjects.Count) * 100 / count, uIMessage2, uIMessage));
                List<IDrawObject> otherDrawObjects = [];
                IDrawObject drawObject = drawObjects[0];
                UnitPoint unitPoint = drawObject.ShapeParam.Points.First();
                UnitPoint otherUnitPoint = drawObject.ShapeParam.Points.Last();
                drawObjects.RemoveAt(0);
                otherDrawObjects.Add(drawObject);
                if (otherUnitPoint.IsConnected(unitPoint))
                {
                    list.Add(otherDrawObjects);
                    continue;
                }
                for (int i = 0; i < drawObjects.Count; i++)
                {
                    Smethod1(nestingTaskContext, null);
                    IDrawObject otherDrawObject = drawObjects[i];
                    UnitPoint thirdUnitPoint = otherDrawObject.ShapeParam.Points.First();
                    UnitPoint fourthUnitPoint = otherDrawObject.ShapeParam.Points.Last();
                    if (otherUnitPoint.IsConnected(thirdUnitPoint, double_1))
                    {
                        otherUnitPoint = fourthUnitPoint;
                        otherDrawObjects.Add(otherDrawObject);
                        drawObjects.RemoveAt(i);
                        i = -1;
                    }
                    else if (otherUnitPoint.IsConnected(fourthUnitPoint, double_1))
                    {
                        otherUnitPoint = thirdUnitPoint;
                        otherDrawObject.ShapeParam.ChangeParameterOrder();
                        otherDrawObjects.Add(otherDrawObject);
                        drawObjects.RemoveAt(i);
                        i = -1;
                    }
                    else if (unitPoint.IsConnected(thirdUnitPoint, double_1))
                    {
                        unitPoint = fourthUnitPoint;
                        otherDrawObject.ShapeParam.ChangeParameterOrder();
                        otherDrawObjects.Insert(0, otherDrawObject);
                        drawObjects.RemoveAt(i);
                        i = -1;
                    }
                    else if (unitPoint.IsConnected(fourthUnitPoint, double_1))
                    {
                        unitPoint = thirdUnitPoint;
                        otherDrawObjects.Insert(0, otherDrawObject);
                        drawObjects.RemoveAt(i);
                        i = -1;
                    }
                }
                if (otherDrawObjects.Count == 1)
                {
                    IDrawObject thirdDrawObject = otherDrawObjects[0];
                    if (thirdDrawObject is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } && line.Length - double_1 <= 0.0)
                    {
                        continue;
                    }
                }
                list.Add(otherDrawObjects);
            }
            return list;
        }

        private static List<IDrawObject> Smethod6(List<IDrawObject> drawObjects, NestingTaskContext? nestingTaskContext)
        {
            return Smethod7(drawObjects, nestingTaskContext);
        }

        private static List<IDrawObject> Smethod7(List<IDrawObject> drawObjects, NestingTaskContext? nestingTaskContext)
        {
            drawObjects = Smethod9(drawObjects);
            double tolerance = 0.1 * CommonConstants.MMScan;
            int count = drawObjects.Count;
            string uIMessage = CommonFunction.GetUIMessage("RemovingOverlappingObjects");
            string uIMessage2 = CommonFunction.GetUIMessage("PLEASE_WAIT");
            List<List<UnitPoint>> list = [];
            foreach (IDrawObject item in drawObjects)
            {
                list.Add([.. item.GetPolylinePoints(isAllPoints: false)]);
            }
            for (int i = 0; i < drawObjects.Count; i++)
            {
                Smethod1(nestingTaskContext, new ProgressReport((count - drawObjects.Count) * 100 / count, uIMessage2, uIMessage));
                IDrawObject drawObject = drawObjects[i];
                List<UnitPoint> unitPoints = list[i];
                for (int j = 0; j < unitPoints.Count; j++)
                {
                    bool flag = true;
                    UnitPoint unitPoint_ = unitPoints[j];
                    for (int k = 0; k < drawObjects.Count; k++)
                    {
                        if (i == k)
                        {
                            continue;
                        }
                        IDrawObject shape = drawObjects[k];
                        if (j == 0 && drawObject.ObjectType == shape.ObjectType && unitPoints.All(point => IsPointOnContourSegment(shape, point, tolerance)))
                        {
                            UnitPoint unitPoint = LineHelper.LineMidpointWhole(unitPoints[0], unitPoints[1]);
                            if (IsPointOnContourSegment(shape, unitPoint, tolerance))
                            {
                                drawObjects.RemoveAt(i);
                                list.RemoveAt(i);
                                flag = false;
                                i--;
                                break;
                            }
                        }
                        if (IsPointOnContourSegment(shape, unitPoint_, tolerance))
                        {
                            UnitPoint[] polylinePoints = shape.GetPolylinePoints(isAllPoints: false);
                            if (!polylinePoints.First().EqualsInPrecision(unitPoint_, 1.0) && !polylinePoints.Last().EqualsInPrecision(unitPoint_, 1.0))
                            {
                                drawObjects.RemoveAt(i);
                                list.RemoveAt(i);
                                flag = false;
                                i--;
                                break;
                            }
                        }
                    }
                    if (!flag)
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

        private static List<IDrawObject> Smethod9(IEnumerable<IDrawObject> drawObjects)
        {
            Dictionary<IDrawObject, double> source = drawObjects.ToDictionary(drawObject => drawObject, Smethod10);
            return [.. from keyValuePair_0 in source
                    orderby keyValuePair_0.Value
                    select keyValuePair_0.Key];
        }

        private static double Smethod10(IDrawObject drawObject)
        {
            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: false);
            double num = 0.0;
            for (int i = 0; i < polylinePoints.Length - 1; i++)
            {
                num += PointHelper.Distance(polylinePoints[i], polylinePoints[i + 1]);
            }
            return num;
        }

        private void Method_1(List<IDrawObject>? drawobjects = null)
        {
            List<IDrawObject> list = drawobjects ?? [.. CurrentCanvas.DataModel.DrawingObjects];
            if (list.Count != 0)
            {
                List<IDrawObject> drawObjects = [.. list.Where(idrawObject_0 => idrawObject_0.ObjectType is CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.ErrorTool or CommonEnums.EShape.MText)];
                drawObjects.ForEach(CurrentCanvas.DataModel.RemoveFromSelectedObjectList);
                _ = list.RemoveAll(idrawObject_0 => idrawObject_0.ObjectType is CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.MText or CommonEnums.EShape.ErrorTool);
                List<List<IDrawObject>> otherDrawObjects = Smethod11([.. list], CorrectContourTaskContext);
                ContourCount = otherDrawObjects.Count;
                NodesCount = Smethod12(list);
                _ = $"Contour = {ContourCount},  Nodes = {NodesCount}";
                list_0 = otherDrawObjects;
                HandleAssignContourNodes?.Invoke(ContourCount, NodesCount);
            }
        }

        private static List<List<IDrawObject>> Smethod11(List<IDrawObject> drawObjects, NestingTaskContext? nestingTaskContext)
        {
            double double_ = 0.1 * CommonConstants.MMScan;
            return Smethod4(drawObjects, double_, nestingTaskContext);
        }

        private static int Smethod12(List<IDrawObject> drawObjects)
        {
            int num = 0;
            foreach (IDrawObject item in drawObjects)
            {
                switch (item)
                {
                    case SplineTool spline when spline.ObjectType == CommonEnums.EShape.Spline:
                        num += spline.SplineParam.ControlPoints.Count;
                        break;
                    case { ObjectType: CommonEnums.EShape.Line }:
                    case { ObjectType: CommonEnums.EShape.Arc }:
                    case { ObjectType: CommonEnums.EShape.Curve }:
                        num++;
                        break;
                    case { ObjectType: CommonEnums.EShape.Rectangle }:
                        num += 4;
                        break;
                    default:
                        num += item.ShapeParam.Points.Length - 1;
                        break;
                    case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.EShape.PolyLine:
                        num += polyLine.PolyLineParam.PolylinePoints.Count - 1;
                        break;
                    case PolygonTool polygon when polygon.ObjectType == CommonEnums.EShape.Polygon:
                        num += polygon.PolygonParam.Sides;
                        break;
                    case { ObjectType: CommonEnums.EShape.Circle }:
                        break;
                }
            }
            return num;
        }
    }
}
