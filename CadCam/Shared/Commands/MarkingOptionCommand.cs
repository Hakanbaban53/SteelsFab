using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class MarkingOptionCommand(CommonEnums.EApplicationMode eApplicationMode1) : BaseCommand
    {
        public bool IsCAD { get; set; } = eApplicationMode1 == CommonEnums.EApplicationMode.CAD;

        public CommonEnums.EApplicationMode ApplicationMode { get; set; } = eApplicationMode1;

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            List<IDrawObject> list = (CurrentCanvas.DataModel.SelectedCount > 0) ? [.. CurrentCanvas.DataModel.SelectedObjects] : [.. CurrentCanvas.DataModel.ActiveDrawingObjects];
            if (list.Count == 0)
            {
                _ = Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            try
            {
                ShowMarkingDialog(list);
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private void ShowMarkingDialog(List<IDrawObject> shapesToPerformMarking)
        {
            if (shapesToPerformMarking.Count == 0)
            {
                return;
            }
            UcMarkingOptionWindow dialog = new();
            DialogHelper.ShowAvaloniaDialog(CurrentCanvas.GetOwnerWindow(), dialog);
            if (!dialog.Accepted)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            MarkingCommandArgs markingCommandArgs = new()
            {
                IsCAD = IsCAD,
                CurrentOperationType = dialog.CurrentOperationType,
                SelectedMarkingValue = dialog.SelectedMarkingValue,
                SelectedMarkingOption = dialog.SelectedMarkingOption,
                IsOverWrite = dialog.IsOverWrite,
                ShapesToPerformMarking = shapesToPerformMarking
            };
            MarkingCommandArgs markingCommandArgs2 = markingCommandArgs;
            MarkingCommand? markingCommand = MarkingCommand.CreateInstance(dialog.SelectedMarkingOption, markingCommandArgs2);
            if (markingCommand == null)
            {
                CurrentCanvas.SetCommand(new NoneCommand());
                return;
            }
            CurrentCanvas.SetCommand(markingCommand);
            markingCommand.Execute();
            CurrentCanvas.DoInvalidate();
            CurrentCanvas.SetCommand(new NoneCommand());
        }
    }
}
