using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace SteelsFab.CadCam.Shared.Core
{
    [SupportedOSPlatform("windows")]
    internal class ShellShortcutReader
    {
        public static string? ReadTarget(string path)
        {
            if (!string.Equals(Path.GetExtension(path), ".lnk", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            string? text = ReadTargetFromShell(path);
            return string.IsNullOrEmpty(text) ? ReadTargetFromFile(path) : text;
        }

        private static string ReadTargetFromFile(string path)
        {
            try
            {
                using FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read);
                using BinaryReader reader = new(stream);
                _ = stream.Seek(20L, SeekOrigin.Begin);
                uint flags = reader.ReadUInt32();
                if ((flags & 1) == 1)
                {
                    _ = stream.Seek(76L, SeekOrigin.Begin);
                    uint idListLength = reader.ReadUInt16();
                    _ = stream.Seek(idListLength, SeekOrigin.Current);
                }
                long infoStart = stream.Position;
                uint infoSize = reader.ReadUInt32();
                _ = stream.Seek(12L, SeekOrigin.Current);
                uint basePathOffset = reader.ReadUInt32();
                _ = stream.Seek(infoStart + basePathOffset, SeekOrigin.Begin);
                long length = infoSize + infoStart - stream.Position - 2L;
                if (length < 0L)
                {
                    return "";
                }
                char[] characters = reader.ReadChars((int)length);
                string text = new(characters);
                int end = text.IndexOf("\0\0", StringComparison.Ordinal);
                if (end > -1)
                {
                    int suffixStart = text.IndexOf("\\\\", end + 2, StringComparison.Ordinal) + 2;
                    suffixStart = text.IndexOf('\0', suffixStart, StringComparison.Ordinal) + 1;
                    string basePath = text[..end];
                    string suffix = text[suffixStart..];
                    return basePath + suffix;
                }
                return text;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return "";
            }
        }

        private static string? ReadTargetFromShell(string path)
        {
            try
            {
                // WScript.Shell, called late-bound so that no interface declarations are needed.
                Type shellType = Marshal.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8")) ?? throw new UnreachableException("The shortcut class has no type.");
                dynamic shell = Activator.CreateInstance(shellType) ?? throw new UnreachableException("The shortcut class has no instance.");
                return shell.CreateShortcut(path).TargetPath;
            }
            catch (COMException)
            {
                return null;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return null;
            }
        }
    }
}
