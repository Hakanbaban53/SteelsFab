using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    public class ExtraInfo
    {
        [ProtoMember(1)]
        public string Note { get; set; }

        [ProtoMember(2)]
        public string Note1 { get; set; }
    }
}
