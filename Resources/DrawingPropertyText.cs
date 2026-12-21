using System.Resources;
using SteelsCAM.Localization;

namespace SteelsCAM.CommonResources
{
    /// <summary>Provides translated names and descriptions for drawing properties.</summary>
    public static class DrawingPropertyText
    {
        /// <summary>Gets the manager used by localized drawing property attributes.</summary>
        public static ResourceManager ResourceManager { get; } = LocalizedText.ForSection("Properties");
    }
}
