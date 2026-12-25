using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CloseShapeData
    {
        public double Perimeter { get; set; }

        public bool IsAlreadyCloseShape { get; set; }

        public bool IsLeftOverObject { get; set; }

        public StartPointEndPointPair? StartPointEndPointPair { get; set; }

        public IReadOnlyList<IShapeParameter> LightWeightShapeParameters { get; init; } = [];
    }
}
