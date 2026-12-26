using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class CommonCutLeadPatternSelectionCommand : BaseCommand
    {
        public CommonCutLeadPatternSelectionCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType == CommandEnums.CommandSenderType.MouseMove && (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 || CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3))
            {
                CommonCutLeadPatternSelectionHelper.ModifyMouseCursor(CurrentCanvas, mousePoint);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType != CommandEnums.CommandSenderType.MouseUp)
            {
                return;
            }
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                if (CommonCutLeadPatternSelectionHelper.Initialize(hitList))
                {
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                }
            }
            else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                if (CommonCutLeadPatternSelectionHelper.ProcessInitialObjectSelection(CurrentCanvas, hitList, mousePoint))
                {
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                }
            }
            else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
            {
                CommonCutLeadPatternSelectionHelper.ProcessObject(CurrentCanvas, hitList, mousePoint);
            }
        }

        public override void Cancel()
        {
            CommonCutGuideHelper.SetArrowCursor(CurrentCanvas);
            CommonCutLeadPatternSelectionHelper.ClearSelectionGuides(CurrentCanvas);
            CommonCutLeadPatternSelectionHelper.Reset();
        }

        public override void ShowCommandStatus()
        {
            string secondEmpty = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("PATTERN");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    secondEmpty = CurrentCanvas.GetStatusBarMessage("SELECT_COMMON_CUT_OBJECT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    secondEmpty = CurrentCanvas.GetStatusBarMessage("SELECT_OBJECT_TO_INITIATE_PATTERN");
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    secondEmpty = CurrentCanvas.GetStatusBarMessage("CLICK_ON_ARROW_TO_SELECT_DIRECTION") + ", " + CurrentCanvas.GetStatusBarMessage("PRESS_I_TO_START_NEW_PATTERN");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, secondEmpty);
        }

        public void ModifyCommandStatus(CommandEnums.CommandStatusExtended commandStatusExtended1)
        {
            ShowCommandStatus(commandStatusExtended1);
        }
    }
}
