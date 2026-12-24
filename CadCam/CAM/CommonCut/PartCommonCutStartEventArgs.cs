using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class PartCommonCutStartEventArgs : EventArgs
    {
        [field: CompilerGenerated]
        public CAMShapeTool? OriginalCAMShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
