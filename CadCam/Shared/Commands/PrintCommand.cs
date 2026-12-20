using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs;
using SteelsCAM.DrawingGeometry;
using SteelsCAM.Printing.Utils;
using SteelsCAM.Printing.Views;

namespace SteelsCAM.CadCam.Command
{
    public class PrintCommand : BaseCommand
    {
        internal Action<PrintControlView> PresentPreview { get; set; }

        public override void Execute()
        {
            if (CanExecute())
            {
                method_0();
            }
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas != null)
            {
                return CurrentCanvas.DataModel.DrawingObjects.Count > 0;
            }
            return false;
        }

        private void method_0()
        {
            CurrentCanvas.SetCommand(new NoneCommand());
            RectangleF rectangleF = default;
            List<IDrawObject> list_0 = new();
            if (CurrentCanvas is CamCanvas)
            {
                CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
                list_0.AddRange(CurrentCanvas.DataModel.DrawingObjects);
                bool flag = list_0.Any((IDrawObject idrawObject_0) => BevelShapeHelper.HasAnyBevelCloseShape(idrawObject_0 as CAMShapeTool));
                IEnumerable<IDrawObject> objects = CurrentCanvas.DataModel.DimensionLayer.Objects;
                if (!objects.IsNullOrEmpty())
                {
                    list_0.AddRange(objects);
                }
                if (wPFCamCanvas.RemnantShapes != null)
                {
                    wPFCamCanvas.RemnantShapes.ForEach((RemnantTool remnantTool_0) =>
                    {
                        list_0.Add(remnantTool_0);
                    });
                }
                if (!wPFCamCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    wPFCamCanvas.RemanantMarkingTexts.ForEach((TextMarkTool textMarkTool_0) =>
                    {
                        list_0.Add(textMarkTool_0);
                    });
                }
                if (flag)
                {
                    rectangleF = method_2(list_0);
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

        private string SelectPrintOutput(Window owner, string extension)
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

        private RectangleF method_2(List<IDrawObject> list_0)
        {
            RectangleF rectangleF = RectangleHelper.GetFullBoundingRectangle(list_0);
            try
            {
                List<CAMShapeTool> list = list_0.OfType<CAMShapeTool>().ToList();
                foreach (CAMShapeTool item in list)
                {
                    CAMShapeTool cAMShapeTool = item;
                    if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                    {
                        List<IDrawObject> list2 = new();
                        list2.Add(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape);
                        RectangleF fullBoundingRectangle = RectangleHelper.GetFullBoundingRectangle(list2);
                        rectangleF = RectangleF.Union(rectangleF, fullBoundingRectangle);
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return rectangleF;
        }

    }
}
