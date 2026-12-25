using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class TrimOperationData
    {
        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        public LineTool? ReferenceShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UnitPoint ReferencePoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        [field: CompilerGenerated]
        public Dictionary<LineTool, UnitPoint> OriginalLines
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public TrimOperationData()
        {
            OriginalLines = [];
        }
    }
}
