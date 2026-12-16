using System.Data;
using SteelsCAM.Data.Providers;

namespace SteelsCAM.Data.Storage;

internal static class CatalogRows
{
    public static DataTable Table(string name) => MaterialDataProvider.MaterialDataSet.Tables[name];

    public static DataSet Select(DataTable source, string filter = "", string sort = "")
    {
        var result = new DataSet();
        var table = source.Clone();
        result.EnforceConstraints = false;
        result.Tables.Add(table);
        string saved = source.PrimaryKey[0].ColumnName + " >= 0";
        foreach (var row in source.Select(string.IsNullOrEmpty(filter) ? saved : saved + " AND (" + filter + ")", sort))
        {
            table.Rows.Add(row.ItemArray);
        }
        table.AcceptChanges();
        return result;
    }

    public static DataRow Find(DataTable source, long id)
    {
        var row = source.Rows.Find(id);
        return row?.RowState == DataRowState.Deleted ? null : row;
    }
}
