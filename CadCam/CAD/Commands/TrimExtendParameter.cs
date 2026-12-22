using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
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
