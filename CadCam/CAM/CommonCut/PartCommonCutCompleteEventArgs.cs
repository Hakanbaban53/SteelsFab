using SteelsFab.CadCam.CAM.Parts;
using System;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.CommonCut
{
    internal class PartCommonCutCompleteEventArgs : EventArgs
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
