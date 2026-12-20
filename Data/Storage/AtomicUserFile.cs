using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Text.Json;

namespace SteelsCAM.Data.Storage
{
    public static class AtomicUserFile
    {
        public static void Update(string path, Action update)
        {
            string normalized = Path.GetFullPath(path);
            if (Path.DirectorySeparatorChar == '\\')
            {
                normalized = normalized.ToUpperInvariant();
            }

            using SHA256 hash = SHA256.Create();
            string mutexName = ProductIdentity.ProfileName + ".UserFile." + BitConverter.ToString(
                hash.ComputeHash(Encoding.UTF8.GetBytes(normalized))).Replace("-", "");
            using Mutex mutex = new(false, mutexName);
            try
            {
                if (!mutex.WaitOne(TimeSpan.FromSeconds(10)))
                {
                    throw new IOException($"Timed out waiting to update '{path}'.");
                }
            }
            catch (AbandonedMutexException)
            {
                // Ownership passes to this process. The destination still contains the last complete save.
            }

            try
            {
                update();
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }

        public static FileStream OpenRead(string path) =>
            new(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);

        public static void Replace(string path, Action<Stream> write)
        {
            string directory = Path.GetDirectoryName(Path.GetFullPath(path));
            Directory.CreateDirectory(directory);
            string temporary = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (FileStream output = new(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    write(output);
                    output.Flush(flushToDisk: true);
                }

                if (File.Exists(path))
                {
                    File.Replace(temporary, path, null);
                }
                else
                {
                    File.Move(temporary, path);
                }
            }
            finally
            {
                if (File.Exists(temporary))
                {
                    File.Delete(temporary);
                }
            }
        }
    }

    public static class UserSettingsSchema
    {
        public static JsonElement ReadCurrentDocument(Stream input, int currentVersion)
        {
            using JsonDocument document = JsonDocument.Parse(input);
            return Upgrade(document.RootElement.Clone(), currentVersion);
        }

        private static JsonElement Upgrade(JsonElement document, int currentVersion)
        {
            if (document.ValueKind != JsonValueKind.Object ||
                !document.TryGetProperty("Version", out JsonElement entry) ||
                entry.ValueKind != JsonValueKind.Number || !entry.TryGetInt32(out int version))
            {
                throw new InvalidDataException("Settings must declare an integer Version.");
            }
            // Future settings format upgrades belong here before the data is interpreted.
            if (version != currentVersion)
            {
                throw new InvalidDataException($"Unsupported settings version {version}.");
            }

            return document;
        }

        public static void RequireObject(JsonElement document, string property)
        {
            if (!document.TryGetProperty(property, out JsonElement value) || value.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException($"Settings must contain a {property} object.");
            }
        }
    }
}
