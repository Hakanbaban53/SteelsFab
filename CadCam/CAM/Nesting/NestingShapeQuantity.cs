using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    public class NestingShapeQuantity
    {
        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private int int_1;

        [CompilerGenerated]
        private CAMShapeTool[,] camshapeTool_1;

        [CompilerGenerated]
        private CAMShapeTool[,] camshapeTool_2;

        public CAMShapeTool Camshape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_0 = value;
            }
        }

        public int Quantity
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

        public int Remaining => Quantity - Nested;

        public int Nested
        {
            [CompilerGenerated]
            get
            {
                return int_1;
            }
            [CompilerGenerated]
            set
            {
                int_1 = value;
            }
        }

        public CAMShapeTool[,] ArrObjectsForNesting
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_1;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_1 = value;
            }
        }

        public CAMShapeTool[,] ArrObjectsForNestingCopy
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_2;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_2 = value;
            }
        }
    }
}
