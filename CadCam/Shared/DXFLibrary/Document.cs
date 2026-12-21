using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    public class Document
    {
        internal Header? header_0;

        public Entities Entities { get; private set; }

        internal Objects? objects_0;

        public Blocks Blocks { get; private set; }

        public Tables? Tables { get; private set; }

        [field: CompilerGenerated]
        public string? CreatedBy
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public Document()
        {
            Entities = new Entities();
            Blocks = new Blocks();
        }

        public void SetHeader(Header header1)
        {
            header_0 = header1;
        }

        public void SetEntities(Entities entities0)
        {
            Entities = entities0;
        }

        public void SetObjects(Objects objects1)
        {
            objects_0 = objects1;
        }

        public void SetBlocks(Blocks blocks1)
        {
            Blocks = blocks1;
        }

        public void SetTables(Tables tables1)
        {
            Tables = tables1;
        }

        public void Add(Entity? entity)
        {
            if (entity != null)
            {
                Entities.AddEntity(entity);
            }
        }

        public void Add(Block block0)
        {
            Blocks.AddBlock(block0);
        }
    }
}
