using System;
using System.Linq;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoRotateDimensionSingle : IUndoRedoBase
{
	[ProtoMember(1)]
	private readonly double _degree;

	[ProtoMember(2)]
	private readonly UnitPoint _referencePoint;

	[ProtoMember(3)]
	private readonly string _shapeId;

	public UndoRedoRotateDimensionSingle(string string_0, double double_0, UnitPoint unitPoint_0)
	{
		_shapeId = string_0;
		_degree = double_0;
		_referencePoint = unitPoint_0;
	}

	public bool DoUndo(ICanvas canvas)
	{
		double degree = (360.0 - _degree) % 360.0;
		DimensionToolV7 dimensionToolV = method_0(canvas);
		if (dimensionToolV == null)
		{
			return false;
		}
		dimensionToolV.RotateDimension(degree, _referencePoint);
		return true;
	}

	public bool DoRedo(ICanvas canvas)
	{
		DimensionToolV7 dimensionToolV = method_0(canvas);
		if (dimensionToolV == null)
		{
			return false;
		}
		dimensionToolV.RotateDimension(_degree, _referencePoint);
		return true;
	}

	private DimensionToolV7 method_0(ICanvas icanvas_0)
	{
		return icanvas_0.DataModel.DimensionLayer.Objects.OfType<DimensionToolV7>().FirstOrDefault((DimensionToolV7 dimensionToolV7_0) => _shapeId.Contains(dimensionToolV7_0.Id));
	}

	[CompilerGenerated]
	private bool method_1(DimensionToolV7 dimensionToolV7_0)
	{
		return _shapeId.Contains(dimensionToolV7_0.Id);
	}
}
