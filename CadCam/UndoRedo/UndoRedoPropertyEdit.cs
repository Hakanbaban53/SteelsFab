using System;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoPropertyEdit : IUndoRedoBase
{
	[ProtoMember(1, AsReference = true)]
	private readonly IShapeParameter _oldShapeParam;

	[ProtoMember(2, AsReference = true)]
	private readonly IShapeParameter _newShapeParam;

	[ProtoMember(3)]
	private readonly string _shapeId;

	public UndoRedoPropertyEdit(string shapeId, IShapeParameter oldShapeParam, IShapeParameter newShapeParam)
	{
		_oldShapeParam = oldShapeParam;
		_newShapeParam = newShapeParam;
		_shapeId = shapeId;
	}

	public bool DoUndo(ICanvas canvas)
	{
		return method_0(canvas.DataModel);
	}

	public bool DoRedo(ICanvas canvas)
	{
		return method_1(canvas.DataModel);
	}

	private bool method_0(IModel imodel_0)
	{
		IDrawObject drawObject = imodel_0.DrawingObjects.Find((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(_shapeId));
		if (drawObject != null)
		{
			drawObject.ShapeParam = _oldShapeParam;
			return true;
		}
		return false;
	}

	private bool method_1(IModel imodel_0)
	{
		IDrawObject drawObject = imodel_0.DrawingObjects.Find((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(_shapeId));
		if (drawObject != null)
		{
			drawObject.ShapeParam = _newShapeParam;
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private bool method_2(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Id.Equals(_shapeId);
	}

	[CompilerGenerated]
	private bool method_3(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Id.Equals(_shapeId);
	}
}
