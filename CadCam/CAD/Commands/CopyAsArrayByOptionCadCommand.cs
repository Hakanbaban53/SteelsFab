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
        private List<IDrawObject> list_0 = [];


        private CopyAsArrayByOptionCadInputParam? copyAsArrayByOptionCadInputParam_0;

        private CopyArrayInput? options;

        private CopyAsArrayByOptionCadInputParam InputParam => copyAsArrayByOptionCadInputParam_0 ?? throw new UnreachableException("copyAsArrayByOptionCadInputParam_0 has no value.");

        private CopyArrayInput Options => options ?? throw new UnreachableException("options has no value.");

        private bool optionsOpen;
        internal Task OptionsCompletion { get; private set; } = Task.CompletedTask;


        public override void Execute()
        {
            if (!optionsOpen && CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                copyAsArrayByOptionCadInputParam_0 = new CopyAsArrayByOptionCadInputParam();
                options = new CopyArrayInput(copyAsArrayByOptionCadInputParam_0);
                OptionsCompletion = ShowOptions();
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (optionsOpen || copyAsArrayByOptionCadInputParam_0?.IsPcikCenterPoint != true || !CanExecute())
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
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("COPYARRAY");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.OperationFailed:
                    string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
                    break;
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_VARIABLES");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_CENTER_POINT");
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
                    Method2();
                }
                else
                {
                    Method3();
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

        private void Method2()
        {
            List<IDrawObject> list_ = [.. CurrentCanvas.DataModel.GetSelectedObjects(Method6())];
            Method5(list_);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list_0);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            list_0.Clear();
            list_0 = [];
        }

        private void Method3()
        {
            List<IDrawObject> list_ = [.. CurrentCanvas.DataModel.GetSelectedObjects(Method6())];
            Method4(list_);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list_0);
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            list_0.Clear();
            list_0 = [];
        }

        private void Method4(List<IDrawObject> list_2)
        {
            decimal d = 360.0m;
            decimal d2 = InputParam.PartsQty;
            decimal num = decimal.Divide(d, d2);
            _ = 360 / InputParam.PartsQty;
            double num2 = num.ConvertToDoubleSafe();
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
                    for (int j = 0; j < list_2.Count; j++)
                    {
                        IDrawObject drawObject = list_2[j];
                        IDrawObject drawObject2 = drawObject.Clone();
                        drawObject2.IsSelected = false;
                        drawObject2.RotateShape(i * num2, unitPoint);
                        list.Add(drawObject2);
                    }
                    list_0.AddRange(list);
                    list.Clear();
                }
                return;
            }
            UnitPoint unitPoint2 = new(RectangleHelper.GetBoundingRectangle(list_2).Location);
            for (int l = 0; l < InputParam.PartsQty; l++)
            {
                if (l == 0)
                {
                    continue;
                }
                List<IDrawObject> list4 = [];
                UnitPoint unitPoint3 = new(unitPoint2.X, unitPoint2.Y);
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint3, unitPoint, l * num2);
                UnitPoint offSet = rotatedPoint - unitPoint2;
                for (int m = 0; m < list_2.Count; m++)
                {
                    IDrawObject drawObject3 = list_2[m];
                    IDrawObject drawObject4 = drawObject3.Clone();
                    drawObject4.IsSelected = false;
                    drawObject4.Move(offSet);
                    list4.Add(drawObject4);
                }
                list_0.AddRange(list4);
                list4.Clear();
            }
        }

        private void Method5(List<IDrawObject> list_2)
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
                    for (int k = 0; k < list_2.Count; k++)
                    {
                        IDrawObject drawObject = list_2[k];
                        IDrawObject drawObject2 = drawObject.Clone();
                        UnitPoint offSet = new(j * horizontalDistanceBetweenParts, i * verticalDistanceBetweenParts);
                        drawObject2.Move(offSet);
                        drawObject2.IsSelected = false;
                        list.Add(drawObject2);
                    }
                    list_0.AddRange(list);
                    list.Clear();
                }
            }
        }

        private static CommonEnums.EShape[] Method6()
        {
            List<CommonEnums.EShape> list = [CommonEnums.EShape.Dimension, CommonEnums.EShape.Image];
            return [.. list];
        }
    }
}
