using System.Diagnostics.CodeAnalysis;
using System.Data;
using SteelsFab.Data.Providers;

namespace SteelsFab.Data.Storage
{
    internal static class CatalogRows
    {
        public static DataTable Table(string name)
        {
            return MaterialDataProvider.MaterialDataSet.Tables[name]
                ?? throw new DataException($"Missing material catalog table '{name}'.");
        }

        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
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
