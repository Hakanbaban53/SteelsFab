using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public static class ShellIconCache
{
	private const uint Icon = 0x100;
	private const uint SmallIcon = 0x1;
	private const uint UseFileAttributes = 0x10;
	private const uint Pidl = 0x8;
	private const uint NormalFile = 0x80;

	private static readonly ConcurrentDictionary<ShellIconType, ImageSource> StockIcons = new();
	private static readonly ConcurrentDictionary<string, ImageSource> FileTypeIcons = new(StringComparer.OrdinalIgnoreCase);

	public static ImageSource GetIconImageSource(ShellIconType type) => StockIcons.GetOrAdd(type, LoadStockIcon);

	internal static ImageSource GetFileTypeIcon(string extension)
	{
		if (string.IsNullOrEmpty(extension))
		{
			return GetIconImageSource(ShellIconType.Unknown);
		}

		return FileTypeIcons.GetOrAdd(extension, suffix =>
			GetPathIcon("file" + suffix, NormalFile, Icon | SmallIcon | UseFileAttributes)
			?? GetIconImageSource(ShellIconType.Unknown));
	}

	internal static ImageSource GetDriveIcon(string path) => GetPathIcon(path, 0, Icon | SmallIcon)
		?? GetIconImageSource(ShellIconType.MyComputer);

	private static ImageSource LoadStockIcon(ShellIconType type)
	{
		// Use the Shell namespace for special folders so its current icons and overlays are used.
		string location = type switch
		{
			ShellIconType.Desktop => "shell:Desktop",
			ShellIconType.MyComputer => "shell:MyComputerFolder",
			ShellIconType.MyDocuments => "shell:Personal",
			ShellIconType.ControlPanel => "shell:ControlPanelFolder",
			ShellIconType.Fonts => "shell:Fonts",
			ShellIconType.Libraries => "shell:Libraries",
			ShellIconType.NetworkConnections => "shell:ConnectionsFolder",
			ShellIconType.ProgramsFolder => "shell:Programs",
			ShellIconType.ScheduledTasks => "shell:Administrative Tools",
			ShellIconType.StartMenuFolder => "shell:Start Menu",
			_ => null
		};
		if (location != null && SHParseDisplayName(location, IntPtr.Zero, out IntPtr item, 0, out _) == 0)
		{
			try
			{
				if (SHGetFileInfo(item, 0, out var info, (uint)Marshal.SizeOf<FileInfo>(), Icon | SmallIcon | Pidl) != IntPtr.Zero)
				{
					return ReadIcon(info.Handle);
				}
			}
			finally
			{
				Marshal.FreeCoTaskMem(item);
			}
		}

		int stockId = type switch
		{
			ShellIconType.Unknown => 0, // SIID_DOCNOASSOC
			ShellIconType.MyComputer or ShellIconType.Desktop => 94, // SIID_DESKTOPPC
			ShellIconType.MicrosoftNetwork or ShellIconType.MyNetworkPlaces or ShellIconType.NetworkConnections => 17, // SIID_MYNETWORK
			ShellIconType.NetworkComputers => 15, // SIID_SERVER
			ShellIconType.PrintersAndFaxes => 16, // SIID_PRINTER
			ShellIconType.RecycleBin => 31, // SIID_RECYCLER
			_ => 3 // SIID_FOLDER
		};
		var stock = new StockInfo { Size = (uint)Marshal.SizeOf<StockInfo>() };
		return SHGetStockIconInfo(stockId, Icon | SmallIcon, ref stock) == 0 ? ReadIcon(stock.Handle) : null;
	}

	private static ImageSource GetPathIcon(string path, uint attributes, uint flags)
	{
		return SHGetFileInfo(path, attributes, out var info, (uint)Marshal.SizeOf<FileInfo>(), flags) == IntPtr.Zero
			? null : ReadIcon(info.Handle);
	}

	private static ImageSource ReadIcon(IntPtr handle)
	{
		if (handle == IntPtr.Zero)
		{
			return null;
		}

		try
		{
			var icon = Imaging.CreateBitmapSourceFromHIcon(handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
			icon.Freeze();
			return icon;
		}
		finally
		{
			DestroyIcon(handle);
		}
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct StockInfo
	{
		public uint Size;
		public IntPtr Handle;
		public int SystemImageIndex;
		public int IconIndex;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string Path;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct FileInfo
	{
		public IntPtr Handle;
		public int IconIndex;
		public uint Attributes;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)] public string DisplayName;
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)] public string TypeName;
	}

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern int SHParseDisplayName(string name, IntPtr context, out IntPtr item, uint mask, out uint attributes);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode)]
	private static extern IntPtr SHGetFileInfo(string path, uint attributes, out FileInfo info, uint size, uint flags);

	[DllImport("shell32.dll", EntryPoint = "SHGetFileInfoW")]
	private static extern IntPtr SHGetFileInfo(IntPtr item, uint attributes, out FileInfo info, uint size, uint flags);

	[DllImport("shell32.dll")]
	private static extern int SHGetStockIconInfo(int id, uint flags, ref StockInfo info);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DestroyIcon(IntPtr icon);
}
