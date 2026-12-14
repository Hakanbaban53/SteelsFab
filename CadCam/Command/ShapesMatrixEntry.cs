using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command;

public class ShapesMatrixEntry
{
	[CompilerGenerated]
	private sealed class Class1915
	{
		public ShapesMatrixEntry shapesMatrixEntry_0;

		public List<string> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return !list_0.Contains(idrawObject_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1916
	{
		public string string_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Equals(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1917
	{
		public string string_0;

		public bool method_0(Edge edge_0)
		{
			return edge_0.DrawObject.Id.Equals(string_0);
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Equals(string_0);
		}
	}

	public List<Edge> AllEdges;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private CommonCutType commonCutType_0;

	[CompilerGenerated]
	private CAMShapeTool camshapeTool_0;

	[CompilerGenerated]
	private UnitPoint unitPoint_0;

	[CompilerGenerated]
	private CloseShapeTool closeShapeTool_0;

	[CompilerGenerated]
	private List<string> list_0;

	[CompilerGenerated]
	private List<string> list_1;

	[CompilerGenerated]
	private List<IDrawObject> list_2;

	[CompilerGenerated]
	private static Func<Edge, bool> func_0;

	[CompilerGenerated]
	private static Func<Edge, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, Edge> func_2;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public CommonCutType CommonCutType
	{
		[CompilerGenerated]
		get
		{
			return commonCutType_0;
		}
		[CompilerGenerated]
		set
		{
			commonCutType_0 = value;
		}
	}

	public CAMShapeTool AssociatedCamShape
	{
		[CompilerGenerated]
		get
		{
			return camshapeTool_0;
		}
		[CompilerGenerated]
		set
		{
			camshapeTool_0 = value;
		}
	}

	public UnitPoint AllotedCenterPoint
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_0;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_0 = value;
		}
	}

	public CloseShapeTool AssociatedCloseShape
	{
		[CompilerGenerated]
		get
		{
			return closeShapeTool_0;
		}
		[CompilerGenerated]
		set
		{
			closeShapeTool_0 = value;
		}
	}

	public List<string> ReflectedLineIds
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	public List<string> IntesectedEdgesIds
	{
		[CompilerGenerated]
		get
		{
			return list_1;
		}
		[CompilerGenerated]
		set
		{
			list_1 = value;
		}
	}

	public IEnumerable<Edge> AvailableEdges => AllEdges.Where((Edge edge_0) => !edge_0.IsAdded);

	public IEnumerable<Edge> AllotedEdges => AllEdges.Where((Edge edge_0) => edge_0.IsAdded);

	public List<IDrawObject> CommonDrawObjs
	{
		[CompilerGenerated]
		get
		{
			return list_2;
		}
		[CompilerGenerated]
		set
		{
			list_2 = value;
		}
	}

	public ShapesMatrixEntry(UnitPoint unitPoint_1, List<string> list_3, CloseShapeTool closeShapeTool_1, CAMShapeTool camshapeTool_1, CommonCutType commonCutType_1, List<string> list_4)
	{
		ShapesMatrixEntry shapesMatrixEntry_0 = this;
		AllotedCenterPoint = unitPoint_1;
		AssociatedCamShape = camshapeTool_1;
		CloseShapeTool closeShapeTool = closeShapeTool_1.Clone() as CloseShapeTool;
		closeShapeTool.Id = closeShapeTool_1.Id;
		for (int i = 0; i < closeShapeTool_1.CloseShapeParam.DrawingObjects.Count; i++)
		{
			closeShapeTool.CloseShapeParam.DrawingObjects[i].Id = closeShapeTool_1.CloseShapeParam.DrawingObjects[i].Id;
		}
		closeShapeTool.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects);
		AssociatedCloseShape = closeShapeTool;
		ReflectedLineIds = list_3;
		Id = Guid.NewGuid().ToString();
		AllEdges = new List<Edge>();
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
		CommonDrawObjs = new List<IDrawObject>();
		if (list_4 != null)
		{
			list = list.Where((IDrawObject idrawObject_0) => !list_4.Contains(idrawObject_0.Id)).ToList();
			IntesectedEdgesIds = list_4;
		}
		list = list.Where((IDrawObject idrawObject_0) => !ReflectedLineIds.Contains(idrawObject_0.Id)).ToList();
		AllEdges = list.Select((IDrawObject idrawObject_0) => new Edge(idrawObject_0)).ToList();
		CommonDrawObjs.AddRange(camshapeTool_1.CAMShapeParam.CommonCutObjects);
		CommonCutType = commonCutType_1;
	}

	public IEnumerable<IDrawObject> GetDrawObjs()
	{
		if (IntesectedEdgesIds != null)
		{
			using (List<string>.Enumerator enumerator = IntesectedEdgesIds.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Func<IDrawObject, bool> func = null;
					string string_0 = enumerator.Current;
					List<IDrawObject> drawingObjects = AssociatedCloseShape.CloseShapeParam.DrawingObjects;
					func = (IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0);
					Enumerable.Count(drawingObjects, func);
				}
			}
			return AssociatedCloseShape.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => !IntesectedEdgesIds.Contains(idrawObject_0.Id));
		}
		return AssociatedCloseShape.CloseShapeParam.DrawingObjects;
	}

	public void AddCommonDrawObjId(string string_1)
	{
		int num = AllEdges.FindIndex((Edge edge_0) => edge_0.DrawObject.Id.Equals(string_1));
		if (num > -1)
		{
			AllEdges.RemoveAt(num);
			IDrawObject item = AssociatedCloseShape.CloseShapeParam.DrawingObjects.Single((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_1));
			CommonDrawObjs.Add(item);
		}
	}

	[CompilerGenerated]
	private static bool smethod_0(Edge edge_0)
	{
		return !edge_0.IsAdded;
	}

	[CompilerGenerated]
	private static bool smethod_1(Edge edge_0)
	{
		return edge_0.IsAdded;
	}

	[CompilerGenerated]
	private bool method_0(IDrawObject idrawObject_0)
	{
		return !ReflectedLineIds.Contains(idrawObject_0.Id);
	}

	[CompilerGenerated]
	private static Edge smethod_2(IDrawObject idrawObject_0)
	{
		return new Edge(idrawObject_0);
	}

	[CompilerGenerated]
	private bool method_1(IDrawObject idrawObject_0)
	{
		return !IntesectedEdgesIds.Contains(idrawObject_0.Id);
	}
}
