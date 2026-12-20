namespace SteelsCAM.CadCam.Command
{
    public interface ICommandStatus
    {
        void ShowCommandStatus();

        void ShowCommandStatus(CommandEnums.CommandStatusExtended commandStatusExtended_0);
    }
}
