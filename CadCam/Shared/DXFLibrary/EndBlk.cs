using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class EndBlk : Element
    {
        public EndBlk()
        {
            dataAcceptanceList.AddRange(new int[6] { 0, 5, 8, 102, 330, 100 });
            data_0 = new Data(0, CommonEnums.eDXFSections.ENDBLK.ToString());
        }

        public EndBlk(Block block_0)
            : this()
        {
            if (block_0.method_9(5) != -1)
            {
                _ = method_5(block_0.method_10(5));
            }
            if (block_0.method_9(8) != -1)
            {
                _ = method_5(block_0.method_10(8));
            }
        }
    }
}
