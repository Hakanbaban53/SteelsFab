using System;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Sheets
{
    internal class UpdateSheetPreviewEventArgs : EventArgs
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
