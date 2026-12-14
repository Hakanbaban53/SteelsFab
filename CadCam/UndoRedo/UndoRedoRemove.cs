using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.WPFCanvas;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoRemove : IUndoRedoBase
{
	[CompilerGenerated]
	private sealed class Class2219
	{
		public WPFCamCanvas camCanvas;

		public void method_0(UndoRedoLeadPoint undoRedoLeadPoint_0)
		{
			camCanvas.ToolPath.Remove(undoRedoLeadPoint_0.LeadPoint);
		}
	}

	[ProtoMember(1)]
	private readonly Dictionary<ICanvasLayer, List<IDrawObject>> _drawObjs = new Dictionary<ICanvasLayer, List<IDrawObject>>();

	[ProtoMember(2, AsReference = true)]
	private List<UndoRedoLeadPoint> _leadObjs = new List<UndoRedoLeadPoint>();

	public UndoRedoRemove(ICanvasLayer icanvasLayer_0, List<IDrawObject> list_0)
	{
		_drawObjs.Add(icanvasLayer_0, list_0);
	}

	public UndoRedoRemove(Dictionary<ICanvasLayer, List<IDrawObject>> dictionary_0)
	{
		_drawObjs = dictionary_0;
	}

	public UndoRedoRemove(Dictionary<ICanvasLayer, List<IDrawObject>> dictionary_0, List<UndoRedoLeadPoint> list_0)
	{
		_drawObjs = dictionary_0;
		_leadObjs = list_0;
	}

	public UndoRedoRemove(ICanvasLayer icanvasLayer_0, IDrawObject idrawObject_0)
	{
		_drawObjs.Add(icanvasLayer_0, new List<IDrawObject> { idrawObject_0 });
	}

	[ProtoAfterDeserialization]
	private void method_0()
	{
		if (_leadObjs == null)
		{
			_leadObjs = new List<UndoRedoLeadPoint>();
		}
	}

	public void ClearLeadDetails()
	{
		if (_leadObjs != null)
		{
			_leadObjs.Clear();
		}
	}

	public bool DoUndo(ICanvas canvas)
	{
		if (method_1(canvas.DataModel))
		{
			if (canvas is WPFCamCanvas wPFCamCanvas)
			{
				if (wPFCamCanvas.ToolPath.Count > 1)
				{
					List<UndoRedoLeadPoint> list = _leadObjs.OrderBy((UndoRedoLeadPoint undoRedoLeadPoint_0) => undoRedoLeadPoint_0.LeadPointIndex).ToList();
					foreach (UndoRedoLeadPoint item in list)
					{
						if (item.LeadPointIndex >= 0 && item.LeadPointIndex <= wPFCamCanvas.ToolPath.Count)
						{
							wPFCamCanvas.ToolPath.Insert(item.LeadPointIndex, item.LeadPoint);
						}
					}
				}
				wPFCamCanvas.RaiseUndoRedoPartsQuantityChanged(_drawObjs.Values.First().OfType<CAMShapeTool>(), bool_12: true);
			}
			return true;
		}
		return false;
	}

	public bool DoRedo(ICanvas canvas)
	{
		if (method_2(canvas.DataModel))
		{
			WPFCamCanvas camCanvas = canvas as WPFCamCanvas;
			if (camCanvas != null)
			{
				_leadObjs.ForEach((UndoRedoLeadPoint undoRedoLeadPoint_0) =>
				{
					camCanvas.ToolPath.Remove(undoRedoLeadPoint_0.LeadPoint);
				});
				camCanvas.RaiseUndoRedoPartsQuantityChanged(_drawObjs.Values.First().OfType<CAMShapeTool>(), bool_12: false);
			}
			return true;
		}
		return false;
	}

	private bool method_1(IModel imodel_0)
	{
		foreach (KeyValuePair<ICanvasLayer, List<IDrawObject>> drawObj in _drawObjs)
		{
			ICanvasLayer layer = imodel_0.GetLayer(drawObj.Key.Type);
			if (layer != null)
			{
				List<IDrawObject> value = drawObj.Value;
				value.ForEach((IDrawObject idrawObject_0) =>
				{
					idrawObject_0.IsSelected = false;
				});
				imodel_0.AddObjects(layer, value);
			}
		}
		return true;
	}

	private bool method_2(IModel imodel_0)
	{
		foreach (KeyValuePair<ICanvasLayer, List<IDrawObject>> drawObj in _drawObjs)
		{
			ICanvasLayer layer = imodel_0.GetLayer(drawObj.Key.Type);
			if (layer != null)
			{
				imodel_0.DeleteObjects(layer, drawObj.Value);
			}
		}
		return true;
	}

	[CompilerGenerated]
	private static int smethod_0(UndoRedoLeadPoint undoRedoLeadPoint_0)
	{
		return undoRedoLeadPoint_0.LeadPointIndex;
	}

	[CompilerGenerated]
	private static void smethod_1(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}
}
