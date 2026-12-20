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

        [field: CompilerGenerated]
        public string CreatedBy
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Document()
        {
            entities = new Entities();
            blocks_0 = new Blocks();
        }

        public void SetHeader(Header header1)
        {
            header_0 = header1;
        }

        public void SetEntities(Entities entities0)
        {
            entities = entities0;
        }

        public void SetObjects(Objects objects1)
        {
            objects_0 = objects1;
        }

        public void SetBlocks(Blocks blocks1)
        {
            blocks_0 = blocks1;
        }

        public void SetTables(Tables tables1)
        {
            tables_0 = tables1;
        }

        public void add(Entity entity0)
        {
            entities.AddEntity(entity0);
        }

        public void add(Block block0)
        {
            blocks_0.addBlock(block0);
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
