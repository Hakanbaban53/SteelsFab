using SteelsFab.CadCam.Shared.Core;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract(SkipConstructor = true)]
    internal class LeadObjectCuttingDirection(CommonEnums.ERotationDirection rotationDirection)
    {
        [ProtoMember(1)]
        public CommonEnums.ERotationDirection ManualCuttingDirection { get; set; } = rotationDirection;

        public void SetDirection(CommonEnums.ERotationDirection rotationDirection)
        {
            ManualCuttingDirection = rotationDirection;
        }
    }
}
