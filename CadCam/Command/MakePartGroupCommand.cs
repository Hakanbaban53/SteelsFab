using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.WPFCanvas;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class MakePartGroupCommand : BaseCommand
{
	public override void Execute()
	{
		if (!CanExecute())
		{
			return;
		}
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		if (wPFCamCanvas.DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			new NoneCommand().Execute();
			return;
		}
		List<CAMShapeTool> list = wPFCamCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
		if (!PartPanelHelper.IsValidShapesGrouping(list, wPFCamCanvas))
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			new NoneCommand().Execute();
			return;
		}
		GroupedPartInfo groupedPartInfo = PartPanelHelper.CreateGroupPart(list, wPFCamCanvas);
		if (groupedPartInfo != null)
		{
			wPFCamCanvas.PartsCollection.Add(groupedPartInfo);
		}
	}

	public override bool CanExecute()
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		return wPFCamCanvas != null;
	}
}
