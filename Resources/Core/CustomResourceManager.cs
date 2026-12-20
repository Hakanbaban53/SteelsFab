using System.Resources;
using SteelsCAM.Localization;

namespace SteelsCAM.CommonResources
{
    public sealed class CustomResourceManager
    {
        private static readonly ResourceManager StatusBar = LocalizedText.ForSection(
            "StatusBar", new ResourceManager(typeof(StatusBarMessageContainer)));

        private CustomResourceManager()
        {
        }

        public static ResourceManager CResourceManager()
        {
            return MessageContainer.ResourceManager;
        }

        public static ResourceManager StatusBarMessagesResourceManager()
        {
            return StatusBar;
        }

        public static string GetUIMessage(string key)
        {
            return CResourceManager().GetString(key);
        }

        public static ResourceManager PDFResourceManager()
        {
            return PDF.ResourceManager_0;
        }
    }
}
