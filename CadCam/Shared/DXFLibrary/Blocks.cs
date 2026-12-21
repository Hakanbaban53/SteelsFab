using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Blocks : Section
    {
        public Blocks()
            : base(CommonEnums.eDXFSections.BLOCKS.ToString())
        {
        }

        public Blocks(string string2)
            : base(string2, bool0: true)
        {
        }

        public void addBlock(Block block0)
        {
            _ = elements.Add(block0);
        }

        public static Blocks ReadBlocks(Reader reader0, Blocks blocks0)
        {
            Block? block_ = null;
            while (true)
            {
                if (reader0.IsStartElement() && reader0.IsSectionByNextLine(CommonEnums.eDXFSections.BLOCK))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    block_ = Block.ReadBlock(block_, reader0);
                    System.ArgumentNullException.ThrowIfNull(blocks0);
                    blocks0.addBlock(block_);
                }
                if (reader0.IsEndSection())
                {
                    break;
                }
                reader0.ThrowExceptionIfEOFBeforeExpected();
                reader0.IncreaseCurrentLineNumberBy1();
            }
            return blocks0;
        }
    }
}
