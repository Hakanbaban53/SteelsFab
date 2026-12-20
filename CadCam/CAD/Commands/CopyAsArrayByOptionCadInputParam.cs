using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command
{
    public class CopyAsArrayByOptionCadInputParam
    {
        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private bool bool_1;

        [CompilerGenerated]
        private bool bool_2;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private int int_1;

        [CompilerGenerated]
        private int int_2;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private double double_3;

        public bool IsRectangularArray
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
        }

        public bool IsPcikCenterPoint
        {
            [CompilerGenerated]
            get
            {
                return bool_1;
            }
            [CompilerGenerated]
            set
            {
                bool_1 = value;
            }
        }

        public bool IsOrientElementsAboutAxis
        {
            [CompilerGenerated]
            get
            {
                return bool_2;
            }
            [CompilerGenerated]
            set
            {
                bool_2 = value;
            }
        }

        public int PartsQty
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

        public int RowPartsQty
        {
            [CompilerGenerated]
            get
            {
                return int_1;
            }
            [CompilerGenerated]
            set
            {
                int_1 = value;
            }
        }

        public int ColumnPartsQty
        {
            [CompilerGenerated]
            get
            {
                return int_2;
            }
            [CompilerGenerated]
            set
            {
                int_2 = value;
            }
        }

        public double HorizontalDistanceBetweenParts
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

        public double VerticalDistanceBetweenParts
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

        public double CenterPointX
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

        public double CenterPointY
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

        public CopyAsArrayByOptionCadInputParam()
        {
            PartsQty = 4;
            RowPartsQty = 4;
            ColumnPartsQty = 4;
            HorizontalDistanceBetweenParts = 1.0 * CommonConstants.MMScan;
            VerticalDistanceBetweenParts = 1.0 * CommonConstants.MMScan;
            CenterPointX = 0.0;
            CenterPointY = 0.0;
            IsRectangularArray = true;
            IsPcikCenterPoint = false;
            IsOrientElementsAboutAxis = true;
        }
    }
}
