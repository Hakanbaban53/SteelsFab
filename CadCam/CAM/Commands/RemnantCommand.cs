using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.DrawingDialogs;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Sheets;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class RemnantCommand : BaseCommand
    {
        public delegate bool SaveSheetStockDelegate(StockUsedSheetInfo stockUsedSheetInfo, bool isSaveAs);

        private CamCanvas camCanvas;

        private readonly Configuration configuration;

        private CommandEnums.CommandType RemnantType { get; set; }

        private RectangleF SheetBoundRect { get; set; }

        private bool UpdateSheetStock { get; set; }

        private List<UsedPortionTool>? UsedPortions { get; set; } = [];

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
                        GenerateAutoRemnants();
                        CurrentOperationStatus = CommandEnums.CommandStatus.None;
                        break;
                    case CommandEnums.CommandType.RemnantManual:
                        ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                        StartManualRemnant();
                        break;
                    case CommandEnums.CommandType.RemnantDeleteAll:
                        DeleteAllRemnants();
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
                        DeleteRemnantAt(mousePoint);
                    }
                    else
                    {
                        AddRemnantPoint(mousePoint);
                    }
                    break;
                case CommandEnums.CommandSenderType.MouseMove:
                    PreviewRemnantPoint(mousePoint);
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

        public RemnantCommand(CommandEnums.CommandType remnantType)
        {
            camCanvas = (CamCanvas)CurrentCanvas;
            configuration = Configuration.GetConfiguration();
            RemnantType = remnantType;
            double sheetWidth = configuration.SheetWidth;
            double sheetHeight = configuration.SheetHeight;
            SheetBoundRect = new RectangleF(0.0, 0.0, sheetWidth, sheetHeight);
            CurrentOperationStatus = CommandEnums.CommandStatus.DrawRemnant;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            CaptureSnapPoint = true;
        }

        private void GenerateAutoRemnants()
        {
            if (CurrentCanvas is not CamCanvas camCanvas)
            {
                return;
            }
            SheetHelper.ExecuteOnSheets(camCanvas,
                (sheetCanvas, sheet, _, reload) => RegenerateRemnants(camCanvas, sheetCanvas, sheet, reload),
                (sheetCanvas, sheet, _) => RegenerateRemnants(camCanvas, sheetCanvas, sheet, reload: true));
            camCanvas.CalculateRemnantSheetArea();
            camCanvas.DoInvalidate();
        }

        private void RegenerateRemnants(CamCanvas mainCanvas, CamCanvas sheetCanvas, SheetInfo sheet, bool reload)
        {
            if (reload)
            {
                sheetCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    RestoreSheetObjects(sheetCanvas, sheet);
                    sheetCanvas.LoadRemnantFromSheetInfo(sheet);
                    sheetCanvas.RebuildCanvasGeometry();
                });
            }
            sheetCanvas.ToolPath = sheet.ToolPath;
            sheetCanvas.DoInvalidate();
            mainCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            RemoveCanvasRemnants();
            sheet.DeleteAllRemnant();
            List<CAMShapeTool> camShapes = [.. sheet.ActiveLayer?.Objects.OfType<CAMShapeTool>() ?? []];
            List<RemnantTool>? remnants = CreateRemnants(camShapes, new RectangleF(0.0, 0.0, sheet.SheetSize.Width, sheet.SheetSize.Height));
            sheetCanvas.AddRemnants(remnants, captureUndo: true);
            sheet.AddRemnants(remnants);
            bool regenerateToolPath = sheetCanvas.RemnantShapes is { Count: > 0 };
            if (regenerateToolPath)
            {
                LeadHelper.InitializeLeadValidationParameters(sheetCanvas);
                LeadHelper.SetLeadValidationParameters();
                sheetCanvas.ToolPath.GenerateToolPathAsPerSequence();
            }
            mainCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            // Completing the bunch records the new remnants as a model change, which the path above already covers.
            if (regenerateToolPath)
            {
                sheetCanvas.MarkToolPathCurrent();
            }
        }

        private List<RemnantTool>? CreateRemnants(List<CAMShapeTool> camShapes, RectangleF sheetBounds)
        {
            List<IDrawObject> drawObjects = [.. (IEnumerable<IDrawObject>)camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()];
            return RemnantHelper.CreateAutoRemnantOptimized(camShapes, drawObjects, sheetBounds);
        }

        private void DeleteRemnantAt(UnitPoint point)
        {
            if (CurrentCanvas is not CamCanvas canvas)
            {
                return;
            }
            RemnantTool? remnantTool = RemnantHelper.FindRemnantAt(canvas, point);
            if (remnantTool != null)
            {
                KeepToolPathCurrent(canvas, () =>
                {
                    canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    canvas.DeleteRemnant(remnantTool, captureUndo: true);
                    LeadPoint? leadPoint = canvas.ToolPath.FindLeadPoint(remnantTool);
                    if (leadPoint != null)
                    {
                        _ = canvas.ToolPath.Remove(leadPoint);
                    }
                    canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                });
                canvas.CalculateRemnantSheetArea();
                ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                canvas.DoInvalidate();
            }
        }

        private void DeleteAllRemnants()
        {
            if (CurrentCanvas is not CamCanvas camCanvas)
            {
                return;
            }
            SheetHelper.ExecuteOnSheets(camCanvas,
                (sheetCanvas, sheet, _, reload) => DeleteSheetRemnants(camCanvas, sheetCanvas, sheet, reload),
                (sheetCanvas, sheet, _) => DeleteSheetRemnants(camCanvas, sheetCanvas, sheet, reload: true));
            camCanvas.CalculateRemnantSheetArea();
            camCanvas.DoInvalidate();
        }

        private void DeleteSheetRemnants(CamCanvas mainCanvas, CamCanvas sheetCanvas, SheetInfo sheet, bool reload)
        {
            mainCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (reload)
            {
                sheetCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    RestoreSheetObjects(sheetCanvas, sheet);
                    sheetCanvas.LoadRemnantFromSheetInfo(sheet);
                });
            }
            sheetCanvas.ToolPath = sheet.ToolPath;
            KeepToolPathCurrent(mainCanvas, () =>
            {
                RemoveCanvasRemnants();
                sheet.DeleteAllRemnant();
                mainCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch(reverse: true);
            });
        }

        /// <summary>
        /// A remnant takes its own cut with it, and one drawn by hand has none yet, so a current toolpath stays current.
        /// </summary>
        private static void KeepToolPathCurrent(CamCanvas canvas, Action change)
        {
            bool current = canvas.IsToolPathCurrent;
            change();
            if (current)
            {
                canvas.MarkToolPathCurrent();
            }
        }

        private void RemoveCanvasRemnants()
        {
            if (camCanvas.RemnantShapes is not { Count: > 0 } remnantShapes)
            {
                return;
            }
            ToolPath toolPath = camCanvas.ToolPath;
            foreach (RemnantTool remnant in remnantShapes.ToList())
            {
                LeadPoint? leadPoint = toolPath.FindLeadPoint(remnant);
                camCanvas.DeleteRemnant(remnant, captureUndo: true);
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

        private static void RemoveRemnantLeads(ToolPath toolPath)
        {
            foreach (LeadPoint leadPoint in toolPath.Where(leadPoint => leadPoint is RemnantLeadPoint).ToList())
            {
                _ = toolPath.Remove(leadPoint);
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
            StockHelper.RemnantPreview? sheets = StockHelper.BuildRemnantPreview(camCanvas);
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
            if (SaveRemnantToStock(camCanvas, stock))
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

        private bool SaveRemnantToStock(CamCanvas canvas, StockUsedSheetInfo stock)
        {
            if (stock.UsedPortionInfo is not { } usedPortionInfo)
            {
                return false;
            }

            _ = SheetHelper.LoadSheet(canvas.CurrentSheetName, out SheetInfo? sheet);
            if (sheet == null)
            {
                return false;
            }
            _ = SheetHelper.LoadSheetToCanvas(canvas.CurrentSheetName, canvas);
            if (canvas.RemnantShapes == null)
            {
                return false;
            }

            SaveRemnantInput input = new()
            {
                Code = stock.Code,
                UserData = stock.UserData,
                Width = stock.Width,
                Height = stock.Height,
                UsedPortionInfo = usedPortionInfo,
                RemnantMarkTextInfos = stock.RemnantMarkingTexts
            };
            StockSheetInfo? stockSheetInfo = StockHelper.FindStockSheetInfo(sheet.StockSheetId);
            return stockSheetInfo == null
                ? StockHelper.SaveStockUsedSheet(camCanvas, input)
                : StockHelper.SaveStockUsedSheet(camCanvas, input, stockSheetInfo);
        }

        private void StartManualRemnant()
        {
            RemoveRemnantLeads(camCanvas.ToolPath);
            UsedPortions = RemnantHelper.GetExistingUsedPortionTools(camCanvas);
            camCanvas.RemnantShape = null;
            camCanvas.CurrentShape = CommonEnums.EShape.Remnant;
        }

        private void AddRemnantPoint(UnitPoint point)
        {
            if (camCanvas.CurrentShape != CommonEnums.EShape.Remnant)
            {
                return;
            }
            point = RemnantHelper.StickPointInsideRectBorder(SheetBoundRect, point);
            if (camCanvas.RemnantShape is not { } existingRemnantShape)
            {
                camCanvas.RemnantShapes ??= [];
                if (ShapeFactory.CreateShapeAt(CommonEnums.EShape.Remnant, point) is not RemnantTool remnantShape)
                {
                    return;
                }

                camCanvas.RemnantShape = remnantShape;
                _ = remnantShape.OnMouseDown(camCanvas, point);
            }
            else
            {
                CommonEnums.EDrawObjectMouseDown result = existingRemnantShape.OnMouseDown(camCanvas, point);
                if (result == CommonEnums.EDrawObjectMouseDown.Continue)
                {
                    camCanvas.DoInvalidate();
                }
            }
        }

        private void PreviewRemnantPoint(UnitPoint point)
        {
            if (camCanvas.RemnantShape != null)
            {
                point = SnapToAxis(point);
                point = RemnantHelper.StickPointInsideRectBorder(SheetBoundRect, point);
                camCanvas.RemnantShape.OnMouseMove(camCanvas, point);
                camCanvas.DoInvalidate();
            }
        }

        private UnitPoint SnapToAxis(UnitPoint target)
        {
            if (camCanvas.RemnantShape is not { } remnantShape)
            {
                return target;
            }
            UnitPoint previous = (remnantShape.PointToDraw < remnantShape.RemnantParam.Points.Length) ? remnantShape.RemnantParam.Points[^2] : remnantShape.RemnantParam.Points[^1];
            double angle = LineHelper.LineAngle(previous, target);
            double length = PointHelper.Distance(previous, target);
            double snapped = angle;
            if (angle is (> 0.0 and <= 10.0) or (>= 350.0 and <= 360.0))
            {
                snapped = 0.0;
            }
            else if (angle is >= 80.0 and <= 100.0)
            {
                snapped = 90.0;
            }
            else if (angle is >= 170.0 and <= 190.0)
            {
                snapped = 180.0;
            }
            else if (angle is >= 260.0 and <= 280.0)
            {
                snapped = 270.0;
            }
            return HitUtil.LineEndpoint(previous, ConversionHelper.DegressToRadians(snapped), length);
        }

        public void CompleteCurrentRemnant()
        {
            if (camCanvas.RemnantShape is not { } remnantShape)
            {
                return;
            }
            remnantShape.OnKeyDown(camCanvas, Avalonia.Input.Key.Enter);
            if (!RemnantHelper.HasOutline(remnantShape))
            {
                camCanvas.RemnantShape = null;
                camCanvas.DoInvalidate();
                return;
            }
            List<RemnantTool>? remnants = RemnantHelper.ResolveRemnants(remnantShape, camCanvas.RemnantShapes ?? [], UsedPortions, camCanvas.CanvasRect, configuration.LeadCuttingOffset);
            if (remnants.IsNullOrEmpty())
            {
                camCanvas.RemnantShape = null;
                camCanvas.DoInvalidate();
                return;
            }
            KeepToolPathCurrent(camCanvas, () =>
            {
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                RemoveCanvasRemnants();
                remnants.ForEach(remnant => camCanvas.AddRemnant(remnant, captureUndo: true));
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            });
            camCanvas.RemnantShape = null;
            camCanvas.ClearSnapPoint();
            camCanvas.CalculateRemnantSheetArea();
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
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
            string message = string.Empty;
            string title = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                CommandEnums.CommandType remnantType = GetRemnantType();
                message = (remnantType != CommandEnums.CommandType.RemnantDelete) ? CurrentCanvas.GetStatusBarMessage("DRAW_REMNANT_PATH") : CurrentCanvas.GetStatusBarMessage("DELETE_REMNANT_PATH");
            }
            CurrentCanvas.SetStatusBarMessage(title, message);
        }

    }
}
