namespace SteelsCAM.CadCam
{
    public class EndPointsInfo(UnitPoint unitPoint_2, UnitPoint unitPoint_3, CommonEnums.eShape eShape_1)
    {
        private UnitPoint unitPoint_0 = unitPoint_2;

        private UnitPoint unitPoint_1 = unitPoint_3;

        private readonly CommonEnums.eShape eShape_0 = eShape_1;

        public UnitPoint StartPoint
        {
            get => unitPoint_0; set => unitPoint_0 = value;
        }

        public UnitPoint EndPoint
        {
            get => unitPoint_1; set => unitPoint_1 = value;
        }
    }
}
