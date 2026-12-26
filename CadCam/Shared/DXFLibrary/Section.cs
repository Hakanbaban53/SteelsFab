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

        public static Element? ReadSection(Reader reader0)
        {
            System.ArgumentNullException.ThrowIfNull(reader0);
            if (reader0.IsElementNumberOnCurrentLine(CommonEnums.EDXFSections.SECTION))
            {
                if (reader0.IsSectionByNextLine(CommonEnums.EDXFSections.HEADER))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    return new Header();
                }
                if (reader0.IsSectionByNextLine(CommonEnums.EDXFSections.CLASSES))
                {
                    while (!reader0.IsEndSection())
                    {
                        reader0.ThrowExceptionIfEOFBeforeExpected();
                        reader0.IncreaseCurrentLineNumberBy1();
                    }
                    return null;
                }
                if (reader0.IsSectionByNextLine(CommonEnums.EDXFSections.TABLES))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    return new Tables();
                }
                if (reader0.IsSectionByNextLine(CommonEnums.EDXFSections.BLOCKS))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    return new Blocks();
                }
                if (reader0.IsSectionByNextLine(CommonEnums.EDXFSections.ENTITIES))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    return new Entities();
                }
                if (reader0.IsSectionByNextLine(CommonEnums.EDXFSections.OBJECTS) ||
                    reader0.IsSectionByNextLine(CommonEnums.EDXFSections.THUMBNAILIMAGE) ||
                    reader0.IsSectionByNextLine(CommonEnums.EDXFSections.ACDSDATA))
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
                Debug.WriteLine(reader0.ReadNextLine() + " section is not implemented");
            }
            return null;
        }
    }
}
