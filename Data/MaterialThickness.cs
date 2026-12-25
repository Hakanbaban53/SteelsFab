using System;
using System.Data;
using System.Globalization;
using SteelsFab.Data.Storage;

namespace SteelsFab.Data
{
    /// <summary>Queries records from the MaterialThickness material catalog table.</summary>
    public static class MaterialThickness
    {
        /// <summary>Reads the saved thickness row with the specified identifier.</summary>
        public static DataSet FetchByMaterialThicknessID(int id)
        {
            return CatalogRows.Select(Table, FormattableString.Invariant($"MaterialThicknessId = {id}"));
        }

        /// <summary>Reads the saved rows for the specified material type.</summary>
        public static DataSet FetchByMaterialTypeID(int id)
        {
            return CatalogRows.Select(Table, FormattableString.Invariant($"MaterialTypeId = {id}"), "MaterialThicknessId");
        }

        /// <summary>Formats the thickness value using the current culture.</summary>
        public static string FetchThicknessByMaterialThicknessID(int id)
        {
            return Convert.ToString(CatalogRows.Find(Table, id)?["Thickness"], CultureInfo.CurrentCulture) ?? string.Empty;
        }

        /// <summary>Gets the offset configured for the specified thickness.</summary>
        public static float GetOffSetValueforSelectedThicknessId(int id)
        {
            return (float)(CatalogRows.Find(Table, id)?.Field<double?>("Offset") ?? 0);
        }

        /// <summary>Gets the offset when the thickness belongs to the specified material type.</summary>
        public static float GetOffSetValueByThicknessIdAndTypeId(int typeId, int id)
        {
            return RelatedValue(typeId, id, "Offset");
        }

        /// <summary>Gets the microjoint thickness for the specified material type and thickness.</summary>
        public static float GetMicroJointThicknessValueByThicknessIdAndTypeId(int typeId, int id)
        {
            return RelatedValue(typeId, id, "MicrojointThickness");
        }

        /// <summary>Reads the machine associated with the selected thickness.</summary>
        public static DataSet GetMachineDetailsByMaterialThicknessId(int id)
        {
            DataRow? thickness = CatalogRows.Find(Table, id);
            long? materialId = thickness?.Field<long?>("MaterialId");
            long? typeId = thickness?.Field<long?>("MaterialTypeId");
            DataRow? material = materialId.HasValue ? CatalogRows.Find(CatalogRows.Table("MaterialMaster"), materialId.Value) : null;
            long? machine = material?.Field<long?>("MachineId");
            if (typeId == null || CatalogRows.Find(CatalogRows.Table("MaterialType"), typeId.Value) == null)
            {
                machine = null;
            }
            return CatalogRows.Select(CatalogRows.Table("MachineMaster"), FormattableString.Invariant($"MachineId = {machine ?? -1}"));
        }

        private static float RelatedValue(int typeId, int id, string column)
        {
            DataRow? row = CatalogRows.Find(Table, id);
            return row?.Field<long?>("MaterialTypeId") == typeId ? (float)(row.Field<double?>(column) ?? 0) : 0;
        }

        private static DataTable Table => CatalogRows.Table("MaterialThickness");
    }
}
