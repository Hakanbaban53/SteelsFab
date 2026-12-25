using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System;
using System.Linq;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class RedefineSheetSizeCommand : BaseCommand
    {
        public override async void Execute()
        {
            if (!CanExecute())
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }

            double usedWidth = 0.0;
            double usedHeight = 0.0;
            Configuration configuration = Configuration.GetConfiguration();
            double num = configuration.SheetWidth;
            double height = configuration.SheetHeight;
            if (wPFCamCanvas.GetCamShapes().Any())
            {
                foreach (CAMShapeTool camShape in wPFCamCanvas.GetCamShapes())
                {
                    if (camShape.BoundingBox.Right > usedWidth)
                    {
                        usedWidth = camShape.BoundingBox.Right;
                    }
                    if (camShape.BoundingBox.Bottom > usedHeight)
                    {
                        usedHeight = camShape.BoundingBox.Bottom;
                    }
                }
                usedHeight = Math.Round(usedHeight, 3) + configuration.SheetTopMargin;
                usedWidth = Math.Round(usedWidth, 3) + configuration.SheetRightMargin;
            }
            NewSheetSize newSheetSize = new()
            {
                Height = height,
                UsedHeight = usedHeight,
                Width = num,
                UsedWidth = usedWidth
            };
            if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.SheetSize, newSheetSize).ConfigureAwait(true))
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (wPFCamCanvas.MCanvasSize.Height != newSheetSize.Height || wPFCamCanvas.MCanvasSize.Width != newSheetSize.Width)
            {
                configuration.SheetHeight = newSheetSize.Height;
                configuration.SheetWidth = newSheetSize.Width;
                Configuration.Save(configuration);
                Configuration.ReadAndUpdateLastJobConfig();
                wPFCamCanvas.UpdateConfiguration();
                ManualNesting.SetSheetRectange(wPFCamCanvas);
                wPFCamCanvas.RebuildCanvasGeometry();
                if (wPFCamCanvas.SelectedPanel is { } selectedPanel)
                {
                    selectedPanel.SheetSize = new SizeF(wPFCamCanvas.MCanvasSize.Width, wPFCamCanvas.MCanvasSize.Height);
                }
            }
            CurrentCanvas.SetCommand(new NoneCommand());
        }
    }
}
