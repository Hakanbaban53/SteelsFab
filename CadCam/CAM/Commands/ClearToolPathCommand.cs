using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ClearToolPathCommand(CommonEnums.SheetOperationMode sheetOperationMode1) : BaseCommand
    {

        private readonly CommonEnums.SheetOperationMode sheetOperationMode = sheetOperationMode1;

        public override void Execute()
        {
            if (CanExecute())
            {

                CurrentCanvas.DisableMouseMove();
                if (sheetOperationMode == CommonEnums.SheetOperationMode.Selected)
                {
                    Method_1();
                }
                else
                {
                    Method0();
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
                CurrentCanvas.EnableMouseMove();
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.DoInvalidate();
            }
        }

        private void Method0()
        {
            CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, bool_3: true);
            SheetHelper.ExecuteOnSheets(camCanvas, (wPFCamCanvas, sheetInfo_0, int_0, bool_0) =>
            {
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (bool_0)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wPFCamCanvas.ClearAll();
                        wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (sheetInfo_0.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                        wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (sheetInfo_0.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                        wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                        wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                        wPFCamCanvas.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                    });
                }
                wPFCamCanvas.ToolPath.Clear();
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch(reverse: true);
            }, (wPFCamCanvas, sheetInfo_0, int_0) =>
            {
                camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.ClearAll();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. (sheetInfo_0.ActiveLayer ?? throw new UnreachableException("ActiveLayer has no value.")).Objects]);
                    wPFCamCanvas.DataModel.InformerLayer.AddObject([.. (sheetInfo_0.InformerLayer ?? throw new UnreachableException("InformerLayer has no value.")).Objects]);
                    wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    wPFCamCanvas.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                });
                wPFCamCanvas.ToolPath.Clear();
                camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch(reverse: true);
            });
            CurrentOperationStatus = CommandEnums.CommandStatus.CleardToolPath;
        }

        private void Method_1()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            LeadHelper.SetLeadDistortionWarning(mLeadWillDistortShapes: false, bool_3: true);
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            wPFCamCanvas.ToolPath.Clear();
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch(reverse: true);
            CurrentOperationStatus = CommandEnums.CommandStatus.CleardToolPath;
        }
    }
}
