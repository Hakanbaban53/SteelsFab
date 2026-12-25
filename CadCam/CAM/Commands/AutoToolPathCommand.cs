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

        private readonly CommonEnums.SheetOperationMode sheetOperationMode_0 = sheetOperationMode1;

        public override void Execute()
        {
            if (CanExecute())
            {
                Method0();
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null && CurrentCanvas.DataModel.ActiveDrawingObjects.Count > 0;
        }

        private void Method0()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (sheetOperationMode_0 == CommonEnums.SheetOperationMode.Selected)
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

            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, bool_3: true);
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

            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, bool_3: true);
            LeadHelper.InitializeLeadValidationParameters(wpfcamCanvas0);
            SheetHelper.ExecuteOnSheets(wpfcamCanvas0, (wPFCamCanvas, sheetInfo_0, int_0, bool_0) =>
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (bool_0)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wPFCamCanvas.DataModel.DeleteAllObject();
                        wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (sheetInfo_0.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                        wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (sheetInfo_0.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                        wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                        wPFCamCanvas.RebuildCanvasGeometry();
                    });
                }
                Method_1(wPFCamCanvas, ref sheetInfo_0);
                wPFCamCanvas.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
                wpfcamCanvas0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }, (wPFCamCanvas, sheetInfo_0, int_0) =>
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.DataModel.DeleteAllObject();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (sheetInfo_0.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                    wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (sheetInfo_0.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    wPFCamCanvas.RebuildCanvasGeometry();
                });
                Method_1(wPFCamCanvas, ref sheetInfo_0);
                wPFCamCanvas.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
                wpfcamCanvas0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            });
            LeadHelper.ShowLeadDistortionWarning(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }

        private static void Method_1(CamCanvas camCanvas, ref SheetInfo sheetInfo)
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
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }
    }
}
