using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class CopyAsArrayByOptionCadInputParam
    {
        [field: CompilerGenerated]
        public bool IsRectangularArray
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsPcikCenterPoint
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsOrientElementsAboutAxis
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int PartsQty
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int RowPartsQty
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int ColumnPartsQty
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double HorizontalDistanceBetweenParts
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double VerticalDistanceBetweenParts
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double CenterPointX
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double CenterPointY
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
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
