using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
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
                    ApplyCommonCutCutting();
                }
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void ApplyCommonCutCutting()
        {
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            foreach (IDrawObject selectedObject in (wPFCamCanvas ?? throw new UnreachableException("wPFCamCanvas has no value.")).DataModel.SelectedObjects)
            {
                CAMShapeTool cAMShapeTool = (CAMShapeTool)selectedObject;
                if (cAMShapeTool.CAMShapeParam.CommonCutObjects != null && cAMShapeTool.CAMShapeParam.CommonCutObjects.Count != 0)
                {
                    CAMShapeTool camShape = cAMShapeTool;
                    LeadHelper.SetAutoCommonCutCuttingOrder(ref camShape, wPFCamCanvas);
                    continue;
                }
                break;
            }
        }
    }
}
