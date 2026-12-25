using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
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
