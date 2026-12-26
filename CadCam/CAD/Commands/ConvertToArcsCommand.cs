using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Nesting;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal sealed class ConvertToArcsCommand : BaseCommand, IDisposable
    {
        private double double_0;

        private readonly double double_1;

        private int contourCount;

        private int nodeCount;

        private int int_2;

        private int int_3;

        private int int_4;

        private bool bool_3;

        private readonly int int_5 = 300;

        private int int_6;

        private int int_7;

        private static readonly object object_0 = new();

        private static readonly object object_1 = new();

        private readonly IBusyIndicator busyIndicator;

        private NestingTaskContext nestingTaskContext;

        private List<IDrawObject>? list_0;

        private Dictionary<CommonEnums.EOperationMode, List<List<IDrawObject>>>? dictionary_0;

        private readonly string string_0 = CommonFunction.GetUIMessage("CONVERT_TO_ARCS");

        private readonly string string_1 = CommonFunction.GetUIMessage("COUNTING_NODES_AND_CONTOURS");

        private readonly string string_2 = CommonFunction.GetUIMessage("CONVERSION_IN_PROGRESS");

        private readonly string string_3 = CommonFunction.GetUIMessage("THERE_ARE_NO_ELIGIBLE_OBJECTS_FOUND_FOR_CONVERSION");

        private Dictionary<CommonEnums.EShape, int>? dictionary_1;

        public ConvertToArcsCommand(double double2, IBusyIndicator ibusyIndicator1)
        {
            double_0 = double2;
            double_1 = 0.1 * CommonConstants.MMScan;
            busyIndicator = ibusyIndicator1;
            ResetTaskContext();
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
                await CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error).ConfigureAwait(true);
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else
            {
                await StartConversion().ConfigureAwait(true);
            }
        }

        private void OnNestingTaskContextNestingCancelled()
        {
            ClearResults();
            HideBusy();
            CurrentCanvas.EnableMouseMove();
            ShowMessageLater(CommonFunction.GetUIMessage("OperationCancelled"));
        }

        private void OnNestingTaskContextNestingErrorOccured(Exception? exception)
        {
            ClearResults();
            HideBusy();
            CurrentCanvas.EnableMouseMove();
            ShowMessageLater(CommonFunction.GetUIMessage("OperationCancelled"));
            if (exception != null)
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private void OnNestingTaskContextNestingProgressChanged(double double_2, string? string_4, string? string_5)
        {
            busyIndicator.SetProgress((int)double_2);
            if (!string.IsNullOrEmpty(string_4))
            {
                busyIndicator.SetMessage(string_4);
            }
            if (!string.IsNullOrEmpty(string_5))
            {
                busyIndicator.SetTitle(string_5);
            }
        }

        private void OnNestingTaskContextNestingCompleted(NestingTaskContext.NestingCompletedEventArgument? nestingCompletedEventArgument)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step2:
                    HideBusy();
                    CurrentCanvas.EnableMouseMove();
                    CommonCanvas.Dispatcher.Post(() =>
                    {
                        _ = CurrentCanvas.ShowCommandMessage(string.Concat(string.Format(System.Globalization.CultureInfo.CurrentCulture, System.Text.CompositeFormat.Parse(CommonFunction.GetUIMessage("NODES_REDUCED_FROM_TO")), nodeCount, int_2), Environment.NewLine + Environment.NewLine, string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}{1}", CommonFunction.GetUIMessage("NUMBER_OF_ARCS"), int_4), Environment.NewLine, string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0}{1}", CommonFunction.GetUIMessage("NUMBER_OF_LINES"), int_3)), string_0, MessageBoxIcon.Information);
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

        [MemberNotNull(nameof(nestingTaskContext))]
        private void ResetTaskContext()
        {
            NestingTaskContext.Dispose(nestingTaskContext);
            nestingTaskContext = new NestingTaskContext();
            nestingTaskContext.NestingProgressChanged += OnNestingTaskContextNestingProgressChanged;
            nestingTaskContext.NestingCompleted += OnNestingTaskContextNestingCompleted;
            nestingTaskContext.NestingCancelled += OnNestingTaskContextNestingCancelled;
            nestingTaskContext.NestingErrorOccured += OnNestingTaskContextNestingErrorOccured;
            busyIndicator.OnCancel -= IbusyIndicator0OnCancel;
            busyIndicator.OnCancel += IbusyIndicator0OnCancel;
        }

        private void IbusyIndicator0OnCancel(object? sender, EventArgs e)
        {
            nestingTaskContext?.CancelTask();
        }

        private async Task StartConversion()
        {
            List<IDrawObject> list = SplitConvertible(CurrentCanvas.DataModel.SelectedObjects);
            if (list.IsNullOrEmpty())
            {
                await CurrentCanvas.ShowCommandMessage(string_3, string_0, MessageBoxIcon.Information).ConfigureAwait(true);
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            else
            {
                StartConversion(list);
            }
        }

        private void StartConversion(List<IDrawObject> drawObjects)
        {
            busyIndicator.IsBusy = true;
            nestingTaskContext.ReportProgress(0.0, string_1, string_0);
            nestingTaskContext.StartNestingTaskAsync(async () =>
            {
                CountShapesByType(drawObjects);
                nodeCount = CountNodes(drawObjects);
                contourCount = ConvertSelection(drawObjects);
                await ConfirmConversion().ConfigureAwait(true);
            });
        }

        private async Task ConfirmConversion()
        {
            HideBusy();
            CurrentCanvas.EnableMouseMove();
            ConvertToArcsInputParam input = new() { NodesCount = nodeCount, ContoursCount = contourCount, Tolerance = double_0 };
            FillShapeCounts(input);
            IsCancellationRequested(nestingTaskContext);
            bool apply = await CommonCanvas.Dispatcher.InvokeAsync(async () =>
            {
                if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.ConvertToArcs, input, useApplyButton: true).ConfigureAwait(true))
                {
                    ClearResults();
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return false;
                }
                IsCancellationRequested(nestingTaskContext);
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                double_0 = input.Tolerance;
                CurrentCanvas.ConfigurationSettings.ConvertToArcsTolerance = input.Tolerance;
                Configuration.Save(CurrentCanvas.ConfigurationSettings);
                Configuration.ReadAndUpdateLastJobConfig();
                CurrentCanvas.DisableMouseMove();
                busyIndicator.IsBusy = true;
                return true;
            }).ConfigureAwait(true);
            if (apply)
            {
                nestingTaskContext.ReportProgress(0.0, string_1, string_0);
                ShowBusy();
                ConvertToArcs();
            }
        }

        private int CountNodes(List<IDrawObject> drawObjects)
        {
            int num = 0;
            foreach (IDrawObject item in drawObjects)
            {
                IsCancellationRequested(nestingTaskContext);
                switch (item.ObjectType)
                {
                    case CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        num += item.ShapeParam.Points.Length - 1;
                        break;
                    case CommonEnums.EShape.Spline:
                        num += ((SplineParameter)item.ShapeParam).SplinePoints.Count;
                        break;
                    case CommonEnums.EShape.Line:
                    case CommonEnums.EShape.Arc:
                    case CommonEnums.EShape.Curve:
                        num++;
                        break;
                    case CommonEnums.EShape.PolyLine:
                        num += ((PolyLineParameter)item.ShapeParam).PolylinePoints.Count - 1;
                        break;
                    case CommonEnums.EShape.Circle:
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.Ellipse:
                    case CommonEnums.EShape.Polygon:
                        break;
                }
            }
            return num;
        }

        private int ConvertSelection(List<IDrawObject> drawObjects)
        {
            List<IDrawObject> list = ExplodeToSegments(drawObjects);
            drawObjects.Clear();
            Dictionary<CommonEnums.EOperationMode, List<IDrawObject>> source = GroupByOperationMode(list);
            list.Clear();
            List<List<IDrawObject>>? otherDrawObjects = [];
            List<List<IDrawObject>>? thirdDrawObjects = [];
            List<List<IDrawObject>>? fourthDrawObjects = [];
            dictionary_0 = [];
            _ = Parallel.ForEach(source, keyValuePair_0 =>
            {
                IsCancellationRequested(nestingTaskContext);
                if (!keyValuePair_0.Value.IsNullOrEmpty())
                {
                    List<QuadrantDrawingObject>? quadrantDrawingObjects = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.GetContour, keyValuePair_0.Value);
                    QuadrantMatrix? quadrantMatrix_ = QuadrantMatrixHelper.DistributeDrawingObjects(quadrantDrawingObjects);
                    if (quadrantMatrix_ is null)
                    {
                        return;
                    }

                    List<List<IDrawObject>>? contours = ContourChainBuilder.GetContours(keepOpenChains: true, double_1, quadrantMatrix_, nestingTaskContext.CancellationToken);
                    switch (keyValuePair_0.Key)
                    {
                        case CommonEnums.EOperationMode.Cutting:
                            otherDrawObjects = contours;
                            break;
                        case CommonEnums.EOperationMode.Marking:
                            fourthDrawObjects = contours;
                            break;
                        case CommonEnums.EOperationMode.OpenShape:
                            thirdDrawObjects = contours;
                            break;
                        case CommonEnums.EOperationMode.Loop:
                        case CommonEnums.EOperationMode.MicroJoint:
                        case CommonEnums.EOperationMode.CommonCutConsider:
                        case CommonEnums.EOperationMode.CommoncutIgnore:
                        default:
                            break;
                    }
                }
            });
            IsCancellationRequested(nestingTaskContext);
            int num = 0;
            if (!otherDrawObjects.IsNullOrEmpty())
            {
                num += otherDrawObjects.Count;
                dictionary_0.Add(CommonEnums.EOperationMode.Cutting, otherDrawObjects);
            }
            if (!thirdDrawObjects.IsNullOrEmpty())
            {
                num += thirdDrawObjects.Count;
                dictionary_0.Add(CommonEnums.EOperationMode.OpenShape, thirdDrawObjects);
            }
            if (!fourthDrawObjects.IsNullOrEmpty())
            {
                num += fourthDrawObjects.Count;
                dictionary_0.Add(CommonEnums.EOperationMode.Marking, fourthDrawObjects);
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
            int_7 = CountConvertedContours();
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            DateTime now = DateTime.Now;
            _ = Task.Factory.StartNew(() =>
            {
                bool_3 = true;
                while (bool_3)
                {
                    if (HasElapsed(now, int_5))
                    {
                        nestingTaskContext.ReportProgressUsingDispatcher(int_6 * 100 / int_7, string_2, string_0);
                        now = DateTime.Now;
                    }
                    Thread.Sleep(100);
                }
            }, CancellationToken.None, TaskCreationOptions.None, TaskScheduler.Default);
            _ = Parallel.ForEach(dictionary_0, keyValuePair_0 =>
            {
                ConvertToArcs(keyValuePair_0.Key, keyValuePair_0.Value);
            });
            IsCancellationRequested(nestingTaskContext);
            bool_3 = false;
            dictionary_0 = null;
            CurrentCanvas.DataModel.DeleteSelectedObjects();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list_0);
            foreach (IDrawObject item in list_0)
            {
                IsCancellationRequested(nestingTaskContext);
                switch (item.ObjectType)
                {
                    case CommonEnums.EShape.PolyLine:
                        int_3 += ((PolyLineParameter)item.ShapeParam).PolylinePoints.Count - 1;
                        break;
                    case CommonEnums.EShape.Line:
                        int_3++;
                        break;
                    case CommonEnums.EShape.Arc:
                        int_4++;
                        break;
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or
                        CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
            }
            int_2 = CountNodes(list_0);
            list_0 = null;
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void ConvertToArcs(CommonEnums.EOperationMode eOperationMode, List<List<IDrawObject>> list_1)
        {
            _ = Parallel.ForEach(list_1, list_2 =>
            {
                IsCancellationRequested(nestingTaskContext);
                ConvertToArcs(eOperationMode, list_2);
                lock (object_1)
                {
                    int_6++;
                }
            });
        }

        private void ConvertToArcs(CommonEnums.EOperationMode mode, List<IDrawObject> drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return;
            }
            UnitPoint item = UnitPoint.Empty;
            List<UnitPoint> list = [];
            List<IDrawObject> otherDrawObjects = [];
            drawObjects = SortConnected(drawObjects);
            int num;
            for (num = 0; num < drawObjects.Count; num++)
            {
                IsCancellationRequested(nestingTaskContext);
                IDrawObject drawObject = drawObjects[num];
                if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!item.IsEmpty)
                    {
                        list.Add(item);
                    }
                    List<IDrawObject> thirdDrawObjects = ReducePoints(list);
                    if (!thirdDrawObjects.IsNullOrEmpty())
                    {
                        otherDrawObjects.AddRange(thirdDrawObjects);
                    }
                    ArcTool arcTool = ArcHelper.ConvertCurveToArc((CurveTool)drawObject);
                    arcTool.IsSelected = false;
                    otherDrawObjects.Add(arcTool);
                    item = UnitPoint.Empty;
                    list.Clear();
                }
                else
                {
                    List<UnitPoint> unitPoints = [.. drawObject.GetPolylinePoints(isAllPoints: true)];
                    if (list.IsNullOrEmpty())
                    {
                        list.AddRange(unitPoints);
                    }
                    else
                    {
                        item = unitPoints[^1];
                        unitPoints.RemoveAt(unitPoints.Count - 1);
                        list.AddRange(unitPoints);
                    }
                }
                drawObjects.RemoveAt(0);
                num--;
            }
            if (!list.IsNullOrEmpty())
            {
                if (!item.IsEmpty)
                {
                    list.Add(item);
                }
                List<IDrawObject> fourthDrawObjects = ReducePoints(list);
                if (!fourthDrawObjects.IsNullOrEmpty())
                {
                    otherDrawObjects.AddRange(fourthDrawObjects);
                }

                list.Clear();
            }
            if (otherDrawObjects.IsNullOrEmpty())
            {
                return;
            }
            otherDrawObjects = ArcFitter.MergeSegments(otherDrawObjects);
            foreach (IDrawObject otherDrawObject in otherDrawObjects)
            {
                otherDrawObject.IsSelected = false;
                otherDrawObject.OperationMode.Mode = mode;
            }
            lock (object_0)
            {
                (list_0 ?? throw new UnreachableException("list_0 has no value.")).AddRange(otherDrawObjects);
            }
        }

        private List<IDrawObject> ReducePoints(List<UnitPoint> unitPoints)
        {
            List<IDrawObject> list = [];
            if (unitPoints.IsNullOrEmpty())
            {
                return list;
            }
            List<UnitPoint> otherUnitPoints = DouglasPeucker.DouglasPeuckerReduction(unitPoints, double_0);
            if (otherUnitPoints.IsNullOrEmpty())
            {
                return list;
            }
            if (double_0 > 0.0)
            {
                list = ArcFitter.FitPoints(merge: false, otherUnitPoints);
            }
            else
            {
                for (int i = 0; i < otherUnitPoints.Count - 1; i++)
                {
                    IDrawObject item = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(otherUnitPoints[i], otherUnitPoints[i + 1], isGenerated: false));
                    list.Add(item);
                }
            }
            return list;
        }

        private int CountConvertedContours()
        {
            int num = 0;
            foreach (KeyValuePair<CommonEnums.EOperationMode, List<List<IDrawObject>>> item in dictionary_0 ?? throw new UnreachableException("dictionary_0 has no value."))
            {
                num += item.Value.Count;
            }
            return num;
        }

        private static Dictionary<CommonEnums.EOperationMode, List<IDrawObject>> GroupByOperationMode(List<IDrawObject> drawObjects)
        {
            IDrawObject[]? otherDrawObjects = new IDrawObject[drawObjects.Count];
            IDrawObject[]? thirdDrawObjects = new IDrawObject[drawObjects.Count];
            IDrawObject[]? fourthDrawObjects = new IDrawObject[drawObjects.Count];
            _ = Parallel.For(0, drawObjects.Count, int_0 =>
            {
                IDrawObject drawObject = drawObjects[int_0];
                switch (drawObject.OperationMode.Mode)
                {
                    case CommonEnums.EOperationMode.Cutting:
                        otherDrawObjects[int_0] = drawObject;
                        break;
                    case CommonEnums.EOperationMode.Marking:
                        fourthDrawObjects[int_0] = drawObject;
                        break;
                    case CommonEnums.EOperationMode.OpenShape:
                        thirdDrawObjects[int_0] = drawObject;
                        break;
                    case CommonEnums.EOperationMode.Loop:
                    case CommonEnums.EOperationMode.MicroJoint:
                    case CommonEnums.EOperationMode.CommonCutConsider:
                    case CommonEnums.EOperationMode.CommoncutIgnore:
                    default:
                        break;
                }
            });
            Dictionary<CommonEnums.EOperationMode, List<IDrawObject>> dictionary = new()
            {
                { CommonEnums.EOperationMode.Cutting, otherDrawObjects.ToList() }
            };
            otherDrawObjects = null;
            dictionary.Add(CommonEnums.EOperationMode.OpenShape, [.. thirdDrawObjects]);
            thirdDrawObjects = null;
            dictionary.Add(CommonEnums.EOperationMode.Marking, [.. fourthDrawObjects]);
            fourthDrawObjects = null;
            return dictionary;
        }

        private static List<IDrawObject> ExplodeToSegments(List<IDrawObject> drawingObjects)
        {
            List<IDrawObject> list = [];
            foreach (IDrawObject otherDrawObject in drawingObjects)
            {
                switch (otherDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc:
                        {
                            IDrawObject item = ArcHelper.ConvertArcToCurve(otherDrawObject as ArcTool);
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.Arc3:
                        {
                            ArcTool arc = ArcTool.GetArc(((Arc3Tool)otherDrawObject).Arc3Param.GetArcParameter());
                            IDrawObject item = ArcHelper.ConvertArcToCurve(arc);
                            list.Add(item);
                            continue;
                        }
                    case CommonEnums.EShape.JoinTool:
                        {
                            List<IDrawObject> drawObjects = ExplodeToSegments(((JointToolParameter)otherDrawObject.ShapeParam).DrawingObjects);
                            if (!drawObjects.IsNullOrEmpty())
                            {
                                list.AddRange(drawObjects);
                            }
                            continue;
                        }
                    case CommonEnums.EShape.Line:
                    case CommonEnums.EShape.Circle:
                    case CommonEnums.EShape.Rectangle:
                    case CommonEnums.EShape.Ellipse:
                    case CommonEnums.EShape.PolyLine:
                    case CommonEnums.EShape.Polygon:
                    case CommonEnums.EShape.Curve:
                    case CommonEnums.EShape.Spline:
                        list.Add(otherDrawObject);
                        continue;
                    case CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                        CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or
                        CommonEnums.EShape.Image or CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
                UnitPoint[] polylinePoints = otherDrawObject.GetPolylinePoints(isAllPoints: true);
                if (polylinePoints.Length > 0)
                {
                    if (polylinePoints[0] == polylinePoints[^1])
                    {
                        List<UnitPoint> unitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                        unitPoints.Add(polylinePoints[0]);
                        polylinePoints = [.. unitPoints];
                    }
                    else
                    {
                        polylinePoints = [.. polylinePoints.Distinct()];
                    }
                    List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints);
                    lines.ForEach(drawObject =>
                    {
                        drawObject.OperationMode = otherDrawObject.OperationMode;
                    });
                    list.AddRange(lines);
                }
            }
            return list;
        }

        private List<IDrawObject> SortConnected(List<IDrawObject> drawObjects)
        {
            if (drawObjects.Count <= 1)
            {
                return drawObjects;
            }
            IDrawObject drawObject = drawObjects[0];
            StartPointEndPointPair startPointEndPointPair = ShapeHelper.GetStartPointEndPointPair(drawObject)
                ?? throw new InvalidOperationException();
            List<IDrawObject> list = [drawObject];
            drawObjects.RemoveAt(0);
            while (drawObjects.Count > 0)
            {
                IDrawObject otherDrawObject = drawObjects[0];
                StartPointEndPointPair startPointEndPointPair2 = ShapeHelper.GetStartPointEndPointPair(otherDrawObject)
                    ?? throw new InvalidOperationException();
                if (startPointEndPointPair.EndPoint.IsConnected(startPointEndPointPair2.StartPoint, double_1))
                {
                    list.Add(otherDrawObject);
                    startPointEndPointPair.EndPoint = startPointEndPointPair2.EndPoint;
                }
                else if (startPointEndPointPair.StartPoint.IsConnected(startPointEndPointPair2.EndPoint, double_1))
                {
                    list.Insert(0, otherDrawObject);
                    startPointEndPointPair.StartPoint = startPointEndPointPair2.StartPoint;
                }
                else if (startPointEndPointPair.StartPoint.IsConnected(startPointEndPointPair2.StartPoint, double_1))
                {
                    otherDrawObject.ShapeParam.ChangeParameterOrder();
                    list.Insert(0, otherDrawObject);
                    startPointEndPointPair.StartPoint = startPointEndPointPair2.EndPoint;
                }
                else
                {
                    otherDrawObject.ShapeParam.ChangeParameterOrder();
                    list.Add(otherDrawObject);
                    startPointEndPointPair.EndPoint = startPointEndPointPair2.StartPoint;
                }
                drawObjects.RemoveAt(0);
            }
            return list;
        }

        private List<IDrawObject> SplitConvertible(IEnumerable<IDrawObject> selectedObjects)
        {
            List<IDrawObject> list = [];
            List<IDrawObject> drawObjects = [];
            foreach (IDrawObject item in selectedObjects)
            {
                if (!IsConvertible(item))
                {
                    drawObjects.Add(item);
                }
                else
                {
                    list.Add(item);
                }
            }
            foreach (IDrawObject drawObject in drawObjects)
            {
                CurrentCanvas.DataModel.RemoveFromSelectedObjectList(drawObject);
            }
            return list;
        }

        private static bool IsConvertible(IDrawObject drawObject)
        {
            return drawObject.ObjectType switch
            {
                CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.MText or CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Image => false,
                CommonEnums.EShape.Line
                    or CommonEnums.EShape.Arc
                    or CommonEnums.EShape.PolyLine
                    or CommonEnums.EShape.ClosedShape
                    or CommonEnums.EShape.LeadInLeadOut
                    or CommonEnums.EShape.CAMShape
                    or CommonEnums.EShape.CuttingTool
                    or CommonEnums.EShape.Arc2
                    or CommonEnums.EShape.Arc3
                    or CommonEnums.EShape.BezierCurve
                    or CommonEnums.EShape.PolyBezierCurve
                    or CommonEnums.EShape.Curve
                    or CommonEnums.EShape.Spline
                    or CommonEnums.EShape.RectangleUsingHeightWidth
                    or CommonEnums.EShape.RectangleUsingStartPointEndPoint
                    or CommonEnums.EShape.LineUsingInputDialog
                    or CommonEnums.EShape.CircleUsingInputDialog
                    or CommonEnums.EShape.PolygonUsingInputDialog
                    or CommonEnums.EShape.EllipseUsingInputDialog
                    or CommonEnums.EShape.Point
                    or CommonEnums.EShape.Oval
                    or CommonEnums.EShape.RadiusSlot
                    or CommonEnums.EShape.CommonCutGuide
                    or CommonEnums.EShape.CommonCutLeadGuide
                    or CommonEnums.EShape.CommonCutLeadDirectionGuide
                    or CommonEnums.EShape.JoinTool
                    or CommonEnums.EShape.Square
                    or CommonEnums.EShape.EquilateralTriangle
                    or CommonEnums.EShape.Triangle
                    or CommonEnums.EShape.IrregularShape
                    or CommonEnums.EShape.TextMark => true,
                _ => true,
            };
        }

        private void ClearResults()
        {
            list_0 = null;
            dictionary_0 = null;
        }

        private void HideBusy()
        {
            CommonCanvas.Dispatcher.EnsureUIThread(() =>
            {
                busyIndicator.IsBusy = false;
            });
        }

        private void ShowBusy()
        {
            CommonCanvas.Dispatcher.EnsureUIThread(() =>
            {
                busyIndicator.IsBusy = true;
            });
        }

        private static void ShowMessageLater(string string_4)
        {
            CommonCanvas.Dispatcher.Post(() =>
            {
                _ = Common.ShowMessage(string_4);
            });
        }

        private static bool HasElapsed(DateTime now, int int_8)
        {
            return (DateTime.Now - now).TotalMilliseconds > int_8;
        }

        private void CountShapesByType(List<IDrawObject> drawObjects)
        {
            dictionary_1 = [];
            foreach (IDrawObject item in drawObjects)
            {
                try
                {
                    CommonEnums.EShape key = (item.ObjectType is CommonEnums.EShape.Arc or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Arc2) ? CommonEnums.EShape.Arc : item.ObjectType;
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

        private void FillShapeCounts(ConvertToArcsInputParam convertToArcsInputParam)
        {
            Dictionary<CommonEnums.EShape, int> shapeCounts = dictionary_1 ?? throw new UnreachableException("dictionary_1 has no value.");
            convertToArcsInputParam.LinesCount = shapeCounts.TryGetValue(CommonEnums.EShape.Line, out int value) ? value : 0;
            convertToArcsInputParam.ArcCount = shapeCounts.TryGetValue(CommonEnums.EShape.Arc, out int value1) ? value1 : 0;
            convertToArcsInputParam.PolyLinesCount = shapeCounts.TryGetValue(CommonEnums.EShape.PolyLine, out int value2) ? value2 : 0;
            convertToArcsInputParam.SplineCount = shapeCounts.TryGetValue(CommonEnums.EShape.Spline, out int value3) ? value3 : 0;
            convertToArcsInputParam.TotalVectorNumber = convertToArcsInputParam.LinesCount + convertToArcsInputParam.ArcCount + convertToArcsInputParam.PolyLinesCount + convertToArcsInputParam.SplineCount;
        }

        public void Dispose()
        {
            NestingTaskContext.Dispose(nestingTaskContext);
        }
    }
}
