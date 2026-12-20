using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SteelsCAM.Data.Model;

namespace SteelsCAM.Data.Providers
{
    public class MaterialTypeDataProvider
    {
        public enum MaterialType_CuttingType
        {
            Steel,
            Oxy
        }

        private int int_0 = -1;

        private static MaterialTypeDataProvider materialTypeDataProvider_0;

        public static MaterialTypeDataProvider GetMaterialTypeDataProvider()
        {
            if (materialTypeDataProvider_0 == null)
            {
                materialTypeDataProvider_0 = new MaterialTypeDataProvider();
            }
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
                materialTypeRow.CuttingType = MaterialType_CuttingType.Steel.ToString();
            }
        }

        public static void Flush()
        {
            materialTypeDataProvider_0 = null;
        }

        public DataView GetMaterialTypes(int int_1)
        {
            int_0 = int_1;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialType.DefaultView;
            defaultView.RowFilter = $"MaterialId={int_1}";
            defaultView.AllowNew = true;
            return defaultView;
        }

        public DataView GetMaterialTypes(int int_1, int int_2)
        {
            if (int_1 >= 0 && int_2 >= 0)
            {
                int_0 = int_1;
                Dictionary<int, double>.ValueCollection values = MaterialThicknessDataProvider.GetMaterialThicknessDataProvider().GetMaterialThicknessValue(int_2).Values;
                if (values.Count == 0)
                {
                    return null;
                }
                double num = values.First();
                List<long> list = (from MaterialDataSet.MaterialThicknessRow materialThicknessRow_0 in MaterialDataProvider.MaterialDataSet.MaterialThickness.Select($"Thickness={num} AND MaterialId={int_1}")
                                   select materialThicknessRow_0.MaterialTypeId).ToList();
                DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialType.DefaultView;
                if (list != null && list.Count != 0)
                {
                    defaultView.RowFilter = string.Format("MaterialTypeId in ({1}) ", int_1, list.Select((long long_0) => long_0.ToString()).Aggregate((string string_0, string string_1) => string_0 + "," + string_1));
                    defaultView.AllowNew = true;
                    return defaultView;
                }
                return null;
            }
            return null;
        }

        public MaterialDataSet.MaterialTypeRow GetMaterialTypeRow(int int_1)
        {
            if (Enumerable.Count(MaterialDataProvider.MaterialDataSet.MaterialType, (MaterialDataSet.MaterialTypeRow materialTypeRow_0) => materialTypeRow_0.MaterialTypeId == int_1) == 0)
            {
                return null;
            }
            return MaterialDataProvider.MaterialDataSet.MaterialType.Single((MaterialDataSet.MaterialTypeRow materialTypeRow_0) => materialTypeRow_0.MaterialTypeId == int_1);
        }

        public Dictionary<int, string> GetMaterialTypeNames(int int_1)
        {
            Dictionary<int, string> dictionary = new();
            DataView materialTypes = GetMaterialTypes(int_1);
            if (materialTypes != null)
            {
                foreach (DataRowView item in materialTypes)
                {
                    dictionary.Add(Convert.ToInt32(item["MaterialTypeId"]), item["MaterialTypeName"] as string);
                }
            }
            return dictionary;
        }

        public Dictionary<int, string> GetMaterialTypeNames(int int_1, int int_2)
        {
            Dictionary<int, string> dictionary = new();
            DataView materialTypes = GetMaterialTypes(int_1, int_2);
            if (materialTypes != null)
            {
                foreach (DataRowView item in materialTypes)
                {
                    dictionary.Add(Convert.ToInt32(item["MaterialTypeId"]), item["MaterialTypeName"] as string);
                }
            }
            return dictionary;
        }

        public string GetMaterialTypeName(int int_1)
        {
            MaterialDataSet.MaterialTypeRow materialTypeRow = GetMaterialTypeRow(int_1);
            if (materialTypeRow == null)
            {
                return string.Empty;
            }
            return materialTypeRow.MaterialTypeName;
        }

        public List<string> GetCuttingTypes()
        {
            return Enum.GetNames(typeof(MaterialType_CuttingType)).ToList();
        }
    }
}
