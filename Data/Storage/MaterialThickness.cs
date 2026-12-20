using System;
using System.Data;
using SteelsCAM.Data.Storage;

namespace SteelsCAM.Data
{
    public class MaterialThickness
    {
        public static string TableName => "MaterialThickness";
        public static string MaterialIdCol => "MaterialId";
        public string SortBy { get; set; } = "MaterialThicknessId";
        public int MaterialThicknessId { get; private set; }
        public int MaterialId { get; set; }
        public int MaterialTypeId { get; set; }
        public float Thickness { get; set; }
        public float Offset { get; set; }
        public int CuttingSpeed { get; set; }

        public static DataSet FetchByMaterialThicknessID(int id)
        {
            return CatalogRows.Select(Table, $"MaterialThicknessId = {id}");
        }

        public DataSet FetchByMaterialTypeID(int id)
        {
            return CatalogRows.Select(Table, $"MaterialTypeId = {id}", SortBy);
        }

        public static string FetchThicknessByMaterialThicknessID(int id)
        {
            return Convert.ToString(CatalogRows.Find(Table, id)?["Thickness"]);
        }

        public static float GetOffSetValueforSelectedThicknessId(int id)
        {
            return (float)(CatalogRows.Find(Table, id)?.Field<double?>("Offset") ?? 0);
        }

        public static float GetOffSetValueByThicknessIdAndTypeId(int typeId, int id)
        {
            return RelatedValue(typeId, id, "Offset");
        }

        public static float GetMicroJointThicknessValueByThicknessIdAndTypeId(int typeId, int id)
        {
            return RelatedValue(typeId, id, "MicrojointThickness");
        }

        public static DataSet GetMachineDetailsByMaterialThicknessId(int id)
        {
            DataRow thickness = CatalogRows.Find(Table, id);
            long? materialId = thickness?.Field<long?>("MaterialId");
            long? typeId = thickness?.Field<long?>("MaterialTypeId");
            DataRow material = materialId.HasValue ? CatalogRows.Find(CatalogRows.Table("MaterialMaster"), materialId.Value) : null;
            long? machine = material?.Field<long?>("MachineId");
            if (typeId == null || CatalogRows.Find(CatalogRows.Table("MaterialType"), typeId.Value) == null)
            {
                machine = null;
            }
            return CatalogRows.Select(CatalogRows.Table("MachineMaster"), $"MachineId = {machine ?? -1}");
        }

        private static float RelatedValue(int typeId, int id, string column)
        {
            DataRow row = CatalogRows.Find(Table, id);
            return row?.Field<long?>("MaterialTypeId") == typeId ? (float)(row.Field<double?>(column) ?? 0) : 0;
        }

        private static DataTable Table => CatalogRows.Table(TableName);
    }
}
