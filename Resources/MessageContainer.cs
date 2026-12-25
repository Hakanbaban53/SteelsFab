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

        /// <summary>Gets the prompt asking whether to continue after an offset fails.</summary>
        public static string ContinueAfterOffsetFailure =>
            LocalizedText.GetRequired("Messages.Offset_Failed_Should_Continue_Processing");

        /// <summary>Gets the heading for an offset failure warning.</summary>
        public static string OffsetFailureWarning => LocalizedText.GetRequired("Messages.Offset_Failure_Warning");
    }
}
