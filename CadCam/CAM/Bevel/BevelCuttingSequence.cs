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

        public BevelCuttingSequence(KeyValuePair<BevelCuttingType, string> keyValuePair3, KeyValuePair<BevelCuttingType, string> keyValuePair4, KeyValuePair<BevelCuttingType, string> keyValuePair5)
        {
            First = keyValuePair3;
            Second = keyValuePair4;
            Third = keyValuePair5;
        }
    }
}
