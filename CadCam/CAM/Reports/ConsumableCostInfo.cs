using System;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [ProtoContract]
    public class ConsumableCostInfo : ICloneable
    {
        [CompilerGenerated]
        private string string_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private double double_1;

        [CompilerGenerated]
        private double double_2;

        [CompilerGenerated]
        private double double_3;

        [CompilerGenerated]
        private double double_4;

        [CompilerGenerated]
        private double double_5;

        [CompilerGenerated]
        private double double_6;

        [CompilerGenerated]
        private double double_7;

        [CompilerGenerated]
        private double double_8;

        [CompilerGenerated]
        private double double_9;

        [CompilerGenerated]
        private double double_10;

        [ProtoMember(1)]
        public string Currency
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

        [ProtoMember(2)]
        public double TorchPrice
        {
            [CompilerGenerated]
            get
            {
                return double_0;
            }
            [CompilerGenerated]
            set
            {
                double_0 = value;
            }
        }

        [ProtoMember(3)]
        public double SwirlRingPrice
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        [ProtoMember(4)]
        public double GasRingPrice
        {
            [CompilerGenerated]
            get
            {
                return double_2;
            }
            [CompilerGenerated]
            set
            {
                double_2 = value;
            }
        }

        [ProtoMember(5)]
        public double ShieldCapPrice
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

        [ProtoMember(6)]
        public double NozzlePrice
        {
            [CompilerGenerated]
            get
            {
                return double_4;
            }
            [CompilerGenerated]
            set
            {
                double_4 = value;
            }
        }

        [ProtoMember(7)]
        public double ElectrodePrice
        {
            [CompilerGenerated]
            get
            {
                return double_5;
            }
            [CompilerGenerated]
            set
            {
                double_5 = value;
            }
        }

        [ProtoMember(8)]
        public double ShieldPrice
        {
            [CompilerGenerated]
            get
            {
                return double_6;
            }
            [CompilerGenerated]
            set
            {
                double_6 = value;
            }
        }

        [ProtoMember(9)]
        public double Electric
        {
            [CompilerGenerated]
            get
            {
                return double_7;
            }
            [CompilerGenerated]
            set
            {
                double_7 = value;
            }
        }

        [ProtoMember(10)]
        public double GasLiterPrice
        {
            [CompilerGenerated]
            get
            {
                return double_8;
            }
            [CompilerGenerated]
            set
            {
                double_8 = value;
            }
        }

        [ProtoMember(11)]
        public double OperatorPrice
        {
            [CompilerGenerated]
            get
            {
                return double_9;
            }
            [CompilerGenerated]
            set
            {
                double_9 = value;
            }
        }

        [ProtoMember(12)]
        public double MetalPerKGPrice
        {
            [CompilerGenerated]
            get
            {
                return double_10;
            }
            [CompilerGenerated]
            set
            {
                double_10 = value;
            }
        }

        public object Clone()
        {
            ConsumableCostInfo consumableCostInfo = new();
            consumableCostInfo.Currency = Currency;
            consumableCostInfo.Electric = Electric;
            consumableCostInfo.ElectrodePrice = ElectrodePrice;
            consumableCostInfo.GasLiterPrice = GasLiterPrice;
            consumableCostInfo.GasRingPrice = GasRingPrice;
            consumableCostInfo.NozzlePrice = NozzlePrice;
            consumableCostInfo.OperatorPrice = OperatorPrice;
            consumableCostInfo.ShieldCapPrice = ShieldCapPrice;
            consumableCostInfo.ShieldPrice = ShieldPrice;
            consumableCostInfo.SwirlRingPrice = SwirlRingPrice;
            consumableCostInfo.TorchPrice = TorchPrice;
            consumableCostInfo.MetalPerKGPrice = MetalPerKGPrice;
            return consumableCostInfo;
        }
    }
}
