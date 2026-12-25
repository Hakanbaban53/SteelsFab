using System;
using System.Data;
using SteelsFab.Data.Model;
using SteelsFab.Data.Storage;

namespace SteelsFab.Data.Providers
{
    /// <summary>A material catalog independent of the active desktop application's unit.</summary>
    public sealed class MaterialCatalog : IDisposable
    {
        private readonly MaterialCatalogStore store;
        private readonly MaterialDataSet data;

        /// <summary>Loads the specified measurement unit without changing the application's active unit.</summary>
        public MaterialCatalog(bool inch, string userPath)
        {
            store = new MaterialCatalogStore(inch, userPath);
            data = store.Read();
        }

        /// <summary>Finds a thickness by identifier, if it exists.</summary>
        public MaterialDataSet.MaterialThicknessRow? GetThickness(long id)
        {
            return data.MaterialThickness.FindByMaterialThicknessId(id);
        }

        /// <summary>Updates the specified thickness, offset, and cutting speed in the user catalog.</summary>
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
                _ = store.Save([row]);
            }
            catch
            {
                row.RejectChanges();
                throw;
            }
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            data.Dispose();
        }
    }
}
