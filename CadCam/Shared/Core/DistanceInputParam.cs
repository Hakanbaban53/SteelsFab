using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract]
    internal class DistanceInputParam
    {
        [ProtoMember(1)]
        public double Distance1 { get; set; }

        [ProtoMember(2)]
        public double Distance2 { get; set; }
    }
}
