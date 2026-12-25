using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.Shared.Core;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class BevelPiercingCommand : BaseCommand
    {
        public BevelPiercingCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                ShowCommandStatus();
                Method0(mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_PIERCING_HOLE_THAT_YOU_WANT_TO_MAKE_BEVEL_PIERCING_HOLE");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is not null and CamCanvas;
        }

        private void Method0(UnitPoint unitPoint_1)
        {
            if (CurrentCanvas is not CamCanvas camCanvas)
            {
                return;
            }
            SelectedLeadPoint? selectedLeadPoint_0 = LeadSelectionHelper.GetLeadPoint(camCanvas, unitPoint_1);
            if (selectedLeadPoint_0 == null)
            {
                return;
            }
            if (selectedLeadPoint_0.ChildLeadPoint == null)
            {
                if (!Method_1(selectedLeadPoint_0.LeadPoint))
                {
                    return;
                }
                selectedLeadPoint_0.LeadPoint.ToggleBevelPiercing();
            }
            else
            {
                if (!Method_1(selectedLeadPoint_0.ChildLeadPoint))
                {
                    return;
                }
                selectedLeadPoint_0.ChildLeadPoint.ToggleBevelPiercing();
            }
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
            });
            camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.LeadPoint;
        }

        private static bool Method_1(LeadPoint? leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return false;
            }
            IDrawObject? drawObject = leadPoint_0.DrawObjects.FirstOrDefault();
            return drawObject != null && drawObject.ShapeParam.Bevel != null && (drawObject.ShapeParam.Bevel.TopAngle != 0.0 || drawObject.ShapeParam.Bevel.TopHeight != 0.0 || drawObject.ShapeParam.Bevel.BottomAngle != 0.0 || drawObject.ShapeParam.Bevel.BottomHeight != 0.0) && (leadPoint_0.Type != BevelCuttingType.Side || drawObject.ShapeParam.Bevel.SideHeight <= 0.0);
        }
    }
}
