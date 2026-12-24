using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAD.Commands
{
    internal class TrimExtendParameter : ICommandParameter
    {
        internal class TrimOperationData
        {
            [field: CompilerGenerated]
            public LineTool? ReferenceShape
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public Dictionary<LineTool, UnitPoint> OriginalLines { get; }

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
