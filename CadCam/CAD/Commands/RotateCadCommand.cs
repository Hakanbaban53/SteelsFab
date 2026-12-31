using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Input;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class RotateCadCommand : BaseCommand
    {
        private List<IDrawObject> drawObjects = [];

        private List<CompositeDimensionTool> compositeDimensions = [];

        private List<IDrawObject> previews = [];

        private double lastGuideAngle = double.NaN;

        private UcDrawingInputControlBase? ucDrawingInputControlBase;
        private bool enteringAngle;
        private UnitPoint unitPoint;

        private double ReferenceLineAngle { get; set; }

        private double RotationAngle { get; set; }

        private UnitPoint ReferencePoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public RotateCadCommand()
        {
            CaptureSnapPoint = true;
        }

        public RotateCadCommand(UcDrawingInputControlBase inputControl)
        {
            CaptureSnapPoint = true;
            CanCompleteExecution = true;
            ucDrawingInputControlBase = inputControl;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                CloneSelectionForPreview();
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
                        HandleClick();
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        PreviewRotation();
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
                    HandleKey(key);
                }
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Complete()
        {
            HandleKey(Key.Enter);
        }

        public override void Cancel()
        {
            Reset();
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
            string message = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("ROTATECAD");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    message = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    message = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string prompt = CurrentCanvas.PresentPropertyGrid == null ? "RIGHT_CLICK_THE_MOUSE" : "INPUT_ROTATE_ANGLE";
                    message = CurrentCanvas.GetStatusBarMessage(prompt) + " | " + CurrentCanvas.GetStatusBarMessage("REFERENCE_POINT") + " = " + ReferencePoint.X.RoundToThreePrecision() + " : " + ReferencePoint.Y.RoundToThreePrecision() + " | " + CurrentCanvas.GetStatusBarMessage("ROTATION_ANGLE") + ": " + ReferenceLineAngle;
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    message = CurrentCanvas.GetStatusBarMessage("INPUT_ROTATE_ANGLE");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, message);
        }

        private void CloneSelectionForPreview()
        {
            List<IDrawObject> selection = [.. CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Dimension)];
            if (selection.IsNullOrEmpty())
            {
                return;
            }
            List<CompositeDimensionTool>? allDimensionShapes = CurrentCanvas.GetAllDimensionShapes();
            HashSet<CompositeDimensionTool> dimensions = [];
            for (int i = 0; i < selection.Count; i++)
            {
                IDrawObject original = selection[i];
                IDrawObject preview = original.Clone();
                List<CompositeDimensionTool> associatedDimensions = DimensionHelper.FindAssociatedDimensions(original, allDimensionShapes);
                if (!associatedDimensions.IsNullOrEmpty())
                {
                    foreach (CompositeDimensionTool compositeDimension in associatedDimensions)
                    {
                        _ = dimensions.Add(compositeDimension);
                    }
                }
                drawObjects.Add(original);
                previews.Add(preview);
            }
            if (!dimensions.IsNullOrEmpty())
            {
                compositeDimensions.AddRange(dimensions);
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, previews);
        }

        private void HandleClick()
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                if (ucDrawingInputControlBase != null)
                {
                    MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
                }
                CreateGuideLine(MousePoint, MousePoint);
                if (GuideLine is { } guideLine)
                {
                    ReferencePoint = guideLine.LineParam.StartPoint;
                    lastGuideAngle = LineHelper.LineAngle(guideLine.LineParam.StartPoint, guideLine.LineParam.EndPoint);
                }
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                ucDrawingInputControlBase?.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, null);
            }
            else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                ApplyRotation();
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
                Rotation rotation = new() { Degree = Math.Round(lastGuideAngle, 0) };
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
                ApplyRotation();
                return true;
            }
            finally
            {
                enteringAngle = false;
            }
        }

        private void PreviewRotation()
        {
            if (!CurrentCanvas.DataModel.SelectedObjects.Any())
            {
                return;
            }
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
            {
                if (ucDrawingInputControlBase != null)
                {
                    MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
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
            if (ucDrawingInputControlBase != null)
            {
                MousePoint = ucDrawingInputControlBase.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
            }
            UpdateGuideLine(isTemporary: false, MousePoint);
            if (guideLine.LineParam.Length <= 0.0)
            {
                ShowCommandStatus(CurrentCommandStatusExtended);
                CurrentCanvas.DoInvalidate();
                return;
            }
            // Keep the typed angle exact: deriving it from a very short rounded guide can
            // introduce a visible error on large parts.
            double angle = ucDrawingInputControlBase is UcRotateInputControlBase rotationInput &&
                rotationInput.Angle.Status == CommandEnums.InputPropertyStatus.Locked
                ? rotationInput.Angle.Value : guideLine.LineParam.Angle;
            double delta = angle - lastGuideAngle;
            lastGuideAngle = angle;
            ReferenceLineAngle = Math.Round(angle, 0);
            RotationAngle += delta;
            ShowCommandStatus(CurrentCommandStatusExtended);
            CurrentCanvas.DoInvalidate();
        }

        private void HandleKey(Key key)
        {
            if (key == Key.Enter && ucDrawingInputControlBase != null)
            {
                ucDrawingInputControlBase.OnKeyDown(CurrentCommandStatusExtended, MousePoint, null, Key.Enter);
                if (ucDrawingInputControlBase.CanCompleteOnKeyDown())
                {
                    PreviewRotation();
                    HandleClick();
                }
                else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && ucDrawingInputControlBase.CanStartOnKeyDown())
                {
                    UnitPoint mousePoint = MousePoint;
                    HandleClick();
                    MousePoint = mousePoint;
                    PreviewRotation();
                }
            }
        }

        private void ApplyRotation()
        {
            ucDrawingInputControlBase = null;
            DeleteGuideLine();
            CurrentCanvas.DataModel.ClearTemporaryLayer();
            Rotate(CurrentCanvas, drawObjects, compositeDimensions, RotationAngle, ReferencePoint);
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CurrentCanvas.DataModel.UpdateRTree();
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.DoInvalidate();
            drawObjects = [];
            compositeDimensions = [];
        }

        /// <summary>Turns shapes and the dimensions that measure them, as one undo step.</summary>
        internal static void Rotate(CommonCanvas canvas, List<IDrawObject> shapes, double angle, UnitPoint pivot)
        {
            List<CompositeDimensionTool>? all = canvas.GetAllDimensionShapes();
            Rotate(canvas, shapes, [.. shapes.SelectMany(shape => DimensionHelper.FindAssociatedDimensions(shape, all) ?? []).Distinct()], angle, pivot);
            canvas.DataModel.ActiveLayer.IsDirty = true;
            canvas.DataModel.UpdateRTree();
            canvas.DoInvalidate();
        }

        private static void Rotate(CommonCanvas canvas, List<IDrawObject> shapes, List<CompositeDimensionTool> dimensions, double angle, UnitPoint pivot)
        {
            if (shapes.Count == 0)
            {
                return;
            }

            CadCanvas? cad = canvas as CadCanvas;
            double stands = cad?.FrameOf(shapes).Angle ?? 0;
            foreach (IDrawObject item in shapes)
            {
                item.IsRotateObject = false;
                item.RotateShape(angle, pivot);
                item.UpdateInRTree();
            }
            cad?.SetFrameAngle(shapes, stands + angle);
            foreach (CompositeDimensionTool dimension in dimensions)
            {
                dimension.RotateDimension(angle, pivot);
                dimension.UpdateInRTree();
            }
            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCAD(angle, pivot, shapes));
            canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCompositeDimension(angle, pivot, dimensions));
            canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void Reset()
        {
            DeleteGuideLine();
            ucDrawingInputControlBase = null;
            CurrentCanvas.DataModel.ClearTemporaryLayer();
            CurrentCanvas.DataModel.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.IsRotateObject = false;
            });
            drawObjects = [];
            compositeDimensions = [];
            previews = [];
        }

    }
}
