namespace SteelsFab.CadCam.Shared.Core
{
    internal class QuadrantLocation(int row, int column)
    {
        public string Key { get; private set; } = CreateKey(row, column);

        public int Row { get; private set; } = row;

        public int Column { get; private set; } = column;

        private static string CreateKey(int row, int column)
        {
            return row >= 0 && column >= 0 ? $"{row}-{column}" : string.Empty;
        }
    }
}
