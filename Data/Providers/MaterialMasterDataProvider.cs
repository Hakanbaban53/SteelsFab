using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using SteelsFab.Data.Model;

namespace SteelsFab.Data.Providers
{
    /// <summary>Provides material rows and their editable view for the active machine.</summary>
    public sealed class MaterialMasterDataProvider
    {
        private int machineId = -1;
        private readonly MaterialDataSet.MaterialMasterDataTable table;

        private static MaterialMasterDataProvider? instance;

        /// <summary>Gets the provider for the active material catalog.</summary>
        public static MaterialMasterDataProvider Instance => instance ??= new();

        private MaterialMasterDataProvider()
        {
            table = MaterialDataProvider.MaterialDataSet.MaterialMaster;
            table.TableNewRow += SetNewRowDefaults;
        }

        private void SetNewRowDefaults(object? sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MaterialMasterRow materialMasterRow)
            {
                materialMasterRow.MachineId = machineId;
                materialMasterRow.MaterialName = "MaterialName";
                materialMasterRow.MaterialDensity = 1.0;
            }
        }

        /// <summary>Clears the cached provider and its new-row handler.</summary>
        public static void Flush()
        {
            if (instance is { } previous)
            {
                previous.table.TableNewRow -= previous.SetNewRowDefaults;
                instance = null;
            }
        }

        /// <summary>Filters the editable material view to a machine and sets the default for new rows.</summary>
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
        public DataView GetMaterialMasters(int selectedMachineId)
        {
            machineId = selectedMachineId;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialMaster.DefaultView;
            defaultView.RowFilter = string.Create(CultureInfo.InvariantCulture, $"MachineId={selectedMachineId}");
            defaultView.AllowNew = true;
            return defaultView;
        }

        /// <summary>Gets the density of a material in the metric catalog.</summary>
        public static double GetMaterialDensityMm(int materialId)
        {
            return MaterialDataProvider.ReadMaterialDensity(false, materialId);
        }

        /// <summary>Gets the density of a material in the inch catalog.</summary>
        public static double GetMaterialDensityInch(int materialId)
        {
            return MaterialDataProvider.ReadMaterialDensity(true, materialId);
        }

        /// <summary>Gets the name of a material in the active catalog.</summary>
        public static string GetMaterialName(int materialId)
        {
            return MaterialDataProvider.MaterialDataSet.MaterialMaster.FindByMaterialId(materialId)?.Field<string>("MaterialName") ?? string.Empty;
        }

        /// <summary>Gets the identifier of a material's machine in the current culture.</summary>
        public static string GetMachineId(int materialId)
        {
            return MaterialDataProvider.MaterialDataSet.MaterialMaster.FindByMaterialId(materialId)?.MachineId
                .ToString(CultureInfo.CurrentCulture) ?? string.Empty;
        }

        /// <summary>Gets the material identifiers and names for records without a selected machine.</summary>
        public Dictionary<int, string> GetMaterialMastersMaterialNames()
        {
            return GetMaterialMasterByMachineId(-1);
        }

        /// <summary>Gets the material identifiers and names for the specified machine.</summary>
        public Dictionary<int, string> GetMaterialMasterByMachineId(int selectedMachineId)
        {
            Dictionary<int, string> dictionary = [];
            DataView materialMasters = GetMaterialMasters(selectedMachineId);
            foreach (DataRowView item in materialMasters)
            {
                if (item.Row is MaterialDataSet.MaterialMasterRow row)
                {
                    dictionary.Add(checked((int)row.MaterialId), row.Field<string>("MaterialName") ?? string.Empty);
                }
            }
            return dictionary;
        }
    }
}
