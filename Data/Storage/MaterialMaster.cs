using System;
using System.Data;
using System.Linq;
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

    public bool IsEntryUnique(string name, int id) => !Table.Select($"MaterialId <> {id}")
        .Any(row => string.Equals(row.Field<string>("MaterialName"), name, StringComparison.Ordinal));

    public string Add() => CatalogRows.Put(Table, null, SetMaterial);
    public string Update(int id) => CatalogRows.Put(Table, id, SetMaterial);
    public string Delete(int id) => CatalogRows.Delete(Table, id);
    public DataSet FetchByMachineID(int id) => CatalogRows.Select(Table, $"MachineId = {id}");
    public DataSet FetchByMaterialID(int id) => CatalogRows.Select(Table, $"MaterialId = {id}");
    public string FetchMaterialNameByMaterialID(int id) =>
        Convert.ToString(CatalogRows.Find(Table, id)?["MaterialName"]);
    public DataSet LoadAllRecords() => CatalogRows.Select(Table, sort: SortBy);
    public bool CanMaterialBeDeleted(int id) =>
        CatalogRows.Table("MaterialType").Select($"MaterialId = {id}").Length == 0 &&
        CatalogRows.Table("MaterialThickness").Select($"MaterialId = {id}").Length == 0;
    public long GetLastMaterialId() => MaterialCatalogStore.LastId(Table);
    public DataTable GetUpdateMaterials(long afterId) => CatalogRows.SelectTable(Table, $"MaterialId > {afterId}");

    private void SetMaterial(DataRow row)
    {
        row["MaterialName"] = (object)MaterialName ?? DBNull.Value;
        row["MaterialDensity"] = MaterialDensity;
    }

    private DataTable Table => CatalogRows.Table(TableName);
}
