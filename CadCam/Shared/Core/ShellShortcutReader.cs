using SteelsFab.CadCam.Shared.IWshRuntimeLibrary;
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
        public static string? ReadTarget(string string_0)
        {
            if (!string.Equals(Path.GetExtension(string_0), ".lnk", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            string? text = ReadTargetFromShell(string_0);
            return string.IsNullOrEmpty(text) ? ReadTargetFromFile(string_0) : text;
        }

        private static string ReadTargetFromFile(string string_0)
        {
            try
            {
                if (!!Path.GetExtension(string_0).Equals(".lnk", StringComparison.OrdinalIgnoreCase))
                {
                    FileStream fileStream = File.Open(string_0, FileMode.Open, FileAccess.Read);
                    using BinaryReader binaryReader = new(fileStream);
                    _ = fileStream.Seek(20L, SeekOrigin.Begin);
                    uint num = binaryReader.ReadUInt32();
                    if ((num & 1) == 1)
                    {
                        _ = fileStream.Seek(76L, SeekOrigin.Begin);
                        uint num2 = binaryReader.ReadUInt16();
                        _ = fileStream.Seek(num2, SeekOrigin.Current);
                    }
                    long position = fileStream.Position;
                    uint num3 = binaryReader.ReadUInt32();
                    _ = fileStream.Seek(12L, SeekOrigin.Current);
                    uint num4 = binaryReader.ReadUInt32();
                    _ = fileStream.Seek(position + num4, SeekOrigin.Begin);
                    long num5 = num3 + position - fileStream.Position - 2L;
                    if (num5 < 0L)
                    {
                        return "";
                    }
                    char[] value = binaryReader.ReadChars((int)num5);
                    string text = new(value);
                    int num6 = text.IndexOf("\0\0", StringComparison.Ordinal);
                    if (num6 > -1)
                    {
                        int startIndex = text.IndexOf("\\\\", num6 + 2, StringComparison.Ordinal) + 2;
                        startIndex = text.IndexOf('\0', startIndex, StringComparison.Ordinal) + 1;
                        string text2 = text[..num6];
                        string text3 = text[startIndex..];
                        return text2 + text3;
                    }
                    return text;
                }
                return string.Empty;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                return "";
            }
        }

        private static string? ReadTargetFromShell(string string_0)
        {
            try
            {
                IWshShellClass? wshShell = (IWshShellClass?)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8")) ?? throw new UnreachableException("The shortcut class has no type."));
                IWshShortcut wshShortcut = (IWshShortcut)(dynamic)(wshShell ?? throw new UnreachableException("wshShell has no value.")).CreateShortcut(string_0);
                return wshShortcut.TargetPath;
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
