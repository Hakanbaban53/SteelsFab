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

        public CompareCircleData(IDrawObject idrawObject1, int int1, double double1)
            : base(idrawObject1, int1)
        {
            Radius = double1;
        }
    }
}
