using System;
using System.Data;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data;

public class MaterialType
{
    public string TableName => "MaterialType";
    public string MaterialTypeIdCol => "MaterialTypeId";
    public string MaterialIdCol => "MaterialId";
    public string MaterialTypeNameCol => "MaterialTypeName";
    public string SortBy { get; set; } = "MaterialTypeName";
    public int MaterialTypeId { get; set; }
    public int MaterialId { get; set; }
    public string MaterialTypeName { get; set; }
    public string CuttingType { get; set; }

    public DataSet FetchByMaterialTypeID(int id) => CatalogRows.Select(Table, $"MaterialTypeId = {id}");
    public string FetchMaterialTypeNameByMaterialTypeID(int id) =>
        Convert.ToString(CatalogRows.Find(Table, id)?["MaterialTypeName"]);
    private DataTable Table => CatalogRows.Table(TableName);
}
