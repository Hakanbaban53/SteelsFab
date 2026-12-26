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
    internal class AutoToolPathCommand(CommonEnums.SheetOperationMode sheetOperationMode1) : BaseCommand
    {

        private readonly CommonEnums.SheetOperationMode sheetOperationMode = sheetOperationMode1;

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

        public void GenerateToolPathForSelectedSheet(CamCanvas wpfcamCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            _ = wpfcamCanvas0.ConfigurationSettings.BevelSetting.BevelCuttingSequence;

            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, forceShow: true);
            LeadHelper.InitializeLeadValidationParameters(wpfcamCanvas0);
            LeadHelper.SetLeadValidationParameters();
            wpfcamCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            wpfcamCanvas0.ToolPath.GenerateToolPathAsPerSequence();
            wpfcamCanvas0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            LeadHelper.ShowLeadDistortionWarning(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }

        public void GenerateToolPathForAllSheet(CamCanvas wpfcamCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            _ = wpfcamCanvas0.ConfigurationSettings.BevelSetting.BevelCuttingSequence;

            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, forceShow: true);
            LeadHelper.InitializeLeadValidationParameters(wpfcamCanvas0);
            SheetHelper.ExecuteOnSheets(wpfcamCanvas0, (wPFCamCanvas, sheetInfo, sheetNumber, isLastSheet) =>
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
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
                wpfcamCanvas0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }, (wPFCamCanvas, sheetInfo2, completedSheetNumber) =>
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.DataModel.DeleteAllObject();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (sheetInfo2.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                    wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (sheetInfo2.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo2);
                    wPFCamCanvas.RebuildCanvasGeometry();
                });
                SetSheetOrigin(wPFCamCanvas, ref sheetInfo2);
                wPFCamCanvas.UpdateOriginPoint(sheetInfo2.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo2.ToolPath;
                wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
                wpfcamCanvas0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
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
