using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class AutoCommonCutPartCuttingCommand : BaseCommand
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
                    method_0();
                }
            }
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is CamCanvas;
        }

        private void method_0()
        {
            CamCanvas? wPFCamCanvas = CurrentCanvas as CamCanvas;
            foreach (IDrawObject selectedObject in wPFCamCanvas.DataModel.SelectedObjects)
            {
                CAMShapeTool? cAMShapeTool = selectedObject as CAMShapeTool;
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
