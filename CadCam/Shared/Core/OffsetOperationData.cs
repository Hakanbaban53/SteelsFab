using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OffsetOperationData
    {
        [field: CompilerGenerated]
        public List<OffsetLineData> OffsetLines
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public OffsetOperationData()
        {
            OffsetLines = [];
        }
    }
}
