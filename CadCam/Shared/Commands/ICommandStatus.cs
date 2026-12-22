namespace SteelsCAM.CadCam.Shared.Commands
{
    public interface ICommandStatus
    {
        void ShowCommandStatus();

        void ShowCommandStatus(CommandEnums.CommandStatusExtended commandStatusExtended0);
    }
}
