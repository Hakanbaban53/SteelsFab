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
                ToggleBevelPiercing(mousePoint);
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "CLICK_ON_PIERCING_HOLE_THAT_YOU_WANT_TO_MAKE_BEVEL_PIERCING_HOLE"));
        }

        public override bool CanExecute()
        {
            return CurrentCanvas is not null and CamCanvas;
        }

        private void ToggleBevelPiercing(UnitPoint unitPoint)
        {
            if (CurrentCanvas is not CamCanvas camCanvas)
            {
                return;
            }
            SelectedLeadPoint? leadPoint = LeadSelectionHelper.GetLeadPoint(camCanvas, unitPoint);
            if (leadPoint == null)
            {
                return;
            }
            if (leadPoint.ChildLeadPoint == null)
            {
                if (!CanPierceBevel(leadPoint.LeadPoint))
                {
                    return;
                }
                leadPoint.LeadPoint.ToggleBevelPiercing();
            }
            else
            {
                if (!CanPierceBevel(leadPoint.ChildLeadPoint))
                {
                    return;
                }
                leadPoint.ChildLeadPoint.ToggleBevelPiercing();
            }
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                camCanvas.ToolPath[leadPoint.LeadPointIndex] = leadPoint.OriginalLeadPoint;
            });
            camCanvas.ToolPath[leadPoint.LeadPointIndex] = leadPoint.LeadPoint;
        }

        private static bool CanPierceBevel(LeadPoint? leadPoint)
        {
            if (leadPoint == null)
            {
                return false;
            }
            IDrawObject? drawObject = leadPoint.DrawObjects.FirstOrDefault();
            return drawObject != null && drawObject.ShapeParam.Bevel != null && (drawObject.ShapeParam.Bevel.TopAngle != 0.0 || drawObject.ShapeParam.Bevel.TopHeight != 0.0 || drawObject.ShapeParam.Bevel.BottomAngle != 0.0 || drawObject.ShapeParam.Bevel.BottomHeight != 0.0) && (leadPoint.Type != BevelCuttingType.Side || drawObject.ShapeParam.Bevel.SideHeight <= 0.0);
        }
    }
}
