using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class ClearToolPathCommand(CommonEnums.SheetOperationMode sheetOperationMode1) : BaseCommand
    {

        private readonly CommonEnums.SheetOperationMode sheetOperationMode_0 = sheetOperationMode1;

        public override void Execute()
        {
            if (CanExecute())
            {

                CurrentCanvas.DisableMouseMove();
                if (sheetOperationMode_0 == CommonEnums.SheetOperationMode.Selected)
                {
                    method_1();
                }
                else
                {
                    method_0();
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
                CurrentCanvas.EnableMouseMove();
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.DoInvalidate();
            }
        }

        private void method_0()
        {
            CamCanvas wpfcamCanvas_0 = (CamCanvas)CurrentCanvas;
            LeadHelper.smethod_4(bool_2: false, bool_3: true);
            SheetHelper.ExecuteOnSheets(wpfcamCanvas_0, (wPFCamCanvas, sheetInfo_0, int_0, bool_0) =>
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (bool_0)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wPFCamCanvas.ClearAll();
                        wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. sheetInfo_0.ActiveLayer.Objects]);
                        wPFCamCanvas.DataModel.InformerLayer.AddObject([.. sheetInfo_0.InformerLayer.Objects]);
                        wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                        wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                        wPFCamCanvas.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                    });
                }
                wPFCamCanvas.ToolPath.Clear();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool0: true);
            }, (wPFCamCanvas, sheetInfo_0, int_0) =>
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.ClearAll();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. sheetInfo_0.ActiveLayer.Objects]);
                    wPFCamCanvas.DataModel.InformerLayer.AddObject([.. sheetInfo_0.InformerLayer.Objects]);
                    wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    wPFCamCanvas.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                });
                wPFCamCanvas.ToolPath.Clear();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool0: true);
            });
            CurrentOperationStatus = CommandEnums.CommandStatus.CleardToolPath;
        }

        private void method_1()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            LeadHelper.smethod_4(bool_2: false, bool_3: true);
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            wPFCamCanvas.ToolPath.Clear();
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool0: true);
            CurrentOperationStatus = CommandEnums.CommandStatus.CleardToolPath;
        }
    }
}
