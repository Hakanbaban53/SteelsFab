using SteelsFab.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class NewSheetSize
    {
        [field: CompilerGenerated]
        [LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
        [LocalizedDisplayName("Width")]
        [LocCategory("Size")]
        public double Height
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double UsedHeight
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocalizedDisplayName("Length")]
        [LocCategory("Size")]
        [LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
        public double Width
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double UsedWidth
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
