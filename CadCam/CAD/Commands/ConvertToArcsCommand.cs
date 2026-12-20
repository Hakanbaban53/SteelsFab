using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class ConvertToArcsCommand : BaseCommand
    {
        private double double_0;

        private double double_1;

        private int int_0;

        private int int_1;

        private int int_2;

        private int int_3;

        private int int_4;

        private bool bool_3;

        private int int_5 = 300;

        private int int_6;

        private int int_7;

        private static readonly object object_0 = new();

        private static readonly object object_1 = new();

        private IBusyIndicator ibusyIndicator_0;

        private NestingTaskContext nestingTaskContext_0;

        private List<IDrawObject> list_0;

        private Dictionary<CommonEnums.eOperationMode, List<List<IDrawObject>>> dictionary_0;

        private string string_0 = CommonFunction.GetUIMessage("CONVERT_TO_ARCS");

        private string string_1 = CommonFunction.GetUIMessage("COUNTING_NODES_AND_CONTOURS");

        private string string_2 = CommonFunction.GetUIMessage("CONVERSION_IN_PROGRESS");

        private string string_3 = CommonFunction.GetUIMessage("THERE_ARE_NO_ELIGIBLE_OBJECTS_FOUND_FOR_CONVERSION");

        private Dictionary<CommonEnums.eShape, int> dictionary_1;

        public ConvertToArcsCommand(double double_2, IBusyIndicator ibusyIndicator_1)
        {
            double_0 = double_2;
            double_1 = 0.1 * CommonConstants.MMScan;
            ibusyIndicator_0 = ibusyIndicator_1;
            method_4();
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas != null && CurrentCanvas is CadCanvas)
            {
                return CurrentCanvas.DataModel.SelectedCount > 0;
            }
            return false;
        }

        public override async void Execute()
        {
            if (!CanExecute())
            {
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else
            {
                await StartConversion();
            }
        }

        private void method_0()
        {
            method_17();
            method_18();
            CurrentCanvas.EnableMouseMove();
            method_20(CommonFunction.GetUIMessage("OperationCancelled"));
        }

        private void method_1(Exception exception_0)
        {
            method_17();
            method_18();
            CurrentCanvas.EnableMouseMove();
            method_20(CommonFunction.GetUIMessage("OperationCancelled"));
            if (exception_0 != null)
            {
                ExceptionHelper.LogError(exception_0);
            }
        }

        private void method_2(double double_2, string string_4, string string_5)
        {
            ibusyIndicator_0.SetProgress((int)double_2);
            if (!string.IsNullOrEmpty(string_4))
            {
                ibusyIndicator_0.SetMessage(string_4);
            }
            if (!string.IsNullOrEmpty(string_5))
            {
                ibusyIndicator_0.SetTitle(string_5);
            }
        }

        private void method_3(NestingTaskContext.NestingCompletedEventArgument nestingCompletedEventArgument_0)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    method_18();
                    CurrentCanvas.EnableMouseMove();
                    CurrentCanvas.Dispatcher.Post(() =>
                    {
                        _ = CurrentCanvas.ShowCommandMessage(string.Concat(string.Format(CommonFunction.GetUIMessage("NODES_REDUCED_FROM_TO"), int_1, int_2), Environment.NewLine + Environment.NewLine, string.Format("{0}{1}", CommonFunction.GetUIMessage("NUMBER_OF_ARCS"), int_4), Environment.NewLine, string.Format("{0}{1}", CommonFunction.GetUIMessage("NUMBER_OF_LINES"), int_3)), string_0, MessageBoxIcon.Information);
                    });
                    break;
            }
            CurrentCanvas.DoInvalidate();
        }

        private void method_4()
        {
            NestingTaskContext.Dispose(nestingTaskContext_0);
            nestingTaskContext_0 = new NestingTaskContext(TaskScheduler.FromCurrentSynchronizationContext());
            nestingTaskContext_0.NestingProgressChanged += method_2;
            nestingTaskContext_0.NestingCompleted += method_3;
            nestingTaskContext_0.NestingCancelled += method_0;
            nestingTaskContext_0.NestingErrorOccured += method_1;
            ibusyIndicator_0.OnCancel -= ibusyIndicator_0_OnCancel;
            ibusyIndicator_0.OnCancel += ibusyIndicator_0_OnCancel;
        }

        private void ibusyIndicator_0_OnCancel(object sender, EventArgs e)
        {
            if (nestingTaskContext_0 != null)
            {
                nestingTaskContext_0.CancelTask();
            }
        }

        private async Task StartConversion()
        {
            List<IDrawObject> list = method_15(CurrentCanvas.DataModel.SelectedObjects);
            if (list.IsNullOrEmpty())
            {
                await CurrentCanvas.ShowCommandMessage(string_3, string_0, MessageBoxIcon.Information);
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else
            {
                method_6(list);
            }
        }

        private void method_6(List<IDrawObject> list_1)
        {
            ibusyIndicator_0.IsBusy = true;
            nestingTaskContext_0.ReportProgress(0.0, string_1, string_0);
            nestingTaskContext_0.StartNestingTaskAsync(async () =>
            {
                method_22(list_1);
                int_1 = method_8(list_1);
                int_0 = method_9(list_1);
                await ConfirmConversion();
            });
        }

        private async Task ConfirmConversion()
        {
            method_18();
            CurrentCanvas.EnableMouseMove();
            ConvertToArcsInputParam input = new() { NodesCount = int_1, ContoursCount = int_0, Tolerance = double_0 };
            method_23(input);
            IsCancellationRequested(nestingTaskContext_0);
            bool apply = await CurrentCanvas.Dispatcher.InvokeAsync(async () =>
            {
                if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.ConvertToArcs, input, useApplyButton: true))
                {
                    method_17();
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return false;
                }
                IsCancellationRequested(nestingTaskContext_0);
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                double_0 = input.Tolerance;
                CurrentCanvas.ConfigurationSettings.ConvertToArcsTolerance = input.Tolerance;
                Configuration.Save(CurrentCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
                CurrentCanvas.DisableMouseMove();
                ibusyIndicator_0.IsBusy = true;
                return true;
            });
            if (apply)
            {
                nestingTaskContext_0.ReportProgress(0.0, string_1, string_0);
                method_19();
                ConvertToArcs();
            }
        }

        private int method_8(List<IDrawObject> list_1)
        {
            int num = 0;
            foreach (IDrawObject item in list_1)
            {
                IsCancellationRequested(nestingTaskContext_0);
                switch (item.ObjectType)
                {
                    default:
                        num += item.ShapeParam.Points.Length - 1;
                        break;
                    case CommonEnums.eShape.Spline:
                        num += (item.ShapeParam as SplineParameter).SplinePoints.Count;
                        break;
                    case CommonEnums.eShape.Line:
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Curve:
                        num++;
                        break;
                    case CommonEnums.eShape.PolyLine:
                        num += (item.ShapeParam as PolyLineParameter).PolylinePoints.Count - 1;
                        break;
                    case CommonEnums.eShape.Circle:
                    case CommonEnums.eShape.Rectangle:
                    case CommonEnums.eShape.Ellipse:
                    case CommonEnums.eShape.Polygon:
                        break;
                }
            }
            return num;
        }

        private int method_9(List<IDrawObject> list_1)
        {
            List<IDrawObject> list = method_13(list_1);
            list_1.Clear();
            Dictionary<CommonEnums.eOperationMode, List<IDrawObject>> source = method_12(list);
            list.Clear();
            List<List<IDrawObject>> list_2 = new();
            List<List<IDrawObject>> list_3 = new();
            List<List<IDrawObject>> list_4 = new();
            dictionary_0 = new Dictionary<CommonEnums.eOperationMode, List<List<IDrawObject>>>();
            Parallel.ForEach(source, (KeyValuePair<CommonEnums.eOperationMode, List<IDrawObject>> keyValuePair_0) =>
            {
                IsCancellationRequested(nestingTaskContext_0);
                if (!keyValuePair_0.Value.IsNullOrEmpty())
                {
                    List<QuadrantDrawingObject> list2 = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.GetContour, keyValuePair_0.Value);
                    QuadrantMatrix quadrantMatrix_ = QuadrantMatrixHelper.DistributeDrawingObjects(list2);
                    List<List<IDrawObject>> contours = new ContourChainBuilder().GetContours(bool_0: true, double_1, quadrantMatrix_, nestingTaskContext_0.CancellationToken);
                    switch (keyValuePair_0.Key)
                    {
                        case CommonEnums.eOperationMode.Cutting:
                            list_2 = contours;
                            break;
                        case CommonEnums.eOperationMode.Marking:
                            list_4 = contours;
                            break;
                        case CommonEnums.eOperationMode.OpenShape:
                            list_3 = contours;
                            break;
                    }
                }
            });
            IsCancellationRequested(nestingTaskContext_0);
            int num = 0;
            if (!list_2.IsNullOrEmpty())
            {
                num += list_2.Count;
                dictionary_0.Add(CommonEnums.eOperationMode.Cutting, list_2);
            }
            if (!list_3.IsNullOrEmpty())
            {
                num += list_3.Count;
                dictionary_0.Add(CommonEnums.eOperationMode.OpenShape, list_3);
            }
            if (!list_4.IsNullOrEmpty())
            {
                num += list_4.Count;
                dictionary_0.Add(CommonEnums.eOperationMode.Marking, list_4);
            }
            return num;
        }

        private void ConvertToArcs()
        {
            if (dictionary_0.IsNullOrEmpty())
            {
                return;
            }
            list_0 = new List<IDrawObject>();
            int_7 = method_11();
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            DateTime dateTime_0 = DateTime.Now;
            Task.Factory.StartNew(() =>
            {
                bool_3 = true;
                while (bool_3)
                {
                    if (method_21(dateTime_0, int_5))
                    {
                        nestingTaskContext_0.ReportProgressUsingDispatcher(int_6 * 100 / int_7, string_2, string_0);
                        dateTime_0 = DateTime.Now;
                    }
                    Thread.Sleep(100);
                }
            });
            Parallel.ForEach(dictionary_0, (KeyValuePair<CommonEnums.eOperationMode, List<List<IDrawObject>>> keyValuePair_0) =>
            {
                ConvertToArcs(keyValuePair_0.Key, keyValuePair_0.Value);
            });
            IsCancellationRequested(nestingTaskContext_0);
            bool_3 = false;
            dictionary_0 = null;
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list_0);
            foreach (IDrawObject item in list_0)
            {
                IsCancellationRequested(nestingTaskContext_0);
                switch (item.ObjectType)
                {
                    case CommonEnums.eShape.PolyLine:
                        int_3 += (item.ShapeParam as PolyLineParameter).PolylinePoints.Count - 1;
                        break;
                    case CommonEnums.eShape.Line:
                        int_3++;
                        break;
                    case CommonEnums.eShape.Arc:
                        int_4++;
                        break;
                }
            }
            int_2 = method_8(list_0);
            list_0 = null;
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void ConvertToArcs(CommonEnums.eOperationMode eOperationMode_0, List<List<IDrawObject>> list_1)
        {
            Parallel.ForEach(list_1, (List<IDrawObject> list_2) =>
            {
                IsCancellationRequested(nestingTaskContext_0);
                ConvertToArcs(eOperationMode_0, list_2);
                lock (object_1)
                {
                    int_6++;
                }
            });
        }

        private void ConvertToArcs(CommonEnums.eOperationMode eOperationMode_0, List<IDrawObject> list_1)
        {
            if (list_1.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint item = UnitPoint.Empty;
            List<UnitPoint> list = new();
            List<IDrawObject> list2 = new();
            list_1 = method_14(list_1);
            int num;
            for (num = 0; num < list_1.Count; num++)
            {
                IsCancellationRequested(nestingTaskContext_0);
                IDrawObject drawObject = list_1[num];
                if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!item.IsEmpty)
                    {
                        list.Add(item);
                    }
                    List<IDrawObject> list3 = method_10(list);
                    if (!list3.IsNullOrEmpty())
                    {
                        list2.AddRange(list3);
                    }
                    ArcTool arcTool = ArcHelper.ConvertCurveToArc(drawObject as CurveTool);
                    arcTool.IsSelected = false;
                    list2.Add(arcTool);
                    item = UnitPoint.Empty;
                    list.Clear();
                }
                else
                {
                    List<UnitPoint> list4 = drawObject.GetPolylinePoints(isAllPoints: true).ToList();
                    if (list.IsNullOrEmpty())
                    {
                        list.AddRange(list4);
                    }
                    else
                    {
                        item = list4[list4.Count - 1];
                        list4.RemoveAt(list4.Count - 1);
                        list.AddRange(list4);
                    }
                }
                list_1.RemoveAt(0);
                num--;
            }
            if (!list.IsNullOrEmpty())
            {
                if (!item.IsEmpty)
                {
                    list.Add(item);
                }
                List<IDrawObject> list5 = method_10(list);
                if (!list5.IsNullOrEmpty())
                {
                    list2.AddRange(list5);
                }

                list.Clear();
            }
            if (list2.IsNullOrEmpty())
            {
                return;
            }
            list2 = Class202.smethod_3(list2);
            foreach (IDrawObject item2 in list2)
            {
                item2.IsSelected = false;
                item2.OperationMode.Mode = eOperationMode_0;
            }
            lock (object_0)
            {
                list_0.AddRange(list2);
            }
        }

        private List<IDrawObject> method_10(List<UnitPoint> list_1)
        {
            List<IDrawObject> list = new();
            if (list_1.IsNullOrEmpty())
            {
                return list;
            }
            List<UnitPoint> list2 = DouglasPeucker.DouglasPeuckerReduction(list_1, double_0);
            if (list2.IsNullOrEmpty())
            {
                return list;
            }
            if (double_0 > 0.0)
            {
                list = Class202.smethod_2(bool_0: false, list2);
            }
            else
            {
                for (int i = 0; i < list2.Count - 1; i++)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list2[i], list2[i + 1], isGenerated: false));
                    list.Add(item);
                }
            }
            return list;
        }

        private int method_11()
        {
            int num = 0;
            foreach (KeyValuePair<CommonEnums.eOperationMode, List<List<IDrawObject>>> item in dictionary_0)
            {
                num += item.Value.Count;
            }
            return num;
        }

        private Dictionary<CommonEnums.eOperationMode, List<IDrawObject>> method_12(List<IDrawObject> list_1)
        {
            IDrawObject[] idrawObject_0 = new IDrawObject[list_1.Count];
            IDrawObject[] idrawObject_1 = new IDrawObject[list_1.Count];
            IDrawObject[] idrawObject_2 = new IDrawObject[list_1.Count];
            Parallel.For(0, list_1.Count, (int int_0) =>
            {
                IDrawObject drawObject = list_1[int_0];
                switch (drawObject.OperationMode.Mode)
                {
                    case CommonEnums.eOperationMode.Cutting:
                        idrawObject_0[int_0] = drawObject;
                        break;
                    case CommonEnums.eOperationMode.Marking:
                        idrawObject_2[int_0] = drawObject;
                        break;
                    case CommonEnums.eOperationMode.OpenShape:
                        idrawObject_1[int_0] = drawObject;
                        break;
                }
            });
            Dictionary<CommonEnums.eOperationMode, List<IDrawObject>> dictionary = new();
            dictionary.Add(CommonEnums.eOperationMode.Cutting, idrawObject_0.ToList());
            idrawObject_0 = null;
            dictionary.Add(CommonEnums.eOperationMode.OpenShape, idrawObject_1.ToList());
            idrawObject_1 = null;
            dictionary.Add(CommonEnums.eOperationMode.Marking, idrawObject_2.ToList());
            idrawObject_2 = null;
            return dictionary;
        }

        private List<IDrawObject> method_13(List<IDrawObject> list_1)
        {
            List<IDrawObject> list = new();
            foreach (IDrawObject idrawObject_0 in list_1)
            {
                switch (idrawObject_0.ObjectType)
                {
                    case CommonEnums.eShape.Arc:
                        {
                            IDrawObject item = ArcHelper.ConvertArcToCurve(idrawObject_0 as ArcTool);
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.eShape.Arc3:
                        {
                            ArcTool arc = ArcTool.GetArc((idrawObject_0 as Arc3Tool).Arc3Param.GetArcParameter());
                            IDrawObject item = ArcHelper.ConvertArcToCurve(arc);
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.eShape.JoinTool:
                        {
                            List<IDrawObject> list2 = method_13((idrawObject_0.ShapeParam as JointToolParameter).DrawingObjects);
                            if (!list2.IsNullOrEmpty())
                            {
                                list.AddRange(list2);
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Line:
                    case CommonEnums.eShape.Circle:
                    case CommonEnums.eShape.Rectangle:
                    case CommonEnums.eShape.Ellipse:
                    case CommonEnums.eShape.PolyLine:
                    case CommonEnums.eShape.Polygon:
                    case CommonEnums.eShape.Curve:
                    case CommonEnums.eShape.Spline:
                        list.Add(idrawObject_0);
                        continue;
                }
                UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                if (polylinePoints.Length > 0)
                {
                    if (polylinePoints[0] == polylinePoints[polylinePoints.Length - 1])
                    {
                        List<UnitPoint> list3 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
                        list3.Add(polylinePoints[0]);
                        polylinePoints = list3.ToArray();
                    }
                    else
                    {
                        polylinePoints = polylinePoints.Distinct().ToArray();
                    }
                    List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints);
                    lines.ForEach((IDrawObject drawObject) =>
                    {
                        drawObject.OperationMode = idrawObject_0.OperationMode;
                    });
                    list.AddRange(lines);
                }
            }
            return list;
        }

        private List<IDrawObject> method_14(List<IDrawObject> list_1)
        {
            if (list_1.Count == 1)
            {
                return list_1;
            }
            List<IDrawObject> list = new();
            IDrawObject drawObject = list_1[0];
            list.Add(drawObject);
            list_1.RemoveAt(0);
            StartPointEndPointPair startPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(drawObject);
            int num;
            for (num = 0; num < list_1.Count; num++)
            {
                IDrawObject drawObject2 = list_1[num];
                StartPointEndPointPair startPointEndPointPair2 = ShapeHelper.GetStartPointEndPointPair(drawObject2);
                if (startPointEndPointPair.EndPoint.IsConnected(startPointEndPointPair2.StartPoint, double_1))
                {
                    list.Add(drawObject2);
                    startPointEndPointPair.EndPoint = startPointEndPointPair2.EndPoint;
                }
                else if (startPointEndPointPair.StartPoint.IsConnected(startPointEndPointPair2.EndPoint, double_1))
                {
                    list.Insert(0, drawObject2);
                    startPointEndPointPair.StartPoint = startPointEndPointPair2.StartPoint;
                }
                else if (startPointEndPointPair.StartPoint.IsConnected(startPointEndPointPair2.StartPoint, double_1))
                {
                    drawObject2.ShapeParam.ChangeParameterOrder();
                    list.Insert(0, drawObject2);
                    startPointEndPointPair.StartPoint = startPointEndPointPair2.EndPoint;
                }
                else
                {
                    drawObject2.ShapeParam.ChangeParameterOrder();
                    list.Add(drawObject2);
                    startPointEndPointPair.EndPoint = startPointEndPointPair2.StartPoint;
                }
                list_1.RemoveAt(0);
                num--;
            }
            return list;
        }

        private List<IDrawObject> method_15(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> list = new();
            List<IDrawObject> list2 = new();
            foreach (IDrawObject item in ienumerable_0)
            {
                if (!method_16(item))
                {
                    list2.Add(item);
                }
                else
                {
                    list.Add(item);
                }
            }
            foreach (IDrawObject item2 in list2)
            {
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(item2);
            }
            return list;
        }

        private bool method_16(IDrawObject idrawObject_0)
        {
            switch (idrawObject_0.ObjectType)
            {
                default:
                    return true;
                case CommonEnums.eShape.Circle:
                case CommonEnums.eShape.Rectangle:
                case CommonEnums.eShape.Ellipse:
                case CommonEnums.eShape.Polygon:
                case CommonEnums.eShape.Text:
                case CommonEnums.eShape.Remnant:
                case CommonEnums.eShape.Dimension:
                case CommonEnums.eShape.Insert:
                case CommonEnums.eShape.MText:
                case CommonEnums.eShape.ErrorTool:
                case CommonEnums.eShape.Image:
                    return false;
            }
        }

        private void method_17()
        {
            list_0 = null;
            dictionary_0 = null;
        }

        private void method_18()
        {
            CurrentCanvas.Dispatcher.EnsureUIThread(() =>
            {
                ibusyIndicator_0.IsBusy = false;
            });
        }

        private void method_19()
        {
            CurrentCanvas.Dispatcher.EnsureUIThread(() =>
            {
                ibusyIndicator_0.IsBusy = true;
            });
        }

        private void method_20(string string_4)
        {
            CurrentCanvas.Dispatcher.Post(() =>
            {
                Common.ShowMessage(string_4);
            });
        }

        private bool method_21(DateTime dateTime_0, int int_8)
        {
            return (DateTime.Now - dateTime_0).TotalMilliseconds > int_8;
        }

        private void method_22(List<IDrawObject> list_1)
        {
            dictionary_1 = new Dictionary<CommonEnums.eShape, int>();
            foreach (IDrawObject item in list_1)
            {
                try
                {
                    CommonEnums.eShape key = (item.ObjectType == CommonEnums.eShape.Arc || item.ObjectType == CommonEnums.eShape.Arc3 || item.ObjectType == CommonEnums.eShape.Arc2) ? CommonEnums.eShape.Arc : item.ObjectType;
                    if (!dictionary_1.ContainsKey(key))
                    {
                        dictionary_1.Add(key, 1);
                        continue;
                    }
                    dictionary_1.TryGetValue(key, out int value);
                    value++;
                    dictionary_1[key] = value;
                }
                catch (Exception exception_)
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
        }

        private void method_23(ConvertToArcsInputParam convertToArcsInputParam_0)
        {
            convertToArcsInputParam_0.LinesCount = dictionary_1.ContainsKey(CommonEnums.eShape.Line) ? dictionary_1[CommonEnums.eShape.Line] : 0;
            convertToArcsInputParam_0.ArcCount = dictionary_1.ContainsKey(CommonEnums.eShape.Arc) ? dictionary_1[CommonEnums.eShape.Arc] : 0;
            convertToArcsInputParam_0.PolyLinesCount = dictionary_1.ContainsKey(CommonEnums.eShape.PolyLine) ? dictionary_1[CommonEnums.eShape.PolyLine] : 0;
            convertToArcsInputParam_0.SplineCount = dictionary_1.ContainsKey(CommonEnums.eShape.Spline) ? dictionary_1[CommonEnums.eShape.Spline] : 0;
            convertToArcsInputParam_0.TotalVectorNumber = convertToArcsInputParam_0.LinesCount + convertToArcsInputParam_0.ArcCount + convertToArcsInputParam_0.PolyLinesCount + convertToArcsInputParam_0.SplineCount;
        }

    }
}
