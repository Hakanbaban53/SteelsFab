using SteelsFab.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal class CompareEllipseData(IDrawObject idrawObject1, int int1, double double2, double double3) : CompareShapeDataBase(idrawObject1, int1)
    {
        [field: CompilerGenerated]
        public double XRadius
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = double2;

        [field: CompilerGenerated]
        public double YRadius
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = double3;
    }
}
