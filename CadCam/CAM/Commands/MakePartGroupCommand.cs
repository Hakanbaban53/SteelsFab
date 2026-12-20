using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class MakePartGroupCommand : BaseCommand
    {
        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            if (wPFCamCanvas.DataModel.SelectedCount == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                new NoneCommand().Execute();
                return;
            }
            List<CAMShapeTool> list = wPFCamCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
            if (!PartPanelHelper.IsValidShapesGrouping(list, wPFCamCanvas))
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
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
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            return wPFCamCanvas != null;
        }
    }
}
