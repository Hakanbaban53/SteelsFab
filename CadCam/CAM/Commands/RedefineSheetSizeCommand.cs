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

            double num3 = 0.0;
            double num4 = 0.0;
            Configuration configuration = Configuration.GetConfiguration();
            double num = configuration.SheetWidth;
            double num2 = configuration.SheetHeight;
            if (wPFCamCanvas.GetCamShapes().Any())
            {
                foreach (CAMShapeTool camShape in wPFCamCanvas.GetCamShapes())
                {
                    if (camShape.BoundingBox.Right > num3)
                    {
                        num3 = camShape.BoundingBox.Right;
                    }
                    if (camShape.BoundingBox.Bottom > num4)
                    {
                        num4 = camShape.BoundingBox.Bottom;
                    }
                }
                num4 = Math.Round(num4, 3) + configuration.SheetTopMargin;
                num3 = Math.Round(num3, 3) + configuration.SheetRightMargin;
            }
            NewSheetSize newSheetSize = new()
            {
                Height = num2,
                UsedHeight = num4,
                Width = num,
                UsedWidth = num3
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
