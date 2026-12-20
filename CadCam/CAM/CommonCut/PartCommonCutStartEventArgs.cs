using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class PartCommonCutStartEventArgs : EventArgs
    {
        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;

        public CAMShapeTool OriginalCAMShape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_0 = value;
            }
        }
    }
}
