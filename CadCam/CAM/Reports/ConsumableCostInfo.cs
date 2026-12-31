using System;

namespace SteelsFab.CadCam.CAM.Reports
{
    /// <summary>Prices used to estimate the cost of cutting.</summary>
    public class ConsumableCostInfo : ICloneable
    {
        /// <summary>The currency of the prices.</summary>
        public string? Currency { get; set; }

        /// <summary>Price of a torch.</summary>
        public double TorchPrice { get; set; }

        /// <summary>Price of a swirl ring.</summary>
        public double SwirlRingPrice { get; set; }

        /// <summary>Price of a gas ring.</summary>
        public double GasRingPrice { get; set; }

        /// <summary>Price of a shield cap.</summary>
        public double ShieldCapPrice { get; set; }

        /// <summary>Price of a nozzle.</summary>
        public double NozzlePrice { get; set; }

        /// <summary>Price of an electrode.</summary>
        public double ElectrodePrice { get; set; }

        /// <summary>Price of a shield.</summary>
        public double ShieldPrice { get; set; }

        /// <summary>Price of electricity.</summary>
        public double Electric { get; set; }

        /// <summary>Price of a litre of gas.</summary>
        public double GasLiterPrice { get; set; }

        /// <summary>Price of the operator.</summary>
        public double OperatorPrice { get; set; }

        /// <summary>Price of a kilogram of metal.</summary>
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
