using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class CloseShapeTestResult
    {
        [field: CompilerGenerated]
        public bool IsPassed
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<CloseShapeTool>? CloseShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<List<IShapeParameter>>? SelftIntersectingObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }
    }
}
