using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Input;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class RotateCadCommand : BaseCommand
    {
        private List<IDrawObject> list_0 = [];

        private List<CompositeDimensionTool> list_1 = [];

        private List<IDrawObject> list_2 = [];

        private double double_0 = double.NaN;

        private UcDrawingInputControlBase? ucDrawingInputControlBase_0;
        private bool enteringAngle;
        [CompilerGenerated]
        private UnitPoint unitPoint_1;

        [field: CompilerGenerated]
        private double ReferenceLineAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private double RotationAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        private UnitPoint ReferencePoint
        {
            [CompilerGenerated]
            get => unitPoint_1; [CompilerGenerated]
            set => unitPoint_1 = value;
        }

        public RotateCadCommand()
        {
            CaptureSnapPoint = true;
        }

        public RotateCadCommand(UcDrawingInputControlBase ucDrawingInputControlBase1)
        {
            CaptureSnapPoint = true;
            CanCompleteExecution = true;
            ucDrawingInputControlBase_0 = ucDrawingInputControlBase1;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                Method_1();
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
                        Method3();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        Method8();
                        break;
                    case CommandEnums.CommandSenderType.MouseDownRight:
                        _ = EnterAngleAsync();
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        break;
                    case CommandEnums.CommandSenderType.None:
                    default:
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
                    Method10(key);
                }
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Complete()
        {
            Method10(Key.Enter);
        }

        public override void Cancel()
        {
            Method15();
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
                    string_ = CurrentCanvas.GetStatusBarMessage(prompt) + " | " + CurrentCanvas.GetStatusBarMessage("REFERENCE_POINT") + " = " + ReferencePoint.X.RoundToThreePrecision() + " : " + ReferencePoint.Y.RoundToThreePrecision() + " | " + CurrentCanvas.GetStatusBarMessage("ROTATION_ANGLE") + ": " + ReferenceLineAngle;
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_ROTATE_ANGLE");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        private void Method_1()
        {
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Dimension)];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            List<CompositeDimensionTool>? allDimensionShapes = CurrentCanvas.GetAllDimensionShapes();
            HashSet<CompositeDimensionTool> dictionary = [];
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                IDrawObject item = drawObject.Clone();
                List<CompositeDimensionTool> list2 = DimensionHelper.FindAssociatedDimensions(drawObject, allDimensionShapes);
                if (!list2.IsNullOrEmpty())
                {
                    foreach (CompositeDimensionTool item2 in list2)
                    {
                        _ = dictionary.Add(item2);
                    }
                }
                list_0.Add(drawObject);
                list_2.Add(item);
            }
            if (!dictionary.IsNullOrEmpty())
            {
                list_1.AddRange(dictionary);
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, list_2);
        }

        private void Method3()
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                if (ucDrawingInputControlBase_0 != null)
                {
                    MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
                }
                CreateGuideLine(MousePoint, MousePoint);
                if (GuideLine is { } guideLine)
                {
                    ReferencePoint = guideLine.LineParam.StartPoint;
                    double_0 = LineHelper.LineAngle(guideLine.LineParam.StartPoint, guideLine.LineParam.EndPoint);
                }
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                ucDrawingInputControlBase_0?.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, null);
            }
            else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                Method14();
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
                bool accepted = CurrentCanvas.PresentPropertyGrid != null
                    ? await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.RotateWithAngle, rotation).ConfigureAwait(true)
                    : new FrmInputDialog { SelectedObject = rotation }.ShowModal();
                if (CurrentCanvas.CurrentCommand != this)
                {
                    return false;
                }

                if (!accepted)
                {
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                    return false;
                }
                RotationAngle = rotation.Degree;
                Method14();
                return true;
            }
            finally
            {
                enteringAngle = false;
            }
        }

        private void Method8()
        {
            if (!CurrentCanvas.DataModel.SelectedObjects.Any())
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
            if (GuideLine is not { } guideLine)
            {
                return;
            }

            if (CurrentCanvas.CanDrawStraight)
            {
                MousePoint = CanvasCommandHelper.GetAngleSnapPoints(guideLine.LineParam.StartPoint, MousePoint);
            }
            if (CurrentCanvas.CanRotateWithInterval)
            {
                MousePoint = CanvasCommandHelper.GetAngleSnapPointsAtInterval(guideLine.LineParam.StartPoint, MousePoint, 5.0);
            }
            if (ucDrawingInputControlBase_0 != null)
            {
                MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
            }
            UpdateGuideLine(bool3: false, MousePoint);
            if (guideLine.LineParam.Length <= 0.0)
            {
                ShowCommandStatus(CurrentCommandStatusExtended);
                CurrentCanvas.DoInvalidate();
                return;
            }
            double angle = guideLine.LineParam.Angle;
            double num = angle - double_0;
            double_0 = angle;
            ReferenceLineAngle = Math.Round(angle, 0);
            RotationAngle += num;
            ShowCommandStatus(CurrentCommandStatusExtended);
            CurrentCanvas.DoInvalidate();
        }

        private void Method10(Key key_0)
        {
            if (key_0 == Key.Enter && ucDrawingInputControlBase_0 != null)
            {
                ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, null, Key.Enter);
                if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
                {
                    Method8();
                    Method3();
                }
                else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && ucDrawingInputControlBase_0.CanStartOnKeyDown())
                {
                    UnitPoint mousePoint = MousePoint;
                    Method3();
                    MousePoint = mousePoint;
                    Method8();
                }
            }
        }

        private void Method14()
        {
            ucDrawingInputControlBase_0 = null;
            DeleteGuideLine();
            CurrentCanvas.DataModel.ClearTemporaryLayer();
            foreach (IDrawObject item in list_0)
            {
                item.IsRotateObject = false;
                item.RotateShape(RotationAngle, ReferencePoint);
                item.UpdateInRTree();
            }
            foreach (CompositeDimensionTool item2 in list_1)
            {
                item2.RotateDimension(RotationAngle, ReferencePoint);
                item2.UpdateInRTree();
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCAD(RotationAngle, ReferencePoint, list_0));
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCompositeDimension(RotationAngle, ReferencePoint, list_1));
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CurrentCanvas.DataModel.UpdateRTree();
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DoInvalidate();
            list_0 = [];
            list_1 = [];
        }

        private void Method15()
        {
            DeleteGuideLine();
            ucDrawingInputControlBase_0 = null;
            CurrentCanvas.DataModel.ClearTemporaryLayer();
            CurrentCanvas.DataModel.DrawingObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.IsRotateObject = false;
            });
            list_0 = [];
            list_1 = [];
            list_2 = [];
        }

    }
}
