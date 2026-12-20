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

        public CompareLineData(IDrawObject idrawObject_1, int int_1, double double_2, double double_3)
            : base(idrawObject_1, int_1)
        {
            Length = double_2;
            Angle = double_3;
        }
    }
}
