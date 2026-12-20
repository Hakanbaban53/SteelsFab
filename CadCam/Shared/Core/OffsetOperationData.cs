using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class OffsetOperationData
    {
        [CompilerGenerated]
        private List<OffsetLineData> list_0;

        public List<OffsetLineData> OffsetLines
        {
            [CompilerGenerated]
            get
            {
                return list_0;
            }
            [CompilerGenerated]
            set
            {
                list_0 = value;
            }
        }

        public OffsetOperationData()
        {
            OffsetLines = new List<OffsetLineData>();
        }
    }
}
