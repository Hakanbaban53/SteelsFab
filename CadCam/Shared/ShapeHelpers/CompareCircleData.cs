using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareCircleData : CompareShapeDataBase
    {
        [field: CompilerGenerated]
        public double Radius
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CompareCircleData(IDrawObject idrawObject_1, int int_1, double double_1)
            : base(idrawObject_1, int_1)
        {
            Radius = double_1;
        }
    }
}
