using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class FlyCutData
    {
        [ProtoMember(1)]
        public bool HasLeadGeneratedByFlyCut { get; set; }
    }
}
