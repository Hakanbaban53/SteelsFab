using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SteelsCAM.Data.Model;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data.Providers;

/// <summary>A material catalog independent of the active desktop application's unit.</summary>
public sealed class MaterialCatalog : IDisposable
{
    private readonly MaterialCatalogStore store;
    private readonly MaterialDataSet data;

    public MaterialCatalog(bool inch, string userPath)
    {
        store = new MaterialCatalogStore(inch, userPath);
        data = store.Read();
    }

    public IEnumerable<MaterialDataSet.MachineMasterRow> Machines => data.MachineMaster;

    public IEnumerable<MaterialDataSet.MaterialMasterRow> Materials(long machineId) =>
        data.MaterialMaster.Where(row => row.Field<long?>("MachineId") == machineId);

    public IEnumerable<MaterialDataSet.MaterialTypeRow> Types(long materialId) =>
        data.MaterialType.Where(row => row.Field<long?>("MaterialId") == materialId);

    public IEnumerable<MaterialDataSet.MaterialThicknessRow> Thicknesses(long materialId, long typeId) =>
        data.MaterialThickness.Where(row => row.Field<long?>("MaterialId") == materialId &&
            row.Field<long?>("MaterialTypeId") == typeId);

    public MaterialDataSet.MaterialThicknessRow GetThickness(long id) => data.MaterialThickness.FindByMaterialThicknessId(id);

    public void SaveThickness(long id, double? thickness, double? offset, long cuttingSpeed)
    {
        var row = GetThickness(id) ?? throw new ArgumentOutOfRangeException(nameof(id));
        if (row.Field<double?>("Thickness") == thickness && row.Field<double?>("Offset") == offset && row.CuttingSpeed == cuttingSpeed)
        {
            return;
        }

        row.SetField("Thickness", thickness);
        row.SetField("Offset", offset);
        row.CuttingSpeed = cuttingSpeed;
        try
        {
            store.Save(new[] { row });
        }
        catch
        {
            row.RejectChanges();
            throw;
        }
    }

    public void Dispose() => data.Dispose();
}
