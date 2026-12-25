using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class TrimOperationData
    {
        private UnitPoint unitPoint_0;

        public LineTool? ReferenceShape { get; set; }

        public UnitPoint ReferencePoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        public Dictionary<LineTool, UnitPoint> OriginalLines { get; set; }

        public TrimOperationData()
        {
            OriginalLines = [];
        }
    }
}
