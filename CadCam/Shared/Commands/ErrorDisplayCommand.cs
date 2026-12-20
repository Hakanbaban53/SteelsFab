using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.Rendering;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class ErrorDisplayCommand : BaseCommand
    {
        [CompilerGenerated]
        private sealed class Class1967
        {
            private sealed class Class1968
            {
                public Class1967 class1967_0;

                public CadCanvas cadCanvas;

                public void method_0()
                {
                    ShapeHelper.CheckForCloseShape(ref cadCanvas, class1967_0.errorDisplayCommand_0.double_3);
                }
            }

            public bool bool_0;

            public ErrorDisplayCommand errorDisplayCommand_0;

            public void method_0()
            {
                bool_0 = errorDisplayCommand_0.method_8(errorDisplayCommand_0.CurrentCanvas, errorDisplayCommand_0.double_3);
                if (bool_0)
                {
                    CadCanvas cadCanvas = errorDisplayCommand_0.CurrentCanvas as CadCanvas;
                    errorDisplayCommand_0.CurrentCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        ShapeHelper.CheckForCloseShape(ref cadCanvas, errorDisplayCommand_0.double_3);
                    });
                }
                else
                {
                    errorDisplayCommand_0.CurrentCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        Common.ShowMessage(CommonFunction.GetUIMessage("ERROR_SIZE_IS_BIGGER_THAN_GIVEN_TOLERANCE") + Environment.NewLine + CommonFunction.GetUIMessage("PLEASE_INCREASE_TOLERANCE_VALUE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    });
                }
                errorDisplayCommand_0.CurrentCanvas.Dispatcher.EnsureUIThread(() =>
                {
                    errorDisplayCommand_0.busyIndicator_0.IsBusy = false;
                    errorDisplayCommand_0.CurrentCanvas.DoInvalidate();
                    errorDisplayCommand_0.CurrentCanvas.SetCommand(new SelectCommand());
                });
            }
        }

        [CompilerGenerated]
        private sealed class Class1969
        {
            public List<ErrorTool> list_0;

            public ErrorDisplayCommand errorDisplayCommand_0;

            public ICanvas icanvas_0;

            public void method_0()
            {
                if (list_0.Count == 0)
                {
                    CadCanvas wpfcadCanvas_ = errorDisplayCommand_0.CurrentCanvas as CadCanvas;
                    ShapeHelper.CheckForCloseShape(ref wpfcadCanvas_, errorDisplayCommand_0.double_3);
                    return;
                }
                icanvas_0.DataModel.DeselectedAllShapes();
                int num = icanvas_0.DataModel.BackgroundLayer.Objects.Count();
                list_0.ForEach(icanvas_0.DataModel.BackgroundLayer.AddObject);
                list_0.ForEach(icanvas_0.DataModel.RemoveFromSelectedObjectList);
                for (int i = num; i < icanvas_0.DataModel.BackgroundLayer.Objects.Count(); i++)
                {
                    icanvas_0.DataModel.BackgroundLayer.Objects.ElementAt(i).IsSelected = false;
                }
                errorDisplayCommand_0.CurrentCanvas.Dispatcher.EnsureUIThread(() =>
                {
                    Common.ShowMessage(errorDisplayCommand_0.string_9, errorDisplayCommand_0.string_1, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                });
            }
        }

        [CompilerGenerated]
        private sealed class Class1970
        {
            private sealed class Class1971
            {

                public Class1969 class1969_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1 == idrawObject_0;
                }
            }

            public Class1969 class1969_0;

            public ErrorTool errorTool_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                Class1969 class1969_0 = this.class1969_0;
                return errorTool_0.ErrorParam.ShapesToCheckError.Exists((IDrawObject drawObject) => drawObject == idrawObject_0);
            }
        }

        [CompilerGenerated]
        private sealed class Class1984
        {
            private sealed class Class1985
            {
                public Class1984 class1984_0;

                public ErrorTool errorTool_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return smethod_1(idrawObject_0.Id, errorTool_0.ErrorParam.ShapeIds[0]);
                }
            }

            private sealed class Class1986
            {
                public Class1984 class1984_0;

                public ContourErrorTool errorToolV7_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return smethod_1(idrawObject_0.Id, errorToolV7_0.ErrorParameter.ErrorDrawingObjects[0].Id);
                }
            }

            public List<IDrawObject> list_0;

            public float float_0;

            public List<IDrawObject> list_1;

            public void method_0(IDrawObject idrawObject_0)
            {
                IDrawObject drawObject = idrawObject_0.Clone();
                drawObject.Id = idrawObject_0.Id;
                drawObject.OperationMode = idrawObject_0.OperationMode;
                list_0.Add(drawObject);
            }

            public bool method_1(ErrorTool errorTool_0)
            {
                return !list_0.Any((IDrawObject idrawObject_0) => smethod_1(idrawObject_0.Id, errorTool_0.ErrorParam.ShapeIds[0]));
            }
        }

        private double double_0 = 0.1;

        private double double_1 = 0.01;

        private double double_2 = 0.01;

        private IBusyIndicator busyIndicator_0;

        private CommandEnums.ErrorDisplayCommandType errorDisplayCommandType_0;

        private double double_3;

        private string string_1 = CommonFunction.GetUIMessage("DETECT_ERROR");

        private string string_2 = CommonFunction.GetUIMessage("FIX_ERROR");

        private string string_3 = CommonFunction.GetUIMessage("DETECTING_OVERLAPPING");

        private string string_4 = CommonFunction.GetUIMessage("DETECTING_INTERSECTION");

        private string string_5 = CommonFunction.GetUIMessage("DETECTING_NOT_CONNECTED_POINTS");

        private string string_7 = CommonFunction.GetUIMessage("RESOLVEING_NOTCONNECTED_POINTS");

        private string string_8 = CommonFunction.GetUIMessage("RESOLVING_INTERSECTION");

        private string string_9 = CommonFunction.GetUIMessage("ERRORS_ARE_HILIGHTED_PLEASE_CORRECT_ERRORS");

        [CompilerGenerated]
        private NestingTaskContext nestingTaskContext_0;

        public NestingTaskContext ErrorDisplayTaskContext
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

        private void method_0()
        {
            if (ErrorDisplayTaskContext.CancellationToken.IsCancellationRequested)
            {
                ErrorDisplayTaskContext.CancellationToken.ThrowIfCancellationRequested();
            }
        }

        public ErrorDisplayCommand(IBusyIndicator busyIndicator_1, CommandEnums.ErrorDisplayCommandType errorDisplayCommandType_1, double double_4)
        {
            busyIndicator_0 = busyIndicator_1;
            errorDisplayCommandType_0 = errorDisplayCommandType_1;
            double_3 = double_4;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            busyIndicator_0.IsBusy = true;
            ErrorDisplayTaskContext.ReportProgress(0.0, null, null);
            if (errorDisplayCommandType_0 == CommandEnums.ErrorDisplayCommandType.Detect)
            {
                ErrorDisplayTaskContext.StartNestingTask(() =>
                {
                    method_1(CurrentCanvas);
                    CurrentCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        busyIndicator_0.IsBusy = false;
                        CurrentCanvas.DoInvalidate();
                        CurrentCanvas.SetCommand(new SelectCommand());
                    });
                });
                return;
            }
            bool bool_0 = false;
            ErrorDisplayTaskContext.StartNestingTask(() =>
            {
                bool_0 = method_8(CurrentCanvas, double_3);
                if (bool_0)
                {
                    CadCanvas cadCanvas = CurrentCanvas as CadCanvas;
                    CurrentCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        ShapeHelper.CheckForCloseShape(ref cadCanvas, double_3);
                    });
                }
                else
                {
                    CurrentCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        Common.ShowMessage(CommonFunction.GetUIMessage("ERROR_SIZE_IS_BIGGER_THAN_GIVEN_TOLERANCE") + Environment.NewLine + CommonFunction.GetUIMessage("PLEASE_INCREASE_TOLERANCE_VALUE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    });
                }
                CurrentCanvas.Dispatcher.EnsureUIThread(() =>
                {
                    busyIndicator_0.IsBusy = false;
                    CurrentCanvas.DoInvalidate();
                    CurrentCanvas.SetCommand(new SelectCommand());
                });
            });
        }

        private void method_1(ICanvas icanvas_0)
        {
            List<ErrorTool> list = icanvas_0.DataModel.BackgroundLayer.Objects.OfType<ErrorTool>().ToList();
            List<IDrawObject> list2 = icanvas_0.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => !idrawObject_0.IsSelected).ToList();
            for (int num = 0; num < list.Count; num++)
            {
                ErrorTool errorTool_0 = list[num];
                if (errorTool_0 != null && !errorTool_0.ErrorParam.ShapesToCheckError.IsNullOrEmpty())
                {
                    if (errorTool_0.ErrorParam.ShapesToCheckError.Exists((IDrawObject idrawObject_0) => idrawObject_0.IsSelected))
                    {
                        icanvas_0.DataModel.BackgroundLayer.DeleteObject(errorTool_0);
                    }
                    else if (!list2.Exists((IDrawObject idrawObject_0) => errorTool_0.ErrorParam.ShapesToCheckError.Exists((IDrawObject drawObject) => drawObject == idrawObject_0)))
                    {
                        icanvas_0.DataModel.BackgroundLayer.DeleteObject(errorTool_0);
                    }
                }
            }
            IEnumerable<IDrawObject> source = smethod_2(icanvas_0.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension, CommonEnums.eShape.Image));
            List<ErrorTool> list_0 = method_2(source.ToList());
            CurrentCanvas.Dispatcher.EnsureUIThread(() =>
            {
                if (list_0.Count == 0)
                {
                    CadCanvas wpfcadCanvas_ = CurrentCanvas as CadCanvas;
                    ShapeHelper.CheckForCloseShape(ref wpfcadCanvas_, double_3);
                }
                else
                {
                    icanvas_0.DataModel.DeselectedAllShapes();
                    int num2 = icanvas_0.DataModel.BackgroundLayer.Objects.Count();
                    list_0.ForEach(icanvas_0.DataModel.BackgroundLayer.AddObject);
                    list_0.ForEach(icanvas_0.DataModel.RemoveFromSelectedObjectList);
                    for (int i = num2; i < icanvas_0.DataModel.BackgroundLayer.Objects.Count(); i++)
                    {
                        icanvas_0.DataModel.BackgroundLayer.Objects.ElementAt(i).IsSelected = false;
                    }
                    CurrentCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        Common.ShowMessage(string_9, string_1, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                    });
                }
            });
        }

        private List<ErrorTool> method_2(List<IDrawObject> list_0)
        {
            double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
            List<ErrorTool> list = new();
            list_0 = ShapeHelper.ConvertShapesToLinesAndCurvesCAD(list_0);
            list.AddRange(method_7(list_0, double_2));
            list.AddRange(method_5(list_0, toleranceValue));
            list.AddRange(method_6(list_0, list, toleranceValue));
            list.AddRange(method_3(list_0, toleranceValue));
            return list;
        }

        private List<ErrorTool> method_3(IEnumerable<IDrawObject> ienumerable_0, double double_4)
        {
            List<IDrawObject> list = new(ienumerable_0);
            list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list, double_4);
            List<CloseShapeTool> list2 = method_4(closedShapes);
            List<ErrorTool> list3 = new();
            foreach (CloseShapeTool item in list2)
            {
                ErrorParameter errorParameter_ = new(item.CloseShapeParam.DrawingObjects, item.CloseShapeParam.DrawingObjects);
                list3.Add(new ErrorTool(errorParameter_, ErrorToolType.MultipleParent));
            }
            return list3;
        }

        private List<CloseShapeTool> method_4(List<CloseShapeTool> list_0)
        {
            List<CloseShapeTool> list = list_0.OrderBy((CloseShapeTool closeShapeTool2) => closeShapeTool2.Area()).ToList();
            for (int num = 0; num < list.Count; num++)
            {
                CloseShapeTool closeShapeTool_ = list[num];
                for (int num2 = num + 1; num2 < list.Count; num2++)
                {
                    CloseShapeTool closeShapeTool = list[num2];
                    closeShapeTool.IsIntersectWithAndSetParent(closeShapeTool_);
                }
            }
            return list.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.mlstParentObjects.Count > 1).ToList();
        }

        private static bool smethod_1(string string_10, string string_11)
        {
            return string.Equals(string_10, string_11, StringComparison.InvariantCulture);
        }

        private static IEnumerable<IDrawObject> smethod_2(IEnumerable<IDrawObject> ienumerable_0)
        {
            return ienumerable_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting && idrawObject_0.ObjectType != CommonEnums.eShape.ErrorTool && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension && idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Remnant);
        }

        private List<ErrorTool> method_5(IEnumerable<IDrawObject> ienumerable_0, double double_4)
        {
            List<IDrawObject> list = ShapeHelper.ConvertShapesToLinesAndCurvesCAD(ienumerable_0.ToList());
            int num = Enumerable.Count(list);
            new List<UnitPoint>();
            List<ErrorTool> list2 = new();
            for (int i = 0; i < num; i++)
            {
                method_0();
                ErrorDisplayTaskContext.ReportProgress((i + 1) * 100 / num, string_4, string_1);
                IDrawObject idrawObject_ = list[i];
                List<ErrorTool> list3 = smethod_4(idrawObject_, list, double_4);
                foreach (ErrorTool item in list3)
                {
                    if (smethod_3(list2, item))
                    {
                        list2.Add(item);
                    }
                }
            }
            return list2;
        }

        private static bool smethod_3(List<ErrorTool> list_0, ErrorTool errorTool_0)
        {
            if (list_0.Count == 0)
            {
                return true;
            }
            bool flag = true;
            List<ErrorTool> list = list_0.ToList();
            for (int i = 0; i < errorTool_0.ErrorParam.ShapeIds.Count; i++)
            {
                string string_0 = errorTool_0.ErrorParam.ShapeIds[i];
                list = list.Where((ErrorTool errorTool) => errorTool.ErrorParam.ShapeIds.Contains(string_0)).ToList();
                if (list.Count <= 0)
                {
                    flag = false;
                    break;
                }
            }
            return !flag;
        }

        private static List<ErrorTool> smethod_4(IDrawObject idrawObject_0, IEnumerable<IDrawObject> ienumerable_0, double double_4)
        {
            List<IDrawObject> list = ienumerable_0.ToList();
            int num = Enumerable.Count(list);
            List<ErrorParameter> list2 = new();
            for (int i = 0; i < num; i++)
            {
                List<UnitPoint> list3 = new();
                IDrawObject drawObject = list[i];
                if (smethod_1(idrawObject_0.Id, drawObject.Id))
                {
                    continue;
                }
                double double_5 = 0.0;
                double double_6 = 0.0;
                double double_7 = 0.0;
                double double_8 = 0.0;
                if (idrawObject_0 is CircleTool)
                {
                    CircleParameter circleParam = (idrawObject_0 as CircleTool).CircleParam;
                    if (drawObject is CircleTool)
                    {
                        CircleParameter circleParam2 = (drawObject as CircleTool).CircleParam;
                        int num2 = CircleHelper.CircleCirlceIntersection(circleParam.CenterPoint.XWhole, circleParam.CenterPoint.YWhole, circleParam.Radius, circleParam2.CenterPoint.XWhole, circleParam2.CenterPoint.YWhole, circleParam2.Radius, ref double_5, ref double_6, ref double_7, ref double_8);
                        if (num2 == 0)
                        {
                            continue;
                        }
                        smethod_5(list3, idrawObject_0, drawObject, new UnitPoint(double_5, double_6), double_4);
                        if (num2 == 2)
                        {
                            smethod_5(list3, idrawObject_0, drawObject, new UnitPoint(double_7, double_8), double_4);
                        }
                    }
                    else if (drawObject is LineTool)
                    {
                        LineParameter lineParam = (drawObject as LineTool).LineParam;
                        UnitPoint iP = UnitPoint.Empty;
                        UnitPoint iP2 = UnitPoint.Empty;
                        UnitPoint ciP = UnitPoint.Empty;
                        UnitPoint ciP2 = UnitPoint.Empty;
                        int num3 = IntersectionHelper.CircleLineIntersection(circleParam, lineParam, ref iP, ref iP2, ref ciP, ref ciP2);
                        if (num3 == 0)
                        {
                            continue;
                        }
                        smethod_5(list3, idrawObject_0, drawObject, iP, double_4);
                        if (num3 == 2)
                        {
                            smethod_5(list3, idrawObject_0, drawObject, new UnitPoint(iP2), double_4);
                        }
                    }
                    else if (drawObject is CurveTool)
                    {
                        CurveParameter curveParam = (drawObject as CurveTool).CurveParam;
                        UnitPoint iP3 = UnitPoint.Empty;
                        UnitPoint iP4 = UnitPoint.Empty;
                        int num4 = IntersectionHelper.CurveCircleIntersection(curveParam, circleParam, double_4, ref iP3, ref iP4);
                        if (num4 == 0)
                        {
                            continue;
                        }
                        smethod_5(list3, idrawObject_0, drawObject, iP3, double_4);
                        if (num4 == 2)
                        {
                            smethod_5(list3, idrawObject_0, drawObject, iP4, double_4);
                        }
                    }
                }
                else if (idrawObject_0 is CurveTool)
                {
                    CurveParameter curveParam2 = (idrawObject_0 as CurveTool).CurveParam;
                    if (drawObject is CircleTool)
                    {
                        CircleParameter circleParam3 = (drawObject as CircleTool).CircleParam;
                        UnitPoint iP5 = UnitPoint.Empty;
                        UnitPoint iP6 = UnitPoint.Empty;
                        int num5 = IntersectionHelper.CurveCircleIntersection(curveParam2, circleParam3, double_4, ref iP5, ref iP6);
                        if (num5 == 0)
                        {
                            continue;
                        }
                        smethod_5(list3, idrawObject_0, drawObject, iP5, double_4);
                        if (num5 == 2)
                        {
                            smethod_5(list3, idrawObject_0, drawObject, iP6, double_4);
                        }
                    }
                    else if (drawObject is LineTool)
                    {
                        LineParameter lineParam2 = (drawObject as LineTool).LineParam;
                        UnitPoint iP7 = UnitPoint.Empty;
                        UnitPoint iP8 = UnitPoint.Empty;
                        int num6 = IntersectionHelper.CurveLineIntersection(curveParam2, lineParam2, double_4, ref iP7, ref iP8);
                        if (num6 == 0)
                        {
                            continue;
                        }
                        smethod_5(list3, idrawObject_0, drawObject, iP7, double_4);
                        if (num6 == 2)
                        {
                            smethod_5(list3, idrawObject_0, drawObject, iP8, double_4);
                        }
                    }
                    else if (drawObject is CurveTool)
                    {
                        CurveParameter curveParam3 = (drawObject as CurveTool).CurveParam;
                        UnitPoint iP9 = UnitPoint.Empty;
                        UnitPoint iP10 = UnitPoint.Empty;
                        int num7 = IntersectionHelper.CurveCurveIntersection(curveParam2, curveParam3, double_4, ref iP9, ref iP10);
                        if (num7 == 0)
                        {
                            continue;
                        }
                        smethod_5(list3, idrawObject_0, drawObject, iP9, double_4);
                        if (num7 == 2)
                        {
                            smethod_5(list3, idrawObject_0, drawObject, iP10, double_4);
                        }
                    }
                }
                else if (idrawObject_0 is LineTool)
                {
                    LineParameter lineParam3 = (idrawObject_0 as LineTool).LineParam;
                    if (drawObject is CircleTool)
                    {
                        CircleParameter circleParam4 = (drawObject as CircleTool).CircleParam;
                        UnitPoint iP11 = UnitPoint.Empty;
                        UnitPoint iP12 = UnitPoint.Empty;
                        UnitPoint ciP3 = UnitPoint.Empty;
                        UnitPoint ciP4 = UnitPoint.Empty;
                        int num8 = IntersectionHelper.CircleLineIntersection(circleParam4, lineParam3, ref iP11, ref iP12, ref ciP3, ref ciP4);
                        if (num8 == 0)
                        {
                            continue;
                        }
                        smethod_5(list3, idrawObject_0, drawObject, iP11, double_4);
                        if (num8 == 2)
                        {
                            smethod_5(list3, idrawObject_0, drawObject, iP12, double_4);
                        }
                    }
                    else if (drawObject is LineTool)
                    {
                        LineParameter lineParam4 = (drawObject as LineTool).LineParam;
                        UnitPoint iP13 = UnitPoint.Empty;
                        if (IntersectionHelper.LineLineIntersection(lineParam3, lineParam4, double_4, ref iP13) == 0)
                        {
                            continue;
                        }
                        smethod_5(list3, idrawObject_0, drawObject, iP13, double_4);
                    }
                    else if (drawObject is CurveTool)
                    {
                        CurveParameter curveParam4 = (drawObject as CurveTool).CurveParam;
                        UnitPoint iP14 = UnitPoint.Empty;
                        UnitPoint iP15 = UnitPoint.Empty;
                        int num9 = IntersectionHelper.CurveLineIntersection(curveParam4, lineParam3, double_4, ref iP14, ref iP15);
                        if (num9 == 0)
                        {
                            continue;
                        }
                        smethod_5(list3, idrawObject_0, drawObject, iP14, double_4);
                        if (num9 == 2)
                        {
                            smethod_5(list3, idrawObject_0, drawObject, iP15, double_4);
                        }
                    }
                }
                if (list3.Count <= 0)
                {
                    continue;
                }
                List<string> list4 = new();
                list4.Add(idrawObject_0.Id);
                list4.Add(drawObject.Id);
                List<IDrawObject> list5 = new();
                for (int j = 0; j < list3.Count; j++)
                {
                    IEnumerable<IDrawObject> source = smethod_8(list3[j]);
                    CAMShapeTool cAMShapeTool = smethod_18(ErrorToolType.Intersection, source.ToList());
                    if (cAMShapeTool != null)
                    {
                        list5.Add(cAMShapeTool);
                    }
                }
                List<IDrawObject> list6 = new();
                list6.Add(idrawObject_0);
                list6.Add(drawObject);
                List<IDrawObject> shapesToCheck = list6;
                ErrorParameter item = new(list5, shapesToCheck);
                list2.Add(item);
            }
            List<ErrorTool> list_0 = new();
            list2.ForEach((ErrorParameter p) =>
            {
                list_0.Add(new ErrorTool(p, ErrorToolType.Intersection));
            });
            return list_0;
        }

        private static void smethod_5(List<UnitPoint> list_0, IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_1, double double_4)
        {
            if (smethod_6(idrawObject_0, idrawObject_1, unitPoint_1, double_4))
            {
                list_0.Add(unitPoint_1);
            }
        }

        private static bool smethod_6(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_1, double double_4)
        {
            if (unitPoint_1.IsNaN)
            {
                return false;
            }
            if (!idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_1, double_4) && !idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_1, double_4) && !idrawObject_1.ShapeParam.Points.First().IsConnected(unitPoint_1, double_4))
            {
                return !idrawObject_1.ShapeParam.Points.Last().IsConnected(unitPoint_1, double_4);
            }
            return false;
        }

        private List<ErrorTool> method_6(IEnumerable<IDrawObject> ienumerable_0, List<ErrorTool> list_0, double double_4)
        {
            List<ErrorTool> list = new();
            List<ErrorTool> source = list_0.Where((ErrorTool errorTool_0) => errorTool_0.ErrorType == ErrorToolType.Intersection).ToList();
            int num = ienumerable_0.Count();
            int num2 = 0;
            foreach (IDrawObject idrawObject_0 in ienumerable_0)
            {
                num2++;
                method_0();
                ErrorDisplayTaskContext.ReportProgress(num2 * 100 / num, string_5, string_1);
                if (idrawObject_0.IsCloseShape)
                {
                    continue;
                }
                List<UnitPoint> list2 = new();
                UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
                list2.Add(polylinePoints.First());
                list2.Add(polylinePoints.Last());
                List<UnitPoint> list3 = new();
                foreach (IDrawObject item3 in ienumerable_0.Where((IDrawObject drawObject) => !smethod_1(drawObject.Id, idrawObject_0.Id)))
                {
                    if (!item3.IsCloseShape)
                    {
                        UnitPoint[] polylinePoints2 = item3.GetPolylinePoints(isAllPoints: false);
                        list3.Add(polylinePoints2.First());
                        list3.Add(polylinePoints2.Last());
                    }
                }
                List<UnitPoint> list4 = new();
                using (List<UnitPoint>.Enumerator enumerator3 = list2.GetEnumerator())
                {
                    while (enumerator3.MoveNext())
                    {
                        Func<UnitPoint, bool> func = null;
                        UnitPoint unitPoint_0 = enumerator3.Current;
                        func = (UnitPoint unitPoint) => unitPoint.IsConnected(unitPoint_0, double_4);
                        if (!list3.Any(func))
                        {
                            list4.Add(unitPoint_0);
                        }
                    }
                }
                if (list4.Count <= 0)
                {
                    continue;
                }
                ErrorTool errorTool = source.Where((ErrorTool errorTool_0) => errorTool_0.ErrorParam.ShapeIds.Contains(idrawObject_0.Id)).FirstOrDefault();
                if (errorTool != null)
                {
                    List<CAMShapeTool> list5 = errorTool.ErrorParam.ShapesToDrawError.OfType<CAMShapeTool>().ToList();
                    if (!list5.IsNullOrEmpty())
                    {
                        for (int num3 = 0; num3 < list5.Count; num3++)
                        {
                            CAMShapeTool cAMShapeTool = list5[num3];
                            if (cAMShapeTool == null || cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.IsNullOrEmpty())
                            {
                                continue;
                            }
                            List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects;
                            List<IDrawObject> list_1 = new();
                            closedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
                            {
                                list_1.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList());
                            });
                            if (list_1.IsNullOrEmpty() || list_1.Count != 2)
                            {
                                continue;
                            }
                            LineTool lineTool = list_1[0] as LineTool;
                            LineTool lineTool2 = list_1[1] as LineTool;
                            UnitPoint unitPoint_1 = LineHelper.LinesIntersectPoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
                            int index = 0;
                            double num4 = PointHelper.Distance(list2[0], unitPoint_1);
                            for (int num5 = 1; num5 < list2.Count; num5++)
                            {
                                double num6 = PointHelper.Distance(list2[num5], unitPoint_1);
                                if (num4 > num6)
                                {
                                    index = num5;
                                    num4 = num6;
                                }
                            }
                            UnitPoint item = list2[index];
                            list4.Remove(item);
                        }
                    }
                }
                List<IDrawObject> list_2 = new();
                list4.ForEach((UnitPoint p) =>
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(p, ErrorToolDimension.GetToolLength()));
                    CAMShapeTool cAMShapeTool2 = smethod_18(ErrorToolType.NotConnectedPoint, new List<IDrawObject> { item2 });
                    if (cAMShapeTool2 != null)
                    {
                        list_2.Add(cAMShapeTool2);
                    }
                });
                ErrorParameter errorParameter_ = new(list_2, new List<IDrawObject> { idrawObject_0 });
                list.Add(new ErrorTool(errorParameter_, ErrorToolType.NotConnectedPoint));
            }
            return list;
        }

        private List<ErrorTool> method_7(IEnumerable<IDrawObject> ienumerable_0, double double_4)
        {
            List<IDrawObject> list = ienumerable_0.ToList();
            int num = Enumerable.Count(list);
            new List<UnitPoint>();
            List<ErrorTool> list2 = new();
            for (int i = 0; i < num; i++)
            {
                method_0();
                ErrorDisplayTaskContext.ReportProgress((i + 1) * 100 / num, string_3, string_1);
                IDrawObject idrawObject_ = list[i];
                List<ErrorTool> list3 = smethod_7(idrawObject_, list, double_4);
                foreach (ErrorTool item in list3)
                {
                    if (smethod_3(list2, item))
                    {
                        list2.Add(item);
                    }
                }
            }
            return list2;
        }

        private static List<ErrorTool> smethod_7(IDrawObject idrawObject_0, IEnumerable<IDrawObject> ienumerable_0, double double_4)
        {
            new List<UnitPoint>();
            double double_5 = double_4 * CommonConstants.MMScan;
            List<ErrorTool> list = new();
            List<IDrawObject> list2 = smethod_10(ienumerable_0.Where((IDrawObject drawObject3) => !smethod_1(drawObject3.Id, idrawObject_0.Id)));
            List<UnitPoint> list3 = idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList();
            UnitPoint item = list3.First();
            UnitPoint item2 = list3.Last();
            list3.Clear();
            list3.Add(item);
            list3.Add(item2);
            for (int num = 0; num < list3.Count; num++)
            {
                UnitPoint unitPoint = list3[num];
                bool flag = true;
                for (int num2 = 0; num2 < list2.Count; num2++)
                {
                    IDrawObject idrawObject_1 = list2[num2];
                    if (num == 0 && idrawObject_0.ObjectType == idrawObject_1.ObjectType && list3.All((UnitPoint unitPoint_0) => smethod_9(idrawObject_1, unitPoint_0, double_5)))
                    {
                        UnitPoint unitPoint2 = idrawObject_1.ShapeParam.Points.First();
                        UnitPoint unitPoint3 = idrawObject_1.ShapeParam.Points.Last();
                        UnitPoint unitPoint4 = list3.First();
                        UnitPoint unitPoint5 = list3.Last();
                        if ((unitPoint4.IsConnected(unitPoint2, double_4) && unitPoint4.IsConnected(unitPoint3, double_4)) || (unitPoint5.IsConnected(unitPoint2, double_4) && unitPoint5.IsConnected(unitPoint3, double_4)) || (unitPoint2.IsConnected(unitPoint4, double_4) && unitPoint2.IsConnected(unitPoint5, double_4)) || (unitPoint3.IsConnected(unitPoint4, double_4) && unitPoint3.IsConnected(unitPoint5, double_4)))
                        {
                            continue;
                        }
                        UnitPoint unitPoint6 = LineHelper.LineMidpointWhole(list3[0], list3[1]);
                        if (smethod_9(idrawObject_1, unitPoint6, double_5))
                        {
                            flag = false;
                            IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.PolygonUsingInputDialog, new PolygonParameter(unitPoint6, ErrorToolDimension.GetToolLength(), 3));
                            smethod_12(drawObject as PolygonTool);
                            CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromDrawObject(drawObject);
                            CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapeTool_);
                            cAMShapeTool.DrawingFillColor = "Red";
                            List<IDrawObject> list4 = new();
                            list4.Add(cAMShapeTool);
                            ErrorParameter errorParameter_ = new(list4, new List<IDrawObject> { idrawObject_0, idrawObject_1 });
                            list.Add(new ErrorTool(errorParameter_, ErrorToolType.Overlapping, bool_1: true));
                            break;
                        }
                    }
                    if (smethod_9(idrawObject_1, unitPoint, double_5))
                    {
                        UnitPoint[] polylinePoints = idrawObject_1.GetPolylinePoints(isAllPoints: false);
                        if (!polylinePoints.First().EqualsInPrecision(unitPoint, 1.0) && !polylinePoints.Last().EqualsInPrecision(unitPoint, 1.0) && polylinePoints.Any((UnitPoint unitPoint_0) => smethod_9(idrawObject_0, unitPoint_0, double_5)))
                        {
                            flag = false;
                            IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.PolygonUsingInputDialog, new PolygonParameter(unitPoint, ErrorToolDimension.GetToolLength(), 3));
                            smethod_12(drawObject2 as PolygonTool);
                            CloseShapeTool closeShapeTool_2 = CloseShapeTool.CreateCloseShapeFromDrawObject(drawObject2);
                            CAMShapeTool cAMShapeTool2 = CAMShapeTool.CreateCAMShape(closeShapeTool_2);
                            cAMShapeTool2.DrawingFillColor = "Red";
                            List<IDrawObject> list5 = new();
                            list5.Add(cAMShapeTool2);
                            ErrorParameter errorParameter_2 = new(list5, new List<IDrawObject> { idrawObject_0, idrawObject_1 });
                            list.Add(new ErrorTool(errorParameter_2, ErrorToolType.Overlapping));
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    break;
                }
            }
            return list;
        }

        private static IEnumerable<IDrawObject> smethod_8(UnitPoint unitPoint_1)
        {
            double toolLength = ErrorToolDimension.GetToolLength();
            UnitPoint p = unitPoint_1 - new UnitPoint(toolLength, toolLength);
            UnitPoint p2 = unitPoint_1 + new UnitPoint(toolLength, toolLength);
            UnitPoint p3 = unitPoint_1 + new UnitPoint(0.0 - toolLength, toolLength);
            UnitPoint p4 = unitPoint_1 + new UnitPoint(toolLength, 0.0 - toolLength);
            List<IDrawObject> list = new();
            list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2)));
            list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p3, p4)));
            return list;
        }

        private static bool smethod_9(IDrawObject idrawObject_0, UnitPoint unitPoint_1, double double_4)
        {
            bool result = false;
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    result = ArcHelper.IsPointOnCurve(idrawObject_0.ShapeParam as CurveParameter, unitPoint_1, double_4);
                    break;
                case CommonEnums.eShape.Line:
                    result = LineHelper.IsPointInLine(idrawObject_0.ShapeParam as LineParameter, unitPoint_1, double_4);
                    break;
                case CommonEnums.eShape.Circle:
                    {
                        CircleParameter circleParameter = idrawObject_0.ShapeParam as CircleParameter;
                        result = CircleHelper.IsPointInCircle(circleParameter.CenterPoint, circleParameter.Radius, unitPoint_1, double_4);
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    result = ArcHelper.IsPointOnArc(idrawObject_0.ShapeParam as ArcParameter, unitPoint_1, double_4);
                    break;
                case CommonEnums.eShape.Ellipse:
                    result = EllipseHelper.IsPointOnEllipse(idrawObject_0.ShapeParam as EllipseParameter, unitPoint_1, double_4);
                    break;
                case CommonEnums.eShape.PolyLine:
                    {
                        List<UnitPoint> polylinePoints = (idrawObject_0 as PolyLineTool).PolyLineParam.PolylinePoints;
                        for (int j = 0; j < polylinePoints.Count - 1; j++)
                        {
                            if (result = LineHelper.IsPointInLine(polylinePoints[j], polylinePoints[j + 1], unitPoint_1, double_4))
                            {
                                break;
                            }
                        }
                        break;
                    }
                case CommonEnums.eShape.Polygon:
                    {
                        List<UnitPoint> polygonPoints = (idrawObject_0 as PolygonTool).PolygonParam.PolygonPoints;
                        int num = polygonPoints.Count - 1;
                        for (int i = 0; i < num; i++)
                        {
                            if (result = LineHelper.IsPointInLine(polygonPoints[i], (i == num) ? polygonPoints[0] : polygonPoints[i + 1], unitPoint_1, double_4))
                            {
                                break;
                            }
                        }
                        break;
                    }
            }
            return result;
        }

        private static List<IDrawObject> smethod_10(IEnumerable<IDrawObject> ienumerable_0)
        {
            Dictionary<IDrawObject, double> source = ienumerable_0.ToDictionary((IDrawObject idrawObject_0) => idrawObject_0, smethod_11);
            return (from keyValuePair_0 in source
                    orderby keyValuePair_0.Value
                    select keyValuePair_0.Key).ToList();
        }

        private static double smethod_11(IDrawObject idrawObject_0)
        {
            UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
            double num = 0.0;
            for (int i = 0; i < polylinePoints.Count() - 1; i++)
            {
                num += PointHelper.Distance(polylinePoints[i], polylinePoints[i + 1]);
            }
            return num;
        }

        private static void smethod_12(PolygonTool polygonTool_0)
        {
            PolygonParameter polygonParam = polygonTool_0.PolygonParam;
            int num = 360 / polygonParam.Sides;
            UnitPoint[] array = new UnitPoint[polygonParam.Sides];
            for (int i = 0; i < polygonParam.Sides; i++)
            {
                double num2 = polygonParam.InclinedAngle + i * num;
                double num3 = polygonParam.CenterPoint.XWhole + polygonParam.Radius * Math.Cos(ConversionHelper.DegressToRadians(num2));
                double num4 = polygonParam.CenterPoint.YWhole + polygonParam.Radius * Math.Sin(ConversionHelper.DegressToRadians(num2));
                ref UnitPoint reference = ref array[i];
                reference = new UnitPoint(num3, num4);
            }
            polygonParam.PolygonPoints = array.ToList();
            polygonParam.PolygonPoints.Add(polygonParam.CenterPoint);
        }

        private static void UpdateDrawObjectParam(IShapeParameter param, UnitPoint ip1, UnitPoint ip2, int iCount)
        {
            if (iCount == 0 || ip1 == UnitPoint.Empty || (iCount == 0 && ip2 == UnitPoint.Empty))
            {
                return;
            }
            if (param is LineParameter)
            {
                if (iCount > 1)
                {
                    if (PointHelper.Distance(param.Points[0], ip1) < PointHelper.Distance(param.Points[1], ip1))
                    {
                        param.SetPoint(0, ip1);
                    }
                    else
                    {
                        param.SetPoint(1, ip1);
                    }
                    if (PointHelper.Distance(param.Points[0], ip2) < PointHelper.Distance(param.Points[1], ip2))
                    {
                        param.SetPoint(0, ip2);
                    }
                    else
                    {
                        param.SetPoint(1, ip2);
                    }
                    return;
                }
                if (PointHelper.Distance(param.Points[0], ip1) < PointHelper.Distance(param.Points[1], ip1))
                {
                    param.SetPoint(0, ip1);
                }
                else
                {
                    param.SetPoint(1, ip1);
                }
            }
            if (param is CurveParameter)
            {
                CurveParameter curveParameter = param as CurveParameter;
                if (iCount == 2)
                {
                    if (PointHelper.Distance(curveParameter.StartPoint, ip1) < PointHelper.Distance(curveParameter.EndPoint, ip1))
                    {
                        curveParameter.StartPoint = ip1;
                    }
                    else
                    {
                        curveParameter.EndPoint = ip1;
                    }
                    if (PointHelper.Distance(curveParameter.StartPoint, ip2) < PointHelper.Distance(curveParameter.EndPoint, ip2))
                    {
                        curveParameter.StartPoint = ip2;
                    }
                    else
                    {
                        curveParameter.EndPoint = ip2;
                    }
                }
                else if (PointHelper.Distance(curveParameter.StartPoint, ip1) < PointHelper.Distance(curveParameter.EndPoint, ip1))
                {
                    curveParameter.StartPoint = ip1;
                }
                else
                {
                    curveParameter.EndPoint = ip1;
                }
            }
            else
            {
                if (!(param is EllipseParameter))
                {
                    return;
                }
                EllipseParameter ellipseParameter = param as EllipseParameter;
                double num = LineHelper.LineAngle(ellipseParameter.CenterPoint, ip1);
                double num2 = LineHelper.LineAngle(ellipseParameter.CenterPoint, ip2);
                double num3 = LineHelper.LineAngle(ellipseParameter.CenterPoint, ellipseParameter.GetRotatedStartPoint());
                double num4 = LineHelper.LineAngle(ellipseParameter.CenterPoint, ellipseParameter.GetRotatedEndPoint());
                if (num3 > num4)
                {
                    num4 += 360.0;
                    if (num < num3)
                    {
                        num += 360.0;
                    }
                    if (num2 < num3)
                    {
                        num2 += 360.0;
                    }
                }
                if (iCount > 1)
                {
                    if (Math.Abs(num - num3) < Math.Abs(num4 - num))
                    {
                        ellipseParameter.StartAngleR = num * (Math.PI / 180.0);
                        ellipseParameter.EndAngleR = num2 * (Math.PI / 180.0);
                    }
                    else
                    {
                        ellipseParameter.StartAngleR = num2 * (Math.PI / 180.0);
                        ellipseParameter.EndAngleR = num * (Math.PI / 180.0);
                    }
                }
                else if (Math.Abs(num - num3) < Math.Abs(num4 - num))
                {
                    ellipseParameter.StartAngleR = num * (Math.PI / 180.0);
                }
                else
                {
                    ellipseParameter.EndAngleR = num * (Math.PI / 180.0);
                }
            }
        }

        private static void UpdateDrawObjectParam(IShapeParameter param, UnitPoint ip)
        {
            if (param is LineParameter)
            {
                if (PointHelper.Distance(param.Points[0], ip) < PointHelper.Distance(param.Points[1], ip))
                {
                    param.SetPoint(0, ip);
                }
                else
                {
                    param.SetPoint(1, ip);
                }
            }
            else if (param is CurveParameter)
            {
                CurveParameter curveParameter = param as CurveParameter;
                if (PointHelper.Distance(curveParameter.StartPoint, ip) < PointHelper.Distance(curveParameter.EndPoint, ip))
                {
                    curveParameter.StartPoint = ip;
                }
                else
                {
                    curveParameter.EndPoint = ip;
                }
            }
            else if (param is EllipseParameter)
            {
                EllipseParameter ellipseParameter = param as EllipseParameter;
                if (PointHelper.Distance(ellipseParameter.StartPoint, ip) < PointHelper.Distance(ellipseParameter.EndPoint, ip))
                {
                    ellipseParameter.StartAngleR = LineHelper.LineAngleR(ellipseParameter.CenterPoint, ip, 0.0);
                }
                else
                {
                    ellipseParameter.EndAngleR = LineHelper.LineAngleR(ellipseParameter.CenterPoint, ip, 0.0);
                }
            }
        }

        private static UnitPoint smethod_13(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_1, double double_4)
        {
            if (smethod_1(idrawObject_0.Id, idrawObject_1.Id))
            {
                return UnitPoint.Empty;
            }
            if (idrawObject_0.ObjectType != CommonEnums.eShape.Circle && idrawObject_1.ObjectType != CommonEnums.eShape.Circle)
            {
                double double_5 = 0.0;
                double double_6 = 0.0;
                double double_7 = 0.0;
                double double_8 = 0.0;
                if (idrawObject_0 is CurveTool)
                {
                    CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
                    if (idrawObject_1 is LineTool)
                    {
                        LineParameter lineParam = (idrawObject_1 as LineTool).LineParam;
                        UnitPoint empty = UnitPoint.Empty;
                        UnitPoint empty2 = UnitPoint.Empty;
                        if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref double_5, ref double_6, ref double_7, ref double_8) == 0)
                        {
                            if (LineHelper.IsFloatingPointInLine(lineParam, curveParam.StartPoint, double_4))
                            {
                                return curveParam.StartPoint;
                            }
                            if (LineHelper.IsFloatingPointInLine(lineParam, curveParam.EndPoint, double_4))
                            {
                                return curveParam.EndPoint;
                            }
                            return UnitPoint.Empty;
                        }
                        empty = new UnitPoint(double_5, double_6);
                        empty2 = new UnitPoint(double_7, double_8);
                        if (PointHelper.Distance(empty, unitPoint_1) < PointHelper.Distance(empty2, unitPoint_1))
                        {
                            return empty;
                        }
                        return empty2;
                    }
                    if (idrawObject_1 is CurveTool)
                    {
                        CurveParameter curveParam2 = (idrawObject_1 as CurveTool).CurveParam;
                        UnitPoint iP = UnitPoint.Empty;
                        UnitPoint iP2 = UnitPoint.Empty;
                        if (IntersectionHelper.CurveCurveIntersection(curveParam, curveParam2, double_4, ref iP, ref iP2) == 0)
                        {
                            if (ArcHelper.IsPointOnCurve(curveParam, curveParam2.StartPoint, double_4))
                            {
                                double angle = curveParam.PointToAngle(curveParam.CenterPoint, curveParam2.StartPoint);
                                UnitPoint unitPoint = curveParam.AnglePoint(angle);
                                double angle2 = curveParam2.PointToAngle(curveParam2.CenterPoint, unitPoint);
                                UnitPoint unitPoint2 = curveParam2.AnglePoint(angle2);
                                if (!unitPoint.IsConnected(unitPoint2, 0.001))
                                {
                                    return UnitPoint.Empty;
                                }
                                return unitPoint;
                            }
                            if (ArcHelper.IsPointOnCurve(curveParam, curveParam2.EndPoint, double_4))
                            {
                                double angle3 = curveParam.PointToAngle(curveParam.CenterPoint, curveParam2.EndPoint);
                                UnitPoint unitPoint3 = curveParam.AnglePoint(angle3);
                                double angle4 = curveParam2.PointToAngle(curveParam2.CenterPoint, unitPoint3);
                                UnitPoint unitPoint4 = curveParam2.AnglePoint(angle4);
                                if (!unitPoint3.IsConnected(unitPoint4, 0.001))
                                {
                                    return UnitPoint.Empty;
                                }
                                return unitPoint3;
                            }
                        }
                        if (PointHelper.Distance(iP, unitPoint_1) < PointHelper.Distance(iP2, unitPoint_1))
                        {
                            return iP;
                        }
                        return iP2;
                    }
                    if (idrawObject_1 is EllipseTool)
                    {
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(idrawObject_1 as EllipseTool, idrawObject_1, bool_0: false, bool_1: false);
                        if (intersectionPoint.Count > 0)
                        {
                            return intersectionPoint.OrderBy((UnitPoint unitPoint5) => PointHelper.Distance(unitPoint5, unitPoint_1)).First();
                        }
                    }
                }
                else if (idrawObject_0 is LineTool)
                {
                    LineParameter lineParam2 = (idrawObject_0 as LineTool).LineParam;
                    if (idrawObject_1 is LineTool)
                    {
                        LineParameter lineParam3 = (idrawObject_1 as LineTool).LineParam;
                        UnitPoint unitPoint_3 = UnitPoint.Empty;
                        if (!LineHelper.LinesIntersect(lineParam2.StartPoint, lineParam2.EndPoint, lineParam3.StartPoint, lineParam3.EndPoint, ref unitPoint_3, bool_0: true, bool_1: true))
                        {
                            if (LineHelper.IsFloatingPointInLine(lineParam2, lineParam3.StartPoint, double_4))
                            {
                                return lineParam2.StartPoint;
                            }
                            if (LineHelper.IsFloatingPointInLine(lineParam2, lineParam3.EndPoint, double_4))
                            {
                                return lineParam2.EndPoint;
                            }
                            return UnitPoint.Empty;
                        }
                        return unitPoint_3;
                    }
                    if (idrawObject_1 is CurveTool)
                    {
                        CurveParameter curveParam3 = (idrawObject_1 as CurveTool).CurveParam;
                        UnitPoint empty3 = UnitPoint.Empty;
                        UnitPoint empty4 = UnitPoint.Empty;
                        if (CircleHelper.FindLineCircleIntersections(curveParam3.CenterPoint.XWhole, curveParam3.CenterPoint.YWhole, curveParam3.Radius, lineParam2.StartPoint.XWhole, lineParam2.StartPoint.YWhole, lineParam2.EndPoint.XWhole, lineParam2.EndPoint.YWhole, ref double_5, ref double_6, ref double_7, ref double_8) == 0)
                        {
                            if (LineHelper.IsFloatingPointInLine(lineParam2, curveParam3.StartPoint, double_4))
                            {
                                return curveParam3.StartPoint;
                            }
                            if (LineHelper.IsFloatingPointInLine(lineParam2, curveParam3.EndPoint, double_4))
                            {
                                return curveParam3.EndPoint;
                            }
                            return UnitPoint.Empty;
                        }
                        empty3 = new UnitPoint(double_5, double_6);
                        empty4 = new UnitPoint(double_7, double_8);
                        if (PointHelper.Distance(empty3, unitPoint_1) < PointHelper.Distance(empty4, unitPoint_1))
                        {
                            return empty3;
                        }
                        return empty4;
                    }
                    if (idrawObject_1 is EllipseTool)
                    {
                        List<UnitPoint> intersectionPoint2 = EllipseHelper.GetIntersectionPoint(idrawObject_1 as EllipseTool, idrawObject_1, bool_0: false, bool_1: false);
                        if (intersectionPoint2.Count > 0)
                        {
                            return intersectionPoint2.OrderBy((UnitPoint unitPoint5) => PointHelper.Distance(unitPoint5, unitPoint_1)).First();
                        }
                    }
                }
                else if (idrawObject_0 is EllipseTool)
                {
                    List<UnitPoint> intersectionPoint3 = EllipseHelper.GetIntersectionPoint(idrawObject_0 as EllipseTool, idrawObject_1, bool_0: false, bool_1: false);
                    if (intersectionPoint3.Count > 0)
                    {
                        return intersectionPoint3.OrderBy((UnitPoint unitPoint5) => PointHelper.Distance(unitPoint5, unitPoint_1)).First();
                    }
                }
                return UnitPoint.Empty;
            }
            return UnitPoint.Empty;
        }

        private static List<List<IDrawObject>> smethod_14(List<IDrawObject> list_0, double double_4)
        {
            List<List<IDrawObject>> list = new();
            list_0 = ShapeHelper.ConvertShapesToLinesAndCurvesCAD(list_0);
            _ = list_0.Count;
            while (list_0.Count > 0)
            {
                List<IDrawObject> list2 = new();
                UnitPoint unitPoint = list_0[0].ShapeParam.Points.First();
                UnitPoint unitPoint2 = list_0[0].ShapeParam.Points.Last();
                list2.Add(list_0[0]);
                list_0.RemoveAt(0);
                for (int i = 0; i < list_0.Count; i++)
                {
                    if (unitPoint2.IsConnected(unitPoint))
                    {
                        break;
                    }
                    IDrawObject drawObject = list_0[i];
                    UnitPoint unitPoint3 = drawObject.ShapeParam.Points.First();
                    UnitPoint unitPoint4 = drawObject.ShapeParam.Points.Last();
                    if (unitPoint2.IsConnected(unitPoint3, double_4))
                    {
                        unitPoint2 = unitPoint4;
                        list2.Add(drawObject);
                        list_0.RemoveAt(i);
                        i = -1;
                    }
                    else if (unitPoint2.IsConnected(unitPoint4, double_4))
                    {
                        unitPoint2 = unitPoint3;
                        drawObject.ShapeParam.ChangeParameterOrder();
                        list2.Add(drawObject);
                        list_0.RemoveAt(i);
                        i = -1;
                    }
                }
                for (int j = 0; j < list_0.Count; j++)
                {
                    if (unitPoint2.IsConnected(unitPoint))
                    {
                        break;
                    }
                    IDrawObject drawObject2 = list_0[j];
                    UnitPoint unitPoint5 = drawObject2.ShapeParam.Points.First();
                    UnitPoint unitPoint6 = drawObject2.ShapeParam.Points.Last();
                    if (unitPoint.IsConnected(unitPoint5, double_4))
                    {
                        unitPoint = unitPoint6;
                        drawObject2.ShapeParam.ChangeParameterOrder();
                        list2.Insert(0, drawObject2);
                        list_0.RemoveAt(j);
                        j = -1;
                    }
                    else if (unitPoint.IsConnected(unitPoint6, double_4))
                    {
                        unitPoint = unitPoint5;
                        list2.Insert(0, drawObject2);
                        list_0.RemoveAt(j);
                        j = -1;
                    }
                }
                list.Add(list2);
            }
            list.RemoveAll((List<IDrawObject> list3) => list3.Count == 1 && list3[0].ObjectType == CommonEnums.eShape.Line && (list3[0].ShapeParam as LineParameter).Length - double_4 <= 0.0);
            return list;
        }

        private bool method_8(ICanvas icanvas_0, double double_4)
        {
            try
            {
                List<ContourErrorTool> list = icanvas_0.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool).OfType<ContourErrorTool>().ToList();
                List<ErrorTool> list_ = icanvas_0.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool).OfType<ErrorTool>().ToList();
                List<ErrorTool> list2 = list_.Where((ErrorTool errorTool) => errorTool.ErrorType == ErrorToolType.Overlapping).ToList();
                List<IDrawObject> list3 = (from idrawObject_0 in icanvas_0.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension, CommonEnums.eShape.Image).ToList().GetFilterCloseShapeIDrawObjects()
                                           where Utils.CalculatePerimeter(idrawObject_0) <= 0.0
                                           select idrawObject_0).ToList();
                list3.ForEach(icanvas_0.DataModel.DeleteObject);
                list3.ForEach(icanvas_0.DataModel.RemoveFromSelectedObjectList);
                List<IDrawObject> list_2 = new();
                icanvas_0.DataModel.SelectedObjects.ToList().GetFilterCloseShapeIDrawObjects().ForEach((IDrawObject idrawObject_0) =>
                {
                    IDrawObject drawObject3 = idrawObject_0.Clone();
                    drawObject3.Id = idrawObject_0.Id;
                    drawObject3.OperationMode = idrawObject_0.OperationMode;
                    list_2.Add(drawObject3);
                });
                list_.RemoveAll((ErrorTool errorTool) => !list_2.Any((IDrawObject idrawObject_0) => smethod_1(idrawObject_0.Id, errorTool.ErrorParam.ShapeIds[0])));
                list.RemoveAll((ContourErrorTool errorToolV7_0) => !list_2.Any((IDrawObject idrawObject_0) => smethod_1(idrawObject_0.Id, errorToolV7_0.ErrorParameter.ErrorDrawingObjects[0].Id)));
                list_2 = list_2.FilterCloseShapeIDrawObjects();
                float float_0 = Convert.ToSingle(0.1 * CommonConstants.MMScan);
                List<List<IDrawObject>> list4 = smethod_14(list_2, float_0);
                List<IDrawObject> list_3 = new();
                list4.ForEach((List<IDrawObject> list_4) =>
                {
                    list_3.AddRange(DouglasPeucker.DouglasPeuckerSimplify(list_4, float_0));
                });
                list_2 = list_3;
                list_2 = ShapeHelper.ConvertShapesToLinesAndCurvesCAD(list_2);
                list2 = method_7(list_2, double_2);
                foreach (ErrorTool errorTool_0 in list2)
                {
                    if (errorTool_0.IsFullOverlap)
                    {
                        IDrawObject drawObject = list_2.FirstOrDefault((IDrawObject idrawObject_0) => smethod_1(idrawObject_0.Id, errorTool_0.ErrorParam.ShapesToCheckError.First().Id));
                        if (drawObject != null)
                        {
                            list_.Remove(errorTool_0);
                            list_2.Remove(drawObject);
                        }
                    }
                }
                method_11(list_2, double_0);
                method_10(list_2, ref list_, double_4);
                for (int num = 0; num < list_2.Count; num++)
                {
                    IDrawObject drawObject2 = list_2[num];
                    if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject2.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        list_2.RemoveAt(num);
                        IDrawObject item = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                        list_2.Insert(num, item);
                    }
                }
                List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list_2, double_4);
                if (closedShapes.Count == 0)
                {
                    return false;
                }
                icanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                icanvas_0.DataModel.SelectedObjects.ToList().GetFilterCloseShapeIDrawObjects().ForEach(icanvas_0.DataModel.DeleteObject);
                if (!list_.IsNullOrEmpty())
                {
                    list_.ForEach(icanvas_0.DataModel.BackgroundLayer.DeleteObject);
                }
                if (!list.IsNullOrEmpty())
                {
                    list.ForEach(icanvas_0.DataModel.BackgroundLayer.DeleteObject);
                }
                icanvas_0.DataModel.RemoveSelectedObjects();
                icanvas_0.DataModel.AddObjects(icanvas_0.DataModel.ActiveLayer, list_2);
                list_2.ForEach(icanvas_0.DataModel.AddObjectToSelectedList);
                icanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void method_10(List<IDrawObject> list_0, ref List<ErrorTool> list_1, double double_4)
        {
            List<ErrorTool> list = method_6(list_0, list_1, double_1);
            int count = list.Count;
            int num = 0;
            using List<ErrorTool>.Enumerator enumerator = list.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<IDrawObject, bool> func = null;
                ErrorTool errorTool_0 = enumerator.Current;
                num++;
                method_0();
                ErrorDisplayTaskContext.ReportProgress(num * 100 / count, string_7, string_2);
                func = (IDrawObject drawObject) => smethod_1(drawObject.Id, errorTool_0.ErrorParam.ShapesToCheckError.First().Id);
                IDrawObject idrawObject_0 = list_0.FirstOrDefault(func);
                if (idrawObject_0 == null)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
                UnitPoint unitPoint_ = polylinePoints.First();
                UnitPoint unitPoint_2 = polylinePoints.Last();
                new List<UnitPoint>();
                foreach (IDrawObject item in list_0.Where((IDrawObject drawObject) => !smethod_1(drawObject.Id, idrawObject_0.Id)))
                {
                    if (item.IsCloseShape)
                    {
                        continue;
                    }
                    polylinePoints = item.GetPolylinePoints(isAllPoints: false);
                    UnitPoint unitPoint_3 = polylinePoints.First();
                    UnitPoint unitPoint_4 = polylinePoints.Last();
                    if (unitPoint_3.IsConnected(unitPoint_, double_4) || unitPoint_4.IsConnected(unitPoint_, double_4))
                    {
                        UnitPoint ip = smethod_13(idrawObject_0, item, unitPoint_, double_4);
                        if (!ip.IsEmpty)
                        {
                            UpdateDrawObjectParam(idrawObject_0.ShapeParam, ip);
                            UpdateDrawObjectParam(item.ShapeParam, ip);
                            list_1.Remove(errorTool_0);
                            polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
                            unitPoint_ = polylinePoints.First();
                            unitPoint_2 = polylinePoints.Last();
                            polylinePoints = item.GetPolylinePoints(isAllPoints: false);
                            unitPoint_3 = polylinePoints.First();
                            unitPoint_4 = polylinePoints.Last();
                        }
                    }
                    if (unitPoint_3.IsConnected(unitPoint_2, double_4) || unitPoint_4.IsConnected(unitPoint_2, double_4))
                    {
                        UnitPoint ip2 = smethod_13(idrawObject_0, item, unitPoint_2, double_4);
                        if (!ip2.IsEmpty)
                        {
                            UpdateDrawObjectParam(idrawObject_0.ShapeParam, ip2);
                            UpdateDrawObjectParam(item.ShapeParam, ip2);
                            list_1.Remove(errorTool_0);
                            polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
                            unitPoint_ = polylinePoints.First();
                            unitPoint_2 = polylinePoints.Last();
                            polylinePoints = item.GetPolylinePoints(isAllPoints: false);
                            unitPoint_3 = polylinePoints.First();
                            unitPoint_4 = polylinePoints.Last();
                        }
                    }
                }
            }
        }

        private void method_11(List<IDrawObject> list_0, double double_4)
        {
            int count = list_0.Count;
            for (int i = 0; i < count; i++)
            {
                method_0();
                ErrorDisplayTaskContext.ReportProgress((i + 100) / count, string_8, string_2);
                IDrawObject drawObject = list_0[i];
                for (int j = 0; j < count; j++)
                {
                    method_0();
                    IDrawObject drawObject2 = list_0[j];
                    if (i == j)
                    {
                        continue;
                    }
                    if (drawObject is CircleTool)
                    {
                        CircleParameter circleParam = (drawObject as CircleTool).CircleParam;
                        if (drawObject2 is CircleTool)
                        {
                            continue;
                        }
                        if (drawObject2 is LineTool)
                        {
                            LineParameter lineParam = (drawObject2 as LineTool).LineParam;
                            UnitPoint iP = UnitPoint.Empty;
                            UnitPoint iP2 = UnitPoint.Empty;
                            UnitPoint ciP = UnitPoint.Empty;
                            UnitPoint ciP2 = UnitPoint.Empty;
                            int num = IntersectionHelper.CircleLineIntersection(circleParam, lineParam, ref iP, ref iP2, ref ciP, ref ciP2);
                            if (num != 0)
                            {
                                UpdateDrawObjectParam(lineParam, iP, iP2, num);
                            }
                        }
                        else if (drawObject2 is CurveTool)
                        {
                            CurveParameter curveParam = (drawObject2 as CurveTool).CurveParam;
                            UnitPoint iP3 = UnitPoint.Empty;
                            UnitPoint iP4 = UnitPoint.Empty;
                            int num2 = IntersectionHelper.CurveCircleIntersection(curveParam, circleParam, double_4, ref iP3, ref iP4);
                            if (num2 != 0)
                            {
                                UpdateDrawObjectParam(curveParam, iP3, iP4, num2);
                            }
                        }
                    }
                    else if (drawObject is CurveTool)
                    {
                        CurveParameter curveParam2 = (drawObject as CurveTool).CurveParam;
                        if (drawObject2 is CircleTool)
                        {
                            CircleParameter circleParam2 = (drawObject2 as CircleTool).CircleParam;
                            UnitPoint iP5 = UnitPoint.Empty;
                            UnitPoint iP6 = UnitPoint.Empty;
                            int num3 = IntersectionHelper.CurveCircleIntersection(curveParam2, circleParam2, double_4, ref iP5, ref iP6);
                            if (num3 != 0)
                            {
                                UpdateDrawObjectParam(curveParam2, iP5, iP6, num3);
                            }
                        }
                        else if (drawObject2 is LineTool)
                        {
                            LineParameter lineParam2 = (drawObject2 as LineTool).LineParam;
                            UnitPoint iP7 = UnitPoint.Empty;
                            UnitPoint iP8 = UnitPoint.Empty;
                            int num4 = IntersectionHelper.CurveLineIntersection(curveParam2, lineParam2, double_4, ref iP7, ref iP8);
                            if (num4 != 0)
                            {
                                UpdateDrawObjectParam(curveParam2, iP7, iP8, num4);
                                UpdateDrawObjectParam(lineParam2, iP7, iP8, num4);
                            }
                        }
                        else
                        {
                            if (!(drawObject2 is CurveTool))
                            {
                                continue;
                            }
                            CurveParameter curveParam3 = (drawObject2 as CurveTool).CurveParam;
                            UnitPoint iP9 = UnitPoint.Empty;
                            UnitPoint iP10 = UnitPoint.Empty;
                            int num5 = IntersectionHelper.CurveCurveIntersection(curveParam2, curveParam3, double_4, ref iP9, ref iP10);
                            if (num5 == 0)
                            {
                                if (!curveParam2.CenterPoint.IsEqual(curveParam3.CenterPoint) || !curveParam2.Radius.EqualsInPrecision4(curveParam3.Radius))
                                {
                                    continue;
                                }
                                if (curveParam2.IsAngleOnCurve(curveParam3.StartAngle, double_4))
                                {
                                    iP9 = curveParam3.StartPoint;
                                    num5 = 1;
                                }
                                else if (curveParam2.IsAngleOnCurve(curveParam3.EndAngle, double_4))
                                {
                                    iP9 = curveParam3.EndPoint;
                                    num5 = 1;
                                }
                            }
                            UpdateDrawObjectParam(curveParam2, iP9, iP10, num5);
                            UpdateDrawObjectParam(curveParam3, iP9, iP10, num5);
                        }
                    }
                    else if (drawObject is LineTool)
                    {
                        LineParameter lineParam3 = (drawObject as LineTool).LineParam;
                        if (drawObject2 is CircleTool)
                        {
                            CircleParameter circleParam3 = (drawObject2 as CircleTool).CircleParam;
                            UnitPoint iP11 = UnitPoint.Empty;
                            UnitPoint iP12 = UnitPoint.Empty;
                            UnitPoint ciP3 = UnitPoint.Empty;
                            UnitPoint ciP4 = UnitPoint.Empty;
                            int num6 = IntersectionHelper.CircleLineIntersection(circleParam3, lineParam3, ref iP11, ref iP12, ref ciP3, ref ciP4);
                            if (num6 != 0)
                            {
                                UpdateDrawObjectParam(lineParam3, iP11, iP12, num6);
                            }
                        }
                        else if (drawObject2 is LineTool)
                        {
                            LineParameter lineParam4 = (drawObject2 as LineTool).LineParam;
                            UnitPoint iP13 = UnitPoint.Empty;
                            int num7 = IntersectionHelper.LineLineIntersection(lineParam3, lineParam4, double_4, ref iP13);
                            if (num7 != 0)
                            {
                                if (num7 == 2)
                                {
                                    iP13 = LineHelper.IsFloatingPointInLine(lineParam3, lineParam4.StartPoint, double_4) ? lineParam4.StartPoint : lineParam4.EndPoint;
                                    num7 = 1;
                                }
                                UpdateDrawObjectParam(lineParam3, iP13, UnitPoint.Empty, num7);
                                UpdateDrawObjectParam(lineParam4, iP13, UnitPoint.Empty, num7);
                            }
                        }
                        else if (drawObject2 is CurveTool)
                        {
                            CurveParameter curveParam4 = (drawObject2 as CurveTool).CurveParam;
                            UnitPoint iP14 = UnitPoint.Empty;
                            UnitPoint iP15 = UnitPoint.Empty;
                            int num8 = IntersectionHelper.CurveLineIntersection(curveParam4, lineParam3, double_4, ref iP14, ref iP15);
                            if (num8 != 0)
                            {
                                UpdateDrawObjectParam(lineParam3, iP14, iP15, num8);
                                UpdateDrawObjectParam(curveParam4, iP14, iP15, num8);
                            }
                        }
                    }
                    else
                    {
                        if (!(drawObject is EllipseTool))
                        {
                            continue;
                        }
                        EllipseTool ellipse = drawObject as EllipseTool;
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipse, drawObject2, bool_0: true, bool_1: true);
                        if (intersectionPoint.Count != 0)
                        {
                            intersectionPoint = intersectionPoint.OrderBy((UnitPoint unitPoint_0) => LineHelper.LineAngle(ellipse.EllipseParam.CenterPoint, unitPoint_0)).ToList();
                            UnitPoint ip = intersectionPoint.First();
                            UnitPoint ip2 = intersectionPoint.Last();
                            UpdateDrawObjectParam(drawObject.ShapeParam, ip, ip2, Enumerable.Count(intersectionPoint));
                            UpdateDrawObjectParam(drawObject2.ShapeParam, ip, ip2, Enumerable.Count(intersectionPoint));
                        }
                    }
                }
            }
        }

        public static List<IDrawObject> CorrectObjectsForCloseshape(List<IDrawObject> list_0, double double_4)
        {
            List<IDrawObject> collection = list_0.Where((IDrawObject drawObject4) => drawObject4.OperationMode.Mode == CommonEnums.eOperationMode.Marking || drawObject4.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList();
            List<IDrawObject> list = (from idrawObject_2 in list_0.GetFilterCloseShapeIDrawObjects()
                                      where Utils.CalculatePerimeter(idrawObject_2) <= 0.0
                                      select idrawObject_2).ToList();
            list.ForEach((IDrawObject item) =>
            {
                list_0.Remove(item);
            });
            List<IDrawObject> list_1 = new();
            list_0.ToList().GetFilterCloseShapeIDrawObjects().ForEach((IDrawObject drawObject5) =>
            {
                IDrawObject drawObject4 = drawObject5.Clone();
                drawObject4.Id = drawObject5.Id;
                drawObject4.OperationMode = drawObject5.OperationMode;
                list_1.Add(drawObject4);
            });
            list_1 = list_1.FilterCloseShapeIDrawObjects();
            float float_0 = Convert.ToSingle(0.1 * CommonConstants.MMScan);
            List<List<IDrawObject>> list2 = smethod_14(list_1, float_0);
            List<IDrawObject> list_2 = new();
            list2.ForEach((List<IDrawObject> list_4) =>
            {
                list_2.AddRange(DouglasPeucker.DouglasPeuckerSimplify(list_4, float_0));
            });
            list_1 = list_2;
            list_1 = ShapeHelper.ConvertShapesToLinesAndCurvesCAD(list_1);
            List<IDrawObject> list3 = list_1.ToList();
            int num = Enumerable.Count(list3);
            new List<UnitPoint>();
            List<ErrorTool> list4 = new();
            for (int num2 = 0; num2 < num; num2++)
            {
                IDrawObject idrawObject_ = list3[num2];
                List<ErrorTool> list5 = smethod_7(idrawObject_, list3, double_4);
                foreach (ErrorTool item in list5)
                {
                    if (smethod_3(list4, item))
                    {
                        list4.Add(item);
                    }
                }
            }
            foreach (ErrorTool errorTool_0 in list4)
            {
                if (errorTool_0.IsFullOverlap)
                {
                    IDrawObject drawObject = list_1.FirstOrDefault((IDrawObject drawObject4) => smethod_1(drawObject4.Id, errorTool_0.ErrorParam.ShapesToCheckError.First().Id));
                    if (drawObject != null)
                    {
                        list_1.Remove(drawObject);
                    }
                }
            }
            num = list_1.Count;
            for (int num3 = 0; num3 < num; num3++)
            {
                IDrawObject drawObject2 = list_1[num3];
                for (int num4 = 0; num4 < num; num4++)
                {
                    IDrawObject drawObject3 = list_1[num4];
                    if (num3 == num4)
                    {
                        continue;
                    }
                    if (drawObject2 is CircleTool)
                    {
                        CircleParameter circleParam = (drawObject2 as CircleTool).CircleParam;
                        if (drawObject3 is CircleTool)
                        {
                            continue;
                        }
                        if (drawObject3 is LineTool)
                        {
                            LineParameter lineParam = (drawObject3 as LineTool).LineParam;
                            UnitPoint iP = UnitPoint.Empty;
                            UnitPoint iP2 = UnitPoint.Empty;
                            UnitPoint ciP = UnitPoint.Empty;
                            UnitPoint ciP2 = UnitPoint.Empty;
                            int num5 = IntersectionHelper.CircleLineIntersection(circleParam, lineParam, ref iP, ref iP2, ref ciP, ref ciP2);
                            if (num5 != 0)
                            {
                                UpdateDrawObjectParam(lineParam, iP, iP2, num5);
                            }
                        }
                        else if (drawObject3 is CurveTool)
                        {
                            CurveParameter curveParam = (drawObject3 as CurveTool).CurveParam;
                            UnitPoint iP3 = UnitPoint.Empty;
                            UnitPoint iP4 = UnitPoint.Empty;
                            int num6 = IntersectionHelper.CurveCircleIntersection(curveParam, circleParam, double_4, ref iP3, ref iP4);
                            if (num6 != 0)
                            {
                                UpdateDrawObjectParam(curveParam, iP3, iP4, num6);
                            }
                        }
                    }
                    else if (drawObject2 is CurveTool)
                    {
                        CurveParameter curveParam2 = (drawObject2 as CurveTool).CurveParam;
                        if (drawObject3 is CircleTool)
                        {
                            CircleParameter circleParam2 = (drawObject3 as CircleTool).CircleParam;
                            UnitPoint iP5 = UnitPoint.Empty;
                            UnitPoint iP6 = UnitPoint.Empty;
                            int num7 = IntersectionHelper.CurveCircleIntersection(curveParam2, circleParam2, double_4, ref iP5, ref iP6);
                            if (num7 != 0)
                            {
                                UpdateDrawObjectParam(curveParam2, iP5, iP6, num7);
                            }
                        }
                        else if (drawObject3 is LineTool)
                        {
                            LineParameter lineParam2 = (drawObject3 as LineTool).LineParam;
                            UnitPoint iP7 = UnitPoint.Empty;
                            UnitPoint iP8 = UnitPoint.Empty;
                            int num8 = IntersectionHelper.CurveLineIntersection(curveParam2, lineParam2, double_4, ref iP7, ref iP8);
                            if (num8 != 0)
                            {
                                UpdateDrawObjectParam(curveParam2, iP7, iP8, num8);
                                UpdateDrawObjectParam(lineParam2, iP7, iP8, num8);
                            }
                        }
                        else
                        {
                            if (!(drawObject3 is CurveTool))
                            {
                                continue;
                            }
                            CurveParameter curveParam3 = (drawObject3 as CurveTool).CurveParam;
                            UnitPoint iP9 = UnitPoint.Empty;
                            UnitPoint iP10 = UnitPoint.Empty;
                            int num9 = IntersectionHelper.CurveCurveIntersection(curveParam2, curveParam3, double_4, ref iP9, ref iP10);
                            if (num9 == 0)
                            {
                                if (!curveParam2.CenterPoint.IsEqual(curveParam3.CenterPoint) || !curveParam2.Radius.EqualsInPrecision4(curveParam3.Radius))
                                {
                                    continue;
                                }
                                if (curveParam2.IsAngleOnCurve(curveParam3.StartAngle, double_4))
                                {
                                    iP9 = curveParam3.StartPoint;
                                    num9 = 1;
                                }
                                else if (curveParam2.IsAngleOnCurve(curveParam3.EndAngle, double_4))
                                {
                                    iP9 = curveParam3.EndPoint;
                                    num9 = 1;
                                }
                            }
                            UpdateDrawObjectParam(curveParam2, iP9, iP10, num9);
                            UpdateDrawObjectParam(curveParam3, iP9, iP10, num9);
                        }
                    }
                    else
                    {
                        if (!(drawObject2 is LineTool))
                        {
                            continue;
                        }
                        LineParameter lineParam3 = (drawObject2 as LineTool).LineParam;
                        if (drawObject3 is CircleTool)
                        {
                            CircleParameter circleParam3 = (drawObject3 as CircleTool).CircleParam;
                            UnitPoint iP11 = UnitPoint.Empty;
                            UnitPoint iP12 = UnitPoint.Empty;
                            UnitPoint ciP3 = UnitPoint.Empty;
                            UnitPoint ciP4 = UnitPoint.Empty;
                            int num10 = IntersectionHelper.CircleLineIntersection(circleParam3, lineParam3, ref iP11, ref iP12, ref ciP3, ref ciP4);
                            if (num10 != 0)
                            {
                                UpdateDrawObjectParam(lineParam3, iP11, iP12, num10);
                            }
                        }
                        else if (drawObject3 is LineTool)
                        {
                            LineParameter lineParam4 = (drawObject3 as LineTool).LineParam;
                            UnitPoint iP13 = UnitPoint.Empty;
                            int num11 = IntersectionHelper.LineLineIntersection(lineParam3, lineParam4, double_4, ref iP13);
                            if (num11 != 0)
                            {
                                if (num11 == 2)
                                {
                                    iP13 = LineHelper.IsFloatingPointInLine(lineParam3, lineParam4.StartPoint, double_4) ? lineParam4.StartPoint : lineParam4.EndPoint;
                                    num11 = 1;
                                }
                                UpdateDrawObjectParam(lineParam3, iP13, UnitPoint.Empty, num11);
                                UpdateDrawObjectParam(lineParam4, iP13, UnitPoint.Empty, num11);
                            }
                        }
                        else if (drawObject3 is CurveTool)
                        {
                            CurveParameter curveParam4 = (drawObject3 as CurveTool).CurveParam;
                            UnitPoint iP14 = UnitPoint.Empty;
                            UnitPoint iP15 = UnitPoint.Empty;
                            int num12 = IntersectionHelper.CurveLineIntersection(curveParam4, lineParam3, double_4, ref iP14, ref iP15);
                            if (num12 != 0)
                            {
                                UpdateDrawObjectParam(lineParam3, iP14, iP15, num12);
                                UpdateDrawObjectParam(curveParam4, iP14, iP15, num12);
                            }
                        }
                    }
                }
            }
            List<ErrorTool> list_3 = new();
            smethod_16(list_1, ref list_3, double_4);
            List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(list_1, double_4);
            if (closedShapes.Count == 0)
            {
                return null;
            }
            list_1.AddRange(collection);
            return list_1;
        }

        private static List<ErrorTool> smethod_15(IEnumerable<IDrawObject> ienumerable_0, List<ErrorTool> list_0, double double_4)
        {
            List<ErrorTool> list = new();
            List<ErrorTool> source = list_0.Where((ErrorTool errorTool_0) => errorTool_0.ErrorType == ErrorToolType.Intersection).ToList();
            ienumerable_0.Count();
            foreach (IDrawObject idrawObject_0 in ienumerable_0)
            {
                if (idrawObject_0.IsCloseShape)
                {
                    continue;
                }
                List<UnitPoint> list2 = new();
                UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
                list2.Add(polylinePoints.First());
                list2.Add(polylinePoints.Last());
                List<UnitPoint> list3 = new();
                foreach (IDrawObject item3 in ienumerable_0.Where((IDrawObject drawObject) => !smethod_1(drawObject.Id, idrawObject_0.Id)))
                {
                    if (!item3.IsCloseShape)
                    {
                        UnitPoint[] polylinePoints2 = item3.GetPolylinePoints(isAllPoints: false);
                        list3.Add(polylinePoints2.First());
                        list3.Add(polylinePoints2.Last());
                    }
                }
                List<UnitPoint> list4 = new();
                using (List<UnitPoint>.Enumerator enumerator3 = list2.GetEnumerator())
                {
                    while (enumerator3.MoveNext())
                    {
                        Func<UnitPoint, bool> func = null;
                        UnitPoint unitPoint_0 = enumerator3.Current;
                        func = (UnitPoint unitPoint) => unitPoint.IsConnected(unitPoint_0, double_4);
                        if (!list3.Any(func))
                        {
                            list4.Add(unitPoint_0);
                        }
                    }
                }
                if (list4.Count <= 0)
                {
                    continue;
                }
                ErrorTool errorTool = source.Where((ErrorTool errorTool_0) => errorTool_0.ErrorParam.ShapeIds.Contains(idrawObject_0.Id)).FirstOrDefault();
                if (errorTool != null)
                {
                    LineTool lineTool = errorTool.ErrorParam.ShapesToDrawError[0] as LineTool;
                    LineTool lineTool2 = errorTool.ErrorParam.ShapesToDrawError[1] as LineTool;
                    UnitPoint unitPoint_1 = LineHelper.LinesIntersectPoint(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
                    int index = 0;
                    double num = PointHelper.Distance(list2[0], unitPoint_1);
                    for (int num2 = 1; num2 < list2.Count; num2++)
                    {
                        double num3 = PointHelper.Distance(list2[num2], unitPoint_1);
                        if (num > num3)
                        {
                            index = num2;
                            num = num3;
                        }
                    }
                    UnitPoint item = list2[index];
                    list4.Remove(item);
                }
                List<IDrawObject> list_1 = new();
                list4.ForEach((UnitPoint p) =>
                {
                    IDrawObject item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Circle, new CircleParameter(p, ErrorToolDimension.GetToolLength()));
                    CAMShapeTool cAMShapeTool = smethod_18(ErrorToolType.NotConnectedPoint, new List<IDrawObject> { item2 });
                    if (cAMShapeTool != null)
                    {
                        list_1.Add(cAMShapeTool);
                    }
                });
                ErrorParameter errorParameter_ = new(list_1, new List<IDrawObject> { idrawObject_0 });
                list.Add(new ErrorTool(errorParameter_, ErrorToolType.NotConnectedPoint));
            }
            return list;
        }

        private static void smethod_16(List<IDrawObject> list_0, ref List<ErrorTool> list_1, double double_4)
        {
            List<ErrorTool> list = smethod_15(list_0, list_1, double_4);
            if (list.Count == 0)
            {
                return;
            }
            int num = 0;
            List<IDrawObject> list2 = new();
            double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
            using List<ErrorTool>.Enumerator enumerator = list.GetEnumerator();
            while (enumerator.MoveNext())
            {
                Func<IDrawObject, bool> func = null;
                ErrorTool errorTool_0 = enumerator.Current;
                num++;
                func = (IDrawObject drawObject3) => smethod_1(drawObject3.Id, errorTool_0.ErrorParam.ShapesToCheckError.First().Id);
                IDrawObject idrawObject_0 = list_0.FirstOrDefault(func);
                if (idrawObject_0 == null)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
                UnitPoint unitPoint_0 = polylinePoints.First();
                UnitPoint unitPoint_1 = polylinePoints.Last();
                new List<UnitPoint>();
                List<UnitPoint> list3 = new();
                List<IDrawObject> list4 = new();
                List<UnitPoint> list5 = new();
                List<IDrawObject> list6 = new();
                foreach (IDrawObject idrawObject_1 in list_0.Where((IDrawObject drawObject3) => !smethod_1(drawObject3.Id, idrawObject_0.Id)))
                {
                    if (!idrawObject_1.IsCloseShape && list2.Where((IDrawObject drawObject3) => smethod_1(drawObject3.Id, idrawObject_1.Id)).Count() < 2)
                    {
                        polylinePoints = idrawObject_1.GetPolylinePoints(isAllPoints: false);
                        UnitPoint item = polylinePoints.First();
                        UnitPoint item2 = polylinePoints.Last();
                        if (item.IsConnected(unitPoint_0, toleranceValue))
                        {
                            list3.Add(item);
                            list4.Add(idrawObject_1);
                        }
                        if (item2.IsConnected(unitPoint_0, toleranceValue))
                        {
                            list3.Add(item2);
                            list4.Add(idrawObject_1);
                        }
                        if (item.IsConnected(unitPoint_1, toleranceValue))
                        {
                            list5.Add(item);
                            list6.Add(idrawObject_1);
                        }
                        if (item2.IsConnected(unitPoint_1, toleranceValue))
                        {
                            list5.Add(item2);
                            list6.Add(idrawObject_1);
                        }
                    }
                }
                if (list3.Count > 0)
                {
                    UnitPoint unitPoint = list3.OrderBy((UnitPoint unitPoint3) => PointHelper.Distance(unitPoint3, unitPoint_0)).First();
                    int index = list3.IndexOf(unitPoint);
                    IDrawObject drawObject = list4[index];
                    UnitPoint ip = smethod_13(idrawObject_0, drawObject, unitPoint_0, double_4);
                    if (!ip.IsEmpty)
                    {
                        UpdateDrawObjectParam(idrawObject_0.ShapeParam, ip);
                        UpdateDrawObjectParam(drawObject.ShapeParam, ip);
                        list_1.Remove(errorTool_0);
                        list2.Add(drawObject);
                    }
                }
                if (list5.Count > 0)
                {
                    UnitPoint unitPoint2 = list5.OrderBy((UnitPoint unitPoint3) => PointHelper.Distance(unitPoint3, unitPoint_1)).First();
                    int index2 = list5.IndexOf(unitPoint2);
                    IDrawObject drawObject2 = list6[index2];
                    UnitPoint ip2 = smethod_13(idrawObject_0, drawObject2, unitPoint_1, double_4);
                    if (!ip2.IsEmpty)
                    {
                        UpdateDrawObjectParam(idrawObject_0.ShapeParam, ip2);
                        UpdateDrawObjectParam(drawObject2.ShapeParam, ip2);
                        list_1.Remove(errorTool_0);
                        list2.Add(drawObject2);
                    }
                }
            }
        }

        private static CAMShapeTool smethod_18(ErrorToolType errorToolType_0, List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            if (errorToolType_0 == ErrorToolType.Intersection)
            {
                List<LineTool> list = list_0.OfType<LineTool>().ToList();
                if (list != null && list.Count == 2)
                {
                    LineTool lineTool = list.First();
                    LineTool lineTool2 = list.Last();
                    RectangleTool rectangle = RectangleTool.GetRectangle(new RectangleParameter(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint));
                    CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(rectangle);
                    if (closeShapeTool == null)
                    {
                        return null;
                    }
                    CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapeTool);
                    if (cAMShapeTool == null)
                    {
                        return null;
                    }
                    CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromDrawObject(lineTool);
                    if (closeShapeTool2 != null)
                    {
                        cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool2);
                    }
                    CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromDrawObject(lineTool2);
                    if (closeShapeTool3 != null)
                    {
                        cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool3);
                    }
                    return cAMShapeTool;
                }
                return null;
            }
            CloseShapeTool closeShapeTool4 = CloseShapeTool.CreateCloseShapeFromShapes(list_0);
            if (closeShapeTool4 == null)
            {
                return null;
            }
            return CAMShapeTool.CreateCAMShape(closeShapeTool4);
        }
    }
}
