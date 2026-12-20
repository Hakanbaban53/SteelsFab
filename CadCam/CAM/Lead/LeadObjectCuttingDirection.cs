using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class LeadObjectCuttingDirection(CommonEnums.eRotationDirection eRotationDirection_0)
    {
        [ProtoMember(1)]
        public CommonEnums.eRotationDirection ManualCuttingDirection { get; set; } = eRotationDirection_0;

        public void SetDirection(CommonEnums.eRotationDirection eRotationDirection_0)
        {
            ManualCuttingDirection = eRotationDirection_0;
        }
    }
}
