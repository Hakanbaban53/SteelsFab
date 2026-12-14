using System;
using System.Data;
using System.Linq;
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

    public bool IsEntryUnique(string name, int materialId, int typeId) =>
        !Table.Select($"MaterialId = {materialId} AND MaterialTypeId <> {typeId}")
            .Any(row => string.Equals(row.Field<string>("MaterialTypeName"), name, StringComparison.Ordinal));

    public string Add() => CatalogRows.Put(Table, null, SetType);
    public string Update(int id) => CatalogRows.Put(Table, id, SetType);
    public string Delete(int id) => CatalogRows.Delete(Table, id);
    public DataSet FetchByMaterialTypeID(int id) => CatalogRows.Select(Table, $"MaterialTypeId = {id}");
    public DataSet FetchByMaterialID(int id) => CatalogRows.Select(Table, id < 0 ? "" : $"MaterialId = {id}", SortBy);
    public DataSet LoadAllRecords() => CatalogRows.Select(Table, sort: SortBy);
    public string FetchMaterialTypeNameByMaterialTypeID(int id) =>
        Convert.ToString(CatalogRows.Find(Table, id)?["MaterialTypeName"]);
    public bool CanMaterialTypeBeDeleted(int id) =>
        CatalogRows.Table("MaterialThickness").Select($"MaterialTypeId = {id}").Length == 0;
    public long GetLastMaterialTypeId() => MaterialCatalogStore.LastId(Table);
    public DataTable GetUpdateMaterialTypes(long afterId) => CatalogRows.SelectTable(Table, $"MaterialTypeId > {afterId}");

    private void SetType(DataRow row)
    {
        row["MaterialId"] = MaterialId;
        row["MaterialTypeName"] = (object)MaterialTypeName ?? DBNull.Value;
        row["CuttingType"] = (object)CuttingType ?? DBNull.Value;
    }

    private DataTable Table => CatalogRows.Table(TableName);
}
