using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadStrategyInput(CommonEnums.CuttingStrategy cuttingStrategy, CommonEnums.AxisDirection axisDirection, CommonEnums.AxisDirection otherAxisDirection)
    {
        public CommonEnums.CuttingStrategy CuttingStrategy { get; set; } = cuttingStrategy;

        public CommonEnums.AxisDirection XAxisDirection { get; set; } = axisDirection;

        public CommonEnums.AxisDirection YAxisDirection { get; set; } = otherAxisDirection;
    }
}
