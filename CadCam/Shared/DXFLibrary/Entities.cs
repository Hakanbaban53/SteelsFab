using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Entities : Section
    {
        public Entities()
            : base(CommonEnums.eDXFSections.ENTITIES.ToString())
        {
        }

        public void AddEntity(Entity entity_0)
        {
            _ = method_0(entity_0);
        }

        public static Entities ReadEntities(Reader reader_0, Entities entities_0)
        {
            while (true)
            {
                if (reader_0.IsStartElement())
                {
                    Entity entity = Entity.ReadEntity(reader_0);
                    if (entity != null)
                    {
                        entities_0.AddEntity(entity);
                    }
                }
                if (reader_0.IsEndSection())
                {
                    break;
                }
                reader_0.ThrowExceptionIfEOFBeforeExpected();
                if (!reader_0.IsStartElement() || reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.ENDSEC))
                {
                    reader_0.IncreaseCurrentLineNumberBy1();
                }
            }
            return entities_0;
        }
    }
}
