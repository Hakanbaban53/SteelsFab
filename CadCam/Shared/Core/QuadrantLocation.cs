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

        public QuadrantLocation(int int_2, int int_3)
        {
            Row = int_2;
            Column = int_3;
            Key = method_0(int_2, int_3);
        }

        private string method_0(int int_2, int int_3)
        {
            return int_2 >= 0 && int_3 >= 0 ? $"{int_2}-{int_3}" : string.Empty;
        }
    }
}
