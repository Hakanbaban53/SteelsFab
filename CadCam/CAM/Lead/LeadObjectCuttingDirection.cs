using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class LeadObjectCuttingDirection(CommonEnums.eRotationDirection eRotationDirection0)
    {
        [ProtoMember(1)]
        public CommonEnums.eRotationDirection ManualCuttingDirection { get; set; } = eRotationDirection0;

        public void SetDirection(CommonEnums.eRotationDirection eRotationDirection0)
        {
            ManualCuttingDirection = eRotationDirection0;
        }
    }
}
