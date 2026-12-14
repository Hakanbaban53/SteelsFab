using System.Drawing;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class TextHelper
{
	public static string DefaultFontFamily = "Microsoft Sans Serif";

	public static Font CreateFont(string string_0, float float_0, FontStyle fontStyle_0)
	{
		using FontFamily fontFamily_ = new FontFamily(string_0);
		return CreateFont(fontFamily_, float_0, fontStyle_0);
	}

	public static Font CreateFont(FontFamily fontFamily_0, float float_0, FontStyle fontStyle_0)
	{
		try
		{
			if (fontFamily_0.IsStyleAvailable(fontStyle_0))
			{
				return new Font(fontFamily_0, float_0, fontStyle_0);
			}
			return new Font(fontFamily_0, float_0);
		}
		catch
		{
			return new Font(DefaultFontFamily, float_0);
		}
	}
}
