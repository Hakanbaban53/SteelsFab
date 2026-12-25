using SteelsFab.Localization;

namespace SteelsFab.CommonResources.Properties
{
    /// <summary>Provides the legacy drawing strings that are accessed by name in code.</summary>
    public static class LegacyDrawingText
    {
        /// <summary>Gets the file extension used by pipe drawings.</summary>
        public static string PipeFileExtension => LocalizedText.GetRequired("LegacyMessages.PIPE_FILE_EXT");

        /// <summary>Gets the note shown with drawing scaling options.</summary>
        public static string ScalingNote => LocalizedText.GetRequired("LegacyMessages.SCALLING_NOTE");

        /// <summary>Gets the validation message for a polygon side count.</summary>
        public static string InvalidSideCount => LocalizedText.GetRequired("LegacyMessages.SIDES_VALUE_MESSAGE");
    }
}
