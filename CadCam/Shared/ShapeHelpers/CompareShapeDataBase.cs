using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class CompareShapeDataBase
    {
        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private CompareShapeDataBase compareShapeDataBase_0;

        public IDrawObject DrawingObject
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_0;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_0 = value;
            }
        }

        public int Index
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            set
            {
                int_0 = value;
            }
        }

        public CompareShapeDataBase Next
        {
            [CompilerGenerated]
            get
            {
                return compareShapeDataBase_0;
            }
            [CompilerGenerated]
            set
            {
                compareShapeDataBase_0 = value;
            }
        }

        public CompareShapeDataBase(IDrawObject idrawObject_1, int int_1)
        {
            DrawingObject = idrawObject_1;
            Index = int_1;
        }
    }
}
