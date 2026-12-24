using System;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Reports
{
    /// <summary>Prices used to estimate the cost of cutting.</summary>
    [ProtoContract]
    public class ConsumableCostInfo : ICloneable
    {
        /// <summary>The currency of the prices.</summary>
        [field: CompilerGenerated]
        [ProtoMember(1)]
        public string? Currency
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of a torch.</summary>
        [field: CompilerGenerated]
        [ProtoMember(2)]
        public double TorchPrice
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of a swirl ring.</summary>
        [field: CompilerGenerated]
        [ProtoMember(3)]
        public double SwirlRingPrice
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of a gas ring.</summary>
        [field: CompilerGenerated]
        [ProtoMember(4)]
        public double GasRingPrice
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of a shield cap.</summary>
        [field: CompilerGenerated]
        [ProtoMember(5)]
        public double ShieldCapPrice
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of a nozzle.</summary>
        [field: CompilerGenerated]
        [ProtoMember(6)]
        public double NozzlePrice
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of an electrode.</summary>
        [field: CompilerGenerated]
        [ProtoMember(7)]
        public double ElectrodePrice
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of a shield.</summary>
        [field: CompilerGenerated]
        [ProtoMember(8)]
        public double ShieldPrice
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of electricity.</summary>
        [field: CompilerGenerated]
        [ProtoMember(9)]
        public double Electric
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of a litre of gas.</summary>
        [field: CompilerGenerated]
        [ProtoMember(10)]
        public double GasLiterPrice
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of the operator.</summary>
        [field: CompilerGenerated]
        [ProtoMember(11)]
        public double OperatorPrice
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Price of a kilogram of metal.</summary>
        [field: CompilerGenerated]
        [ProtoMember(12)]
        public double MetalPerKGPrice
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        /// <summary>Creates a copy of these prices.</summary>
        public object Clone()
        {
            ConsumableCostInfo consumableCostInfo = new()
            {
                Currency = Currency,
                Electric = Electric,
                ElectrodePrice = ElectrodePrice,
                GasLiterPrice = GasLiterPrice,
                GasRingPrice = GasRingPrice,
                NozzlePrice = NozzlePrice,
                OperatorPrice = OperatorPrice,
                ShieldCapPrice = ShieldCapPrice,
                ShieldPrice = ShieldPrice,
                SwirlRingPrice = SwirlRingPrice,
                TorchPrice = TorchPrice,
                MetalPerKGPrice = MetalPerKGPrice
            };
            return consumableCostInfo;
        }
    }
}
