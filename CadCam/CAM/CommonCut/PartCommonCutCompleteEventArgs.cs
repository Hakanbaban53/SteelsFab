using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class PartCommonCutCompleteEventArgs : EventArgs
    {
        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_1;

        [CompilerGenerated]
        private int int_0;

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

        public CAMShapeTool CommonCutShape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_1;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_1 = value;
            }
        }

    }
}
