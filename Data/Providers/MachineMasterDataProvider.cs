using System.Collections.Generic;
using System.Data;
using SteelsCAM.Data.Model;

namespace SteelsCAM.Data.Providers
{
    /// <summary>Provides machine records from the active material catalog.</summary>
    public static class MachineMasterDataProvider
    {
        /// <summary>Gets the editable view of machines in the current catalog.</summary>
        public static DataView Machines => MaterialDataProvider.MaterialDataSet.MachineMaster.DefaultView;

        internal static void Attach(MaterialDataSet catalog)
        {
            catalog.MachineMaster.TableNewRow += SetNewRowDefaults;
        }

        private static void SetNewRowDefaults(object? sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MachineMasterRow row)
            {
                row.MachineType = "MachineType";
                row.IsEnable = true;
            }
        }

        /// <summary>Gets the machine type associated with the identifier.</summary>
        public static string GetMachineType(int id)
        {
            return MaterialDataProvider.MaterialDataSet.MachineMaster.FindByMachineId(id)?.Field<string>("MachineType") ?? string.Empty;
        }

        /// <summary>Gets the names and identifiers of the enabled machines.</summary>
        public static Dictionary<int, string> GetMachineMastersMachineNames()
        {
            Dictionary<int, string> names = [];
            foreach (DataRowView item in Machines)
            {
                if (item.Row is MaterialDataSet.MachineMasterRow { IsEnable: true } row)
                {
                    names.Add(checked((int)row.MachineId), row.Field<string>("MachineType") ?? string.Empty);
                }
            }
            return names;
        }
    }
}
