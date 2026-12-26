namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Document
    {
        internal Header? Header;

        public Entities Entities { get; private set; }

        public Blocks Blocks { get; private set; }

        public Tables? Tables { get; private set; }

        public string? CreatedBy { get; set; }

        public Document()
        {
            Entities = new Entities();
            Blocks = new Blocks();
        }

        public void SetHeader(Header header)
        {
            Header = header;
        }

        public void SetEntities(Entities entities)
        {
            Entities = entities;
        }

        public void SetBlocks(Blocks blocks)
        {
            Blocks = blocks;
        }

        public void SetTables(Tables tables)
        {
            Tables = tables;
        }

        public void Add(Entity? entity)
        {
            if (entity != null)
            {
                Entities.AddEntity(entity);
            }
        }

        public void Add(Block block)
        {
            Blocks.AddBlock(block);
        }
    }
}
