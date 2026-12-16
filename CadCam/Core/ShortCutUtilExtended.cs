using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;
using IWshRuntimeLibrary;

namespace SteelsCAM.CadCam;

[SupportedOSPlatform("windows")]
internal class ShortCutUtilExtended
{
	private class Class2272
	{
		public enum Enum21
		{

		}

		public const int int_0 = 38;

		public const int int_1 = 38;

		public const int int_2 = 1024;

		[DllImport("msi.dll", CharSet = CharSet.Auto)]
		public static extern uint MsiGetShortcutTarget(string string_0, StringBuilder stringBuilder_0, StringBuilder stringBuilder_1, StringBuilder stringBuilder_2);

		[DllImport("msi.dll", CharSet = CharSet.Auto)]
		public static extern Enum21 MsiGetComponentPath(string string_0, string string_1, StringBuilder stringBuilder_0, ref int int_3);
	}

	[CompilerGenerated]
	private static class Class2273
	{
		public static CallSite<Func<CallSite, object, IWshShortcut>> callSite_0;
	}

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
				FileStream fileStream = System.IO.File.Open(string_0, FileMode.Open, FileAccess.Read);
				using BinaryReader binaryReader = new BinaryReader(fileStream);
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
				string text = new string(value);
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

	private static string smethod_2(string string_0)
	{
		string result = "";
		using (TextReader textReader = new StreamReader(string_0))
		{
			string text = "";
			while ((text = textReader.ReadLine()) != null)
			{
				if (text.StartsWith("URL="))
				{
					string[] array = text.Split('=');
					if (array.Length > 0)
					{
						result = array[1];
						break;
					}
				}
			}
		}
		return result;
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

	private static string smethod_4(string string_0)
	{
		StringBuilder stringBuilder = new StringBuilder(39);
		StringBuilder stringBuilder_ = new StringBuilder(39);
		StringBuilder stringBuilder2 = new StringBuilder(39);
		Class2272.MsiGetShortcutTarget(string_0, stringBuilder, stringBuilder_, stringBuilder2);
		int int_ = 1024;
		StringBuilder stringBuilder3 = new StringBuilder(1024);
		Class2272.Enum21 @enum = Class2272.MsiGetComponentPath(stringBuilder.ToString(), stringBuilder2.ToString(), stringBuilder3, ref int_);
		if (@enum == (Class2272.Enum21)3)
		{
			return stringBuilder3.ToString();
		}
		return null;
	}
}
