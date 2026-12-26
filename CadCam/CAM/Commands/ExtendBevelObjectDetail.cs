using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ExtendBevelObjectDetail
    {
        private UnitPoint unitPoint;

        private UnitPoint point;

        public BevelCuttingType BevelCuttingType { get; set; }

        public IDrawObject? Object { get; set; }

        public UnitPoint FixedPoint
        {
            get => unitPoint;
            set => unitPoint = value;
        }

        public UnitPoint MovingPoint
        {
            get => point;
            set => point = value;
        }

        public bool IsMovingPointStartPoint { get; set; }
    }
}
