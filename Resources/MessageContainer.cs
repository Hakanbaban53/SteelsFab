using System.Resources;
using SteelsFab.Localization;

namespace SteelsFab.CommonResources
{
    /// <summary>Provides messages used by drawing and machining commands.</summary>
    public static class MessageContainer
    {
        /// <summary>Gets the manager for translated messages and the embedded message assets.</summary>
        public static ResourceManager ResourceManager { get; } = LocalizedText.ForSection("Messages",
            new ResourceManager(typeof(MessageContainer)));
    }
}
