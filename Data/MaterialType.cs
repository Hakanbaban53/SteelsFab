using System;
using System.Data;
using System.Globalization;
using SteelsFab.Data.Storage;

namespace SteelsFab.Data
{
    /// <summary>Queries records from the MaterialType material catalog table.</summary>
    public static class MaterialType
    {
        /// <summary>Reads the saved rows for the specified material type.</summary>
        public static DataSet FetchByMaterialTypeID(int id)
        {
            return CatalogRows.Select(Table, FormattableString.Invariant($"MaterialTypeId = {id}"));
        }

        /// <summary>Gets the name of a saved material type.</summary>
        public static string FetchMaterialTypeNameByMaterialTypeID(int id)
        {
            return Convert.ToString(CatalogRows.Find(Table, id)?["MaterialTypeName"], CultureInfo.CurrentCulture) ?? string.Empty;
        }

        private static DataTable Table => CatalogRows.Table("MaterialType");
    }
}
