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

        public CompareEllipseData(IDrawObject idrawObject_1, int int_1, double double_2, double double_3)
            : base(idrawObject_1, int_1)
        {
            XRadius = double_2;
            YRadius = double_3;
        }
    }
}
