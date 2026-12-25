namespace SteelsFab.CadCam.Shared.Commands
{
    internal interface ICommandStatus
    {
        void ShowCommandStatus();

        void ShowCommandStatus(CommandEnums.CommandStatusExtended commandStatusExtended0);
    }
}
