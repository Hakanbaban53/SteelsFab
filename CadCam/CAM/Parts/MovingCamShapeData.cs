using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal class MovingCamShapeData
    {
        private UnitPoint unitPoint_0;

        private UnitPoint unitPoint_1;

        private UnitPoint unitPoint_2;
        private UnitPoint unitPoint_3;

        private UnitPoint unitPoint_4;

        public UnitPoint MovingStartPoint
        {
            get => unitPoint_0; set => unitPoint_0 = value;
        }

        public UnitPoint ShadowOffset
        {
            get => unitPoint_1; set => unitPoint_1 = value;
        }

        public UnitPoint Offset
        {
            get => unitPoint_2; set => unitPoint_2 = value;
        }

        public double RotationAngle { get; set; }

        public UnitPoint ShadowRotationReferencePoint
        {
            get => unitPoint_3; set => unitPoint_3 = value;
        }

        public UnitPoint RotationReferencePoint
        {
            get => unitPoint_4; set => unitPoint_4 = value;
        }

        public MovingCamShapeData()
        {
            Method_0();
        }

        internal void Method_0()
        {
            UnitPoint unitPoint = unitPoint_2 = unitPoint_1 = unitPoint_0 = new UnitPoint(0.0, 0.0);
            RotationAngle = 0.0;
            unitPoint_3 = unitPoint;
            unitPoint_4 = unitPoint;
        }

        internal void Method_1()
        {
            UnitPoint unitPoint = new(0.0, 0.0);
            unitPoint_0 += unitPoint_2;
            unitPoint_1 = unitPoint;
            unitPoint_2 = unitPoint;
            RotationAngle = 0.0;
            unitPoint_3 = unitPoint;
            unitPoint_4 = unitPoint;
        }
    }
}
