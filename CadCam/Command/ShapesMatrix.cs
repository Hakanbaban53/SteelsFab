using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command;

public class ShapesMatrix
{
	[CompilerGenerated]
	private sealed class Class1911
	{
		public UnitPoint unitPoint_0;

		public bool method_0(ShapesMatrixEntry shapesMatrixEntry_0)
		{
			return shapesMatrixEntry_0.AllotedCenterPoint.EqualsInPrecision(unitPoint_0, 0.09);
		}
	}

	[CompilerGenerated]
	private sealed class Class1912
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return unitPoint_1.EqualsInPrecision(unitPoint_0, 0.09);
		}
	}

	[CompilerGenerated]
	private sealed class Class1913
	{
		private sealed class Class1914
		{
			public Class1913 class1913_0;

			public CloseShapeTool closeShapeTool_0;

			public bool method_0(UnitPoint unitPoint_0)
			{
				if (closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1))
				{
					return false;
				}
				return closeShapeTool_0.IsPointInside(unitPoint_0);
			}
		}

		public IEnumerable<UnitPoint> ienumerable_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return ienumerable_0.Any((UnitPoint unitPoint_0) => !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0));
		}
	}

	[CompilerGenerated]
	private List<ShapesMatrixEntry> list_0;

	[CompilerGenerated]
	private CloseShapeTool closeShapeTool_0;

	[CompilerGenerated]
	private List<IDrawObject> list_1;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private List<CloseShapeTool> list_2;

	[CompilerGenerated]
	private List<CloseShapeTool> list_3;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<CloseShapeTool>> func_0;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<CloseShapeTool>> func_1;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<CloseShapeTool>> func_2;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<IDrawObject>> func_3;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, CommonCutType> func_4;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, UnitPoint> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, UnitPoint> func_6;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, CloseShapeTool> func_7;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, CAMShapeTool> func_8;

	public List<ShapesMatrixEntry> ShapesMatrixEntries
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

	public CloseShapeTool OuterCloseshape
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

	public List<IDrawObject> CommonCutObjects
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

	public IEnumerable<CloseShapeTool> InnerCloseShapes => ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects);

	public IEnumerable<CloseShapeTool> MarkingShapes => ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.MarkingShapes);

	public IEnumerable<CloseShapeTool> OpenShapes => ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.OpenShapes);

	public IEnumerable<IDrawObject> InnerShapesCommonCutObjects => ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.CommonCutObjects);

	public IEnumerable<CommonCutType> CommonCutTypes => ShapesMatrixEntries.Select((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.CommonCutType);

	public string DrawingFillColor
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

	public List<CloseShapeTool> Holes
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

	public List<CloseShapeTool> TempHoles
	{
		[CompilerGenerated]
		get
		{
			return list_3;
		}
		[CompilerGenerated]
		set
		{
			list_3 = value;
		}
	}

	public List<UnitPoint> GetOriginalShapeLocations => ShapesMatrixEntries.Select((ShapesMatrixEntry shapesMatrixEntry_0) => new UnitPoint(shapesMatrixEntry_0.AssociatedCloseShape.CurrentLocation.Location)).ToList();

	public List<CAMShapeTool> AllCamShapes => ShapesMatrixEntries.Select((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCamShape).ToList();

	public ShapesMatrix()
	{
		ShapesMatrixEntries = new List<ShapesMatrixEntry>();
		Holes = new List<CloseShapeTool>();
		TempHoles = new List<CloseShapeTool>();
	}

	public void AddShapesMatrixEntry(UnitPoint unitPoint_0, List<string> list_4, CloseShapeTool closeShapeTool_1, CAMShapeTool camshapeTool_0, CommonCutType commonCutType_0, List<string> list_5 = null)
	{
		ShapesMatrixEntries.Add(new ShapesMatrixEntry(unitPoint_0, list_4, closeShapeTool_1, camshapeTool_0, commonCutType_0, list_5));
	}

	public bool CheckIsAllotedCenterPoint(UnitPoint unitPoint_0)
	{
		int num = ShapesMatrixEntries.FindIndex((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllotedCenterPoint.EqualsInPrecision(unitPoint_0, 0.09));
		return num > -1;
	}

	public bool CheckIsAllotedLocation(UnitPoint unitPoint_0)
	{
		int num = GetOriginalShapeLocations.FindIndex((UnitPoint unitPoint_1) => unitPoint_1.EqualsInPrecision(unitPoint_0, 0.09));
		return num > -1;
	}

	public bool IsIntersectWithEntries(CloseShapeTool closeShapeTool_1)
	{
		UnitPoint[] ienumerable_ = closeShapeTool_1.CloseShapeParam.DrawingObjects.Select((IDrawObject idrawObject_0) =>
		{
			if (idrawObject_0 is LineTool)
			{
				LineParameter lineParam = (idrawObject_0 as LineTool).LineParam;
				return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
			}
			if (idrawObject_0 is CurveTool)
			{
				return (idrawObject_0 as CurveTool).CurveParam.ArcCenter;
			}
			return (idrawObject_0 is ArcTool) ? (idrawObject_0 as ArcTool).ArcParam.ArcCenter : idrawObject_0.GetPolylinePoints(isAllPoints: false).Last();
		}).ToArray();
		return IsIntersectWithEntries(ienumerable_);
	}

	public bool IsIntersectWithEntries(IEnumerable<UnitPoint> ienumerable_0)
	{
		return ShapesMatrixEntries.Select((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeOuterLayer).Any((CloseShapeTool closeShapeTool_0) => ienumerable_0.Any((UnitPoint unitPoint_0) => !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0)));
	}

	[CompilerGenerated]
	private static IEnumerable<CloseShapeTool> smethod_0(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects;
	}

	[CompilerGenerated]
	private static IEnumerable<CloseShapeTool> smethod_1(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.MarkingShapes;
	}

	[CompilerGenerated]
	private static IEnumerable<CloseShapeTool> smethod_2(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.OpenShapes;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_3(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.CommonCutObjects;
	}

	[CompilerGenerated]
	private static CommonCutType smethod_4(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.CommonCutType;
	}

	[CompilerGenerated]
	private static UnitPoint smethod_5(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return new UnitPoint(shapesMatrixEntry_0.AssociatedCloseShape.CurrentLocation.Location);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_6(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is LineTool)
		{
			LineParameter lineParam = (idrawObject_0 as LineTool).LineParam;
			return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
		}
		if (idrawObject_0 is CurveTool)
		{
			return (idrawObject_0 as CurveTool).CurveParam.ArcCenter;
		}
		if (idrawObject_0 is ArcTool)
		{
			return (idrawObject_0 as ArcTool).ArcParam.ArcCenter;
		}
		return idrawObject_0.GetPolylinePoints(isAllPoints: false).Last();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_7(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeOuterLayer;
	}

	[CompilerGenerated]
	private static CAMShapeTool smethod_8(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AssociatedCamShape;
	}
}
