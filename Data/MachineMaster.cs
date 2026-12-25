using System;
using System.Data;
using SteelsFab.Data.Storage;

namespace SteelsFab.Data
{
    /// <summary>Queries records from the MachineMaster material catalog table.</summary>
    public static class MachineMaster
    {
        /// <summary>Reads the saved machine row with the specified identifier.</summary>
        public static DataSet FetchByMachineID(int id)
        {
            return CatalogRows.Select(Table, FormattableString.Invariant($"MachineId = {id}"));
        }

        private static DataTable Table => CatalogRows.Table("MachineMaster");
    }
}
