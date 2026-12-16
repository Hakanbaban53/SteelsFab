using System;
using System.Data;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data;

public class MaterialMaster
{
    public string TableName => "MaterialMaster";
    public string MaterialIDCol => "MaterialId";
    public string MaterialNameCol => "MaterialName";
    public string SortBy { get; set; } = "MaterialName";
    public int MaterialID { get; private set; }
    public string MaterialName { get; set; }
    public float MaterialDensity { get; set; }

    public DataSet FetchByMaterialID(int id) => CatalogRows.Select(Table, $"MaterialId = {id}");
    public string FetchMaterialNameByMaterialID(int id) =>
        Convert.ToString(CatalogRows.Find(Table, id)?["MaterialName"]);
    private DataTable Table => CatalogRows.Table(TableName);
}
