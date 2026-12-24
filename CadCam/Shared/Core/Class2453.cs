using SteelsCAM.CadCam.Shared.Core;
using System.IO;
using System.Threading;
using SteelsCAM.CadCam.CAM.ImportExport;

internal class Class2453
{
    public static IInterface0 Smethod_0(string string_0)
    {
        return Path.GetExtension(string_0).ToUpperInvariant() switch
        {
            ".DXF" => new DXFImportExportExtended(),
            ".MPG" => new ESSIImportExport(),
            ".NC" or ".CAM" or ".GCODE" => new GCodeImport(),
            _ => new CCAImportExport()
        };
    }

    public static IInterface0 Smethod1(string string_0, CancellationToken cancellationToken_0)
    {
        IInterface0 @interface = Smethod_0(string_0);
        @interface.CancellationToken_0 = cancellationToken_0;
        return @interface;
    }
}
