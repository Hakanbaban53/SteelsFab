using SteelsCAM.CadCam;

namespace DXFLibrary
{
    public class Tables : Section
    {
        public Tables()
            : base(CommonEnums.eDXFSections.TABLES.ToString())
        {
        }

        public void addTable(Table table0)
        {
            _ = method_0(table0);
        }

        public static Tables ReadTables(Reader reader0, Tables tables0)
        {
            while (true)
            {
                if (reader0.IsStartElement() && reader0.IsSectionByNextLine(CommonEnums.eDXFSections.TABLE))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    Table table = Table.ReadTable(reader0);
                    System.ArgumentNullException.ThrowIfNull(tables0);
                    tables0.addTable(table);
                }
                if (reader0.IsEndSection())
                {
                    break;
                }
                reader0.ThrowExceptionIfEOFBeforeExpected();
                reader0.IncreaseCurrentLineNumberBy1();
            }
            return tables0;
        }
    }
}
