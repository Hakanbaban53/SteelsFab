using System;
using System.Diagnostics;
using System.IO;
using System.Security;

namespace SteelsCAM.Data.Storage
{
    public enum SceneRenderingMode
    {
        Automatic,
        Gpu,
        Cpu
    }

    public static class SceneRenderingPreference
    {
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
