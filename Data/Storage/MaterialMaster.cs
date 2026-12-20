using System;
using System.Data;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data
{
    public class MaterialMaster
    {
        public static string TableName => "MaterialMaster";
        public string SortBy { get; set; } = "MaterialName";
        public string MaterialName { get; set; }
        public float MaterialDensity { get; set; }

        public static DataSet FetchByMaterialID(int id)
        {
            return CatalogRows.Select(Table, $"MaterialId = {id}");
        }

        public static string FetchMaterialNameByMaterialID(int id)
        {
            return Convert.ToString(CatalogRows.Find(Table, id)?["MaterialName"]);
        }

        private static DataTable Table => CatalogRows.Table(TableName);
    }
}
