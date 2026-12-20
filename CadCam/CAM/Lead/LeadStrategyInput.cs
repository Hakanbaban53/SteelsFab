using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadStrategyInput
    {
        [field: CompilerGenerated]
        public CommonEnums.CuttingStrategy CuttingStrategy
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.AxisDirection XAxisDirection
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.AxisDirection YAxisDirection
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public LeadStrategyInput(CommonEnums.CuttingStrategy cuttingStrategy_1, CommonEnums.AxisDirection axisDirection_2, CommonEnums.AxisDirection axisDirection_3)
        {
            CuttingStrategy = cuttingStrategy_1;
            XAxisDirection = axisDirection_2;
            YAxisDirection = axisDirection_3;
        }
    }
}
