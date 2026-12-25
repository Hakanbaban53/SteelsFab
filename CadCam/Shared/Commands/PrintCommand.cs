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
                Method0();
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas != null && CurrentCanvas.DataModel.DrawingObjects.Count > 0;
        }

        private void Method0()
        {
            CurrentCanvas.SetCommand(new NoneCommand());
            RectangleF rectangleF = default;
            List<IDrawObject> list_0 = [];
            if (CurrentCanvas is CamCanvas)
            {
                CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
                list_0.AddRange(CurrentCanvas.DataModel.DrawingObjects);
                bool flag = list_0.Any(idrawObject_0 => BevelShapeHelper.HasAnyBevelCloseShape(idrawObject_0 as CAMShapeTool));
                IEnumerable<IDrawObject> objects = CurrentCanvas.DataModel.DimensionLayer.Objects;
                if (!objects.IsNullOrEmpty())
                {
                    list_0.AddRange(objects);
                }
                (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).RemnantShapes?.ForEach(list_0.Add);
                if (!wPFCamCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    wPFCamCanvas.RemanantMarkingTexts.ForEach(list_0.Add);
                }
                if (flag)
                {
                    rectangleF = Method2(list_0);
                }
                else
                {
                    rectangleF = RectangleHelper.GetFullBoundingRectangle(list_0);
                    rectangleF.Inflate(15.0 * CommonConstants.MMScan, 15.0 * CommonConstants.MMScan);
                }
            }
            else
            {
                list_0.AddRange(CurrentCanvas.DataModel.DrawingObjects);
                IEnumerable<IDrawObject> objects2 = CurrentCanvas.DataModel.DimensionLayer.Objects;
                if (!objects2.IsNullOrEmpty())
                {
                    list_0.AddRange(objects2);
                }
                if (!CurrentCanvas.DataModel.BackgroundLayer.Objects.IsNullOrEmpty())
                {
                    list_0.AddRange(CurrentCanvas.DataModel.BackgroundLayer.Objects);
                }
                rectangleF = RectangleHelper.GetFullBoundingRectangle(list_0);
            }
            (Avalonia.Media.DrawingGroup drawing, Avalonia.Size size) = CanvasObjectDrawing.RecordPrint(list_0, (CurrentCanvas as CamCanvas)?.ToolPath,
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

        private static RectangleF Method2(List<IDrawObject> list_0)
        {
            RectangleF rectangleF = RectangleHelper.GetFullBoundingRectangle(list_0);
            try
            {
                List<CAMShapeTool> list = [.. list_0.OfType<CAMShapeTool>()];
                foreach (CAMShapeTool item in list)
                {
                    CAMShapeTool cAMShapeTool = item;
                    if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape is { } bottomBevel)
                    {
                        List<IDrawObject> list2 = [bottomBevel];
                        RectangleF fullBoundingRectangle = RectangleHelper.GetFullBoundingRectangle(list2);
                        rectangleF = RectangleF.Union(rectangleF, fullBoundingRectangle);
                    }
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return rectangleF;
        }

    }
}
