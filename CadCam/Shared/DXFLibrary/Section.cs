using SteelsFab.CadCam.Shared.Core;
using System.Diagnostics;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Section : Element
    {
        public Section()
            : this(string.Empty)
        {
        }

        public Section(string sectionName)
        {
            StartGroup = new DxfGroup(0, CommonEnums.EDXFSections.SECTION.ToString());
            EndGroup = new DxfGroup(0, CommonEnums.EDXFSections.ENDSEC.ToString());
            _ = GroupValues.Add(new DxfGroup(2, sectionName));
        }

        public static Element? ReadSection(Reader reader)
        {
            System.ArgumentNullException.ThrowIfNull(reader);
            if (reader.IsElementNumberOnCurrentLine(CommonEnums.EDXFSections.SECTION))
            {
                if (reader.IsSectionByNextLine(CommonEnums.EDXFSections.HEADER))
                {
                    reader.IncreaseCurrentLineNumberBy2();
                    return new Header();
                }
                if (reader.IsSectionByNextLine(CommonEnums.EDXFSections.CLASSES))
                {
                    while (!reader.IsEndSection())
                    {
                        reader.ThrowExceptionIfEOFBeforeExpected();
                        reader.IncreaseCurrentLineNumberBy1();
                    }
                    return null;
                }
                if (reader.IsSectionByNextLine(CommonEnums.EDXFSections.TABLES))
                {
                    reader.IncreaseCurrentLineNumberBy2();
                    return new Tables();
                }
                if (reader.IsSectionByNextLine(CommonEnums.EDXFSections.BLOCKS))
                {
                    reader.IncreaseCurrentLineNumberBy2();
                    return new Blocks();
                }
                if (reader.IsSectionByNextLine(CommonEnums.EDXFSections.ENTITIES))
                {
                    reader.IncreaseCurrentLineNumberBy2();
                    return new Entities();
                }
                if (reader.IsSectionByNextLine(CommonEnums.EDXFSections.OBJECTS) ||
                    reader.IsSectionByNextLine(CommonEnums.EDXFSections.THUMBNAILIMAGE) ||
                    reader.IsSectionByNextLine(CommonEnums.EDXFSections.ACDSDATA))
                {
                    while (!reader.IsEndSection())
                    {
                        reader.ThrowExceptionIfEOFBeforeExpected();
                        reader.IncreaseCurrentLineNumberBy1();
                    }
                    return null;
                }
            }
            if (Debugger.IsAttached)
            {
                Debug.WriteLine(reader.ReadNextLine() + " section is not implemented");
            }
            return null;
        }
    }
}
