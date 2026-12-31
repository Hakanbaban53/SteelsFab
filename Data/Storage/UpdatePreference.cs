using System;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SteelsFab.Data.Storage
{
    /// <summary>Persists how the application looks for updates.</summary>
    /// <param name="AutoCheck">Whether updates are looked for in the background.</param>
    /// <param name="IncludePrerelease">Whether preview versions are offered.</param>
    /// <param name="SkippedVersion">The version the user does not want to be reminded of.</param>
    public sealed partial record UpdatePreference(bool AutoCheck = true, bool IncludePrerelease = false, string? SkippedVersion = null)
    {
        /// <summary>Reads the saved preference, or the defaults when there is none.</summary>
        public static UpdatePreference Read()
        {
            return Read(UserSettingsPaths.UpdatePreference);
        }

        internal static UpdatePreference Read(string path)
        {
            try
            {
                using FileStream stream = AtomicUserFile.OpenRead(path);
                return JsonSerializer.Deserialize(stream, UpdatePreferenceJsonContext.Default.UpdatePreference) ?? new UpdatePreference();
            }
            catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
            {
                return new UpdatePreference();
            }
            catch (Exception error) when (error is IOException or SecurityException or UnauthorizedAccessException or JsonException)
            {
                Trace.TraceWarning($"Unable to read the update preference: {error.Message}");
                return new UpdatePreference();
            }
        }

        /// <summary>Saves the preference in the active profile.</summary>
        public void Save()
        {
            Save(UserSettingsPaths.UpdatePreference);
        }

        internal void Save(string path)
        {
            AtomicUserFile.Update(path, () => AtomicUserFile.Replace(path, stream => JsonSerializer.Serialize(stream, this, UpdatePreferenceJsonContext.Default.UpdatePreference)));
        }
        [JsonSerializable(typeof(UpdatePreference))]
        private sealed partial class UpdatePreferenceJsonContext : JsonSerializerContext;
    }
}
