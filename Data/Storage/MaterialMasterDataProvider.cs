using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SteelsCAM.Data.Model;

namespace SteelsCAM.Data.Providers
{
    public class MaterialMasterDataProvider
    {
        private int int_0 = -1;

        private static MaterialMasterDataProvider materialMasterDataProvider_0;

        public static MaterialMasterDataProvider GetMaterialMasterDataProvider()
        {
            materialMasterDataProvider_0 ??= new MaterialMasterDataProvider();
            return materialMasterDataProvider_0;
        }

        private MaterialMasterDataProvider()
        {
            MaterialDataProvider.MaterialDataSet.MaterialMaster.TableNewRow += method_0;
        }

        private void method_0(object sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MaterialMasterRow materialMasterRow)
            {
                materialMasterRow.MachineId = int_0;
                materialMasterRow.MaterialName = "MaterialName";
                materialMasterRow.MaterialDensity = 1.0;
            }
        }

        public static void Flush()
        {
            materialMasterDataProvider_0 = null;
        }

        public DataView GetMaterialMasters(int int1)
        {
            int_0 = int1;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialMaster.DefaultView;
            defaultView.RowFilter = $"MachineId={int1}";
            defaultView.AllowNew = true;
            return defaultView;
        }

        public static double GetMaterialDensityMm(int int1)
        {
            return MaterialDataProvider.ReadMaterialDensity(false, int1);
        }

        public static double GetMaterialDensityInch(int int1)
        {
            return MaterialDataProvider.ReadMaterialDensity(true, int1);
        }

        public static string GetMaterialName(int int1)
        {
            DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialMaster.Select("MaterialId =" + int1);
            return array.Length == 0 ? string.Empty : (array[0] as MaterialDataSet.MaterialMasterRow).MaterialName;
        }

        public static string GetMachineId(int int1)
        {
            string filterExpression = "MaterialId = " + int1;
            DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialMaster.Select(filterExpression);
            return array.Length == 0 ? string.Empty : (array[0] as MaterialDataSet.MaterialMasterRow).MachineId.ToString();
        }

        public Dictionary<int, string> GetMaterialMastersMaterialNames()
        {
            Dictionary<int, string> dictionary = [];
            DataView materialMasters = GetMaterialMasters(-1);
            if (materialMasters != null)
            {
                foreach (DataRowView item in materialMasters)
                {
                    dictionary.Add(Convert.ToInt32(item["MaterialId"]), item["MaterialName"] as string);
                }
            }
            return dictionary;
        }

        public Dictionary<int, string> GetMaterialMasterByMachineId(int int1)
        {
            Dictionary<int, string> dictionary = [];
            DataView materialMasters = GetMaterialMasters(int1);
            if (materialMasters != null)
            {
                foreach (DataRowView item in materialMasters)
                {
                    dictionary.Add(Convert.ToInt32(item["MaterialId"]), item["MaterialName"] as string);
                }
            }
            return dictionary;
        }
    }
}
