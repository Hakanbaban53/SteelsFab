using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class MirrorCadCommand : BaseCommand
    {
        private List<IDrawObject> drawObjects = [];

        private List<IDrawObject> sourceDrawObjects = [];

        private bool previewAdded;

        private bool flag;

        private bool confirming;

        private readonly CommonEnums.EFlipType eFlipType;


        public MirrorCadCommand(CommonEnums.EFlipType flipType)
        {
            eFlipType = flipType;
            CaptureSnapPoint = true;
        }

        public override void Execute()
        {
            if (!confirming && CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                PrepareMirrorPreview();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            _ = ExecuteAsync(mousePoint, commandSenderType);
        }

        internal Task ExecuteAsync(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (confirming || !CanExecute())
            {
                return Task.CompletedTask;
            }

            MousePoint = mousePoint;
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    return SelectAxisPointAsync();
                case CommandEnums.CommandSenderType.MouseMove:
                    PreviewMirror();
                    break;
                case CommandEnums.CommandSenderType.MouseUp:
                case CommandEnums.CommandSenderType.MouseDownRight:
                case CommandEnums.CommandSenderType.None:
                default:
                    break;
            }

            return Task.CompletedTask;
        }

        public override void Cancel()
        {
            DeleteGuideLine();
            CurrentCanvas.DataModel.ClearTemporaryLayer();
            if (flag)
            {
                DimensionUpdateHelper.ClearOriginalCloneObjectMapping();
            }

            drawObjects = [];
            sourceDrawObjects = [];
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("MIRRORCAD",
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_MIRROR_LINE_FIRST_POINT"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_MIRROR_LINE_SECOND_POINT"));
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"),
                    CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void PrepareMirrorPreview()
        {
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Image, CommonEnums.EShape.Dimension)];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            previewAdded = false;
            foreach (IDrawObject item in list)
            {
                drawObjects.Add(item);
                sourceDrawObjects.Add(item.Clone());
            }
            List<IDrawObject> otherDrawObjects = [.. sourceDrawObjects.Where(drawObject => string.IsNullOrEmpty(drawObject.MarkingGroupId))];
            CanvasCommandHelper.HandleFlipForCAD(otherDrawObjects, eFlipType);
            FlipMarkingGroups();
            flag = DimensionUpdateHelper.IsAnyDimensionExistOnCanvas(CurrentCanvas);
            if (flag)
            {
                DimensionUpdateHelper.AxisForFlip = -1.0;
                DimensionUpdateHelper.FlipType = eFlipType;
                DimensionUpdateHelper.ClearOriginalCloneObjectMapping();
                DimensionUpdateHelper.MapOriginalCloneObject(drawObjects, sourceDrawObjects);
            }
            list.Clear();
            list = [];
        }

        private void FlipMarkingGroups()
        {
            IEnumerable<IGrouping<string, IDrawObject>> enumerable = from otherDrawObject in sourceDrawObjects
                                                                     where !string.IsNullOrEmpty(otherDrawObject.MarkingGroupId)
                                                                     group otherDrawObject by otherDrawObject.MarkingGroupId;
            if (enumerable.IsNullOrEmpty())
            {
                return;
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(sourceDrawObjects);
            foreach (IGrouping<string, IDrawObject> item in enumerable)
            {
                List<IDrawObject> list = [.. item];
                if (!list.IsNullOrEmpty())
                {
                    List<IDrawObject> otherDrawObjects = list.CloneWithSameId();
                    CanvasCommandHelper.HandleFlipForCAD(otherDrawObjects, eFlipType, boundingRectangle);
                    RectangleF otherBoundingRectangle = RectangleHelper.GetBoundingRectangle(list);
                    UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(otherBoundingRectangle);
                    CanvasCommandHelper.HandleFlipForCADV2(list, unitPoint);
                    RectangleF secondBoundingRectangle = RectangleHelper.GetBoundingRectangle(otherDrawObjects);
                    UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(secondBoundingRectangle);
                    UnitPoint offSet = otherUnitPoint - unitPoint;
                    list.ForEach(drawObject =>
                    {
                        drawObject.Move(offSet);
                    });
                }
            }
        }

        private void PreviewMirror()
        {
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
            {
                CurrentCanvas.DoInvalidate();
            }
            else if (GuideLine != null && !CurrentCanvas.DataModel.SelectedObjects.IsNullOrEmpty())
            {
                if (UpdateMirrorAxis() && !previewAdded)
                {
                    previewAdded = true;
                    CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, sourceDrawObjects);
                }
                CurrentCanvas.DoInvalidate();
            }
        }

        private bool UpdateMirrorAxis()
        {
            if (GuideLine is not { } guideLine)
            {
                return false;
            }

            UnitPoint origin = guideLine.LineParam.StartPoint;
            UnitPoint end = CurrentCanvas.CanDrawStraight
                ? CanvasCommandHelper.GetAngleSnapPoints(origin, MousePoint)
                : MousePoint;
            if (end.IsNullOrEmpty())
            {
                return false;
            }

            UpdateGuideLine(isTemporary: false, end);
            if (guideLine.LineParam.Length == 0.0)
            {
                return false;
            }

            DimensionUpdateHelper.ReferencePoint = origin;
            DimensionUpdateHelper.RotationAngle = 2.0 * guideLine.LineParam.Angle;
            return true;
        }

        private async Task SelectAxisPointAsync()
        {
            if (drawObjects.Count == 0)
            {
                return;
            }

            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                if (MousePoint.IsNullOrEmpty())
                {
                    return;
                }

                RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects);
                double num = MousePoint.Y - boundingRectangle.Bottom;
                double axisHeight = boundingRectangle.Height + (num * 2.0);
                UnitPoint unitPoint = new(0.0, axisHeight);
                foreach (IDrawObject item in sourceDrawObjects)
                {
                    item.Move(unitPoint);
                }
                CreateGuideLine(MousePoint);
                DimensionUpdateHelper.OffsetPoint = unitPoint;
                DimensionUpdateHelper.RotationAngle = 0.0;
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                return;
            }
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2 || GuideLine == null || !UpdateMirrorAxis())
            {
                return;
            }

            UnitPoint axisStart = GuideLine.LineParam.StartPoint;
            double rotation = DimensionUpdateHelper.RotationAngle;
            confirming = true;
            MessageBoxResult answer;
            try
            {
                answer = await CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_KEEP_ORIGINAL_SHAPES"),
                    CommonFunction.GetUIMessage("MIRROR"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question).ConfigureAwait(true);
            }
            finally
            {
                confirming = false;
            }
            if (CurrentCanvas.CurrentCommand != this)
            {
                return;
            }

            if (answer is MessageBoxResult.Yes or MessageBoxResult.No)
            {
                ApplyMirror(axisStart, rotation, keepOriginal: answer == MessageBoxResult.Yes);
                CurrentCanvas.DataModel.RemoveSelectedObjects();
            }
            Cancel();
            CurrentCanvas.SetCommand(new NoneCommand());
            CurrentCanvas.ClearStatusBarMessage();
            CurrentCanvas.DoInvalidate();
        }

        private void ApplyMirror(UnitPoint axisStart, double rotation, bool keepOriginal)
        {
            DimensionUpdateHelper.ReferencePoint = axisStart;
            DimensionUpdateHelper.RotationAngle = rotation;
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (!keepOriginal)
            {
                CurrentCanvas.DataModel.DeleteSelectedObjects();
            }
            foreach (IDrawObject item in sourceDrawObjects)
            {
                item.RotateShape(rotation, axisStart);
                item.IsMirrorObject = false;
                item.IsMirrorObjectOriginal = false;
                item.IsSelected = false;
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, sourceDrawObjects);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

    }
}
