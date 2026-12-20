using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Command.CommandParameter
{
    public class TrimExtendParameter : ICommandParameter
    {
        public class TrimOperationData
        {
            [field: CompilerGenerated]
            public LineTool ReferenceShape
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public UnitPoint ReferencePoint { get; set; }

            public Dictionary<LineTool, UnitPoint> OriginalLines { get; set; }

            public TrimOperationData()
            {
                OriginalLines = [];
            }
        }

        public TrimOperationData Data { get; set; }

        public TrimExtendParameter()
        {
            Data = new TrimOperationData();
        }
    }
}
