using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32;

namespace SteelsCAM.CadCam;

public class DotnetVersionHelper
{
	public static List<string> GetVersion()
	{
		if (!OperatingSystem.IsWindows())
			return [RuntimeInformation.FrameworkDescription];

		List<string> list = new List<string>();
		try
		{
			using (RegistryKey registryKey = RegistryKey.OpenRemoteBaseKey(RegistryHive.LocalMachine, "").OpenSubKey("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\"))
			{
				string[] subKeyNames = registryKey.GetSubKeyNames();
				foreach (string text in subKeyNames)
				{
					if (!text.StartsWith("v"))
					{
						continue;
					}
					RegistryKey registryKey2 = registryKey.OpenSubKey(text);
					string text2 = (string)registryKey2.GetValue("Version", "");
					string text3 = registryKey2.GetValue("SP", "").ToString();
					string text4 = registryKey2.GetValue("Install", "").ToString();
					if (text4 == "")
					{
						list.Add(text + "  " + text2);
					}
					else if (text3 != "" && text4 == "1")
					{
						list.Add(text + Environment.NewLine + "\t" + text2 + " SP" + text3);
					}
					if (text2 != "")
					{
						continue;
					}
					string[] subKeyNames2 = registryKey2.GetSubKeyNames();
					foreach (string text5 in subKeyNames2)
					{
						RegistryKey registryKey3 = registryKey2.OpenSubKey(text5);
						text2 = (string)registryKey3.GetValue("Version", "");
						if (text2 != "")
						{
							text3 = registryKey3.GetValue("SP", "").ToString();
						}
						text4 = registryKey3.GetValue("Install", "").ToString();
						if (text4 == "")
						{
							list.Add(text + "  " + text2);
						}
						else if (text3 != "" && text4 == "1")
						{
							list.Add("\t" + text5 + "  " + text2 + "  SP" + text3);
						}
						else if (text4 == "1")
						{
							list.Add("\t" + text5 + "  " + text2);
						}
					}
				}
			}
			using RegistryKey registryKey4 = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32).OpenSubKey("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v4\\Full\\");
			if (registryKey4 != null && registryKey4.GetValue("Release") != null)
			{
				list.Add(smethod_0((int)registryKey4.GetValue("Release")));
			}
		}
		catch (SecurityException exception_)
		{
			Common.HasRegistryReadPermission = false;
			ExceptionHelper.LogError(exception_);
		}
		catch (Exception exception_2)
		{
			ExceptionHelper.LogError(exception_2);
		}
		return list;
	}

	private static string smethod_0(int int_0)
	{
		if (int_0 >= 461808)
		{
			return "4.7.2 or later";
		}
		if (int_0 >= 461308)
		{
			return "4.7.1";
		}
		if (int_0 >= 460798)
		{
			return "4.7";
		}
		if (int_0 >= 394802)
		{
			return "4.6.2";
		}
		if (int_0 >= 394254)
		{
			return "4.6.1";
		}
		if (int_0 >= 393295)
		{
			return "4.6";
		}
		if (int_0 >= 379893)
		{
			return "4.5.2";
		}
		if (int_0 >= 378675)
		{
			return "4.5.1";
		}
		if (int_0 >= 378389)
		{
			return "4.5";
		}
		return "No 4.5 or later version detected";
	}
}
