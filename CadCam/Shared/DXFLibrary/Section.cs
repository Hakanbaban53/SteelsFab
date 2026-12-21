using System.Diagnostics;
using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Section : Element
    {
        public Section()
            : this(string.Empty)
        {
        }

        public Section(string string2)
        {
            data_0 = new Data(0, CommonEnums.eDXFSections.SECTION.ToString());
            data_1 = new Data(0, CommonEnums.eDXFSections.ENDSEC.ToString());
            data = [];
            elements = [];
            _ = data.Add(new Data(2, string2));
        }

        public Section(string string2, bool bool0)
            : base(string2)
        {
        }

        public static Element ReadSection(Reader reader0)
        {
            System.ArgumentNullException.ThrowIfNull(reader0);
            if (reader0.IsElementNumberOnCurrentLine(CommonEnums.eDXFSections.SECTION))
            {
                if (reader0.IsSectionByNextLine(CommonEnums.eDXFSections.HEADER))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    return new Header();
                }
                if (reader0.IsSectionByNextLine(CommonEnums.eDXFSections.CLASSES))
                {
                    while (!reader0.IsEndSection())
                    {
                        reader0.ThrowExceptionIfEOFBeforeExpected();
                        reader0.IncreaseCurrentLineNumberBy1();
                    }
                    return null;
                }
                if (reader0.IsSectionByNextLine(CommonEnums.eDXFSections.TABLES))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    return new Tables();
                }
                if (reader0.IsSectionByNextLine(CommonEnums.eDXFSections.BLOCKS))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    return new Blocks();
                }
                if (reader0.IsSectionByNextLine(CommonEnums.eDXFSections.ENTITIES))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    return new Entities();
                }
                if (reader0.IsSectionByNextLine(CommonEnums.eDXFSections.OBJECTS))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    return new Objects(CommonEnums.eDXFSections.OBJECTS.ToString());
                }
                if (reader0.IsSectionByNextLine(CommonEnums.eDXFSections.THUMBNAILIMAGE) || reader0.IsSectionByNextLine(CommonEnums.eDXFSections.ACDSDATA))
                {
                    while (!reader0.IsEndSection())
                    {
                        reader0.ThrowExceptionIfEOFBeforeExpected();
                        reader0.IncreaseCurrentLineNumberBy1();
                    }
                    return null;
                }
            }
            if (Debugger.IsAttached)
            {
                Debug.WriteLine(reader0.NextLineString + " section is not implemented");
            }
            return null;
        }
    }
}
