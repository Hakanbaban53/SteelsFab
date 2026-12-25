using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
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

        private void Method2(CamCanvas camCanvas, bool isQuickExport = false)
        {
            camCanvas.NewDrawingObject = null;
            camCanvas.MCommandHelper.HandleCancelMove();
            camCanvas.SaveShapesToMultiSheetDirectory();
            Configuration configuration = Configuration.GetConfiguration();
            string? outputFilePrefix = configuration.OutputFilePrefix;
            string outputDirectory;
            if (!isQuickExport)
            {
                outputDirectory = CommonFunction.GetOutputDirectory(CommandEnums.OutputFileType.DXF, string.Empty);
                if (!CommonFunction.GetOutputDirectory(CommandEnums.OutputFileType.DXF, configuration.ExportDirectoryPath, ref outputDirectory, ref outputFilePrefix))
                {
                    return;
                }
            }
            else
            {
                outputDirectory = ExportDirectory ?? throw new UnreachableException("ExportDirectory has no value.");
                outputFilePrefix = ExportFileNameOnly;
            }
            SheetHelper.ExecuteOnSheets(camCanvas, (wpfcamCanvas_0, sheetInfo_0, int_0, flag) =>
            {
                string string_3 = Path.Combine(outputDirectory, $"{outputFilePrefix}.dxf");
                if (flag)
                {
                    SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
                    camCanvas.RebuildCanvasGeometry();
                    string_3 = GenerateFileNameToSave(wpfcamCanvas_0, outputFilePrefix, int_0, flag, "dxf", sheetInfo_0);
                }
                Method3(wpfcamCanvas_0, string_3);
            }, (wpfcamCanvas_0, sheetInfo_0, int_0) =>
            {
                SheetHelper.LoadCanvasFromSheetInfo(sheetInfo_0, wpfcamCanvas_0);
                camCanvas.RebuildCanvasGeometry();
                bool bool_5 = wpfcamCanvas_0.MultiSheetFileNames.Count > 1;
                string string_3 = GenerateFileNameToSave(wpfcamCanvas_0, outputFilePrefix, int_0, bool_5, "dxf", sheetInfo_0);
                Method3(wpfcamCanvas_0, string_3);
            }, bool0: true);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private void Method3(CamCanvas camCanvas, string filePath)
        {
            if (camCanvas.CurrentSheetReplicateCount == 0 || string.IsNullOrEmpty(filePath))
            {
                return;
            }
            lock (saveLock)
            {
                List<IDrawObject> drawObjects = [.. camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().SelectMany(shape =>
                {
                    List<IDrawObject> drawingObjects = shape.GetDrawingObjects();
                    if (BevelShapeHelper.GetBevelDrawObjects(shape) is { } bevelObjects)
                    {
                        drawingObjects.AddRange(bevelObjects);
                    }

                    return drawingObjects;
                })];
                if (!camCanvas.DataModel.DimensionLayer.Objects.IsNullOrEmpty())
                {
                    drawObjects.AddRange([.. camCanvas.DataModel.DimensionLayer.Objects]);
                }
                camCanvas.RemnantShapes?.ForEach(drawObjects.Add);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                camCanvas.DataModel.Save(filePath, drawObjects);
            }
        }

    }
}
