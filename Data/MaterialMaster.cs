using System;
using System.Data;
using System.Globalization;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data
{
    /// <summary>Queries records from the MaterialMaster material catalog table.</summary>
    public static class MaterialMaster
    {
        /// <summary>Reads the saved material row with the specified identifier.</summary>
        public static DataSet FetchByMaterialID(int id)
        {
            return CatalogRows.Select(Table, FormattableString.Invariant($"MaterialId = {id}"));
        }

        /// <summary>Gets the name of a saved material.</summary>
        public static string FetchMaterialNameByMaterialID(int id)
        {
            return Convert.ToString(CatalogRows.Find(Table, id)?["MaterialName"], CultureInfo.CurrentCulture) ?? string.Empty;
        }

        private static DataTable Table => CatalogRows.Table("MaterialMaster");
    }
}
