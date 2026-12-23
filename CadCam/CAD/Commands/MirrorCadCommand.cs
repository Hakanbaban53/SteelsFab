using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    public class MirrorCadCommand : BaseCommand
    {
        private List<IDrawObject> list_0 = [];

        private List<IDrawObject> list_1 = [];

        private bool previewAdded;

        private bool bool_4;

        private bool confirming;

        private readonly CommonEnums.eFlipType eFlipType_0;


        public MirrorCadCommand(CommonEnums.eFlipType eFlipType1)
        {
            eFlipType_0 = eFlipType1;
            CaptureSnapPoint = true;
        }

        public override void Execute()
        {
            if (!confirming && CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                Method0();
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
                    Method2();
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
            if (bool_4)
            {
                DimensionUpdateHelper.ClearOriginalCloneObjectMapping();
            }

            list_0 = [];
            list_1 = [];
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("MIRRORCAD");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_MIRROR_LINE_FIRST_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_MIRROR_LINE_SECOND_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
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

        private void Method0()
        {
            List<IDrawObject> list = [.. CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Image, CommonEnums.eShape.Dimension)];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            previewAdded = false;
            foreach (IDrawObject item in list)
            {
                list_0.Add(item);
                list_1.Add(item.Clone());
            }
            List<IDrawObject> list_ = [.. list_1.Where(idrawObject_0 => string.IsNullOrEmpty(idrawObject_0.MarkingGroupId))];
            CanvasCommandHelper.HandleFlipForCAD(list_, eFlipType_0);
            Method_1();
            bool_4 = DimensionUpdateHelper.IsAnyDimensionExistOnCanvas(CurrentCanvas);
            if (bool_4)
            {
                DimensionUpdateHelper.AxisForFlip = -1.0;
                DimensionUpdateHelper.FlipType = eFlipType_0;
                DimensionUpdateHelper.ClearOriginalCloneObjectMapping();
                DimensionUpdateHelper.MapOriginalCloneObject(list_0, list_1);
            }
            list.Clear();
            list = [];
        }

        private void Method_1()
        {
            IEnumerable<IGrouping<string, IDrawObject>> enumerable = from idrawObject_0 in list_1
                                                                     where !string.IsNullOrEmpty(idrawObject_0.MarkingGroupId)
                                                                     group idrawObject_0 by idrawObject_0.MarkingGroupId;
            if (enumerable.IsNullOrEmpty())
            {
                return;
            }
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_1);
            foreach (IGrouping<string, IDrawObject> item in enumerable)
            {
                List<IDrawObject> list = [.. item];
                if (!list.IsNullOrEmpty())
                {
                    List<IDrawObject> list_ = list.CloneWithSameId();
                    CanvasCommandHelper.HandleFlipForCAD(list_, eFlipType_0, boundingRectangle);
                    RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list);
                    UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
                    CanvasCommandHelper.HandleFlipForCADV2(list, unitPoint);
                    RectangleF boundingRectangle3 = RectangleHelper.GetBoundingRectangle(list_);
                    UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle3);
                    UnitPoint unitPoint_0 = unitPoint2 - unitPoint;
                    list.ForEach(idrawObject_0 =>
                    {
                        idrawObject_0.Move(unitPoint_0);
                    });
                }
            }
        }

        private void Method2()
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
                    CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, list_1);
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

            UpdateGuideLine(bool3: false, end);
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
            if (list_0.Count == 0)
            {
                return;
            }

            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                if (MousePoint.IsNullOrEmpty())
                {
                    return;
                }

                RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
                double num = MousePoint.Y - boundingRectangle.Bottom;
                double double_ = boundingRectangle.Height + (num * 2.0);
                UnitPoint unitPoint = new(0.0, double_);
                foreach (IDrawObject item in list_1)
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
            if (bool_4)
            {
                DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, list_0, CommonEnums.eCommandType.Mirror);
            }

            if (!keepOriginal)
            {
                if (bool_4)
                {
                    DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, list_0, CommonEnums.eCommandType.Delete);
                }

                CurrentCanvas.DataModel.DeleteSelectedObjects();
            }
            foreach (IDrawObject item in list_1)
            {
                item.RotateShape(rotation, axisStart);
                item.IsMirrorObject = false;
                item.IsMirrorObjectOriginal = false;
                item.IsSelected = false;
            }
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list_1);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

    }
}
