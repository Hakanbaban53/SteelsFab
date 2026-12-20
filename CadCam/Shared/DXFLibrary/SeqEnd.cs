using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class SeqEnd : Entity
    {
        public SeqEnd(string string_3)
            : base(CommonEnums.eDXFSections.SEQEND.ToString(), string_3)
        {
        }
    }
}
