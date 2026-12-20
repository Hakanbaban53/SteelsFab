using System.Collections.Generic;
using System.Data;
using System.Linq;
using SteelsCAM.Data.Model;

namespace SteelsCAM.Data.Providers
{
    public class MaterialThicknessDataProvider
    {
        private int int_0 = -1;

        private int int_1 = -1;

        private static MaterialThicknessDataProvider materialThicknessDataProvider_0;

        public static MaterialThicknessDataProvider GetMaterialThicknessDataProvider()
        {
            materialThicknessDataProvider_0 ??= new MaterialThicknessDataProvider();
            return materialThicknessDataProvider_0;
        }

        private MaterialThicknessDataProvider()
        {
            MaterialDataProvider.MaterialDataSet.MaterialThickness.TableNewRow += method_0;
        }

        private void method_0(object sender, DataTableNewRowEventArgs e)
        {
            if (e.Row is MaterialDataSet.MaterialThicknessRow materialThicknessRow && materialThicknessRow.IsMaterialIdNull())
            {
                materialThicknessRow.MaterialId = int_0;
                materialThicknessRow.MaterialTypeId = int_1;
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

        public static void Flush()
        {
            materialThicknessDataProvider_0 = null;
        }

        public DataView GetMaterialThicknesses(int int2, int int3)
        {
            int_0 = int2;
            int_1 = int3;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView;
            defaultView.RowFilter = $"MaterialId={int2} AND MaterialTypeId={int3} ";
            return defaultView;
        }

        public DataView GetMaterialThicknesses(int int2)
        {
            if (int2 < 0)
            {
                return null;
            }
            int_0 = int2;
            int_1 = -1;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView;
            defaultView.RowFilter = $"MaterialId={int2}";
            defaultView.Sort = "Thickness Asc";
            return defaultView;
        }

        public DataView GetMaterialThickness(int int2)
        {
            if (int2 < 0)
            {
                return null;
            }
            int_0 = -1;
            int_1 = -1;
            DataView defaultView = MaterialDataProvider.MaterialDataSet.MaterialThickness.DefaultView;
            defaultView.RowFilter = $"MaterialThicknessId={int2}";
            return defaultView;
        }

        public Dictionary<int, double> GetMaterialThicknessValues(int int2, int int3)
        {
            Dictionary<int, double> dictionary = [];
            DataView materialThicknesses = GetMaterialThicknesses(int2, int3);
            if (materialThicknesses != null)
            {
                foreach (DataRowView item in materialThicknesses)
                {
                    dictionary.Add(int.Parse(item["MaterialThicknessId"].ToString()), double.Parse(item["Thickness"].ToString()));
                }
            }
            return dictionary;
        }

        public Dictionary<int, double> GetMaterialThicknessValues(int int2)
        {
            Dictionary<int, double> dictionary = [];
            DataView materialThicknesses = GetMaterialThicknesses(int2);
            if (materialThicknesses != null)
            {
                foreach (DataRowView item in materialThicknesses)
                {
                    if (!dictionary.ContainsValue(double.Parse(item["Thickness"].ToString())))
                    {
                        dictionary.Add(int.Parse(item["MaterialThicknessId"].ToString()), double.Parse(item["Thickness"].ToString()));
                    }
                }
            }
            return dictionary;
        }

        public Dictionary<int, double> GetMaterialThicknessValue(int int2)
        {
            Dictionary<int, double> dictionary = [];
            DataView materialThickness = GetMaterialThickness(int2);
            if (materialThickness != null)
            {
                foreach (DataRowView item in materialThickness)
                {
                    dictionary.Add(int.Parse(item["MaterialThicknessId"].ToString()), double.Parse(item["Thickness"].ToString()));
                }
            }
            return dictionary;
        }

        public static int GetMaterialArcVoltage(int int2)
        {
            MaterialDataSet.MaterialThicknessRow materialThicknessRow = method_2(int2);
            return materialThicknessRow != null && !materialThicknessRow.IsArcVoltageNull() ? (int)materialThicknessRow.ArcVoltage : 0;
        }

        public static double GetMaterialGasFlow(int int2)
        {
            MaterialDataSet.MaterialThicknessRow materialThicknessRow = method_2(int2);
            return materialThicknessRow != null && !materialThicknessRow.IsGasFlowNull() ? materialThicknessRow.GasFlow : 0.0;
        }

        public static double GetOxygen(int int2)
        {
            MaterialDataSet.MaterialThicknessRow materialThicknessRow = method_2(int2);
            return materialThicknessRow != null && !materialThicknessRow.IsOxygenNull() ? materialThicknessRow.Oxygen : 0.0;
        }

        public static double GetPropane(int int2)
        {
            MaterialDataSet.MaterialThicknessRow materialThicknessRow = method_2(int2);
            return materialThicknessRow != null && !materialThicknessRow.IsPropaneNull() ? materialThicknessRow.Propane : 0.0;
        }

        public static double GetCuttingSpeed(int int2)
        {
            MaterialDataSet.MaterialThicknessRow materialThicknessRow = method_2(int2);
            return materialThicknessRow != null && !materialThicknessRow.IsCuttingSpeedNull() ? materialThicknessRow.CuttingSpeed : 0.0;
        }

        private static MaterialDataSet.MaterialThicknessRow method_2(int int_2)
        {
            return !Enumerable.Any(MaterialDataProvider.MaterialDataSet.MaterialThickness, materialThicknessRow_0 => materialThicknessRow_0.MaterialThicknessId == int_2)
                ? null
                : MaterialDataProvider.MaterialDataSet.MaterialThickness.Single(materialThicknessRow_0 => materialThicknessRow_0.MaterialThicknessId == int_2);
        }
    }
}
