using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareLineData : CompareShapeDataBase
    {
        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        public double Length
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

        public double Angle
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

        public CompareLineData(IDrawObject idrawObject_1, int int_1, double double_2, double double_3)
            : base(idrawObject_1, int_1)
        {
            Length = double_2;
            Angle = double_3;
        }
    }
}
