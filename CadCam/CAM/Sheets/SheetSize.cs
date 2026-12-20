using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class SheetSize
    {
        [field: CompilerGenerated]
        [LocCategory("Size")]
        [LocalizedDescription("ENTER_SHEET_SIZE")]
        [LocalizedDisplayName("Width")]
        public double Height
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        [LocCategory("Size")]
        [LocalizedDisplayName("Length")]
        [LocalizedDescription("ENTER_SHEET_SIZE")]
        public double Width
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
