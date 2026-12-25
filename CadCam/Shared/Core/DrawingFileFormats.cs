using SteelsFab.CadCam.Shared.Core;
using System.IO;
using System.Threading;
using SteelsFab.CadCam.CAM.ImportExport;

internal class DrawingFileFormats
{
    public static IDrawingFileFormat ForPath(string path)
    {
        return Path.GetExtension(path).ToUpperInvariant() switch
        {
            ".DXF" => new DxfImportExport(),
            ".MPG" => new ESSIImportExport(),
            ".NC" or ".CAM" or ".GCODE" => new GCodeImport(),
            _ => new CCAImportExport()
        };
    }

    public static IDrawingFileFormat ForCancellableUse(string path, CancellationToken cancellationToken)
    {
        IDrawingFileFormat format = ForPath(path);
        format.CancellationToken = cancellationToken;
        return format;
    }
}
