using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.DrawingDialogs;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessageBoxButtons = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal class MarkingOptionCommand(CommonEnums.eApplicationMode eApplicationMode1) : BaseCommand
    {
        [field: CompilerGenerated]
        public bool IsCAD
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = eApplicationMode1 == CommonEnums.eApplicationMode.CAD;

        [field: CompilerGenerated]
        public CommonEnums.eApplicationMode ApplicationMode
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = eApplicationMode1;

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
                Method0(list);
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private void Method0(List<IDrawObject> list_0)
        {
            if (list_0.Count == 0)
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
                ShapesToPerformMarking = list_0
            };
            MarkingCommandArgs markingCommandArgs_ = markingCommandArgs;
            MarkingCommand? markingCommand = MarkingCommand.CreateInstance(dialog.SelectedMarkingOption, markingCommandArgs_);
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
