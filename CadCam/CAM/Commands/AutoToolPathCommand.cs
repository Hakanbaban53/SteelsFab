using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class AutoToolPathCommand(CommonEnums.SheetOperationMode otherSheetOperationMode) : BaseCommand
    {

        private readonly CommonEnums.SheetOperationMode sheetOperationMode = otherSheetOperationMode;

        public override void Execute()
        {
            if (CanExecute())
            {
                GenerateToolPaths();
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null && CurrentCanvas.DataModel.ActiveDrawingObjects.Count > 0;
        }

        private void GenerateToolPaths()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (sheetOperationMode == CommonEnums.SheetOperationMode.Selected)
            {
                GenerateToolPathForSelectedSheet(wPFCamCanvas);
            }
            else
            {
                GenerateToolPathForAllSheet(wPFCamCanvas);
            }
            wPFCamCanvas.DoInvalidate();
            CurrentOperationStatus = CommandEnums.CommandStatus.AutoToolPathGenerated;
        }

        public void GenerateToolPathForSelectedSheet(CamCanvas camCanvas)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            _ = camCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence;

            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, forceShow: true);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
            LeadHelper.SetLeadValidationParameters();
            camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            // Generating only adds the missing leads. A path made before the parts changed would keep its old
            // cutting order, so it is built again, removed from the end for undo to put it back in order.
            if (!camCanvas.IsToolPathCurrent)
            {
                while (camCanvas.ToolPath.Count > 0)
                {
                    camCanvas.ToolPath.RemoveAt(camCanvas.ToolPath.Count - 1);
                }
            }
            camCanvas.ToolPath.GenerateToolPathAsPerSequence();
            camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            LeadHelper.ShowLeadDistortionWarning(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }

        public void GenerateToolPathForAllSheet(CamCanvas camCanvas)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            _ = camCanvas.ConfigurationSettings.BevelSetting.BevelCuttingSequence;

            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, forceShow: true);
            LeadHelper.InitializeLeadValidationParameters(camCanvas);
            SheetHelper.ExecuteOnSheets(camCanvas, (wPFCamCanvas, sheetInfo, sheetNumber, isLastSheet) =>
            {
                LeadHelper.SetLeadValidationParameters();
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (isLastSheet)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wPFCamCanvas.DataModel.DeleteAllObject();
                        wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (sheetInfo.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                        wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (sheetInfo.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                        wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo);
                        wPFCamCanvas.RebuildCanvasGeometry();
                    });
                }
                SetSheetOrigin(wPFCamCanvas, ref sheetInfo);
                wPFCamCanvas.UpdateOriginPoint(sheetInfo.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo.ToolPath;
                wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }, (wPFCamCanvas, otherSheetInfo, completedSheetNumber) =>
            {
                LeadHelper.SetLeadValidationParameters();
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.DataModel.DeleteAllObject();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (otherSheetInfo.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                    wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (otherSheetInfo.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                    wPFCamCanvas.LoadRemnantFromSheetInfo(otherSheetInfo);
                    wPFCamCanvas.RebuildCanvasGeometry();
                });
                SetSheetOrigin(wPFCamCanvas, ref otherSheetInfo);
                wPFCamCanvas.UpdateOriginPoint(otherSheetInfo.OriginPoint);
                wPFCamCanvas.ToolPath = otherSheetInfo.ToolPath;
                wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            });
            LeadHelper.ShowLeadDistortionWarning(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }

        private static void SetSheetOrigin(CamCanvas camCanvas, ref SheetInfo sheetInfo)
        {
            if (!ApplicationInfo.IsPipeCAM())
            {
                return;
            }
            try
            {
                UnitPoint rightBottomPartFindVectorPoint = LeadHelper.GetRightBottomPartFindVectorPoint(camCanvas.GetCurrentCamShapes(), camCanvas.OriginPoint);
                sheetInfo.OriginPoint = rightBottomPartFindVectorPoint;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }
    }
}
