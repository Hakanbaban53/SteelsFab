using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal class ExportDxfCommand : GenerateFileBaseCommand
    {
        private readonly object saveLock = new();

        public override void Execute()
        {
            if (CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                CamCanvas camCanvas = (CamCanvas)CurrentCanvas;
                camCanvas.DisableMouseMove();
                Method2(camCanvas, IsQuickExport);
                camCanvas.EnableMouseMove();
            }
        }

        private void Method2(CamCanvas camCanvas, bool bool_4 = false)
        {
            camCanvas.NewDrawingObject = null;
            camCanvas.MCommandHelper.HandleCancelMove();
            camCanvas.SaveShapesToMultiSheetDirectory();
            Configuration configuration = Configuration.GetConfiguration();
            string? string_1 = configuration.OutputFilePrefix;
            string string_2;
            if (!bool_4)
            {
                string_2 = CommonFunction.GetOutputDirectory(CommandEnums.OutputFileType.DXF, string.Empty);
                if (!CommonFunction.GetOutputDirectory(CommandEnums.OutputFileType.DXF, configuration.ExportDirectoryPath, ref string_2, ref string_1))
                {
                    return;
                }
            }
            else
            {
                string_2 = ExportDirectory ?? throw new UnreachableException("ExportDirectory has no value.");
                string_1 = ExportFileNameOnly;
            }
            SheetHelper.ExecuteOnSheets(camCanvas, (wpfcamCanvas_0, sheetInfo_0, int_0, flag) =>
            {
                string string_3 = Path.Combine(string_2, $"{string_1}.dxf");
                if (flag)
                {
                    SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
                    camCanvas.RebuildCanvasGeometry();
                    string_3 = GenerateFileNameToSave(wpfcamCanvas_0, string_1, int_0, flag, "dxf", sheetInfo_0);
                }
                Method3(wpfcamCanvas_0, string_3);
            }, (wpfcamCanvas_0, sheetInfo_0, int_0) =>
            {
                SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
                camCanvas.RebuildCanvasGeometry();
                bool bool_5 = wpfcamCanvas_0.MultiSheetFileNames.Count > 1;
                string string_3 = GenerateFileNameToSave(wpfcamCanvas_0, string_1, int_0, bool_5, "dxf", sheetInfo_0);
                Method3(wpfcamCanvas_0, string_3);
            }, bool0: true);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private void Method3(CamCanvas wpfcamCanvas_0, string string_3)
        {
            if (wpfcamCanvas_0.CurrentSheetReplicateCount == 0 || string.IsNullOrEmpty(string_3))
            {
                return;
            }
            lock (saveLock)
            {
                List<IDrawObject> list_0 = [.. wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().SelectMany(shape =>
                {
                    List<IDrawObject> drawingObjects = shape.GetDrawingObjects();
                    if (BevelShapeHelper.Smethod15(shape) is { } bevelObjects)
                    {
                        drawingObjects.AddRange(bevelObjects);
                    }

                    return drawingObjects;
                })];
                if (!wpfcamCanvas_0.DataModel.DimensionLayer.Objects.IsNullOrEmpty())
                {
                    list_0.AddRange([.. wpfcamCanvas_0.DataModel.DimensionLayer.Objects]);
                }
                wpfcamCanvas_0.RemnantShapes?.ForEach(list_0.Add);
                if (File.Exists(string_3))
                {
                    File.Delete(string_3);
                }
                wpfcamCanvas_0.DataModel.Save(string_3, list_0);
            }
        }

    }
}
