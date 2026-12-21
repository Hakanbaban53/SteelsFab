using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class CuttingPathStrategyCommand(CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode1) : BaseCommand
    {

        private readonly CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode_0 = cuttingPathStragtegyMode1;

        public override void Execute()
        {
            if (CanExecute())
            {
                method_0();
                CurrentCanvas.SetCommand(new NoneCommand());
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null && CurrentCanvas.DataModel.ActiveDrawingObjects.Count > 0;
        }

        private void method_0()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            method_1(wPFCamCanvas);
            wPFCamCanvas.DoInvalidate();
        }

        private void method_1(CamCanvas wpfcamCanvas_0)
        {

            LeadHelper.smethod_4(bool_2: false, bool_3: true);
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
                        wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. sheetInfo_0.ActiveLayer.Objects]);
                        wPFCamCanvas.DataModel.InformerLayer.AddObject([.. sheetInfo_0.InformerLayer.Objects]);
                        wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                        wPFCamCanvas.RebuildCanvasGeometry();
                    });
                }
                wPFCamCanvas.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.ToolPath.method_6(cuttingPathStragtegyMode_0);
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }, (wPFCamCanvas, sheetInfo_0, int_0) =>
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.DataModel.DeleteAllObject();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject([.. sheetInfo_0.ActiveLayer.Objects]);
                    wPFCamCanvas.DataModel.InformerLayer.AddObject([.. sheetInfo_0.InformerLayer.Objects]);
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    wPFCamCanvas.RebuildCanvasGeometry();
                });
                wPFCamCanvas.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.ToolPath.method_6(cuttingPathStragtegyMode_0);
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            });
            LeadHelper.Smethod5(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }
    }
}
