using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class SeqEnd(string string3) : Entity(CommonEnums.EDXFSections.SEQEND.ToString(), string3)
    {
    }
}
