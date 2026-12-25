namespace SteelsFab.CadCam.Shared.Core
{
    internal class QuadrantLocation(int int2, int int3)
    {
        public string Key { get; private set; } = Method0(int2, int3);

        public int Row { get; private set; } = int2;

        public int Column { get; private set; } = int3;

        private static string Method0(int int_2, int int_3)
        {
            return int_2 >= 0 && int_3 >= 0 ? $"{int_2}-{int_3}" : string.Empty;
        }
    }
}
