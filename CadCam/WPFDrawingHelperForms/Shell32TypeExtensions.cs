using System;
using System.Net.NetworkInformation;
using System.Text;
using Shell32;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public static class Shell32TypeExtensions
{
	public static bool IsLink(this FolderItem folderItem_0, bool bool_0)
	{
		if (!folderItem_0.IsLink)
		{
			return false;
		}
		if (bool_0)
		{
			string string_ = ShortCutUtilExtended.smethod_0(folderItem_0.Path);
			string string_2 = smethod_0(string_);
			if (!smethod_1(string_2))
			{
				return false;
			}
			return Utils.IsDirectoryExists(string_);
		}
		return true;
	}

	private static string smethod_0(string string_0)
	{
		try
		{
			if (string.IsNullOrEmpty(string_0))
			{
				return string.Empty;
			}
			Uri uri = new Uri(string_0);
			_ = uri.Segments;
			return uri.Host;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError("Folder Browser - GetServerName Exception", exception_);
			return string.Empty;
		}
	}

	private static bool smethod_1(string string_0)
	{
		try
		{
			if (string.IsNullOrEmpty(string_0))
			{
				return false;
			}
			Ping ping = new Ping();
			PingOptions pingOptions = new PingOptions();
			pingOptions.DontFragment = true;
			string s = "AreYouReady";
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			PingReply pingReply = ping.Send(string_0, 5, bytes, pingOptions);
			return pingReply.Status == IPStatus.Success;
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError("Folder Browser - IsDriveReady Exception", exception_);
			return false;
		}
	}
}
