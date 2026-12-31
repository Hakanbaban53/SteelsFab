using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Data;
using System;
using SteelsFab.Data.Model;

namespace SteelsFab.Data.Providers
{
    /// <summary>Provides thickness records for the active material catalog.</summary>
    public sealed class MaterialThicknessDataProvider
    {
        private int materialId = -1;

        private int materialTypeId = -1;

        private static MaterialThicknessDataProvider? instance;

        /// <summary>Gets the provider for the active material catalog.</summary>
        public static MaterialThicknessDataProvider Instance => instance ??= new();

        private MaterialThicknessDataProvider()
        {
            MaterialDataProvider.MaterialDataSet.MaterialThickness.TableNewRow += SetNewRowDefaults;
        }

        private void SetNewRowDefaults(object? sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MaterialThicknessRow materialThicknessRow && materialThicknessRow.IsMaterialIdNull())
            {
                materialThicknessRow.MaterialId = materialId;
                materialThicknessRow.MaterialTypeId = materialTypeId;
                materialThicknessRow.ArcVoltage = 1L;
                materialThicknessRow.CuttingSpeed = 1000L;
                materialThicknessRow.GasFlow = 1.0;
                materialThicknessRow.Offset = 1.0;
                materialThicknessRow.PeircingTime = 10.0;
                materialThicknessRow.Thickness = 1.0;
                materialThicknessRow.TorchPiercingHeight = 0.0;
                materialThicknessRow.TorchCuttingHeight = 0.0;
                materialThicknessRow.MicrojointThickness = 0.0;
            }
        }

        internal static void Flush()
        {
            instance = null;
        }

        /// <summary>Filters the editable thickness view to the given material and type.</summary>
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
        public DataView GetMaterialThicknesses(int filterMaterialId, int filterMaterialTypeId)
        {
            materialId = filterMaterialId;
            materialTypeId = filterMaterialTypeId;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView;
            defaultView.RowFilter = FormattableString.Invariant($"MaterialId={filterMaterialId} AND MaterialTypeId={filterMaterialTypeId}");
            return defaultView;
        }

        /// <summary>Filters the editable thickness view to the given material.</summary>
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
        public DataView? GetMaterialThicknesses(int filterMaterialId)
        {
            if (filterMaterialId < 0)
            {
                return null;
            }
            materialId = filterMaterialId;
            materialTypeId = -1;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView;
            defaultView.RowFilter = FormattableString.Invariant($"MaterialId={filterMaterialId}");
            defaultView.Sort = "Thickness Asc";
            return defaultView;
        }

        /// <summary>Filters the thickness view to the specified thickness identifier.</summary>
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
        public DataView? GetMaterialThickness(int materialThicknessId)
        {
            if (materialThicknessId < 0)
            {
                return null;
            }
            materialId = -1;
            materialTypeId = -1;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView;
            defaultView.RowFilter = FormattableString.Invariant($"MaterialThicknessId={materialThicknessId}");
            return defaultView;
        }

        /// <summary>Gets the thickness values for the specified material and type.</summary>
        public Dictionary<int, double> GetMaterialThicknessValues(int currentMaterialId, int currentMaterialTypeId)
        {
            return ReadThicknesses(GetMaterialThicknesses(currentMaterialId, currentMaterialTypeId), uniqueValues: false);
        }

        /// <summary>Gets the distinct thickness values for the specified material.</summary>
        public Dictionary<int, double> GetMaterialThicknessValues(int filterMaterialId)
        {
            return ReadThicknesses(GetMaterialThicknesses(filterMaterialId), uniqueValues: true);
        }

        /// <summary>Gets the value of the selected thickness, if it exists.</summary>
        public Dictionary<int, double> GetMaterialThicknessValue(int materialThicknessId)
        {
            return ReadThicknesses(GetMaterialThickness(materialThicknessId), uniqueValues: false);
        }

        private static Dictionary<int, double> ReadThicknesses(DataView? rows, bool uniqueValues)
        {
            Dictionary<int, double> values = [];
            if (rows is null)
            {
                return values;
            }

            foreach (DataRowView item in rows)
            {
                if (item.Row is MaterialDataSet.MaterialThicknessRow row && row.Field<double?>("Thickness") is double value &&
                    (!uniqueValues || !values.ContainsValue(value)))
                {
                    values.Add(checked((int)row.MaterialThicknessId), value);
                }
            }
            return values;
        }

        /// <summary>Gets the arc voltage configured for the specified thickness.</summary>
        public static int GetMaterialArcVoltage(int materialThicknessId)
        {
            MaterialDataSet.MaterialThicknessRow? materialThicknessRow = FindThickness(materialThicknessId);
            return materialThicknessRow != null && !materialThicknessRow.IsArcVoltageNull() ? (int)materialThicknessRow.ArcVoltage : 0;
        }

        /// <summary>Gets the gas flow configured for the specified thickness.</summary>
        public static double GetMaterialGasFlow(int materialThicknessId)
        {
            MaterialDataSet.MaterialThicknessRow? materialThicknessRow = FindThickness(materialThicknessId);
            return materialThicknessRow != null && !materialThicknessRow.IsGasFlowNull() ? materialThicknessRow.GasFlow : 0.0;
        }

        /// <summary>Gets the oxygen pressure configured for the specified thickness.</summary>
        public static double GetOxygen(int materialThicknessId)
        {
            MaterialDataSet.MaterialThicknessRow? materialThicknessRow = FindThickness(materialThicknessId);
            return materialThicknessRow != null && !materialThicknessRow.IsOxygenNull() ? materialThicknessRow.Oxygen : 0.0;
        }

        /// <summary>Gets the propane pressure configured for the specified thickness.</summary>
        public static double GetPropane(int materialThicknessId)
        {
            MaterialDataSet.MaterialThicknessRow? materialThicknessRow = FindThickness(materialThicknessId);
            return materialThicknessRow != null && !materialThicknessRow.IsPropaneNull() ? materialThicknessRow.Propane : 0.0;
        }

        /// <summary>Gets the cutting speed configured for the specified thickness.</summary>
        public static double GetCuttingSpeed(int materialThicknessId)
        {
            MaterialDataSet.MaterialThicknessRow? materialThicknessRow = FindThickness(materialThicknessId);
            return materialThicknessRow != null && !materialThicknessRow.IsCuttingSpeedNull() ? materialThicknessRow.CuttingSpeed : 0.0;
        }

        private static MaterialDataSet.MaterialThicknessRow? FindThickness(int id)
        {
            return MaterialDataProvider.MaterialDataSet.MaterialThickness.FindByMaterialThicknessId(id);
        }
    }
}
