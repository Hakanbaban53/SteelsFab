using ProtoBuf;

namespace SteelsFab.CadCam.Shared.ImportExport
{
    [ProtoContract]
    internal readonly record struct DxfColor(
        [property: ProtoMember(1)] short Index,
        [property: ProtoMember(2)] int? Rgb = null)
    {
        internal const short ByBlock = 0;
        internal const short ByLayer = 256;
        internal const short DefaultIndex = 7;
    }
}
