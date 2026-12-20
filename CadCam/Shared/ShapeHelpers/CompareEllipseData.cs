using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareEllipseData : CompareShapeDataBase
    {
        [field: CompilerGenerated]
        public double XRadius
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double YRadius
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CompareEllipseData(IDrawObject idrawObject1, int int1, double double2, double double3)
            : base(idrawObject1, int1)
        {
            XRadius = double2;
            YRadius = double3;
        }
    }
}
