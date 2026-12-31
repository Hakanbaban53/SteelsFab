using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal class LeadObjectCuttingDirection(CommonEnums.ERotationDirection rotationDirection)
    {
        public CommonEnums.ERotationDirection ManualCuttingDirection { get; set; } = rotationDirection;

        public void SetDirection(CommonEnums.ERotationDirection rotationDirection)
        {
            ManualCuttingDirection = rotationDirection;
        }
    }
}
