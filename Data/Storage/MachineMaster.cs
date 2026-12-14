using System;
using System.Data;
using System.Linq;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data;

public class MachineMaster
{
    public string TableName => "MachineMaster";
    public string MachineIdCol => "MachineId";
    public string MachineTypeCol => "MachineType";
    public string SortBy { get; set; } = "MachineType";
    public int MachineId { get; set; }
    public string MachineType { get; set; }
    public bool IsEnable { get; set; }

    public DataSet FetchByMachineID(int id) => CatalogRows.Select(Table, $"MachineId = {id}");
    public DataSet LoadAllRecords() => CatalogRows.Select(Table, sort: SortBy);
    public DataTable GetUpdateMachines(long afterId) => CatalogRows.SelectTable(Table, $"MachineId > {afterId}");
    public long GetLastMachineId() => MaterialCatalogStore.LastId(Table);

    private DataTable Table => CatalogRows.Table(TableName);
}
