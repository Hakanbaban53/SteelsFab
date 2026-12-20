using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class TrimOperationData
    {
        [CompilerGenerated]
        private LineTool lineTool_0;

        [CompilerGenerated]
        private UnitPoint unitPoint_0;

        [CompilerGenerated]
        private Dictionary<LineTool, UnitPoint> dictionary_0;

        public LineTool ReferenceShape
        {
            [CompilerGenerated]
            get
            {
                return lineTool_0;
            }
            [CompilerGenerated]
            set
            {
                lineTool_0 = value;
            }
        }

        public UnitPoint ReferencePoint
        {
            [CompilerGenerated]
            get
            {
                return unitPoint_0;
            }
            [CompilerGenerated]
            set
            {
                unitPoint_0 = value;
            }
        }

        public Dictionary<LineTool, UnitPoint> OriginalLines
        {
            [CompilerGenerated]
            get
            {
                return dictionary_0;
            }
            [CompilerGenerated]
            set
            {
                dictionary_0 = value;
            }
        }

        public TrimOperationData()
        {
            OriginalLines = new Dictionary<LineTool, UnitPoint>();
        }
    }
}
