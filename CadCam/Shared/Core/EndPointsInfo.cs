namespace SteelsCAM.CadCam
{
    public class EndPointsInfo
    {
        private UnitPoint unitPoint_0;

        private UnitPoint unitPoint_1;

        private CommonEnums.eShape eShape_0;

        public UnitPoint StartPoint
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

        public UnitPoint EndPoint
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

        public EndPointsInfo(UnitPoint unitPoint_2, UnitPoint unitPoint_3, CommonEnums.eShape eShape_1)
        {
            unitPoint_0 = unitPoint_2;
            unitPoint_1 = unitPoint_3;
            eShape_0 = eShape_1;
        }
    }
}
