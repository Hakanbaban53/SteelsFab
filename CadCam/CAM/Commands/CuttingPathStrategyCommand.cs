using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class CuttingPathStrategyCommand : BaseCommand
    {
        [CompilerGenerated]
        private sealed class Class952
        {
            private sealed class Class953
            {
                public Class952 class952_0;

                public CamCanvas camCanvas;

                public SheetInfo sheetInfo_0;

                public void method_0()
                {
                    camCanvas.DataModel.DeleteAllObject();
                    camCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                    camCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                    camCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    camCanvas.RebuildCanvasGeometry();
                }
            }

            private sealed class Class954
            {
                public Class952 class952_0;

                public CamCanvas camCanvas;

                public SheetInfo sheetInfo_0;

                public void method_0()
                {
                    camCanvas.DataModel.DeleteAllObject();
                    camCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                    camCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                    camCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    camCanvas.RebuildCanvasGeometry();
                }
            }

            public CuttingPathStrategyCommand cuttingPathStrategyCommand_0;

            public CamCanvas wpfcamCanvas_0;

            public void method_0(CamCanvas wpfcamCanvas_1, SheetInfo sheetInfo_0, int int_0, bool bool_0)
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (bool_0)
                {
                    wpfcamCanvas_1.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wpfcamCanvas_1.DataModel.DeleteAllObject();
                        wpfcamCanvas_1.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                        wpfcamCanvas_1.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                        wpfcamCanvas_1.LoadRemnantFromSheetInfo(sheetInfo_0);
                        wpfcamCanvas_1.RebuildCanvasGeometry();
                    });
                }
                wpfcamCanvas_1.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wpfcamCanvas_1.ToolPath = sheetInfo_0.ToolPath;
                wpfcamCanvas_1.ToolPath.method_6(cuttingPathStrategyCommand_0.cuttingPathStragtegyMode_0);
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }

            public void method_1(CamCanvas wpfcamCanvas_1, SheetInfo sheetInfo_0, int int_0)
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wpfcamCanvas_1.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wpfcamCanvas_1.DataModel.DeleteAllObject();
                    wpfcamCanvas_1.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                    wpfcamCanvas_1.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                    wpfcamCanvas_1.LoadRemnantFromSheetInfo(sheetInfo_0);
                    wpfcamCanvas_1.RebuildCanvasGeometry();
                });
                wpfcamCanvas_1.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wpfcamCanvas_1.ToolPath = sheetInfo_0.ToolPath;
                wpfcamCanvas_1.ToolPath.method_6(cuttingPathStrategyCommand_0.cuttingPathStragtegyMode_0);
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
        }

        private CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode_0;

        public CuttingPathStrategyCommand(CommonEnums.CuttingPathStragtegyMode cuttingPathStragtegyMode_1)
        {
            cuttingPathStragtegyMode_0 = cuttingPathStragtegyMode_1;
        }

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
            if (CurrentCanvas != null)
            {
                return CurrentCanvas.DataModel.ActiveDrawingObjects.Count > 0;
            }
            return false;
        }

        private void method_0()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            method_1(wPFCamCanvas);
            wPFCamCanvas.DoInvalidate();
        }

        private void method_1(CamCanvas wpfcamCanvas_0)
        {
            LeadHelper.smethod_112(bool_2: false);
            LeadHelper.smethod_4(bool_2: false, bool_3: true);
            LeadHelper.InitializeLeadValidationParameters(wpfcamCanvas_0);
            SheetHelper.ExecuteOnSheets(wpfcamCanvas_0, (CamCanvas wPFCamCanvas, SheetInfo sheetInfo_0, int int_0, bool bool_0) =>
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (bool_0)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wPFCamCanvas.DataModel.DeleteAllObject();
                        wPFCamCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                        wPFCamCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                        wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                        wPFCamCanvas.RebuildCanvasGeometry();
                    });
                }
                wPFCamCanvas.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.ToolPath.method_6(cuttingPathStragtegyMode_0);
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }, (CamCanvas wPFCamCanvas, SheetInfo sheetInfo_0, int int_0) =>
            {
                LeadHelper.SetLeadValidationParameters();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.DataModel.DeleteAllObject();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                    wPFCamCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    wPFCamCanvas.RebuildCanvasGeometry();
                });
                wPFCamCanvas.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.ToolPath.method_6(cuttingPathStragtegyMode_0);
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            });
            LeadHelper.smethod_5(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }
    }
}
