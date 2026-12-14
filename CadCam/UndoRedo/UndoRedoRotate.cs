using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.WPFCanvas;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoRotate : IUndoRedoBase
{
	[CompilerGenerated]
	private sealed class Class2220
	{
		public string string_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			if (!(idrawObject_0 is CAMShapeTool))
			{
				return idrawObject_0.Id.Equals(string_0);
			}
			return (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class Class2221
	{
		public string string_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			if (!(idrawObject_0 is CAMShapeTool))
			{
				return idrawObject_0.Id.Equals(string_0);
			}
			return (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
		}
	}

	[ProtoMember(1)]
	private readonly double _degree;

	[ProtoMember(2)]
	private readonly UnitPoint _referencePoint;

	[ProtoMember(3, AsReference = true)]
	private readonly IEnumerable<string> _lstshapeIds;

	[ProtoMember(4)]
	private readonly UnitPoint _offsetPoint;

	public UndoRedoRotate(IEnumerable<string> ienumerable_0, double double_0, UnitPoint unitPoint_0)
	{
		_lstshapeIds = ienumerable_0;
		_degree = double_0;
		_referencePoint = unitPoint_0;
	}

	public UndoRedoRotate(IEnumerable<string> ienumerable_0, double double_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		_lstshapeIds = ienumerable_0;
		_degree = double_0;
		_referencePoint = unitPoint_0;
		_offsetPoint = unitPoint_1;
	}

	public bool DoUndo(ICanvas canvas)
	{
		if (canvas is WPFCommonCanvas)
		{
			WPFCommonCanvas wPFCommonCanvas = canvas as WPFCommonCanvas;
			double double_ = (360.0 - _degree) % 360.0;
			wPFCommonCanvas.MCommandHelper.HandleRotate(double_, _referencePoint, wPFCommonCanvas.DataModel.DrawingObjects.FindAll((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? _lstshapeIds.Contains(idrawObject_0.Id) : _lstshapeIds.Contains((idrawObject_0 as CAMShapeTool).UniqueID)));
			return true;
		}
		return method_0(canvas.DataModel);
	}

	public bool DoRedo(ICanvas canvas)
	{
		if (canvas is WPFCommonCanvas)
		{
			WPFCommonCanvas wPFCommonCanvas = canvas as WPFCommonCanvas;
			wPFCommonCanvas.MCommandHelper.HandleRotate(_degree, _referencePoint, wPFCommonCanvas.DataModel.DrawingObjects.FindAll((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? _lstshapeIds.Contains(idrawObject_0.Id) : _lstshapeIds.Contains((idrawObject_0 as CAMShapeTool).UniqueID)));
			return true;
		}
		return method_1(canvas.DataModel);
	}

	private bool method_0(IModel imodel_0)
	{
		bool result = false;
		using IEnumerator<string> enumerator = _lstshapeIds.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Predicate<IDrawObject> predicate = null;
			string string_0 = enumerator.Current;
			List<IDrawObject> drawingObjects = imodel_0.DrawingObjects;
			predicate = (IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? idrawObject_0.Id.Equals(string_0) : (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			IDrawObject drawObject = drawingObjects.Find(predicate);
			if (drawObject != null)
			{
				double degree = (360.0 - _degree) % 360.0;
				drawObject.RotateShape(degree, _referencePoint);
				result = true;
			}
		}
		return result;
	}

	private bool method_1(IModel imodel_0)
	{
		bool result = false;
		using IEnumerator<string> enumerator = _lstshapeIds.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Predicate<IDrawObject> predicate = null;
			string string_0 = enumerator.Current;
			List<IDrawObject> drawingObjects = imodel_0.DrawingObjects;
			predicate = (IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? idrawObject_0.Id.Equals(string_0) : (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			IDrawObject drawObject = drawingObjects.Find(predicate);
			if (drawObject != null)
			{
				drawObject.RotateShape(_degree, _referencePoint);
				result = true;
			}
		}
		return result;
	}

	[CompilerGenerated]
	private bool method_2(IDrawObject idrawObject_0)
	{
		if (!(idrawObject_0 is CAMShapeTool))
		{
			return _lstshapeIds.Contains(idrawObject_0.Id);
		}
		return _lstshapeIds.Contains((idrawObject_0 as CAMShapeTool).UniqueID);
	}

	[CompilerGenerated]
	private bool method_3(IDrawObject idrawObject_0)
	{
		if (!(idrawObject_0 is CAMShapeTool))
		{
			return _lstshapeIds.Contains(idrawObject_0.Id);
		}
		return _lstshapeIds.Contains((idrawObject_0 as CAMShapeTool).UniqueID);
	}
}
