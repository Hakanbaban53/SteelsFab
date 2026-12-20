using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareEllipseData : CompareShapeDataBase
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        public double XRadius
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

        public double YRadius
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

        public CompareEllipseData(IDrawObject idrawObject_1, int int_1, double double_2, double double_3)
            : base(idrawObject_1, int_1)
        {
            XRadius = double_2;
            YRadius = double_3;
        }
    }
}
