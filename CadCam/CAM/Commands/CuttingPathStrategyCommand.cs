using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CuttingPathStrategyCommand(CommonEnums.CuttingPathStragtegyMode otherCuttingPathStragtegyMode) : BaseCommand
    {

        private readonly CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode = otherCuttingPathStragtegyMode;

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
                wPFCamCanvas.UpdateOriginPoint(otherSheetInfo.OriginPoint);
                wPFCamCanvas.ToolPath = otherSheetInfo.ToolPath;
                wPFCamCanvas.ToolPath.RegenerateToolPath(cuttingPathStragtegyMode);
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            });
            LeadHelper.ShowLeadDistortionWarning(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }
    }
}
