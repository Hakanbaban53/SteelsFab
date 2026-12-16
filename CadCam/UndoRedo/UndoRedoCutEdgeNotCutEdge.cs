using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoCutEdgeNotCutEdge : IUndoRedoBase
{
	[CompilerGenerated]
	private sealed class Class1489
	{
		public string string_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			if (idrawObject_0 is CAMShapeTool)
			{
				return (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1490
	{
		public string string_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.Id == string_0;
		}

		public bool method_1(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.Id == string_0;
		}

		public bool method_2(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.Id == string_0;
		}

		public bool method_3(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.Id == string_0;
		}

		public bool method_4(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.Id == string_0;
		}

		public bool method_5(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.Id == string_0;
		}
	}

	[ProtoMember(1)]
	private readonly string _camShapeUniqId;

	[ProtoMember(2)]
	private readonly string _closeShapeId;

	[ProtoMember(3, AsReference = true)]
	private List<IDrawObject> _modifiedShapes;

	[ProtoMember(4, AsReference = true)]
	private List<IDrawObject> _originalShapes;

	public UndoRedoCutEdgeNotCutEdge(string string_0, string string_1, List<IDrawObject> list_0)
	{
		_camShapeUniqId = string_0;
		_closeShapeId = string_1;
		_originalShapes = list_0;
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
		CloseShapeTool closeShapeTool = method_3(imodel_0, _camShapeUniqId, _closeShapeId);
		if (closeShapeTool == null)
		{
			return false;
		}
		if (_originalShapes.Count > 0)
		{
			CAMShapeTool camshapeTool_ = method_2(imodel_0, _camShapeUniqId);
			_modifiedShapes = closeShapeTool.CloseShapeParam.DrawingObjects.ToList();
			method_4(camshapeTool_, closeShapeTool, _originalShapes);
		}
		return true;
	}

	private bool method_1(IModel imodel_0)
	{
		CloseShapeTool closeShapeTool = method_3(imodel_0, _camShapeUniqId, _closeShapeId);
		if (closeShapeTool == null)
		{
			return false;
		}
		if (_modifiedShapes.Count > 0)
		{
			CAMShapeTool camshapeTool_ = method_2(imodel_0, _camShapeUniqId);
			_originalShapes = closeShapeTool.CloseShapeParam.DrawingObjects.ToList();
			method_4(camshapeTool_, closeShapeTool, _modifiedShapes);
		}
		return true;
	}

	private CAMShapeTool method_2(IModel imodel_0, string string_0)
	{
		return imodel_0.DrawingObjects.Find((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool && (idrawObject_0 as CAMShapeTool).UniqueID.Equals(string_0, StringComparison.InvariantCultureIgnoreCase)) as CAMShapeTool;
	}

	private CloseShapeTool method_3(IModel imodel_0, string string_0, string string_1)
	{
		CAMShapeTool cAMShapeTool = method_2(imodel_0, string_0);
		if (cAMShapeTool != null)
		{
			CloseShapeTool result = null;
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Id == string_1)
			{
				result = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
			}
			else if (cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1))
			{
				result = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Find((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1);
			}
			else if (cAMShapeTool.CAMShapeParam.MarkingShapes.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1))
			{
				result = cAMShapeTool.CAMShapeParam.MarkingShapes.Find((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1);
			}
			else if (cAMShapeTool.CAMShapeParam.OpenShapes.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1))
			{
				result = cAMShapeTool.CAMShapeParam.OpenShapes.Find((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id == string_1);
			}
			return result;
		}
		return null;
	}

	private void method_4(CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, List<IDrawObject> list_0)
	{
		if (camshapeTool_0 != null && closeShapeTool_0 != null && list_0 != null)
		{
			closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
			closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_0.ToList());
			closeShapeTool_0.ForceUpdate();
			camshapeTool_0.InvalidateOverlayGeometry();
			camshapeTool_0.ShapeParam.SetDirty(isDirty: true);
		}
	}
}
