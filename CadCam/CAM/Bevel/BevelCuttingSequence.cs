using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Bevel
{
    internal class BevelCuttingSequence(KeyValuePair<BevelCuttingType, string> keyValuePair3, KeyValuePair<BevelCuttingType, string> keyValuePair4, KeyValuePair<BevelCuttingType, string> keyValuePair5)
    {
        public KeyValuePair<BevelCuttingType, string> First { get; set; } = keyValuePair3;

        public KeyValuePair<BevelCuttingType, string> Second { get; set; } = keyValuePair4;

        public KeyValuePair<BevelCuttingType, string> Third { get; set; } = keyValuePair5;
    }
}
