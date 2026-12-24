using SteelsCAM.CadCam.Shared.Core;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class LeadObjectCuttingDirection(CommonEnums.ERotationDirection eRotationDirection0)
    {
        [ProtoMember(1)]
        public CommonEnums.ERotationDirection ManualCuttingDirection { get; set; } = eRotationDirection0;

        public void SetDirection(CommonEnums.ERotationDirection eRotationDirection0)
        {
            ManualCuttingDirection = eRotationDirection0;
        }
    }
}
