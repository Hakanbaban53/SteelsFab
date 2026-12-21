using System.Data;
using SteelsCAM.Data.Providers;

namespace SteelsCAM.Data.Storage
{
    internal static class CatalogRows
    {
        public static DataTable Table(string name)
        {
            return MaterialDataProvider.MaterialDataSet.Tables[name]
                ?? throw new DataException($"Missing material catalog table '{name}'.");
        }

        public static DataSet Select(DataTable source, string filter = "", string sort = "")
        {
            DataSet result = new();
            DataTable table = source.Clone();
            result.EnforceConstraints = false;
            result.Tables.Add(table);
            string saved = source.PrimaryKey[0].ColumnName + " >= 0";
            foreach (DataRow row in source.Select(string.IsNullOrEmpty(filter) ? saved : saved + " AND (" + filter + ")", sort))
            {
                _ = table.Rows.Add(row.ItemArray);
            }
            table.AcceptChanges();
            return result;
        }

        public static DataRow? Find(DataTable source, long id)
        {
            DataRow? row = source.Rows.Find(id);
            return row?.RowState == DataRowState.Deleted ? null : row;
        }
    }
}
