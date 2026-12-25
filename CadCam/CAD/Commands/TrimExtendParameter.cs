using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class TrimExtendParameter : ICommandParameter
    {
        internal class TrimOperationData
        {
            public LineTool? ReferenceShape { get; set; }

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
