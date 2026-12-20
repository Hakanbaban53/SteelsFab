using System;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class SheetStockDetails
    {
        [ProtoMember(1)]
        private int mStockSheetId = -1;

        public int StockSheetId
        {
            get
            {
                return mStockSheetId;
            }
            set
            {
                mStockSheetId = value;
            }
        }

        [ProtoMember(2)]
        public string Code { get; set; }

        [ProtoMember(3)]
        public int MaterialId { get; set; }

        [ProtoMember(4)]
        public string MaterialName { get; set; }

        [ProtoMember(5)]
        public int MaterialTypeId { get; set; }

        [ProtoMember(6)]
        public string MaterialTypeName { get; set; }

        [ProtoMember(7)]
        public int MaterialThicknessId { get; set; }

        [ProtoMember(8)]
        public double MaterialThicknessName { get; set; }

        [ProtoMember(9)]
        public double Height { get; set; }

        [ProtoMember(10)]
        public double Width { get; set; }

        [ProtoMember(11)]
        public int Quantity { get; set; }

        [ProtoMember(12)]
        public CommonEnums.eMeasurementUnit MeasurementUnit { get; set; }

        [ProtoMember(13)]
        public string SheetFilePath { get; set; }

        [ProtoMember(14)]
        public bool IsRemnant { get; set; }

        [ProtoMember(15)]
        public int MachineId { get; set; }

        [ProtoMember(16)]
        public string MachineName { get; set; }

        public string Dimension => Width + "X" + Height;

        public string Remnant
        {
            get
            {
                if (!IsRemnant)
                {
                    return "";
                }
                return "X";
            }
        }
    }
}
