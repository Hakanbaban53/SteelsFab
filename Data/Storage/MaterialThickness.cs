using System;
using System.Data;
using System.Linq;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data;

public class MaterialThickness
{
    public string TableName => "MaterialThickness";
    public string MaterialThicknessIdCol => "MaterialThicknessId";
    public string MaterialIdCol => "MaterialId";
    public string ThicknessCol => "Thickness";
    public string OffsetCol => "Offset";
    public string SortBy { get; set; } = "MaterialThicknessId";
    public int MaterialThicknessId { get; private set; }
    public int MaterialId { get; set; }
    public int MaterialTypeId { get; set; }
    public float Thickness { get; set; }
    public float Offset { get; set; }
    public int CuttingSpeed { get; set; }

    public bool IsThicknessUnique(float thickness, int materialId, int typeId) =>
        !Table.Select($"MaterialId = {materialId} AND MaterialTypeId = {typeId}")
            .Any(row => row.Field<double?>("Thickness") == (double)thickness);

    public string Add() => CatalogRows.Put(Table, null, row =>
    {
        row["MaterialId"] = MaterialId;
        row["MaterialTypeId"] = MaterialTypeId;
        SetCutParameters(row);
    });

    public string Update(int id) => CatalogRows.Put(Table, id, SetCutParameters);
    public string Delete(int id) => CatalogRows.Delete(Table, id);
    public DataSet FetchByMaterialThicknessID(int id) => CatalogRows.Select(Table, $"MaterialThicknessId = {id}");
    public DataSet FetchByMaterialID(int id) => CatalogRows.Select(Table, $"MaterialId = {id}", SortBy);
    public DataSet FetchByMaterialTypeID(int id) => CatalogRows.Select(Table, $"MaterialTypeId = {id}", SortBy);
    public DataSet LoadAllRecords() => CatalogRows.Select(Table, sort: SortBy);

    public DataSet FetchAppendedThicknessOffsetByMaterialId(int id)
    {
        using var source = FetchByMaterialID(id);
        var table = new DataTable("Table");
        table.Columns.Add("MaterialThicknessId", typeof(long));
        table.Columns.Add("ThicknessOffset", typeof(string));
        foreach (DataRow row in source.Tables[0].Rows)
        {
            table.Rows.Add(row["MaterialThicknessId"], $"{row["Thickness"]},{row["Offset"]}");
        }
        var output = new DataSet();
        output.Tables.Add(table);
        return output;
    }

    public string FetchThicknessByMaterialThicknessID(int id) =>
        Convert.ToString(CatalogRows.Find(Table, id)?["Thickness"]);
    public float GetOffSetValueforSelectedThicknessId(int id) =>
        (float)(CatalogRows.Find(Table, id)?.Field<double?>("Offset") ?? 0);
    public float GetOffSetValueByThicknessIdAndTypeId(int typeId, int id) => RelatedValue(typeId, id, "Offset");
    public float GetMicroJointThicknessValueByThicknessIdAndTypeId(int typeId, int id) => RelatedValue(typeId, id, "MicrojointThickness");
    public int GetLastMaterialThicknessId() => checked((int)MaterialCatalogStore.LastId(Table));

    public DataSet GetMachineDetailsByMaterialThicknessId(int id)
    {
        var thickness = CatalogRows.Find(Table, id);
        var materialId = thickness?.Field<long?>("MaterialId");
        var typeId = thickness?.Field<long?>("MaterialTypeId");
        var material = materialId.HasValue ? CatalogRows.Find(CatalogRows.Table("MaterialMaster"), materialId.Value) : null;
        long? machine = material?.Field<long?>("MachineId");
        if (typeId == null || CatalogRows.Find(CatalogRows.Table("MaterialType"), typeId.Value) == null)
        {
            machine = null;
        }
        return CatalogRows.Select(CatalogRows.Table("MachineMaster"), $"MachineId = {machine ?? -1}");
    }

    private float RelatedValue(int typeId, int id, string column)
    {
        var row = CatalogRows.Find(Table, id);
        return row?.Field<long?>("MaterialTypeId") == typeId ? (float)(row.Field<double?>(column) ?? 0) : 0;
    }

    private void SetCutParameters(DataRow row)
    {
        row["Thickness"] = Thickness;
        row["Offset"] = Offset;
        row["CuttingSpeed"] = CuttingSpeed;
    }

    private DataTable Table => CatalogRows.Table(TableName);
}
