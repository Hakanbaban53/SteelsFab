using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SteelsCAM.CadCam.UndoRedo;

public class UndoRedoBatchExecuter
{
	private ICanvas icanvas_0;

	private List<IUndoRedoBase> list_0;

	[CompilerGenerated]
	private bool bool_0;

	public bool AnyLeadCommand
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

	public UndoRedoBatchExecuter(ICanvas icanvas_1, List<IUndoRedoBase> list_1)
	{
		icanvas_0 = icanvas_1;
		list_0 = list_1;
		AnyLeadCommand = false;
	}

	public void OnStart()
	{
	}

	public void OnEnd()
	{
	}
}
