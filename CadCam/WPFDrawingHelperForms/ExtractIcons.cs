using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public static class ExtractIcons
{
	private static readonly Dictionary<string, ShellIconType> icons = CreateShellMap();

	private static Dictionary<string, ShellIconType> CreateShellMap()
	{
		var icons = new Dictionary<string, ShellIconType>(StringComparer.OrdinalIgnoreCase);
		icons.Add("::{21ec2o2o-3aea-1o69-a2dd-08002b30309d}", ShellIconType.ControlPanel);
		icons.Add("::{26ee0668-a00a-44d7-9371-beb064c98683}", ShellIconType.ControlPanel);
		icons.Add("::{d20ea4e1-3957-11d2-a40b-0c5020524152}", ShellIconType.Fonts);
		icons.Add("::{00028b00-0000-0000-c000-000000000046}", ShellIconType.MicrosoftNetwork);
		icons.Add("::{20d04fe0-3aea-1069-a2d8-08002b30309d}", ShellIconType.MyComputer);
		icons.Add("::{450d8fba-ad25-11d0-98a8-0800361b1103}", ShellIconType.MyDocuments);
		icons.Add("::{208d2c60-3aea-1069-a2d7-08002b30309d}", ShellIconType.MyNetworkPlaces);
		icons.Add("::{f02c1a0d-be21-4350-88b0-7367fc96ef3c}", ShellIconType.MyNetworkPlaces);
		icons.Add("::{1f4de370-d627-11d1-ba4f-00a0c91eedba}", ShellIconType.NetworkComputers);
		icons.Add("::{7007acc7-3202-11d1-aad2-00805fc1270e}", ShellIconType.NetworkConnections);
		icons.Add("::{2227a280-3aea-1069-a2de-08002b30309d}", ShellIconType.PrintersAndFaxes);
		icons.Add("::{7be9d83c-a729-4d97-b5a7-1b7313c39e0a}", ShellIconType.ProgramsFolder);
		icons.Add("::{645ff040-5081-101b-9f08-00aa002f954e}", ShellIconType.RecycleBin);
		icons.Add("::{e211b736-43fd-11d1-9efb-0000f8757fcd}", ShellIconType.ScannersAndCameras);
		icons.Add("::{d6277990-4c6a-11cf-8d87-00aa0060f5bf}", ShellIconType.ScheduledTasks);
		icons.Add("::{48e7caab-b918-4e58-a94d-505519c795dc}", ShellIconType.StartMenuFolder);
		icons.Add("::{031e4825-7b94-4dc3-b131-e946b44c8dd5}", ShellIconType.Libraries);
		return icons;
	}

	public static ImageSource GetIconImageSource(string path, bool isLink, bool checkDirectory)
	{
		if (string.IsNullOrEmpty(path))
		{
			return GetUnknownIconImageSource();
		}
		if (icons.TryGetValue(path, out var type))
		{
			return ShellIconCache.GetIconImageSource(type);
		}
		if (Utils.IsNetworkPath(path))
		{
			return ShellIconCache.GetIconImageSource(ShellIconType.MyNetworkPlaces);
		}
		if (!isLink && checkDirectory && Utils.IsDirectoryExists(path))
		{
			if (string.Equals(path.TrimEnd('\\'), Path.GetPathRoot(path)?.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
			{
				return ShellIconCache.GetDriveIcon(path);
			}
			return ShellIconCache.GetIconImageSource(ShellIconType.Folder);
		}

		return isLink ? ShellIconCache.GetIconImageSource(ShellIconType.Folder) : GetUnknownIconImageSource();
	}

	public static ImageSource GetDesktopIconImageSource() => ShellIconCache.GetIconImageSource(ShellIconType.Desktop);

	public static ImageSource GetUnknownIconImageSource() => ShellIconCache.GetIconImageSource(ShellIconType.Unknown);
}
