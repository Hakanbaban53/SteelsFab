using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command
{
    public class UndoRedoCommand : BaseCommand
    {
        [CompilerGenerated]
        private CommonEnums.eCommandType eCommandType_0;

        public CommonEnums.eCommandType ParentCommandType
        {
            [CompilerGenerated]
            get
            {
                return eCommandType_0;
            }
            [CompilerGenerated]
            set
            {
                eCommandType_0 = value;
            }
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
                        CurrentCanvas.DataModel.DoUndo(CurrentCanvas);
                        CurrentCanvas.DataModel.ActiveLayer.IsDirty = true;
                        CurrentCanvas.DoInvalidate();
                    }
                    break;
                case CommonEnums.eCommandType.Redo:
                    if (CurrentCanvas.DataModel.CanRedo())
                    {
                        CurrentCanvas.DataModel.DoRedo(CurrentCanvas);
                        CurrentCanvas.DataModel.ActiveLayer.IsDirty = true;
                        CurrentCanvas.DoInvalidate();
                    }
                    break;
            }
            CurrentCanvas.SetCommand(new NoneCommand());
        }
    }
}
