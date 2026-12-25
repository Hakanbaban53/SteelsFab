using SteelsFab.CadCam.Shared.Core;
using System.IO;
using System.Threading;
using SteelsFab.CadCam.CAM.ImportExport;

internal class DrawingFileFormats
{
    public static IDrawingFileFormat Smethod_0(string string_0)
    {
        return Path.GetExtension(string_0).ToUpperInvariant() switch
        {
            ".DXF" => new DXFImportExportExtended(),
            ".MPG" => new ESSIImportExport(),
            ".NC" or ".CAM" or ".GCODE" => new GCodeImport(),
            _ => new CCAImportExport()
        };
    }

    public static IDrawingFileFormat Smethod1(string string_0, CancellationToken cancellationToken_0)
    {
        IDrawingFileFormat @interface = Smethod_0(string_0);
        @interface.CancellationToken_0 = cancellationToken_0;
        return @interface;
    }
}
