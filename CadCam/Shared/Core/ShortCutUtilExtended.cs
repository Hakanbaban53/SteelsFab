using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using IWshRuntimeLibrary;

namespace SteelsCAM.CadCam
{
    [SupportedOSPlatform("windows")]
    internal class ShortCutUtilExtended
    {
        public static string smethod_0(string string_0)
        {
            if (!string.Equals(Path.GetExtension(string_0), ".lnk", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }
            string text = smethod_3(string_0);
            if (string.IsNullOrEmpty(text))
            {
                return smethod_1(string_0);
            }
            return text;
        }

        private static string smethod_1(string string_0)
        {
            try
            {
                if (!(Path.GetExtension(string_0).ToLower() != ".lnk"))
                {
                    FileStream fileStream = File.Open(string_0, FileMode.Open, FileAccess.Read);
                    using BinaryReader binaryReader = new(fileStream);
                    fileStream.Seek(20L, SeekOrigin.Begin);
                    uint num = binaryReader.ReadUInt32();
                    if ((num & 1) == 1)
                    {
                        fileStream.Seek(76L, SeekOrigin.Begin);
                        uint num2 = binaryReader.ReadUInt16();
                        fileStream.Seek(num2, SeekOrigin.Current);
                    }
                    long position = fileStream.Position;
                    uint num3 = binaryReader.ReadUInt32();
                    fileStream.Seek(12L, SeekOrigin.Current);
                    uint num4 = binaryReader.ReadUInt32();
                    fileStream.Seek(position + num4, SeekOrigin.Begin);
                    long num5 = num3 + position - fileStream.Position - 2L;
                    if (num5 < 0L)
                    {
                        return "";
                    }
                    char[] value = binaryReader.ReadChars((int)num5);
                    string text = new(value);
                    int num6 = text.IndexOf("\0\0");
                    if (num6 > -1)
                    {
                        int startIndex = text.IndexOf("\\\\", num6 + 2) + 2;
                        startIndex = text.IndexOf('\0', startIndex) + 1;
                        string text2 = text.Substring(0, num6);
                        string text3 = text.Substring(startIndex);
                        return text2 + text3;
                    }
                    return text;
                }
                return string.Empty;
            }
            catch
            {
                return "";
            }
        }

        private static string smethod_3(string string_0)
        {
            try
            {
                WshShell wshShell = (WshShell)Activator.CreateInstance(Marshal.GetTypeFromCLSID(new Guid("72C24DD5-D70A-438B-8A42-98424B88AFB8")));
                IWshShortcut wshShortcut = (IWshShortcut)(dynamic)wshShell.CreateShortcut(string_0);
                return wshShortcut.TargetPath;
            }
            catch (COMException)
            {
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
