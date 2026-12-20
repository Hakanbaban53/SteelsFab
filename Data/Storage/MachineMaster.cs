using System.Data;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data
{
    public class MachineMaster
    {
        public static string TableName => "MachineMaster";
        public string SortBy { get; set; } = "MachineType";
        public int MachineId { get; set; }
        public string MachineType { get; set; }
        public bool IsEnable { get; set; }

        public static DataSet FetchByMachineID(int id)
        {
            return CatalogRows.Select(Table, $"MachineId = {id}");
        }

        private static DataTable Table => CatalogRows.Table(TableName);
    }
}
