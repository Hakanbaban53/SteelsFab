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
            if (materialMasterDataProvider_0 == null)
            {
                materialMasterDataProvider_0 = new MaterialMasterDataProvider();
            }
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

        public DataView GetMaterialMasters(int int_1)
        {
            int_0 = int_1;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialMaster.DefaultView;
            defaultView.RowFilter = $"MachineId={int_1}";
            defaultView.AllowNew = true;
            return defaultView;
        }

        public double GetMaterialDensityMm(int int_1)
        {
            return MaterialDataProvider.ReadMaterialDensity(false, int_1);
        }

        public double GetMaterialDensityInch(int int_1)
        {
            return MaterialDataProvider.ReadMaterialDensity(true, int_1);
        }

        public string GetMaterialName(int int_1)
        {
            DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialMaster.Select("MaterialId =" + int_1);
            if (array.Count() == 0)
            {
                return string.Empty;
            }
            return (array[0] as MaterialDataSet.MaterialMasterRow).MaterialName;
        }

        public string GetMachineId(int int_1)
        {
            string filterExpression = "MaterialId = " + int_1;
            DataRow[] array = MaterialDataProvider.MaterialDataSet.MaterialMaster.Select(filterExpression);
            if (array.Count() == 0)
            {
                return string.Empty;
            }
            return (array[0] as MaterialDataSet.MaterialMasterRow).MachineId.ToString();
        }

        public Dictionary<int, string> GetMaterialMastersMaterialNames()
        {
            Dictionary<int, string> dictionary = new();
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

        public Dictionary<int, string> GetMaterialMasterByMachineId(int int_1)
        {
            Dictionary<int, string> dictionary = new();
            DataView materialMasters = GetMaterialMasters(int_1);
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
