using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CuttingPathStrategyCommand(CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode1) : BaseCommand
    {

        private readonly CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode_0 = cuttingPathStragtegyMode1;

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
            Method_1(wPFCamCanvas);
            wPFCamCanvas.DoInvalidate();
        }

        private void Method_1(CamCanvas wpfcamCanvas_0)
        {

            LeadHelper.SetLeadDistortionWarning(bool_2: false, bool_3: true);
            LeadHelper.InitializeLeadValidationParameters(wpfcamCanvas_0);
            SheetHelper.ExecuteOnSheets(wpfcamCanvas_0, (wPFCamCanvas, sheetInfo_0, int_0, bool_0) =>
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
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
                wPFCamCanvas.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.ToolPath.RegenerateToolPath(cuttingPathStragtegyMode_0);
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }, (wPFCamCanvas, sheetInfo_0, int_0) =>
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.DataModel.DeleteAllObject();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (sheetInfo_0.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                    wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (sheetInfo_0.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    wPFCamCanvas.RebuildCanvasGeometry();
                });
                wPFCamCanvas.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.ToolPath.RegenerateToolPath(cuttingPathStragtegyMode_0);
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            });
            LeadHelper.ShowLeadDistortionWarning(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }
    }
}
