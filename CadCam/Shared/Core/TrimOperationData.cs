using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class TrimOperationData
    {
        private UnitPoint unitPoint;

        public LineTool? ReferenceShape { get; set; }

        public UnitPoint ReferencePoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public Dictionary<LineTool, UnitPoint> OriginalLines { get; set; }

        public TrimOperationData()
        {
            OriginalLines = [];
        }
    }
}
