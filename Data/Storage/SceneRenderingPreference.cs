using System;
using System.Diagnostics;
using System.IO;
using System.Security;

namespace SteelsFab.Data.Storage
{
    /// <summary>Specifies which rendering backend is preferred for interactive 3D views.</summary>
    public enum SceneRenderingMode
    {
        /// <summary>Selects a compatible rendering backend automatically.</summary>
        Automatic,
        /// <summary>Prefers the hardware OpenGL backend.</summary>
        Gpu,
        /// <summary>Uses the CPU renderer.</summary>
        Cpu
    }

    /// <summary>Persists the preferred interactive 3D rendering backend.</summary>
    public static class SceneRenderingPreference
    {
        /// <summary>Reads the stored renderer or selects automatic mode if no preference is available.</summary>
        public static SceneRenderingMode Read()
        {
            return Read(UserSettingsPaths.SceneRenderingPreference);
        }

        internal static SceneRenderingMode Read(string path)
        {
            try
            {
                using StreamReader reader = new(AtomicUserFile.OpenRead(path));
                return reader.ReadToEnd().Trim() switch
                {
                    nameof(SceneRenderingMode.Gpu) => SceneRenderingMode.Gpu,
                    nameof(SceneRenderingMode.Cpu) => SceneRenderingMode.Cpu,
                    _ => SceneRenderingMode.Automatic
                };
            }
            catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
            {
                return SceneRenderingMode.Automatic;
            }
            catch (Exception error) when (error is IOException or SecurityException or UnauthorizedAccessException)
            {
                Trace.TraceWarning($"Unable to read the 3D rendering preference: {error.Message}");
                return SceneRenderingMode.Automatic;
            }
        }

        /// <summary>Saves the preferred rendering backend in the active profile.</summary>
        public static void Save(SceneRenderingMode mode)
        {
            Save(UserSettingsPaths.SceneRenderingPreference, mode);
        }

        internal static void Save(string path, SceneRenderingMode mode)
        {
            AtomicUserFile.Update(path, () => AtomicUserFile.Replace(path, stream =>
            {
                using StreamWriter writer = new(stream, leaveOpen: true);
                writer.WriteLine(mode);
            }));
        }
    }
}
