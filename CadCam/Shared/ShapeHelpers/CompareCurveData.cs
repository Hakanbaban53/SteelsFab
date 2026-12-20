using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareCurveData : CompareShapeDataBase
    {
        [field: CompilerGenerated]
        public double Radius
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double Length
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double StartAngle
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CompareCurveData(IDrawObject idrawObject_1, int int_1, double double_3, double double_4, double double_5)
            : base(idrawObject_1, int_1)
        {
            Radius = double_3;
            Length = double_4;
            StartAngle = double_5;
        }
    }
}
