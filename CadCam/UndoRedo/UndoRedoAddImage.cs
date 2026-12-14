using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoAddImage : IUndoRedoBase
{
	[CompilerGenerated]
	private sealed class Class1484
	{
		public string string_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCulture);
		}
	}

	[ProtoMember(1, AsReference = true)]
	private readonly List<string> _ImageToolIds;

	[ProtoMember(2, AsReference = true)]
	private List<IDrawObject> _ImageTools;

	[ProtoMember(3, AsReference = true)]
	private readonly ICanvasLayer _CanvasLayer;

	public UndoRedoAddImage(ICanvasLayer icanvasLayer_0, IEnumerable<IDrawObject> ienumerable_0)
	{
		_ImageToolIds = ienumerable_0.Select((IDrawObject idrawObject_0) => idrawObject_0.Id).ToList();
		_CanvasLayer = icanvasLayer_0;
		_ImageTools = new List<IDrawObject>();
	}

	[ProtoAfterDeserialization]
	private void method_0()
	{
		if (_ImageTools == null)
		{
			_ImageTools = new List<IDrawObject>();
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
			_ImageTools.Clear();
			return true;
		}
		return false;
	}

	private bool method_1(IModel imodel_0)
	{
		if (!_ImageToolIds.IsNullOrEmpty())
		{
			_ImageTools.Clear();
			_ImageToolIds.ForEach((string string_0) =>
			{
				IDrawObject drawObject = _CanvasLayer.Objects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCulture));
				if (drawObject != null)
				{
					_ImageTools.Add(drawObject);
				}
			});
			if (_ImageTools.Count > 0)
			{
				imodel_0.DeleteObjects(_CanvasLayer, _ImageTools);
			}
		}
		return true;
	}

	private bool method_2(IModel imodel_0)
	{
		if (!_ImageTools.IsNullOrEmpty())
		{
			_ImageTools.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.IsSelected = false;
			});
			imodel_0.AddObjects(_CanvasLayer, _ImageTools);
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
		IDrawObject drawObject = _CanvasLayer.Objects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCulture));
		if (drawObject != null)
		{
			_ImageTools.Add(drawObject);
		}
	}

	[CompilerGenerated]
	private static void smethod_1(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}
}
