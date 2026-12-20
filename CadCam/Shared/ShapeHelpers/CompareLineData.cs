using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareLineData(IDrawObject idrawObject1, int int1, double double2, double double3) : CompareShapeDataBase(idrawObject1, int1)
    {
        [field: CompilerGenerated]
        public double Length
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = double2;

        [field: CompilerGenerated]
        public double Angle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = double3;
    }
}
