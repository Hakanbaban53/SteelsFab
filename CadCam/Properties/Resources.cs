using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.Properties;

[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
internal class Resources
{
	private static ResourceManager resourceManager_0;

	private static CultureInfo cultureInfo_0;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager_0
	{
		get
		{
			if (object.ReferenceEquals(resourceManager_0, null))
			{
				ResourceManager resourceManager = new ResourceManager("SteelsCAM.CadCam.Properties.Resources", typeof(Resources).Assembly);
				resourceManager_0 = resourceManager;
			}
			return resourceManager_0;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo CultureInfo_0
	{
		get
		{
			return cultureInfo_0;
		}
		set
		{
			cultureInfo_0 = value;
		}
	}

	internal static Bitmap Bitmap_0
	{
		get
		{
			object obj = ResourceManager_0.GetObject("backward", cultureInfo_0);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap Bitmap_1
	{
		get
		{
			object obj = ResourceManager_0.GetObject("forward", cultureInfo_0);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap Bitmap_2
	{
		get
		{
			object obj = ResourceManager_0.GetObject("next", cultureInfo_0);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap Bitmap_3
	{
		get
		{
			object obj = ResourceManager_0.GetObject("pause", cultureInfo_0);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap play
	{
		get
		{
			object obj = ResourceManager_0.GetObject("play", cultureInfo_0);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap Bitmap_4
	{
		get
		{
			object obj = ResourceManager_0.GetObject("PleaseWait", cultureInfo_0);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap Bitmap_5
	{
		get
		{
			object obj = ResourceManager_0.GetObject("previous", cultureInfo_0);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap stop
	{
		get
		{
			object obj = ResourceManager_0.GetObject("stop", cultureInfo_0);
			return (Bitmap)obj;
		}
	}

	internal Resources()
	{
	}
}
