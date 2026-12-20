using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;
using SteelsCAM.Data.Providers;

namespace SteelsCAM.CadCam
{
    [XmlInclude(typeof(StockUsedSheetInfo))]
    public class StockSheetInfo : ICloneable, IDataErrorInfo, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        [XmlIgnore]
        private double? nullable_0;

        private double double_0;

        private double double_1;
        private double double_2;

        [field: CompilerGenerated]
        public int StockSheetInfoId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string Code
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private int mMachineId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public int MachineId
        {
            get
            {
                if (mMachineId <= 0)
                {
                    method_3();
                }
                return mMachineId;
            }

            set => mMachineId = value;
        }

        [field: CompilerGenerated]
        private string mMachineName
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public string MachineName
        {
            get
            {
                if (string.IsNullOrEmpty(mMachineName))
                {
                    method_3();
                }
                return mMachineName;
            }

            set => mMachineName = value;
        }

        [field: CompilerGenerated]
        public int MaterialId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public string MaterialName
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public int MaterialThicknessId
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public double MaterialThickness
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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

        [field: CompilerGenerated]
        public string UserData
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public bool IsBlocked
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [XmlIgnore]
        public double Weight
        {
            get
            {
                if (!nullable_0.HasValue)
                {
                    nullable_0 = Math.Abs(GetWeight() * Quantity);
                }
                return nullable_0.Value.Round(2);
            }
        }

        public double Cost
        {
            get => double_2; set => double_2 = value.Round(2);
        }

        [XmlIgnore]
        public double TotalCost => (Cost * Weight).Round(2);

        [field: CompilerGenerated]
        public DateTime Date
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CommonEnums.eMeasurementUnit MeasurementUnit
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private Dictionary<int, string> materials
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private Dictionary<int, string> materialTypes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public string Error => throw new NotImplementedException();

        public string this[string columnName]
        {
            get
            {
                string result = null;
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

        public Dictionary<int, string> GetMaterials()
        {
            return materials;
        }

        internal void method_0(Dictionary<int, string> dictionary_2)
        {
            materials = dictionary_2;
        }

        internal IEnumerable method_1()
        {
            return materialTypes;
        }

        internal void method_2(Dictionary<int, string> dictionary_2)
        {
            materialTypes = dictionary_2;
        }

        private void method_3()
        {
            if (mMachineId <= 0 || string.IsNullOrEmpty(mMachineName))
            {
                MachineMasterDataProvider machineMasterDataProvider = MachineMasterDataProvider.GetMachineMasterDataProvider();
                Dictionary<int, string> machineMastersMachineNames = MachineMasterDataProvider.GetMachineMastersMachineNames();
                KeyValuePair<int, string> keyValuePair = (mMachineId <= 0) ? machineMastersMachineNames.FirstOrDefault() : machineMastersMachineNames.FirstOrDefault(keyValuePair_0 => keyValuePair_0.Key == mMachineId);
                _ = keyValuePair.Key;
                if (keyValuePair.Key != 0)
                {
                    mMachineId = keyValuePair.Key;
                    mMachineName = keyValuePair.Value;
                }
            }
        }

        protected virtual double GetWeight()
        {
            _ = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
            double value = SheetHelper.CalculateWeight(double3: (MeasurementUnit != CommonEnums.eMeasurementUnit.INCH) ? MaterialMasterDataProvider.GetMaterialDensityMm(MaterialId) : MaterialMasterDataProvider.GetMaterialDensityInch(MaterialId), double0: Width, double1: Height, double2: MaterialThickness, eMeasurementUnit0: MeasurementUnit);
            return Math.Round(value, 2);
        }
    }
}
