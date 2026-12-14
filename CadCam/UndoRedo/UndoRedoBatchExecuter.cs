using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.WPFCanvas;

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

	private bool method_0(IUndoRedoBase iundoRedoBase_0)
	{
		if (!(iundoRedoBase_0 is UndoRedoLeadAdd) && !(iundoRedoBase_0 is UndoRedoLeadRemove))
		{
			return iundoRedoBase_0 is UndoRedoLeadUpdate;
		}
		return true;
	}

	private void method_1()
	{
		WPFCamCanvas wPFCamCanvas = icanvas_0 as WPFCamCanvas;
		_ = wPFCamCanvas.ToolPath;
	}

	private void method_2()
	{
		WPFCamCanvas wPFCamCanvas = icanvas_0 as WPFCamCanvas;
		_ = wPFCamCanvas.ToolPath;
	}

	public void OnEnd()
	{
	}
}
