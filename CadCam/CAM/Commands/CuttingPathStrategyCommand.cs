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

        private readonly CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode = cuttingPathStragtegyMode1;

        public override void Execute()
        {
            if (CanExecute())
            {
                ApplyAndRedraw();
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null && CurrentCanvas.DataModel.ActiveDrawingObjects.Count > 0;
        }

        private void ApplyAndRedraw()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            ApplyCuttingStrategy(wPFCamCanvas);
            wPFCamCanvas.DoInvalidate();
        }

        private void ApplyCuttingStrategy(CamCanvas camCanvas)
        {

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
                wPFCamCanvas.UpdateOriginPoint(sheetInfo.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo.ToolPath;
                wPFCamCanvas.ToolPath.RegenerateToolPath(cuttingPathStragtegyMode);
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }, (wPFCamCanvas, sheetInfo2, completedSheetNumber) =>
            {
                LeadHelper.SetLeadValidationParameters();
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.DataModel.DeleteAllObject();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (sheetInfo2.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                    wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (sheetInfo2.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo2);
                    wPFCamCanvas.RebuildCanvasGeometry();
                });
                wPFCamCanvas.UpdateOriginPoint(sheetInfo2.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo2.ToolPath;
                wPFCamCanvas.ToolPath.RegenerateToolPath(cuttingPathStragtegyMode);
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            });
            LeadHelper.ShowLeadDistortionWarning(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }
    }
}
