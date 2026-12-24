using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class SeqEnd(string string3) : Entity(CommonEnums.eDXFSections.SEQEND.ToString(), string3)
    {
    }
}
