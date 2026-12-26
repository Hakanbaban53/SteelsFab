using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using SteelsFab.Printing.Utils;
using SteelsFab.Printing.Views;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class PrintCommand : BaseCommand
    {
        internal Action<PrintControlView>? PresentPreview { get; set; }

        public override void Execute()
        {
            if (CanExecute())
            {
                Print();
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null && CurrentCanvas.DataModel.DrawingObjects.Count > 0;
        }

        private void Print()
        {
            CurrentCanvas.SetCommand(new NoneCommand());
            RectangleF rectangleF = default;
            List<IDrawObject> drawObjects = [];
            if (CurrentCanvas is CamCanvas)
            {
                CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
                drawObjects.AddRange(CurrentCanvas.DataModel.DrawingObjects);
                bool flag = drawObjects.Any(drawObject => BevelShapeHelper.HasAnyBevelCloseShape(drawObject as CAMShapeTool));
                IEnumerable<IDrawObject> objects = CurrentCanvas.DataModel.DimensionLayer.Objects;
                if (!objects.IsNullOrEmpty())
                {
                    drawObjects.AddRange(objects);
                }
                (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).RemnantShapes?.ForEach(drawObjects.Add);
                if (!wPFCamCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    wPFCamCanvas.RemanantMarkingTexts.ForEach(drawObjects.Add);
                }
                if (flag)
                {
                    rectangleF = GetPrintBounds(drawObjects);
                }
                else
                {
                    rectangleF = RectangleHelper.GetFullBoundingRectangle(drawObjects);
                    rectangleF.Inflate(15.0 * CommonConstants.MMScan, 15.0 * CommonConstants.MMScan);
                }
            }
            else
            {
                drawObjects.AddRange(CurrentCanvas.DataModel.DrawingObjects);
                IEnumerable<IDrawObject> otherObjects = CurrentCanvas.DataModel.DimensionLayer.Objects;
                if (!otherObjects.IsNullOrEmpty())
                {
                    drawObjects.AddRange(otherObjects);
                }
                if (!CurrentCanvas.DataModel.BackgroundLayer.Objects.IsNullOrEmpty())
                {
                    drawObjects.AddRange(CurrentCanvas.DataModel.BackgroundLayer.Objects);
                }
                rectangleF = RectangleHelper.GetFullBoundingRectangle(drawObjects);
            }
            (Avalonia.Media.DrawingGroup drawing, Avalonia.Size size) = CanvasObjectDrawing.RecordPrint(drawObjects, (CurrentCanvas as CamCanvas)?.ToolPath,
                rectangleF, CurrentCanvas.ConfigurationSettings);
            if (PresentPreview is { } present)
            {
                present(PrintControlFactory.CreatePreview(drawing, size));
                return;
            }
            Window preview = PrintControlFactory.Create(drawing, size, SelectPrintOutput);
            preview.Icon = ApplicationExtensions.BaseOwner?.Icon;
            DialogHelper.ApplyDialogResources(preview);
            DialogHelper.ShowAvaloniaDialog(null, preview);
        }

        private string? SelectPrintOutput(Window owner, string extension)
        {
            CommonEnums.FileExtension format = extension switch
            {
                "pdf" => CommonEnums.FileExtension.PDF,
                "xps" => CommonEnums.FileExtension.XPS,
                _ => CommonEnums.FileExtension.PRN
            };
            string fileName = CurrentCanvas.FileName;
            using SaveFileDialogWithPreview dialog = new(CurrentCanvas.CurrentApplicationMode, format)
            {
                SelectPathOnly = true,
                InitialDirectory = Path.GetDirectoryName(fileName),
                FileName = Path.GetFileNameWithoutExtension(fileName)
            };
            return dialog.ShowForSave(owner) ? dialog.GetFilePath() : null;
        }

        private static RectangleF GetPrintBounds(List<IDrawObject> drawObjects)
        {
            RectangleF rectangleF = RectangleHelper.GetFullBoundingRectangle(drawObjects);
            try
            {
                List<CAMShapeTool> list = [.. drawObjects.OfType<CAMShapeTool>()];
                foreach (CAMShapeTool item in list)
                {
                    CAMShapeTool cAMShapeTool = item;
                    if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape is { } bottomBevel)
                    {
                        List<IDrawObject> otherDrawObjects = [bottomBevel];
                        RectangleF fullBoundingRectangle = RectangleHelper.GetFullBoundingRectangle(otherDrawObjects);
                        rectangleF = RectangleF.Union(rectangleF, fullBoundingRectangle);
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return rectangleF;
        }

    }
}
