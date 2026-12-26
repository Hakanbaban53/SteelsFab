using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ClearToolPathCommand(CommonEnums.SheetOperationMode otherSheetOperationMode) : BaseCommand
    {

        private readonly CommonEnums.SheetOperationMode sheetOperationMode = otherSheetOperationMode;

        public override void Execute()
        {
            if (CanExecute())
            {

                CurrentCanvas.DisableMouseMove();
                if (sheetOperationMode == CommonEnums.SheetOperationMode.Selected)
                {
                    ClearToolPath();
                }
                else
                {
                    ClearToolPathOnSheets();
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
                CurrentCanvas.EnableMouseMove();
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.DoInvalidate();
            }
        }

        private void ClearToolPathOnSheets()
        {
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, forceShow: true);
            SheetHelper.ExecuteOnSheets(camCanvas, (wPFCamCanvas, sheetInfo, sheetNumber, isLastSheet) =>
            {
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (isLastSheet)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wPFCamCanvas.ClearAll();
                        wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (sheetInfo.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                        wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (sheetInfo.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                        wPFCamCanvas.ToolPath = sheetInfo.ToolPath;
                        wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo);
                        wPFCamCanvas.CurrentSheetReplicateCount = sheetInfo.ReplicationCount;
                    });
                }
                wPFCamCanvas.ToolPath.Clear();
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch(reverse: true);
            }, (wPFCamCanvas, otherSheetInfo, completedSheetNumber) =>
            {
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.ClearAll();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (otherSheetInfo.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                    wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (otherSheetInfo.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                    wPFCamCanvas.ToolPath = otherSheetInfo.ToolPath;
                    wPFCamCanvas.LoadRemnantFromSheetInfo(otherSheetInfo);
                    wPFCamCanvas.CurrentSheetReplicateCount = otherSheetInfo.ReplicationCount;
                });
                wPFCamCanvas.ToolPath.Clear();
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch(reverse: true);
            });
            CurrentOperationStatus = CommandEnums.CommandStatus.CleardToolPath;
        }

        private void ClearToolPath()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, forceShow: true);
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            wPFCamCanvas.ToolPath.Clear();
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch(reverse: true);
            CurrentOperationStatus = CommandEnums.CommandStatus.CleardToolPath;
        }
    }
}
