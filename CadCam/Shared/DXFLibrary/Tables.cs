using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.DXFLibrary
{
    internal class Tables : Section
    {
        public Tables()
            : base(CommonEnums.EDXFSections.TABLES.ToString())
        {
        }

        public void AddTable(Table table)
        {
            _ = AddChild(table);
        }

        public static Tables ReadTables(Reader reader, Tables tables)
        {
            System.ArgumentNullException.ThrowIfNull(reader);
            System.ArgumentNullException.ThrowIfNull(tables);
            while (true)
            {
                if (reader.IsStartElement() && reader.IsSectionByNextLine(CommonEnums.EDXFSections.TABLE))
                {
                    reader.IncreaseCurrentLineNumberBy2();
                    Table table = Table.ReadTable(reader);
                    tables.AddTable(table);
                }
                if (reader.IsEndSection())
                {
                    break;
                }
                reader.ThrowExceptionIfEOFBeforeExpected();
                reader.IncreaseCurrentLineNumberBy1();
            }
            return tables;
        }
    }
}
