using System;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Reports
{
    /// <summary>Prices used to estimate the cost of cutting.</summary>
    [ProtoContract]
    public class ConsumableCostInfo : ICloneable
    {
        /// <summary>The currency of the prices.</summary>
        [ProtoMember(1)]
        public string? Currency { get; set; }

        /// <summary>Price of a torch.</summary>
        [ProtoMember(2)]
        public double TorchPrice { get; set; }

        /// <summary>Price of a swirl ring.</summary>
        [ProtoMember(3)]
        public double SwirlRingPrice { get; set; }

        /// <summary>Price of a gas ring.</summary>
        [ProtoMember(4)]
        public double GasRingPrice { get; set; }

        /// <summary>Price of a shield cap.</summary>
        [ProtoMember(5)]
        public double ShieldCapPrice { get; set; }

        /// <summary>Price of a nozzle.</summary>
        [ProtoMember(6)]
        public double NozzlePrice { get; set; }

        /// <summary>Price of an electrode.</summary>
        [ProtoMember(7)]
        public double ElectrodePrice { get; set; }

        /// <summary>Price of a shield.</summary>
        [ProtoMember(8)]
        public double ShieldPrice { get; set; }

        /// <summary>Price of electricity.</summary>
        [ProtoMember(9)]
        public double Electric { get; set; }

        /// <summary>Price of a litre of gas.</summary>
        [ProtoMember(10)]
        public double GasLiterPrice { get; set; }

        /// <summary>Price of the operator.</summary>
        [ProtoMember(11)]
        public double OperatorPrice { get; set; }

        /// <summary>Price of a kilogram of metal.</summary>
        [ProtoMember(12)]
        public double MetalPerKGPrice { get; set; }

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
