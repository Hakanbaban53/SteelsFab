using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Input;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class RotateCadCommand : BaseCommand
    {
        private List<IDrawObject> list_0 = new();

        private List<CompositeDimensionTool> list_1 = new();

        private List<IDrawObject> list_2 = new();

        private double double_0 = double.NaN;

        private UcDrawingInputControlBase ucDrawingInputControlBase_0;
        private bool enteringAngle;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        private double _ReferenceLineAngle
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        private double _RotationAngle
        {
            [CompilerGenerated]
            get
            {
                return double_2;
            }
            [CompilerGenerated]
            set
            {
                double_2 = value;
            }
        }

        private UnitPoint _ReferencePoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_1;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_1 = value;
            }
        }

        public RotateCadCommand()
        {
            CaptureSnapPoint = true;
        }

        public RotateCadCommand(UcDrawingInputControlBase ucDrawingInputControlBase_1)
        {
            CaptureSnapPoint = true;
            CanCompleteExecution = true;
            ucDrawingInputControlBase_0 = ucDrawingInputControlBase_1;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                method_1();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!enteringAngle && CanExecute())
            {
                MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        method_3();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        method_8();
                        break;
                    case CommandEnums.CommandSenderType.MouseDownRight:
                        _ = EnterAngleAsync();
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        break;
                }
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.KeySenderType keySenderType, Key key)
        {
            if (!enteringAngle && CanExecute())
            {
                MousePoint = mousePoint;
                if (keySenderType == CommandEnums.KeySenderType.KeyDown)
                {
                    method_10(key);
                }
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Complete()
        {
            method_10(Key.Enter);
        }

        public override void Cancel()
        {
            method_15();
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0 && ManualNesting.CurrentShape == null && CurrentCanvas.MCommandHelper.CopyOfCAMShapes.Count == 0)
            {
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"),
                    CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return false;
            }
            return true;
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("ROTATECAD");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string prompt = CurrentCanvas.PresentPropertyGrid == null ? "RIGHT_CLICK_THE_MOUSE" : "INPUT_ROTATE_ANGLE";
                    string_ = CurrentCanvas.GetStatusBarMessage(prompt) + " | " + CurrentCanvas.GetStatusBarMessage("REFERENCE_POINT") + " = " + _ReferencePoint.X.RoundToThreePrecision() + " : " + _ReferencePoint.Y.RoundToThreePrecision() + " | " + CurrentCanvas.GetStatusBarMessage("ROTATION_ANGLE") + ": " + _ReferenceLineAngle;
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_ROTATE_ANGLE");
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        private void method_1()
        {
            List<IDrawObject> list = CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension).ToList();
            if (list.IsNullOrEmpty())
            {
                return;
            }
            List<CompositeDimensionTool> allDimensionShapes = CurrentCanvas.GetAllDimensionShapes();
            Dictionary<CompositeDimensionTool, object> dictionary = new();
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                IDrawObject item = drawObject.Clone();
                List<CompositeDimensionTool> list2 = DimensionHelper.FindAssociatedDimensions(drawObject, allDimensionShapes);
                if (!list2.IsNullOrEmpty())
                {
                    foreach (CompositeDimensionTool item2 in list2)
                    {
                        if (!dictionary.ContainsKey(item2))
                        {
                            dictionary.Add(item2, null);
                        }
                    }
                }
                list_0.Add(drawObject);
                list_2.Add(item);
            }
            if (!dictionary.IsNullOrEmpty())
            {
                list_1.AddRange(dictionary.Keys);
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, list_2);
        }

        private void method_3()
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                if (ucDrawingInputControlBase_0 != null)
                {
                    MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
                }
                CreateGuideLine(MousePoint, MousePoint);
                if (GuideLine != null)
                {
                    _ReferencePoint = GuideLine.LineParam.StartPoint;
                    double_0 = LineHelper.LineAngle(GuideLine.LineParam.StartPoint, GuideLine.LineParam.EndPoint);
                }
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                if (ucDrawingInputControlBase_0 != null)
                {
                    ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, null);
                }
            }
            else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                method_14();
            }
        }

        internal async Task<bool> EnterAngleAsync()
        {
            if (enteringAngle || CurrentCanvas?.CurrentCommand != this ||
                CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
            {
                return false;
            }

            enteringAngle = true;
            try
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                Rotation rotation = new() { Degree = Math.Round(double_0, 0) };
                bool accepted;
                if (CurrentCanvas.PresentPropertyGrid != null)
                {
                    accepted = await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.RotateWithAngle, rotation);
                }
                else
                {
                    accepted = new FrmInputDialog { SelectedObject = rotation }.ShowModal();
                }

                if (CurrentCanvas.CurrentCommand != this)
                {
                    return false;
                }

                if (!accepted)
                {
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                    return false;
                }
                _RotationAngle = rotation.Degree;
                method_14();
                return true;
            }
            finally
            {
                enteringAngle = false;
            }
        }

        private void method_8()
        {
            if (CurrentCanvas.DataModel.SelectedObjects.Count() == 0)
            {
                return;
            }
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
            {
                if (ucDrawingInputControlBase_0 != null)
                {
                    MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
                }
                CurrentCanvas.DoInvalidate();
                return;
            }
            if (CurrentCanvas.CanDrawStraight)
            {
                MousePoint = CanvasCommandHelper.GetAngleSnapPoints(GuideLine.LineParam.StartPoint, MousePoint);
            }
            if (CurrentCanvas.CanRotateWithInterval)
            {
                MousePoint = CanvasCommandHelper.GetAngleSnapPointsAtInterval(GuideLine.LineParam.StartPoint, MousePoint, 5.0);
            }
            if (ucDrawingInputControlBase_0 != null)
            {
                MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
            }
            UpdateGuideLine(bool_3: false, MousePoint);
            if (GuideLine.LineParam.Length <= 0.0)
            {
                ShowCommandStatus(CurrentCommandStatusExtended);
                CurrentCanvas.DoInvalidate();
                return;
            }
            double angle = GuideLine.LineParam.Angle;
            double num = angle - double_0;
            double_0 = angle;
            _ReferenceLineAngle = Math.Round(angle, 0);
            _RotationAngle += num;
            ShowCommandStatus(CurrentCommandStatusExtended);
            CurrentCanvas.DoInvalidate();
        }

        private void method_10(Key key_0)
        {
            if (key_0 == Key.Enter && ucDrawingInputControlBase_0 != null)
            {
                ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, null, Key.Enter);
                if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
                {
                    method_8();
                    method_3();
                }
                else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && ucDrawingInputControlBase_0.CanStartOnKeyDown())
                {
                    UnitPoint mousePoint = MousePoint;
                    method_3();
                    MousePoint = mousePoint;
                    method_8();
                }
            }
        }

        private void method_14()
        {
            ucDrawingInputControlBase_0 = null;
            DeleteGuideLine();
            CurrentCanvas.DataModel.ClearTemporaryLayer();
            foreach (IDrawObject item in list_0)
            {
                item.IsRotateObject = false;
                item.RotateShape(_RotationAngle, _ReferencePoint);
                item.UpdateInRTree();
            }
            foreach (CompositeDimensionTool item2 in list_1)
            {
                item2.RotateDimension(_RotationAngle, _ReferencePoint);
                item2.UpdateInRTree();
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCAD(_RotationAngle, _ReferencePoint, list_0));
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCompositeDimension(_RotationAngle, _ReferencePoint, list_1));
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CurrentCanvas.DataModel.UpdateRTree();
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DoInvalidate();
            list_0 = new List<IDrawObject>();
            list_1 = new List<CompositeDimensionTool>();
        }

        private void method_15()
        {
            DeleteGuideLine();
            ucDrawingInputControlBase_0 = null;
            CurrentCanvas.DataModel.ClearTemporaryLayer();
            CurrentCanvas.DataModel.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.IsRotateObject = false;
            });
            list_0 = new List<IDrawObject>();
            list_1 = new List<CompositeDimensionTool>();
            list_2 = new List<IDrawObject>();
        }

    }
}
