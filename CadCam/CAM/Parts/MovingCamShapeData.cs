namespace SteelsCAM.CadCam
{
    public class MovingCamShapeData
    {
        private UnitPoint unitPoint_0;

        private UnitPoint unitPoint_1;

        private UnitPoint unitPoint_2;

        private double double_0;

        private UnitPoint unitPoint_3;

        private UnitPoint unitPoint_4;

        public UnitPoint MovingStartPoint
        {
            get
            {
                return unitPoint_0;
            }
            set
            {
                unitPoint_0 = value;
            }
        }

        public UnitPoint ShadowOffset
        {
            get
            {
                return unitPoint_1;
            }
            set
            {
                unitPoint_1 = value;
            }
        }

        public UnitPoint Offset
        {
            get
            {
                return unitPoint_2;
            }
            set
            {
                unitPoint_2 = value;
            }
        }

        public double RotationAngle
        {
            get
            {
                return double_0;
            }
            set
            {
                double_0 = value;
            }
        }

        public UnitPoint ShadowRotationReferencePoint
        {
            get
            {
                return unitPoint_3;
            }
            set
            {
                unitPoint_3 = value;
            }
        }

        public UnitPoint RotationReferencePoint
        {
            get
            {
                return unitPoint_4;
            }
            set
            {
                unitPoint_4 = value;
            }
        }

        public MovingCamShapeData()
        {
            method_0();
        }

        internal void method_0()
        {
            UnitPoint unitPoint = unitPoint_2 = unitPoint_1 = unitPoint_0 = new UnitPoint(0.0, 0.0);
            double_0 = 0.0;
            unitPoint_3 = unitPoint;
            unitPoint_4 = unitPoint;
        }

        internal void method_1()
        {
            UnitPoint unitPoint = new(0.0, 0.0);
            unitPoint_0 += unitPoint_2;
            unitPoint_1 = unitPoint;
            unitPoint_2 = unitPoint;
            double_0 = 0.0;
            unitPoint_3 = unitPoint;
            unitPoint_4 = unitPoint;
        }
    }
}
