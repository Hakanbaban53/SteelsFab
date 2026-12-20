using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class UndoRedoCommand : BaseCommand
    {
        [field: CompilerGenerated]
        public CommonEnums.eCommandType ParentCommandType
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UndoRedoCommand(CommonEnums.eCommandType eCommandType_1)
        {
            ParentCommandType = eCommandType_1;
        }

        public override void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            switch (ParentCommandType)
            {
                case CommonEnums.eCommandType.Undo:
                    if (CurrentCanvas.DataModel.CanUndo())
                    {
                        _ = CurrentCanvas.DataModel.DoUndo(CurrentCanvas);
                        CurrentCanvas.DataModel.ActiveLayer.IsDirty = true;
                        CurrentCanvas.DoInvalidate();
                    }
                    break;
                case CommonEnums.eCommandType.Redo:
                    if (CurrentCanvas.DataModel.CanRedo())
                    {
                        _ = CurrentCanvas.DataModel.DoRedo(CurrentCanvas);
                        CurrentCanvas.DataModel.ActiveLayer.IsDirty = true;
                        CurrentCanvas.DoInvalidate();
                    }
                    break;
            }
            CurrentCanvas.SetCommand(new NoneCommand());
        }
    }
}
