using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SteelsCAM.Data.Model;

namespace SteelsCAM.Data.Providers
{
    public class MaterialTypeDataProvider
    {
        public enum MaterialTypeCuttingType
        {
            Steel,
            Oxy
        }

        private int int_0 = -1;

        private static MaterialTypeDataProvider materialTypeDataProvider_0;

        public static MaterialTypeDataProvider GetMaterialTypeDataProvider()
        {
            materialTypeDataProvider_0 ??= new MaterialTypeDataProvider();
            return materialTypeDataProvider_0;
        }

        private MaterialTypeDataProvider()
        {
            MaterialDataProvider.MaterialDataSet.MaterialType.TableNewRow += method_0;
        }

        private void method_0(object sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MaterialTypeRow materialTypeRow && materialTypeRow.IsMaterialIdNull())
            {
                materialTypeRow.MaterialId = int_0;
                materialTypeRow.MaterialTypeName = "MaterialTypeName";
                materialTypeRow.CuttingType = MaterialTypeCuttingType.Steel.ToString();
            }
        }

        public static void Flush()
        {
            materialTypeDataProvider_0 = null;
        }

        public DataView GetMaterialTypes(int int1)
        {
            int_0 = int1;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialType.DefaultView;
            defaultView.RowFilter = $"MaterialId={int1}";
            defaultView.AllowNew = true;
            return defaultView;
        }

        public DataView GetMaterialTypes(int int1, int int2)
        {
            if (int1 >= 0 && int2 >= 0)
            {
                int_0 = int1;
                Dictionary<int, double>.ValueCollection values = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider().GetMaterialThicknessValue(int2).Values;
                if (values.Count == 0)
                {
                    return null;
                }
                double num = values.First();
                List<long> list = [.. from MaterialDataSet.MaterialThicknessRow materialThicknessRow_0 in MaterialDataProvider.MaterialDataSet.MaterialThickness.Select($"Thickness={num} AND MaterialId={int1}")
                                   select materialThicknessRow_0.MaterialTypeId];
                DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialType.DefaultView;
                if (list != null && list.Count != 0)
                {
                    defaultView.RowFilter = string.Format("MaterialTypeId in ({1}) ", int1, list.Select(long_0 => long_0.ToString()).Aggregate((string_0, string_1) => string_0 + "," + string_1));
                    defaultView.AllowNew = true;
                    return defaultView;
                }
                return null;
            }
            return null;
        }

        public static MaterialDataSet.MaterialTypeRow GetMaterialTypeRow(int int1)
        {
            return !Enumerable.Any(MaterialDataProvider.MaterialDataSet.MaterialType, materialTypeRow_0 => materialTypeRow_0.MaterialTypeId == int1)
                ? null
                : MaterialDataProvider.MaterialDataSet.MaterialType.Single(materialTypeRow_0 => materialTypeRow_0.MaterialTypeId == int1);
        }

        public Dictionary<int, string> GetMaterialTypeNames(int int1)
        {
            Dictionary<int, string> dictionary = [];
            DataView materialTypes = GetMaterialTypes(int1);
            if (materialTypes != null)
            {
                foreach (DataRowView item in materialTypes)
                {
                    dictionary.Add(Convert.ToInt32(item["MaterialTypeId"]), item["MaterialTypeName"] as string);
                }
            }
            return dictionary;
        }

        public Dictionary<int, string> GetMaterialTypeNames(int int1, int int2)
        {
            Dictionary<int, string> dictionary = [];
            DataView materialTypes = GetMaterialTypes(int1, int2);
            if (materialTypes != null)
            {
                foreach (DataRowView item in materialTypes)
                {
                    dictionary.Add(Convert.ToInt32(item["MaterialTypeId"]), item["MaterialTypeName"] as string);
                }
            }
            return dictionary;
        }

        public static string GetMaterialTypeName(int int1)
        {
            MaterialDataSet.MaterialTypeRow materialTypeRow = GetMaterialTypeRow(int1);
            return materialTypeRow == null ? string.Empty : materialTypeRow.MaterialTypeName;
        }

        public static List<string> GetCuttingTypes()
        {
            return [.. Enum.GetNames<MaterialTypeCuttingType>()];
        }
    }
}
