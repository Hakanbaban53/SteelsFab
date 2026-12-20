using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class CorrectContourCommand : BaseCommand
    {
        public delegate void DelUpdateCount(string string_0);

        public delegate void DelAssignContourNodes(int int_0, int int_1);

        public DelAssignContourNodes HandleAssignContourNodes;

        private Avalonia.Controls.Window window_0;

        private IBusyIndicator ibusyIndicator_0;

        private int int_0;

        private int int_1;

        private List<List<IDrawObject>> list_0 = new();

        [CompilerGenerated]
        private NestingTaskContext nestingTaskContext_0;

        [CompilerGenerated]
        private double double_0;

        public NestingTaskContext CorrectContourTaskContext
        {
            [CompilerGenerated]
            get
            {
                return nestingTaskContext_0;
            }
            [CompilerGenerated]
            set
            {
                nestingTaskContext_0 = value;
            }
        }

        public double Tolerance
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        private Avalonia.Controls.Window ParentWindow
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

        public int ContourCount => int_0;

        public int NodesCount => int_1;

        public CorrectContourCommand(IBusyIndicator ibusyIndicator_1)
        {
            ibusyIndicator_0 = ibusyIndicator_1;
            Tolerance = 1.0;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                ibusyIndicator_0.IsBusy = true;
                CorrectContourTaskContext.ReportProgress(0.0, null, null);
                if (CurrentCanvas.DataModel.SelectedCount == 0)
                {
                    CorrectContourTaskContext.StartNestingTask(() =>
                    {
                        method_1();
                    });
                }
                else
                {
                    CorrectContourTaskContext.StartNestingTask(() =>
                    {
                        method_1(CurrentCanvas.DataModel.SelectedObjects.ToList());
                    });
                }
            }
            else
            {
                ibusyIndicator_0.IsBusy = true;
                CorrectContourTaskContext.ReportProgress(0.0, null, null);
                CorrectContourTaskContext.StartNestingTask(() =>
                {
                    method_0();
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
                DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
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
                method_1();
            }
            else
            {
                method_1(CurrentCanvas.DataModel.SelectedObjects.ToList());
            }
        }

        public static List<IDrawObject> CorrectShapesForCam(List<IDrawObject> list_1)
        {
            return smethod_0(list_1);
        }

        private static List<IDrawObject> smethod_0(List<IDrawObject> list_1)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject idrawObject_0 in list_1)
            {
                if (idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine)
                {
                    List<IDrawObject> list2 = new();
                    list2.Add(idrawObject_0);
                    List<IDrawObject> list3 = smethod_2(list2, CommonConstants.CamCorrectCountourTolerance, null, null);
                    if (list3.IsNullOrEmpty())
                    {
                        list.Add(idrawObject_0);
                        continue;
                    }
                    list3.ForEach((IDrawObject drawObject) =>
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

        private bool method_0()
        {
            int int_0 = int_1;
            try
            {
                List<IDrawObject> list = (CurrentCanvas.DataModel.SelectedCount != 0) ? CurrentCanvas.DataModel.SelectedObjects.ToList() : CurrentCanvas.DataModel.DrawingObjects;
                if (list.Count == 0)
                {
                    return false;
                }
                List<IDrawObject> list2 = list.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Marking || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList();
                list2.ForEach(CurrentCanvas.DataModel.RemoveFromSelectedObjectList);
                List<IDrawObject> list3 = smethod_2(list, Tolerance, list_0, CorrectContourTaskContext);
                method_1(list3);
                CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                list.ForEach(CurrentCanvas.DataModel.DeleteObject);
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list3);
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                CurrentCanvas.Dispatcher.EnsureUIThread(() =>
                {
                    DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("CORRECT_CONTOUR_FAIL"), CommonFunction.GetUIMessage("REDUCE_NODES"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                });
                return false;
            }
            CurrentCanvas.DataModel.DeselectedAllShapes();
            CurrentCanvas.DoInvalidate();
            CurrentCanvas.Dispatcher.EnsureUIThread(() =>
            {
                DialogHelper.ShowMessage(ParentWindow, string.Format(CommonFunction.GetUIMessage("NODES_REDUCED_FROM_TO"), int_0, int_1), CommonFunction.GetUIMessage("REDUCE_NODES"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
            });
            return true;
        }

        private static void smethod_1(NestingTaskContext nestingTaskContext_1, Class2047 class2047_0)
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

        private static List<IDrawObject> smethod_2(List<IDrawObject> list_1, double double_1, List<List<IDrawObject>> list_2, NestingTaskContext nestingTaskContext_1)
        {
            return smethod_3(list_1, double_1, list_2, nestingTaskContext_1);
        }

        private static List<IDrawObject> smethod_3(List<IDrawObject> list_1, double double_1, List<List<IDrawObject>> list_2, NestingTaskContext nestingTaskContext_1)
        {
            list_1 = list_1.ExcludeDrawingObjects(CommonEnums.eShape.Text, CommonEnums.eShape.Insert, CommonEnums.eShape.Dimension, CommonEnums.eShape.MText, CommonEnums.eShape.ErrorTool);
            List<IDrawObject> list_3 = new();
            float float_0 = (float)double_1;
            double double_2 = 0.1 * CommonConstants.MMScan;
            float float_1 = Convert.ToSingle(0.1 * CommonConstants.MMScan);
            if (double_1 < (double)float_1)
            {
                float_1 = float_0;
            }
            if (list_2.IsNullOrEmpty())
            {
                list_2 = smethod_11(list_1, nestingTaskContext_1);
            }
            list_2.ForEach((List<IDrawObject> list) =>
            {
                list_3.AddRange(DouglasPeucker.DouglasPeuckerSimplify(list, float_1));
            });
            list_3 = smethod_6(list_3, nestingTaskContext_1);
            list_2 = smethod_4(list_3, double_2, nestingTaskContext_1);
            list_3.Clear();
            list_3 = new List<IDrawObject>();
            list_2.ForEach((List<IDrawObject> list) =>
            {
                list_3.AddRange(DouglasPeucker.DouglasPeuckerSimplify(list, float_0));
            });
            return list_3;
        }

        private static List<List<IDrawObject>> smethod_4(List<IDrawObject> list_1, double double_1, NestingTaskContext nestingTaskContext_1)
        {
            return smethod_5(list_1, double_1, nestingTaskContext_1);
        }

        private static List<List<IDrawObject>> smethod_5(List<IDrawObject> list_1, double double_1, NestingTaskContext nestingTaskContext_1)
        {
            string uIMessage = CommonFunction.GetUIMessage("ContourAndNodeCount");
            string uIMessage2 = CommonFunction.GetUIMessage("PLEASE_WAIT");
            List<List<IDrawObject>> list = new();
            int count = list_1.Count;
            while (list_1.Count > 0)
            {
                smethod_1(nestingTaskContext_1, new Class2047((count - list_1.Count) * 100 / count, uIMessage2, uIMessage));
                List<IDrawObject> list2 = new();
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
                    smethod_1(nestingTaskContext_1, null);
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
                    if (drawObject3.ObjectType == CommonEnums.eShape.Line && (drawObject3.ShapeParam as LineParameter).Length - double_1 <= 0.0)
                    {
                        continue;
                    }
                }
                list.Add(list2);
            }
            return list;
        }

        private static List<IDrawObject> smethod_6(List<IDrawObject> list_1, NestingTaskContext nestingTaskContext_1)
        {
            return smethod_7(list_1, nestingTaskContext_1);
        }

        private static List<IDrawObject> smethod_7(List<IDrawObject> list_1, NestingTaskContext nestingTaskContext_1)
        {
            list_1 = smethod_9(list_1);
            double double_0 = 0.1 * CommonConstants.MMScan;
            int count = list_1.Count;
            string uIMessage = CommonFunction.GetUIMessage("RemovingOverlappingObjects");
            string uIMessage2 = CommonFunction.GetUIMessage("PLEASE_WAIT");
            List<List<UnitPoint>> list = new();
            foreach (IDrawObject item in list_1)
            {
                list.Add(item.GetPolylinePoints(isAllPoints: false).ToList());
            }
            for (int i = 0; i < list_1.Count; i++)
            {
                smethod_1(nestingTaskContext_1, new Class2047((count - list_1.Count) * 100 / count, uIMessage2, uIMessage));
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
                        if (j == 0 && drawObject.ObjectType == idrawObject_0.ObjectType && list2.All((UnitPoint unitPoint_3) => smethod_8(idrawObject_0, unitPoint_3, double_0)))
                        {
                            UnitPoint unitPoint_2 = LineHelper.LineMidpointWhole(list2[0], list2[1]);
                            if (smethod_8(idrawObject_0, unitPoint_2, double_0))
                            {
                                list_1.RemoveAt(i);
                                list.RemoveAt(i);
                                flag = false;
                                i--;
                                break;
                            }
                        }
                        if (smethod_8(idrawObject_0, unitPoint_, double_0))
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

        private static bool smethod_8(IDrawObject idrawObject_0, UnitPoint unitPoint_1, double double_1)
        {
            bool result = false;
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    result = ArcHelper.IsPointOnCurve(idrawObject_0.ShapeParam as CurveParameter, unitPoint_1, double_1);
                    break;
                case CommonEnums.eShape.PolyLine:
                    {
                        List<UnitPoint> polylinePoints = (idrawObject_0 as PolyLineTool).PolyLineParam.PolylinePoints;
                        for (int i = 0; i < polylinePoints.Count - 1; i++)
                        {
                            if (result = LineHelper.IsPointInLine(polylinePoints[i], polylinePoints[i + 1], unitPoint_1, double_1))
                            {
                                break;
                            }
                        }
                        break;
                    }
                case CommonEnums.eShape.Line:
                    result = LineHelper.IsPointInLine(idrawObject_0.ShapeParam as LineParameter, unitPoint_1, double_1);
                    break;
                case CommonEnums.eShape.Arc:
                    result = ArcHelper.IsPointOnArc(idrawObject_0.ShapeParam as ArcParameter, unitPoint_1, double_1);
                    break;
            }
            return result;
        }

        private static List<IDrawObject> smethod_9(IEnumerable<IDrawObject> ienumerable_0)
        {
            Dictionary<IDrawObject, double> source = ienumerable_0.ToDictionary((IDrawObject idrawObject_0) => idrawObject_0, smethod_10);
            return (from keyValuePair_0 in source
                    orderby keyValuePair_0.Value
                    select keyValuePair_0.Key).ToList();
        }

        private static double smethod_10(IDrawObject idrawObject_0)
        {
            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
            double num = 0.0;
            for (int i = 0; i < polylinePoints.Count() - 1; i++)
            {
                num += PointHelper.Distance(polylinePoints[i], polylinePoints[i + 1]);
            }
            return num;
        }

        private void method_1(List<IDrawObject> list_1 = null)
        {
            List<IDrawObject> list = (list_1 != null) ? list_1 : CurrentCanvas.DataModel.DrawingObjects.ToList();
            if (list.Count != 0)
            {
                List<IDrawObject> list2 = list.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool || idrawObject_0.ObjectType == CommonEnums.eShape.MText).ToList();
                list2.ForEach(CurrentCanvas.DataModel.RemoveFromSelectedObjectList);
                list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool);
                List<List<IDrawObject>> list3 = smethod_11(list.ToList(), CorrectContourTaskContext);
                int_0 = list3.Count;
                int_1 = smethod_12(list);
                _ = $"Contour = {ContourCount},  Nodes = {NodesCount}";
                list_0 = list3;
                if (HandleAssignContourNodes != null)
                {
                    HandleAssignContourNodes(ContourCount, NodesCount);
                }
            }
        }

        private static List<List<IDrawObject>> smethod_11(List<IDrawObject> list_1, NestingTaskContext nestingTaskContext_1)
        {
            double double_ = 0.1 * CommonConstants.MMScan;
            return smethod_4(list_1, double_, nestingTaskContext_1);
        }

        private static int smethod_12(List<IDrawObject> list_1)
        {
            int num = 0;
            foreach (IDrawObject item in list_1)
            {
                switch (item.ObjectType)
                {
                    case CommonEnums.eShape.Spline:
                        num += (item as SplineTool).SplineParam.ControlPoints.Count;
                        break;
                    case CommonEnums.eShape.Line:
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Curve:
                        num++;
                        break;
                    case CommonEnums.eShape.Rectangle:
                        num += 4;
                        break;
                    default:
                        num += item.ShapeParam.Points.Length - 1;
                        break;
                    case CommonEnums.eShape.PolyLine:
                        num += (item as PolyLineTool).PolyLineParam.PolylinePoints.Count - 1;
                        break;
                    case CommonEnums.eShape.Polygon:
                        num += (item as PolygonTool).PolygonParam.Sides;
                        break;
                    case CommonEnums.eShape.Circle:
                        break;
                }
            }
            return num;
        }
    }
}
