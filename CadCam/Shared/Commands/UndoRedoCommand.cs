using SteelsCAM.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal class UndoRedoCommand(CommonEnums.eCommandType eCommandType1) : BaseCommand
    {
        [field: CompilerGenerated]
        public CommonEnums.eCommandType ParentCommandType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = eCommandType1;

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            CommonEnums.eCommandType command = ParentCommandType;
            if (command == CommonEnums.eCommandType.Undo && CurrentCanvas.DataModel.CanUndo())
            {
                _ = CurrentCanvas.DataModel.DoUndo(CurrentCanvas);
                CurrentCanvas.DataModel.ActiveLayer.IsDirty = true;
                CurrentCanvas.DoInvalidate();
            }
            else if (command == CommonEnums.eCommandType.Redo && CurrentCanvas.DataModel.CanRedo())
            {
                _ = CurrentCanvas.DataModel.DoRedo(CurrentCanvas);
                CurrentCanvas.DataModel.ActiveLayer.IsDirty = true;
                CurrentCanvas.DoInvalidate();
            }

            CurrentCanvas.SetCommand(new NoneCommand());
        }
    }
}
