using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class DistanceInputParam
    {
        [ProtoMember(1)]
        public double Distance1 { get; set; }

        [ProtoMember(2)]
        public double Distance2 { get; set; }
    }
}
