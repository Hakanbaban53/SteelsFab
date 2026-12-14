using System.Resources;
using SteelsCAM.Localization;

namespace SteelsCAM.CommonResources;

public sealed class CustomResourceManager
{
	private static readonly ResourceManager StatusBar = LocalizedText.ForSection(
		"StatusBar", new ResourceManager(typeof(StatusBarMessageContainer)));

	private CustomResourceManager()
	{
	}

	public static ResourceManager CResourceManager() => MessageContainer.ResourceManager;

	public static ResourceManager StatusBarMessagesResourceManager() => StatusBar;

	public static string GetStatusBarMessage(string key) => StatusBar.GetString(key);

	public static string GetUIMessage(string key) => CResourceManager().GetString(key);

	public static ResourceManager PDFResourceManager() => PDF.ResourceManager_0;

	public static string GetPDFUIMessage(string key) => PDFResourceManager().GetString(key);
}
