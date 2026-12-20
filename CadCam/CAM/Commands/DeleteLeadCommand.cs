using System.Collections.Generic;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class DeleteLeadCommand : BaseCommand
    {
        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseDown && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                DeleteLead(mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_LEAD_IN_LEAD_OUT_TO_DELETE");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_APPLICATION_ON_THE_WINDOW");
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        public void DeleteLead(UnitPoint unitPoint_1)
        {
            MousePoint = unitPoint_1;
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.CurrentShape != CommonEnums.eShape.LeadInLeadOut)
            {
                return;
            }
            IDrawObject idrawObject_ = null;
            List<CAMShapeTool> currentCamShapes = wPFCamCanvas.GetCurrentCamShapes();
            double double_ = 0.0;
            foreach (CAMShapeTool item in currentCamShapes)
            {
                UnitPoint pointOnShapeBorder = item.GetPointOnShapeBorder(wPFCamCanvas, MousePoint, ref idrawObject_, ref double_);
                if (!pointOnShapeBorder.IsEmpty)
                {
                    MousePoint = pointOnShapeBorder;
                    _ = wPFCamCanvas.ToolPath.DeleteLeadPoint(idrawObject_.Id);
                    break;
                }
            }
        }
    }
}
