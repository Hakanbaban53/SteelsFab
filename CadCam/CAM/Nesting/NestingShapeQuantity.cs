using SteelsCAM.CadCam.CAM.Parts;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Nesting
{
    internal class NestingShapeQuantity
    {
        [field: CompilerGenerated]
        public CAMShapeTool? Camshape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int Quantity
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public int Remaining => Quantity - Nested;

        [field: CompilerGenerated]
        public int Nested
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CAMShapeTool[,]? ArrObjectsForNesting
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CAMShapeTool[,]? ArrObjectsForNestingCopy
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
