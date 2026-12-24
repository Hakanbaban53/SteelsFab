using SteelsCAM.CadCam.Shared.Core;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.ShapeHelpers
{
    internal class CompareShapeDataBase(IDrawObject idrawObject1, int int1)
    {
        [field: CompilerGenerated]
        public IDrawObject DrawingObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = idrawObject1;

        [field: CompilerGenerated]
        public int Index
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = int1;

        [field: CompilerGenerated]
        public CompareShapeDataBase? Next
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
