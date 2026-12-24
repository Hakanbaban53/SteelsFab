using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System.Diagnostics;
using SteelsCAM.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
{
    internal class AutoCommonCutPartCuttingCommand : BaseCommand
    {
        public override void Execute()
        {
            if (CanExecute())
            {
                if (CurrentCanvas.DataModel.SelectedCount == 0)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                    CurrentCanvas.SetCommand(new NoneCommand());
                }
                else
                {
                    Method0();
                }
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void Method0()
        {
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            foreach (IDrawObject selectedObject in (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).DataModel.SelectedObjects)
            {
                CAMShapeTool cAMShapeTool = (CAMShapeTool)selectedObject;
                if (cAMShapeTool.CAMShapeParam.CommonCutObjects != null && cAMShapeTool.CAMShapeParam.CommonCutObjects.Count != 0)
                {
                    CAMShapeTool camshapeTool_ = cAMShapeTool;
                    LeadHelper.SetAutoCommonCutCuttingOrder(ref camshapeTool_, wPFCamCanvas);
                    continue;
                }
                break;
            }
        }
    }
}
