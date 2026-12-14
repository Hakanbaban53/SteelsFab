using Microsoft.Win32;

namespace SteelsCAM.CadCam;

public class RegistryUtil
{
	public static void SetPathRegistry(string string_0)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE", writable: true);
		RegistryKey registryKey2 = registryKey.CreateSubKey("ADDCAMShape");
		registryKey2.SetValue("FilePath", string_0);
	}

	public static string GetPathRegistry()
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE", writable: false);
		RegistryKey registryKey2 = registryKey.OpenSubKey("ADDCAMShape");
		string result = string.Empty;
		if (registryKey2 != null)
		{
			result = (string)registryKey2.GetValue("FilePath");
		}
		return result;
	}
}
