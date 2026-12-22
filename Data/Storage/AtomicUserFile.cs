using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Text.Json;

namespace SteelsCAM.Data.Storage
{
    /// <summary>Serializes updates to a profile file and publishes complete replacements.</summary>
    public static class AtomicUserFile
    {
        /// <summary>Runs an update while holding the cross-process mutex for the given file.</summary>
        public static void Update(string path, Action update)
        {
            ArgumentNullException.ThrowIfNull(update);

            string normalized = Path.GetFullPath(path);
            if (Path.DirectorySeparatorChar == '\\')
            {
                normalized = normalized.ToUpperInvariant();
            }
            string mutexName = ProductIdentity.ProfileName + ".UserFile." + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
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

        /// <summary>Opens a read stream that allows the file to be replaced by another process.</summary>
        public static FileStream OpenRead(string path)
        {
            return new(path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
        }

        /// <summary>Writes a staged file and atomically replaces the destination after flushing it.</summary>
        public static void Replace(string path, Action<Stream> write)
        {
            Replace(path, FileAccess.Write, write);
        }

        /// <summary>Writes a staged file with the requested stream access and publishes it after a successful write.</summary>
        public static void Replace(string path, FileAccess access, Action<Stream> write)
        {
            ArgumentNullException.ThrowIfNull(write);
            if (access is not (FileAccess.Write or FileAccess.ReadWrite))
            {
                throw new ArgumentOutOfRangeException(nameof(access));
            }

            string directory = Path.GetDirectoryName(Path.GetFullPath(path))
                ?? throw new ArgumentException("A file path is required.", nameof(path));
            _ = Directory.CreateDirectory(directory);
            string temporary = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (FileStream output = new(temporary, FileMode.CreateNew, access, FileShare.None))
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

    /// <summary>Validates the versioned structure of a user settings document.</summary>
    public static class UserSettingsSchema
    {
        /// <summary>Reads the JSON settings object and verifies its version.</summary>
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
            return version != currentVersion ? throw new InvalidDataException($"Unsupported settings version {version}.") : document;
        }

        /// <summary>Checks that the requested settings property contains a JSON object.</summary>
        public static void RequireObject(JsonElement document, string property)
        {
            if (!document.TryGetProperty(property, out JsonElement value) || value.ValueKind != JsonValueKind.Object)
            {
                throw new InvalidDataException($"Settings must contain a {property} object.");
            }
        }
    }
}
