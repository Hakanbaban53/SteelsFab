using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam;

public class GroupEventArgs : EventArgs
{
	[CompilerGenerated]
	private Dictionary<string, int> dictionary_0;

	[CompilerGenerated]
	private string string_0;

	public Dictionary<string, int> ShapeInfo
	{
		[CompilerGenerated]
		get
		{
			return dictionary_0;
		}
		[CompilerGenerated]
		set
		{
			dictionary_0 = value;
		}
	}

	public string GroupedShapePath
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
}
