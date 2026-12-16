using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using SteelsCAM.CadCam;
using SteelsCAM.CommonResources.Properties;

internal class Class2453
{
	public static Interface0 smethod_0(string string_0)
	{
		string extension = Path.GetExtension(string_0);
		string pattern = $"{Resources.ESSI_FILE_EXT}|{Resources.NC_FILE_EXT}";
		Interface0 @interface;
		if (Regex.IsMatch(extension, Resources.DXF_FILE_EXT, RegexOptions.IgnoreCase))
		{
			@interface = new DXFImportExportExtended();
		}
		else
		{
			@interface = ((!Regex.IsMatch(extension, pattern, RegexOptions.IgnoreCase)) ? ((Interface0)new CCAImportExport()) : ((Interface0)new ESSIImportExport()));
		}
		if (@interface == null)
		{
			throw new Exception("FileExtensionFactory: Invalid File Request. Please add File in Extension Factory.");
		}
		return @interface;
	}

	public static Interface0 smethod_1(string string_0, CancellationToken cancellationToken_0)
	{
		Interface0 @interface = smethod_0(string_0);
		@interface.CancellationToken_0 = cancellationToken_0;
		return @interface;
	}
}
