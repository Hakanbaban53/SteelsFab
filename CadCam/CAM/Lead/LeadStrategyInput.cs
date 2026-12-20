using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadStrategyInput
    {
        [CompilerGenerated]
        private CommonEnums.CuttingStrategy cuttingStrategy_0;

        [CompilerGenerated]
        private CommonEnums.AxisDirection axisDirection_0;

        [CompilerGenerated]
        private CommonEnums.AxisDirection axisDirection_1;

        public CommonEnums.CuttingStrategy CuttingStrategy
        {
            [CompilerGenerated]
            get
            {
                return cuttingStrategy_0;
            }
            [CompilerGenerated]
            set
            {
                cuttingStrategy_0 = value;
            }
        }

        public CommonEnums.AxisDirection XAxisDirection
        {
            [CompilerGenerated]
            get
            {
                return axisDirection_0;
            }
            [CompilerGenerated]
            set
            {
                axisDirection_0 = value;
            }
        }

        public CommonEnums.AxisDirection YAxisDirection
        {
            [CompilerGenerated]
            get
            {
                return axisDirection_1;
            }
            [CompilerGenerated]
            set
            {
                axisDirection_1 = value;
            }
        }

        public LeadStrategyInput(CommonEnums.CuttingStrategy cuttingStrategy_1, CommonEnums.AxisDirection axisDirection_2, CommonEnums.AxisDirection axisDirection_3)
        {
            CuttingStrategy = cuttingStrategy_1;
            XAxisDirection = axisDirection_2;
            YAxisDirection = axisDirection_3;
        }
    }
}
