using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class Entities : Section
    {
        public Entities()
            : base(CommonEnums.eDXFSections.ENTITIES.ToString())
        {
        }

        public void AddEntity(Entity entity0)
        {
            _ = AddChild(entity0);
        }

        public static Entities ReadEntities(Reader reader0, Entities entities0)
        {
            while (true)
            {
                System.ArgumentNullException.ThrowIfNull(reader0);
                if (reader0.IsStartElement())
                {
                    Entity? entity = Entity.ReadEntity(reader0);
                    if (entity != null)
                    {
                        System.ArgumentNullException.ThrowIfNull(entities0);
                        entities0.AddEntity(entity);
                    }
                }
                if (reader0.IsEndSection())
                {
                    break;
                }
                reader0.ThrowExceptionIfEOFBeforeExpected();
                if (!reader0.IsStartElement() || reader0.IsSectionByNextLine(CommonEnums.eDXFSections.ENDSEC))
                {
                    reader0.IncreaseCurrentLineNumberBy1();
                }
            }
            return entities0;
        }
    }
}
