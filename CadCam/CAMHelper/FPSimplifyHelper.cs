using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using nkast.Aether.Physics2D.Common;
using nkast.Aether.Physics2D.Common.PolygonManipulation;
using Vector2 = nkast.Aether.Physics2D.Common.Vector2;

namespace SteelsCAM.CadCam.CAMHelper;

public class FPSimplifyHelper
{
	[CompilerGenerated]
	private sealed class Class189
	{
		public Vertices vertices_0;

		private static Converter<UnitPoint, Vector2> converter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		}

		private static Vector2 smethod_0(UnitPoint unitPoint_0)
		{
			return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
		}
	}

	[CompilerGenerated]
	private sealed class Class190
	{
		public Vertices vertices_0;

		private static Converter<UnitPoint, Vector2> converter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			List<UnitPoint> list = idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList();
			vertices_0.AddRange(list.ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		}

		private static Vector2 smethod_0(UnitPoint unitPoint_0)
		{
			return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
		}
	}

	[CompilerGenerated]
	private sealed class Class191
	{
		public Vertices vertices_0;

		private static Converter<UnitPoint, Vector2> converter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			List<UnitPoint> list = idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList();
			list.Remove(list.Last());
			vertices_0.AddRange(list.ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		}

		private static Vector2 smethod_0(UnitPoint unitPoint_0)
		{
			return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
		}
	}

	[CompilerGenerated]
	private sealed class Class192
	{
		public Vertices vertices_0;

		private static Converter<UnitPoint, Vector2> converter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		}

		private static Vector2 smethod_0(UnitPoint unitPoint_0)
		{
			return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
		}
	}

	[CompilerGenerated]
	private sealed class Class193
	{
		public Vertices vertices_0;

		private static Converter<UnitPoint, Vector2> converter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		}

		private static Vector2 smethod_0(UnitPoint unitPoint_0)
		{
			return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
		}
	}

	[CompilerGenerated]
	private sealed class Class194
	{
		public Vertices vertices_0;

		private static Converter<UnitPoint, Vector2> converter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		}

		private static Vector2 smethod_0(UnitPoint unitPoint_0)
		{
			return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
		}
	}

	[CompilerGenerated]
	private sealed class Class195
	{
		public Vertices vertices_0;

		private static Converter<UnitPoint, Vector2> converter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		}

		private static Vector2 smethod_0(UnitPoint unitPoint_0)
		{
			return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
		}
	}

	[CompilerGenerated]
	private sealed class Class196
	{
		public Vertices vertices_0;

		private static Converter<UnitPoint, Vector2> converter_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		}

		private static Vector2 smethod_0(UnitPoint unitPoint_0)
		{
			return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
		}
	}

	[CompilerGenerated]
	private sealed class Class197
	{
		public List<CloseShapeTool> list_0;

		public List<PointOfShape> list_1;

		public IDrawObject idrawObject_0;

		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_1)
		{
			if (idrawObject_1.IsCloseShape)
			{
				list_0.Add(CloseShapeTool.CreateCloseShapeFromDrawObject(idrawObject_1));
			}
			else if (idrawObject_1.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(idrawObject_1.ShapeParam.Points[0], idrawObject_1.ShapeParam.Points[1]) != 0.0)
			{
				smethod_0(list_1, idrawObject_1.Clone());
			}
		}

		public bool method_1(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.PointOfObject.IsConnected(unitPoint_0);
		}

		public bool method_2(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.DrawObject.Id.Equals(idrawObject_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class198
	{
		public Class197 class197_0;

		public List<ShapeHelper.VertexConnection2> points;

		private static Func<ShapeHelper.VertexConnection2, double> func_0;

		public bool method_0(ShapeHelper.VertexConnection2 vertexConnection2_0)
		{
			return vertexConnection2_0.Distance == points.Min((ShapeHelper.VertexConnection2 vertexConnection) => vertexConnection.Distance);
		}

		private static double smethod_0(ShapeHelper.VertexConnection2 vertexConnection2_0)
		{
			return vertexConnection2_0.Distance;
		}
	}

	[CompilerGenerated]
	private sealed class Class199
	{
		public Class197 class197_0;

		public IDrawObject idrawObject_0;

		public bool method_0(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.DrawObject.Id.Equals(idrawObject_0.Id, StringComparison.InvariantCultureIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class Class200
	{
		public List<PolyLineTool> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			if (idrawObject_0.ObjectType != CommonEnums.eShape.Dimension && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.MText)
			{
				UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
				PolyLineTool item = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(polylinePoints)) as PolyLineTool;
				list_0.Add(item);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class201
	{
		public List<ShapeHelperExtended.VertexConnection> list_0;

		private static Func<ShapeHelperExtended.VertexConnection, double> func_0;

		public bool method_0(ShapeHelperExtended.VertexConnection vertexConnection_0)
		{
			return vertexConnection_0.Distance == list_0.Min((ShapeHelperExtended.VertexConnection vertexConnection) => vertexConnection.Distance);
		}

		private static double smethod_0(ShapeHelperExtended.VertexConnection vertexConnection_0)
		{
			return vertexConnection_0.Distance;
		}
	}

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_0;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_1;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_2;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_3;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_4;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_5;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_6;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_7;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_8;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_9;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_10;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_11;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_12;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_13;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_14;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_15;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_16;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_17;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_18;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_19;

	[CompilerGenerated]
	private static Func<Vector2, UnitPoint> func_0;

	[CompilerGenerated]
	private static Func<Vector2, UnitPoint> func_1;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_20;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_21;

	[CompilerGenerated]
	private static Converter<UnitPoint, Vector2> converter_22;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_23;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_24;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_25;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_26;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_27;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_28;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_29;

	[CompilerGenerated]
	private static Converter<Vector2, UnitPoint> converter_30;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_6;

	public static List<PolyLineTool> Simplify(List<PolyLineTool> list_0, float float_0)
	{
		List<PolyLineTool> list = new List<PolyLineTool>();
		foreach (PolyLineTool item in list_0)
		{
			Vertices vertices = new Vertices();
			vertices.AddRange(item.PolyLineParam.PolylinePoints.ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
			Vertices vertices2 = SimplifyTools.DouglasPeuckerSimplify(vertices, float_0);
			list.Add(PolyLineTool.GetPolyLine(vertices2.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y)).ToArray()));
		}
		return list;
	}

	public static IEnumerable<UnitPoint> Simplify(List<UnitPoint> list_0, float float_0)
	{
		Vertices vertices = new Vertices();
		vertices.AddRange(list_0.ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		Vertices vertices2 = SimplifyTools.DouglasPeuckerSimplify(vertices, float_0);
		return vertices2.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
	}

	public static PolyLineTool Simplify(List<IDrawObject> list_0, float float_0)
	{
		Vertices vertices_0 = new Vertices();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		});
		Vertices vertices = SimplifyTools.DouglasPeuckerSimplify(vertices_0, float_0);
		return PolyLineTool.GetPolyLine(vertices.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y)).ToArray());
	}

	public static CloseShapeTool Simplify(CloseShapeTool closeShapeTool_0, float float_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		List<IDrawObject> list2 = new List<IDrawObject>();
		foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			if (drawingObject is CircleTool)
			{
				continue;
			}
			if (drawingObject is LineTool)
			{
				list2.Add(drawingObject);
			}
			else if (drawingObject is PolyLineTool)
			{
				list2.Add(drawingObject);
			}
			else if (drawingObject is ArcTool || drawingObject is CurveTool)
			{
				if (list2.Count > 0)
				{
					list.Add(Simplify(list2, float_0));
				}
				list.Add(drawingObject);
				list2.Clear();
			}
		}
		return CloseShapeTool.CreateCloseShapeFromShapes(list);
	}

	public static IEnumerable<UnitPoint> SimplifyPoints(eFPSimplifyTools eFPSimplifyTools_0, List<UnitPoint> list_0, float float_0)
	{
		switch (eFPSimplifyTools_0)
		{
		case eFPSimplifyTools.DouglasPeucker:
			return SimplifyTools.DouglasPeuckerSimplify(new Vertices(list_0.ConvertAll((UnitPoint unitPoint2) => new Vector2((float)unitPoint2.XWhole, (float)unitPoint2.YWhole))), float_0).ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
		case eFPSimplifyTools.Collinear:
			return SimplifyTools.CollinearSimplify(new Vertices(list_0.ConvertAll((UnitPoint unitPoint2) => new Vector2((float)unitPoint2.XWhole, (float)unitPoint2.YWhole))), float_0).ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
		case eFPSimplifyTools.MergeIdenticalPoints:
			return SimplifyTools.MergeIdenticalPoints(new Vertices(list_0.ConvertAll((UnitPoint unitPoint2) => new Vector2((float)unitPoint2.XWhole, (float)unitPoint2.YWhole)))).ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
		case eFPSimplifyTools.MergeParallelEdges:
			return SimplifyTools.MergeIdenticalPoints(new Vertices(list_0.ConvertAll((UnitPoint unitPoint2) => new Vector2((float)unitPoint2.XWhole, (float)unitPoint2.YWhole)))).ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
		case eFPSimplifyTools.ReduceByArea:
			return SimplifyTools.ReduceByArea(new Vertices(list_0.ConvertAll((UnitPoint unitPoint2) => new Vector2((float)unitPoint2.XWhole, (float)unitPoint2.YWhole))), float_0).ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
		case eFPSimplifyTools.ReduceByDistance:
			return SimplifyTools.ReduceByDistance(new Vertices(list_0.ConvertAll((UnitPoint unitPoint2) => new Vector2((float)unitPoint2.XWhole, (float)unitPoint2.YWhole))), float_0).ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
		case eFPSimplifyTools.ReduceByNth:
			return SimplifyTools.ReduceByNth(new Vertices(list_0.ConvertAll((UnitPoint unitPoint2) => new Vector2((float)unitPoint2.XWhole, (float)unitPoint2.YWhole))), (int)float_0).ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
		case (eFPSimplifyTools)5:
		{
			Vertices source = SimplifyTools.DouglasPeuckerSimplify(new Vertices(list_0.ConvertAll((UnitPoint unitPoint2) => new Vector2((float)unitPoint2.XWhole, (float)unitPoint2.YWhole))), float_0);
			Vector2 item = source.Last();
			UnitPoint unitPoint = new UnitPoint(source.First().X, source.First().Y);
			UnitPoint unitPoint_ = new UnitPoint(item.X, item.Y);
			if (unitPoint.IsConnected(unitPoint_, float_0))
			{
				return from vector2_0 in source.Distinct().Concat(new List<Vector2> { item })
					select new UnitPoint(vector2_0.X, vector2_0.Y);
			}
			return from vector2_0 in source.Distinct()
				select new UnitPoint(vector2_0.X, vector2_0.Y);
		}
		default:
			if (eFPSimplifyTools_0 == eFPSimplifyTools.MergeParallelEdges)
			{
				Vertices vertices = new Vertices(list_0.ConvertAll((UnitPoint unitPoint2) => new Vector2((float)unitPoint2.XWhole, (float)unitPoint2.YWhole)));
				SimplifyTools.MergeParallelEdges(vertices, float_0);
				return SimplifyTools.DouglasPeuckerSimplify(vertices, float_0).ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
			}
			return null;
		}
	}

	public static PolyLineTool DouglasPeuckerSimplifyPoints(List<UnitPoint> list_0, float float_0)
	{
		Vertices vertices = new Vertices();
		vertices.AddRange(list_0.ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		Vertices vertices2 = SimplifyTools.DouglasPeuckerSimplify(vertices, float_0);
		List<UnitPoint> list = vertices2.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
		return PolyLineTool.GetPolyLine(list.ToArray());
	}

	public static List<IDrawObject> DouglasPeuckerSimplify(List<IDrawObject> list_0, float float_0)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		List<IDrawObject> list2 = new List<IDrawObject>();
		List<IDrawObject> list3 = new List<IDrawObject>();
		foreach (IDrawObject item in list_0)
		{
			if (!(item is LineTool) && !(item is PolyLineTool))
			{
				if (list.Count > 0)
				{
					list2.Add(PolyLineTool.GetPolyLine(SimplifyPoints((eFPSimplifyTools)5, list, float_0).ToArray()));
					list.Clear();
				}
				list2.Add(item);
			}
			else
			{
				list.AddRange(item.GetPolylinePoints(isAllPoints: false).ToList());
				list3.Add(item);
			}
		}
		if (list.Count > 0)
		{
			list2.Add(PolyLineTool.GetPolyLine(SimplifyPoints((eFPSimplifyTools)5, list, float_0).ToArray()));
			list.Clear();
		}
		return list2;
	}

	public static PolyLineTool DouglasPeuckerSimplify_OLD(List<IDrawObject> list_0, float float_0)
	{
		Vertices vertices_0 = new Vertices();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			List<UnitPoint> list2 = idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList();
			vertices_0.AddRange(list2.ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		});
		Vertices vertices = SimplifyTools.DouglasPeuckerSimplify(vertices_0, float_0);
		List<UnitPoint> list = vertices.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y));
		list.Add(list.First());
		return PolyLineTool.GetPolyLine(list.ToArray());
	}

	public static PolyLineTool CollinearSimplify(List<IDrawObject> list_0, float float_0)
	{
		Vertices vertices_0 = new Vertices();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			List<UnitPoint> list = idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList();
			list.Remove(list.Last());
			vertices_0.AddRange(list.ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		});
		Vertices vertices = SimplifyTools.CollinearSimplify(vertices_0, float_0);
		return PolyLineTool.GetPolyLine(vertices.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y)).ToArray());
	}

	public static PolyLineTool MergeIdenticalPoints(List<IDrawObject> list_0, float float_0)
	{
		Vertices vertices_0 = new Vertices();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		});
		Vertices vertices = SimplifyTools.MergeIdenticalPoints(vertices_0);
		return PolyLineTool.GetPolyLine(vertices.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y)).ToArray());
	}

	public static PolyLineTool MergeParallelEdges(List<IDrawObject> list_0, float float_0)
	{
		Vertices vertices_0 = new Vertices();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		});
		SimplifyTools.MergeParallelEdges(vertices_0, float_0);
		return PolyLineTool.GetPolyLine(vertices_0.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y)).ToArray());
	}

	public static PolyLineTool ReduceByArea(List<IDrawObject> list_0, float float_0)
	{
		Vertices vertices_0 = new Vertices();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		});
		Vertices vertices = SimplifyTools.ReduceByArea(vertices_0, float_0);
		return PolyLineTool.GetPolyLine(vertices.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y)).ToArray());
	}

	public static PolyLineTool ReduceByDistance(List<IDrawObject> list_0, float float_0)
	{
		Vertices vertices_0 = new Vertices();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		});
		Vertices vertices = SimplifyTools.ReduceByDistance(vertices_0, float_0);
		return PolyLineTool.GetPolyLine(vertices.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y)).ToArray());
	}

	public static PolyLineTool ReduceByNth(List<IDrawObject> list_0, int int_0)
	{
		Vertices vertices_0 = new Vertices();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			vertices_0.AddRange(idrawObject_0.GetPolylinePoints(isAllPoints: false).ToList().ConvertAll((UnitPoint unitPoint_0) => new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole)));
		});
		Vertices vertices = SimplifyTools.ReduceByNth(vertices_0, int_0);
		return PolyLineTool.GetPolyLine(vertices.ConvertAll((Vector2 vector2_0) => new UnitPoint(vector2_0.X, vector2_0.Y)).ToArray());
	}

	public static CAMShapeTool DouglasPeuckerSimplify(CAMShapeTool camshapeTool_0, float float_0)
	{
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
		{
			CloseShapeTool closeShapeTool = DouglasPeuckerSimplify(closedShapeInnerObject, float_0);
			if (closeShapeTool != null)
			{
				list.Add(closeShapeTool);
			}
		}
		List<CloseShapeTool> list2 = new List<CloseShapeTool>();
		foreach (CloseShapeTool markingShape in camshapeTool_0.CAMShapeParam.MarkingShapes)
		{
			CloseShapeTool closeShapeTool2 = DouglasPeuckerSimplify(markingShape, float_0);
			if (closeShapeTool2 != null)
			{
				list2.Add(closeShapeTool2);
			}
		}
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		foreach (CloseShapeTool openShape in camshapeTool_0.CAMShapeParam.OpenShapes)
		{
			CloseShapeTool closeShapeTool3 = DouglasPeuckerSimplify(openShape, float_0);
			if (closeShapeTool3 != null)
			{
				list3.Add(closeShapeTool3);
			}
		}
		CloseShapeTool item = DouglasPeuckerSimplify(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, float_0);
		list.Add(item);
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list, list2, list3);
		cAMShapeTool.Id = camshapeTool_0.Id;
		return cAMShapeTool;
	}

	public static CloseShapeTool DouglasPeuckerSimplify(CloseShapeTool closeShapeTool_0, float float_0)
	{
		List<IDrawObject> list_ = DouglasPeuckerSimplify(closeShapeTool_0.CloseShapeParam.DrawingObjects, float_0);
		return CloseShapeTool.CreateCloseShapeFromShapes(list_);
	}

	public static CloseShapeTool DouglasPeuckerSimplify_OLD(CloseShapeTool closeShapeTool_0, float float_0)
	{
		PolyLineTool item = DouglasPeuckerSimplify_OLD(closeShapeTool_0.CloseShapeParam.DrawingObjects, float_0);
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(item);
		return CloseShapeTool.CreateCloseShapeFromShapes(list);
	}

	public static List<CloseShapeTool> ArrangeShapesInSequence(List<IDrawObject> list_0, double double_0)
	{
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.Marking).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.Dimension).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.Insert).ToList();
		list_0 = list_0.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.MText).ToList();
		List<CloseShapeTool> list_1 = new List<CloseShapeTool>();
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(list_0);
		for (int num = 0; num < list_0.Count; num++)
		{
			IDrawObject drawObject = list_0[num];
			if (drawObject.ObjectType == CommonEnums.eShape.Arc)
			{
				ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
				CurveParameter shapeParam = new CurveParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.Direction);
				list_0[num] = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam);
				list_0[num].ShapeParam.OriginalDrawing = list[num];
			}
		}
		List<PointOfShape> list_2 = new List<PointOfShape>();
		list_0.ForEach((IDrawObject drawObject3) =>
		{
			if (drawObject3.IsCloseShape)
			{
				list_1.Add(CloseShapeTool.CreateCloseShapeFromDrawObject(drawObject3));
			}
			else if (drawObject3.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(drawObject3.ShapeParam.Points[0], drawObject3.ShapeParam.Points[1]) != 0.0)
			{
				smethod_0(list_2, drawObject3.Clone());
			}
		});
		IDrawObject idrawObject_0 = null;
		UnitPoint unitPoint_0 = UnitPoint.Empty;
		CommonEnums.eShapePoints eShapePoints = CommonEnums.eShapePoints.Start;
		CloseShapeTool closeShapeTool = null;
		List<string> list2 = new List<string>();
		while (list_2.Count > 0)
		{
			bool flag = true;
			if (idrawObject_0 == null)
			{
				idrawObject_0 = list_2[0].DrawObject;
				unitPoint_0 = list_2[0].PointOfObject;
				eShapePoints = list_2[0].WhichPoint;
				list_2.RemoveAt(0);
				if (!list2.Contains(idrawObject_0.Id))
				{
					closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(idrawObject_0);
					list_1.Add(closeShapeTool);
					list2.Add(idrawObject_0.Id);
				}
				else
				{
					CloseShapeParameter closeShapeParameter = new CloseShapeParameter();
					closeShapeParameter.DrawingObjects = new List<IDrawObject>();
					CloseShapeParameter shapeParam2 = closeShapeParameter;
					closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.eShape.ClosedShape, shapeParam2);
					list_1.Add(closeShapeTool);
					flag = false;
				}
			}
			int num2 = list_2.FindIndex((PointOfShape pointOfShape_0) => pointOfShape_0.PointOfObject.IsConnected(unitPoint_0));
			if (num2 == -1)
			{
				List<ShapeHelper.VertexConnection2> points = new List<ShapeHelper.VertexConnection2>();
				for (int num3 = 0; num3 < list_2.Count; num3++)
				{
					PointOfShape pointOfShape = list_2[num3];
					double double_1 = double.NaN;
					if (pointOfShape.PointOfObject.IsConnected(unitPoint_0, double_0, ref double_1))
					{
						points.Add(new ShapeHelper.VertexConnection2
						{
							Index = num3,
							Distance = double_1
						});
					}
				}
				ShapeHelper.VertexConnection2 vertexConnection = points.FirstOrDefault((ShapeHelper.VertexConnection2 vertexConnection2_0) => vertexConnection2_0.Distance == points.Min((ShapeHelper.VertexConnection2 vertexConnection2) => vertexConnection2.Distance));
				if (vertexConnection != null)
				{
					num2 = vertexConnection.Index;
				}
			}
			if (num2 != -1)
			{
				IDrawObject idrawObject_1 = list_2[num2].DrawObject;
				if (eShapePoints == list_2[num2].WhichPoint && flag)
				{
					idrawObject_1.ShapeParam.ChangeParameterOrder();
				}
				list_2.RemoveAt(num2);
				if (list_2.Count == 0)
				{
					break;
				}
				int num4 = list_2.FindIndex((PointOfShape pointOfShape_0) => pointOfShape_0.DrawObject.Id.Equals(idrawObject_1.Id, StringComparison.InvariantCultureIgnoreCase));
				if (num4 < 0)
				{
					idrawObject_0 = null;
					continue;
				}
				closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, idrawObject_1);
				PointOfShape pointOfShape2 = list_2[num4];
				idrawObject_0 = pointOfShape2.DrawObject;
				unitPoint_0 = pointOfShape2.PointOfObject;
				if (!flag)
				{
					eShapePoints = pointOfShape2.WhichPoint;
				}
				list_2.Remove(pointOfShape2);
			}
			else
			{
				int num5 = list_2.FindIndex((PointOfShape pointOfShape_0) => pointOfShape_0.DrawObject.Id.Equals(idrawObject_0.Id));
				if (num5 > -1)
				{
					list_2.RemoveAt(num5);
				}
				idrawObject_0 = null;
			}
		}
		foreach (CloseShapeTool item in list_1)
		{
			for (int num6 = 0; num6 < item.CloseShapeParam.DrawingObjects.Count; num6++)
			{
				IDrawObject drawObject2 = item.CloseShapeParam.DrawingObjects[num6];
				if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
				{
					CurveParameter curveParameter = (CurveParameter)drawObject2.ShapeParam;
					if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
					{
						curveParameter.ChangeParameterOrder();
					}
					item.CloseShapeParam.DrawingObjects[num6] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
				}
			}
		}
		return list_1;
	}

	private static void smethod_0(List<PointOfShape> list_0, IDrawObject idrawObject_0)
	{
		PointOfShape pointOfShape = new PointOfShape();
		pointOfShape.DrawObject = idrawObject_0;
		pointOfShape.PointOfObject = idrawObject_0.ShapeParam.Points[0];
		pointOfShape.WhichPoint = CommonEnums.eShapePoints.Start;
		PointOfShape item = pointOfShape;
		list_0.Add(item);
		PointOfShape pointOfShape2 = new PointOfShape();
		pointOfShape2.DrawObject = idrawObject_0;
		pointOfShape2.PointOfObject = idrawObject_0.ShapeParam.Points[idrawObject_0.ShapeParam.Points.Length - 1];
		pointOfShape2.WhichPoint = CommonEnums.eShapePoints.End;
		PointOfShape item2 = pointOfShape2;
		list_0.Add(item2);
	}

	public static void ArrangeShapesInStartEndFormat(ref List<IDrawObject> list_0)
	{
		List<PolyLineTool> list_1 = new List<PolyLineTool>();
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			if (idrawObject_0.ObjectType != CommonEnums.eShape.Dimension && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.MText)
			{
				UnitPoint[] polylinePoints = idrawObject_0.GetPolylinePoints(isAllPoints: false);
				PolyLineTool item = ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(polylinePoints)) as PolyLineTool;
				list_1.Add(item);
			}
		});
		for (int num = 0; num < list_1.Count - 1; num++)
		{
			PolyLineTool polyLineTool_ = list_1[num];
			PolyLineTool polyLineTool_2 = list_1[(num + 1) % list_1.Count];
			bool flag = smethod_1(ref polyLineTool_, ref polyLineTool_2);
			int num2 = num;
			while (!flag)
			{
				num2++;
				if (num2 > list_1.Count)
				{
					break;
				}
				polyLineTool_2 = list_1[(num2 + 1) % list_1.Count];
				flag = smethod_1(ref polyLineTool_, ref polyLineTool_2);
			}
			if (flag)
			{
				list_1.Remove(polyLineTool_2);
				list_1.Insert(num + 1, polyLineTool_2);
			}
		}
		list_0.Clear();
		list_1.ForEach(list_0.Add);
	}

	private static bool smethod_1(ref PolyLineTool polyLineTool_0, ref PolyLineTool polyLineTool_1)
	{
		if (!polyLineTool_1.GetBoundingRectWOThreshold().IntersectsWith(polyLineTool_1.GetBoundingRectWOThreshold()))
		{
			return false;
		}
		UnitPoint[] polylinePoints = polyLineTool_0.GetPolylinePoints(isAllPoints: false);
		UnitPoint[] polylinePoints2 = polyLineTool_1.GetPolylinePoints(isAllPoints: false);
		if (polylinePoints.Last().IsConnected(polylinePoints2.Last()))
		{
			polyLineTool_1.PolyLineParam.PolylinePoints = polylinePoints2.Reverse().ToList();
			return true;
		}
		if (polylinePoints.Last().IsConnected(polylinePoints2.First()))
		{
			return true;
		}
		if (polylinePoints.First().IsConnected(polylinePoints2.First()))
		{
			polyLineTool_0.PolyLineParam.PolylinePoints = polylinePoints.Reverse().ToList();
			return true;
		}
		if (polylinePoints.First().IsConnected(polylinePoints2.Last()))
		{
			polyLineTool_0.PolyLineParam.PolylinePoints = polylinePoints.Reverse().ToList();
			polyLineTool_1.PolyLineParam.PolylinePoints = polylinePoints2.Reverse().ToList();
			return true;
		}
		List<ShapeHelperExtended.VertexConnection> list_0 = new List<ShapeHelperExtended.VertexConnection>();
		double double_ = double.NaN;
		if (polylinePoints.First().IsConnected(polylinePoints2.Last(), CommonConstants.ArrangeTolerance, ref double_))
		{
			list_0.Add(new ShapeHelperExtended.VertexConnection
			{
				Type = ShapeHelperExtended.VertexConnection.ConnectionType.StartEnd,
				Distance = double_
			});
		}
		if (polylinePoints.First().IsConnected(polylinePoints2.First(), CommonConstants.ArrangeTolerance, ref double_))
		{
			list_0.Add(new ShapeHelperExtended.VertexConnection
			{
				Type = ShapeHelperExtended.VertexConnection.ConnectionType.StartStart,
				Distance = double_
			});
		}
		if (polylinePoints.Last().IsConnected(polylinePoints2.Last(), CommonConstants.ArrangeTolerance, ref double_))
		{
			list_0.Add(new ShapeHelperExtended.VertexConnection
			{
				Type = ShapeHelperExtended.VertexConnection.ConnectionType.EndEnd,
				Distance = double_
			});
		}
		if (polylinePoints.Last().IsConnected(polylinePoints2.First(), CommonConstants.ArrangeTolerance, ref double_))
		{
			list_0.Add(new ShapeHelperExtended.VertexConnection
			{
				Type = ShapeHelperExtended.VertexConnection.ConnectionType.EndStart,
				Distance = double_
			});
		}
		if (list_0.Count == 0)
		{
			return false;
		}
		ShapeHelperExtended.VertexConnection vertexConnection = list_0.FirstOrDefault((ShapeHelperExtended.VertexConnection vertexConnection_0) => vertexConnection_0.Distance == list_0.Min((ShapeHelperExtended.VertexConnection vertexConnection2) => vertexConnection2.Distance));
		if (vertexConnection == null)
		{
			return false;
		}
		switch (vertexConnection.Type)
		{
		case ShapeHelperExtended.VertexConnection.ConnectionType.StartStart:
			polyLineTool_0.PolyLineParam.PolylinePoints = polylinePoints.Reverse().ToList();
			break;
		case ShapeHelperExtended.VertexConnection.ConnectionType.StartEnd:
			polyLineTool_0.PolyLineParam.PolylinePoints = polylinePoints.Reverse().ToList();
			polyLineTool_1.PolyLineParam.PolylinePoints = polylinePoints2.Reverse().ToList();
			break;
		case ShapeHelperExtended.VertexConnection.ConnectionType.EndEnd:
			polyLineTool_1.PolyLineParam.PolylinePoints = polylinePoints2.Reverse().ToList();
			break;
		}
		return true;
	}

	[CompilerGenerated]
	private static Vector2 smethod_2(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_3(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static Vector2 smethod_4(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_5(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_6(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_7(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static Vector2 smethod_8(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_9(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static Vector2 smethod_10(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_11(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static Vector2 smethod_12(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_13(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static Vector2 smethod_14(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_15(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static Vector2 smethod_16(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_17(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static Vector2 smethod_18(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_19(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static Vector2 smethod_20(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static Vector2 smethod_21(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_22(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_23(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static Vector2 smethod_24(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_25(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static Vector2 smethod_26(UnitPoint unitPoint_0)
	{
		return new Vector2((float)unitPoint_0.XWhole, (float)unitPoint_0.YWhole);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_27(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_28(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_29(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_30(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_31(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_32(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_33(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_34(Vector2 vector2_0)
	{
		return new UnitPoint(vector2_0.X, vector2_0.Y);
	}

	[CompilerGenerated]
	private static bool smethod_35(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_36(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_37(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Dimension;
	}

	[CompilerGenerated]
	private static bool smethod_38(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Insert;
	}

	[CompilerGenerated]
	private static bool smethod_39(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.MText;
	}
}
