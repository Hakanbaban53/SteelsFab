using System;
using System.Collections.Generic;
using System.Linq;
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
            [CompilerGenerated]
            private Class997 class997_0;

            [CompilerGenerated]
            private List<Class997> list_0;

            [CompilerGenerated]
            private List<Class997> list_1;

            public Class997 Class997_0
            {
                [CompilerGenerated]
                get
                {
                    return class997_0;
                }
                [CompilerGenerated]
                set
                {
                    class997_0 = value;
                }
            }

            public List<Class997> List_0
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public List<Class997> List_1
            {
                [CompilerGenerated]
                get
                {
                    return list_1;
                }
                [CompilerGenerated]
                set
                {
                    list_1 = value;
                }
            }
        }

        private class Class997
        {
            [CompilerGenerated]
            private int int_0;

            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [CompilerGenerated]
            private IDrawObject idrawObject_0;

            [CompilerGenerated]
            private Envelope envelope_0;

            [CompilerGenerated]
            private CommonEnums.eShape eShape_0;

            [CompilerGenerated]
            private CommonEnums.DrawingObjectPointType drawingObjectPointType_0;

            public int Int32_0
            {
                [CompilerGenerated]
                get
                {
                    return int_0;
                }
                [CompilerGenerated]
                set
                {
                    int_0 = value;
                }
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_0;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_0 = value;
                }
            }

            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get
                {
                    return idrawObject_0;
                }
                [CompilerGenerated]
                set
                {
                    idrawObject_0 = value;
                }
            }

            public IShapeParameter ClonedShapeParameter { get; set; }

            public CommonEnums.eShape EShape_0
            {
                [CompilerGenerated]
                get
                {
                    return eShape_0;
                }
                [CompilerGenerated]
                set
                {
                    eShape_0 = value;
                }
            }

            public CommonEnums.DrawingObjectPointType DrawingObjectPointType_0
            {
                [CompilerGenerated]
                get
                {
                    return drawingObjectPointType_0;
                }
                [CompilerGenerated]
                set
                {
                    drawingObjectPointType_0 = value;
                }
            }
        }

        private Class997 class997_0;

        private Class996 class996_0;

        private UcDrawingInputControlBase ucDrawingInputControlBase_0;

        private bool bool_3;

        private ICanvasLayer icanvasLayer_0;

        public EditDrawingNodesCommand()
        {
            CaptureSnapPoint = true;
            CanCompleteExecution = true;
        }

        public EditDrawingNodesCommand(UcDrawingInputControlBase ucDrawingInputControlBase_1)
            : this()
        {
            ucDrawingInputControlBase_0 = ucDrawingInputControlBase_1;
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
                method_19();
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
            if (icanvasLayer_0 != null)
            {
                icanvasLayer_0.AddObject(idrawObject_0);
            }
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
            class996_0 = method_26();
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
                        LineParameter lineParameter = class997_1.IDrawObject_0.ShapeParam as LineParameter;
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
                        RectangleParameter rectangleParameter = class997_1.IDrawObject_0.ShapeParam as RectangleParameter;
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
                        if (class997_1.Int32_0 == 2)
                        {
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                        }
                        else
                        {
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        }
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
                        Arc3Parameter arc3Parameter = class997_1.IDrawObject_0.ShapeParam as Arc3Parameter;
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
                        Arc3Parameter arc3Parameter = class997_1.IDrawObject_0.ShapeParam as Arc3Parameter;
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
            if (CurrentCanvas.NewDrawingObject != null)
            {
                CurrentCanvas.NewDrawingObject.ShapeParam.SetDirty(isDirty: true);
            }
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
                    class997_0.IDrawObject_0.OnMouseDown(CurrentCanvas, unitPoint);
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
                method_34(@class);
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
                unitPoint_1 = method_30(drawingObjectPointType_0, unitPoint_1, class997_1);
                for (int i = 0; i < list_0.Count; i++)
                {
                    Class997 class997_2 = list_0[i];
                    method_11(unitPoint_1, class997_2);
                    method_34(class997_2);
                }
            }
        }

        private void method_11(UnitPoint unitPoint_1, Class997 class997_1)
        {
            if (class997_1 != null)
            {
                if (bool_3)
                {
                    class997_1.IDrawObject_0.OnMouseDown(CurrentCanvas, unitPoint_1);
                }
                else if (class997_1.DrawingObjectPointType_0 == CommonEnums.DrawingObjectPointType.MidPoint)
                {
                    class997_1.IDrawObject_0.OnMouseDown(CurrentCanvas, unitPoint_1);
                }
                else if (class997_1.EShape_0 == CommonEnums.eShape.Arc)
                {
                    class997_1.IDrawObject_0.ShapeParam = GetUpdatedArcParameter(class997_1.DrawingObjectPointType_0, unitPoint_1, class997_1.IDrawObject_0.ShapeParam as ArcParameter);
                }
                else
                {
                    class997_1.IDrawObject_0.OnMouseDown(CurrentCanvas, unitPoint_1);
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
            UpdateGuideLine(bool_3: false, MousePoint);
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
                method_15(CommonEnums.DrawingObjectPointType.StartPoint, class996_0.Class997_0, class996_0.List_0);
                method_15(CommonEnums.DrawingObjectPointType.EndPoint, class996_0.Class997_0, class996_0.List_1);
            }
        }

        private void method_15(CommonEnums.DrawingObjectPointType drawingObjectPointType_0, Class997 class997_1, List<Class997> list_0)
        {
            if (!list_0.IsNullOrEmpty())
            {
                UnitPoint unitPoint_ = method_30(drawingObjectPointType_0, MousePoint, class997_1);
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
            Class997 @class = bool_3 ? class997_0 : class996_0.Class997_0;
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
            method_21(class997_0);
        }

        private void method_19()
        {
            if (class996_0 != null)
            {
                method_21(class996_0.Class997_0);
                method_20(class996_0.List_0);
                method_20(class996_0.List_1);
            }
        }

        private void method_20(List<Class997> list_0)
        {
            if (!list_0.IsNullOrEmpty())
            {
                for (int i = 0; i < list_0.Count; i++)
                {
                    method_21(list_0[i]);
                }
            }
        }

        private void method_21(Class997 class997_1)
        {
            method_22(class997_1);
        }

        private void method_22(Class997 class997_1)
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
            if (CurrentCanvas.HideDrawingInputControl != null)
            {
                CurrentCanvas.HideDrawingInputControl();
            }
        }

        private bool method_25(CommonEnums.eShape eShape_0)
        {
            if (eShape_0 == CommonEnums.eShape.JoinTool)
            {
                return false;
            }
            return true;
        }

        private Class996 method_26()
        {
            List<IDrawObject> list = method_33(CurrentCanvas.NewDrawingObject);
            if (list.IsNullOrEmpty())
            {
                return null;
            }
            Class997 @class = method_27(list);
            if (@class == null)
            {
                return null;
            }
            list.Remove(@class.IDrawObject_0);
            CommonEnums.DrawingObjectPointType drawingObjectPointType_ = method_31(@class.UnitPoint_0, @class.IDrawObject_0);
            Tuple<List<Class997>, List<Class997>> tuple = method_28(drawingObjectPointType_, @class, list);
            Class996 class2 = new();
            class2.Class997_0 = @class;
            class2.List_0 = tuple.Item1;
            class2.List_1 = tuple.Item2;
            return class2;
        }

        private Class997 method_27(List<IDrawObject> list_0)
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
            List<Class997> list = null;
            List<Class997> item = null;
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
                            list.ForEach((Class997 @class) =>
                            {
                                list_0.Remove(@class.IDrawObject_0);
                            });
                        }
                        item = method_29(endPoint, list_0);
                        break;
                    }
                case CommonEnums.DrawingObjectPointType.EndPoint:
                    item = method_29(class997_1.UnitPoint_0, list_0);
                    break;
            }
            return Tuple.Create(list, item);
        }

        private List<Class997> method_29(UnitPoint unitPoint_1, List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<Class997> list = new();
            for (int i = 0; i < list_0.Count; i++)
            {
                IDrawObject drawObject = list_0[i];
                if (drawObject == null)
                {
                    continue;
                }
                bool flag;
                if (!(flag = ShapeHelper.IsObjectConnected(unitPoint_1, drawObject, bool_0: false)))
                {
                    flag = ShapeHelper.IsObjectConnected(unitPoint_1, drawObject, bool_0: true);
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

        private UnitPoint method_30(CommonEnums.DrawingObjectPointType drawingObjectPointType_0, UnitPoint unitPoint_1, Class997 class997_1)
        {
            if (class997_1.DrawingObjectPointType_0 == CommonEnums.DrawingObjectPointType.MidPoint && method_32(class997_1.EShape_0))
            {
                switch (drawingObjectPointType_0)
                {
                    case CommonEnums.DrawingObjectPointType.StartPoint:
                        return ShapeHelper.GetStartPoint(class997_1.IDrawObject_0);
                    case CommonEnums.DrawingObjectPointType.EndPoint:
                        return ShapeHelper.GetEndPoint(class997_1.IDrawObject_0);
                }
            }
            return unitPoint_1;
        }

        private CommonEnums.DrawingObjectPointType method_31(UnitPoint unitPoint_1, IDrawObject idrawObject_0)
        {
            if (ShapeHelper.smethod_66(idrawObject_0, unitPoint_1))
            {
                return CommonEnums.DrawingObjectPointType.StartPoint;
            }
            if (ShapeHelper.smethod_67(idrawObject_0, unitPoint_1))
            {
                return CommonEnums.DrawingObjectPointType.EndPoint;
            }
            return CommonEnums.DrawingObjectPointType.MidPoint;
        }

        private bool method_32(CommonEnums.eShape eShape_0)
        {
            switch (eShape_0)
            {
                default:
                    return false;
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Arc2:
                case CommonEnums.eShape.Arc3:
                    return true;
            }
        }

        private List<IDrawObject> method_33(IDrawObject idrawObject_0)
        {
            CommonEnums.eShape objectType = idrawObject_0.ObjectType;
            if (objectType == CommonEnums.eShape.JoinTool)
            {
                return (idrawObject_0.ShapeParam as JointToolParameter).DrawingObjects.ToList();
            }
            return null;
        }

        private ArcParameter GetUpdatedArcParameter(CommonEnums.DrawingObjectPointType pointToUpdate, UnitPoint newPoint, ArcParameter arcParameter)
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
            }
            Arc3Parameter arc3Parameter = new(CommonEnums.eArc3Type.kArc3P132, p, newPoint, p2);
            arc3Parameter.Direction = arcParameter.Direction;
            Arc3Parameter arc3Parameter2 = arc3Parameter;
            return new ArcParameter(arc3Parameter2.CenterPoint, arc3Parameter2.Radius, arc3Parameter2.P1, arc3Parameter2.P3, arc3Parameter2.Direction);
        }

        private void method_34(Class997 class997_1)
        {
            if (class997_1 != null)
            {
                CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoNodeMoveMultiple(class997_1.IDrawObject_0, class997_1.ClonedShapeParameter, class997_1.IDrawObject_0.ShapeParam));
                class997_1.IDrawObject_0.UpdateInRTree();
            }
        }

        private Class997 method_35(IDrawObject idrawObject_0)
        {
            Class997 @class = new();
            @class.Int32_0 = idrawObject_0.PointToEdit;
            @class.UnitPoint_0 = UndoRedoHelper.GetPointToEdit(idrawObject_0.ShapeParam, idrawObject_0.PointToEdit);
            @class.IDrawObject_0 = idrawObject_0;
            @class.ClonedShapeParameter = idrawObject_0.ShapeParam.CloneParameter();
            @class.EShape_0 = idrawObject_0.ObjectType;
            Class997 class2 = @class;
            class2.DrawingObjectPointType_0 = method_31(class2.UnitPoint_0, class2.IDrawObject_0);
            return class2;
        }
    }
}
