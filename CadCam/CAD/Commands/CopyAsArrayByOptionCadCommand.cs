using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading.Tasks;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class CopyAsArrayByOptionCadCommand : BaseCommand
    {
        private List<IDrawObject> secondDrawObjects = [];


        private CopyAsArrayByOptionCadInputParam? copyAsArrayByOptionCadInputParam;

        private CopyArrayInput? options;

        private CopyAsArrayByOptionCadInputParam InputParam => copyAsArrayByOptionCadInputParam ?? throw new UnreachableException("copyAsArrayByOptionCadInputParam has no value.");

        private CopyArrayInput Options => options ?? throw new UnreachableException("options has no value.");

        private bool optionsOpen;
        internal Task OptionsCompletion { get; private set; } = Task.CompletedTask;


        public override void Execute()
        {
            if (!optionsOpen && CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                copyAsArrayByOptionCadInputParam = new CopyAsArrayByOptionCadInputParam();
                options = new CopyArrayInput(copyAsArrayByOptionCadInputParam);
                OptionsCompletion = ShowOptions();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (optionsOpen || copyAsArrayByOptionCadInputParam?.IsPcikCenterPoint != true || !CanExecute())
            {
                return;
            }
            MousePoint = mousePoint;
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    PickCenter(mousePoint);
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    CurrentCanvas.DoInvalidate();
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseUp:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus("COPYARRAY",
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "INPUT_VARIABLES"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_CENTER_POINT"));
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas is not null and CadCanvas)
            {
                if (CurrentCanvas.DataModel.SelectedCount == 0)
                {
                    _ = CurrentCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"),
                        CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxIcon.Error);
                    CurrentCanvas.SetCommand(new NoneCommand());
                    return false;
                }
                return true;
            }
            return false;
        }

        public CopyAsArrayByOptionCadCommand()
        {
            CurrentOperationStatus = CommandEnums.CommandStatus.CopyAsArrayCadInit;
        }

        private async Task ShowOptions()
        {
            CadCanvas canvas = (CadCanvas)CurrentCanvas;
            CaptureSnapPoint = false;
            optionsOpen = true;
            try
            {
                if (canvas.PresentCopyArrayInput is { } present)
                {
                    await present(Options).ConfigureAwait(true);
                }
                else
                {
                    DialogHelper.ShowAvaloniaDialog(canvas.GetOwnerWindow(), new FrmCopyAsArrayDialog(Options));
                }
            }
            finally
            {
                optionsOpen = false;
            }
            if (canvas.CurrentCommand != this)
            {
                return;
            }

            if (Options.Accepted)
            {
                if (InputParam.IsPcikCenterPoint)
                {
                    CaptureSnapPoint = true;
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                    CurrentCanvas.DoInvalidate();
                    return;
                }
                if (InputParam.IsRectangularArray)
                {
                    CopyAsPolarArray();
                }
                else
                {
                    CopyAsGridArray();
                }
                canvas.DataModel.RemoveSelectedObjects();
            }
            canvas.SetCommand(new NoneCommand());
            canvas.DoInvalidate();
        }

        private void PickCenter(UnitPoint point)
        {
            InputParam.IsPcikCenterPoint = false;
            InputParam.CenterPointX = point.X;
            InputParam.CenterPointY = point.Y;
            Options.UpdatePickedCenter();
            OptionsCompletion = ShowOptions();
        }

        private void CopyAsPolarArray()
        {
            List<IDrawObject> drawObjects = [.. CurrentCanvas.DataModel.GetSelectedObjects(ExcludedShapeTypes())];
            ArrangeGridCopies(drawObjects);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, secondDrawObjects);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            secondDrawObjects.Clear();
            secondDrawObjects = [];
        }

        private void CopyAsGridArray()
        {
            List<IDrawObject> drawObjects = [.. CurrentCanvas.DataModel.GetSelectedObjects(ExcludedShapeTypes())];
            ArrangePolarCopies(drawObjects);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, secondDrawObjects);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            secondDrawObjects.Clear();
            secondDrawObjects = [];
        }

        private void ArrangePolarCopies(List<IDrawObject> drawObjects)
        {
            decimal d = 360.0m;
            decimal d2 = InputParam.PartsQty;
            decimal num = decimal.Divide(d, d2);
            _ = 360 / InputParam.PartsQty;
            double stepAngle = num.ConvertToDoubleSafe();
            UnitPoint unitPoint = new(InputParam.CenterPointX, InputParam.CenterPointY);
            if (InputParam.IsOrientElementsAboutAxis)
            {
                for (int i = 0; i < InputParam.PartsQty; i++)
                {
                    if (i == 0)
                    {
                        continue;
                    }
                    List<IDrawObject> list = [];
                    for (int j = 0; j < drawObjects.Count; j++)
                    {
                        IDrawObject drawObject = drawObjects[j];
                        IDrawObject otherDrawObject = drawObject.Clone();
                        otherDrawObject.IsSelected = false;
                        otherDrawObject.RotateShape(i * stepAngle, unitPoint);
                        list.Add(otherDrawObject);
                    }
                    secondDrawObjects.AddRange(list);
                    list.Clear();
                }
                return;
            }
            UnitPoint otherUnitPoint = new(RectangleHelper.GetBoundingRectangle(drawObjects).Location);
            for (int l = 0; l < InputParam.PartsQty; l++)
            {
                if (l == 0)
                {
                    continue;
                }
                List<IDrawObject> otherDrawObjects = [];
                UnitPoint firstUnitPoint = new(otherUnitPoint.X, otherUnitPoint.Y);
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(firstUnitPoint, unitPoint, l * stepAngle);
                UnitPoint offSet = rotatedPoint - otherUnitPoint;
                for (int m = 0; m < drawObjects.Count; m++)
                {
                    IDrawObject thirdDrawObject = drawObjects[m];
                    IDrawObject fourthDrawObject = thirdDrawObject.Clone();
                    fourthDrawObject.IsSelected = false;
                    fourthDrawObject.Move(offSet);
                    otherDrawObjects.Add(fourthDrawObject);
                }
                secondDrawObjects.AddRange(otherDrawObjects);
                otherDrawObjects.Clear();
            }
        }

        private void ArrangeGridCopies(List<IDrawObject> drawObjects)
        {
            double horizontalDistanceBetweenParts = InputParam.HorizontalDistanceBetweenParts;
            double verticalDistanceBetweenParts = InputParam.VerticalDistanceBetweenParts;
            for (int i = 0; i < InputParam.RowPartsQty; i++)
            {
                for (int j = 0; j < InputParam.ColumnPartsQty; j++)
                {
                    if (i == 0 && j == 0)
                    {
                        continue;
                    }
                    List<IDrawObject> list = [];
                    for (int k = 0; k < drawObjects.Count; k++)
                    {
                        IDrawObject drawObject = drawObjects[k];
                        IDrawObject otherDrawObject = drawObject.Clone();
                        UnitPoint offSet = new(j * horizontalDistanceBetweenParts, i * verticalDistanceBetweenParts);
                        otherDrawObject.Move(offSet);
                        otherDrawObject.IsSelected = false;
                        list.Add(otherDrawObject);
                    }
                    secondDrawObjects.AddRange(list);
                    list.Clear();
                }
            }
        }

        private static CommonEnums.EShape[] ExcludedShapeTypes()
        {
            List<CommonEnums.EShape> list = [CommonEnums.EShape.Dimension, CommonEnums.EShape.Image];
            return [.. list];
        }
    }
}
