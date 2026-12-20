using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class OffsetOperationData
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
