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
                ExportSheets(camCanvas, IsQuickExport);
                camCanvas.EnableMouseMove();
            }
        }

        private void ExportSheets(CamCanvas camCanvas, bool isQuickExport = false)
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
            SheetHelper.ExecuteOnSheets(camCanvas, (camCanvas2, sheetInfo, sheetIndex, flag) =>
            {
                string filePath = Path.Combine(outputDirectory, $"{outputFilePrefix}.dxf");
                if (flag)
                {
                    SheetHelper.LoadCanvasFromSheetInfo(sheetInfo, camCanvas2);
                    camCanvas.RebuildCanvasGeometry();
                    filePath = GenerateFileNameToSave(camCanvas2, outputFilePrefix, sheetIndex, flag, "dxf", sheetInfo);
                }
                WriteDxfFile(camCanvas2, filePath);
            }, (camCanvas3, sheetInfo2, sheetIndex2) =>
            {
                SheetHelper.LoadCanvasFromSheetInfo(sheetInfo2, camCanvas3);
                camCanvas.RebuildCanvasGeometry();
                bool isMultiple = camCanvas3.MultiSheetFileNames.Count > 1;
                string fileNameToSave = GenerateFileNameToSave(camCanvas3, outputFilePrefix, sheetIndex2, isMultiple, "dxf", sheetInfo2);
                WriteDxfFile(camCanvas3, fileNameToSave);
            }, isSequential: true);
            Avalonia.Controls.Window? parentWindow = CurrentCanvas.GetOwnerWindow();
            _ = DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("FILES_SAVED"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
        }

        private void WriteDxfFile(CamCanvas camCanvas, string filePath)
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
