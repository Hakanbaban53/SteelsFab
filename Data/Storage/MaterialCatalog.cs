using System;
using System.Data;
using SteelsCAM.Data.Model;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data.Providers
{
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

        public MaterialDataSet.MaterialThicknessRow GetThickness(long id)
        {
            return data.MaterialThickness.FindByMaterialThicknessId(id);
        }

        public void SaveThickness(long id, double? thickness, double? offset, long cuttingSpeed)
        {
            MaterialDataSet.MaterialThicknessRow row = GetThickness(id) ?? throw new ArgumentOutOfRangeException(nameof(id));
            if (row.Field<double?>("Thickness") == thickness && row.Field<double?>("Offset") == offset && row.CuttingSpeed == cuttingSpeed)
            {
                return;
            }

            row.SetField("Thickness", thickness);
            row.SetField("Offset", offset);
            row.CuttingSpeed = cuttingSpeed;
            try
            {
                _ = store.Save(new[] { row });
            }
            catch
            {
                row.RejectChanges();
                throw;
            }
        }

        public void Dispose()
        {
            data.Dispose();
        }
    }
}
