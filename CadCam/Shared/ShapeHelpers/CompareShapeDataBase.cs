using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareShapeDataBase
    {
        [field: CompilerGenerated]
        public IDrawObject DrawingObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int Index
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CompareShapeDataBase Next
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public CompareShapeDataBase(IDrawObject idrawObject1, int int1)
        {
            DrawingObject = idrawObject1;
            Index = int1;
        }
    }
}
