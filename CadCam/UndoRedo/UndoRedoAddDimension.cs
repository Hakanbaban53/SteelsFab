using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoAddDimension : IUndoRedoBase
{
	[CompilerGenerated]
	private sealed class Class1485
	{
		public string string_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCulture);
		}
	}

	[ProtoMember(1, AsReference = true)]
	private List<IDrawObject> _dimensionObjects;

	[ProtoMember(2, AsReference = true)]
	private readonly List<string> _dimensionObjectsIds;

	[ProtoMember(3, AsReference = true)]
	private readonly ICanvasLayer _canvasLayer;

	public UndoRedoAddDimension(ICanvasLayer icanvasLayer_0, IEnumerable<IDrawObject> ienumerable_0)
	{
		_dimensionObjectsIds = ienumerable_0.Select((IDrawObject idrawObject_0) => idrawObject_0.Id).ToList();
		_canvasLayer = icanvasLayer_0;
		_dimensionObjects = new List<IDrawObject>();
	}

	[ProtoAfterDeserialization]
	private void method_0()
	{
		if (_dimensionObjects == null)
		{
			_dimensionObjects = new List<IDrawObject>();
		}
	}

	public bool DoUndo(ICanvas canvas)
	{
		if (method_1(canvas.DataModel))
		{
			return true;
		}
		return false;
	}

	public bool DoRedo(ICanvas canvas)
	{
		if (method_2(canvas.DataModel))
		{
			_dimensionObjects.Clear();
			return true;
		}
		return false;
	}

	private bool method_1(IModel imodel_0)
	{
		if (!_dimensionObjectsIds.IsNullOrEmpty())
		{
			_dimensionObjects.Clear();
			_dimensionObjectsIds.ForEach((string string_0) =>
			{
				IDrawObject drawObject = _canvasLayer.Objects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCulture));
				if (drawObject != null)
				{
					_dimensionObjects.Add(drawObject);
				}
			});
			if (_dimensionObjects.Count > 0)
			{
				imodel_0.DeleteObjects(_canvasLayer, _dimensionObjects);
			}
		}
		return true;
	}

	private bool method_2(IModel imodel_0)
	{
		if (!_dimensionObjects.IsNullOrEmpty())
		{
			_dimensionObjects.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.IsSelected = false;
			});
			imodel_0.AddObjects(_canvasLayer, _dimensionObjects);
		}
		return true;
	}

	[CompilerGenerated]
	private static string smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Id;
	}

	[CompilerGenerated]
	private void method_3(string string_0)
	{
		IDrawObject drawObject = _canvasLayer.Objects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCulture));
		if (drawObject != null)
		{
			_dimensionObjects.Add(drawObject);
		}
	}

	[CompilerGenerated]
	private static void smethod_1(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}
}
