using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class SheetSize
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [LocCategory("Size")]
        [LocalizedDescription("ENTER_SHEET_SIZE")]
        [LocalizedDisplayName("Width")]
        public double Height
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        [LocCategory("Size")]
        [LocalizedDisplayName("Length")]
        [LocalizedDescription("ENTER_SHEET_SIZE")]
        public double Width
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }
    }
}
