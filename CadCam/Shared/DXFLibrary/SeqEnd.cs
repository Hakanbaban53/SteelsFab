using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class SeqEnd(string string3) : Entity(CommonEnums.EDXFSections.SEQEND.ToString(), string3)
    {
    }
}
