using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using System;
using System.Linq;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class PipeSheetSizeCommand : BaseCommand
    {
        public override bool CanExecute()
        {
            if (CurrentCanvas.CurrentApplicationMode != CommonEnums.eApplicationMode.PipeCam)
            {
                Cancel();
                return false;
            }
            return base.CanExecute();
        }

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

            double num2 = 0.0;
            double num3 = 0.0;
            Configuration configuration = Configuration.GetConfiguration();
            double num = configuration.SheetWidth;
            _ = configuration.SheetHeight;
            if (wPFCamCanvas.GetCamShapes().Any())
            {
                foreach (CAMShapeTool camShape in wPFCamCanvas.GetCamShapes())
                {
                    if (camShape.BoundingBox.Right > num2)
                    {
                        num2 = camShape.BoundingBox.Right;
                    }
                    if (camShape.BoundingBox.Bottom > num3)
                    {
                        num3 = camShape.BoundingBox.Bottom;
                    }
                }
                num3 = Math.Round(num3, 3) + configuration.SheetTopMargin;
                num2 = Math.Round(num2, 3) + configuration.SheetRightMargin;
            }
            NewSheetSize newSheetSize = new()
            {
                Height = configuration.PipeDiameter,
                UsedHeight = (num3 / Math.PI).RoundToThreePrecision(),
                Width = num,
                UsedWidth = num2
            };
            if (!await CurrentCanvas.EditProperties(CommonEnums.PropertyGridUserControlType.PipeSheetSize, newSheetSize).ConfigureAwait(true))
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (wPFCamCanvas.MCanvasSize.Height != newSheetSize.Height || wPFCamCanvas.MCanvasSize.Width != newSheetSize.Width)
            {
                configuration.SheetHeight = newSheetSize.Height * Math.PI;
                configuration.SheetWidth = newSheetSize.Width;
                configuration.PipeDiameter = newSheetSize.Height;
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
