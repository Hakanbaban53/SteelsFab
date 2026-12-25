using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class CopyCommand : BaseCommand
    {
        public CopyParameter CommandParam { get; set; }

        public override void Execute()
        {
            if (CanExecute())
            {
                CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.ECommandType.Copy);
                CurrentOperationStatus = CommandEnums.CommandStatus.CopyMove;
                CurrentCanvas.DoInvalidate();
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint)
        {
            if (CanExecute() && CurrentOperationStatus != CommandEnums.CommandStatus.CopyStart)
            {
                CommandParam.MousePoint = mousePoint;
                CommandEnums.CommandStatus status = CurrentOperationStatus;
                if (status == CommandEnums.CommandStatus.CopyMove)
                {
                    _ = CurrentCanvas.MCommandHelper.HandleMouseMoveForMove(CommandParam.MousePoint);
                }
                else if (status == CommandEnums.CommandStatus.CopyEnd)
                {
                    CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.ECommandType.Copy);
                    CurrentCanvas.CurrentCommand = new NoneCommand();
                }

                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                CommandParam.MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.ECommandType.Copy);
                        CurrentOperationStatus = CommandEnums.CommandStatus.CopyMove;
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        _ = CurrentCanvas.MCommandHelper.HandleMouseMoveForMove(CommandParam.MousePoint);
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.ECommandType.Copy);
                        CurrentCanvas.CurrentCommand = new NoneCommand();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                CommandParam.MousePoint = mousePoint;
                switch (commandSenderType)
                {
                    case CommandEnums.CommandSenderType.MouseDown:
                        CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.ECommandType.Copy);
                        CurrentOperationStatus = CommandEnums.CommandStatus.CopyMove;
                        break;
                    case CommandEnums.CommandSenderType.MouseMove:
                        _ = CurrentCanvas.MCommandHelper.HandleMouseMoveForMove(CommandParam.MousePoint);
                        break;
                    case CommandEnums.CommandSenderType.MouseUp:
                        CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, CommonEnums.ECommandType.Copy);
                        CurrentCanvas.CurrentCommand = new NoneCommand();
                        break;
                    case CommandEnums.CommandSenderType.None:
                    case CommandEnums.CommandSenderType.MouseDownRight:
                    default:
                        break;
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas == null)
            {
                return false;
            }
            if (CurrentCanvas.DataModel.SelectedCount == 0)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return false;
            }
            return true;
        }

        public CopyCommand()
        {
            CommandParam = new CopyParameter();
            CurrentOperationStatus = CommandEnums.CommandStatus.CopyStart;
        }
    }
}
