using System.Diagnostics.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using SteelsFab.Data.Model;

namespace SteelsFab.Data.Providers
{
    /// <summary>Provides material types and their editable view for the active material catalog.</summary>
    public sealed class MaterialTypeDataProvider
    {
        /// <summary>Identifies the cutting process configured for a material type.</summary>
        public enum MaterialTypeCuttingType
        {
            /// <summary>Uses the standard steel cutting process.</summary>
            Steel,
            /// <summary>Uses oxy-fuel cutting.</summary>
            Oxy
        }

        private int materialId = -1;
        private readonly MaterialDataSet.MaterialTypeDataTable table;
        private static MaterialTypeDataProvider? instance;

        /// <summary>Gets the provider for the active material catalog.</summary>
        public static MaterialTypeDataProvider Instance => instance ??= new();

        /// <summary>Gets the cutting process names used by the material catalog.</summary>
        public static IReadOnlyList<string> CuttingTypes { get; } = Array.AsReadOnly(Enum.GetNames<MaterialTypeCuttingType>());

        private MaterialTypeDataProvider()
        {
            table = MaterialDataProvider.MaterialDataSet.MaterialType;
            table.TableNewRow += SetNewRowDefaults;
        }

        private void SetNewRowDefaults(object? sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MaterialTypeRow row && row.IsMaterialIdNull())
            {
                row.MaterialId = materialId;
                row.MaterialTypeName = "MaterialTypeName";
                row.CuttingType = nameof(MaterialTypeCuttingType.Steel);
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

        /// <summary>Filters the editable view to the specified material.</summary>
        public DataView GetMaterialTypes(int id)
        {
            materialId = id;
            return FilterTypes(FormattableString.Invariant($"MaterialId={id}"));
        }

        /// <summary>Filters the editable view to the material types available for the selected thickness.</summary>
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
        public DataView? GetMaterialTypes(int id, int thicknessId)
        {
            if (id < 0 || thicknessId < 0)
            {
                return null;
            }

            materialId = id;
            Dictionary<int, double>.ValueCollection thicknesses = MaterialThicknessDataProvider.Instance.GetMaterialThicknessValue(thicknessId).Values;
            if (thicknesses.Count == 0)
            {
                return null;
            }

            double thickness = thicknesses.First();
            string filter = FormattableString.Invariant($"Thickness={thickness} AND MaterialId={id}");
            DataRow[] matches = MaterialDataProvider.MaterialDataSet.MaterialThickness.Select(filter);
            if (matches.Length == 0)
            {
                return null;
            }

            string typeIds = string.Join(",", matches.Cast<MaterialDataSet.MaterialThicknessRow>()
                .Select(row => row.MaterialTypeId.ToString(CultureInfo.InvariantCulture)));
            return FilterTypes($"MaterialTypeId in ({typeIds})");
        }

        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The fixed material catalog schema contains only String/Int64/Double/Boolean columns. These internal filters compare numeric columns and literals (including IN), without Convert or custom types. Native feature-probe catalog-filters and AotContractTests exercise the schema and filters; ExportBehaviourTests verifies unchanged machine bytes.")]
        private static DataView FilterTypes(string filter)
        {
            DataView types = MaterialDataProvider.MaterialDataSet.MaterialType.DefaultView;
            types.RowFilter = filter;
            types.AllowNew = true;
            return types;
        }

        /// <summary>Finds the selected material type, if it exists.</summary>
        public static MaterialDataSet.MaterialTypeRow? GetMaterialTypeRow(int id)
        {
            return MaterialDataProvider.MaterialDataSet.MaterialType.FindByMaterialTypeId(id);
        }

        /// <summary>Gets the type identifiers and names for the specified material.</summary>
        public Dictionary<int, string> GetMaterialTypeNames(int id)
        {
            return ReadNames(GetMaterialTypes(id));
        }

        /// <summary>Gets the type identifiers and names that are available for the selected thickness.</summary>
        public Dictionary<int, string> GetMaterialTypeNames(int id, int thicknessId)
        {
            return ReadNames(GetMaterialTypes(id, thicknessId));
        }

        private static Dictionary<int, string> ReadNames(DataView? types)
        {
            Dictionary<int, string> names = [];
            if (types is null)
            {
                return names;
            }

            foreach (DataRowView item in types)
            {
                if (item.Row is MaterialDataSet.MaterialTypeRow row)
                {
                    names.Add(checked((int)row.MaterialTypeId), row.Field<string>("MaterialTypeName") ?? string.Empty);
                }
            }
            return names;
        }

        /// <summary>Gets the name of a material type in the active catalog.</summary>
        public static string GetMaterialTypeName(int id)
        {
            return GetMaterialTypeRow(id)?.Field<string>("MaterialTypeName") ?? string.Empty;
        }
    }
}
