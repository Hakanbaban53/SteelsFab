using System;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public static partial class ShapeHelper
    {
        public static double GetConvertedSimulationKerf(double kerf, CommonEnums.eMeasurementUnit unit)
        {
            return unit == CommonEnums.eMeasurementUnit.MM ? kerf : Math.Round(kerf * 0.03937, 3);
        }
    }
}
