using System;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Sheets;

namespace SteelsCAM.CadCam
{
    public class UpdateSheetPreviewEventArgs : EventArgs
    {
        [CompilerGenerated]
        private SheetInfo sheetInfo_0;

        [CompilerGenerated]
        private int int_0;

        public SheetInfo SheetInfo
        {
            [CompilerGenerated]
            get
            {
                return sheetInfo_0;
            }
            [CompilerGenerated]
            set
            {
                sheetInfo_0 = value;
            }
        }

        public int SheetIndexInPanel
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }
    }
}
