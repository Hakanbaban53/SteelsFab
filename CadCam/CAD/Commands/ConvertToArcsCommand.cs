using System.Diagnostics;
using SteelsCAM.Data;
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
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    public sealed class ConvertToArcsCommand : BaseCommand, IDisposable
    {
        private double double_0;

        private readonly double double_1;

        private int int_0;

        private int int_1;

        private int int_2;

        private int int_3;

        private int int_4;

        private bool bool_3;

        private readonly int int_5 = 300;

        private int int_6;

        private int int_7;

        private static readonly object object_0 = new();

        private static readonly object object_1 = new();

        private readonly IBusyIndicator ibusyIndicator_0;

        private NestingTaskContext nestingTaskContext_0;

        private List<IDrawObject>? list_0;

        private Dictionary<CommonEnums.eOperationMode, List<List<IDrawObject>>>? dictionary_0;

        private readonly string string_0 = CommonFunction.GetUIMessage("CONVERT_TO_ARCS");

        private readonly string string_1 = CommonFunction.GetUIMessage("COUNTING_NODES_AND_CONTOURS");

        private readonly string string_2 = CommonFunction.GetUIMessage("CONVERSION_IN_PROGRESS");

        private readonly string string_3 = CommonFunction.GetUIMessage("THERE_ARE_NO_ELIGIBLE_OBJECTS_FOUND_FOR_CONVERSION");

        private Dictionary<CommonEnums.eShape, int> dictionary_1;

        public ConvertToArcsCommand(double double2, IBusyIndicator ibusyIndicator1)
        {
            double_0 = double2;
            double_1 = 0.1 * CommonConstants.MMScan;
            ibusyIndicator_0 = ibusyIndicator1;
            Method4();
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is not null and CadCanvas && CurrentCanvas.DataModel.SelectedCount > 0;
        }

        public override async void Execute()
        {
            if (!CanExecute())
            {
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error).ConfigureAwait(false);
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else
            {
                await StartConversion().ConfigureAwait(false);
            }
        }

        private void Method0()
        {
            Method17();
            Method18();
            CurrentCanvas.EnableMouseMove();
            Method20(CommonFunction.GetUIMessage("OperationCancelled"));
        }

        private void Method_1(Exception? exception_0)
        {
            Method17();
            Method18();
            CurrentCanvas.EnableMouseMove();
            Method20(CommonFunction.GetUIMessage("OperationCancelled"));
            if (exception_0 != null)
            {
                ExceptionHelper.LogError(exception_0);
            }
        }

        private void Method2(double double_2, string? string_4, string? string_5)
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

        private void Method3(NestingTaskContext.NestingCompletedEventArgument? nestingCompletedEventArgument_0)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    Method18();
                    CurrentCanvas.EnableMouseMove();
                    CommonCanvas.Dispatcher.Post(() =>
                    {
                        _ = CurrentCanvas.ShowCommandMessage(string.Concat(string.Format(System.Globalization.CultureInfo.CurrentCulture, CommonFunction.GetUIMessage("NODES_REDUCED_FROM_TO"), int_1, int_2), Environment.NewLine + Environment.NewLine, string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}{1}", CommonFunction.GetUIMessage("NUMBER_OF_ARCS"), int_4), Environment.NewLine, string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}{1}", CommonFunction.GetUIMessage("NUMBER_OF_LINES"), int_3)), string_0, MessageBoxIcon.Information);
                    });
                    break;
                case CommandEnums.CommandStatusExtended.None or CommandEnums.CommandStatusExtended.Select or
                    CommandEnums.CommandStatusExtended.OperationFailed or
                    CommandEnums.CommandStatusExtended.EditProperty or CommandEnums.CommandStatusExtended.Step1 or
                    CommandEnums.CommandStatusExtended.Step3 or CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.DoInvalidate();
        }

        private void Method4()
        {
            NestingTaskContext.Dispose(nestingTaskContext_0);
            nestingTaskContext_0 = new NestingTaskContext(TaskScheduler.FromCurrentSynchronizationContext());
            nestingTaskContext_0.NestingProgressChanged += Method2;
            nestingTaskContext_0.NestingCompleted += Method3;
            nestingTaskContext_0.NestingCancelled += Method0;
            nestingTaskContext_0.NestingErrorOccured += Method_1;
            ibusyIndicator_0.OnCancel -= IbusyIndicator0OnCancel;
            ibusyIndicator_0.OnCancel += IbusyIndicator0OnCancel;
        }

        private void IbusyIndicator0OnCancel(object? sender, EventArgs e)
        {
            nestingTaskContext_0?.CancelTask();
        }

        private async Task StartConversion()
        {
            List<IDrawObject> list = Method15(CurrentCanvas.DataModel.SelectedObjects);
            if (list.IsNullOrEmpty())
            {
                await CurrentCanvas.ShowCommandMessage(string_3, string_0, MessageBoxIcon.Information).ConfigureAwait(false);
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else
            {
                Method6(list);
            }
        }

        private void Method6(List<IDrawObject> list_1)
        {
            ibusyIndicator_0.IsBusy = true;
            nestingTaskContext_0.ReportProgress(0.0, string_1, string_0);
            nestingTaskContext_0.StartNestingTaskAsync(async () =>
            {
                Method22(list_1);
                int_1 = Method8(list_1);
                int_0 = Method9(list_1);
                await ConfirmConversion().ConfigureAwait(false);
            });
        }

        private async Task ConfirmConversion()
        {
            Method18();
            CurrentCanvas.EnableMouseMove();
            ConvertToArcsInputParam input = new() { NodesCount = int_1, ContoursCount = int_0, Tolerance = double_0 };
            Method23(input);
            IsCancellationRequested(nestingTaskContext_0);
            bool apply = await CommonCanvas.Dispatcher.InvokeAsync(async () =>
            {
                if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.ConvertToArcs, input, useApplyButton: true).ConfigureAwait(false))
                {
                    Method17();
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
            }).ConfigureAwait(false);
            if (apply)
            {
                nestingTaskContext_0.ReportProgress(0.0, string_1, string_0);
                Method19();
                ConvertToArcs();
            }
        }

        private int Method8(List<IDrawObject> list_1)
        {
            int num = 0;
            foreach (IDrawObject item in list_1)
            {
                IsCancellationRequested(nestingTaskContext_0);
                switch (item.ObjectType)
                {
                    case CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                        CommonEnums.eShape.MText or CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        num += item.ShapeParam.Points.Length - 1;
                        break;
                    case CommonEnums.eShape.Spline:
                        num += ((SplineParameter)item.ShapeParam).SplinePoints.Count;
                        break;
                    case CommonEnums.eShape.Line:
                    case CommonEnums.eShape.Arc:
                    case CommonEnums.eShape.Curve:
                        num++;
                        break;
                    case CommonEnums.eShape.PolyLine:
                        num += ((PolyLineParameter)item.ShapeParam).PolylinePoints.Count - 1;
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

        private int Method9(List<IDrawObject> list_1)
        {
            List<IDrawObject> list = Method13(list_1);
            list_1.Clear();
            Dictionary<CommonEnums.eOperationMode, List<IDrawObject>> source = Method_12(list);
            list.Clear();
            List<List<IDrawObject>> list_2 = [];
            List<List<IDrawObject>> list_3 = [];
            List<List<IDrawObject>> list_4 = [];
            dictionary_0 = [];
            _ = Parallel.ForEach(source, keyValuePair_0 =>
            {
                IsCancellationRequested(nestingTaskContext_0);
                if (!keyValuePair_0.Value.IsNullOrEmpty())
                {
                    List<QuadrantDrawingObject>? list2 = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.GetContour, keyValuePair_0.Value);
                    QuadrantMatrix? quadrantMatrix_ = QuadrantMatrixHelper.DistributeDrawingObjects(list2);
                    if (quadrantMatrix_ is null)
                    {
                        return;
                    }

                    List<List<IDrawObject>> contours = new ContourChainBuilder().GetContours(bool0: true, double_1, quadrantMatrix_, nestingTaskContext_0.CancellationToken);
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
                        case CommonEnums.eOperationMode.Loop:
                        case CommonEnums.eOperationMode.MicroJoint:
                        case CommonEnums.eOperationMode.CommonCutConsider:
                        case CommonEnums.eOperationMode.CommoncutIgnore:
                        default:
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
            list_0 = [];
            int_7 = Method11();
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            DateTime dateTime_0 = DateTime.Now;
            _ = Task.Factory.StartNew(() =>
            {
                bool_3 = true;
                while (bool_3)
                {
                    if (Method21(dateTime_0, int_5))
                    {
                        nestingTaskContext_0.ReportProgressUsingDispatcher(int_6 * 100 / int_7, string_2, string_0);
                        dateTime_0 = DateTime.Now;
                    }
                    Thread.Sleep(100);
                }
            }, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
            _ = Parallel.ForEach(dictionary_0, keyValuePair_0 =>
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
                        int_3 += ((PolyLineParameter)item.ShapeParam).PolylinePoints.Count - 1;
                        break;
                    case CommonEnums.eShape.Line:
                        int_3++;
                        break;
                    case CommonEnums.eShape.Arc:
                        int_4++;
                        break;
                    case CommonEnums.eShape.Circle or CommonEnums.eShape.Rectangle or CommonEnums.eShape.Ellipse or
                        CommonEnums.eShape.Polygon or CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Curve or CommonEnums.eShape.Dimension or
                        CommonEnums.eShape.Insert or CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
            }
            int_2 = Method8(list_0);
            list_0 = null;
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void ConvertToArcs(CommonEnums.eOperationMode eOperationMode_0, List<List<IDrawObject>> list_1)
        {
            _ = Parallel.ForEach(list_1, list_2 =>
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
            List<UnitPoint> list = [];
            List<IDrawObject> list2 = [];
            list_1 = Method14(list_1);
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
                    List<IDrawObject> list3 = Method10(list);
                    if (!list3.IsNullOrEmpty())
                    {
                        list2.AddRange(list3);
                    }
                    ArcTool arcTool = ArcHelper.ConvertCurveToArc((CurveTool)drawObject);
                    arcTool.IsSelected = false;
                    list2.Add(arcTool);
                    item = UnitPoint.Empty;
                    list.Clear();
                }
                else
                {
                    List<UnitPoint> list4 = [.. drawObject.GetPolylinePoints(isAllPoints: true)];
                    if (list.IsNullOrEmpty())
                    {
                        list.AddRange(list4);
                    }
                    else
                    {
                        item = list4[^1];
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
                List<IDrawObject> list5 = Method10(list);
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
            list2 = Class202.Smethod_3(list2);
            foreach (IDrawObject item2 in list2)
            {
                item2.IsSelected = false;
                item2.OperationMode.Mode = eOperationMode_0;
            }
            lock (object_0)
            {
                (list_0 ?? throw new UnreachableException("list_0 has no value.")).AddRange(list2);
            }
        }

        private List<IDrawObject> Method10(List<UnitPoint> list_1)
        {
            List<IDrawObject> list = [];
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
                list = Class202.Smethod2(bool_0: false, list2);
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

        private int Method11()
        {
            int num = 0;
            foreach (KeyValuePair<CommonEnums.eOperationMode, List<List<IDrawObject>>> item in dictionary_0 ?? throw new UnreachableException("dictionary_0 has no value."))
            {
                num += item.Value.Count;
            }
            return num;
        }

        private static Dictionary<CommonEnums.eOperationMode, List<IDrawObject>> Method_12(List<IDrawObject> list_1)
        {
            IDrawObject[]? idrawObject_0 = new IDrawObject[list_1.Count];
            IDrawObject[]? idrawObject_1 = new IDrawObject[list_1.Count];
            IDrawObject[]? idrawObject_2 = new IDrawObject[list_1.Count];
            _ = Parallel.For(0, list_1.Count, int_0 =>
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
                    case CommonEnums.eOperationMode.Loop:
                    case CommonEnums.eOperationMode.MicroJoint:
                    case CommonEnums.eOperationMode.CommonCutConsider:
                    case CommonEnums.eOperationMode.CommoncutIgnore:
                    default:
                        break;
                }
            });
            Dictionary<CommonEnums.eOperationMode, List<IDrawObject>> dictionary = new()
            {
                { CommonEnums.eOperationMode.Cutting, idrawObject_0.ToList() }
            };
            idrawObject_0 = null;
            dictionary.Add(CommonEnums.eOperationMode.OpenShape, [.. idrawObject_1]);
            idrawObject_1 = null;
            dictionary.Add(CommonEnums.eOperationMode.Marking, [.. idrawObject_2]);
            idrawObject_2 = null;
            return dictionary;
        }

        private static List<IDrawObject> Method13(List<IDrawObject> list_1)
        {
            List<IDrawObject> list = [];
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
                            ArcTool arc = ArcTool.GetArc(((Arc3Tool)idrawObject_0).Arc3Param.GetArcParameter());
                            IDrawObject item = ArcHelper.ConvertArcToCurve(arc);
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.eShape.JoinTool:
                        {
                            List<IDrawObject> list2 = Method13(((JointToolParameter)idrawObject_0.ShapeParam).DrawingObjects);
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
                    case CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.BezierCurve or
                        CommonEnums.eShape.PolyBezierCurve or CommonEnums.eShape.Remnant or
                        CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.Square or CommonEnums.eShape.EquilateralTriangle or
                        CommonEnums.eShape.Triangle or CommonEnums.eShape.IrregularShape or
                        CommonEnums.eShape.Image or CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
                UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: true);
                if (polylinePoints.Length > 0)
                {
                    if (polylinePoints[0] == polylinePoints[^1])
                    {
                        List<UnitPoint> list3 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                        list3.Add(polylinePoints[0]);
                        polylinePoints = [.. list3];
                    }
                    else
                    {
                        polylinePoints = [.. polylinePoints.Distinct()];
                    }
                    List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints);
                    lines.ForEach(drawObject =>
                    {
                        drawObject.OperationMode = idrawObject_0.OperationMode;
                    });
                    list.AddRange(lines);
                }
            }
            return list;
        }

        private List<IDrawObject> Method14(List<IDrawObject> list_1)
        {
            if (list_1.Count <= 1)
            {
                return list_1;
            }
            IDrawObject drawObject = list_1[0];
            StartPointEndPointPair startPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(drawObject)
                ?? throw new InvalidOperationException();
            List<IDrawObject> list = [drawObject];
            list_1.RemoveAt(0);
            while (list_1.Count > 0)
            {
                IDrawObject drawObject2 = list_1[0];
                StartPointEndPointPair startPointEndPointPair2 = ShapeHelper.GetStartPointEndPointPair(drawObject2)
                    ?? throw new InvalidOperationException();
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
            }
            return list;
        }

        private List<IDrawObject> Method15(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> list2 = [];
            foreach (IDrawObject item in ienumerable_0)
            {
                if (!Method16(item))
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

        private static bool Method16(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ObjectType switch
            {
                CommonEnums.eShape.Circle or CommonEnums.eShape.Rectangle or CommonEnums.eShape.Ellipse or CommonEnums.eShape.Polygon or CommonEnums.eShape.Text or CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or CommonEnums.eShape.MText or CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Image => false,
                CommonEnums.eShape.Line => throw new NotImplementedException(),
                CommonEnums.eShape.Arc => throw new NotImplementedException(),
                CommonEnums.eShape.PolyLine => throw new NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                CommonEnums.eShape.Arc2 => throw new NotImplementedException(),
                CommonEnums.eShape.Arc3 => throw new NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.Curve => throw new NotImplementedException(),
                CommonEnums.eShape.Spline => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.Point => throw new NotImplementedException(),
                CommonEnums.eShape.Oval => throw new NotImplementedException(),
                CommonEnums.eShape.RadiusSlot => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadGuide => throw new NotImplementedException(),
                CommonEnums.eShape.CommonCutLeadDirectionGuide => throw new NotImplementedException(),
                CommonEnums.eShape.JoinTool => throw new NotImplementedException(),
                CommonEnums.eShape.Square => throw new NotImplementedException(),
                CommonEnums.eShape.EquilateralTriangle => throw new NotImplementedException(),
                CommonEnums.eShape.Triangle => throw new NotImplementedException(),
                CommonEnums.eShape.IrregularShape => throw new NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                _ => true,
            };
        }

        private void Method17()
        {
            list_0 = null;
            dictionary_0 = null;
        }

        private void Method18()
        {
            CommonCanvas.Dispatcher.EnsureUIThread(() =>
            {
                ibusyIndicator_0.IsBusy = false;
            });
        }

        private void Method19()
        {
            CommonCanvas.Dispatcher.EnsureUIThread(() =>
            {
                ibusyIndicator_0.IsBusy = true;
            });
        }

        private static void Method20(string string_4)
        {
            CommonCanvas.Dispatcher.Post(() =>
            {
                _ = Common.ShowMessage(string_4);
            });
        }

        private static bool Method21(DateTime dateTime_0, int int_8)
        {
            return (DateTime.Now - dateTime_0).TotalMilliseconds > int_8;
        }

        private void Method22(List<IDrawObject> list_1)
        {
            dictionary_1 = [];
            foreach (IDrawObject item in list_1)
            {
                try
                {
                    CommonEnums.eShape key = (item.ObjectType is CommonEnums.eShape.Arc or CommonEnums.eShape.Arc3 or CommonEnums.eShape.Arc2) ? CommonEnums.eShape.Arc : item.ObjectType;
                    if (dictionary_1.TryAdd(key, 1))
                    {
                        continue;
                    }
                    _ = dictionary_1.TryGetValue(key, out int value);
                    value++;
                    dictionary_1[key] = value;
                }
                catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
                {
                    ExceptionHelper.LogError(exception_);
                }
            }
        }

        private void Method23(ConvertToArcsInputParam convertToArcsInputParam_0)
        {
            convertToArcsInputParam_0.LinesCount = dictionary_1.TryGetValue(CommonEnums.eShape.Line, out int value) ? value : 0;
            convertToArcsInputParam_0.ArcCount = dictionary_1.TryGetValue(CommonEnums.eShape.Arc, out int value1) ? value1 : 0;
            convertToArcsInputParam_0.PolyLinesCount = dictionary_1.TryGetValue(CommonEnums.eShape.PolyLine, out int value2) ? value2 : 0;
            convertToArcsInputParam_0.SplineCount = dictionary_1.TryGetValue(CommonEnums.eShape.Spline, out int value3) ? value3 : 0;
            convertToArcsInputParam_0.TotalVectorNumber = convertToArcsInputParam_0.LinesCount + convertToArcsInputParam_0.ArcCount + convertToArcsInputParam_0.PolyLinesCount + convertToArcsInputParam_0.SplineCount;
        }

        public void Dispose()
        {
            NestingTaskContext.Dispose(nestingTaskContext_0);
        }
    }
}
