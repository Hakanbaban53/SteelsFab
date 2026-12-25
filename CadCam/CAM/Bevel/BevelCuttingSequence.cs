using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsFab.CadCam.CAM.Bevel
{
    internal class BevelCuttingSequence(KeyValuePair<BevelCuttingType, string> keyValuePair3, KeyValuePair<BevelCuttingType, string> keyValuePair4, KeyValuePair<BevelCuttingType, string> keyValuePair5)
    {
        [field: CompilerGenerated]
        public KeyValuePair<BevelCuttingType, string> First
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = keyValuePair3;

        [field: CompilerGenerated]
        public KeyValuePair<BevelCuttingType, string> Second
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = keyValuePair4;

        [field: CompilerGenerated]
        public KeyValuePair<BevelCuttingType, string> Third
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = keyValuePair5;
    }
}
