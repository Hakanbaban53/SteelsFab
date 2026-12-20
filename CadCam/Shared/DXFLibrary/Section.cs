using System.Collections;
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

        public Section(string string_2)
        {
            data_0 = new Data(0, CommonEnums.eDXFSections.SECTION.ToString());
            data_1 = new Data(0, CommonEnums.eDXFSections.ENDSEC.ToString());
            data = new ArrayList();
            elements = new ArrayList();
            data.Add(new Data(2, string_2));
        }

        public Section(string string_2, bool bool_0)
            : base(string_2)
        {
        }

        public static Element ReadSection(Reader reader_0)
        {
            if (reader_0.IsElementNumberOnCurrentLine(CommonEnums.eDXFSections.SECTION))
            {
                if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.HEADER))
                {
                    reader_0.IncreaseCurrentLineNumberBy2();
                    return new Header();
                }
                if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.CLASSES))
                {
                    while (!reader_0.IsEndSection())
                    {
                        reader_0.ThrowExceptionIfEOFBeforeExpected();
                        reader_0.IncreaseCurrentLineNumberBy1();
                    }
                    return null;
                }
                if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.TABLES))
                {
                    reader_0.IncreaseCurrentLineNumberBy2();
                    return new Tables();
                }
                if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.BLOCKS))
                {
                    reader_0.IncreaseCurrentLineNumberBy2();
                    return new Blocks();
                }
                if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.ENTITIES))
                {
                    reader_0.IncreaseCurrentLineNumberBy2();
                    return new Entities();
                }
                if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.OBJECTS))
                {
                    reader_0.IncreaseCurrentLineNumberBy2();
                    return new Objects(CommonEnums.eDXFSections.OBJECTS.ToString());
                }
                if (reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.THUMBNAILIMAGE) || reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.ACDSDATA))
                {
                    while (!reader_0.IsEndSection())
                    {
                        reader_0.ThrowExceptionIfEOFBeforeExpected();
                        reader_0.IncreaseCurrentLineNumberBy1();
                    }
                    return null;
                }
            }
            if (Debugger.IsAttached)
            {
                Debug.WriteLine(reader_0.NextLineString + " section is not implemented");
            }
            return null;
        }
    }
}
