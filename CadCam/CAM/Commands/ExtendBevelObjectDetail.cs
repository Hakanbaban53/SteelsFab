using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ExtendBevelObjectDetail
    {
        private UnitPoint unitPoint;

        private UnitPoint unitPoint_1;

        public BevelCuttingType BevelCuttingType { get; set; }

        public IDrawObject? Object { get; set; }

        public UnitPoint FixedPoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public UnitPoint MovingPoint
        {
            get => unitPoint_1;
            set => unitPoint_1 = value;
        }

        public bool IsMovingPointStartPoint { get; set; }
    }
}
