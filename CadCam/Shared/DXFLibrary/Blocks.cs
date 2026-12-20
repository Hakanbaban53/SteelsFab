using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Blocks : Section
    {
        public Blocks()
            : base(CommonEnums.eDXFSections.BLOCKS.ToString())
        {
        }

        public Blocks(string string_2)
            : base(string_2, bool_0: true)
        {
        }

        public void addBlock(Block block_0)
        {
            _ = elements.Add(block_0);
        }

        public static Blocks ReadBlocks(Reader reader_0, Blocks blocks_0)
        {
            Block block_ = null;
            while (true)
            {
                if (reader_0.IsStartElement() && reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.BLOCK))
                {
                    reader_0.IncreaseCurrentLineNumberBy2();
                    block_ = Block.ReadBlock(block_, reader_0);
                    blocks_0.addBlock(block_);
                }
                if (reader_0.IsEndSection())
                {
                    break;
                }
                reader_0.ThrowExceptionIfEOFBeforeExpected();
                reader_0.IncreaseCurrentLineNumberBy1();
            }
            return blocks_0;
        }
    }
}
