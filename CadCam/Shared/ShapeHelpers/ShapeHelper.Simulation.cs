using SteelsCAM.CadCam.Shared.Core;
using System;

namespace SteelsCAM.CadCam.Shared.ShapeHelpers
{
    internal static partial class ShapeHelper
    {
        public static double GetConvertedSimulationKerf(double kerf, CommonEnums.EMeasurementUnit unit)
        {
            return unit == CommonEnums.EMeasurementUnit.MM ? kerf : Math.Round(kerf * 0.03937, 3);
        }
    }
}
