using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal class ZoomCommand : BaseCommand
    {
        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute() || CurrentCanvas.DirectXCanvas is not { } canvas)
            {
                return;
            }

            switch (commandSenderType)
            {
                case CommandEnums.CommandSenderType.MouseDown:
                    canvas.ZoomAt(mousePoint, zoomIn: true);
                    break;
                case CommandEnums.CommandSenderType.MouseDownRight:
                    canvas.ZoomAt(mousePoint, zoomIn: false);
                    break;
                case CommandEnums.CommandSenderType.None:
                case CommandEnums.CommandSenderType.MouseMove:
                case CommandEnums.CommandSenderType.MouseUp:
                default:
                    break;
            }
        }

        public override void Cancel()
        {
            CurrentCanvas.SelectionRectangle = null;
            CurrentCanvas.SetCommand(new SelectCommand());
        }
    }
}
