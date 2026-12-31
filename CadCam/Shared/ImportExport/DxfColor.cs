
namespace SteelsFab.CadCam.Shared.ImportExport
{
    internal readonly record struct DxfColor(
        short Index,
        int? Rgb = null)
    {
        internal const short ByBlock = 0;
        internal const short ByLayer = 256;
        internal const short DefaultIndex = 7;
    }
}
