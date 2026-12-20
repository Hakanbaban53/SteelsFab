using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using SteelsCAM.Data.Model;

namespace SteelsCAM.Data.Providers
{
    public class MachineMasterDataProvider
    {



        private static MachineMasterDataProvider machineMasterDataProvider_0;

        public static MachineMasterDataProvider GetMachineMasterDataProvider()
        {
            if (machineMasterDataProvider_0 == null)
            {
                machineMasterDataProvider_0 = new MachineMasterDataProvider();
            }
            return machineMasterDataProvider_0;
        }

        private MachineMasterDataProvider()
        {
            MaterialDataProvider.MaterialDataSet.MachineMaster.TableNewRow += method_0;
        }

        private void method_0(object sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MachineMasterRow machineMasterRow)
            {
                machineMasterRow.MachineType = "MachineType";
                machineMasterRow.IsEnable = true;
            }
        }

        public static void Flush()
        {
            machineMasterDataProvider_0 = null;
        }

        public DataView GetMachineMasters()
        {
            return MaterialDataProvider.MaterialDataSet.MachineMaster.DefaultView;
        }

        public string GetMachineType(int int_0)
        {
            DataRow[] array = MaterialDataProvider.MaterialDataSet.MachineMaster.Select("MachineId =" + int_0);
            if (array.Count() == 0)
            {
                return string.Empty;
            }
            return (array[0] as MaterialDataSet.MachineMasterRow).MachineType;
        }

        public Dictionary<int, string> GetMachineMastersMachineNames()
        {
            Dictionary<int, string> dictionary = new();
            DataView machineMasters = GetMachineMasters();
            foreach (DataRowView item in machineMasters)
            {
                if ((bool)item["IsEnable"])
                {
                    dictionary.Add(Convert.ToInt32(item["MachineId"]), item["MachineType"] as string);
                }
            }
            return dictionary;
        }
    }
}
