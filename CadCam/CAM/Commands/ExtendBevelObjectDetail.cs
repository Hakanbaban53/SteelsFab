using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ExtendBevelObjectDetail
    {
        private UnitPoint unitPoint_0;

        private UnitPoint unitPoint_1;

        public BevelCuttingType BevelCuttingType { get; set; }

        public IDrawObject? Object { get; set; }

        public UnitPoint FixedPoint
        {
            get => unitPoint_0;
            set => unitPoint_0 = value;
        }

        public UnitPoint MovingPoint
        {
            get => unitPoint_1;
            set => unitPoint_1 = value;
        }

        public bool IsMovingPointStartPoint { get; set; }
    }
}
