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

        private int int_1;

        private double double_2;

        [CompilerGenerated]
        private int int_2;

        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private int int_3;

        [CompilerGenerated]
        private string string_1;

        [CompilerGenerated]
        private int int_4;

        [CompilerGenerated]
        private string string_2;

        [CompilerGenerated]
        private int int_5;

        [CompilerGenerated]
        private double double_3;

        [CompilerGenerated]
        private string string_3;

        [CompilerGenerated]
        private bool bool_0;

        [CompilerGenerated]
        private DateTime dateTime_0;

        [CompilerGenerated]
        private CommonEnums.eMeasurementUnit eMeasurementUnit_0;

        [CompilerGenerated]
        private Dictionary<int, string> dictionary_0;

        [CompilerGenerated]
        private Dictionary<int, string> dictionary_1;

        public int StockSheetInfoId
        {
            [CompilerGenerated]
            get
            {
                return int_2;
            }
            [CompilerGenerated]
            set
            {
                int_2 = value;
            }
        }

        public string Code
        {
            [CompilerGenerated]
            get
            {
                return string_0;
            }
            [CompilerGenerated]
            set
            {
                string_0 = value;
            }
        }

        private int mMachineId
        {
            [CompilerGenerated]
            get
            {
                return int_3;
            }
            [CompilerGenerated]
            set
            {
                int_3 = value;
            }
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
            set
            {
                mMachineId = value;
            }
        }

        private string mMachineName
        {
            [CompilerGenerated]
            get
            {
                return string_1;
            }
            [CompilerGenerated]
            set
            {
                string_1 = value;
            }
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
            set
            {
                mMachineName = value;
            }
        }

        public int MaterialId
        {
            [CompilerGenerated]
            get
            {
                return int_4;
            }
            [CompilerGenerated]
            set
            {
                int_4 = value;
            }
        }

        public string MaterialName
        {
            [CompilerGenerated]
            get
            {
                return string_2;
            }
            [CompilerGenerated]
            set
            {
                string_2 = value;
            }
        }

        public int MaterialThicknessId
        {
            [CompilerGenerated]
            get
            {
                return int_5;
            }
            [CompilerGenerated]
            set
            {
                int_5 = value;
            }
        }

        public double MaterialThickness
        {
            [CompilerGenerated]
            get
            {
                return double_3;
            }
            [CompilerGenerated]
            set
            {
                double_3 = value;
            }
        }

        public double Height
        {
            get
            {
                return double_0;
            }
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
            get
            {
                return double_1;
            }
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

        public int Quantity
        {
            get
            {
                return int_1;
            }
            set
            {
                int_1 = value;
            }
        }

        public string UserData
        {
            [CompilerGenerated]
            get
            {
                return string_3;
            }
            [CompilerGenerated]
            set
            {
                string_3 = value;
            }
        }

        public bool IsBlocked
        {
            [CompilerGenerated]
            get
            {
                return bool_0;
            }
            [CompilerGenerated]
            set
            {
                bool_0 = value;
            }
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
            get
            {
                return double_2;
            }
            set
            {
                double_2 = value.Round(2);
            }
        }

        [XmlIgnore]
        public double TotalCost => (Cost * Weight).Round(2);

        public DateTime Date
        {
            [CompilerGenerated]
            get
            {
                return dateTime_0;
            }
            [CompilerGenerated]
            set
            {
                dateTime_0 = value;
            }
        }

        public CommonEnums.eMeasurementUnit MeasurementUnit
        {
            [CompilerGenerated]
            get
            {
                return eMeasurementUnit_0;
            }
            [CompilerGenerated]
            set
            {
                eMeasurementUnit_0 = value;
            }
        }

        private Dictionary<int, string> materials
        {
            [CompilerGenerated]
            get
            {
                return dictionary_0;
            }
            [CompilerGenerated]
            set
            {
                dictionary_0 = value;
            }
        }

        private Dictionary<int, string> materialTypes
        {
            [CompilerGenerated]
            get
            {
                return dictionary_1;
            }
            [CompilerGenerated]
            set
            {
                dictionary_1 = value;
            }
        }

        public string Error
        {
            get
            {
                throw new NotImplementedException();
            }
        }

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
            StockSheetInfo stockSheetInfo = new();
            stockSheetInfo.StockSheetInfoId = StockSheetInfoId;
            stockSheetInfo.Code = Code;
            stockSheetInfo.Date = Date;
            stockSheetInfo.Height = Height;
            stockSheetInfo.Width = Width;
            stockSheetInfo.MachineId = MachineId;
            stockSheetInfo.MachineName = MachineName;
            stockSheetInfo.MaterialId = MaterialId;
            stockSheetInfo.MaterialName = MaterialName;
            stockSheetInfo.MaterialThickness = MaterialThickness;
            stockSheetInfo.MaterialThicknessId = MaterialThicknessId;
            stockSheetInfo.Quantity = Quantity;
            stockSheetInfo.UserData = UserData;
            stockSheetInfo.Cost = Cost;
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
                Dictionary<int, string> machineMastersMachineNames = machineMasterDataProvider.GetMachineMastersMachineNames();
                KeyValuePair<int, string> keyValuePair = (mMachineId <= 0) ? machineMastersMachineNames.FirstOrDefault() : machineMastersMachineNames.FirstOrDefault((KeyValuePair<int, string> keyValuePair_0) => keyValuePair_0.Key == mMachineId);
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
            MaterialMasterDataProvider materialMasterDataProvider = MaterialMasterDataProvider.GetMaterialMasterDataProvider();
            double value = SheetHelper.CalculateWeight(double_3: (MeasurementUnit != CommonEnums.eMeasurementUnit.INCH) ? materialMasterDataProvider.GetMaterialDensityMm(MaterialId) : materialMasterDataProvider.GetMaterialDensityInch(MaterialId), double_0: Width, double_1: Height, double_2: MaterialThickness, eMeasurementUnit_0: MeasurementUnit);
            return Math.Round(value, 2);
        }
    }
}
