using System;
using System.Linq;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command;

public class RedefineSheetSizeCommand : BaseCommand
{
	public override void Execute()
	{
		if (!CanExecute())
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		if (!(CurrentCanvas is WPFCamCanvas wPFCamCanvas))
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		double num = -1.0;
		double num2 = -1.0;
		double num3 = 0.0;
		double num4 = 0.0;
		Configuration configuration = Configuration.GetConfiguration();
		num = configuration.SheetWidth;
		num2 = configuration.SheetHeight;
		if (wPFCamCanvas.GetCamShapes().Count() != 0)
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
		NewSheetSize newSheetSize = new NewSheetSize();
		newSheetSize.Height = num2;
		newSheetSize.UsedHeight = num4;
		newSheetSize.Width = num;
		newSheetSize.UsedWidth = num3;
		NewSheetSize object_ = newSheetSize;
		FrmPropertyGridDialog frmPropertyGridDialog = new FrmPropertyGridDialog(CommonEnums.PropertyGridUserControlType.SheetSize, object_);
		if (!frmPropertyGridDialog.ShowModal())
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		NewSheetSize newSheetSize2 = (NewSheetSize)frmPropertyGridDialog.GetModifiedData();
		if (newSheetSize2 == null)
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		if (wPFCamCanvas.MCanvasSize.Height != newSheetSize2.Height || wPFCamCanvas.MCanvasSize.Width != newSheetSize2.Width)
		{
			configuration.SheetHeight = newSheetSize2.Height;
			configuration.SheetWidth = newSheetSize2.Width;
			Configuration.Save(configuration);
			Configuration.ReadAndUpdateLastJobConfig();
			wPFCamCanvas.UpdateConfiguration();
			WPFManualNesting.SetSheetRectange(wPFCamCanvas);
			wPFCamCanvas.RebuildCanvasGeometry();
			if (wPFCamCanvas.SelectedPanel != null)
			{
				wPFCamCanvas.SelectedPanel.SheetSize = new SizeF(wPFCamCanvas.MCanvasSize.Width, wPFCamCanvas.MCanvasSize.Height);
			}
		}
		CurrentCanvas.SetCommand(new NoneCommand());
	}
}
