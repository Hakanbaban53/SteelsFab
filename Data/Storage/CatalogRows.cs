using System;
using System.Data;
using System.Linq;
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

    public static DataTable SelectTable(DataTable source, string filter)
    {
        // The DataSet component can be disposed without disposing or detaching its tables.
        using var snapshot = Select(source, filter);
        return snapshot.Tables[0];
    }

    public static DataRow Find(DataTable source, long id)
    {
        var row = source.Rows.Find(id);
        return row?.RowState == DataRowState.Deleted ? null : row;
    }

    public static string Put(DataTable table, int? id, Action<DataRow> apply)
    {
        DataRow row = id.HasValue ? Find(table, id.Value) : table.NewRow();
        if (row == null) return "FAILURE";
        if (id < 0) return "FAILURE";
        apply(row);
        if (!id.HasValue)
        {
            table.Rows.Add(row);
        }
        try
        {
            MaterialDataProvider.Save(row);
            return "SUCCESS";
        }
        catch
        {
            row.RejectChanges();
            throw;
        }
    }

    public static string Delete(DataTable table, int id)
    {
        var row = Find(table, id);
        if (row == null) return "FAILURE";
        row.Delete();
        if (id >= 0)
        {
            try
            {
                MaterialDataProvider.Save(row);
            }
            catch
            {
                row.RejectChanges();
                throw;
            }
        }
        return "SUCCESS";
    }
}
