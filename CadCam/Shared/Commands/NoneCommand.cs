using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal class NoneCommand : BaseCommand
    {
        public NoneCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.None;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
            {
                if (CanExecute())
                {
                    CurrentCanvas.SetCommand(new SelectCommand());
                    CurrentCanvas.CurrentCommand.Execute(mousePoint, commandSenderType);
                }
                return;
            }
            if (CurrentCanvas.CurrentCommand is NoneCommand)
            {
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.None;
                ShowCommandStatus();
            }
            CurrentCanvas.DoInvalidate();
        }

        public override void Cancel()
        {
            CurrentCanvas.DataModel.DeselectedAllShapes();
        }

        public override void ShowCommandStatus()
        {
            CurrentCanvas.SetStatusBarMessage(string.Empty, string.Empty);
        }
    }
}
