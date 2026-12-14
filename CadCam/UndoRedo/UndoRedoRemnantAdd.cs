using System;
using SteelsCAM.CadCam.WPFCanvas;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoRemnantAdd : IUndoRedoBase, IUndoRedoLeadBase
{
	[ProtoMember(1, AsReference = true)]
	private readonly RemnantTool _RemnantTool;

	[ProtoMember(2)]
	private readonly int _RemnantIndex;

	public UndoRedoRemnantAdd(RemnantTool remnantTool_0, int int_0)
	{
		_RemnantTool = remnantTool_0;
		_RemnantIndex = int_0;
	}

	public bool DoUndo(ICanvas canvas)
	{
		if (canvas is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas = canvas as WPFCamCanvas;
			if (wPFCamCanvas.RemnantShapes.IsNullOrEmpty())
			{
				return false;
			}
			if (wPFCamCanvas.RemnantShapes.Count < _RemnantIndex)
			{
				return false;
			}
			wPFCamCanvas.RemnantShapes.RemoveAt(_RemnantIndex);
			wPFCamCanvas.CalculateRemnantSheetArea();
			wPFCamCanvas.ClearStatusBarMessage();
			return true;
		}
		return true;
	}

	public bool DoRedo(ICanvas canvas)
	{
		if (canvas is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas = canvas as WPFCamCanvas;
			if (wPFCamCanvas.RemnantShapes == null)
			{
				return false;
			}
			if (wPFCamCanvas.RemnantShapes.Count < _RemnantIndex)
			{
				return false;
			}
			wPFCamCanvas.RemnantShapes.Insert(_RemnantIndex, _RemnantTool);
			wPFCamCanvas.CalculateRemnantSheetArea();
			wPFCamCanvas.ClearStatusBarMessage();
			return true;
		}
		return true;
	}
}
