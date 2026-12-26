using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Entities : Section
    {
        public Entities()
            : base(CommonEnums.EDXFSections.ENTITIES.ToString())
        {
        }

        public void AddEntity(Entity entity)
        {
            _ = AddChild(entity);
        }

        public static Entities ReadEntities(Reader reader, Entities entities)
        {
            while (true)
            {
                System.ArgumentNullException.ThrowIfNull(reader);
                if (reader.IsStartElement())
                {
                    Entity? entity = Entity.ReadEntity(reader);
                    if (entity != null)
                    {
                        System.ArgumentNullException.ThrowIfNull(entities);
                        entities.AddEntity(entity);
                    }
                }
                if (reader.IsEndSection())
                {
                    break;
                }
                reader.ThrowExceptionIfEOFBeforeExpected();
                if (!reader.IsStartElement() || reader.IsSectionByNextLine(CommonEnums.EDXFSections.ENDSEC))
                {
                    reader.IncreaseCurrentLineNumberBy1();
                }
            }
            return entities;
        }
    }
}
