using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace SteelsCAM.CadCam.Shared.Compat
{
    // DotNetZip (Ionic.Zip) yerine System.IO.Compression üzerinde ince bir katman. DotNetZip terk edildi ve 1.16.0'da bile
    // bilinen yüksek şiddetli açık (zip-slip, GHSA-xhg6-9j5j-w4vf) var; Linux'ta da çalışır.
    // Yalnızca kod ağacında kullanılan yüzey: ZipFile(), ZipFile(yol), AddFile, AddFiles, Save, ExtractAll(OverwriteSilently), Dispose.
    internal enum ExtractExistingFileAction
    {
        OverwriteSilently,
        DoNotOverwrite,
        Throw
    }

    internal sealed class ZipFile : IDisposable
    {
        private readonly string? _existingPath;

        private readonly List<KeyValuePair<string, string>> _toAdd = [];

        private readonly List<KeyValuePair<string, byte[]>> _inMemory = [];

        public ZipFile()
        {
        }

        public ZipFile(string fileName)
        {
            _existingPath = fileName;
        }

        public void AddFile(string fileName, string directoryPathInArchive)
        {
            string name = Path.GetFileName(fileName);
            string dir = (directoryPathInArchive ?? string.Empty).Replace('\\', '/').Trim('/');
            _toAdd.Add(new KeyValuePair<string, string>(fileName, dir.Length == 0 ? name : dir + "/" + name));
        }

        public void Save(string fileName)
        {
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }
            using FileStream stream = new(fileName, FileMode.Create, FileAccess.ReadWrite);
            using ZipArchive archive = new(stream, ZipArchiveMode.Create);
            foreach (KeyValuePair<string, string> item in _toAdd)
            {
                _ = archive.CreateEntryFromFile(item.Key, item.Value, CompressionLevel.Optimal);
            }
            foreach (KeyValuePair<string, byte[]> item in _inMemory)
            {
                ZipArchiveEntry entry = archive.CreateEntry(item.Key, CompressionLevel.Optimal);
                using Stream s = entry.Open();
                s.Write(item.Value, 0, item.Value.Length);
            }
        }

        public void ExtractAll(string directory, ExtractExistingFileAction extractExistingFile)
        {
            string root = Path.GetFullPath(directory).TrimEnd('\\', '/') + Path.DirectorySeparatorChar;
            _ = Directory.CreateDirectory(root);
            using ZipArchive archive = ZipFile_Open(_existingPath ?? throw new UnreachableException("_existingPath has no value."));
            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                string target = Path.GetFullPath(Path.Combine(root, entry.FullName));
                if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                {
                    throw new IOException("Geçersiz zip girdisi (dizin dışına çıkıyor): " + entry.FullName);
                }
                if (entry.FullName.EndsWith('/', StringComparison.Ordinal) || entry.FullName.EndsWith('\\', StringComparison.Ordinal))
                {
                    _ = Directory.CreateDirectory(target);
                    continue;
                }
                _ = Directory.CreateDirectory(Path.GetDirectoryName(target) ?? throw new UnreachableException("An extracted file has no directory."));
                if (File.Exists(target))
                {
                    if (extractExistingFile == ExtractExistingFileAction.DoNotOverwrite)
                    {
                        continue;
                    }
                    if (extractExistingFile == ExtractExistingFileAction.Throw)
                    {
                        throw new IOException("Dosya zaten var: " + target);
                    }
                }
                using Stream source = entry.Open();
                using FileStream dest = new(target, FileMode.Create, FileAccess.Write);
                source.CopyTo(dest);
            }
        }

        private static ZipArchive ZipFile_Open(string path)
        {
            return System.IO.Compression.ZipFile.OpenRead(path);
        }

        public void Dispose()
        {
        }
    }
}
