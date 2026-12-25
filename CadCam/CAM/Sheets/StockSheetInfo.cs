using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using SteelsFab.Data.Providers;

namespace SteelsFab.CadCam.CAM.Sheets
{
    internal class StockSheetInfo : ICloneable, IDataErrorInfo, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private double? nullable_0;

        private double double_0;

        private double double_1;
        private double double_2;

        public int StockSheetInfoId { get; set; }

        public string? Code { get; set; }

        private int MMachineId { get; set; }

        public int MachineId
        {
            get
            {
                if (MMachineId <= 0)
                {
                    Method3();
                }
                return MMachineId;
            }

            set => MMachineId = value;
        }

        private string? MMachineName { get; set; }

        public string? MachineName
        {
            get
            {
                if (string.IsNullOrEmpty(MMachineName))
                {
                    Method3();
                }
                return MMachineName;
            }

            set => MMachineName = value;
        }

        public int MaterialId { get; set; }

        public string? MaterialName { get; set; }

        public int MaterialThicknessId { get; set; }

        public double MaterialThickness { get; set; }

        public double Height
        {
            get => double_0;
            set
            {
                double height = value.Round(2);
                if (double_0 == height)
                {
                    return;
                }

                double_0 = height;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Height)));
            }
        }

        public double Width
        {
            get => double_1;
            set
            {
                double width = value.Round(2);
                if (double_1 == width)
                {
                    return;
                }

                double_1 = width;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Width)));
            }
        }

        public int Quantity { get; set; }

        public string? UserData { get; set; }

        public bool IsBlocked { get; set; }

        public double Weight
        {
            get
            {
                if (!nullable_0.HasValue)
                {
                    nullable_0 = Math.Abs(ComputeWeight() * Quantity);
                }
                return nullable_0.Value.Round(2);
            }
        }

        public double Cost
        {
            get => double_2; set => double_2 = value.Round(2);
        }

        public double TotalCost => (Cost * Weight).Round(2);

        public DateTime Date { get; set; }

        internal CommonEnums.EMeasurementUnit MeasurementUnit { get; set; }

        private Dictionary<int, string>? Materials { get; set; }

        private Dictionary<int, string>? MaterialTypes { get; set; }

        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                string result = string.Empty;
                if (columnName == "Code" && string.IsNullOrEmpty(Code))
                {
                    result = "Please enter a sheet code";
                }
                if (columnName == "MachineId" && (MachineId == -1 || MachineId == 0))
                {
                    result = "Please select machine";
                }
                if (columnName == "MaterialId" && (MaterialId == -1 || MaterialId == 0))
                {
                    result = "Please select material";
                }
                if (columnName == "MaterialThicknessId" && (MaterialThicknessId == -1 || MaterialThicknessId == 0))
                {
                    result = "Please select material thickness";
                }
                if (columnName == "Width" && Width == 0.0)
                {
                    result = "Please enter width";
                }
                if (columnName == "Height" && Height == 0.0)
                {
                    result = "Please enter height";
                }
                if (columnName == "Cost" && Cost < 0.0)
                {
                    result = "Please enter valid cost";
                }
                return result;
            }
        }

        public StockSheetInfo()
        {
            StockSheetInfoId = StockHelper.GetNewStockSheetId();
            Date = DateTime.Now;
            Quantity = 1;
        }

        public virtual object Clone()
        {
            StockSheetInfo stockSheetInfo = new()
            {
                StockSheetInfoId = StockSheetInfoId,
                Code = Code,
                Date = Date,
                Height = Height,
                Width = Width,
                MachineId = MachineId,
                MachineName = MachineName,
                MaterialId = MaterialId,
                MaterialName = MaterialName,
                MaterialThickness = MaterialThickness,
                MaterialThicknessId = MaterialThicknessId,
                Quantity = Quantity,
                UserData = UserData,
                Cost = Cost
            };
            stockSheetInfo.Date = Date;
            stockSheetInfo.IsBlocked = IsBlocked;
            stockSheetInfo.MeasurementUnit = MeasurementUnit;
            return stockSheetInfo;
        }

        public virtual bool Save()
        {
            return true;
        }

        public virtual bool Delete()
        {
            return true;
        }

        internal Dictionary<int, string>? GetMaterials()
        {
            return Materials;
        }

        internal void Method_0(Dictionary<int, string> materials)
        {
            Materials = materials;
        }

        internal IEnumerable Method_1()
        {
            return MaterialTypes ?? throw new UnreachableException("MaterialTypes has no value.");
        }

        internal void Method_2(Dictionary<int, string> materialTypes)
        {
            MaterialTypes = materialTypes;
        }

        private void Method3()
        {
            if (MMachineId <= 0 || string.IsNullOrEmpty(MMachineName))
            {
                Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
                KeyValuePair<int, string> keyValuePair = (MMachineId <= 0) ? machineMastersMachineNames.FirstOrDefault() : machineMastersMachineNames.FirstOrDefault(keyValuePair_0 => keyValuePair_0.Key == MMachineId);
                _ = keyValuePair.Key;
                if (keyValuePair.Key != 0)
                {
                    MMachineId = keyValuePair.Key;
                    MMachineName = keyValuePair.Value;
                }
            }
        }

        protected virtual double ComputeWeight()
        {
            _ = MaterialMasterDataProvider.Instance;
            double value = SheetHelper.CalculateWeight(materialDensity: (MeasurementUnit != CommonEnums.EMeasurementUnit.INCH) ? MaterialMasterDataProvider.GetMaterialDensityMm(MaterialId) : MaterialMasterDataProvider.GetMaterialDensityInch(MaterialId), double0: Width, double1: Height, materialThickness: MaterialThickness, eMeasurementUnit0: MeasurementUnit);
            return Math.Round(value, 2);
        }
    }
}
