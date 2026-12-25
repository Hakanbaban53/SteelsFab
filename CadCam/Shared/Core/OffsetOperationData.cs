using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class OffsetOperationData
    {
        public List<OffsetLineData> OffsetLines { get; set; }

        public OffsetOperationData()
        {
            OffsetLines = [];
        }
    }
}
