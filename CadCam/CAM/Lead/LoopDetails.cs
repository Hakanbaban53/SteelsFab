using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LoopDetails
    {
        private UnitPoint unitPoint_0;

        public IDrawObject? FirstLoopObject { get; set; }

        public IDrawObject? LastLoopObject { get; set; }

        public IDrawObject? CuttingObject { get; set; }

        public required List<IDrawObject> Loop { get; set; }

        public int Index { get; set; }

        public UnitPoint MeetPoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }
    }
}
