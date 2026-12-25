using SteelsFab.CadCam.Shared.ShapeHelpers;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class CopyAsArrayByOptionCadInputParam
    {
        public bool IsRectangularArray { get; set; }

        public bool IsPcikCenterPoint { get; set; }

        public bool IsOrientElementsAboutAxis { get; set; }

        public int PartsQty { get; set; }

        public int RowPartsQty { get; set; }

        public int ColumnPartsQty { get; set; }

        public double HorizontalDistanceBetweenParts { get; set; }

        public double VerticalDistanceBetweenParts { get; set; }

        public double CenterPointX { get; set; }

        public double CenterPointY { get; set; }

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
