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

        public LeadStrategyInput(CommonEnums.CuttingStrategy cuttingStrategy1, CommonEnums.AxisDirection axisDirection2, CommonEnums.AxisDirection axisDirection3)
        {
            CuttingStrategy = cuttingStrategy1;
            XAxisDirection = axisDirection2;
            YAxisDirection = axisDirection3;
        }
    }
}
