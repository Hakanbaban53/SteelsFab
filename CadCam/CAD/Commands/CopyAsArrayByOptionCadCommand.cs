using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class CopyAsArrayByOptionCadCommand : BaseCommand
    {
        private List<IDrawObject> list_0 = new();

        private List<CompositeDimensionTool> list_1 = new();

        private CopyAsArrayByOptionCadInputParam copyAsArrayByOptionCadInputParam_0;

        private CopyArrayInput options;
        private bool optionsOpen;

        private bool bool_3;

        public override void Execute()
        {
            if (!optionsOpen && CanExecute())
            {
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                copyAsArrayByOptionCadInputParam_0 = new CopyAsArrayByOptionCadInputParam();
                options = new CopyArrayInput(copyAsArrayByOptionCadInputParam_0);
                _ = ShowOptions();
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
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas != null && CurrentCanvas is CadCanvas)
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
                    await present(options);
                }
                else
                {
                    DialogHelper.ShowAvaloniaDialog(canvas.GetOwnerWindow(), new FrmCopyAsArrayDialog(options));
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

            if (options.Accepted)
            {
                if (copyAsArrayByOptionCadInputParam_0.IsPcikCenterPoint)
                {
                    CaptureSnapPoint = true;
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                    CurrentCanvas.DoInvalidate();
                    return;
                }
                if (copyAsArrayByOptionCadInputParam_0.IsRectangularArray)
                {
                    method_2();
                }
                else
                {
                    method_3();
                }
                canvas.DataModel.RemoveSelectedObjects();
            }
            canvas.SetCommand(new NoneCommand());
            canvas.DoInvalidate();
        }

        private void PickCenter(UnitPoint point)
        {
            copyAsArrayByOptionCadInputParam_0.IsPcikCenterPoint = false;
            copyAsArrayByOptionCadInputParam_0.CenterPointX = point.X;
            copyAsArrayByOptionCadInputParam_0.CenterPointY = point.Y;
            options.UpdatePickedCenter();
            _ = ShowOptions();
        }

        private void method_2()
        {
            List<IDrawObject> list_ = CurrentCanvas.DataModel.GetSelectedObjects(method_6()).ToList();
            method_5(list_);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list_0);
            if (!list_1.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.DimensionLayer, list_1.Cast<IDrawObject>().ToList());
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            list_0.Clear();
            list_1.Clear();
            list_0 = new List<IDrawObject>();
            list_1 = new List<CompositeDimensionTool>();
        }

        private void method_3()
        {
            List<IDrawObject> list_ = CurrentCanvas.DataModel.GetSelectedObjects(method_6()).ToList();
            method_4(list_);
            CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list_0);
            if (!list_1.IsNullOrEmpty())
            {
                CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.DimensionLayer, list_1.Cast<IDrawObject>().ToList());
            }
            CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            list_0.Clear();
            list_1.Clear();
            list_0 = new List<IDrawObject>();
            list_1 = new List<CompositeDimensionTool>();
        }

        private void method_4(List<IDrawObject> list_2)
        {
            decimal d = 360.0m;
            decimal d2 = copyAsArrayByOptionCadInputParam_0.PartsQty;
            decimal num = decimal.Divide(d, d2);
            double num2 = 360 / copyAsArrayByOptionCadInputParam_0.PartsQty;
            num2 = num.ConvertToDoubleSafe();
            UnitPoint unitPoint = new(copyAsArrayByOptionCadInputParam_0.CenterPointX, copyAsArrayByOptionCadInputParam_0.CenterPointY);
            if (copyAsArrayByOptionCadInputParam_0.IsOrientElementsAboutAxis)
            {
                for (int i = 0; i < copyAsArrayByOptionCadInputParam_0.PartsQty; i++)
                {
                    if (i == 0)
                    {
                        continue;
                    }
                    List<IDrawObject> list = new();
                    List<CompositeDimensionTool> list2 = new();
                    for (int j = 0; j < list_2.Count; j++)
                    {
                        IDrawObject drawObject = list_2[j];
                        IDrawObject drawObject2 = drawObject.Clone();
                        if (bool_3)
                        {
                            List<CompositeDimensionTool> list3 = DimensionHelper.FindAssociatedDimensions(CurrentCanvas, drawObject);
                            if (!list3.IsNullOrEmpty())
                            {
                                for (int k = 0; k < list3.Count; k++)
                                {
                                    CompositeDimensionTool dimensionToolV = list3[k];
                                    int num3 = list2.IndexOf(dimensionToolV);
                                    if (num3 < 0)
                                    {
                                        CompositeDimensionTool dimensionToolV2 = dimensionToolV.Clone() as CompositeDimensionTool;
                                        dimensionToolV2.UpdateOwnerObject(drawObject, drawObject2);
                                        dimensionToolV2.RotateDimension(i * num2, unitPoint);
                                        list2.Add(dimensionToolV2);
                                    }
                                    else
                                    {
                                        list2.ElementAtOrDefault(num3)?.UpdateOwnerObject(drawObject, drawObject2);
                                    }
                                }
                            }
                        }
                        drawObject2.IsSelected = false;
                        drawObject2.RotateShape(i * num2, unitPoint);
                        list.Add(drawObject2);
                    }
                    list_0.AddRange(list);
                    if (!list2.IsNullOrEmpty())
                    {
                        list_1.AddRange(list2);
                    }
                    list.Clear();
                    list2.Clear();
                }
                return;
            }
            UnitPoint unitPoint2 = new(RectangleHelper.GetBoundingRectangle(list_2).Location);
            for (int l = 0; l < copyAsArrayByOptionCadInputParam_0.PartsQty; l++)
            {
                if (l == 0)
                {
                    continue;
                }
                List<IDrawObject> list4 = new();
                List<CompositeDimensionTool> list5 = new();
                UnitPoint unitPoint3 = new(unitPoint2.X, unitPoint2.Y);
                UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint3, unitPoint, l * num2);
                UnitPoint offSet = rotatedPoint - unitPoint2;
                for (int m = 0; m < list_2.Count; m++)
                {
                    IDrawObject drawObject3 = list_2[m];
                    IDrawObject drawObject4 = drawObject3.Clone();
                    if (bool_3)
                    {
                        List<CompositeDimensionTool> list6 = DimensionHelper.FindAssociatedDimensions(CurrentCanvas, drawObject3);
                        if (!list6.IsNullOrEmpty())
                        {
                            for (int n = 0; n < list6.Count; n++)
                            {
                                CompositeDimensionTool dimensionToolV3 = list6[n];
                                int num4 = list5.IndexOf(dimensionToolV3);
                                if (num4 < 0)
                                {
                                    CompositeDimensionTool dimensionToolV4 = dimensionToolV3.Clone() as CompositeDimensionTool;
                                    dimensionToolV4.UpdateOwnerObject(drawObject3, drawObject4);
                                    dimensionToolV4.MoveDimension(offSet);
                                    list5.Add(dimensionToolV4);
                                }
                                else
                                {
                                    list5.ElementAtOrDefault(num4)?.UpdateOwnerObject(drawObject3, drawObject4);
                                }
                            }
                        }
                    }
                    drawObject4.IsSelected = false;
                    drawObject4.Move(offSet);
                    list4.Add(drawObject4);
                }
                list_0.AddRange(list4);
                if (!list5.IsNullOrEmpty())
                {
                    list_1.AddRange(list5);
                }
                list4.Clear();
                list5.Clear();
            }
        }

        private void method_5(List<IDrawObject> list_2)
        {
            double horizontalDistanceBetweenParts = copyAsArrayByOptionCadInputParam_0.HorizontalDistanceBetweenParts;
            double verticalDistanceBetweenParts = copyAsArrayByOptionCadInputParam_0.VerticalDistanceBetweenParts;
            for (int i = 0; i < copyAsArrayByOptionCadInputParam_0.RowPartsQty; i++)
            {
                for (int j = 0; j < copyAsArrayByOptionCadInputParam_0.ColumnPartsQty; j++)
                {
                    if (i == 0 && j == 0)
                    {
                        continue;
                    }
                    List<IDrawObject> list = new();
                    List<CompositeDimensionTool> list2 = new();
                    for (int k = 0; k < list_2.Count; k++)
                    {
                        IDrawObject drawObject = list_2[k];
                        IDrawObject drawObject2 = drawObject.Clone();
                        UnitPoint offSet = new(j * horizontalDistanceBetweenParts, i * verticalDistanceBetweenParts);
                        if (bool_3)
                        {
                            List<CompositeDimensionTool> list3 = DimensionHelper.FindAssociatedDimensions(CurrentCanvas, drawObject);
                            if (!list3.IsNullOrEmpty())
                            {
                                for (int l = 0; l < list3.Count; l++)
                                {
                                    CompositeDimensionTool dimensionToolV = list3[l];
                                    int num = list2.IndexOf(dimensionToolV);
                                    if (num < 0)
                                    {
                                        CompositeDimensionTool dimensionToolV2 = dimensionToolV.Clone() as CompositeDimensionTool;
                                        dimensionToolV2.UpdateOwnerObject(drawObject, drawObject2);
                                        dimensionToolV2.MoveDimension(offSet);
                                        list2.Add(dimensionToolV2);
                                    }
                                    else
                                    {
                                        list2.ElementAtOrDefault(num)?.UpdateOwnerObject(drawObject, drawObject2);
                                    }
                                }
                            }
                        }
                        drawObject2.Move(offSet);
                        drawObject2.IsSelected = false;
                        list.Add(drawObject2);
                    }
                    list_0.AddRange(list);
                    if (!list2.IsNullOrEmpty())
                    {
                        list_1.AddRange(list2);
                    }
                    list.Clear();
                    list2.Clear();
                }
            }
        }

        private CommonEnums.eShape[] method_6()
        {
            List<CommonEnums.eShape> list = new();
            list.Add(CommonEnums.eShape.Dimension);
            list.Add(CommonEnums.eShape.Image);
            return list.ToArray();
        }
    }
}
