using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam;

public class PartsQuantityChangedEventArgs : EventArgs
{
	[CompilerGenerated]
	private IEnumerable<CAMShapeTool> ienumerable_0;

	[CompilerGenerated]
	private bool bool_0;

	public IEnumerable<CAMShapeTool> ChangedShapes
	{
		[CompilerGenerated]
		get
		{
			return ienumerable_0;
		}
		[CompilerGenerated]
		set
		{
			ienumerable_0 = value;
		}
	}

	public bool IsAddedToCanvas
	{
		[CompilerGenerated]
		get
		{
			return bool_0;
		}
		[CompilerGenerated]
		set
		{
			bool_0 = value;
		}
	}
}
