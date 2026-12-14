using System;
using System.IO;
using System.Windows.Media.Imaging;

internal class Class1276
{
	public static bool smethod_0(string string_0)
	{
		string_0 = string_0.ToLowerInvariant();
		switch (string_0)
		{
		default:
			return string_0 == ".gif";
		case ".jpg":
		case ".png":
		case ".bmp":
			return true;
		}
	}

	public static bool smethod_1(string string_0)
	{
		if (string.IsNullOrEmpty(string_0.Trim()))
		{
			return false;
		}
		switch (Path.GetExtension(string_0).ToLowerInvariant())
		{
		case ".jpg":
		case ".gif":
		case ".png":
		case ".bmp":
			return true;
		default:
			return false;
		}
	}

	public static BitmapImage smethod_2(string string_0)
	{
		return new BitmapImage(new Uri(string_0));
	}
}
