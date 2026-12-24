using System.Runtime.Serialization;
using System;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
{
    [Serializable]
    [ProtoContract]
    internal class ExtraInfo
    {
        // Empty text is not stored.
        [OnDeserialized]
        private void RestoreEmptyText(StreamingContext context)
        {
            Note ??= string.Empty;
            Note1 ??= string.Empty;
        }

        [ProtoMember(1)]
        public string? Note { get; set; }

        [ProtoMember(2)]
        public string? Note1 { get; set; }
    }
}
