using System;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class AutoToolPathCommand : BaseCommand
    {
        [CompilerGenerated]
        private sealed class Class1860
        {
            private sealed class Class1861
            {
                public Class1860 class1860_0;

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

            private sealed class Class1862
            {
                public Class1860 class1860_0;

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

            public AutoToolPathCommand autoToolPathCommand_0;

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
                autoToolPathCommand_0.method_1(wpfcamCanvas_1, ref sheetInfo_0);
                wpfcamCanvas_1.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wpfcamCanvas_1.ToolPath = sheetInfo_0.ToolPath;
                wpfcamCanvas_1.ToolPath.GenerateToolPathAsPerSequence();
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
                autoToolPathCommand_0.method_1(wpfcamCanvas_1, ref sheetInfo_0);
                wpfcamCanvas_1.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wpfcamCanvas_1.ToolPath = sheetInfo_0.ToolPath;
                wpfcamCanvas_1.ToolPath.GenerateToolPathAsPerSequence();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            }
        }

        private CommonEnums.SheetOperationMode sheetOperationMode_0;

        public AutoToolPathCommand(CommonEnums.SheetOperationMode sheetOperationMode_1)
        {
            sheetOperationMode_0 = sheetOperationMode_1;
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

        public void GenerateToolPathForSelectedSheet(CamCanvas wpfcamCanvas_0)
        {
            _ = wpfcamCanvas_0.ConfigurationSettings.BevelSetting.BevelCuttingSequence;
            LeadHelper.smethod_112(bool_2: false);
            LeadHelper.smethod_4(bool_2: false, bool_3: true);
            LeadHelper.InitializeLeadValidationParameters(wpfcamCanvas_0);
            LeadHelper.SetLeadValidationParameters();
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            wpfcamCanvas_0.ToolPath.GenerateToolPathAsPerSequence();
            wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            LeadHelper.smethod_5(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }

        public void GenerateToolPathForAllSheet(CamCanvas wpfcamCanvas_0)
        {
            _ = wpfcamCanvas_0.ConfigurationSettings.BevelSetting.BevelCuttingSequence;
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
                method_1(wPFCamCanvas, ref sheetInfo_0);
                wPFCamCanvas.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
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
                method_1(wPFCamCanvas, ref sheetInfo_0);
                wPFCamCanvas.UpdateOriginPoint(sheetInfo_0.OriginPoint);
                wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
                wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
                wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            });
            LeadHelper.smethod_5(CurrentCanvas);
            CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
        }

        private void method_1(CamCanvas wpfcamCanvas_0, ref SheetInfo sheetInfo_0)
        {
            if (!ApplicationInfo.IsPipeCAM())
            {
                return;
            }
            try
            {
                UnitPoint rightBottomPartFindVectorPoint = LeadHelper.GetRightBottomPartFindVectorPoint(wpfcamCanvas_0.GetCurrentCamShapes(), wpfcamCanvas_0.OriginPoint);
                sheetInfo_0.OriginPoint = rightBottomPartFindVectorPoint;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }
    }
}
