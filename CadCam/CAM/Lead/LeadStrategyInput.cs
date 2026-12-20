using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadStrategyInput(CommonEnums.CuttingStrategy cuttingStrategy1, CommonEnums.AxisDirection axisDirection2, CommonEnums.AxisDirection axisDirection3)
    {
        [field: CompilerGenerated]
        public CommonEnums.CuttingStrategy CuttingStrategy
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = cuttingStrategy1;

        [field: CompilerGenerated]
        public CommonEnums.AxisDirection XAxisDirection
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = axisDirection2;

        [field: CompilerGenerated]
        public CommonEnums.AxisDirection YAxisDirection
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = axisDirection3;
    }
}
