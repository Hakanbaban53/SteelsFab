using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class ClearToolPathCommand : BaseCommand
    {
        [CompilerGenerated]
        private sealed class Class1864
        {
            private sealed class Class1865
            {
                public Class1864 class1864_0;

                public CamCanvas camCanvas;

                public SheetInfo sheetInfo_0;

                public void method_0()
                {
                    camCanvas.ClearAll();
                    camCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                    camCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                    camCanvas.ToolPath = sheetInfo_0.ToolPath;
                    camCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    camCanvas.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                }
            }

            private sealed class Class1866
            {
                public Class1864 class1864_0;

                public CamCanvas camCanvas;

                public SheetInfo sheetInfo_0;

                public void method_0()
                {
                    camCanvas.ClearAll();
                    camCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                    camCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                    camCanvas.ToolPath = sheetInfo_0.ToolPath;
                    camCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    camCanvas.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                }
            }

            public CamCanvas wpfcamCanvas_0;

            public void method_0(CamCanvas wpfcamCanvas_1, SheetInfo sheetInfo_0, int int_0, bool bool_0)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (bool_0)
                {
                    wpfcamCanvas_1.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wpfcamCanvas_1.ClearAll();
                        wpfcamCanvas_1.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                        wpfcamCanvas_1.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                        wpfcamCanvas_1.ToolPath = sheetInfo_0.ToolPath;
                        wpfcamCanvas_1.LoadRemnantFromSheetInfo(sheetInfo_0);
                        wpfcamCanvas_1.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                    });
                }
                wpfcamCanvas_1.ToolPath.Clear();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool_0: true);
            }

            public void method_1(CamCanvas wpfcamCanvas_1, SheetInfo sheetInfo_0, int int_0)
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wpfcamCanvas_1.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wpfcamCanvas_1.ClearAll();
                    wpfcamCanvas_1.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                    wpfcamCanvas_1.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                    wpfcamCanvas_1.ToolPath = sheetInfo_0.ToolPath;
                    wpfcamCanvas_1.LoadRemnantFromSheetInfo(sheetInfo_0);
                    wpfcamCanvas_1.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                });
                wpfcamCanvas_1.ToolPath.Clear();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool_0: true);
            }
        }

        private CommonEnums.SheetOperationMode sheetOperationMode_0;

        public ClearToolPathCommand(CommonEnums.SheetOperationMode sheetOperationMode_1)
        {
            sheetOperationMode_0 = sheetOperationMode_1;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                LeadHelper.smethod_112(bool_2: false);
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
            SheetHelper.ExecuteOnSheets(wpfcamCanvas_0, (CamCanvas wPFCamCanvas, SheetInfo sheetInfo_0, int int_0, bool bool_0) =>
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                if (bool_0)
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                    {
                        wPFCamCanvas.ClearAll();
                        wPFCamCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                        wPFCamCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                        wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                        wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                        wPFCamCanvas.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                    });
                }
                wPFCamCanvas.ToolPath.Clear();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool_0: true);
            }, (CamCanvas wPFCamCanvas, SheetInfo sheetInfo_0, int int_0) =>
            {
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
                {
                    wPFCamCanvas.ClearAll();
                    wPFCamCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
                    wPFCamCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
                    wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                    wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
                    wPFCamCanvas.CurrentSheetReplicateCount = sheetInfo_0.ReplicationCount;
                });
                wPFCamCanvas.ToolPath.Clear();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool_0: true);
            });
            CurrentOperationStatus = CommandEnums.CommandStatus.CleardToolPath;
        }

        private void method_1()
        {
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            LeadHelper.smethod_4(bool_2: false, bool_3: true);
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            wPFCamCanvas.ToolPath.Clear();
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool_0: true);
            CurrentOperationStatus = CommandEnums.CommandStatus.CleardToolPath;
        }
    }
}
