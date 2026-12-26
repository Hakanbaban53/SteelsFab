using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Blocks : Section
    {
        public Blocks()
            : base(CommonEnums.EDXFSections.BLOCKS.ToString())
        {
        }

        public void AddBlock(Block block)
        {
            _ = ChildElements.Add(block);
        }

        public static Blocks ReadBlocks(Reader reader, Blocks blocks)
        {
            System.ArgumentNullException.ThrowIfNull(reader);
            System.ArgumentNullException.ThrowIfNull(blocks);
            while (true)
            {
                if (reader.IsStartElement() && reader.IsSectionByNextLine(CommonEnums.EDXFSections.BLOCK))
                {
                    reader.IncreaseCurrentLineNumberBy2();
                    blocks.AddBlock(Block.ReadBlock(reader));
                }
                if (reader.IsEndSection())
                {
                    break;
                }
                reader.ThrowExceptionIfEOFBeforeExpected();
                reader.IncreaseCurrentLineNumberBy1();
            }
            return blocks;
        }
    }
}
