using System;
#if FULL_CADCAM
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.WPFCanvas;
#endif

using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoMoveSingle : IUndoRedoBase
{
	[ProtoMember(1)]
	private UnitPoint _offset;

	[ProtoMember(2)]
	private readonly string _shapeId;

	public UndoRedoMoveSingle(UnitPoint unitPoint_0, string string_0)
	{
		_shapeId = string_0;
		_offset = unitPoint_0;
	}

#if FULL_CADCAM
	public bool DoUndo(ICanvas canvas)
	{
		IDrawObject drawObject = canvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? _shapeId.Contains(idrawObject_0.Id) : _shapeId.Contains((idrawObject_0 as CAMShapeTool).UniqueID)).FirstOrDefault();
		if (drawObject == null)
		{
			return false;
		}
		UnitPoint unitPoint = new UnitPoint(0.0 - _offset.X, 0.0 - _offset.Y);
		drawObject.Move(unitPoint);
		if (canvas is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas = canvas as WPFCamCanvas;
			CAMShapeTool camshapeTool_ = drawObject as CAMShapeTool;
			wPFCamCanvas.ToolPath.MoveLeadPoint(camshapeTool_, unitPoint);
		}
		drawObject.UpdateInRTreeDirect();
		return true;
	}

	public bool DoRedo(ICanvas canvas)
	{
		IDrawObject drawObject = canvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? _shapeId.Contains(idrawObject_0.Id) : _shapeId.Contains((idrawObject_0 as CAMShapeTool).UniqueID)).FirstOrDefault();
		if (drawObject == null)
		{
			return false;
		}
		drawObject.Move(_offset);
		if (canvas is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas = canvas as WPFCamCanvas;
			CAMShapeTool camshapeTool_ = drawObject as CAMShapeTool;
			wPFCamCanvas.ToolPath.MoveLeadPoint(camshapeTool_, _offset);
		}
		drawObject.UpdateInRTreeDirect();
		return true;
	}

	[CompilerGenerated]
	private bool method_0(IDrawObject idrawObject_0)
	{
		if (!(idrawObject_0 is CAMShapeTool))
		{
			return _shapeId.Contains(idrawObject_0.Id);
		}
		return _shapeId.Contains((idrawObject_0 as CAMShapeTool).UniqueID);
	}

	[CompilerGenerated]
	private bool method_1(IDrawObject idrawObject_0)
	{
		if (!(idrawObject_0 is CAMShapeTool))
		{
			return _shapeId.Contains(idrawObject_0.Id);
		}
		return _shapeId.Contains((idrawObject_0 as CAMShapeTool).UniqueID);
	}
#endif
}
