using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class BevelCuttingSequence
    {
        [field: CompilerGenerated]
        public KeyValuePair<BevelCuttingType, string> First
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public KeyValuePair<BevelCuttingType, string> Second
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public KeyValuePair<BevelCuttingType, string> Third
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public BevelCuttingSequence(KeyValuePair<BevelCuttingType, string> keyValuePair_3, KeyValuePair<BevelCuttingType, string> keyValuePair_4, KeyValuePair<BevelCuttingType, string> keyValuePair_5)
        {
            First = keyValuePair_3;
            Second = keyValuePair_4;
            Third = keyValuePair_5;
        }
    }
}
