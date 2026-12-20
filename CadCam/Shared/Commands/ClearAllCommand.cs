using System;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command
{
    public class ClearAllCommand : BaseCommand
    {
        private readonly DeleteCommand deleteCommand_0 = new();

        public ClearAllCommand(EventHandler eventHandler_0)
        {
            deleteCommand_0.OnManualNestingPartRemoved += eventHandler_0;
        }

        public override void Execute()
        {
            if (CanExecute())
            {
                CurrentCanvas.DisableMouseMove();
                method_0();
                CurrentCanvas.EnableMouseMove();
            }
        }

        private void method_0()
        {
            MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("WANT_TO_REMOVE_ALL_OBJECTS"), CommonFunction.GetUIMessage("CLEAR_ALL"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult == MessageBoxResult.No)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            if (CurrentCanvas is CadCanvas)
            {
                CurrentCanvas.ClearAll();
            }
            else
            {
                CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
                deleteCommand_0.CurrentCanvas = CurrentCanvas;
                deleteCommand_0.DeleteAllObjets();
                smethod_0(wPFCamCanvas.ToolPath);
                wPFCamCanvas.DeleteAllRemnant();
                wPFCamCanvas.DeleteAllTextMarkShapes();
                wPFCamCanvas.ToolPath.Clear();
                ManualNesting.ClearAll();
                wPFCamCanvas.DoInvalidate();
            }
            CurrentCanvas.SetCommand(new NoneCommand());
        }

        private static void smethod_0(ToolPath toolPath_0)
        {
            if (toolPath_0 == null || toolPath_0 == null || toolPath_0.Count <= 0)
            {
                return;
            }
            for (int num = toolPath_0.Count - 1; num > 0; num--)
            {
                if (toolPath_0[num] is RemnantLeadPoint)
                {
                    toolPath_0.RemoveAt(num);
                }
            }
        }
    }
}
