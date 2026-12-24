using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.Shared.DXFLibrary
{
    internal class Tables : Section
    {
        public Tables()
            : base(CommonEnums.eDXFSections.TABLES.ToString())
        {
        }

        public void AddTable(Table table0)
        {
            _ = AddChild(table0);
        }

        public static Tables ReadTables(Reader reader0, Tables tables0)
        {
            System.ArgumentNullException.ThrowIfNull(reader0);
            System.ArgumentNullException.ThrowIfNull(tables0);
            while (true)
            {
                if (reader0.IsStartElement() && reader0.IsSectionByNextLine(CommonEnums.eDXFSections.TABLE))
                {
                    reader0.IncreaseCurrentLineNumberBy2();
                    Table table = Table.ReadTable(reader0);
                    tables0.AddTable(table);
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
