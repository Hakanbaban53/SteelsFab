using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Nesting;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CorrectContourCommand(IBusyIndicator ibusyIndicator1) : BaseCommand
    {
        public delegate void DelUpdateCount(string string0);

        public delegate void DelAssignContourNodes(int int0, int int1);

        public DelAssignContourNodes? HandleAssignContourNodes { get; set; }

        private Avalonia.Controls.Window? window_0;

        private readonly IBusyIndicator ibusyIndicator_0 = ibusyIndicator1;
        private List<List<IDrawObject>> list_0 = [];

        [field: CompilerGenerated]
        public NestingTaskContext? CorrectContourTaskContext
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Tolerance
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = 1.0;

        private Avalonia.Controls.Window? ParentWindow
        {
            get
            {
                if (window_0 != null)
                {
                    return window_0;
                }
                if (CurrentCanvas == null)
                {
                    return null;
                }
                window_0 = CurrentCanvas.GetOwnerWindow();
                return window_0;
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
                ibusyIndicator_0.IsBusy = true;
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
                ibusyIndicator_0.IsBusy = true;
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
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("REDUCENODE");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_TOLERANCE_VALUE");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_TOLERANCE_VALUE");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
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

        public static List<IDrawObject> CorrectShapesForCam(IReadOnlyList<IDrawObject> list1)
        {
            ArgumentNullException.ThrowIfNull(list1);
            return Smethod0(list1);
        }

        private static List<IDrawObject> Smethod0(IReadOnlyList<IDrawObject> list_1)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject idrawObject_0 in list_1)
            {
                if (idrawObject_0.ObjectType == CommonEnums.EShape.PolyLine)
                {
                    List<IDrawObject> list2 = [idrawObject_0];
                    List<IDrawObject> list3 = Smethod2(list2, CommonConstants.CamCorrectCountourTolerance, null, null);
                    if (list3.IsNullOrEmpty())
                    {
                        list.Add(idrawObject_0);
                        continue;
                    }
                    list3.ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = idrawObject_0.OperationMode.Mode;
                        drawObject.IsSelected = false;
                    });
                    list.AddRange(list3);
                }
                else
                {
                    list.Add(idrawObject_0);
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
                List<IDrawObject> list2 = [.. list.Where(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.EShape.Text || idrawObject_0.ObjectType == CommonEnums.EShape.Insert || idrawObject_0.ObjectType == CommonEnums.EShape.Dimension || idrawObject_0.ObjectType == CommonEnums.EShape.MText || idrawObject_0.ObjectType == CommonEnums.EShape.ErrorTool || idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Marking || idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)];
                list2.ForEach(CurrentCanvas.DataModel.RemoveFromSelectedObjectList);
                List<IDrawObject> list3 = Smethod2(list, Tolerance, list_0, CorrectContourTaskContext);
                Method_1(list3);
                CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                list.ForEach(CurrentCanvas.DataModel.DeleteObject);
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list3);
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

        private static void Smethod1(NestingTaskContext? nestingTaskContext_1, ProgressReport? class2047_0)
        {
            if (nestingTaskContext_1 != null && nestingTaskContext_1.CancellationToken.IsCancellationRequested)
            {
                nestingTaskContext_1.CancellationToken.ThrowIfCancellationRequested();
                if (class2047_0 != null)
                {
                    nestingTaskContext_1.ReportProgress(class2047_0.Double_0, class2047_0.String_1, class2047_0.String_0);
                }
            }
        }

        private static List<IDrawObject> Smethod2(List<IDrawObject> list_1, double double_1, List<List<IDrawObject>>? list_2, NestingTaskContext? nestingTaskContext_1)
        {
            return Smethod3(list_1, double_1, list_2, nestingTaskContext_1);
        }

        private static List<IDrawObject> Smethod3(List<IDrawObject> list_1, double double_1, List<List<IDrawObject>>? list_2, NestingTaskContext? nestingTaskContext_1)
        {
            list_1 = list_1.ExcludeDrawingObjects(CommonEnums.EShape.Text, CommonEnums.EShape.Insert, CommonEnums.EShape.Dimension, CommonEnums.EShape.MText, CommonEnums.EShape.ErrorTool);
            List<IDrawObject> list_3 = [];
            float float_0 = (float)double_1;
            double double_2 = 0.1 * CommonConstants.MMScan;
            float float_1 = Convert.ToSingle(0.1 * CommonConstants.MMScan);
            if (double_1 < (double)float_1)
            {
                float_1 = float_0;
            }
            if (list_2.IsNullOrEmpty())
            {
                list_2 = Smethod11(list_1, nestingTaskContext_1);
            }
            list_2.ForEach(list =>
            {
                list_3.AddRange(DouglasPeucker.DouglasPeuckerSimplify(list, float_1));
            });
            list_3 = Smethod6(list_3, nestingTaskContext_1);
            list_2 = Smethod4(list_3, double_2, nestingTaskContext_1);
            list_3.Clear();
            list_3 = [];
            list_2.ForEach(list =>
            {
                list_3.AddRange(DouglasPeucker.DouglasPeuckerSimplify(list, float_0));
            });
            return list_3;
        }

        private static List<List<IDrawObject>> Smethod4(List<IDrawObject> list_1, double double_1, NestingTaskContext? nestingTaskContext_1)
        {
            return Smethod5(list_1, double_1, nestingTaskContext_1);
        }

        private static List<List<IDrawObject>> Smethod5(List<IDrawObject> list_1, double double_1, NestingTaskContext? nestingTaskContext_1)
        {
            string uIMessage = CommonFunction.GetUIMessage("ContourAndNodeCount");
            string uIMessage2 = CommonFunction.GetUIMessage("PLEASE_WAIT");
            List<List<IDrawObject>> list = [];
            int count = list_1.Count;
            while (list_1.Count > 0)
            {
                Smethod1(nestingTaskContext_1, new ProgressReport((count - list_1.Count) * 100 / count, uIMessage2, uIMessage));
                List<IDrawObject> list2 = [];
                IDrawObject drawObject = list_1[0];
                UnitPoint unitPoint = drawObject.ShapeParam.Points.First();
                UnitPoint unitPoint2 = drawObject.ShapeParam.Points.Last();
                list_1.RemoveAt(0);
                list2.Add(drawObject);
                if (unitPoint2.IsConnected(unitPoint))
                {
                    list.Add(list2);
                    continue;
                }
                for (int i = 0; i < list_1.Count; i++)
                {
                    Smethod1(nestingTaskContext_1, null);
                    IDrawObject drawObject2 = list_1[i];
                    UnitPoint unitPoint3 = drawObject2.ShapeParam.Points.First();
                    UnitPoint unitPoint4 = drawObject2.ShapeParam.Points.Last();
                    if (unitPoint2.IsConnected(unitPoint3, double_1))
                    {
                        unitPoint2 = unitPoint4;
                        list2.Add(drawObject2);
                        list_1.RemoveAt(i);
                        i = -1;
                    }
                    else if (unitPoint2.IsConnected(unitPoint4, double_1))
                    {
                        unitPoint2 = unitPoint3;
                        drawObject2.ShapeParam.ChangeParameterOrder();
                        list2.Add(drawObject2);
                        list_1.RemoveAt(i);
                        i = -1;
                    }
                    else if (unitPoint.IsConnected(unitPoint3, double_1))
                    {
                        unitPoint = unitPoint4;
                        drawObject2.ShapeParam.ChangeParameterOrder();
                        list2.Insert(0, drawObject2);
                        list_1.RemoveAt(i);
                        i = -1;
                    }
                    else if (unitPoint.IsConnected(unitPoint4, double_1))
                    {
                        unitPoint = unitPoint3;
                        list2.Insert(0, drawObject2);
                        list_1.RemoveAt(i);
                        i = -1;
                    }
                }
                if (list2.Count == 1)
                {
                    IDrawObject drawObject3 = list2[0];
                    if (drawObject3 is { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter line } && line.Length - double_1 <= 0.0)
                    {
                        continue;
                    }
                }
                list.Add(list2);
            }
            return list;
        }

        private static List<IDrawObject> Smethod6(List<IDrawObject> list_1, NestingTaskContext? nestingTaskContext_1)
        {
            return Smethod7(list_1, nestingTaskContext_1);
        }

        private static List<IDrawObject> Smethod7(List<IDrawObject> list_1, NestingTaskContext? nestingTaskContext_1)
        {
            list_1 = Smethod9(list_1);
            double double_0 = 0.1 * CommonConstants.MMScan;
            int count = list_1.Count;
            string uIMessage = CommonFunction.GetUIMessage("RemovingOverlappingObjects");
            string uIMessage2 = CommonFunction.GetUIMessage("PLEASE_WAIT");
            List<List<UnitPoint>> list = [];
            foreach (IDrawObject item in list_1)
            {
                list.Add([.. item.GetPolylinePoints(isAllPoints: false)]);
            }
            for (int i = 0; i < list_1.Count; i++)
            {
                Smethod1(nestingTaskContext_1, new ProgressReport((count - list_1.Count) * 100 / count, uIMessage2, uIMessage));
                IDrawObject drawObject = list_1[i];
                List<UnitPoint> list2 = list[i];
                for (int j = 0; j < list2.Count; j++)
                {
                    bool flag = true;
                    UnitPoint unitPoint_ = list2[j];
                    for (int k = 0; k < list_1.Count; k++)
                    {
                        if (i == k)
                        {
                            continue;
                        }
                        IDrawObject idrawObject_0 = list_1[k];
                        if (j == 0 && drawObject.ObjectType == idrawObject_0.ObjectType && list2.All(unitPoint_3 => IsPointOnContourSegment(idrawObject_0, unitPoint_3, double_0)))
                        {
                            UnitPoint unitPoint_2 = LineHelper.LineMidpointWhole(list2[0], list2[1]);
                            if (IsPointOnContourSegment(idrawObject_0, unitPoint_2, double_0))
                            {
                                list_1.RemoveAt(i);
                                list.RemoveAt(i);
                                flag = false;
                                i--;
                                break;
                            }
                        }
                        if (IsPointOnContourSegment(idrawObject_0, unitPoint_, double_0))
                        {
                            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
                            if (!polylinePoints.First().EqualsInPrecision(unitPoint_, 1.0) && !polylinePoints.Last().EqualsInPrecision(unitPoint_, 1.0))
                            {
                                list_1.RemoveAt(i);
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
            return list_1;
        }

        private static bool IsPointOnContourSegment(IDrawObject shape, UnitPoint point, double tolerance)
        {
            return (shape.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Curve or CommonEnums.EShape.Arc or CommonEnums.EShape.PolyLine) &&
                ShapeHelper.IsPointOnGeometry(shape, point, tolerance);
        }

        private static List<IDrawObject> Smethod9(IEnumerable<IDrawObject> ienumerable_0)
        {
            Dictionary<IDrawObject, double> source = ienumerable_0.ToDictionary(idrawObject_0 => idrawObject_0, Smethod10);
            return [.. from keyValuePair_0 in source
                    orderby keyValuePair_0.Value
                    select keyValuePair_0.Key];
        }

        private static double Smethod10(IDrawObject idrawObject_0)
        {
            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
            double num = 0.0;
            for (int i = 0; i < polylinePoints.Length - 1; i++)
            {
                num += PointHelper.Distance(polylinePoints[i], polylinePoints[i + 1]);
            }
            return num;
        }

        private void Method_1(List<IDrawObject>? list_1 = null)
        {
            List<IDrawObject> list = list_1 ?? [.. CurrentCanvas.DataModel.DrawingObjects];
            if (list.Count != 0)
            {
                List<IDrawObject> list2 = [.. list.Where(idrawObject_0 => idrawObject_0.ObjectType is CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.ErrorTool or CommonEnums.EShape.MText)];
                list2.ForEach(CurrentCanvas.DataModel.RemoveFromSelectedObjectList);
                _ = list.RemoveAll(idrawObject_0 => idrawObject_0.ObjectType is CommonEnums.EShape.Text or CommonEnums.EShape.Insert or CommonEnums.EShape.Dimension or CommonEnums.EShape.MText or CommonEnums.EShape.ErrorTool);
                List<List<IDrawObject>> list3 = Smethod11([.. list], CorrectContourTaskContext);
                ContourCount = list3.Count;
                NodesCount = Smethod12(list);
                _ = $"Contour = {ContourCount},  Nodes = {NodesCount}";
                list_0 = list3;
                HandleAssignContourNodes?.Invoke(ContourCount, NodesCount);
            }
        }

        private static List<List<IDrawObject>> Smethod11(List<IDrawObject> list_1, NestingTaskContext? nestingTaskContext_1)
        {
            double double_ = 0.1 * CommonConstants.MMScan;
            return Smethod4(list_1, double_, nestingTaskContext_1);
        }

        private static int Smethod12(List<IDrawObject> list_1)
        {
            int num = 0;
            foreach (IDrawObject item in list_1)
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
