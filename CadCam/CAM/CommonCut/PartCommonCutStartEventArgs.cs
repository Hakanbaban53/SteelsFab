using SteelsFab.CadCam.CAM.Parts;
using System;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.CommonCut
{
    internal class PartCommonCutStartEventArgs : EventArgs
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
