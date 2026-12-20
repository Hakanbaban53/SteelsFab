using System;
using System.Data;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data
{
    public class MaterialType
    {
        public static string TableName => "MaterialType";
        public static string MaterialIdCol => "MaterialId";
        public string SortBy { get; set; } = "MaterialTypeName";
        public int MaterialTypeId { get; set; }
        public int MaterialId { get; set; }
        public string MaterialTypeName { get; set; }
        public string CuttingType { get; set; }

        public static DataSet FetchByMaterialTypeID(int id)
        {
            return CatalogRows.Select(Table, $"MaterialTypeId = {id}");
        }

        public static string FetchMaterialTypeNameByMaterialTypeID(int id)
        {
            return Convert.ToString(CatalogRows.Find(Table, id)?["MaterialTypeName"]);
        }

        private static DataTable Table => CatalogRows.Table(TableName);
    }
}
