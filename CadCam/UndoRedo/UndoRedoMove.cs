using System;
using System.Collections.Generic;
#if FULL_CADCAM
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.WPFCanvas;
#endif

using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoMove : IUndoRedoBase
{
#if FULL_CADCAM
	[CompilerGenerated]
	private sealed class Class2217
	{
		public UnitPoint unitPoint_0;

		public WPFCamCanvas camCanvas;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camCanvas.ToolPath.MoveLeadPoint(camshapeTool_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2218
	{
		public WPFCamCanvas camCanvas;

		public UndoRedoMove undoRedoMove_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camCanvas.ToolPath.MoveLeadPoint(camshapeTool_0, undoRedoMove_0._offset);
		}
	}
#endif

	[ProtoMember(1, AsReference = true)]
	private readonly List<IDrawObject> _drawObjects = new List<IDrawObject>();

	[ProtoMember(2)]
	private UnitPoint _offset;

	public UndoRedoMove(UnitPoint unitPoint_0, IEnumerable<IDrawObject> ienumerable_0)
	{
		_drawObjects = new List<IDrawObject>(ienumerable_0);
		_offset = unitPoint_0;
	}

#if !FULL_CADCAM
	internal void Apply(bool undo)
	{
		var offset = undo ? new UnitPoint(-_offset.XWhole, -_offset.YWhole) : _offset;
		foreach (var shape in _drawObjects)
			shape.Move(offset);
	}
#endif

#if FULL_CADCAM
	public bool DoUndo(ICanvas canvas)
	{
		if (method_0(canvas.DataModel))
		{
			UnitPoint unitPoint_0 = default;
			ref UnitPoint reference = ref unitPoint_0;
			reference = new UnitPoint(0.0 - _offset.X, 0.0 - _offset.Y);
			WPFCamCanvas camCanvas = canvas as WPFCamCanvas;
			if (camCanvas != null)
			{
				List<CAMShapeTool> list = _drawObjects.OfType<CAMShapeTool>().ToList();
				list.ForEach((CAMShapeTool camshapeTool_0) =>
				{
					camCanvas.ToolPath.MoveLeadPoint(camshapeTool_0, unitPoint_0);
				});
			}
			return true;
		}
		return false;
	}

	public bool DoRedo(ICanvas canvas)
	{
		if (method_1(canvas.DataModel))
		{
			WPFCamCanvas camCanvas = canvas as WPFCamCanvas;
			if (camCanvas != null)
			{
				List<CAMShapeTool> list = _drawObjects.OfType<CAMShapeTool>().ToList();
				list.ForEach((CAMShapeTool camshapeTool_0) =>
				{
					camCanvas.ToolPath.MoveLeadPoint(camshapeTool_0, _offset);
				});
			}
			return true;
		}
		return false;
	}

	private bool method_0(IModel imodel_0)
	{
		UnitPoint offSet = new UnitPoint(0.0 - _offset.X, 0.0 - _offset.Y);
		foreach (IDrawObject drawObject in _drawObjects)
		{
			drawObject.Move(offSet);
			drawObject.UpdateInRTree();
		}
		imodel_0.UpdateRTree();
		return true;
	}

	private bool method_1(IModel imodel_0)
	{
		foreach (IDrawObject drawObject in _drawObjects)
		{
			drawObject.Move(_offset);
			drawObject.UpdateInRTree();
		}
		imodel_0.UpdateRTree();
		return true;
	}
#endif
}
