using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class QuadrantLocation
    {
        [CompilerGenerated]
        private string string_1;

        [CompilerGenerated]
        private int int_0;

        [CompilerGenerated]
        private int int_1;

        public string Key
        {
            [CompilerGenerated]
            get
            {
                return string_1;
            }
            [CompilerGenerated]
            private set
            {
                string_1 = value;
            }
        }

        public int Row
        {
            [CompilerGenerated]
            get
            {
                return int_0;
            }
            [CompilerGenerated]
            private set
            {
                int_0 = value;
            }
        }

        public int Column
        {
            [CompilerGenerated]
            get
            {
                return int_1;
            }
            [CompilerGenerated]
            private set
            {
                int_1 = value;
            }
        }

        public QuadrantLocation(int int_2, int int_3)
        {
            Row = int_2;
            Column = int_3;
            Key = method_0(int_2, int_3);
        }

        private string method_0(int int_2, int int_3)
        {
            if (int_2 >= 0 && int_3 >= 0)
            {
                return $"{int_2}-{int_3}";
            }
            return string.Empty;
        }

        private void method_1(int int_2, int int_3, int int_4, int int_5, List<string> list_0)
        {
            if (int_2 >= 0 && int_3 >= 0 && int_2 < int_4 && int_3 < int_5)
            {
                list_0.Add($"{int_2}-{int_3}");
            }
        }
    }
}
