using System.Runtime.CompilerServices;

namespace DXFLibrary
{
    public class Document
    {
        internal Header header_0;

        public Entities entities;

        internal Objects objects_0;

        internal Blocks blocks_0;

        internal Tables tables_0;

        [CompilerGenerated]
        private string string_0;

        public string CreatedBy
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        public Document()
        {
            entities = new Entities();
            blocks_0 = new Blocks();
        }

        public void SetHeader(Header header_1)
        {
            header_0 = header_1;
        }

        public void SetEntities(Entities entities_0)
        {
            entities = entities_0;
        }

        public void SetObjects(Objects objects_1)
        {
            objects_0 = objects_1;
        }

        public void SetBlocks(Blocks blocks_1)
        {
            blocks_0 = blocks_1;
        }

        public void SetTables(Tables tables_1)
        {
            tables_0 = tables_1;
        }

        public void add(Entity entity_0)
        {
            entities.AddEntity(entity_0);
        }

        public void add(Block block_0)
        {
            blocks_0.addBlock(block_0);
        }

        public Entities getEntities()
        {
            return entities;
        }

        public Blocks getBlocks()
        {
            return blocks_0;
        }

        public Tables getTables()
        {
            return tables_0;
        }
    }
}
