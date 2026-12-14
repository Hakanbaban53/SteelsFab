using System.IO;
using System.Windows.Shell;

namespace SteelsCAM.CadCam;

public class MostRecentlyUsedList
{
	public static void AddToRecentCategory(string string_0)
	{
		if (File.Exists(string_0) && smethod_0(Path.GetExtension(string_0)))
		{
			JumpList.AddToRecentCategory(string_0);
		}
	}

	private static bool smethod_0(string string_0)
	{
		return string_0.ToLowerInvariant() != ".nest";
	}

}
