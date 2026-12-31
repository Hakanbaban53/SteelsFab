using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.Data;
using SteelsFab.Data.Storage;
using System;
using System.IO;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class SerializationHelper
    {
        public static bool JsonSerialize<T>(T value, string filePath)
        {
            try
            {
                AtomicUserFile.Replace(filePath, stream => DrawingJson.Serialize(stream, value));
                return true;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return false;
            }
        }

        public static T? JsonDeserialize<T>(string filePath, FileMode fileMode = FileMode.Open,
            FileAccess fileAccess = FileAccess.Read, FileShare fileShare = FileShare.Read)
        {
            try
            {
                using FileStream stream = File.Open(filePath, fileMode, fileAccess, fileShare);
                return DrawingJson.Deserialize<T>(stream);
            }
            catch (InvalidDataException)
            {
                // Invalid or obsolete files must reach the application's error UI, never look empty.
                throw;
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
                return default;
            }
        }
    }
}
