using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Avalonia.Input;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.Command
{
    public class EditDrawingNodesCommand : BaseCommand
    {
        private class Class996
        {
            [field: CompilerGenerated]
            public Class997 Class997_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<Class997> List_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<Class997> List_1
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private class Class997
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [field: CompilerGenerated]
            public int Int32_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
            }

            [field: CompilerGenerated]
            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public IShapeParameter ClonedShapeParameter { get; set; }

            [field: CompilerGenerated]
            public CommonEnums.eShape EShape_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public CommonEnums.DrawingObjectPointType DrawingObjectPointType_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private Class997? class997_0;

        private Class996? class996_0;

        private UcDrawingInputControlBase? ucDrawingInputControlBase_0;

        private bool bool_3;

        private ICanvasLayer? icanvasLayer_0;

        public EditDrawingNodesCommand()
        {
            CaptureSnapPoint = true;
            CanCompleteExecution = true;
        }

        public EditDrawingNodesCommand(UcDrawingInputControlBase ucDrawingInputControlBase1)
            : this()
        {
            ucDrawingInputControlBase_0 = ucDrawingInputControlBase1;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                method_0();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        method_7();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        method_12();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseUp:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.KeySenderType keySenderType, Key key)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (keySenderType == CommandEnums.KeySenderType.KeyDown)
                {
                    method_17(key);
                }
            }
        }

        public override void Complete()
        {
            method_17(Key.Enter);
        }

        public override void Cancel()
        {
            if (bool_3)
            {
                method_18();
            }
            else
            {
                Method19();
            }
            method_23();
            method_24();
        }

        private void method_0()
        {
            icanvasLayer_0 = null;
            if (CurrentCanvas.NewDrawingObject != null && CurrentCanvas.SetDrawingInputControl != null && CurrentCanvas.GetDrawingInputControl != null)
            {
                bool_3 = method_25(CurrentCanvas.NewDrawingObject.ObjectType);
                if (bool_3)
                {
                    method_3();
                }
                else
                {
                    method_4();
                }
                method_1(CurrentCanvas.NewDrawingObject);
            }
        }

        private void method_1(IDrawObject idrawObject_0)
        {
            icanvasLayer_0 = idrawObject_0.ShapeParam.Layer;
            if (icanvasLayer_0 != null)
            {
                idrawObject_0.ShapeParam.Layer.DeleteObject(idrawObject_0);
            }
        }

        private void method_2(IDrawObject idrawObject_0)
        {
            icanvasLayer_0?.AddObject(idrawObject_0);
        }

        private void method_3()
        {
            class997_0 = method_35(CurrentCanvas.NewDrawingObject);
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            CurrentCanvas.SetDrawingInputControl(class997_0.EShape_0, CommonEnums.eCommandType.EditNode, CurrentCommandStatusExtended);
            ucDrawingInputControlBase_0 = CurrentCanvas.GetDrawingInputControl();
            if (ucDrawingInputControlBase_0 != null)
            {
                method_5(class997_0);
            }
        }

        private void method_4()
        {
            class996_0 = Method26();
            if (class996_0 != null)
            {
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                CurrentCanvas.SetDrawingInputControl(CurrentCanvas.NewDrawingObject.ObjectType, CommonEnums.eCommandType.EditNode, CurrentCommandStatusExtended);
                ucDrawingInputControlBase_0 = CurrentCanvas.GetDrawingInputControl();
                if (ucDrawingInputControlBase_0 != null)
                {
                    method_6(class996_0.Class997_0);
                }
            }
        }

        private void method_5(Class997 class997_1)
        {
            if (class997_1 == null)
            {
                return;
            }
            switch (class997_1.EShape_0)
            {
                case CommonEnums.eShape.Point:
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    break;
                case CommonEnums.eShape.Spline:
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, CurrentCanvas.NewDrawingObject);
                    CreateGuideLine(class997_1.UnitPoint_0);
                    break;
                case CommonEnums.eShape.Line:
                    {
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        LineParameter? lineParameter = class997_1.IDrawObject_0.ShapeParam as LineParameter;
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, (class997_1.Int32_0 == 0) ? lineParameter.EndPoint : lineParameter.StartPoint, class997_1.IDrawObject_0);
                        CreateGuideLine(class997_1.IDrawObject_0.ShapeParam.Points[class997_1.Int32_0]);
                        break;
                    }
                case CommonEnums.eShape.Circle:
                    {
                        UnitPoint centerPoint = (class997_1.IDrawObject_0.ShapeParam as CircleParameter).CenterPoint;
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                        CreateGuideLine(centerPoint);
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    {
                        UnitPoint centerPoint = (class997_1.IDrawObject_0.ShapeParam as ArcParameter).CenterPoint;
                        switch (class997_1.Int32_0)
                        {
                            case 1:
                                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                                break;
                            case 2:
                                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                                break;
                            case 3:
                                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step4;
                                break;
                        }
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                        CreateGuideLine(centerPoint);
                        break;
                    }
                case CommonEnums.eShape.Rectangle:
                    {
                        UnitPoint mousePoint = UnitPoint.Empty;
                        RectangleParameter? rectangleParameter = class997_1.IDrawObject_0.ShapeParam as RectangleParameter;
                        switch (class997_1.Int32_0)
                        {
                            case 0:
                                mousePoint = rectangleParameter.EndPoint;
                                break;
                            case 1:
                            case 2:
                                mousePoint = rectangleParameter.StartPoint;
                                break;
                            case 3:
                                mousePoint = rectangleParameter.FirstPoint;
                                break;
                            case 4:
                                mousePoint = rectangleParameter.SecondPoint;
                                break;
                        }
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, mousePoint, class997_1.IDrawObject_0);
                        break;
                    }
                case CommonEnums.eShape.Ellipse:
                    {
                        UnitPoint centerPoint = (class997_1.IDrawObject_0.ShapeParam as EllipseParameter).CenterPoint;
                        CurrentCommandStatusExtended = class997_1.Int32_0 == 2 ? CommandEnums.CommandStatusExtended.Step3 : CommandEnums.CommandStatusExtended.Step2;
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                        break;
                    }
                case CommonEnums.eShape.PolyLine:
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, class997_1.IDrawObject_0);
                    CreateGuideLine(class997_1.UnitPoint_0);
                    break;
                case CommonEnums.eShape.Polygon:
                    {
                        UnitPoint centerPoint = (class997_1.IDrawObject_0.ShapeParam as PolygonParameter).CenterPoint;
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                        CreateGuideLine(centerPoint);
                        break;
                    }
                case CommonEnums.eShape.Arc3:
                    {
                        Arc3Parameter? arc3Parameter = class997_1.IDrawObject_0.ShapeParam as Arc3Parameter;
                        UnitPoint centerPoint = arc3Parameter.CenterPoint;
                        if (arc3Parameter.IsArc2())
                        {
                            switch (class997_1.Int32_0)
                            {
                                case 0:
                                case 1:
                                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, class997_1.IDrawObject_0);
                                    CreateGuideLine(class997_1.UnitPoint_0);
                                    break;
                                case 2:
                                case 3:
                                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                                    CreateGuideLine(centerPoint);
                                    break;
                            }
                        }
                        else
                        {
                            switch (class997_1.Int32_0)
                            {
                                case 1:
                                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                                    CreateGuideLine(centerPoint);
                                    break;
                                case 0:
                                case 2:
                                case 3:
                                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, class997_1.IDrawObject_0);
                                    CreateGuideLine(class997_1.UnitPoint_0);
                                    break;
                            }
                        }
                        break;
                    }
            }
        }

        private void method_6(Class997 class997_1)
        {
            if (class997_1 == null)
            {
                return;
            }
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
            switch (class997_1.EShape_0)
            {
                case CommonEnums.eShape.Spline:
                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, CurrentCanvas.NewDrawingObject);
                    CreateGuideLine(class997_1.UnitPoint_0);
                    break;
                case CommonEnums.eShape.Line:
                    _ = class997_1.IDrawObject_0.ShapeParam;
                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, class997_1.IDrawObject_0);
                    CreateGuideLine(class997_1.UnitPoint_0);
                    break;
                case CommonEnums.eShape.Circle:
                    {
                        UnitPoint centerPoint = (class997_1.IDrawObject_0.ShapeParam as CircleParameter).CenterPoint;
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                        CreateGuideLine(centerPoint);
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    {
                        UnitPoint centerPoint = (class997_1.IDrawObject_0.ShapeParam as ArcParameter).CenterPoint;
                        switch (class997_1.Int32_0)
                        {
                            case 1:
                                ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                                CreateGuideLine(centerPoint);
                                break;
                            case 2:
                            case 3:
                                ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, class997_1.IDrawObject_0);
                                CreateGuideLine(class997_1.UnitPoint_0);
                                break;
                        }
                        break;
                    }
                case CommonEnums.eShape.Rectangle:
                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, class997_1.IDrawObject_0);
                    break;
                case CommonEnums.eShape.Ellipse:
                    {
                        UnitPoint centerPoint = (class997_1.IDrawObject_0.ShapeParam as EllipseParameter).CenterPoint;
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                        break;
                    }
                case CommonEnums.eShape.PolyLine:
                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, class997_1.IDrawObject_0);
                    CreateGuideLine(class997_1.UnitPoint_0);
                    break;
                case CommonEnums.eShape.Polygon:
                    {
                        UnitPoint centerPoint = (class997_1.IDrawObject_0.ShapeParam as PolygonParameter).CenterPoint;
                        ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                        CreateGuideLine(centerPoint);
                        break;
                    }
                case CommonEnums.eShape.Arc3:
                    {
                        Arc3Parameter? arc3Parameter = class997_1.IDrawObject_0.ShapeParam as Arc3Parameter;
                        UnitPoint centerPoint = arc3Parameter.CenterPoint;
                        if (arc3Parameter.IsArc2())
                        {
                            switch (class997_1.Int32_0)
                            {
                                case 0:
                                case 1:
                                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, class997_1.IDrawObject_0);
                                    CreateGuideLine(class997_1.UnitPoint_0);
                                    break;
                                case 2:
                                case 3:
                                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                                    CreateGuideLine(centerPoint);
                                    break;
                            }
                        }
                        else
                        {
                            switch (class997_1.Int32_0)
                            {
                                case 1:
                                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, centerPoint, class997_1.IDrawObject_0);
                                    CreateGuideLine(centerPoint);
                                    break;
                                case 0:
                                case 2:
                                case 3:
                                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, class997_1.UnitPoint_0, class997_1.IDrawObject_0);
                                    CreateGuideLine(class997_1.UnitPoint_0);
                                    break;
                            }
                        }
                        break;
                    }
            }
        }

        private void method_7()
        {
            if (bool_3)
            {
                method_8();
            }
            else
            {
                method_9();
            }
            CurrentCanvas.NewDrawingObject?.ShapeParam.SetDirty(isDirty: true);
            method_23();
            method_24();
        }

        private void method_8()
        {
            if (class997_0 != null)
            {
                UnitPoint unitPoint = UndoRedoHelper.GetPointToEdit(class997_0.IDrawObject_0.ShapeParam, class997_0.Int32_0);
                if (ucDrawingInputControlBase_0 != null)
                {
                    unitPoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, class997_0.IDrawObject_0);
                    _ = class997_0.IDrawObject_0.OnMouseDown(CurrentCanvas, unitPoint);
                }
                CurrentCanvas.DataModel.SetUndoRedoEditedNode(class997_0.IDrawObject_0.Id, class997_0.Int32_0, class997_0.UnitPoint_0, unitPoint);
                class997_0.IDrawObject_0.UpdateInRTree();
            }
        }

        private void method_9()
        {
            if (class996_0 != null && class996_0.Class997_0 != null)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                Class997 @class = class996_0.Class997_0;
                UnitPoint unitPoint_ = UndoRedoHelper.GetPointToEdit(@class.IDrawObject_0.ShapeParam, @class.Int32_0);
                if (ucDrawingInputControlBase_0 != null)
                {
                    unitPoint_ = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
                    method_11(unitPoint_, @class);
                }
                Method34(@class);
                method_10(CommonEnums.DrawingObjectPointType.StartPoint, unitPoint_, @class, class996_0.List_0);
                method_10(CommonEnums.DrawingObjectPointType.EndPoint, unitPoint_, @class, class996_0.List_1);
                CurrentCanvas.DataModel.UpdateRTree();
                CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
        }

        private void method_10(CommonEnums.DrawingObjectPointType drawingObjectPointType_0, UnitPoint unitPoint_1, Class997 class997_1, List<Class997> list_0)
        {
            if (!list_0.IsNullOrEmpty())
            {
                unitPoint_1 = Method30(drawingObjectPointType_0, unitPoint_1, class997_1);
                for (int i = 0; i < list_0.Count; i++)
                {
                    Class997 class997_2 = list_0[i];
                    method_11(unitPoint_1, class997_2);
                    Method34(class997_2);
                }
            }
        }

        private void method_11(UnitPoint unitPoint_1, Class997 class997_1)
        {
            if (class997_1 != null)
            {
                if (bool_3)
                {
                    _ = class997_1.IDrawObject_0.OnMouseDown(CurrentCanvas, unitPoint_1);
                }
                else if (class997_1.DrawingObjectPointType_0 == CommonEnums.DrawingObjectPointType.MidPoint)
                {
                    _ = class997_1.IDrawObject_0.OnMouseDown(CurrentCanvas, unitPoint_1);
                }
                else if (class997_1.EShape_0 == CommonEnums.eShape.Arc)
                {
                    class997_1.IDrawObject_0.ShapeParam = GetUpdatedArcParameter(class997_1.DrawingObjectPointType_0, unitPoint_1, class997_1.IDrawObject_0.ShapeParam as ArcParameter);
                }
                else
                {
                    _ = class997_1.IDrawObject_0.OnMouseDown(CurrentCanvas, unitPoint_1);
                }
            }
        }

        private void method_12()
        {
            if (bool_3)
            {
                method_13();
            }
            else
            {
                method_14();
            }
            UpdateGuideLine(bool3: false, MousePoint);
            CurrentCanvas.SetStatusBarMessage(CurrentCanvas.NewDrawingObject.GetInfoAsString());
            CurrentCanvas.DoInvalidate();
        }

        private void method_13()
        {
            if (class997_0 != null)
            {
                if (ucDrawingInputControlBase_0 != null)
                {
                    MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, class997_0.IDrawObject_0);
                }
                method_16(MousePoint, class997_0);
            }
        }

        private void method_14()
        {
            if (class996_0 != null && class996_0.Class997_0 != null)
            {
                if (ucDrawingInputControlBase_0 != null)
                {
                    MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, class996_0.Class997_0.IDrawObject_0);
                }
                method_16(MousePoint, class996_0.Class997_0);
                Method15(CommonEnums.DrawingObjectPointType.StartPoint, class996_0.Class997_0, class996_0.List_0);
                Method15(CommonEnums.DrawingObjectPointType.EndPoint, class996_0.Class997_0, class996_0.List_1);
            }
        }

        private void Method15(CommonEnums.DrawingObjectPointType drawingObjectPointType_0, Class997 class997_1, List<Class997> list_0)
        {
            if (!list_0.IsNullOrEmpty())
            {
                UnitPoint unitPoint_ = Method30(drawingObjectPointType_0, MousePoint, class997_1);
                for (int i = 0; i < list_0.Count; i++)
                {
                    method_16(unitPoint_, list_0[i]);
                }
            }
        }

        private void method_16(UnitPoint unitPoint_1, Class997 class997_1)
        {
            if (class997_1 != null)
            {
                if (bool_3)
                {
                    class997_1.IDrawObject_0.OnMouseMove(CurrentCanvas, unitPoint_1);
                }
                else if (class997_1.DrawingObjectPointType_0 == CommonEnums.DrawingObjectPointType.MidPoint)
                {
                    class997_1.IDrawObject_0.OnMouseMove(CurrentCanvas, unitPoint_1);
                }
                else if (class997_1.EShape_0 == CommonEnums.eShape.Arc)
                {
                    class997_1.IDrawObject_0.ShapeParam = GetUpdatedArcParameter(class997_1.DrawingObjectPointType_0, unitPoint_1, class997_1.IDrawObject_0.ShapeParam as ArcParameter);
                }
                else
                {
                    class997_1.IDrawObject_0.OnMouseMove(CurrentCanvas, unitPoint_1);
                }
            }
        }

        private void method_17(Key key_0)
        {
            if (key_0 != Key.Enter || ucDrawingInputControlBase_0 == null || (class997_0 == null && class996_0 == null))
            {
                return;
            }
            Class997? @class = bool_3 ? class997_0 : class996_0.Class997_0;
            if (@class != null)
            {
                ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, @class.IDrawObject_0, Key.Enter);
                if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
                {
                    method_7();
                }
            }
        }

        private void method_18()
        {
            Method21(class997_0);
        }

        private void Method19()
        {
            if (class996_0 != null)
            {
                Method21(class996_0.Class997_0);
                Method20(class996_0.List_0);
                Method20(class996_0.List_1);
            }
        }

        private static void Method20(List<Class997> list_0)
        {
            if (!list_0.IsNullOrEmpty())
            {
                for (int i = 0; i < list_0.Count; i++)
                {
                    Method21(list_0[i]);
                }
            }
        }

        private static void Method21(Class997 class997_1)
        {
            method_22(class997_1);
        }

        private static void method_22(Class997 class997_1)
        {
            if (class997_1 != null)
            {
                class997_1.IDrawObject_0.ShapeParam = class997_1.ClonedShapeParameter;
            }
        }

        private void method_23()
        {
            method_2(CurrentCanvas.NewDrawingObject);
            class997_0 = null;
            class996_0 = null;
            CurrentCanvas.DataModel.ObjectToEdit = null;
            CurrentCanvas.SetCommand(new NoneCommand());
            DeleteGuideLine();
        }

        private void method_24()
        {
            ucDrawingInputControlBase_0 = null;
            CurrentCanvas.HideDrawingInputControl?.Invoke();
        }

        private static bool method_25(CommonEnums.eShape eShape_0)
        {
            return eShape_0 != CommonEnums.eShape.JoinTool;
        }

        private Class996? Method26()
        {
            List<IDrawObject> list = Method33(CurrentCanvas.NewDrawingObject);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            Class997 @class = method_27(list);
            if (@class == null)
            {
                return null;
            }
            _ = list.Remove(@class.IDrawObject_0);
            CommonEnums.DrawingObjectPointType drawingObjectPointType_ = Method31(@class.UnitPoint_0, @class.IDrawObject_0);
            Tuple<List<Class997>, List<Class997>> tuple = method_28(drawingObjectPointType_, @class, list);
            Class996 class2 = new()
            {
                Class997_0 = @class,
                List_0 = tuple.Item1,
                List_1 = tuple.Item2
            };
            return class2;
        }

        private Class997? method_27(List<IDrawObject> list_0)
        {
            int num = 0;
            IDrawObject drawObject;
            while (true)
            {
                if (num < list_0.Count)
                {
                    drawObject = list_0[num];
                    if (drawObject != null)
                    {
                        int editPoint = drawObject.GetEditPoint(CurrentCanvas, CurrentCanvas.MousePoint);
                        if (editPoint >= 0)
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return null;
            }
            return method_35(drawObject);
        }

        private Tuple<List<Class997>, List<Class997>> method_28(CommonEnums.DrawingObjectPointType drawingObjectPointType_0, Class997 class997_1, List<IDrawObject> list_0)
        {
            List<Class997>? list = null;
            List<Class997>? item = null;
            switch (drawingObjectPointType_0)
            {
                case CommonEnums.DrawingObjectPointType.StartPoint:
                    list = method_29(class997_1.UnitPoint_0, list_0);
                    break;
                case CommonEnums.DrawingObjectPointType.MidPoint:
                    {
                        if (!method_32(class997_1.EShape_0))
                        {
                            break;
                        }
                        IDrawObject iDrawObject_ = class997_1.IDrawObject_0;
                        UnitPoint startPoint = ShapeHelper.GetStartPoint(iDrawObject_);
                        UnitPoint endPoint = ShapeHelper.GetEndPoint(iDrawObject_);
                        list = method_29(startPoint, list_0);
                        if (!list.IsNullOrEmpty())
                        {
                            list.ForEach(@class =>
                            {
                                _ = list_0.Remove(@class.IDrawObject_0);
                            });
                        }
                        item = method_29(endPoint, list_0);
                        break;
                    }
                case CommonEnums.DrawingObjectPointType.EndPoint:
                    item = method_29(class997_1.UnitPoint_0, list_0);
                    break;
                case CommonEnums.DrawingObjectPointType.CenterPoint:
                default:
                    break;
            }
            return Tuple.Create(list, item);
        }

        private List<Class997>? method_29(UnitPoint unitPoint_1, List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<Class997> list = [];
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject == null)
                {
                    continue;
                }
                bool flag;
                if (!(flag = ShapeHelper.IsObjectConnected(unitPoint_1, drawObject, bool0: false)))
                {
                    flag = ShapeHelper.IsObjectConnected(unitPoint_1, drawObject, bool0: true);
                }
                if (flag)
                {
                    int editPoint = drawObject.GetEditPoint(CurrentCanvas, unitPoint_1);
                    if (editPoint >= 0)
                    {
                        list.Add(method_35(drawObject));
                    }
                }
            }
            return list;
        }

        private static UnitPoint Method30(CommonEnums.DrawingObjectPointType drawingObjectPointType_0, UnitPoint unitPoint_1, Class997 class997_1)
        {
            if (class997_1.DrawingObjectPointType_0 == CommonEnums.DrawingObjectPointType.MidPoint && method_32(class997_1.EShape_0))
            {
                switch (drawingObjectPointType_0)
                {
                    case CommonEnums.DrawingObjectPointType.StartPoint:
                        return ShapeHelper.GetStartPoint(class997_1.IDrawObject_0);
                    case CommonEnums.DrawingObjectPointType.EndPoint:
                        return ShapeHelper.GetEndPoint(class997_1.IDrawObject_0);
                    case CommonEnums.DrawingObjectPointType.MidPoint:
                    case CommonEnums.DrawingObjectPointType.CenterPoint:
                    default:
                        break;
                }
            }
            return unitPoint_1;
        }

        private static CommonEnums.DrawingObjectPointType Method31(UnitPoint unitPoint_1, IDrawObject idrawObject_0)
        {
            return ShapeHelper.Smethod66(idrawObject_0, unitPoint_1)
                ? CommonEnums.DrawingObjectPointType.StartPoint
                : ShapeHelper.Smethod67(idrawObject_0, unitPoint_1)
                ? CommonEnums.DrawingObjectPointType.EndPoint
                : CommonEnums.DrawingObjectPointType.MidPoint;
        }

        private static bool method_32(CommonEnums.eShape eShape_0)
        {
            return eShape_0 switch
            {
                CommonEnums.eShape.Arc or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 => true,
                CommonEnums.eShape.Line => throw new NotImplementedException(),
                CommonEnums.eShape.Circle => throw new NotImplementedException(),
                CommonEnums.eShape.Rectangle => throw new NotImplementedException(),
                CommonEnums.eShape.Ellipse => throw new NotImplementedException(),
                CommonEnums.eShape.PolyLine => throw new NotImplementedException(),
                CommonEnums.eShape.Polygon => throw new NotImplementedException(),
                CommonEnums.eShape.Text => throw new NotImplementedException(),
                CommonEnums.eShape.ClosedShape => throw new NotImplementedException(),
                CommonEnums.eShape.LeadInLeadOut => throw new NotImplementedException(),
                CommonEnums.eShape.CAMShape => throw new NotImplementedException(),
                CommonEnums.eShape.CuttingTool => throw new NotImplementedException(),
                CommonEnums.eShape.BezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.PolyBezierCurve => throw new NotImplementedException(),
                CommonEnums.eShape.Remnant => throw new NotImplementedException(),
                CommonEnums.eShape.Curve => throw new NotImplementedException(),
                CommonEnums.eShape.Dimension => throw new NotImplementedException(),
                CommonEnums.eShape.Insert => throw new NotImplementedException(),
                CommonEnums.eShape.Spline => throw new NotImplementedException(),
                CommonEnums.eShape.MText => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingHeightWidth => throw new NotImplementedException(),
                CommonEnums.eShape.RectangleUsingStartPointEndPoint => throw new NotImplementedException(),
                CommonEnums.eShape.LineUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.CircleUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.PolygonUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.EllipseUsingInputDialog => throw new NotImplementedException(),
                CommonEnums.eShape.ErrorTool => throw new NotImplementedException(),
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
                CommonEnums.eShape.Image => throw new NotImplementedException(),
                CommonEnums.eShape.TextMark => throw new NotImplementedException(),
                _ => false,
            };
        }

        private static List<IDrawObject>? Method33(IDrawObject idrawObject_0)
        {
            CommonEnums.eShape objectType = idrawObject_0.ObjectType;
            return objectType == CommonEnums.eShape.JoinTool ? [.. (idrawObject_0.ShapeParam as JointToolParameter).DrawingObjects] : null;
        }

        private static ArcParameter GetUpdatedArcParameter(CommonEnums.DrawingObjectPointType pointToUpdate, UnitPoint newPoint, ArcParameter arcParameter)
        {
            UnitPoint p = UnitPoint.Empty;
            UnitPoint p2 = UnitPoint.Empty;
            switch (pointToUpdate)
            {
                case CommonEnums.DrawingObjectPointType.StartPoint:
                    p = newPoint;
                    p2 = arcParameter.EndPoint;
                    break;
                case CommonEnums.DrawingObjectPointType.EndPoint:
                    p = arcParameter.StartPoint;
                    p2 = newPoint;
                    break;
                case CommonEnums.DrawingObjectPointType.MidPoint:
                case CommonEnums.DrawingObjectPointType.CenterPoint:
                default:
                    break;
            }
            Arc3Parameter arc3Parameter = new(CommonEnums.eArc3Type.kArc3P132, p, newPoint, p2)
            {
                Direction = arcParameter.Direction
            };
            Arc3Parameter arc3Parameter2 = arc3Parameter;
            return new ArcParameter(arc3Parameter2.CenterPoint, arc3Parameter2.Radius, arc3Parameter2.P1, arc3Parameter2.P3, arc3Parameter2.Direction);
        }

        private void Method34(Class997 class997_1)
        {
            if (class997_1 != null)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoNodeMoveMultiple(class997_1.IDrawObject_0, class997_1.ClonedShapeParameter, class997_1.IDrawObject_0.ShapeParam));
                class997_1.IDrawObject_0.UpdateInRTree();
            }
        }

        private static Class997 method_35(IDrawObject idrawObject_0)
        {
            Class997 @class = new()
            {
                Int32_0 = idrawObject_0.PointToEdit,
                UnitPoint_0 = UndoRedoHelper.GetPointToEdit(idrawObject_0.ShapeParam, idrawObject_0.PointToEdit),
                IDrawObject_0 = idrawObject_0,
                ClonedShapeParameter = idrawObject_0.ShapeParam.CloneParameter(),
                EShape_0 = idrawObject_0.ObjectType
            };
            Class997 class2 = @class;
            class2.DrawingObjectPointType_0 = Method31(class2.UnitPoint_0, class2.IDrawObject_0);
            return class2;
        }
    }
}
