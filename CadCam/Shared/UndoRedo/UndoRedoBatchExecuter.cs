using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.UndoRedo
{
    public class UndoRedoBatchExecuter
    {
        [field: CompilerGenerated]
        public bool AnyLeadCommand
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UndoRedoBatchExecuter(ICanvas icanvas1, List<IUndoRedoBase> list1)
        {
            AnyLeadCommand = false;
        }
    }
}
