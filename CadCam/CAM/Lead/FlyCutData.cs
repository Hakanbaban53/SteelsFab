using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class FlyCutData
    {
        [ProtoMember(1)]
        public bool HasLeadGeneratedByFlyCut { get; set; }
    }
}
