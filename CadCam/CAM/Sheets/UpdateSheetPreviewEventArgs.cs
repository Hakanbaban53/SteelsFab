using System;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Sheets;

namespace SteelsCAM.CadCam
{
    public class UpdateSheetPreviewEventArgs : EventArgs
    {
        [field: CompilerGenerated]
        public SheetInfo? SheetInfo
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int SheetIndexInPanel
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
