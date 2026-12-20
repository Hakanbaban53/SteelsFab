using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class LeadObjectCuttingDirection
    {
        [ProtoMember(1)]
        public CommonEnums.eRotationDirection ManualCuttingDirection { get; set; }

        public LeadObjectCuttingDirection(CommonEnums.eRotationDirection eRotationDirection_0)
        {
            ManualCuttingDirection = eRotationDirection_0;
        }

        public void SetDirection(CommonEnums.eRotationDirection eRotationDirection_0)
        {
            ManualCuttingDirection = eRotationDirection_0;
        }
    }
}
