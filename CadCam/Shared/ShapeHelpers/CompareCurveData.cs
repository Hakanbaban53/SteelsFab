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

        public CompareCurveData(IDrawObject idrawObject1, int int1, double double3, double double4, double double5)
            : base(idrawObject1, int1)
        {
            Radius = double3;
            Length = double4;
            StartAngle = double5;
        }
    }
}
