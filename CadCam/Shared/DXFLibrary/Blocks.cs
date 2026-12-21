namespace SteelsCAM.CadCam.Shared.DXFLibrary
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

        public void AddBlock(Block block0)
        {
            _ = ChildElements.Add(block0);
        }

        public static Blocks ReadBlocks(Reader reader0, Blocks blocks0)
        {
            System.ArgumentNullException.ThrowIfNull(reader0);
            System.ArgumentNullException.ThrowIfNull(blocks0);
            while (true)
            {
                if (reader0.IsStartElement() && reader0.IsSectionByNextLine(CommonEnums.eDXFSections.BLOCK))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    blocks0.AddBlock(Block.ReadBlock(reader0));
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
