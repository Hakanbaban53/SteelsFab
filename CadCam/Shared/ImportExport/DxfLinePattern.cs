
namespace SteelsFab.CadCam.Shared.ImportExport
{
    internal sealed class DxfLinePattern
    {
        private DxfLinePattern()
        {
        }

        internal DxfLinePattern(string name, double[] segments)
        {
            Name = name;
            Segments = segments;
        }

        internal string Name { get; private set; } = string.Empty;

        internal double[] Segments { get; private set; } = [];

        internal const string ByLayer = "BYLAYER";
        internal const string ByBlock = "BYBLOCK";
        internal const string Continuous = "CONTINUOUS";
    }
}
