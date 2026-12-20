using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class QuadrantLocation
    {
        [field: CompilerGenerated]
        public string Key
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public int Row
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        [field: CompilerGenerated]
        public int Column
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        }

        public QuadrantLocation(int int2, int int3)
        {
            Row = int2;
            Column = int3;
            Key = method_0(int2, int3);
        }

        private static string method_0(int int_2, int int_3)
        {
            return int_2 >= 0 && int_3 >= 0 ? $"{int_2}-{int_3}" : string.Empty;
        }
    }
}
