using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoRotateDimensionV7 : IUndoRedoBase
{
	[ProtoMember(1)]
	private UnitPoint _Offset;

	[ProtoMember(2)]
	private double _Degree;

	[ProtoMember(3)]
	private UnitPoint _ReferencePoint;

	[ProtoMember(4)]
	private Dictionary<DimensionToolV7, List<DimensionOwnerDetail>> _Dimensions;

	private UndoRedoRotateDimensionV7(double double_0, UnitPoint unitPoint_0)
	{
		_Degree = double_0;
		_ReferencePoint = unitPoint_0;
		_Dimensions = new Dictionary<DimensionToolV7, List<DimensionOwnerDetail>>();
	}

	public UndoRedoRotateDimensionV7(double double_0, UnitPoint unitPoint_0, DimensionToolV7 dimensionToolV7_0)
		: this(double_0, unitPoint_0)
	{
		_Dimensions.Add(dimensionToolV7_0, method_2(dimensionToolV7_0));
	}

	public UndoRedoRotateDimensionV7(double double_0, UnitPoint unitPoint_0, List<DimensionToolV7> list_0)
		: this(double_0, unitPoint_0)
	{
		foreach (DimensionToolV7 item in list_0)
		{
			_Dimensions.Add(item, method_2(item));
		}
	}

	public bool DoUndo(ICanvas canvas)
	{
		double double_ = (360.0 - _Degree) % 360.0;
		return method_0(double_, _ReferencePoint, canvas);
	}

	public bool DoRedo(ICanvas canvas)
	{
		return method_0(_Degree, _ReferencePoint, canvas);
	}

	private bool method_0(double double_0, UnitPoint unitPoint_0, ICanvas icanvas_0)
	{
		if (_Dimensions.IsNullOrEmpty())
		{
			return false;
		}
		foreach (KeyValuePair<DimensionToolV7, List<DimensionOwnerDetail>> dimension in _Dimensions)
		{
			method_1(double_0, unitPoint_0, dimension.Value);
			dimension.Key.RotateDimension(double_0, unitPoint_0, dimension.Value);
			dimension.Key.UpdateInRTree();
		}
		icanvas_0.DataModel.UpdateRTree();
		return true;
	}

	private void method_1(double double_0, UnitPoint unitPoint_0, List<DimensionOwnerDetail> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		foreach (DimensionOwnerDetail item in list_0)
		{
			if (item != null && item.OwnerObject != null)
			{
				item.OwnerObject.RotateShape(double_0, unitPoint_0);
			}
		}
	}

	private List<DimensionOwnerDetail> method_2(DimensionToolV7 dimensionToolV7_0)
	{
		List<DimensionOwnerDetail> list = new List<DimensionOwnerDetail>();
		foreach (DimensionOwnerDetail dimensionOwnerDetail in dimensionToolV7_0.DimensionParameter.DimensionOwnerDetails)
		{
			if (dimensionOwnerDetail.OwnerObject != null && dimensionOwnerDetail.OwnerObject.IsSelected)
			{
				list.Add(dimensionOwnerDetail.Clone(bool_0: true));
			}
			else
			{
				list.Add(null);
			}
		}
		return list;
	}
}
