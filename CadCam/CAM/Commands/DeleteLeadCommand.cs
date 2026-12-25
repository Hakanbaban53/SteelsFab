using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeleteLeadCommand : BaseCommand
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
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "CLICK_ON_LEAD_IN_LEAD_OUT_TO_DELETE"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_APPLICATION_ON_THE_WINDOW"));
        }

        public void DeleteLead(UnitPoint mousePoint)
        {
            MousePoint = mousePoint;
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.CurrentShape != CommonEnums.EShape.LeadInLeadOut)
            {
                return;
            }
            IDrawObject? idrawObject_ = null;
            List<CAMShapeTool> currentCamShapes = wPFCamCanvas.GetCurrentCamShapes();
            double double_ = 0.0;
            foreach (CAMShapeTool item in currentCamShapes)
            {
                UnitPoint pointOnShapeBorder = item.GetPointOnShapeBorder(wPFCamCanvas, MousePoint, ref idrawObject_, ref double_);
                if (!pointOnShapeBorder.IsEmpty)
                {
                    MousePoint = pointOnShapeBorder;
                    _ = wPFCamCanvas.ToolPath.DeleteLeadPoint((idrawObject_ ?? throw new UnreachableException("A point on the border belongs to a shape.")).Id);
                    break;
                }
            }
        }
    }
}
