using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class BevelCuttingSequence
    {
        [CompilerGenerated]
        private KeyValuePair<BevelCuttingType, string> keyValuePair_0;

        [CompilerGenerated]
        private KeyValuePair<BevelCuttingType, string> keyValuePair_1;

        [CompilerGenerated]
        private KeyValuePair<BevelCuttingType, string> keyValuePair_2;

        public KeyValuePair<BevelCuttingType, string> First
        {
            [CompilerGenerated]
            get
            {
                return keyValuePair_0;
            }
            [CompilerGenerated]
            set
            {
                keyValuePair_0 = value;
            }
        }

        public KeyValuePair<BevelCuttingType, string> Second
        {
            [CompilerGenerated]
            get
            {
                return keyValuePair_1;
            }
            [CompilerGenerated]
            set
            {
                keyValuePair_1 = value;
            }
        }

        public KeyValuePair<BevelCuttingType, string> Third
        {
            [CompilerGenerated]
            get
            {
                return keyValuePair_2;
            }
            [CompilerGenerated]
            set
            {
                keyValuePair_2 = value;
            }
        }

        public BevelCuttingSequence(KeyValuePair<BevelCuttingType, string> keyValuePair_3, KeyValuePair<BevelCuttingType, string> keyValuePair_4, KeyValuePair<BevelCuttingType, string> keyValuePair_5)
        {
            First = keyValuePair_3;
            Second = keyValuePair_4;
            Third = keyValuePair_5;
        }
    }
}
