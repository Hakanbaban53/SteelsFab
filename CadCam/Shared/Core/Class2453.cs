using System.IO;
using System.Threading;
using SteelsCAM.CadCam;

internal class Class2453
{
    public static Interface0 smethod_0(string string_0)
    {
        return Path.GetExtension(string_0).ToLowerInvariant() switch
        {
            ".dxf" => new DXFImportExportExtended(),
            ".mpg" => new ESSIImportExport(),
            ".nc" or ".cam" or ".gcode" => new GCodeImport(),
            _ => new CCAImportExport()
        };
    }

    public static Interface0 smethod_1(string string_0, CancellationToken cancellationToken_0)
    {
        Interface0 @interface = smethod_0(string_0);
        @interface.CancellationToken_0 = cancellationToken_0;
        return @interface;
    }
}
