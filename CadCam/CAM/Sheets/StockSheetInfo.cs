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

        private double? cachedWeight;

        private double heightValue;

        private double widthValue;
        private double thicknessValue;

        public int StockSheetInfoId { get; set; }

        public string? Code { get; set; }

        private int MMachineId { get; set; }

        public int MachineId
        {
            get
            {
                if (MMachineId <= 0)
                {
                    EnsureMachineSelected();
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
                    EnsureMachineSelected();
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
            get => heightValue;
            set
            {
                double height = value.Round(2);
                if (heightValue == height)
                {
                    return;
                }

                heightValue = height;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Height)));
            }
        }

        public double Width
        {
            get => widthValue;
            set
            {
                double width = value.Round(2);
                if (widthValue == width)
                {
                    return;
                }

                widthValue = width;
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
                if (!cachedWeight.HasValue)
                {
                    cachedWeight = Math.Abs(ComputeWeight() * Quantity);
                }
                return cachedWeight.Value.Round(2);
            }
        }

        public double Cost
        {
            get => thicknessValue; set => thicknessValue = value.Round(2);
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

        internal void SetMaterials(Dictionary<int, string> materials)
        {
            Materials = materials;
        }

        internal IEnumerable GetMaterialTypes()
        {
            return MaterialTypes ?? throw new UnreachableException("MaterialTypes has no value.");
        }

        internal void SetMaterialTypes(Dictionary<int, string> materialTypes)
        {
            MaterialTypes = materialTypes;
        }

        private void EnsureMachineSelected()
        {
            if (MMachineId <= 0 || string.IsNullOrEmpty(MMachineName))
            {
                Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
                KeyValuePair<int, string> keyValuePair = (MMachineId <= 0) ? machineMastersMachineNames.FirstOrDefault() : machineMastersMachineNames.FirstOrDefault(entry => entry.Key == MMachineId);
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
            double value = SheetHelper.CalculateWeight(materialDensity: (MeasurementUnit != CommonEnums.EMeasurementUnit.INCH) ? MaterialMasterDataProvider.GetMaterialDensityMm(MaterialId) : MaterialMasterDataProvider.GetMaterialDensityInch(MaterialId), camCanvasWidth: Width, height: Height, materialThickness: MaterialThickness, eMeasurementUnit0: MeasurementUnit);
            return Math.Round(value, 2);
        }
    }
}
