using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadStrategyInput(CommonEnums.CuttingStrategy cuttingStrategy1, CommonEnums.AxisDirection axisDirection2, CommonEnums.AxisDirection axisDirection3)
    {
        public CommonEnums.CuttingStrategy CuttingStrategy { get; set; } = cuttingStrategy1;

        public CommonEnums.AxisDirection XAxisDirection { get; set; } = axisDirection2;

        public CommonEnums.AxisDirection YAxisDirection { get; set; } = axisDirection3;
    }
}
