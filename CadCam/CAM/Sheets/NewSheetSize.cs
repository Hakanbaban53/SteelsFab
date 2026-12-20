using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class NewSheetSize
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private double double_3;

        [LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
        [LocalizedDisplayName("Width")]
        [LocCategory("Size")]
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

        public double UsedHeight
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

        [LocalizedDisplayName("Length")]
        [LocCategory("Size")]
        [LocalizedDescription("ENTER_NEW_SHEET_SIZE")]
        public double Width
        {
            [CompilerGenerated]
            get
            {
                return double_2;
            }
            [CompilerGenerated]
            set
            {
                double_2 = value;
            }
        }

        public double UsedWidth
        {
            [CompilerGenerated]
            get
            {
                return double_3;
            }
            [CompilerGenerated]
            set
            {
                double_3 = value;
            }
        }
    }
}
