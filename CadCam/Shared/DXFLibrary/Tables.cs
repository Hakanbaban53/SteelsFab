using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Tables : Section
    {
        public Tables()
            : base(CommonEnums.eDXFSections.TABLES.ToString())
        {
        }

        public void addTable(Table table_0)
        {
            _ = method_0(table_0);
        }

        public static Tables ReadTables(Reader reader_0, Tables tables_0)
        {
            while (true)
            {
                if (reader_0.IsStartElement() && reader_0.IsSectionByNextLine(CommonEnums.eDXFSections.TABLE))
                {
                    reader_0.IncreaseCurrentLineNumberBy2();
                    Table table = Table.ReadTable(reader_0);
                    tables_0.addTable(table);
                }
                if (reader_0.IsEndSection())
                {
                    break;
                }
                reader_0.ThrowExceptionIfEOFBeforeExpected();
                reader_0.IncreaseCurrentLineNumberBy1();
            }
            return tables_0;
        }
    }
}
