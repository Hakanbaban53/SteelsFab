using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareLineData : CompareShapeDataBase
    {
        [field: CompilerGenerated]
        public double Length
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Angle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CompareLineData(IDrawObject idrawObject1, int int1, double double2, double double3)
            : base(idrawObject1, int1)
        {
            Length = double2;
            Angle = double3;
        }
    }
}
