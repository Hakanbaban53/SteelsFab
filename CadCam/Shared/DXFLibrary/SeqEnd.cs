using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class SeqEnd(string layer) : Entity(CommonEnums.EDXFSections.SEQEND.ToString(), layer)
    {
    }
}
