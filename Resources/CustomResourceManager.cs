using System.Globalization;
using System.Resources;
using SteelsFab.Localization;

namespace SteelsFab.CommonResources
{
    /// <summary>Provides the message, status bar, and report resource managers.</summary>
    public static class CustomResourceManager
    {
        private static readonly ResourceManager StatusBar = LocalizedText.ForSection("StatusBar",
            new ResourceManager("SteelsFab.CommonResources.StatusBarMessageContainer", typeof(CustomResourceManager).Assembly));

        private static readonly ResourceManager Pdf = LocalizedText.ForSection("Pdf");

        /// <summary>Gets the manager for drawing and command messages.</summary>
        public static ResourceManager CResourceManager()
        {
            return MessageContainer.ResourceManager;
        }

        /// <summary>Gets the manager for status-bar messages.</summary>
        public static ResourceManager StatusBarMessagesResourceManager()
        {
            return StatusBar;
        }

        /// <summary>Looks up a drawing or command message in the current UI culture.</summary>
        public static string? GetUIMessage(string key)
        {
            return CResourceManager().GetString(key, CultureInfo.CurrentUICulture);
        }

        /// <summary>Gets the manager for report messages.</summary>
        public static ResourceManager PDFResourceManager()
        {
            return Pdf;
        }
    }
}
