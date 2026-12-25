using SteelsFab.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.ShapeHelpers
{
    internal class CompareCircleData(IDrawObject idrawObject1, int int1, double double1) : CompareShapeDataBase(idrawObject1, int1)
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
