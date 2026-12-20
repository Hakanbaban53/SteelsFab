using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command.CommandParameter
{
    public class TrimExtendParameter : ICommandParameter
    {
        public class TrimOperationData
        {
            [CompilerGenerated]
            private LineTool lineTool_0;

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

            public UnitPoint ReferencePoint { get; set; }

            public Dictionary<LineTool, UnitPoint> OriginalLines { get; set; }

            public TrimOperationData()
            {
                OriginalLines = new Dictionary<LineTool, UnitPoint>();
            }
        }

        public TrimOperationData Data { get; set; }

        public TrimExtendParameter()
        {
            Data = new TrimOperationData();
        }
    }
}
