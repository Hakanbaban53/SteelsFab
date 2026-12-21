using System.Collections.Generic;

namespace SteelsCAM.CadCam.Command
{
    public class CommonCutLeadPatternSelectionCommand : BaseCommand
    {
        public CommonCutLeadPatternSelectionCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType == CommandEnums.CommandSenderType.MouseMove && (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 || CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3))
            {
                CommonCutLeadPatternSelectionHelper.ModifyMouseCursor(mousePoint, CommonEnums.eShape.CommonCutLeadGuide);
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
                if (hitList != null && hitList.Count != 0 && CommonCutLeadPatternSelectionHelper.Initialize(CurrentCanvas, hitList, mousePoint))
                {
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                }
            }
            else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                CommonCutLeadPatternSelectionHelper.HitList = hitList;
                if (CommonCutLeadPatternSelectionHelper.ProcessInitialObjectSelection(mousePoint))
                {
                    ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                }
            }
            else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
            {
                CommonCutLeadPatternSelectionHelper.HitList = hitList;
                CommonCutLeadPatternSelectionHelper.ProcessObject(mousePoint, CommonEnums.eShape.CommonCutLeadGuide);
            }
        }

        public override void Cancel()
        {
            CommonCutGuideHelper.SetArrowCursor(CurrentCanvas);
            GuideTool.RemoveGuideFromCanvas(CurrentCanvas, CommonEnums.eShape.CommonCutLeadGuide);
            CommonCutLeadPatternSelectionHelper.Reset();
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string statusBarMessage = CurrentCanvas.GetStatusBarMessage("PATTERN");
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_COMMON_CUT_OBJECT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_OBJECT_TO_INITIATE_PATTERN");
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_ARROW_TO_SELECT_DIRECTION") + ", " + CurrentCanvas.GetStatusBarMessage("PRESS_I_TO_START_NEW_PATTERN");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
        }

        public void ModifyCommandStatus(CommandEnums.CommandStatusExtended commandStatusExtended1)
        {
            ShowCommandStatus(commandStatusExtended1);
        }
    }
}
