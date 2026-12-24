using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.DrawingDialogs;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Remnants;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class RemnantCommand : BaseCommand
    {
        public delegate bool SaveSheetStockDelegate(StockUsedSheetInfo stockUsedSheetInfo0, bool bool0);

        private CamCanvas camCanvas;

        private readonly Configuration configuration_0;

        private readonly bool bool_3 = true;

        [CompilerGenerated]
        private RectangleF rectangleF_0;

        [field: CompilerGenerated]
        private CommandEnums.CommandType RemnantType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        private RectangleF SheetBoundRect
        {
            [CompilerGenerated]
            get => rectangleF_0; [CompilerGenerated]
            set => rectangleF_0 = value;
        }

        [field: CompilerGenerated]
        private bool UpdateSheetStock
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private List<UsedPortionTool>? UsedPortions
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = [];

        public override async void Execute()
        {
            await ExecuteAsync().ConfigureAwait(true);
        }

        internal async Task ExecuteAsync()
        {
            if (CanExecute())
            {
                camCanvas = (CamCanvas)CurrentCanvas;
                if (camCanvas.DataModel.SelectedCount > 0)
                {
                    camCanvas.DataModel.DeselectedAllShapes();
                    camCanvas.DoInvalidate();
                }
                switch (RemnantType)
                {
                    case CommandEnums.CommandType.RemnantAuto:
                        Method0();
                        CurrentOperationStatus = CommandEnums.CommandStatus.None;
                        break;
                    case CommandEnums.CommandType.RemnantManual:
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                        Method9();
                        break;
                    case CommandEnums.CommandType.RemnantDeleteAll:
                        Method3();
                        CurrentOperationStatus = CommandEnums.CommandStatus.None;
                        break;
                    case CommandEnums.CommandType.RemnantSave:
                        await SaveRemnants().ConfigureAwait(true);
                        CurrentOperationStatus = CommandEnums.CommandStatus.None;
                        break;
                    case CommandEnums.CommandType.RemnantDelete:
                        break;
                    case CommandEnums.CommandType.DimensionHorizontal or CommandEnums.CommandType.DimensionVertical or
                        CommandEnums.CommandType.DimensionDiagonal or CommandEnums.CommandType.MirrorHorizontal or
                        CommandEnums.CommandType.MirroVertical or CommandEnums.CommandType.DimensionPolar or
                        CommandEnums.CommandType.DimensionAngular or CommandEnums.CommandType.DimensionDiameter:
                    default:
                        break;
                }
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute())
            {
                return;
            }
            ShowCommandStatus();
            camCanvas = (CamCanvas)CurrentCanvas;
            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    if (RemnantType == CommandEnums.CommandType.RemnantDelete)
                    {
                        Method2(mousePoint);
                    }
                    else
                    {
                        Method10(mousePoint);
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    Method11(mousePoint);
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseUp:
                case CommandEnums.CommandSenderType.MouseDownRight:
                default:
                    break;
            }
        }

        public CommandEnums.CommandType GetRemnantType()
        {
            return RemnantType;
        }

        public RemnantCommand(CommandEnums.CommandType commandType1)
        {
            camCanvas = (CamCanvas)CurrentCanvas;
            configuration_0 = Configuration.GetConfiguration();
            RemnantType = commandType1;
            double sheetWidth = configuration_0.SheetWidth;
            double sheetHeight = configuration_0.SheetHeight;
            SheetBoundRect = new RectangleF(0.0, 0.0, sheetWidth, sheetHeight);
            CurrentOperationStatus = CommandEnums.CommandStatus.DrawRemnant;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            CaptureSnapPoint = true;
        }

        private void Method0()
        {
            if (CurrentCanvas is not CamCanvas wpfcamCanvas_0)
            {
                return;
            }
            SheetHelper.ExecuteOnSheets(wpfcamCanvas_0, (wPFCamCanvas, sheetInfo_0, int_0, bool_0) =>
            {
                if (bool_0)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        RestoreSheetObjects(wPFCamCanvas, sheetInfo_0);
                        wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                        wPFCamCanvas.RebuildCanvasGeometry();
                    });
                }
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.DoInvalidate();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                Method4();
                sheetInfo_0.DeleteAllRemnant();
                List<CAMShapeTool> list_ = [.. sheetInfo_0.ActiveLayer?.Objects.OfType<CAMShapeTool>() ?? []];
                List<RemnantTool>? list_2 = Method_1(list_, new RectangleF(0.0, 0.0, sheetInfo_0.SheetSize.Width, sheetInfo_0.SheetSize.Height));
                wPFCamCanvas.AddRemnants(list_2, bool12: true);
                sheetInfo_0.AddRemnants(list_2);
                if (wPFCamCanvas.RemnantShapes is { Count: > 0 })
                {
                    LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
                    LeadHelper.SetLeadValidationParameters();
                    wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
                }
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }, (wPFCamCanvas, sheetInfo_0, int_0) =>
            {
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    RestoreSheetObjects(wPFCamCanvas, sheetInfo_0);
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    wPFCamCanvas.RebuildCanvasGeometry();
                });
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.DoInvalidate();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                Method4();
                sheetInfo_0.DeleteAllRemnant();
                List<CAMShapeTool> list_ = [.. sheetInfo_0.ActiveLayer?.Objects.OfType<CAMShapeTool>() ?? []];
                List<RemnantTool>? list_2 = Method_1(list_, new RectangleF(0.0, 0.0, sheetInfo_0.SheetSize.Width, sheetInfo_0.SheetSize.Height));
                wPFCamCanvas.AddRemnants(list_2, bool12: true);
                sheetInfo_0.AddRemnants(list_2);
                if (wPFCamCanvas.RemnantShapes is { Count: > 0 })
                {
                    LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
                    LeadHelper.SetLeadValidationParameters();
                    wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
                }
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            });
            wpfcamCanvas_0.CalculateRemnantSheetArea();
            wpfcamCanvas_0.DoInvalidate();
        }

        private List<RemnantTool>? Method_1(List<CAMShapeTool> list_1, RectangleF rectangleF_1)
        {
            List<IDrawObject> list_2 = [.. (IEnumerable<IDrawObject>)camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
            return RemnantHelper.CreateAutoRemnantOptimized(list_1, list_2, rectangleF_1);
        }

        private void Method2(UnitPoint unitPoint_1)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            RemnantTool? remnantTool = RemnantHelper.Smethod34(wPFCamCanvas, unitPoint_1);
            if (remnantTool != null)
            {
                wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DeleteRemnant(remnantTool, bool12: true);
                LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(remnantTool);
                if (leadPoint != null)
                {
                    _ = wPFCamCanvas.ToolPath.Remove(leadPoint);
                }
                wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                wPFCamCanvas.CalculateRemnantSheetArea();
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                wPFCamCanvas.DoInvalidate();
            }
        }

        private void Method3()
        {
            if (CurrentCanvas is not CamCanvas wpfcamCanvas_0)
            {
                return;
            }
            SheetHelper.ExecuteOnSheets(wpfcamCanvas_0, (wPFCamCanvas, sheetInfo_0, int_0, bool_0) =>
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (bool_0)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        RestoreSheetObjects(wPFCamCanvas, sheetInfo_0);
                        wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    });
                }
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                Method4();
                sheetInfo_0.DeleteAllRemnant();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool0: true);
            }, (wPFCamCanvas, sheetInfo_0, int_0) =>
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    RestoreSheetObjects(wPFCamCanvas, sheetInfo_0);
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                });
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                Method4();
                sheetInfo_0.DeleteAllRemnant();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool0: true);
            });
            wpfcamCanvas_0.CalculateRemnantSheetArea();
            wpfcamCanvas_0.DoInvalidate();
        }

        private void Method4()
        {
            if (camCanvas.RemnantShapes is not { Count: > 0 } remnantShapes)
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            foreach (RemnantTool item in remnantShapes.ToList())
            {
                LeadPoint? leadPoint = toolPath.FindLeadPoint(item);
                camCanvas.DeleteRemnant(item, bool12: true);
                if (leadPoint != null)
                {
                    _ = toolPath.Remove(leadPoint);
                }
            }
        }

        private static void RestoreSheetObjects(CamCanvas canvas, SheetInfo sheetInfo)
        {
            canvas.DataModel.DeleteAllObject();
            if (sheetInfo.ActiveLayer is { } activeLayer)
            {
                canvas.DataModel.ActiveLayer.AddObject([.. activeLayer.Objects]);
            }
            if (sheetInfo.InformerLayer is { } informerLayer)
            {
                canvas.DataModel.InformerLayer.AddObject([.. informerLayer.Objects]);
            }
        }

        private static void Method5(ToolPath toolPath_0)
        {
            if (toolPath_0 == null || toolPath_0.Count == 0)
            {
                return;
            }
            List<LeadPoint> list = [.. toolPath_0.Where(leadPoint_0 => leadPoint_0 is RemnantLeadPoint)];
            if (list != null && list.Count != 0)
            {
                list.ForEach(leadPoint_0 =>
                {
                    _ = toolPath_0.Remove(leadPoint_0);
                });
            }
        }

        private async Task SaveRemnants()
        {
            if (camCanvas.RemnantShapes is not { Count: > 0 })
            {
                await camCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("REMNANT_IS_REQUIRED"), CommonFunction.GetUIMessage("ERROR"), MessageBoxIcon.Error).ConfigureAwait(true);
                return;
            }
            if (camCanvas.RemnantShapes.Any(remnant => !remnant.IsValidRemnant))
            {
                string message = string.Format(System.Globalization.CultureInfo.CurrentCulture, "{0} {1}", CommonFunction.GetUIMessage("INVALID_REMNANT_EXIST_ON_SHEET"), CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE"));
                MessageBoxResult answer = await camCanvas.ShowCommandDialog(message, CommonFunction.GetUIMessage("REMNANT"), MessageBoxButtons.YesNo, MessageBoxIcon.Question).ConfigureAwait(true);
                if (answer != MessageBoxResult.Yes)
                {
                    return;
                }
            }

            _ = SheetHelper.SaveSheet(camCanvas);
            StockHelper.DummyUsedSheetInfo? sheets = StockHelper.Smethod7(camCanvas);
            if (sheets?.LatestStockUsedSheetInfos is not { Count: > 0 })
            {
                await camCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"), CommonFunction.GetUIMessage("ERROR"), MessageBoxIcon.Error).ConfigureAwait(true);
                return;
            }

            UpdateSheetStock = false;
            using RemnantSavePreview preview = new(sheets) { SaveStock = SaveRemnant };
            if (camCanvas.PresentRemnantSavePreview is { } present)
            {
                await present(preview).ConfigureAwait(true);
            }
            else
            {
                DialogHelper.ShowAvaloniaDialog(camCanvas.GetOwnerWindow(), new FrmStockSheetSaveDialogNew(preview));
            }
        }

        private async Task<bool> SaveRemnant(StockUsedSheetInfo stock)
        {
            if (!UpdateSheetStock)
            {
                if (camCanvas.PresentCommandDialog == null)
                {
                    StockHelper.UpdateSheetStock(camCanvas, false);
                }
                else if (!await ConfirmStockUpdate().ConfigureAwait(true))
                {
                    return false;
                }

                UpdateSheetStock = true;
            }
            if (Method8(camCanvas, stock))
            {
                await camCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("REMAINING_SHEET_SAVED_TO_STOCK"), string.Empty, MessageBoxIcon.None).ConfigureAwait(true);
                return true;
            }
            await camCanvas.ShowCommandMessage(CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"), CommonFunction.GetUIMessage("ERROR"), MessageBoxIcon.Error).ConfigureAwait(true);
            return false;
        }

        private async Task<bool> ConfirmStockUpdate()
        {
            List<SheetInfo> sheets = StockHelper.GetSheetsPendingStockUpdate(camCanvas, currentSheetOnly: false);
            if (sheets.Count == 0)
            {
                return true;
            }

            string title = CommonFunction.GetUIMessage("UPDATE_SHEET_STOCK");
            MessageBoxResult answer = await camCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_UPDATE_SHEET_STOCK_QUANTITY_IN_DATABASE"), title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question).ConfigureAwait(true);
            if (answer is not (MessageBoxResult.Yes or MessageBoxResult.No))
            {
                return false;
            }

            bool deduct = answer == MessageBoxResult.Yes;
            if (deduct)
            {
                StockHelper.DeductSheetStock(camCanvas, sheets);
            }

            await camCanvas.ShowCommandMessage(StockHelper.StockUpdateMessage(deduct), title, MessageBoxIcon.Information).ConfigureAwait(true);
            return true;
        }

        private bool Method8(CamCanvas wpfcamCanvas_0, StockUsedSheetInfo stockUsedSheetInfo_0)
        {
            if (stockUsedSheetInfo_0.UsedPortionInfo is not { } usedPortionInfo)
            {
                return false;
            }

            _ = SheetHelper.LoadSheet(wpfcamCanvas_0.CurrentSheetName, out SheetInfo? sheetInfo_);
            if (sheetInfo_ == null)
            {
                return false;
            }
            _ = SheetHelper.LoadSheetToCanvas(wpfcamCanvas_0.CurrentSheetName, wpfcamCanvas_0);
            if (wpfcamCanvas_0.RemnantShapes == null)
            {
                return false;
            }

            SaveRemnantInput saveRemnantInput = new()
            {
                Code = stockUsedSheetInfo_0.Code,
                UserData = stockUsedSheetInfo_0.UserData,
                Width = stockUsedSheetInfo_0.Width,
                Height = stockUsedSheetInfo_0.Height,
                UsedPortionInfo = usedPortionInfo,
                RemnantMarkTextInfos = stockUsedSheetInfo_0.RemnantMarkingTexts
            };
            SaveRemnantInput saveRemnantInput_ = saveRemnantInput;
            StockSheetInfo? stockSheetInfo = StockHelper.FindStockSheetInfo(sheetInfo_.StockSheetId);
            return stockSheetInfo == null
                ? StockHelper.SaveStockUsedSheet(camCanvas, saveRemnantInput_)
                : StockHelper.SaveStockUsedSheet(camCanvas, saveRemnantInput_, stockSheetInfo);
        }

        private void Method9()
        {
            Method5(camCanvas.ToolPath);
            UsedPortions = RemnantHelper.GetExistingUsedPortionTools(camCanvas);
            camCanvas.RemnantShape = null;
            camCanvas.CurrentShape = CommonEnums.EShape.Remnant;
        }

        private void Method10(UnitPoint unitPoint_1)
        {
            if (camCanvas.CurrentShape != CommonEnums.EShape.Remnant)
            {
                return;
            }
            unitPoint_1 = RemnantHelper.StickPointInsideRectBorder(SheetBoundRect, unitPoint_1);
            if (camCanvas.RemnantShape is not { } existingRemnantShape)
            {
                camCanvas.RemnantShapes ??= [];
                if (ShapeFactory.Smethod_0(CommonEnums.EShape.Remnant, unitPoint_1) is not RemnantTool remnantShape)
                {
                    return;
                }

                camCanvas.RemnantShape = remnantShape;
                _ = remnantShape.OnMouseDown(camCanvas, unitPoint_1);
            }
            else
            {
                CommonEnums.EDrawObjectMouseDown eDrawObjectMouseDown = existingRemnantShape.OnMouseDown(camCanvas, unitPoint_1);
                if (eDrawObjectMouseDown == CommonEnums.EDrawObjectMouseDown.Continue)
                {
                    camCanvas.DoInvalidate();
                }
            }
        }

        private void Method11(UnitPoint unitPoint_1)
        {
            if (camCanvas.RemnantShape != null)
            {
                unitPoint_1 = Method_12(unitPoint_1);
                unitPoint_1 = RemnantHelper.StickPointInsideRectBorder(SheetBoundRect, unitPoint_1);
                camCanvas.RemnantShape.OnMouseMove(camCanvas, unitPoint_1);
                camCanvas.DoInvalidate();
            }
        }

        private UnitPoint Method_12(UnitPoint unitPoint_1)
        {
            if (camCanvas.RemnantShape is not { } remnantShape)
            {
                return unitPoint_1;
            }
            UnitPoint unitPoint = (remnantShape.PointToDraw < remnantShape.RemnantParam.Points.Length) ? remnantShape.RemnantParam.Points[^2] : remnantShape.RemnantParam.Points[^1];
            double num = LineHelper.LineAngle(unitPoint, unitPoint_1);
            double double_ = PointHelper.Distance(unitPoint, unitPoint_1);
            double double_2 = num;
            if (num is (> 0.0 and <= 10.0) or (>= 350.0 and <= 360.0))
            {
                double_2 = 0.0;
            }
            else if (num is >= 80.0 and <= 100.0)
            {
                double_2 = 90.0;
            }
            else if (num is >= 170.0 and <= 190.0)
            {
                double_2 = 180.0;
            }
            else if (num is >= 260.0 and <= 280.0)
            {
                double_2 = 270.0;
            }
            return HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(double_2), double_);
        }

        public void CompleteCurrentRemnant()
        {
            if (camCanvas.RemnantShape is not { } remnantShape)
            {
                return;
            }
            remnantShape.OnKeyDown(camCanvas, Avalonia.Input.Key.Enter);
            if (!RemnantHelper.Smethod38(remnantShape))
            {
                camCanvas.RemnantShape = null;
                camCanvas.DoInvalidate();
                return;
            }
            List<RemnantTool>? list = RemnantHelper.ResolveRemnants(remnantShape, camCanvas.RemnantShapes ?? [], UsedPortions, camCanvas.CanvasRect, configuration_0.LeadCuttingOffset);
            if (list.IsNullOrEmpty())
            {
                camCanvas.RemnantShape = null;
                camCanvas.DoInvalidate();
                return;
            }
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            Method4();
            list.ForEach(remnantTool_0 =>
            {
                camCanvas.AddRemnant(remnantTool_0, bool12: true);
            });
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            camCanvas.RemnantShape = null;
            camCanvas.ClearSnapPoint();
            camCanvas.CalculateRemnantSheetArea();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            if (!bool_3)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
            }
            camCanvas.DoInvalidate();
        }

        public override void Cancel()
        {
            CompleteCurrentRemnant();
            camCanvas.RemnantShape = null;
            camCanvas.ClearSnapPoint();
            CurrentCanvas.SetCommand(new NoneCommand());
            camCanvas.DoInvalidate();
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                CommandEnums.CommandType remnantType = GetRemnantType();
                string_ = (remnantType != CommandEnums.CommandType.RemnantDelete) ? CurrentCanvas.GetStatusBarMessage("DRAW_REMNANT_PATH") : CurrentCanvas.GetStatusBarMessage("DELETE_REMNANT_PATH");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

    }
}
