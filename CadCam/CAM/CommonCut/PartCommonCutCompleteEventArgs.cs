using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class PartCommonCutCompleteEventArgs : EventArgs
    {
        [field: CompilerGenerated]
        public CAMShapeTool? OriginalCAMShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CAMShapeTool? CommonCutShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

    }
}
