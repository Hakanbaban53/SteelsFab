using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam
{
    public class QuadrantLocation(int int2, int int3)
    {
        [field: CompilerGenerated]
        public string Key
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        } = method_0(int2, int3);

        [field: CompilerGenerated]
        public int Row
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        } = int2;

        [field: CompilerGenerated]
        public int Column
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            private set;
        } = int3;

        private static string method_0(int int_2, int int_3)
        {
            return int_2 >= 0 && int_3 >= 0 ? $"{int_2}-{int_3}" : string.Empty;
        }
    }
}
