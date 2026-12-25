using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class UndoRedoCommand(CommonEnums.ECommandType eCommandType1) : BaseCommand
    {
        public CommonEnums.ECommandType ParentCommandType { get; set; } = eCommandType1;

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            CommonEnums.ECommandType command = ParentCommandType;
            if (command == CommonEnums.ECommandType.Undo && CurrentCanvas.DataModel.CanUndo())
            {
                _ = CurrentCanvas.DataModel.DoUndo(CurrentCanvas);
                CurrentCanvas.DataModel.ActiveLayer.IsDirty = true;
                CurrentCanvas.DoInvalidate();
            }
            else if (command == CommonEnums.ECommandType.Redo && CurrentCanvas.DataModel.CanRedo())
            {
                _ = CurrentCanvas.DataModel.DoRedo(CurrentCanvas);
                CurrentCanvas.DataModel.ActiveLayer.IsDirty = true;
                CurrentCanvas.DoInvalidate();
            }

            CurrentCanvas.SetCommand(new NoneCommand());
        }
    }
}
