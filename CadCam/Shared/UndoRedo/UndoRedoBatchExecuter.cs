using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.UndoRedo
{
    public class UndoRedoBatchExecuter
    {

        [CompilerGenerated]
        private bool bool_0;

        public bool AnyLeadCommand
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public UndoRedoBatchExecuter(ICanvas icanvas_1, List<IUndoRedoBase> list_1)
        {
            AnyLeadCommand = false;
        }
    }
}
