using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareCircleData : CompareShapeDataBase
    {
        [CompilerGenerated]
        private double double_0;

        public double Radius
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

        public CompareCircleData(IDrawObject idrawObject_1, int int_1, double double_1)
            : base(idrawObject_1, int_1)
        {
            Radius = double_1;
        }
    }
}
