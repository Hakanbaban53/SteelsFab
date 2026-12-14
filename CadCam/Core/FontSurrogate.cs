using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam;

[ProtoContract]
public class FontSurrogate
{
	[CompilerGenerated]
	private string string_0;

	[ProtoMember(1)]
	public string FontString
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public static implicit operator FontSurrogate(Font font_0)
	{
		if (font_0 == null)
		{
			return null;
		}
		FontSurrogate fontSurrogate = new FontSurrogate();
		fontSurrogate.FontString = font_0.Name + ":" + font_0.Size.ToString(CultureInfo.InvariantCulture) + ":" + font_0.Style;
		return fontSurrogate;
	}

	public static implicit operator Font(FontSurrogate fontSurrogate_0)
	{
		string[] array = fontSurrogate_0.FontString.Split(':');
		FontStyle result = FontStyle.Regular;
		float result2 = 10f;
		string s = array[1].Replace(',', '.');
		float.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result2);
		Enum.TryParse<FontStyle>(array[2], out result);
		return new Font(array[0], result2, result);
	}
}
