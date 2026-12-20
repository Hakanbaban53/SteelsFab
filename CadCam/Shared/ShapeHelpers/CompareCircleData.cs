using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareCircleData(IDrawObject idrawObject1, int int1, double double1) : CompareShapeDataBase(idrawObject1, int1)
    {
        [field: CompilerGenerated]
        public double Radius
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = double1;
    }
}
