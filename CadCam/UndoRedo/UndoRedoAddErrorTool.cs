using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoAddErrorTool : IUndoRedoBase
{
	[CompilerGenerated]
	private sealed class Class1483
	{
		public string string_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCulture);
		}
	}

	[ProtoMember(1, AsReference = true)]
	private readonly List<string> _ErrorToolIds;

	[ProtoMember(2, AsReference = true)]
	private List<IDrawObject> _ErrorTools;

	[ProtoMember(3, AsReference = true)]
	private readonly ICanvasLayer _CanvasLayer;

	public UndoRedoAddErrorTool(ICanvasLayer icanvasLayer_0, IEnumerable<IDrawObject> ienumerable_0)
	{
		_ErrorToolIds = ienumerable_0.Select((IDrawObject idrawObject_0) => idrawObject_0.Id).ToList();
		_CanvasLayer = icanvasLayer_0;
		_ErrorTools = new List<IDrawObject>();
	}

	[ProtoAfterDeserialization]
	private void method_0()
	{
		if (_ErrorTools == null)
		{
			_ErrorTools = new List<IDrawObject>();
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
			_ErrorTools.Clear();
			return true;
		}
		return false;
	}

	private bool method_1(IModel imodel_0)
	{
		if (!_ErrorToolIds.IsNullOrEmpty())
		{
			_ErrorTools.Clear();
			_ErrorToolIds.ForEach((string string_0) =>
			{
				IDrawObject drawObject = _CanvasLayer.Objects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0, StringComparison.InvariantCulture));
				if (drawObject != null)
				{
					_ErrorTools.Add(drawObject);
				}
			});
			if (_ErrorTools.Count > 0)
			{
				imodel_0.DeleteObjects(_CanvasLayer, _ErrorTools);
			}
		}
		return true;
	}

	private bool method_2(IModel imodel_0)
	{
		if (!_ErrorTools.IsNullOrEmpty())
		{
			_ErrorTools.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.IsSelected = false;
			});
			imodel_0.AddObjects(_CanvasLayer, _ErrorTools);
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
			_ErrorTools.Add(drawObject);
		}
	}

	[CompilerGenerated]
	private static void smethod_1(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}
}
