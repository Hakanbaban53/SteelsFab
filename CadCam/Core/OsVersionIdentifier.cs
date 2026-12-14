using System;

namespace SteelsCAM;

public class OsVersionIdentifier
{
	public enum OsVersion
	{
		Unknown,
		Windows95,
		Windows98,
		Windows98SE,
		WindowsMe,
		WindowsNT,
		Windows2000,
		WindowsXp,
		WindowsVista,
		Windows7,
		Windows8
	}

	public static OsVersion GetCurrentOsVersion()
	{
		OperatingSystem oSVersion = Environment.OSVersion;
		Version version = oSVersion.Version;
		if (oSVersion.Platform == PlatformID.Win32Windows)
		{
			switch (version.Minor)
			{
			case 90:
				return OsVersion.WindowsMe;
			case 10:
				if (version.Revision.ToString() == "2222A")
				{
					return OsVersion.Windows98SE;
				}
				return OsVersion.Windows98;
			case 0:
				return OsVersion.Windows95;
			}
		}
		else if (oSVersion.Platform == PlatformID.Win32NT)
		{
			switch (version.Major)
			{
			case 3:
			case 4:
				return OsVersion.WindowsNT;
			case 5:
				if (version.Minor == 0)
				{
					return OsVersion.Windows2000;
				}
				return OsVersion.WindowsXp;
			case 6:
				if (version.Minor == 0)
				{
					return OsVersion.WindowsVista;
				}
				if (version.Minor == 1)
				{
					return OsVersion.Windows7;
				}
				return OsVersion.Windows8;
			}
		}
		return OsVersion.Unknown;
	}
}
