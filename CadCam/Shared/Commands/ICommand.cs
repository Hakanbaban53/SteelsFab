using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;
using Avalonia.Input;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal interface ICommand
    {
        bool CanCompleteExecution { get; set; }

        bool CanCancelExecution { get; set; }

        bool CaptureSnapPoint { get; set; }

        CommonCanvas CurrentCanvas { get; set; }

        CommandEnums.CommandStatus CurrentOperationStatus { get; set; }

        CommandEnums.CommandStatusExtended CurrentCommandStatusExtended { get; set; }

        void Execute();

        void Execute(UnitPoint mousePoint);

        void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType);

        void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType);

        void Execute(UnitPoint mousePoint, CommandEnums.KeySenderType keySenderType, Key key);

        bool CanExecute();

        void Complete();

        void Cancel();
    }
}
