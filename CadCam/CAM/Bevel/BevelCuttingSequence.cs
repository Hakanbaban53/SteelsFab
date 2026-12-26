using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Bevel
{
    internal class BevelCuttingSequence(KeyValuePair<BevelCuttingType, string> keyValuePair, KeyValuePair<BevelCuttingType, string> otherKeyValuePair, KeyValuePair<BevelCuttingType, string> secondKeyValuePair)
    {
        public KeyValuePair<BevelCuttingType, string> First { get; set; } = keyValuePair;

        public KeyValuePair<BevelCuttingType, string> Second { get; set; } = otherKeyValuePair;

        public KeyValuePair<BevelCuttingType, string> Third { get; set; } = secondKeyValuePair;
    }
}
