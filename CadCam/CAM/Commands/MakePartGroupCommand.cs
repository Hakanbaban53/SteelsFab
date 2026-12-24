using SteelsCAM.CadCam.CAM.Canvases;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Parts;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class MakePartGroupCommand : BaseCommand
    {
        public override void Execute()
        {
            if (!CanExecute() || CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            if (wPFCamCanvas.DataModel.SelectedCount == 0)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                new NoneCommand().Execute();
                return;
            }
            List<CAMShapeTool> list = [.. wPFCamCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()];
            if (!PartPanelHelper.IsValidShapesGrouping(list, wPFCamCanvas))
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("INSUFFICIENT_GROUPING_PARTS"), CommonFunction.GetUIMessage("INVALID_GROUP_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                new NoneCommand().Execute();
                return;
            }
            GroupedPartInfo groupedPartInfo = PartPanelHelper.CreateGroupPart(list, wPFCamCanvas);
            wPFCamCanvas.PartsCollection.Add(groupedPartInfo);
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }
    }
}
