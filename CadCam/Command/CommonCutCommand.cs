using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Media;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class CommonCutCommand : BaseCommand
{
	public delegate void AutoCommonCutPartCutOrderPostEventHandler();

	[CompilerGenerated]
	private sealed class Class1867
	{
		private sealed class Class1868
		{
			public Class1867 class1867_0;

			public string string_0;

			public bool method_0(IDrawObject idrawObject_0)
			{
				return idrawObject_0.Id.Equals(string_0);
			}
		}

		public CloseShapeTool closeShapeTool_0;

		public HashSet<string> hashSet_0;

		public IEnumerable<IDrawObject> method_0(string string_0)
		{
			return closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Equals(hashSet_0.First());
		}
	}

	[CompilerGenerated]
	private sealed class Class1869
	{
		public Class1867 class1867_0;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public List<Edge> method_0(ShapesMatrixEntry shapesMatrixEntry_0)
		{
			return shapesMatrixEntry_0.AllEdges.Where((Edge edge_0) =>
			{
				if (edge_0.StartPoint.IsEqual(unitPoint_0) && edge_0.EndPoint.IsEqual(unitPoint_1))
				{
					return true;
				}
				return edge_0.StartPoint.IsEqual(unitPoint_1) && edge_0.EndPoint.IsEqual(unitPoint_0);
			}).ToList();
		}

		public bool method_1(Edge edge_0)
		{
			if (edge_0.StartPoint.IsEqual(unitPoint_0) && edge_0.EndPoint.IsEqual(unitPoint_1))
			{
				return true;
			}
			if (edge_0.StartPoint.IsEqual(unitPoint_1))
			{
				return edge_0.EndPoint.IsEqual(unitPoint_0);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1870
	{
		public Class1869 class1869_0;

		public Class1867 class1867_0;

		public KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0;

		public void method_0(Edge edge_0)
		{
			KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = keyValuePair_0;
			keyValuePair.Key.AddCommonDrawObjId(edge_0.DrawObject.Id);
			edge_0.IsAdded = true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1871
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1872
	{
		public int int_0;

		public bool method_0(int int_1)
		{
			return int_1 != int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1873
	{
		public CAMShapeTool camshapeTool_0;

		public LightLineParameter travLightLine;

		public bool method_0(LineTool lineTool_0)
		{
			LightLineParameter lightLineParameter_ = LightLineParameter.NewLine(lineTool_0.LineParam);
			return LineLineIntersectionOnly(lightLineParameter_, travLightLine, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer) == IntersectionDetectionHelper.IntersectionResult.Intersection;
		}
	}

	[CompilerGenerated]
	private sealed class Class1874
	{
		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			if (lineTool_1.LineParam.StartPoint.IsConnected(lineTool_0.LineParam.StartPoint))
			{
				return lineTool_1.LineParam.EndPoint.IsConnected(lineTool_0.LineParam.EndPoint);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1875
	{
		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			if (lineTool_1.LineParam.StartPoint.IsConnected(lineTool_0.LineParam.StartPoint))
			{
				return lineTool_1.LineParam.EndPoint.IsConnected(lineTool_0.LineParam.EndPoint);
			}
			return false;
		}

		public bool method_1(LineTool lineTool_1)
		{
			if (lineTool_1.LineParam.StartPoint.IsConnected(lineTool_0.LineParam.StartPoint))
			{
				return lineTool_1.LineParam.EndPoint.IsConnected(lineTool_0.LineParam.EndPoint);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1876
	{
		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			if (lineTool_1.LineParam.StartPoint.IsConnected(lineTool_0.LineParam.StartPoint))
			{
				return lineTool_1.LineParam.EndPoint.IsConnected(lineTool_0.LineParam.EndPoint);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1877
	{
		public double double_0;

		public UnitPoint unitPoint_0;

		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			return lineTool_1 != lineTool_0;
		}

		public bool method_1(LineTool lineTool_1)
		{
			return LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint) % 180.0 == double_0;
		}

		public double method_2(UnitPoint unitPoint_1)
		{
			return Math.Abs(unitPoint_1.XWhole - unitPoint_0.XWhole);
		}

		public double method_3(UnitPoint unitPoint_1)
		{
			return Math.Abs(unitPoint_1.YWhole - unitPoint_0.YWhole);
		}
	}

	[CompilerGenerated]
	private sealed class Class1878
	{
		public Class1877 class1877_0;

		public double double_0;

		public double double_1;

		public bool method_0(LineTool lineTool_0)
		{
			if (!smethod_8(double_0, double_1, lineTool_0.LineParam.StartPoint.YWhole) && !smethod_8(double_0, double_1, lineTool_0.LineParam.EndPoint.YWhole))
			{
				if (lineTool_0.LineParam.StartPoint.YWhole <= double_0 && !(lineTool_0.LineParam.EndPoint.YWhole < double_1))
				{
					return true;
				}
				if (lineTool_0.LineParam.EndPoint.YWhole <= double_0)
				{
					return lineTool_0.LineParam.StartPoint.YWhole >= double_1;
				}
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1879
	{
		public Class1877 class1877_0;

		public double double_0;

		public double double_1;

		public bool method_0(LineTool lineTool_0)
		{
			if (!smethod_8(double_0, double_1, lineTool_0.LineParam.StartPoint.XWhole) && !smethod_8(double_0, double_1, lineTool_0.LineParam.EndPoint.XWhole))
			{
				if (lineTool_0.LineParam.StartPoint.XWhole <= double_0)
				{
					return lineTool_0.LineParam.EndPoint.XWhole >= double_1;
				}
				return false;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1880
	{
		public CloseShapeTool closeShapeTool_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return unitPoint_0.EqualsInPrecision4(closeShapeTool_0.CenterOfGravityPoint);
		}
	}

	[CompilerGenerated]
	private sealed class Class1881
	{
		private sealed class Class1882
		{
			public Class1881 class1881_0;

			public Edge edge;

			public bool method_0(CloseShapeTool closeShapeTool_0)
			{
				if (!closeShapeTool_0.IsPointOn(edge.StartPoint, bool_0: true))
				{
					return closeShapeTool_0.IsPointOn(edge.EndPoint, bool_0: true);
				}
				return true;
			}
		}

		public IEnumerable<CloseShapeTool> ienumerable_0;

		public bool method_0(Edge edge_0)
		{
			return ienumerable_0.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(edge_0.StartPoint, bool_0: true) || closeShapeTool_0.IsPointOn(edge_0.EndPoint, bool_0: true));
		}
	}

	[CompilerGenerated]
	private sealed class Class1883
	{
		public Class1881 class1881_0;

		public Edge edge_0;

		public PolyLineTool polyLineTool_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.IsPointOn(edge_0.EndPoint, bool_0: true);
		}

		public bool method_1(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.IsPointOn(edge_0.StartPoint, bool_0: true);
		}

		public bool method_2(Edge edge_1)
		{
			return edge_1.Id.Equals(edge_0.Id);
		}

		public bool method_3(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.IsPointOn(polyLineTool_0.PolyLineParam.Points.First(), bool_0: true);
		}

		public bool method_4(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.IsPointOn(polyLineTool_0.PolyLineParam.Points.Last(), bool_0: true);
		}
	}

	[CompilerGenerated]
	private sealed class Class1884
	{
		public Class1883 class1883_0;

		public Class1881 class1881_0;

		public Edge edge_0;

		public string string_0;

		public Edge edge_1;

		public Edge method_0(Edge edge_2)
		{
			if (edge_2.Id.Equals(string_0))
			{
				return null;
			}
			if (edge_2.StartPoint.EqualsInPrecision(edge_0.EndPoint, 0.01))
			{
				edge_2.StartPoint = edge_0.EndPoint;
				return edge_2;
			}
			if (edge_2.EndPoint.EqualsInPrecision(edge_0.EndPoint, 0.01))
			{
				edge_2.SwapDirection();
				edge_2.StartPoint = edge_0.EndPoint;
				return edge_2;
			}
			return null;
		}

		public Edge method_1(Edge edge_2, Edge edge_3)
		{
			double num = smethod_29(edge_0, edge_2);
			double num2 = smethod_29(edge_0, edge_3);
			double double_ = LineHelper.LineAngle(edge_0.StartPoint, edge_0.EndPoint);
			double double_2 = LineHelper.LineAngle(edge_2.StartPoint, edge_2.EndPoint);
			double double_3 = LineHelper.LineAngle(edge_3.StartPoint, edge_3.EndPoint);
			if (double_2.EqualsInPrecision4(double_))
			{
				return edge_2;
			}
			if (double_3.EqualsInPrecision4(double_))
			{
				return edge_3;
			}
			if ((Math.Round(num, 3) % 180.0).EqualsInPrecision(0.0, 0.1))
			{
				return edge_2;
			}
			if ((Math.Round(num2, 3) % 180.0).EqualsInPrecision(0.0, 0.1))
			{
				return edge_3;
			}
			if (num < num2)
			{
				return edge_3;
			}
			return edge_2;
		}

		public bool method_2(Edge edge_2)
		{
			return edge_2.Id.Equals(edge_1.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1885
	{
		public Edge edge_0;

		public List<string> list_0;

		public bool method_0(Edge edge_1)
		{
			return edge_1.Id.Equals(edge_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1886
	{
		public Class1885 class1885_0;

		public Edge edge_0;

		public string string_0;

		public Edge edge_1;

		public bool method_0(Edge edge_2)
		{
			if (!edge_2.Id.Equals(string_0))
			{
				return !class1885_0.list_0.Contains(edge_2.Id);
			}
			return false;
		}

		public Edge method_1(Edge edge_2)
		{
			if (edge_2.StartPoint.EqualsInPrecision(edge_0.EndPoint, 0.01))
			{
				edge_2.StartPoint = edge_0.EndPoint;
				return edge_2;
			}
			if (edge_2.EndPoint.EqualsInPrecision(edge_0.EndPoint, 0.01))
			{
				edge_2.SwapDirection();
				edge_2.StartPoint = edge_0.EndPoint;
				return edge_2;
			}
			return null;
		}

		public Edge method_2(Edge edge_2, Edge edge_3)
		{
			double num = smethod_29(edge_0, edge_2);
			double num2 = smethod_29(edge_0, edge_3);
			if (num <= num2)
			{
				return edge_2;
			}
			return edge_3;
		}

		public bool method_3(Edge edge_2)
		{
			return edge_2.Id.Equals(edge_1.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1887
	{
		public CommonCutShapeDetails commonCutShapeDetails_0;

		public List<LineTool> list_0;
	}

	[CompilerGenerated]
	private sealed class Class1888
	{
		private sealed class Class1889
		{
			public Class1888 class1888_0;

			public Class1887 class1887_0;

			public string string_0;

			public bool method_0(IDrawObject idrawObject_0)
			{
				return idrawObject_0.Id.Equals(string_0);
			}
		}

		public Class1887 class1887_0;

		public List<IDrawObject> list_0;

		public void method_0(string string_0)
		{
			Class1887 class1887_0 = this.class1887_0;
			int num = list_0.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
			if (num != -1)
			{
				list_0.RemoveAt(num);
				this.class1887_0.commonCutShapeDetails_0.CollidableEdges.Add(this.class1887_0.list_0[num].Id);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1890
	{
		public string string_0;

		public string string_1;

		public RectangleF rectangleF_0;

		public KeyValuePair<string, UnitPoint> keyValuePair_0;

		public bool method_0(KeyValuePair<string, UnitPoint> keyValuePair_1)
		{
			return rectangleF_0.ContainsIn4Precision(keyValuePair_1.Value.XWhole, keyValuePair_1.Value.YWhole);
		}

		public bool method_1(KeyValuePair<string, UnitPoint> keyValuePair_1)
		{
			if (!keyValuePair_1.Key.Equals(string_0))
			{
				return !keyValuePair_1.Key.Equals(string_1);
			}
			return false;
		}

		public bool method_2(string string_2)
		{
			return string_2.Equals(keyValuePair_0.Key);
		}

		public bool method_3(KeyValuePair<string, UnitPoint> keyValuePair_1)
		{
			return keyValuePair_1.Key.Equals(keyValuePair_0.Key);
		}
	}

	[CompilerGenerated]
	private sealed class Class1891
	{
		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			return lineTool_1.Id.Equals(lineTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1892
	{
		public Class1891 class1891_0;

		public LineTool lineTool_0;

		public string string_0;

		public LineTool lineTool_1;

		public LineTool method_0(LineTool lineTool_2)
		{
			if (lineTool_2.Id.Equals(string_0))
			{
				return null;
			}
			if (lineTool_2.LineParam.StartPoint.EqualsInPrecision(lineTool_0.LineParam.EndPoint, 0.01))
			{
				LineTool line = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_2.LineParam.EndPoint));
				line.Id = lineTool_2.Id;
				return line;
			}
			if (lineTool_2.LineParam.EndPoint.EqualsInPrecision(lineTool_0.LineParam.EndPoint, 0.01))
			{
				LineTool line2 = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_2.LineParam.StartPoint));
				line2.Id = lineTool_2.Id;
				return line2;
			}
			return null;
		}

		public LineTool method_1(LineTool lineTool_2, LineTool lineTool_3)
		{
			double num = smethod_28(lineTool_2.LineParam.StartPoint, lineTool_2.LineParam.EndPoint, lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
			num = (360.0 + num) % 360.0;
			double num2 = smethod_28(lineTool_3.LineParam.StartPoint, lineTool_3.LineParam.EndPoint, lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
			num2 = (360.0 + num2) % 360.0;
			if (num <= num2)
			{
				return lineTool_2;
			}
			return lineTool_3;
		}

		public bool method_2(LineTool lineTool_2)
		{
			return lineTool_2.Id.Equals(lineTool_1.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1893
	{
		public LineTool lineTool_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Equals(lineTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1894
	{
		public LineParameter l1;

		public bool method_0(LineTool lineTool_0)
		{
			return l1.EndPoint.IsEqual(lineTool_0.LineParam.StartPoint);
		}
	}

	[CompilerGenerated]
	private sealed class Class1895
	{
		public RectangleF rectangleF_0;

		public bool method_0(ShapesMatrixEntry shapesMatrixEntry_0)
		{
			return shapesMatrixEntry_0.AssociatedCloseShape.BoundingBox.IntersectsWith(rectangleF_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1896
	{
		public Class1895 class1895_0;

		public List<string> list_0;

		public List<string> list_1;

		public UnitPoint[] unitPoint_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return list_0.Contains(idrawObject_0.Id);
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return list_1.Contains(idrawObject_0.Id);
		}

		public bool method_2(LineTool lineTool_0)
		{
			if (LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[0], 0.001))
			{
				return LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[1], 0.001);
			}
			return false;
		}

		public bool method_3(LineTool lineTool_0)
		{
			if (LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[0], 0.001))
			{
				return LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[1], 0.001);
			}
			return false;
		}

		public bool method_4(IDrawObject idrawObject_0)
		{
			return list_1.Contains(idrawObject_0.Id);
		}

		public bool method_5(Edge edge_0)
		{
			return list_0.Contains(edge_0.DrawObject.Id);
		}

		public bool method_6(IDrawObject idrawObject_0)
		{
			return list_0.Contains(idrawObject_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1897
	{
		private sealed class Class1898
		{
			public Class1897 class1897_0;

			public Class1895 class1895_0;

			public string string_0;

			public bool method_0(IDrawObject idrawObject_0)
			{
				return idrawObject_0.Id.Equals(string_0);
			}
		}

		public Class1895 class1895_0;

		public List<string> list_0;

		public CloseShapeTool closeShapeTool_0;

		public IEnumerable<IDrawObject> method_0(string string_0)
		{
			Class1895 class1895_0 = this.class1895_0;
			return closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Equals(list_0.First());
		}
	}

	[CompilerGenerated]
	private sealed class Class1899
	{
		public Class1897 class1897_0;

		public Class1895 class1895_0;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public List<Edge> method_0(ShapesMatrixEntry shapesMatrixEntry_0)
		{
			return shapesMatrixEntry_0.AllEdges.Where((Edge edge_0) =>
			{
				if (edge_0.StartPoint.IsEqual(unitPoint_0) && edge_0.EndPoint.IsEqual(unitPoint_1))
				{
					return true;
				}
				return edge_0.StartPoint.IsEqual(unitPoint_1) && edge_0.EndPoint.IsEqual(unitPoint_0);
			}).ToList();
		}

		public bool method_1(Edge edge_0)
		{
			if (edge_0.StartPoint.IsEqual(unitPoint_0) && edge_0.EndPoint.IsEqual(unitPoint_1))
			{
				return true;
			}
			if (edge_0.StartPoint.IsEqual(unitPoint_1))
			{
				return edge_0.EndPoint.IsEqual(unitPoint_0);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1900
	{
		public Class1899 class1899_0;

		public Class1897 class1897_0;

		public Class1895 class1895_0;

		public KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0;

		public void method_0(Edge edge_0)
		{
			KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = keyValuePair_0;
			keyValuePair.Key.AddCommonDrawObjId(edge_0.DrawObject.Id);
			edge_0.IsAdded = true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1901
	{
		public Class1897 class1897_0;

		public Class1895 class1895_0;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public bool method_0(Edge edge_0)
		{
			if (edge_0.StartPoint.IsEqual(unitPoint_0) && edge_0.EndPoint.IsEqual(unitPoint_1))
			{
				return true;
			}
			if (edge_0.StartPoint.IsEqual(unitPoint_1))
			{
				return edge_0.EndPoint.IsEqual(unitPoint_0);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1902
	{
		public RectangleF rectangleF_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.BoundingBox.IntersectsWith(rectangleF_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1903
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return unitPoint_1.EqualsInPrecision(unitPoint_0, 0.01);
		}

		public bool method_1(UnitPoint unitPoint_1)
		{
			return unitPoint_1.EqualsInPrecision(unitPoint_0, 0.01);
		}
	}

	[CompilerGenerated]
	private sealed class Class1904
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return smethod_23(unitPoint_1, unitPoint_0, 0.001);
		}

		public bool method_1(UnitPoint unitPoint_1)
		{
			return smethod_23(unitPoint_1, unitPoint_0, 0.001);
		}
	}

	[CompilerGenerated]
	private sealed class Class1905
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return smethod_23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
		}

		public bool method_1(UnitPoint unitPoint_1)
		{
			return !smethod_23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
		}

		public bool method_2(UnitPoint unitPoint_1)
		{
			return smethod_23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
		}
	}

	[CompilerGenerated]
	private sealed class Class1906
	{
		public double double_0;

		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.RotateShape(0.0 - double_0, unitPoint_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			idrawObject_0.RotateShape(double_0, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1907
	{
		public List<Edge> list_0;

		public void method_0(LineTool lineTool_0)
		{
			list_0.Add(new Edge(lineTool_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class1908
	{
		public int int_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_40(closeShapeTool_0.CloseShapeParam.DrawingObjects, int_0);
			closeShapeTool_0.ForceUpdate();
		}
	}

	private const double double_0 = 0.01;

	private const int int_0 = 3;

	private const int int_1 = 9;

	private const int int_2 = 10;

	private const int int_3 = 11;

	private const double double_1 = 0.01;

	private const double double_2 = 0.01;

	private const double double_3 = 1E-05;

	private ShapesMatrix shapesMatrix_0;

	private bool bool_3;

	private CAMShapeTool camshapeTool_0;

	private RectangleF rectangleF_0;

	private int int_4;

	private UnitPoint unitPoint_1 = UnitPoint.Empty;

	private bool bool_4;

	private bool bool_5;

	private RectangleF rectangleF_1;

	private int int_5 = -1;

	private static double double_4;

	private static double double_5;

	private AutoCommonCutPartCutOrderPostEventHandler autoCommonCutPartCutOrderPostEventHandler_0;

	[CompilerGenerated]
	private CommonEnums.ManualCommonCutType manualCommonCutType_0;

	[CompilerGenerated]
	private CommonEnums.ManualCommonCutLevel manualCommonCutLevel_0;

	[CompilerGenerated]
	private static Func<LineTool, double> func_0;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, ShapesMatrixEntry> func_1;

	[CompilerGenerated]
	private static Func<KeyValuePair<ShapesMatrixEntry, List<Edge>>, bool> func_2;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<Edge>> func_3;

	[CompilerGenerated]
	private static Action<IDrawObject> action_0;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<Edge>> func_4;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_6;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_1;

	[CompilerGenerated]
	private static Action<IDrawObject> action_2;

	[CompilerGenerated]
	private static Action<IDrawObject> action_3;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_7;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_8;

	[CompilerGenerated]
	private static Func<IDrawObject, RectangleF> func_9;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, bool> func_10;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_11;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_12;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_13;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_14;

	[CompilerGenerated]
	private static Func<IDrawObject, RectangleF> func_15;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, bool> func_16;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_17;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_18;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_19;

	[CompilerGenerated]
	private static Func<LineTool, UnitPoint> func_20;

	[CompilerGenerated]
	private static Func<LineTool, UnitPoint> func_21;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_22;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<Edge>> func_23;

	[CompilerGenerated]
	private static Func<Edge, bool> func_24;

	[CompilerGenerated]
	private static Func<Edge, double> func_25;

	[CompilerGenerated]
	private static Func<Edge, double> func_26;

	[CompilerGenerated]
	private static Func<Edge, bool> func_27;

	[CompilerGenerated]
	private static Func<Edge, bool> func_28;

	[CompilerGenerated]
	private static Func<Edge, bool> func_29;

	[CompilerGenerated]
	private static Func<Edge, IDrawObject> func_30;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<UnitPoint>> func_31;

	[CompilerGenerated]
	private static Action<Edge> action_4;

	[CompilerGenerated]
	private static Func<Edge, bool> func_32;

	[CompilerGenerated]
	private static Func<IDrawObject, Edge> func_33;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<Edge>> func_34;

	[CompilerGenerated]
	private static Func<Edge, IDrawObject> func_35;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_36;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<CloseShapeTool>> func_37;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<Edge>> func_38;

	[CompilerGenerated]
	private static Func<Edge, double> func_39;

	[CompilerGenerated]
	private static Func<Edge, double> func_40;

	[CompilerGenerated]
	private static Func<Edge, bool> func_41;

	[CompilerGenerated]
	private static Func<Edge, IDrawObject> func_42;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_5;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_6;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_43;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_44;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_45;

	[CompilerGenerated]
	private static Func<LineTool, double> func_46;

	[CompilerGenerated]
	private static Func<LineTool, double> func_47;

	[CompilerGenerated]
	private static Func<LineTool, bool> func_48;

	[CompilerGenerated]
	private static Func<List<string>, IEnumerable<string>> func_49;

	[CompilerGenerated]
	private static Func<IDrawObject, IEnumerable<UnitPoint>> func_50;

	[CompilerGenerated]
	private static Func<IDrawObject, IEnumerable<UnitPoint>> func_51;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_52;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_53;

	[CompilerGenerated]
	private static Func<Class1918, LineTool> func_54;

	[CompilerGenerated]
	private static Func<Class1918, bool> func_55;

	[CompilerGenerated]
	private static Func<Class1918, string> func_56;

	[CompilerGenerated]
	private static Func<Class1918, LineTool> func_57;

	[CompilerGenerated]
	private static Func<Class1918, Edge> func_58;

	[CompilerGenerated]
	private static Func<Class1918, bool> func_59;

	[CompilerGenerated]
	private static Func<Class1918, string> func_60;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, ShapesMatrixEntry> func_61;

	[CompilerGenerated]
	private static Func<KeyValuePair<ShapesMatrixEntry, List<Edge>>, bool> func_62;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_63;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_64;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_65;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_66;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_67;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_68;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_69;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_70;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<IDrawObject>> func_71;

	public CommonEnums.ManualCommonCutType ManualCommonCutType
	{
		[CompilerGenerated]
		get
		{
			return manualCommonCutType_0;
		}
		[CompilerGenerated]
		set
		{
			manualCommonCutType_0 = value;
		}
	}

	public CommonEnums.ManualCommonCutLevel ManualCommonCutLevel
	{
		[CompilerGenerated]
		get
		{
			return manualCommonCutLevel_0;
		}
		[CompilerGenerated]
		set
		{
			manualCommonCutLevel_0 = value;
		}
	}

	public event AutoCommonCutPartCutOrderPostEventHandler AutoCommonCutEventHandler
	{
		add
		{
			AutoCommonCutPartCutOrderPostEventHandler autoCommonCutPartCutOrderPostEventHandler = autoCommonCutPartCutOrderPostEventHandler_0;
			AutoCommonCutPartCutOrderPostEventHandler autoCommonCutPartCutOrderPostEventHandler2;
			do
			{
				autoCommonCutPartCutOrderPostEventHandler2 = autoCommonCutPartCutOrderPostEventHandler;
				AutoCommonCutPartCutOrderPostEventHandler value2 = (AutoCommonCutPartCutOrderPostEventHandler)Delegate.Combine(autoCommonCutPartCutOrderPostEventHandler2, value);
				autoCommonCutPartCutOrderPostEventHandler = Interlocked.CompareExchange(ref autoCommonCutPartCutOrderPostEventHandler_0, value2, autoCommonCutPartCutOrderPostEventHandler2);
			}
			while ((object)autoCommonCutPartCutOrderPostEventHandler != autoCommonCutPartCutOrderPostEventHandler2);
		}
		remove
		{
			AutoCommonCutPartCutOrderPostEventHandler autoCommonCutPartCutOrderPostEventHandler = autoCommonCutPartCutOrderPostEventHandler_0;
			AutoCommonCutPartCutOrderPostEventHandler autoCommonCutPartCutOrderPostEventHandler2;
			do
			{
				autoCommonCutPartCutOrderPostEventHandler2 = autoCommonCutPartCutOrderPostEventHandler;
				AutoCommonCutPartCutOrderPostEventHandler value2 = (AutoCommonCutPartCutOrderPostEventHandler)Delegate.Remove(autoCommonCutPartCutOrderPostEventHandler2, value);
				autoCommonCutPartCutOrderPostEventHandler = Interlocked.CompareExchange(ref autoCommonCutPartCutOrderPostEventHandler_0, value2, autoCommonCutPartCutOrderPostEventHandler2);
			}
			while ((object)autoCommonCutPartCutOrderPostEventHandler != autoCommonCutPartCutOrderPostEventHandler2);
		}
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			if (CurrentCanvas.DataModel.SelectedCount == 0)
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				CurrentCanvas.SetCommand(new NoneCommand());
				return;
			}
			ManualCommonCutType = CommonEnums.ManualCommonCutType.RotationFirst;
			ManualCommonCutLevel = CommonEnums.ManualCommonCutLevel.SingleLine;
			CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelect;
			method_2();
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!CanExecute())
		{
			return;
		}
		MousePoint = mousePoint;
		switch (commandSenderType)
		{
		case CommandEnums.CommandSenderType.MouseMove:
			if (CurrentOperationStatus == CommandEnums.CommandStatus.CommonCutEdgeSelected)
			{
				if (!bool_3)
				{
					method_3();
					bool_3 = true;
				}
				else
				{
					method_4();
				}
			}
			break;
		case CommandEnums.CommandSenderType.MouseUp:
			method_0();
			break;
		}
		CurrentCanvas.DoInvalidate();
		CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		Execute(mousePoint, commandSenderType);
	}

	public static Dictionary<CAMShapeTool, List<CommonCutType>> GetAutoCommonCutShapes(CAMShapeTool camshapeTool_1)
	{
		Dictionary<CAMShapeTool, List<CommonCutType>> dictionary = new Dictionary<CAMShapeTool, List<CommonCutType>>();
		Configuration configuration = Configuration.GetConfiguration();
		ShapesMatrix shapesMatrix = new ShapesMatrix();
		if (camshapeTool_1 == null)
		{
			return null;
		}
		shapesMatrix.DrawingFillColor = camshapeTool_1.DrawingFillColor;
		camshapeTool_1 = smethod_14(camshapeTool_1);
		if (camshapeTool_1 == null)
		{
			return null;
		}
		camshapeTool_1 = smethod_39(camshapeTool_1.Clone() as CAMShapeTool, 3);
		camshapeTool_1.DrawingFillColor = shapesMatrix.DrawingFillColor;
		CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
		List<LineTool> source = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>().ToList();
		source = source.OrderByDescending((LineTool lineTool_1) => (lineTool_1.ShapeParam as LineParameter).Length).ToList();
		for (int num = 0; num < source.Count; num++)
		{
			try
			{
				CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
				shapesMatrix = new ShapesMatrix();
				shapesMatrix.DrawingFillColor = camshapeTool_2.DrawingFillColor;
				NormalCommonCut normalCommonCut = new NormalCommonCut();
				normalCommonCut.ModifiedShape = camshapeTool_1.Clone() as CAMShapeTool;
				normalCommonCut.OriginalShape = camshapeTool_1.Clone() as CAMShapeTool;
				NormalCommonCut normalCommonCut2 = normalCommonCut;
				shapesMatrix.AddShapesMatrixEntry(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, new List<string>(), camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_1, normalCommonCut2);
				LineTool lineTool = source[num];
				LineTool lineTool2 = lineTool.Clone() as LineTool;
				lineTool2.Id = lineTool.Id;
				GetMirroredShape(ref camshapeTool_2, lineTool2);
				CloseShapeTool closeShapeTool_0 = CloseShapeTool.GetClosedShape(camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configuration.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
				if (closeShapeTool_0 == null)
				{
					continue;
				}
				camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0;
				HashSet<string> hashSet_0 = new HashSet<string>();
				List<CloseShapeTool> list = new List<CloseShapeTool>();
				list.Add(closedShapeOuterLayer);
				if (!smethod_18(list, closeShapeTool_0, ref hashSet_0))
				{
					continue;
				}
				List<string> list2 = new List<string>();
				if (hashSet_0.Count > 1)
				{
					list2.AddRange(hashSet_0);
					int num2 = 0;
					foreach (IDrawObject item in list2.SelectMany((string string_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0))))
					{
						LineTool lineTool3 = item as LineTool;
						UnitPoint unitPoint_0 = lineTool3.LineParam.StartPoint;
						UnitPoint unitPoint_1 = lineTool3.LineParam.EndPoint;
						Dictionary<ShapesMatrixEntry, List<Edge>> source2 = shapesMatrix.ShapesMatrixEntries.ToDictionary((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0, (ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges.Where((Edge edge_0) =>
						{
							if (edge_0.StartPoint.IsEqual(unitPoint_0) && edge_0.EndPoint.IsEqual(unitPoint_1))
							{
								return true;
							}
							return edge_0.StartPoint.IsEqual(unitPoint_1) && edge_0.EndPoint.IsEqual(unitPoint_0);
						}).ToList());
						using IEnumerator<KeyValuePair<ShapesMatrixEntry, List<Edge>>> enumerator2 = source2.Where((KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair2) => keyValuePair2.Value.Count > 0).GetEnumerator();
						while (enumerator2.MoveNext())
						{
							Action<Edge> action = null;
							KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0 = enumerator2.Current;
							KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = keyValuePair_0;
							List<Edge> value = keyValuePair.Value;
							action = (Edge edge_0) =>
							{
								KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair2 = keyValuePair_0;
								keyValuePair2.Key.AddCommonDrawObjId(edge_0.DrawObject.Id);
								edge_0.IsAdded = true;
							};
							value.ForEach(action);
							num2++;
						}
					}
					if (num2 >= list2.Count)
					{
						goto IL_0405;
					}
					continue;
				}
				if (hashSet_0.Count > 0)
				{
					int num3 = closeShapeTool_0.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(hashSet_0.First()));
					if (num3 > -1)
					{
						list2.Add(closeShapeTool_0.CloseShapeParam.DrawingObjects[num3].Id);
					}
				}
				shapesMatrix.ShapesMatrixEntries.Last().AddCommonDrawObjId(lineTool.Id);
				goto IL_0405;
				IL_0405:
				MirroredCommonCut mirroredCommonCut = new MirroredCommonCut();
				mirroredCommonCut.ModifiedShape = camshapeTool_2.Clone() as CAMShapeTool;
				mirroredCommonCut.OriginalShape = camshapeTool_1.Clone() as CAMShapeTool;
				mirroredCommonCut.RefLine = lineTool2;
				mirroredCommonCut.Parent = normalCommonCut2;
				MirroredCommonCut commonCutType_ = mirroredCommonCut;
				shapesMatrix.AddShapesMatrixEntry(closeShapeTool_0.CenterOfGravityPoint, list2, closeShapeTool_0, camshapeTool_2, commonCutType_, hashSet_0.ToList());
				smethod_12(shapesMatrix);
				if (shapesMatrix.OuterCloseshape != null)
				{
					smethod_11(shapesMatrix);
					smethod_10(shapesMatrix);
					CAMShapeTool cAMShapeTool = smethod_13(shapesMatrix);
					if (cAMShapeTool != null && !dictionary.ContainsKey(cAMShapeTool))
					{
						dictionary.Add(cAMShapeTool, shapesMatrix.CommonCutTypes.ToList());
					}
				}
			}
			catch (Exception exception_)
			{
				ExceptionHelper.LogError(exception_);
			}
		}
		return dictionary;
	}

	private void method_0()
	{
		switch (CurrentOperationStatus)
		{
		case CommandEnums.CommandStatus.CommonCutEdgeSelect:
		{
			if (!(CurrentCanvas is WPFCamCanvas wpfcamCanvas_))
			{
				break;
			}
			IDrawObject drawObject = CurrentCanvas.DataModel.SelectedObjects.ToList().First();
			CAMShapeTool camshapeTool_ = drawObject as CAMShapeTool;
			if (method_1(camshapeTool_, wpfcamCanvas_))
			{
				CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
				if (!bool_3)
				{
					method_3();
					bool_3 = true;
				}
			}
			break;
		}
		case CommandEnums.CommandStatus.CommonCutEdgeSelected:
			if (bool_3)
			{
				method_5();
			}
			CurrentOperationStatus = CommandEnums.CommandStatus.None;
			break;
		}
	}

	private bool method_1(CAMShapeTool camshapeTool_1, WPFCamCanvas wpfcamCanvas_0)
	{
		if (camshapeTool_1 == null)
		{
			return false;
		}
		LineTool[] array = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>().ToArray();
		int num = 0;
		while (true)
		{
			if (num < array.Length)
			{
				LineTool lineTool = array[num];
				if (lineTool != null && lineTool.PointInObject(wpfcamCanvas_0, MousePoint))
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		int_5 = num;
		return true;
	}

	private void method_2()
	{
		shapesMatrix_0 = new ShapesMatrix();
		List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
		if (list.Count == 0)
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		if (CurrentCanvas is WPFCadCanvas)
		{
			CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
			if (cAMShapeTool == null || cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
			{
				return;
			}
		}
		bool_3 = false;
		CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelect;
	}

	private void method_3()
	{
		shapesMatrix_0 = new ShapesMatrix();
		List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
		if (list.Count == 0)
		{
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		CAMShapeTool cAMShapeTool;
		if (CurrentCanvas is WPFCadCanvas)
		{
			cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
			if (cAMShapeTool == null || cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer == null)
			{
				return;
			}
		}
		else
		{
			cAMShapeTool = list.First() as CAMShapeTool;
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_2(0.01))
			{
				bool_5 = true;
			}
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_3(0.01))
			{
				bool_4 = true;
			}
			unitPoint_1 = new UnitPoint(cAMShapeTool.CurrentLocation.Location);
			shapesMatrix_0.DrawingFillColor = cAMShapeTool.DrawingFillColor;
			object data = cAMShapeTool.Data;
			cAMShapeTool = smethod_14(cAMShapeTool);
			if (cAMShapeTool == null)
			{
				CurrentCanvas.SetCommand(new NoneCommand());
				return;
			}
			cAMShapeTool.Data = data;
		}
		CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
		this.camshapeTool_0 = cAMShapeTool;
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		method_1(this.camshapeTool_0, wPFCamCanvas);
		this.camshapeTool_0 = smethod_39(this.camshapeTool_0.Clone() as CAMShapeTool, 3);
		CAMShapeTool camshapeTool_0 = list.First() as CAMShapeTool;
		string string_ = Convert.ToString(camshapeTool_0.Data);
		IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(string_, wPFCamCanvas);
		if (partInfoFromData != null)
		{
			partInfoFromData.UpdateNestedPartQuantity(-1, wPFCamCanvas.CurrentSheetReplicateCount);
			int_4 = PartPanelHelper.GetRemainingShapeCount(partInfoFromData, wPFCamCanvas.CurrentSheetReplicateCount);
			wPFCamCanvas.ToolPath.RemoveAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == camshapeTool_0.UniqueID);
			CurrentCanvas.DataModel.DeleteSelectedObjects();
			Configuration configuration = Configuration.GetConfiguration();
			double num = configuration.SheetWidth - configuration.SheetLeftMargin - configuration.SheetRightMargin;
			double num2 = configuration.SheetHeight - configuration.SheetTopMargin - configuration.SheetBottomMargin;
			double sheetLeftMargin = configuration.SheetLeftMargin;
			double sheetTopMargin = configuration.SheetTopMargin;
			rectangleF_1 = new RectangleF(sheetLeftMargin, sheetTopMargin, num, num2);
			rectangleF_0 = RectangleF.Empty;
			bool_3 = true;
			if (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst)
			{
				CAMShapeTool cAMShapeTool2 = this.camshapeTool_0.Clone() as CAMShapeTool;
				LineTool lineTool = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(int_5);
				LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
				double_4 = smethod_7(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer, lineTool, bool_6: true);
				double_5 = smethod_7(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer, lineTool, bool_6: false);
			}
		}
	}

	private void method_4()
	{
		try
		{
			if (method_7(shapesMatrix_0) && shapesMatrix_0.ShapesMatrixEntries.Count > 0)
			{
				method_8(shapesMatrix_0);
				CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
				shapesMatrix_0.AllCamShapes.ForEach((CAMShapeTool camshapeTool_1) =>
				{
					CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camshapeTool_1.Clone());
				});
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
			CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
			shapesMatrix_0.ShapesMatrixEntries.Clear();
		}
	}

	private void method_5()
	{
		CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
		if (CurrentCanvas is WPFCamCanvas)
		{
			if (shapesMatrix_0.ShapesMatrixEntries.Count == 0)
			{
				NormalCommonCut normalCommonCut = new NormalCommonCut();
				normalCommonCut.ModifiedShape = camshapeTool_0.Clone() as CAMShapeTool;
				normalCommonCut.OriginalShape = camshapeTool_0.Clone() as CAMShapeTool;
				NormalCommonCut commonCutType_ = normalCommonCut;
				shapesMatrix_0.AddShapesMatrixEntry(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, new List<string>(), camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0, commonCutType_);
				camshapeTool_0.DrawingFillColor = shapesMatrix_0.DrawingFillColor;
			}
			else
			{
				foreach (Edge item2 in shapesMatrix_0.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges))
				{
					item2.IsAdded = false;
				}
				smethod_12(shapesMatrix_0);
				if (shapesMatrix_0.OuterCloseshape == null)
				{
					CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
					shapesMatrix_0.ShapesMatrixEntries.Clear();
					CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camshapeTool_0);
					return;
				}
				smethod_11(shapesMatrix_0);
				smethod_10(shapesMatrix_0);
			}
			CAMShapeTool cAMShapeTool = smethod_13(shapesMatrix_0);
			if (cAMShapeTool == null)
			{
				return;
			}
			cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
			string fileName = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
			new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, fileName);
			CAMShapeTool cAMShapeTool2 = camshapeTool_0;
			int count = shapesMatrix_0.ShapesMatrixEntries.Count;
			CAMShapeTool cAMShapeTool3 = cAMShapeTool;
			WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
			if (count == 0)
			{
				return;
			}
			if (cAMShapeTool3 != null)
			{
				int num = 1;
				List<object> list = new List<object>();
				int num2 = count;
				string item = cAMShapeTool2.Data as string;
				if (cAMShapeTool2.CAMShapeParam.CommonCutObjects.Count > 0)
				{
					CommonCutPartInfo commonCutPartInfo = PartPanelHelper.GetPartInfoFromData(cAMShapeTool2.Data as string, wPFCamCanvas) as CommonCutPartInfo;
					num = commonCutPartInfo.ParentParts.Values.ElementAt(0);
					item = commonCutPartInfo.ParentParts.Keys.Last().Data;
				}
				for (int num3 = 0; num3 < num2 * num; num3++)
				{
					list.Add(item);
				}
				CommonCutPartInfo commonCutPartInfo2 = PartPanelHelper.CreateCommonCutPart(cAMShapeTool3, list, shapesMatrix_0.CommonCutTypes.ToList(), wPFCamCanvas);
				bool flag = false;
				if (!unitPoint_1.IsEmpty)
				{
					wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
					CAMShapeTool cAMShapeTool4 = cAMShapeTool.Clone() as CAMShapeTool;
					cAMShapeTool4.UpdateMeasurementsAndLocation();
					wPFCamCanvas.DataModel.AddObject(wPFCamCanvas.DataModel.ActiveLayer, cAMShapeTool4);
					commonCutPartInfo2.UpdateNestedPartQuantity(1, wPFCamCanvas.CurrentSheetReplicateCount);
					wPFCamCanvas.DataModel.RemoveSelectedObjects();
					wPFCamCanvas.DataModel.ActiveDrawingObjects.ForEach((IDrawObject idrawObject_0) =>
					{
						idrawObject_0.IsSelected = false;
					});
					wPFCamCanvas.PartsCollection.Add(commonCutPartInfo2);
					LeadHelper.SetAutoCommonCutCuttingOrder(ref cAMShapeTool4, wPFCamCanvas);
					wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
					flag = true;
					autoCommonCutPartCutOrderPostEventHandler_0();
				}
				if (!flag)
				{
					wPFCamCanvas.PartsCollection.Add(commonCutPartInfo2);
				}
			}
		}
		CurrentCanvas.SetCommand(new NoneCommand());
	}

	private bool method_6()
	{
		UnitPoint unitPoint_ = smethod_38(rectangleF_1, MousePoint);
		RectangleF rectangleF_ = smethod_9(camshapeTool_0, unitPoint_);
		if (!rectangleF_.Equals(rectangleF_0))
		{
			if (!rectangleF_1.ContainsIn4Precision(rectangleF_))
			{
				rectangleF_ = smethod_37(rectangleF_1, rectangleF_);
			}
			rectangleF_0 = rectangleF_;
			return true;
		}
		return false;
	}

	private bool method_7(ShapesMatrix shapesMatrix_1)
	{
		return ManualCommonCutLevel switch
		{
			CommonEnums.ManualCommonCutLevel.MultipleLines => method_9(shapesMatrix_1), 
			CommonEnums.ManualCommonCutLevel.SingleLine => method_11(shapesMatrix_1), 
			_ => false, 
		};
	}

	private void method_8(ShapesMatrix shapesMatrix_1)
	{
		foreach (Edge item in shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges))
		{
			item.IsAdded = false;
		}
		smethod_12(shapesMatrix_1);
		if (shapesMatrix_1.OuterCloseshape == null)
		{
			if (ManualCommonCutLevel == CommonEnums.ManualCommonCutLevel.SingleLine)
			{
				shapesMatrix_1.ShapesMatrixEntries.Remove(shapesMatrix_1.ShapesMatrixEntries.Last());
			}
			else
			{
				shapesMatrix_1.ShapesMatrixEntries.RemoveRange(1, shapesMatrix_1.ShapesMatrixEntries.Count - 1);
			}
		}
	}

	private bool method_9(ShapesMatrix shapesMatrix_1)
	{
		if (!method_6())
		{
			return false;
		}
		shapesMatrix_0.ShapesMatrixEntries.Clear();
		NormalCommonCut normalCommonCut = new NormalCommonCut();
		normalCommonCut.ModifiedShape = camshapeTool_0.Clone() as CAMShapeTool;
		normalCommonCut.OriginalShape = camshapeTool_0.Clone() as CAMShapeTool;
		NormalCommonCut commonCutType_ = normalCommonCut;
		shapesMatrix_0.AddShapesMatrixEntry(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, new List<string>(), camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0, commonCutType_);
		CAMShapeTool associatedCamShape = shapesMatrix_1.ShapesMatrixEntries.First().AssociatedCamShape;
		bool bool_ = associatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0;
		RectangleF rectangleF_ = rectangleF_0;
		rectangleF_.Inflate(1.0, 1.0);
		method_10(shapesMatrix_1.ShapesMatrixEntries.First().CommonCutType, rectangleF_, shapesMatrix_1, bool_);
		return true;
	}

	private void method_10(CommonCutType commonCutType_0, RectangleF rectangleF_2, ShapesMatrix shapesMatrix_1, bool bool_6)
	{
		CAMShapeTool modifiedShape = commonCutType_0.ModifiedShape;
		_ = modifiedShape.CenterOfGravityPoint;
		List<CommonCutType> list = new List<CommonCutType>();
		Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
		List<IDrawObject> list2 = modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).ToList();
		IDrawObject item = list2[int_5];
		list2 = list2.OrderByDescending((IDrawObject idrawObject_0) => (idrawObject_0.ShapeParam as LineParameter).Length).ToList();
		int int_0 = list2.IndexOf(item);
		List<int> list3 = new List<int>();
		if (int_0 != -1)
		{
			list3.Add(int_0);
			list3.AddRange(from num in Enumerable.Range(0, list2.Count)
				where num != int_0
				select num);
		}
		else
		{
			list3.AddRange(Enumerable.Range(0, list2.Count));
		}
		List<IDrawObject> list_ = smethod_3(modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		foreach (int item2 in list3)
		{
			IDrawObject drawObject = list2[item2];
			foreach (CommonCutType item3 in method_14(modifiedShape, drawObject as LineTool, list_))
			{
				CAMShapeTool modifiedShape2 = item3.ModifiedShape;
				CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
				if (closeShapeTool == null)
				{
					continue;
				}
				modifiedShape2.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
				if (!rectangleF_2.ContainsIn4Precision(closeShapeTool.BoundingBox))
				{
					continue;
				}
				if (shapesMatrix_1.ShapesMatrixEntries.Count >= int_4)
				{
					break;
				}
				if ((!shapesMatrix_1.CheckIsAllotedCenterPoint(closeShapeTool.CenterOfGravityPoint) || !shapesMatrix_1.CheckIsAllotedLocation(new UnitPoint(closeShapeTool.CurrentLocation.Location))) && (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst || !shapesMatrix_1.IsIntersectWithEntries(closeShapeTool)))
				{
					HashSet<string> hashSet_ = new HashSet<string>();
					bool bool_7 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
					HashSet<string> hashSet_2 = new HashSet<string>();
					List<string> list_2 = new List<string>();
					modifiedShape2 = modifiedShape2.Clone() as CAMShapeTool;
					if (smethod_17(shapesMatrix_1.ShapesMatrixEntries, closeShapeTool, ref hashSet_, ref hashSet_2, ref list_2, drawObject.Id, bool_7, bool_6))
					{
						list.Add(item3);
						item3.Parent = commonCutType_0;
						shapesMatrix_1.AddShapesMatrixEntry(closeShapeTool.CenterOfGravityPoint, list_2, closeShapeTool, modifiedShape2, item3, hashSet_.Union(hashSet_2).ToList());
						break;
					}
				}
			}
		}
		list.Reverse();
		foreach (CommonCutType item4 in list)
		{
			if (shapesMatrix_1.ShapesMatrixEntries.Count < int_4)
			{
				method_10(item4, rectangleF_2, shapesMatrix_1, bool_6);
				continue;
			}
			break;
		}
	}

	private bool method_11(ShapesMatrix shapesMatrix_1)
	{
		if (shapesMatrix_1.ShapesMatrixEntries.Count > 0)
		{
			int num = shapesMatrix_1.ShapesMatrixEntries.FindIndex((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCloseShape.IsPointInside(MousePoint));
			if (num != -1)
			{
				int num2 = shapesMatrix_1.ShapesMatrixEntries.Count - (num + 1);
				if (num2 > 0)
				{
					shapesMatrix_1.ShapesMatrixEntries.RemoveRange(num + 1, num2);
				}
				return true;
			}
		}
		else
		{
			NormalCommonCut normalCommonCut = new NormalCommonCut();
			normalCommonCut.ModifiedShape = camshapeTool_0.Clone() as CAMShapeTool;
			normalCommonCut.OriginalShape = camshapeTool_0.Clone() as CAMShapeTool;
			NormalCommonCut commonCutType_ = normalCommonCut;
			shapesMatrix_0.AddShapesMatrixEntry(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, new List<string>(), camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool_0, commonCutType_);
		}
		CAMShapeTool associatedCamShape = shapesMatrix_1.ShapesMatrixEntries.Last().AssociatedCamShape;
		bool bool_ = associatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0;
		RectangleF rectangleF_ = rectangleF_0;
		rectangleF_.Inflate(1.0, 1.0);
		method_12(shapesMatrix_1.ShapesMatrixEntries.Last().CommonCutType, rectangleF_, shapesMatrix_1, bool_);
		return true;
	}

	private void method_12(CommonCutType commonCutType_0, RectangleF rectangleF_2, ShapesMatrix shapesMatrix_1, bool bool_6)
	{
		CAMShapeTool camshapeTool_0 = commonCutType_0.ModifiedShape;
		UnitPoint centerOfGravityPoint = camshapeTool_0.CenterOfGravityPoint;
		List<CommonCutType> list = new List<CommonCutType>();
		Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
		IEnumerable<LineTool> source = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>();
		LightLineParameter travLightLine = LightLineParameter.NewLine(new LineParameter(centerOfGravityPoint, MousePoint));
		source = source.Where((LineTool lineTool_0) =>
		{
			LightLineParameter lightLineParameter_ = LightLineParameter.NewLine(lineTool_0.LineParam);
			return LineLineIntersectionOnly(lightLineParameter_, travLightLine, camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer) == IntersectionDetectionHelper.IntersectionResult.Intersection;
		}).ToList();
		List<IDrawObject> list_ = smethod_3(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		foreach (LineTool item in source)
		{
			foreach (CommonCutType item2 in method_14(camshapeTool_0, item as LineTool, list_))
			{
				CAMShapeTool modifiedShape = item2.ModifiedShape;
				CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
				if (closeShapeTool == null)
				{
					continue;
				}
				modifiedShape.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
				RectangleF boundingBox = closeShapeTool.BoundingBox;
				boundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
				if (!boundingBox.ContainsIn4Precision(MousePoint.X, MousePoint.Y))
				{
					continue;
				}
				if (shapesMatrix_1.ShapesMatrixEntries.Count >= int_4)
				{
					break;
				}
				if ((!shapesMatrix_1.CheckIsAllotedCenterPoint(closeShapeTool.CenterOfGravityPoint) || !shapesMatrix_1.CheckIsAllotedLocation(new UnitPoint(closeShapeTool.CurrentLocation.Location))) && (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst || !shapesMatrix_1.IsIntersectWithEntries(closeShapeTool)))
				{
					HashSet<string> hashSet_ = new HashSet<string>();
					bool bool_7 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
					HashSet<string> hashSet_2 = new HashSet<string>();
					List<string> list_2 = new List<string>();
					modifiedShape = modifiedShape.Clone() as CAMShapeTool;
					if (smethod_17(shapesMatrix_1.ShapesMatrixEntries, closeShapeTool, ref hashSet_, ref hashSet_2, ref list_2, item.Id, bool_7, bool_6))
					{
						list.Add(item2);
						item2.Parent = commonCutType_0;
						shapesMatrix_1.AddShapesMatrixEntry(closeShapeTool.CenterOfGravityPoint, list_2, closeShapeTool, modifiedShape, item2, hashSet_.Union(hashSet_2).ToList());
						break;
					}
				}
			}
		}
	}

	private List<CAMShapeTool> method_13(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_0)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		LineTool lineTool = lineTool_1.Clone() as LineTool;
		cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		lineTool = lineTool_1.Clone() as LineTool;
		lineTool.Id = lineTool_1.Id;
		GetMirroredShape(ref cAMShapeTool, lineTool);
		if (cAMShapeTool != null)
		{
			list.Add(cAMShapeTool);
		}
		cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		lineTool = lineTool_1.Clone() as LineTool;
		if (!bool_5 || !bool_4)
		{
			lineTool.Id = lineTool_1.Id;
			cAMShapeTool = smethod_0(cAMShapeTool, lineTool);
			if (cAMShapeTool != null)
			{
				bool flag = true;
				if (list.Count > 0)
				{
					CloseShapeTool closedShapeOuterLayer = list.First().CAMShapeParam.ClosedShapeOuterLayer;
					CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
					UnitPoint unitPoint = new UnitPoint(closedShapeOuterLayer2.CurrentLocation.Location);
					UnitPoint unitPoint2 = new UnitPoint(closedShapeOuterLayer.CurrentLocation.Location);
					if (unitPoint.IsConnected(unitPoint2, 0.001))
					{
						closedShapeOuterLayer2.SetCenterOfGravity();
						closedShapeOuterLayer.SetCenterOfGravity();
						UnitPoint unitPoint3 = new UnitPoint(0.0, 0.0) - closedShapeOuterLayer2.CenterOfGravityPoint;
						UnitPoint centerOfGravityPoint = closedShapeOuterLayer.CenterOfGravityPoint;
						if (unitPoint3.EqualsInPrecision(centerOfGravityPoint, 0.1))
						{
							flag = false;
						}
					}
				}
				if (flag)
				{
					list.Add(cAMShapeTool);
				}
			}
		}
		return list;
	}

	private List<CommonCutType> method_14(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_0)
	{
		return ManualCommonCutType switch
		{
			CommonEnums.ManualCommonCutType.MirrorFirst => method_15(camshapeTool_1, lineTool_1, list_0), 
			CommonEnums.ManualCommonCutType.RotationFirst => method_16(camshapeTool_1, lineTool_1, list_0), 
			CommonEnums.ManualCommonCutType.MovementFirst => method_17(camshapeTool_1, lineTool_1, list_0), 
			_ => method_15(camshapeTool_1, lineTool_1, list_0), 
		};
	}

	private List<CommonCutType> method_15(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_0)
	{
		List<CommonCutType> list = new List<CommonCutType>();
		CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
		LineTool lineTool = lineTool_1.Clone() as LineTool;
		lineTool.Id = lineTool_1.Id;
		GetMirroredShape(ref camshapeTool_2, lineTool);
		camshapeTool_2.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			closeShapeTool_0.ForceUpdate();
		});
		if (camshapeTool_2 != null)
		{
			list.Add(new MirroredCommonCut
			{
				RefLine = lineTool,
				ModifiedShape = (camshapeTool_2.Clone() as CAMShapeTool),
				OriginalShape = (camshapeTool_1.Clone() as CAMShapeTool)
			});
		}
		camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
		lineTool = lineTool_1.Clone() as LineTool;
		if (!bool_5 || !bool_4)
		{
			lineTool.Id = lineTool_1.Id;
			camshapeTool_2 = smethod_0(camshapeTool_2, lineTool);
			if (camshapeTool_2 != null)
			{
				bool flag = true;
				if (list.Count > 0)
				{
					CloseShapeTool closedShapeOuterLayer = list.First().ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer;
					CloseShapeTool closedShapeOuterLayer2 = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer;
					UnitPoint unitPoint = new UnitPoint(closedShapeOuterLayer2.CurrentLocation.Location);
					UnitPoint unitPoint2 = new UnitPoint(closedShapeOuterLayer.CurrentLocation.Location);
					if (unitPoint.IsConnected(unitPoint2, 0.001))
					{
						closedShapeOuterLayer2.SetCenterOfGravity();
						closedShapeOuterLayer.SetCenterOfGravity();
						UnitPoint unitPoint3 = new UnitPoint(0.0, 0.0) - closedShapeOuterLayer2.CenterOfGravityPoint;
						UnitPoint centerOfGravityPoint = closedShapeOuterLayer.CenterOfGravityPoint;
						if (unitPoint3.EqualsInPrecision(centerOfGravityPoint, 0.1))
						{
							flag = false;
						}
					}
				}
				if (flag)
				{
					list.Add(new RotatedCommonCut
					{
						RefPoint = camshapeTool_1.CenterOfGravityPoint,
						Angle = 180.0,
						ModifiedShape = (camshapeTool_2.Clone() as CAMShapeTool),
						OriginalShape = (camshapeTool_1.Clone() as CAMShapeTool)
					});
				}
			}
		}
		return list;
	}

	private List<CommonCutType> method_16(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_0)
	{
		List<CommonCutType> list = new List<CommonCutType>();
		CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
		LineTool lineTool = lineTool_1.Clone() as LineTool;
		if (!bool_5 || !bool_4)
		{
			lineTool.Id = lineTool_1.Id;
			camshapeTool_2 = smethod_0(camshapeTool_2, lineTool);
			if (camshapeTool_2 != null)
			{
				list.Add(new RotatedCommonCut
				{
					RefPoint = camshapeTool_1.CenterOfGravityPoint,
					Angle = 180.0,
					ModifiedShape = (camshapeTool_2.Clone() as CAMShapeTool),
					OriginalShape = (camshapeTool_1.Clone() as CAMShapeTool)
				});
			}
		}
		camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
		lineTool = lineTool_1.Clone() as LineTool;
		lineTool.Id = lineTool_1.Id;
		GetMirroredShape(ref camshapeTool_2, lineTool);
		if (camshapeTool_2 != null)
		{
			if (list.Count > 0)
			{
				CloseShapeTool closedShapeOuterLayer = list.First().ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer;
				CloseShapeTool closedShapeOuterLayer2 = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer;
				UnitPoint unitPoint = new UnitPoint(closedShapeOuterLayer.CurrentLocation.Location);
				UnitPoint unitPoint2 = new UnitPoint(closedShapeOuterLayer2.CurrentLocation.Location);
				if (unitPoint.IsConnected(unitPoint2, 0.001))
				{
					closedShapeOuterLayer.SetCenterOfGravity();
					closedShapeOuterLayer2.SetCenterOfGravity();
					UnitPoint unitPoint3 = new UnitPoint(0.0, 0.0) - closedShapeOuterLayer.CenterOfGravityPoint;
					UnitPoint centerOfGravityPoint = closedShapeOuterLayer2.CenterOfGravityPoint;
					if (unitPoint3.EqualsInPrecision(centerOfGravityPoint, 0.1))
					{
						list.Clear();
					}
				}
			}
			list.Add(new MirroredCommonCut
			{
				RefLine = lineTool,
				ModifiedShape = (camshapeTool_2.Clone() as CAMShapeTool),
				OriginalShape = (camshapeTool_1.Clone() as CAMShapeTool)
			});
		}
		return list;
	}

	private List<CommonCutType> method_17(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_0)
	{
		List<CommonCutType> list = new List<CommonCutType>();
		CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
		LineTool lineTool = lineTool_1.Clone() as LineTool;
		lineTool.Id = lineTool_1.Id;
		camshapeTool_2 = smethod_5(camshapeTool_2, lineTool);
		if (camshapeTool_2 != null)
		{
			list.Add(new NormalCommonCut
			{
				ModifiedShape = (camshapeTool_2.Clone() as CAMShapeTool),
				OriginalShape = (camshapeTool_1.Clone() as CAMShapeTool)
			});
		}
		LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
		CAMShapeTool camshapeTool_3 = camshapeTool_1.Clone() as CAMShapeTool;
		LineTool lineTool2 = lineTool_1.Clone() as LineTool;
		lineTool2.Id = lineTool_1.Id;
		foreach (CAMShapeTool item in smethod_6(camshapeTool_3, lineTool2))
		{
			if (item != null)
			{
				list.Insert(0, new NormalCommonCut
				{
					ModifiedShape = (item.Clone() as CAMShapeTool),
					OriginalShape = (camshapeTool_1.Clone() as CAMShapeTool)
				});
			}
		}
		return list;
	}

	private static CAMShapeTool smethod_0(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
	{
		CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
		LineTool lineTool = (from lineTool3 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
			where lineTool3.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool3.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
			select lineTool3).FirstOrDefault();
		if (lineTool == null)
		{
			return null;
		}
		int index = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.IndexOf(lineTool);
		CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		cAMShapeTool.RotateShape(180.0, camshapeTool_1.CenterOfGravityPoint);
		LineTool lineTool2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects[index] as LineTool;
		UnitPoint offSet = lineTool.LineParam.StartPoint - lineTool2.LineParam.EndPoint;
		cAMShapeTool.Move(offSet);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			if (idrawObject_0 is LineTool)
			{
				idrawObject_0.ShapeParam.ChangeParameterOrder();
			}
		});
		return cAMShapeTool;
	}

	private static CAMShapeTool smethod_1(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(list_0);
		LineTool lineTool = (from lineTool3 in list_0.OfType<LineTool>()
			where lineTool3.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool3.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
			select lineTool3).FirstOrDefault();
		if (lineTool == null)
		{
			return null;
		}
		list.Remove(lineTool);
		CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		int num = list_0.IndexOf(lineTool);
		int count = list_0.Count;
		cAMShapeTool.RotateShape(180.0, camshapeTool_1.CenterOfGravityPoint);
		LineTool lineTool2;
		if (!smethod_2(list_0, lineTool))
		{
			LineTool item = (from lineTool3 in camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
				where lineTool3.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool3.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
				select lineTool3).FirstOrDefault();
			int index = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.IndexOf(item);
			lineTool2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects[index] as LineTool;
		}
		else
		{
			num = ((num > 0) ? (count - num) : num);
			if (num == -1)
			{
				return null;
			}
			lineTool2 = smethod_4(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, num) as LineTool;
			if (lineTool2 == null)
			{
				return null;
			}
		}
		UnitPoint offSet = lineTool.LineParam.StartPoint - lineTool2.LineParam.EndPoint;
		cAMShapeTool.Move(offSet);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		list.AddRange(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		list.Remove(lineTool2);
		Configuration configuration = Configuration.GetConfiguration();
		List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list, configuration.ToleranceValue, bool_0: false, bool_1: false);
		if (closedShape != null && closedShape.Count > 0)
		{
			cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
			{
				if (idrawObject_0 is LineTool)
				{
					idrawObject_0.ShapeParam.ChangeParameterOrder();
				}
			});
			return cAMShapeTool;
		}
		return null;
	}

	private static bool smethod_2(IEnumerable<IDrawObject> ienumerable_0, LineTool lineTool_1)
	{
		LineParameter lineParam = lineTool_1.LineParam;
		List<IDrawObject> list = ienumerable_0.Where((IDrawObject idrawObject_0) => idrawObject_0 is LineTool).ToList();
		double xWhole = lineParam.Points[0].XWhole;
		double yWhole = lineParam.Points[0].YWhole;
		double xWhole2 = lineParam.Points[1].XWhole;
		double yWhole2 = lineParam.Points[1].YWhole;
		foreach (LineTool item in list)
		{
			List<IDrawObject> list2 = new List<IDrawObject>();
			if (item == lineTool_1)
			{
				continue;
			}
			LineParameter lineParam2 = item.LineParam;
			double xWhole3 = lineParam2.Points[0].XWhole;
			double yWhole3 = lineParam2.Points[0].YWhole;
			double xWhole4 = lineParam2.Points[1].XWhole;
			double yWhole4 = lineParam2.Points[1].YWhole;
			double double_ = 0.0;
			double double_2 = 0.0;
			IntersectionDetectionHelper.IntersectionResult intersectionResult = smethod_21(xWhole, yWhole, xWhole2, yWhole2, xWhole3, yWhole3, xWhole4, yWhole4, ref double_, ref double_2);
			list2.Add(lineTool_1);
			list2.Add(item);
			if (intersectionResult != IntersectionDetectionHelper.IntersectionResult.Parallel)
			{
				continue;
			}
			double num = ((yWhole2 - yWhole != 0.0) ? ((xWhole2 - xWhole) / (yWhole2 - yWhole)) : double.PositiveInfinity);
			double num2 = ((yWhole3 - yWhole != 0.0) ? ((xWhole3 - xWhole) / (yWhole3 - yWhole)) : double.PositiveInfinity);
			if (num2 == num)
			{
				double num3 = ((yWhole4 - yWhole != 0.0) ? ((xWhole4 - xWhole) / (yWhole4 - yWhole)) : double.PositiveInfinity);
				if (num3 == num)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static List<IDrawObject> smethod_3(List<IDrawObject> list_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		Dictionary<IDrawObject, RectangleF> source = list_0.ToDictionary((IDrawObject idrawObject_0) => idrawObject_0, (IDrawObject idrawObject_0) => idrawObject_0.GetBoundingRect());
		IDrawObject key = (from keyValuePair_0 in source
			where keyValuePair_0.Key is LineTool
			orderby keyValuePair_0.Value.Location.X, keyValuePair_0.Value.Location.Y, keyValuePair_0.Value.Width
			select keyValuePair_0).First().Key;
		int num = list_0.IndexOf(key);
		if (num != 0)
		{
			list.AddRange(list_0.Skip(num));
			list.AddRange(list_0.Take(num));
			return list;
		}
		return list_0;
	}

	private static IDrawObject smethod_4(List<IDrawObject> list_0, int int_6)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		Dictionary<IDrawObject, RectangleF> source = list_0.ToDictionary((IDrawObject idrawObject_0) => idrawObject_0, (IDrawObject idrawObject_0) => idrawObject_0.GetBoundingRect());
		IDrawObject key = (from keyValuePair_0 in source
			where keyValuePair_0.Key is LineTool
			orderby keyValuePair_0.Value.Location.X, keyValuePair_0.Value.Location.Y, keyValuePair_0.Value.Width
			select keyValuePair_0).First().Key;
		int num = list_0.IndexOf(key);
		if (num != 0)
		{
			list.AddRange(list_0.Skip(num));
			list.AddRange(list_0.Take(num));
			return list[int_6];
		}
		return list_0[int_6];
	}

	private static CAMShapeTool smethod_5(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
	{
		CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(closedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		LineTool lineTool = (from lineTool2 in closedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
			where lineTool2.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool2.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
			select lineTool2).FirstOrDefault();
		if (lineTool == null)
		{
			return null;
		}
		list.Remove(lineTool);
		CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		int index = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.IndexOf(lineTool);
		_ = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects[index];
		CAMShapeTool camshapeTool_2 = camshapeTool_1.Clone() as CAMShapeTool;
		LineTool line = LineTool.GetLine(new LineParameter(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint));
		GetMirroredShape(ref camshapeTool_2, line);
		camshapeTool_2.UpdateMeasurementsAndLocation();
		if (smethod_32(camshapeTool_2.BoundingBox, cAMShapeTool.BoundingBox, 3))
		{
			return null;
		}
		cAMShapeTool.MoveShape(camshapeTool_2.CurrentLocation.Location);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		return cAMShapeTool;
	}

	private static List<CAMShapeTool> smethod_6(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		RectangleF boundingBox = camshapeTool_1.BoundingBox;
		boundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
		CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		cAMShapeTool.MoveShape(new UnitPoint(double_4, 0.0));
		cAMShapeTool.UpdateMeasurementsAndLocation();
		RectangleF boundingBox2 = cAMShapeTool.BoundingBox;
		boundingBox2.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
		if (smethod_32(boundingBox2, boundingBox, 3))
		{
			list.Add(cAMShapeTool);
		}
		CAMShapeTool cAMShapeTool2 = camshapeTool_1.Clone() as CAMShapeTool;
		cAMShapeTool2.MoveShape(new UnitPoint(0.0, double_5));
		cAMShapeTool2.UpdateMeasurementsAndLocation();
		RectangleF boundingBox3 = cAMShapeTool2.BoundingBox;
		boundingBox3.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
		if (smethod_32(boundingBox3, boundingBox, 3))
		{
			list.Add(cAMShapeTool2);
		}
		return list;
	}

	private static double smethod_7(CloseShapeTool closeShapeTool_0, LineTool lineTool_1, bool bool_6)
	{
		List<LineTool> source = (from lineTool in closeShapeTool_0.CloseShapeParam.DrawingObjects.OfType<LineTool>()
			where lineTool != lineTool_1
			select lineTool).ToList();
		double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint) % 180.0;
		UnitPoint unitPoint_0 = LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
		List<LineTool> source2 = source.Where((LineTool lineTool) => LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint) % 180.0 == double_0).ToList();
		if (bool_6)
		{
			double double_1 = lineTool_1.LineParam.StartPoint.YWhole;
			double double_2 = lineTool_1.LineParam.EndPoint.YWhole;
			if (double_1 > double_2)
			{
				double num = double_1;
				double_1 = double_2;
				double_2 = num;
			}
			List<UnitPoint> list = (from lineTool in source2.Where((LineTool lineTool) =>
				{
					if (!smethod_8(double_1, double_2, lineTool.LineParam.StartPoint.YWhole) && !smethod_8(double_1, double_2, lineTool.LineParam.EndPoint.YWhole))
					{
						if (lineTool.LineParam.StartPoint.YWhole <= double_1 && !(lineTool.LineParam.EndPoint.YWhole < double_2))
						{
							return true;
						}
						if (lineTool.LineParam.EndPoint.YWhole <= double_1)
						{
							return lineTool.LineParam.StartPoint.YWhole >= double_2;
						}
						return false;
					}
					return true;
				})
				select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)).ToList();
			if (list.Count > 0)
			{
				return list.Max((UnitPoint unitPoint) => Math.Abs(unitPoint.XWhole - unitPoint_0.XWhole));
			}
		}
		else
		{
			double double_3 = lineTool_1.LineParam.StartPoint.XWhole;
			double double_4 = lineTool_1.LineParam.EndPoint.XWhole;
			if (double_3 > double_4)
			{
				double num2 = double_3;
				double_3 = double_4;
				double_4 = num2;
			}
			List<UnitPoint> list2 = (from lineTool in source2
				where smethod_8(double_3, double_4, lineTool.LineParam.StartPoint.XWhole) || smethod_8(double_3, double_4, lineTool.LineParam.EndPoint.XWhole) || (lineTool.LineParam.StartPoint.XWhole <= double_3 && lineTool.LineParam.EndPoint.XWhole >= double_4)
				select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)).ToList();
			if (list2.Count > 0)
			{
				return list2.Max((UnitPoint unitPoint) => Math.Abs(unitPoint.YWhole - unitPoint_0.YWhole));
			}
		}
		return 0.0;
	}

	private static bool smethod_8(double double_6, double double_7, double double_8)
	{
		if (double_6 > double_7)
		{
			double num = double_6;
			double_6 = double_7;
			double_7 = num;
		}
		if (double_6 <= double_8)
		{
			return double_8 <= double_7;
		}
		return false;
	}

	private static RectangleF smethod_9(CAMShapeTool camshapeTool_1, UnitPoint unitPoint_2)
	{
		double num = unitPoint_2.XWhole - camshapeTool_1.CurrentLocation.X;
		double num2 = unitPoint_2.YWhole - camshapeTool_1.CurrentLocation.Y;
		if (num > 0.0 && num2 > 0.0)
		{
			num2 += camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
			num += camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
			return new RectangleF(camshapeTool_1.CurrentLocation.X, camshapeTool_1.CurrentLocation.Y, num, num2);
		}
		if (num > 0.0 && num2 < 0.0)
		{
			double left = camshapeTool_1.CurrentLocation.Left;
			double yWhole = unitPoint_2.YWhole;
			num2 = Math.Abs(camshapeTool_1.CurrentLocation.Bottom - unitPoint_2.YWhole);
			double num3 = camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
			num2 += num3;
			yWhole -= num3;
			num += camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
			return new RectangleF(left, yWhole, num, num2);
		}
		if (num < 0.0 && num2 > 0.0)
		{
			double xWhole = unitPoint_2.XWhole;
			double top = camshapeTool_1.CurrentLocation.Top;
			num = camshapeTool_1.CurrentLocation.Right - unitPoint_2.XWhole;
			num2 = unitPoint_2.YWhole - camshapeTool_1.CurrentLocation.Top;
			num2 += camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
			double num4 = camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
			num += num4;
			xWhole -= num4;
			return new RectangleF(xWhole, top, num, num2);
		}
		double xWhole2 = unitPoint_2.XWhole;
		double yWhole2 = unitPoint_2.YWhole;
		num = camshapeTool_1.CurrentLocation.Right - unitPoint_2.XWhole;
		num2 = camshapeTool_1.CurrentLocation.Bottom - unitPoint_2.YWhole;
		double num5 = camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
		double num6 = camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
		num += num5;
		num2 += num6;
		xWhole2 -= num5;
		yWhole2 -= num6;
		return new RectangleF(xWhole2, yWhole2, num, num2);
	}

	private List<CAMShapeTool> method_18(CAMShapeTool camshapeTool_1, RectangleF rectangleF_2, List<UnitPoint> list_0)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		UnitPoint centerOfGravityPoint = camshapeTool_1.CenterOfGravityPoint;
		if (!rectangleF_2.ContainsIn4Precision(centerOfGravityPoint.XWhole, centerOfGravityPoint.YWhole))
		{
			return list;
		}
		list_0.Add(centerOfGravityPoint);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
		CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		IEnumerable<IDrawObject> enumerable = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line);
		foreach (IDrawObject item in enumerable)
		{
			cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
			LineTool lineTool = item.Clone() as LineTool;
			lineTool.Id = item.Id;
			GetMirroredShape(ref cAMShapeTool, lineTool);
			CloseShapeTool closeShapeTool_0 = CloseShapeTool.GetClosedShape(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
			if (closeShapeTool_0 != null)
			{
				cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0;
				if (rectangleF_2.ContainsIn4Precision(closeShapeTool_0.CenterOfGravityPoint.XWhole, closeShapeTool_0.CenterOfGravityPoint.YWhole) && !list_0.Any((UnitPoint unitPoint_0) => unitPoint_0.EqualsInPrecision4(closeShapeTool_0.CenterOfGravityPoint)))
				{
					list2.Add(cAMShapeTool.Clone() as CAMShapeTool);
				}
			}
		}
		foreach (CAMShapeTool item2 in list2)
		{
			list.Add(item2);
			list.AddRange(method_18(item2, rectangleF_2, list_0));
		}
		return list;
	}

	private static void smethod_10(ShapesMatrix shapesMatrix_1)
	{
		shapesMatrix_1.CommonCutObjects = new List<IDrawObject>();
		List<Edge> list = new List<Edge>();
		List<Edge> source = shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.CommonDrawObjs.Select((IDrawObject idrawObject_0) => new Edge(idrawObject_0))).ToList();
		IEnumerable<CloseShapeTool> ienumerable_0 = shapesMatrix_1.Holes.Union(new List<CloseShapeTool> { shapesMatrix_1.OuterCloseshape }).Union(shapesMatrix_1.TempHoles);
		int num = 0;
		do
		{
			list = source.Where((Edge edge) => !edge.IsAdded).ToList();
			if (list.Count == 0)
			{
				break;
			}
			List<Edge> list2 = new List<Edge>();
			Edge edge_0 = (from edge in list
				where ienumerable_0.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(edge.StartPoint, bool_0: true) || closeShapeTool_0.IsPointOn(edge.EndPoint, bool_0: true))
				orderby edge.BoundingRectangle.Location.X, edge.BoundingRectangle.Location.Y
				select edge).FirstOrDefault();
			if (edge_0 == null)
			{
				break;
			}
			IEnumerable<CloseShapeTool> source2 = shapesMatrix_1.Holes.Union(shapesMatrix_1.TempHoles);
			if (!shapesMatrix_1.OuterCloseshape.IsPointOn(edge_0.EndPoint, bool_0: true) && !shapesMatrix_1.OuterCloseshape.IsPointOn(edge_0.StartPoint, bool_0: true) && !source2.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(edge_0.EndPoint, bool_0: true)) && !source2.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(edge_0.StartPoint, bool_0: true)))
			{
				edge_0.IsAdded = true;
				list = source.Where((Edge edge) => !edge.IsAdded).ToList();
				continue;
			}
			if (shapesMatrix_1.OuterCloseshape.IsPointOn(edge_0.EndPoint, bool_0: true) && !shapesMatrix_1.OuterCloseshape.IsPointOn(edge_0.StartPoint, bool_0: true))
			{
				edge_0.DrawObject.ShapeParam.ChangeParameterOrder();
			}
			num = list.FindIndex((Edge edge) => edge.Id.Equals(edge_0.Id));
			string id = list[num].Id;
			list2.Add(list[num]);
			list[num].IsAdded = true;
			int num2 = 0;
			bool flag = false;
			while (true)
			{
				Edge edge_1 = list2[num2];
				string string_0 = list2[num2].Id;
				list = source.Where((Edge edge) => !edge.IsAdded).ToList();
				List<Edge> list3 = (from edge in list.Select((Edge edge) =>
					{
						if (edge.Id.Equals(string_0))
						{
							return (Edge)null;
						}
						if (edge.StartPoint.EqualsInPrecision(edge_1.EndPoint, 0.01))
						{
							edge.StartPoint = edge_1.EndPoint;
							return edge;
						}
						if (edge.EndPoint.EqualsInPrecision(edge_1.EndPoint, 0.01))
						{
							edge.SwapDirection();
							edge.StartPoint = edge_1.EndPoint;
							return edge;
						}
						return (Edge)null;
					})
					where edge != null
					select edge).ToList();
				if (list3.Count == 0)
				{
					if (list2.Count > 1)
					{
						break;
					}
					if (!flag)
					{
						edge_1.SwapDirection();
						flag = !flag;
						continue;
					}
					flag = !flag;
					break;
				}
				Edge edge_2 = list3.Aggregate((Edge edge, Edge edge2) =>
				{
					double num4 = smethod_29(edge_1, edge);
					double num5 = smethod_29(edge_1, edge2);
					double num6 = LineHelper.LineAngle(edge_1.StartPoint, edge_1.EndPoint);
					double num7 = LineHelper.LineAngle(edge.StartPoint, edge.EndPoint);
					double num8 = LineHelper.LineAngle(edge2.StartPoint, edge2.EndPoint);
					if (num7.EqualsInPrecision4(num6))
					{
						return edge;
					}
					if (num8.EqualsInPrecision4(num6))
					{
						return edge2;
					}
					if ((Math.Round(num4, 3) % 180.0).EqualsInPrecision(0.0, 0.1))
					{
						return edge;
					}
					if ((Math.Round(num5, 3) % 180.0).EqualsInPrecision(0.0, 0.1))
					{
						return edge2;
					}
					return (num4 < num5) ? edge2 : edge;
				});
				if (edge_2.Id.Equals(id))
				{
					break;
				}
				int num3 = Enumerable.Count(list2, (Edge edge) => edge.Id.Equals(edge_2.Id));
				if (num3 > 0)
				{
					break;
				}
				edge_2.IsAdded = true;
				list2.Add(edge_2);
				num2++;
			}
			List<IDrawObject> list_ = list2.Select((Edge edge) => edge.DrawObject).ToList();
			PolyLineTool polyLineTool_0 = PolyLineTool.GetPolyLine(ShapeHelper.GetShapePoints(list_).ToArray());
			ienumerable_0.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetPolylinePoints(isAllPoints: false)).ToArray();
			if (ienumerable_0.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(polyLineTool_0.PolyLineParam.Points.First(), bool_0: true)) && ienumerable_0.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(polyLineTool_0.PolyLineParam.Points.Last(), bool_0: true)))
			{
				if (shapesMatrix_1.CommonCutObjects.Count > 0)
				{
					UnitPoint unitPoint = shapesMatrix_1.CommonCutObjects.Last().ShapeParam.Points.Last();
					UnitPoint unitPoint2 = polyLineTool_0.ShapeParam.Points.First();
					UnitPoint unitPoint3 = polyLineTool_0.ShapeParam.Points.Last();
					if (PointHelper.Distance(unitPoint2, unitPoint) > PointHelper.Distance(unitPoint3, unitPoint))
					{
						polyLineTool_0.ShapeParam.ChangeParameterOrder();
					}
				}
				shapesMatrix_1.CommonCutObjects.Add(polyLineTool_0);
				list = source.Where((Edge edge) => !edge.IsAdded).ToList();
			}
			else
			{
				list2.Take(list2.Count - 1).ToList().ForEach((Edge edge) =>
				{
					edge.IsAdded = false;
				});
			}
		}
		while (list.Count > 0);
	}

	private static void smethod_11(ShapesMatrix shapesMatrix_1)
	{
		List<Edge> source = shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AvailableEdges).ToList();
		List<IDrawObject> list_ = source.Select((Edge edge_0) => edge_0.DrawObject).ToList();
		List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list_, CommonConstants.MeetTolerance, bool_0: false, bool_1: false, bool_2: false);
		closedShape = closedShape.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Count > 1).ToList();
		shapesMatrix_1.Holes = closedShape;
		if (shapesMatrix_1.ShapesMatrixEntries[0].AssociatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0)
		{
			IEnumerable<CloseShapeTool> collection = shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects);
			shapesMatrix_1.TempHoles.AddRange(collection);
		}
	}

	private static void smethod_12(ShapesMatrix shapesMatrix_1)
	{
		List<Edge> list = shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AvailableEdges).ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<Edge> list2 = new List<Edge>();
		Edge edge_0 = (from edge in list
			orderby edge.BoundingRectangle.Location.X, edge.BoundingRectangle.Location.Y
			select edge).First();
		double num = LineHelper.LineAngle(edge_0.StartPoint, edge_0.EndPoint);
		if (num > 0.0 && num <= 180.0)
		{
			edge_0.DrawObject.ShapeParam.ChangeParameterOrder();
		}
		int index = list.FindIndex((Edge edge) => edge.Id.Equals(edge_0.Id));
		string id = list[index].Id;
		list2.Add(list[index]);
		list[index].IsAdded = true;
		int num2 = 0;
		List<string> list_0 = new List<string>();
		list_0.Add(list[index].Id);
		while (true)
		{
			Edge edge_1 = list2[num2];
			string string_0 = list2[num2].Id;
			IEnumerable<Edge> source = from edge in list.Where((Edge edge) => !edge.Id.Equals(string_0) && !list_0.Contains(edge.Id)).Select((Edge edge) =>
				{
					if (edge.StartPoint.EqualsInPrecision(edge_1.EndPoint, 0.01))
					{
						edge.StartPoint = edge_1.EndPoint;
						return edge;
					}
					if (edge.EndPoint.EqualsInPrecision(edge_1.EndPoint, 0.01))
					{
						edge.SwapDirection();
						edge.StartPoint = edge_1.EndPoint;
						return edge;
					}
					return (Edge)null;
				})
				where edge != null
				select edge;
			if (source.Count() == 0)
			{
				break;
			}
			Edge edge_2 = source.Aggregate((Edge edge, Edge edge2) =>
			{
				double num4 = smethod_29(edge_1, edge);
				double num5 = smethod_29(edge_1, edge2);
				return (num4 <= num5) ? edge : edge2;
			});
			if (edge_2.Id.Equals(id))
			{
				break;
			}
			int num3 = Enumerable.Count(list2, (Edge edge) => edge.Id.Equals(edge_2.Id));
			if (num3 > 0)
			{
				break;
			}
			edge_2.IsAdded = true;
			list2.Add(edge_2);
			list_0.Add(edge_2.Id);
			num2++;
		}
		List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list2.Select((Edge edge) => edge.DrawObject).ToList(), 0.5, bool_0: false, bool_1: false);
		if (closedShape != null && closedShape.Count != 0 && closedShape.Count <= 1)
		{
			shapesMatrix_1.OuterCloseshape = closedShape.Single();
		}
		else
		{
			shapesMatrix_1.OuterCloseshape = null;
		}
	}

	private static CAMShapeTool smethod_13(ShapesMatrix shapesMatrix_1)
	{
		if (shapesMatrix_1.OuterCloseshape != null && (shapesMatrix_1.ShapesMatrixEntries.Count <= 1 || shapesMatrix_1.CommonCutObjects.Count != 0))
		{
			List<IDrawObject> drawingObjects = shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects;
			shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, CommonEnums.eArc3PDirection.kCW);
			shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertCurveToArc(shapesMatrix_1.OuterCloseshape.CloseShapeParam.DrawingObjects);
			List<CloseShapeTool> list = new List<CloseShapeTool>();
			list.Add(shapesMatrix_1.OuterCloseshape);
			List<CloseShapeTool> list2 = list;
			List<CloseShapeTool> list3 = new List<CloseShapeTool>();
			List<CloseShapeTool> list4 = new List<CloseShapeTool>();
			List<IDrawObject> list5 = new List<IDrawObject>();
			if (shapesMatrix_1.Holes != null && shapesMatrix_1.Holes.Count > 0)
			{
				shapesMatrix_1.Holes.ForEach((CloseShapeTool closeShapeTool_0) =>
				{
					closeShapeTool_0.IsOuterShape = false;
				});
				list2.AddRange(shapesMatrix_1.Holes);
			}
			list2.AddRange(shapesMatrix_1.InnerCloseShapes);
			list3.AddRange(shapesMatrix_1.MarkingShapes);
			list4.AddRange(shapesMatrix_1.OpenShapes);
			list5.AddRange(shapesMatrix_1.CommonCutObjects);
			list2.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				closeShapeTool_0.ClearParentObjects();
			});
			CAMShapeTool cAMShapeTool = new CAMShapeTool(list2, list3, list4, list5, bool_0: true);
			if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
			{
				cAMShapeTool.DrawingFillColor = shapesMatrix_1.DrawingFillColor;
				return cAMShapeTool;
			}
			return null;
		}
		return shapesMatrix_1.ShapesMatrixEntries.First().AssociatedCamShape;
	}

	private static CAMShapeTool smethod_14(CAMShapeTool camshapeTool_1)
	{
		PointF location = camshapeTool_1.CurrentLocation.Location;
		double rotationAngle = camshapeTool_1.RotationAngle;
		List<IDrawObject> list = Class2453.smethod_0(camshapeTool_1.Data as string).Open(camshapeTool_1.Data as string);
		if (list.OfType<CAMShapeTool>().Count() > 0)
		{
			camshapeTool_1 = list.OfType<CAMShapeTool>().First();
		}
		else
		{
			list = CorrectContourCommand.CorrectShapesForCam(list);
			camshapeTool_1 = new CAMShapeTool(list);
		}
		camshapeTool_1.MoveShape(new PointF(0.0, 0.0));
		camshapeTool_1.UpdateMeasurementsAndLocation();
		Configuration configuration = Configuration.GetConfiguration();
		bool flag = true;
		camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		CAMShapeTool cAMShapeTool = ((camshapeTool_1.CAMShapeParam.CommonCutObjects == null || camshapeTool_1.CAMShapeParam.CommonCutObjects.Count <= 0) ? ShapeHelperExtended.OffsetCamShape_SharpCorner(camshapeTool_1, configuration.CuttingOffset / 2.0, bool_0: false, out flag) : camshapeTool_1);
		if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCCW);
			List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
			for (int i = 0; i < drawingObjects.Count; i++)
			{
				int index = (i + 1) % drawingObjects.Count;
				IDrawObject drawObject = drawingObjects[i];
				IDrawObject drawObject2 = drawingObjects[index];
				if (drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ObjectType == CommonEnums.eShape.Line)
				{
					LineTool lineTool = drawObject as LineTool;
					LineTool lineTool2 = drawObject2 as LineTool;
					if (lineTool.LineParam.Angle.EqualsInPrecision(lineTool2.LineParam.Angle, 0.01))
					{
						lineTool.LineParam.EndPoint = lineTool2.LineParam.EndPoint;
						drawingObjects.RemoveAt(index);
						i--;
					}
				}
			}
			camshapeTool_1 = cAMShapeTool;
			camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer = CloseShapeTool.GetClosedShape(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configuration.ToleranceValue, bool_0: false, bool_1: false, bool_2: true).SingleOrDefault();
			if (camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer == null)
			{
				return null;
			}
			camshapeTool_1.RotateShape(rotationAngle, camshapeTool_1.CenterOfGravityPoint);
			camshapeTool_1.MoveShape(location);
			camshapeTool_1.UpdateMeasurementsAndLocation();
			List<IDrawObject> ienumerable_ = camshapeTool_1.CAMShapeParam.CommonCutObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
			camshapeTool_1.CAMShapeParam.CommonCutObjects.Clear();
			camshapeTool_1.CAMShapeParam.CommonCutObjects.AddRange(smethod_35(ienumerable_));
			return camshapeTool_1;
		}
		return null;
	}

	public CommonCutShapeDetails GenerateCommonCutShapeDetails(CloseShapeTool closeShapeTool_0)
	{
		CommonCutShapeDetails commonCutShapeDetails_0 = new CommonCutShapeDetails();
		Configuration configuration = Configuration.GetConfiguration();
		List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		List<CloseShapeTool> list = new List<CloseShapeTool>();
		List<IDrawObject> list2 = new List<IDrawObject>();
		list2.AddRange(drawingObjects.Select((IDrawObject idrawObject_0) =>
		{
			IDrawObject drawObject = idrawObject_0.Clone();
			drawObject.IsSelected = false;
			drawObject.Id = idrawObject_0.Id;
			return drawObject;
		}));
		if (list2.Count > 0)
		{
			CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list2);
			list.Add(item);
		}
		List<LineTool> list_0 = drawingObjects.OfType<LineTool>().ToList();
		for (int num = 0; num < list_0.Count; num++)
		{
			LineTool lineTool = list_0[num].Clone() as LineTool;
			lineTool.Id = list_0[num].Id;
			List<IDrawObject> list_1 = drawingObjects.Select((IDrawObject idrawObject_0) =>
			{
				IDrawObject drawObject = idrawObject_0.Clone();
				drawObject.IsSelected = false;
				return drawObject;
			}).ToList();
			smethod_26(ref list_1, lineTool);
			CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(list_1, configuration.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
			if (closeShapeTool == null)
			{
				continue;
			}
			HashSet<string> hashSet_ = new HashSet<string>();
			if (!smethod_18(list, closeShapeTool, ref hashSet_))
			{
				continue;
			}
			commonCutShapeDetails_0.PositiveEdges.Add(list_0[num].Id);
			list.Add(closeShapeTool);
			list_1.Clear();
			list_1.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
			if (hashSet_.Count <= 2)
			{
				continue;
			}
			hashSet_.Skip(1).ToList().ForEach((string string_0) =>
			{
				int num2 = list_1.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
				if (num2 != -1)
				{
					list_1.RemoveAt(num2);
					commonCutShapeDetails_0.CollidableEdges.Add(list_0[num2].Id);
				}
			});
		}
		return commonCutShapeDetails_0;
	}

	private List<string> method_19(Dictionary<string, UnitPoint> dictionary_0, RectangleF rectangleF_2)
	{
		UnitPoint value = dictionary_0.Values.First();
		string key = dictionary_0.Keys.First();
		Dictionary<string, UnitPoint> dictionary = new Dictionary<string, UnitPoint>();
		dictionary.Add(string.Empty, new UnitPoint(0.0, 0.0));
		dictionary.Add(key, value);
		int num = 1;
		int num2 = 0;
		RectangleF rectangleF_3 = default;
		while (true)
		{
			UnitPoint unitPoint = dictionary.Values.ElementAt(num);
			string string_0 = dictionary.Keys.ElementAt(num);
			UnitPoint unitPoint_ = dictionary.Values.ElementAt(num2);
			string string_1 = dictionary.Keys.ElementAt(num2);
			ref RectangleF reference = ref rectangleF_3;
			reference = new RectangleF(unitPoint.XWhole, unitPoint.YWhole, 0.0, 0.0);
			rectangleF_3.Inflate(rectangleF_2.Width * 2.0, rectangleF_2.Height * 2.0);
			List<KeyValuePair<string, UnitPoint>> list = (from keyValuePair in dictionary_0
				where rectangleF_3.ContainsIn4Precision(keyValuePair.Value.XWhole, keyValuePair.Value.YWhole)
				where !keyValuePair.Key.Equals(string_0) && !keyValuePair.Key.Equals(string_1)
				select keyValuePair).ToList();
			KeyValuePair<string, UnitPoint> keyValuePair_0;
			while (true)
			{
				if (Enumerable.Count(list) != 0)
				{
					double num3 = 9999.0;
					keyValuePair_0 = default;
					foreach (KeyValuePair<string, UnitPoint> item in list)
					{
						double num4 = smethod_28(unitPoint, unitPoint_, unitPoint, item.Value);
						num4 = (360.0 + num4) % 360.0;
						if (num4 < num3)
						{
							keyValuePair_0 = item;
							num3 = num4;
						}
					}
					if (!dictionary.ContainsKey(keyValuePair_0.Key))
					{
						dictionary.Add(keyValuePair_0.Key, keyValuePair_0.Value);
						num = dictionary.Count - 2;
						num2 = num;
						num++;
						goto IL_01a5;
					}
					int num5 = dictionary.Keys.ToList().FindIndex((string text) => text.Equals(keyValuePair_0.Key));
					if (num5 >= 2)
					{
						list.RemoveAt(list.FindIndex((KeyValuePair<string, UnitPoint> keyValuePair) => keyValuePair.Key.Equals(keyValuePair_0.Key)));
						continue;
					}
				}
				else if (!(string_0 == string_1) && num != 1)
				{
					num--;
					num2--;
					goto IL_01a5;
				}
				goto IL_028f;
				IL_028f:
				return dictionary.Keys.ToList();
				IL_01a5:
				if (num != 1)
				{
					break;
				}
				goto IL_028f;
			}
		}
	}

	private void method_20(List<LineTool> list_0, RectangleF rectangleF_2)
	{
		List<LineTool> list = new List<LineTool>();
		LineTool lineTool_0 = (from lineTool2 in list_0
			orderby lineTool2.GetBoundingRect().Location.X, lineTool2.GetBoundingRect().Location.Y
			select lineTool2).First();
		List<IDrawObject> list2 = new List<IDrawObject>();
		list2.Add(lineTool_0);
		List<IDrawObject> list_1 = list2;
		ShapeHelper.GetDirection(ShapeHelper.GetShapePoints(list_1));
		int index = list_0.FindIndex((LineTool lineTool2) => lineTool2.Id.Equals(lineTool_0.Id));
		string id = list_0[index].Id;
		list.Add(list_0[index]);
		int num = 0;
		while (true)
		{
			LineTool lineTool_1 = list[num];
			string string_0 = list[num].Id;
			IEnumerable<LineTool> source = from lineTool2 in list_0.Select((LineTool lineTool2) =>
				{
					if (lineTool2.Id.Equals(string_0))
					{
						return (LineTool)null;
					}
					if (lineTool2.LineParam.StartPoint.EqualsInPrecision(lineTool_1.LineParam.EndPoint, 0.01))
					{
						LineTool line = LineTool.GetLine(new LineParameter(lineTool_1.LineParam.EndPoint, lineTool2.LineParam.EndPoint));
						line.Id = lineTool2.Id;
						return line;
					}
					if (lineTool2.LineParam.EndPoint.EqualsInPrecision(lineTool_1.LineParam.EndPoint, 0.01))
					{
						LineTool line2 = LineTool.GetLine(new LineParameter(lineTool_1.LineParam.EndPoint, lineTool2.LineParam.StartPoint));
						line2.Id = lineTool2.Id;
						return line2;
					}
					return (LineTool)null;
				})
				where lineTool2 != null
				select lineTool2;
			LineTool lineTool_2 = source.Aggregate((LineTool lineTool2, LineTool lineTool3) =>
			{
				double num4 = smethod_28(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint, lineTool_1.LineParam.EndPoint, lineTool_1.LineParam.StartPoint);
				num4 = (360.0 + num4) % 360.0;
				double num5 = smethod_28(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint, lineTool_1.LineParam.EndPoint, lineTool_1.LineParam.StartPoint);
				num5 = (360.0 + num5) % 360.0;
				return (num4 <= num5) ? lineTool2 : lineTool3;
			});
			if (lineTool_2.Id.Equals(id))
			{
				break;
			}
			int num2 = Enumerable.Count(list, (LineTool lineTool2) => lineTool2.Id.Equals(lineTool_2.Id));
			if (num2 > 0)
			{
				break;
			}
			list.Add(lineTool_2);
			num++;
		}
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			LineTool lineTool = list[num3];
			lineTool.IsSelected = false;
			CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, lineTool);
		}
	}

	private static List<IDrawObject> smethod_15(IEnumerable<LineParameter> ienumerable_0, CloseShapeTool closeShapeTool_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (LineParameter item in ienumerable_0)
		{
			LightLineParameter lightLineParameter_ = new LightLineParameter(item);
			foreach (LineTool lineTool_0 in closeShapeTool_0.CloseShapeParam.DrawingObjects.OfType<LineTool>())
			{
				LightLineParameter lightLineParameter_2 = new LightLineParameter(lineTool_0.LineParam);
				IntersectionDetectionHelper.IntersectionResult intersectionResult = LineLineIntersectionOnly(lightLineParameter_2, lightLineParameter_, closeShapeTool_0);
				if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection && Enumerable.Count(list, (IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(lineTool_0.Id)) == 0)
				{
					list.Add(lineTool_0);
				}
			}
		}
		return list;
	}

	private static List<LineTool> smethod_16(List<LineTool> list_0)
	{
		List<LineTool> list = new List<LineTool>();
		int num = 0;
		while (num < list_0.Count)
		{
			LineParameter l1 = list_0[num].LineParam;
			int num2 = list_0.FindLastIndex((LineTool lineTool_0) => l1.EndPoint.IsEqual(lineTool_0.LineParam.StartPoint));
			if (num2 > -1)
			{
				l1.EndPoint = list_0[num2].LineParam.EndPoint;
				num = num2 + 1;
			}
			else
			{
				list.Add(LineTool.GetLine(l1));
				num++;
			}
		}
		return list;
	}

	private static bool smethod_17(List<ShapesMatrixEntry> list_0, CloseShapeTool closeShapeTool_0, ref HashSet<string> hashSet_0, ref HashSet<string> hashSet_1, ref List<string> list_1, string string_0, bool bool_6, bool bool_7)
	{
		list_1 = new List<string>();
		RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
		rectangleF_0.Inflate(1.0, 1.0);
		IEnumerable<ShapesMatrixEntry> enumerable = list_0.Where((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCloseShape.BoundingBox.IntersectsWith(rectangleF_0));
		foreach (ShapesMatrixEntry item in enumerable)
		{
			CloseShapeTool associatedCloseShape = item.AssociatedCloseShape;
			List<string> list_2 = new List<string>();
			Dictionary<string, List<string>> dictionary_ = new Dictionary<string, List<string>>();
			ManualNestingCollisionResult manualNestingCollisionResult = smethod_19(associatedCloseShape, closeShapeTool_0, ref list_2, ref dictionary_);
			if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
			{
				return false;
			}
		}
		foreach (ShapesMatrixEntry item2 in enumerable)
		{
			CloseShapeTool associatedCloseShape2 = item2.AssociatedCloseShape;
			List<string> list_3 = new List<string>();
			Dictionary<string, List<string>> dictionary_2 = new Dictionary<string, List<string>>();
			ManualNestingCollisionResult manualNestingCollisionResult2 = smethod_19(associatedCloseShape2, closeShapeTool_0, ref list_3, ref dictionary_2);
			if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
			{
				continue;
			}
			if (!bool_6 && dictionary_2.Count > 0)
			{
				List<Class1918> list = new List<Class1918>();
				List<Class1918> list2 = new List<Class1918>();
				List<string> list_4 = dictionary_2.Keys.Distinct().ToList();
				List<IDrawObject> source = associatedCloseShape2.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => list_4.Contains(idrawObject_0.Id)).ToList();
				List<string> list_5 = dictionary_2.Values.SelectMany((List<string> result) => result).Distinct().ToList();
				List<IDrawObject> source2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => list_5.Contains(idrawObject_0.Id)).ToList();
				List<UnitPoint> list3 = new List<UnitPoint>();
				list3.AddRange(source.SelectMany((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Points));
				list3.AddRange(source2.SelectMany((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Points));
				List<UnitPoint> source3 = list3.Distinct(new UnitPointComparer(1E-05)).ToList();
				list3 = (from unitPoint2 in source3
					orderby unitPoint2.X, unitPoint2.Y
					select unitPoint2).ToList();
				UnitPoint unitPoint = list3.First();
				UnitPoint[] unitPoint_0 = new UnitPoint[2];
				unitPoint_0[0] = unitPoint;
				foreach (UnitPoint item3 in list3.Skip(1))
				{
					unitPoint_0[1] = item3;
					LineTool line = LineTool.GetLine(new LineParameter(unitPoint_0[0], unitPoint_0[1]));
					bool flag = source.Cast<LineTool>().Any((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[0], 0.001) && LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[1], 0.001));
					bool flag2;
					bool boolean_ = (flag2 = source2.Cast<LineTool>().Any((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[0], 0.001) && LineHelper.IsPointInLine(lineTool_0.LineParam, unitPoint_0[1], 0.001))) & flag;
					if (flag)
					{
						list.Add(new Class1918
						{
							Line = line,
							Boolean_0 = boolean_
						});
					}
					if (flag2)
					{
						list2.Add(new Class1918
						{
							Line = line,
							Boolean_0 = boolean_
						});
					}
					unitPoint_0[0] = item3;
				}
				closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_5.Contains(idrawObject_0.Id));
				closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list2.Select((Class1918 class1918_0) => class1918_0.Line));
				foreach (string item4 in from class1918_0 in list2
					where class1918_0.Boolean_0
					select class1918_0.Line.Id)
				{
					hashSet_1.Add(item4);
				}
				closeShapeTool_0.ForceUpdate();
				item2.AllEdges.RemoveAll((Edge edge_0) => list_4.Contains(edge_0.DrawObject.Id));
				item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_4.Contains(idrawObject_0.Id));
				item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects.AddRange(list.Select((Class1918 class1918_0) => class1918_0.Line));
				item2.CommonCutType.ModifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects = item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects;
				item2.AllEdges.AddRange(list.Select((Class1918 class1918_0) => new Edge(class1918_0.Line)));
				foreach (string item5 in from class1918_0 in list
					where class1918_0.Boolean_0
					select class1918_0.Line.Id)
				{
					item2.AddCommonDrawObjId(item5);
				}
				item2.AssociatedCloseShape.ForceUpdate();
			}
			if (list_3.Count <= 0)
			{
				continue;
			}
			foreach (string item6 in list_3)
			{
				hashSet_0.Add(item6);
			}
			List<string> list_6 = list_3;
			CloseShapeTool closeShapeTool_1 = closeShapeTool_0;
			if (list_6.Count <= 1 && (list_6.Count <= 0 || !bool_7))
			{
				if (list_6.Count <= 0)
				{
					continue;
				}
				int num = closeShapeTool_1.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(list_6.First()));
				if (num > -1)
				{
					list_1.Add(closeShapeTool_1.CloseShapeParam.DrawingObjects[num].Id);
				}
				UnitPoint unitPoint_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects[num].ShapeParam.Points.First();
				UnitPoint unitPoint_2 = closeShapeTool_1.CloseShapeParam.DrawingObjects[num].ShapeParam.Points.Last();
				int num2 = item2.AllEdges.FindIndex((Edge edge_0) =>
				{
					if (edge_0.StartPoint.IsEqual(unitPoint_1) && edge_0.EndPoint.IsEqual(unitPoint_2))
					{
						return true;
					}
					return edge_0.StartPoint.IsEqual(unitPoint_2) && edge_0.EndPoint.IsEqual(unitPoint_1);
				});
				if (num2 > -1)
				{
					item2.AddCommonDrawObjId(item2.AllEdges[num2].DrawObject.Id);
				}
				continue;
			}
			list_1.AddRange(list_6);
			int num3 = 0;
			foreach (IDrawObject item7 in list_1.SelectMany((string value2) => closeShapeTool_1.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(value2))))
			{
				LineTool lineTool = item7 as LineTool;
				UnitPoint unitPoint_3 = lineTool.LineParam.StartPoint;
				UnitPoint unitPoint_4 = lineTool.LineParam.EndPoint;
				Dictionary<ShapesMatrixEntry, List<Edge>> source4 = list_0.ToDictionary((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0, (ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges.Where((Edge edge_0) =>
				{
					if (edge_0.StartPoint.IsEqual(unitPoint_3) && edge_0.EndPoint.IsEqual(unitPoint_4))
					{
						return true;
					}
					return edge_0.StartPoint.IsEqual(unitPoint_4) && edge_0.EndPoint.IsEqual(unitPoint_3);
				}).ToList());
				using IEnumerator<KeyValuePair<ShapesMatrixEntry, List<Edge>>> enumerator8 = source4.Where((KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair2) => keyValuePair2.Value.Count > 0).GetEnumerator();
				while (enumerator8.MoveNext())
				{
					Action<Edge> action = null;
					KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0 = enumerator8.Current;
					KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = keyValuePair_0;
					List<Edge> value = keyValuePair.Value;
					action = (Edge edge_0) =>
					{
						KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair2 = keyValuePair_0;
						keyValuePair2.Key.AddCommonDrawObjId(edge_0.DrawObject.Id);
						edge_0.IsAdded = true;
					};
					value.ForEach(action);
					num3++;
				}
			}
			if (num3 < list_1.Count)
			{
			}
		}
		return true;
	}

	private static bool smethod_18(IEnumerable<CloseShapeTool> ienumerable_0, CloseShapeTool closeShapeTool_0, ref HashSet<string> hashSet_0)
	{
		RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
		rectangleF_0.Inflate(1.0, 1.0);
		IEnumerable<CloseShapeTool> enumerable = ienumerable_0.Where((CloseShapeTool closeShapeTool) => closeShapeTool.BoundingBox.IntersectsWith(rectangleF_0));
		foreach (CloseShapeTool item in enumerable)
		{
			List<string> list_ = new List<string>();
			ManualNestingCollisionResult manualNestingCollisionResult = smethod_20(item, closeShapeTool_0, ref list_);
			if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
			{
				foreach (string item2 in list_)
				{
					hashSet_0.Add(item2);
				}
			}
			else if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
			{
				return false;
			}
		}
		return true;
	}

	private static ManualNestingCollisionResult smethod_19(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref List<string> list_0, ref Dictionary<string, List<string>> dictionary_0)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		RectangleF rectangleF = currentLocation;
		rectangleF.Inflate(1.0, 1.0);
		RectangleF rectangleF2 = currentLocation2;
		rectangleF2.Inflate(1.0, 1.0);
		if (!rectangleF.IntersectsWith(rectangleF2))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		List<IShapeParameter> lineCurvesLight = closeShapeTool_0.LineCurvesLight;
		List<IShapeParameter> lineCurvesLight2 = closeShapeTool_1.LineCurvesLight;
		RectangleF rectangleF3 = RectangleF.Intersect(rectangleF, rectangleF2);
		rectangleF3.Inflate(1.0, 1.0);
		List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight);
		List<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight2);
		foreach (IShapeParameter item in list)
		{
			if (item is LightLineParameter)
			{
				LightLineParameter lightLineParameter_ = item as LightLineParameter;
				foreach (IShapeParameter item2 in list2)
				{
					if (item2 is LightLineParameter)
					{
						LightLineParameter lightLineParameter_2 = item2 as LightLineParameter;
						switch (LineLineIntersectionOnly(lightLineParameter_, lightLineParameter_2, closeShapeTool_0))
						{
						case (IntersectionDetectionHelper.IntersectionResult)11:
							if (!dictionary_0.ContainsKey(item.OriginalDrawing.Id) || dictionary_0[item.OriginalDrawing.Id] == null)
							{
								dictionary_0.Add(item.OriginalDrawing.Id, new List<string>());
							}
							if (!dictionary_0[item.OriginalDrawing.Id].Contains(item2.OriginalDrawing.Id))
							{
								dictionary_0[item.OriginalDrawing.Id].Add(item2.OriginalDrawing.Id);
							}
							break;
						case (IntersectionDetectionHelper.IntersectionResult)9:
							list_0.Add(item2.OriginalDrawing.Id);
							break;
						case IntersectionDetectionHelper.IntersectionResult.Intersection:
						{
							CollisionStatus collisionStatus_ = new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
							return smethod_24(collisionStatus_);
						}
						}
					}
					else
					{
						LightCurveParameter lightCurveParameter_ = item2 as LightCurveParameter;
						CollisionStatus collisionStatus = CurveLineIntersectionOnly(lightCurveParameter_, lightLineParameter_, closeShapeTool_0);
						if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_24(collisionStatus);
						}
					}
				}
				continue;
			}
			LightCurveParameter lightCurveParameter_2 = item as LightCurveParameter;
			foreach (IShapeParameter item3 in list2)
			{
				if (item3 is LightLineParameter)
				{
					LightLineParameter lightLineParameter_3 = item3 as LightLineParameter;
					CollisionStatus collisionStatus2 = CurveLineIntersectionOnly(lightCurveParameter_2, lightLineParameter_3, closeShapeTool_0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_24(collisionStatus2);
					}
				}
				else
				{
					LightCurveParameter lightCurveParameter_3 = item3 as LightCurveParameter;
					CollisionStatus collisionStatus3 = CurveCurveIntersectionOnly(lightCurveParameter_2, lightCurveParameter_3, closeShapeTool_0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_24(collisionStatus3);
					}
				}
			}
		}
		lock (closeShapeTool_0)
		{
			IntersectionDetail intersectionDetail = closeShapeTool_0.CloseShapeGeometry.FillContainsWithDetail(closeShapeTool_1.CloseShapeGeometry, 0.5, ToleranceType.Absolute);
			if (intersectionDetail == IntersectionDetail.FullyContains || intersectionDetail == IntersectionDetail.FullyInside)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
		}
		return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
	}

	private static ManualNestingCollisionResult smethod_20(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref List<string> list_0)
	{
		RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
		RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
		RectangleF rectangleF = currentLocation;
		rectangleF.Inflate(1.0, 1.0);
		RectangleF rectangleF2 = currentLocation2;
		rectangleF2.Inflate(1.0, 1.0);
		if (!rectangleF.IntersectsWith(rectangleF2))
		{
			return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
		}
		List<IShapeParameter> lineCurvesLight = closeShapeTool_0.LineCurvesLight;
		List<IShapeParameter> lineCurvesLight2 = closeShapeTool_1.LineCurvesLight;
		RectangleF rectangleF3 = RectangleF.Intersect(rectangleF, rectangleF2);
		rectangleF3.Inflate(1.0, 1.0);
		List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight);
		List<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF3, lineCurvesLight2);
		foreach (IShapeParameter item in list)
		{
			if (item is LightLineParameter)
			{
				LightLineParameter lightLineParameter_ = item as LightLineParameter;
				foreach (IShapeParameter item2 in list2)
				{
					if (item2 is LightLineParameter)
					{
						LightLineParameter lightLineParameter_2 = item2 as LightLineParameter;
						IntersectionDetectionHelper.IntersectionResult intersectionResult = LineLineIntersectionOnly(lightLineParameter_, lightLineParameter_2, closeShapeTool_0);
						if (intersectionResult == (IntersectionDetectionHelper.IntersectionResult)9)
						{
							list_0.Add(item2.OriginalDrawing.Id);
						}
						if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
						{
							CollisionStatus collisionStatus_ = new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
							return smethod_24(collisionStatus_);
						}
					}
					else
					{
						LightCurveParameter lightCurveParameter_ = item2 as LightCurveParameter;
						CollisionStatus collisionStatus = CurveLineIntersectionOnly(lightCurveParameter_, lightLineParameter_, closeShapeTool_0);
						if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_24(collisionStatus);
						}
					}
				}
				continue;
			}
			LightCurveParameter lightCurveParameter_2 = item as LightCurveParameter;
			foreach (IShapeParameter item3 in list2)
			{
				if (item3 is LightLineParameter)
				{
					LightLineParameter lightLineParameter_3 = item3 as LightLineParameter;
					CollisionStatus collisionStatus2 = CurveLineIntersectionOnly(lightCurveParameter_2, lightLineParameter_3, closeShapeTool_0);
					if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_24(collisionStatus2);
					}
				}
				else
				{
					LightCurveParameter lightCurveParameter_3 = item3 as LightCurveParameter;
					CollisionStatus collisionStatus3 = CurveCurveIntersectionOnly(lightCurveParameter_2, lightCurveParameter_3, closeShapeTool_0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_24(collisionStatus3);
					}
				}
			}
		}
		lock (closeShapeTool_0)
		{
			IntersectionDetail intersectionDetail = closeShapeTool_0.CloseShapeGeometry.FillContainsWithDetail(closeShapeTool_1.CloseShapeGeometry, 0.5, ToleranceType.Absolute);
			if (intersectionDetail == IntersectionDetail.FullyContains || intersectionDetail == IntersectionDetail.FullyInside)
			{
				return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
			}
		}
		return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
	}

	public static CollisionStatus CurveCurveIntersectionOnly(LightCurveParameter lightCurveParameter_0, LightCurveParameter lightCurveParameter_1, CloseShapeTool closeShapeTool_0)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
		CollisionStatus collisionStatus2 = collisionStatus;
		UnitPoint iP = UnitPoint.Empty;
		UnitPoint iP2 = UnitPoint.Empty;
		UnitPoint ciP = UnitPoint.Empty;
		UnitPoint ciP2 = UnitPoint.Empty;
		int num = ShapeIntersectionHelperExtended.CurveCurveIntersectionExtended(lightCurveParameter_0, lightCurveParameter_1, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
		switch (num)
		{
		case -1:
		{
			CollisionStatus collisionStatus3 = new CollisionStatus();
			collisionStatus3.Intersection = CollisionStatus.IntersectionStatus.IsInside;
			return collisionStatus3;
		}
		default:
		{
			List<UnitPoint> list = new List<UnitPoint>();
			list.Add(iP);
			List<UnitPoint> list2 = list;
			if (num == 2)
			{
				list2.Add(iP2);
			}
			List<UnitPoint> list3 = new List<UnitPoint>();
			list3.Add(new UnitPoint(lightCurveParameter_1.X1, lightCurveParameter_1.Y1));
			list3.Add(new UnitPoint(lightCurveParameter_1.X2, lightCurveParameter_1.Y2));
			List<UnitPoint> list4 = list3;
			using (List<UnitPoint>.Enumerator enumerator = list2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Func<UnitPoint, bool> func = null;
					UnitPoint unitPoint_0 = enumerator.Current;
					func = (UnitPoint unitPoint) => unitPoint.EqualsInPrecision(unitPoint_0, 0.01);
					if (list4.Any(func))
					{
						_ = list4[0];
						_ = list4[1];
						List<UnitPoint> list5 = new List<UnitPoint>();
						list5.Add(new UnitPoint(lightCurveParameter_0.X1, lightCurveParameter_0.Y1));
						list5.Add(new UnitPoint(lightCurveParameter_0.X2, lightCurveParameter_0.Y2));
						List<UnitPoint> source = list5;
						if (source.Any((UnitPoint unitPoint) => unitPoint.EqualsInPrecision(unitPoint_0, 0.01)))
						{
							collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
							continue;
						}
						collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
						break;
					}
					collisionStatus2.Intersection = CollisionStatus.IntersectionStatus.Intersection;
					break;
				}
			}
			return collisionStatus2;
		}
		case 0:
		case 3:
			return collisionStatus2;
		}
	}

	public static IntersectionDetectionHelper.IntersectionResult LineLineIntersectionOnly(LightLineParameter lightLineParameter_0, LightLineParameter lightLineParameter_1, CloseShapeTool closeShapeTool_0)
	{
		UnitPoint unitPoint_0 = UnitPoint.Empty;
		IntersectionDetectionHelper.IntersectionResult result = LineLineIntersection(lightLineParameter_0.Points[0], lightLineParameter_0.Points[1], lightLineParameter_1.Points[0], lightLineParameter_1.Points[1], ref unitPoint_0);
		if (!unitPoint_0.IsEmpty)
		{
			if (lightLineParameter_1.Points.Any((UnitPoint unitPoint_1) => smethod_23(unitPoint_1, unitPoint_0, 0.001)))
			{
				UnitPoint unitPoint = LineHelper.LineMidpoint(lightLineParameter_1.Points[0], lightLineParameter_1.Points[1]);
				result = ((closeShapeTool_0.IsPointInside(unitPoint) && !closeShapeTool_0.IsPointOn(unitPoint, bool_0: true)) ? IntersectionDetectionHelper.IntersectionResult.Intersection : ((IntersectionDetectionHelper.IntersectionResult)10));
			}
			else if (lightLineParameter_0.Points.Any((UnitPoint unitPoint_1) => smethod_23(unitPoint_1, unitPoint_0, 0.001)))
			{
				UnitPoint unitPoint2 = LineHelper.LineMidpoint(lightLineParameter_1.Points.First(), lightLineParameter_1.Points.Last());
				result = ((closeShapeTool_0.IsPointInside(unitPoint2) && !closeShapeTool_0.IsPointOn(unitPoint2, bool_0: true)) ? IntersectionDetectionHelper.IntersectionResult.Intersection : ((IntersectionDetectionHelper.IntersectionResult)10));
			}
			else
			{
				result = IntersectionDetectionHelper.IntersectionResult.Intersection;
			}
		}
		return result;
	}

	public static CollisionStatus CurveLineIntersectionOnly(LightCurveParameter lightCurveParameter_0, LightLineParameter lightLineParameter_0, CloseShapeTool closeShapeTool_0)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		UnitPoint iP2;
		UnitPoint ciP;
		UnitPoint ciP2;
		UnitPoint iP = (iP2 = (ciP = (ciP2 = UnitPoint.Empty)));
		int num = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(lightCurveParameter_0, lightLineParameter_0, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2, ref ciP, ref ciP2);
		if (num == 0)
		{
			return collisionStatus;
		}
		List<UnitPoint> list = new List<UnitPoint>();
		list.Add(iP);
		List<UnitPoint> list2 = list;
		if (num == 2)
		{
			list2.Add(iP2);
		}
		using (List<UnitPoint>.Enumerator enumerator = list2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<UnitPoint, bool> func = null;
				UnitPoint unitPoint_0 = enumerator.Current;
				UnitPoint[] points = lightLineParameter_0.Points;
				func = (UnitPoint unitPoint_1) => smethod_23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
				if (points.Any(func))
				{
					UnitPoint unitPoint = lightLineParameter_0.Points.Where((UnitPoint unitPoint_1) => !smethod_23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance)).First();
					if (!closeShapeTool_0.IsPointInside(unitPoint) || closeShapeTool_0.IsPointOn(unitPoint, bool_0: true))
					{
						collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
						continue;
					}
					collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
					break;
				}
				if (lightCurveParameter_0.Points.Any((UnitPoint unitPoint_1) => smethod_23(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance)))
				{
					UnitPoint unitPoint2 = LineHelper.LineMidpoint(lightLineParameter_0.Points.First(), lightLineParameter_0.Points.Last());
					if (!closeShapeTool_0.IsPointInside(unitPoint2) || closeShapeTool_0.IsPointOn(unitPoint2, bool_0: true))
					{
						collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
						continue;
					}
					collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
					break;
				}
				collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
				break;
			}
		}
		return collisionStatus;
	}

	private static IntersectionDetectionHelper.IntersectionResult smethod_21(double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, ref double double_14, ref double double_15, double double_16 = double.NaN)
	{
		double num = (double_13 - double_11) * (double_8 - double_6) - (double_12 - double_10) * (double_9 - double_7);
		if (double.IsNaN(double_16))
		{
			if ((float)num == 0f)
			{
				return IntersectionDetectionHelper.IntersectionResult.Parallel;
			}
		}
		else if (num.EqualsInPrecision(0.0, double_16))
		{
			return IntersectionDetectionHelper.IntersectionResult.Parallel;
		}
		double num2 = (double_12 - double_10) * (double_7 - double_11) - (double_13 - double_11) * (double_6 - double_10);
		double num3 = (double_8 - double_6) * (double_7 - double_11) - (double_9 - double_7) * (double_6 - double_10);
		double num4 = num2 / num;
		double num5 = num3 / num;
		if (!((double)(float)num4 < 0.0) && !((double)(float)num4 > 1.0) && !((double)(float)num5 < 0.0) && (double)(float)num5 <= 1.0)
		{
			double_14 = double_6 + num4 * (double_8 - double_6);
			double_15 = double_7 + num4 * (double_9 - double_7);
			return IntersectionDetectionHelper.IntersectionResult.Intersection;
		}
		return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
	}

	private static bool smethod_22(UnitPoint unitPoint_2, UnitPoint unitPoint_3)
	{
		if (unitPoint_2.XWhole.EqualsInPrecision4(unitPoint_3.XWhole))
		{
			return unitPoint_2.YWhole.EqualsInPrecision4(unitPoint_3.YWhole);
		}
		return false;
	}

	private static bool smethod_23(UnitPoint unitPoint_2, UnitPoint unitPoint_3, double double_6)
	{
		if (unitPoint_2.XWhole.EqualsInPrecision(unitPoint_3.XWhole, double_6))
		{
			return unitPoint_2.YWhole.EqualsInPrecision(unitPoint_3.YWhole, double_6);
		}
		return false;
	}

	public static IntersectionDetectionHelper.IntersectionResult LineLineIntersection(UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, ref UnitPoint unitPoint_6)
	{
		double double_ = double.NaN;
		double double_2 = double.NaN;
		IntersectionDetectionHelper.IntersectionResult intersectionResult2;
		if ((smethod_22(unitPoint_2, unitPoint_4) && smethod_22(unitPoint_3, unitPoint_5)) || (smethod_22(unitPoint_2, unitPoint_5) && smethod_22(unitPoint_3, unitPoint_4)))
		{
			IntersectionDetectionHelper.IntersectionResult intersectionResult = (IntersectionDetectionHelper.IntersectionResult)9;
			intersectionResult2 = (IntersectionDetectionHelper.IntersectionResult)9;
		}
		else
		{
			IntersectionDetectionHelper.IntersectionResult intersectionResult = smethod_21(unitPoint_2.X, unitPoint_2.Y, unitPoint_3.X, unitPoint_3.Y, unitPoint_4.X, unitPoint_4.Y, unitPoint_5.X, unitPoint_5.Y, ref double_, ref double_2, 0.01);
			intersectionResult2 = intersectionResult;
			switch (intersectionResult2)
			{
			case IntersectionDetectionHelper.IntersectionResult.Intersection:
				if (!double.IsNaN(double_))
				{
					unitPoint_6 = new UnitPoint(double_, double_2);
				}
				return IntersectionDetectionHelper.IntersectionResult.Intersection;
			case IntersectionDetectionHelper.IntersectionResult.IsInside:
				goto IL_00c7;
			case IntersectionDetectionHelper.IntersectionResult.Parallel:
				goto IL_00c9;
			}
		}
		if (intersectionResult2 != (IntersectionDetectionHelper.IntersectionResult)9)
		{
			goto IL_00c7;
		}
		return (IntersectionDetectionHelper.IntersectionResult)9;
		IL_00c9:
		if (unitPoint_2.X.EqualsInPrecision4(unitPoint_3.X) && unitPoint_4.X.EqualsInPrecision4(unitPoint_5.X) && unitPoint_2.X.EqualsInPrecision4(unitPoint_5.X))
		{
			double y;
			double y2;
			if (unitPoint_2.Y > unitPoint_3.Y)
			{
				y = unitPoint_2.Y;
				y2 = unitPoint_3.Y;
			}
			else
			{
				y = unitPoint_3.Y;
				y2 = unitPoint_2.Y;
			}
			double y3;
			double y4;
			if (unitPoint_4.Y > unitPoint_5.Y)
			{
				y3 = unitPoint_4.Y;
				y4 = unitPoint_5.Y;
			}
			else
			{
				y3 = unitPoint_5.Y;
				y4 = unitPoint_4.Y;
			}
			if ((y >= y4 && y <= y3) || (y2 >= y4 && y2 <= y3) || (y4 >= y2 && y4 <= y))
			{
				if (y != y4 && y3 != y2)
				{
					return (IntersectionDetectionHelper.IntersectionResult)11;
				}
				return IntersectionDetectionHelper.IntersectionResult.Parallel;
			}
			return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
		}
		if (unitPoint_2.Y.EqualsInPrecision4(unitPoint_3.Y) && unitPoint_4.Y.EqualsInPrecision4(unitPoint_5.Y) && unitPoint_2.Y.EqualsInPrecision4(unitPoint_5.Y))
		{
			double x;
			double x2;
			if (unitPoint_2.X > unitPoint_3.X)
			{
				x = unitPoint_2.X;
				x2 = unitPoint_3.X;
			}
			else
			{
				x = unitPoint_3.X;
				x2 = unitPoint_2.X;
			}
			double x3;
			double x4;
			if (unitPoint_4.X > unitPoint_5.X)
			{
				x3 = unitPoint_4.X;
				x4 = unitPoint_5.X;
			}
			else
			{
				x3 = unitPoint_5.X;
				x4 = unitPoint_4.X;
			}
			if ((x >= x4 && x <= x3) || (x2 >= x4 && x2 <= x3) || (x4 >= x2 && x4 <= x))
			{
				if (x != x4 && x3 != x2)
				{
					return (IntersectionDetectionHelper.IntersectionResult)11;
				}
				return IntersectionDetectionHelper.IntersectionResult.Parallel;
			}
			return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
		}
		return IntersectionDetectionHelper.IntersectionResult.Parallel;
		IL_00c7:
		return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
	}

	private static ManualNestingCollisionResult smethod_24(CollisionStatus collisionStatus_0)
	{
		return collisionStatus_0.Intersection switch
		{
			CollisionStatus.IntersectionStatus.NoIntersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection), 
			CollisionStatus.IntersectionStatus.Intersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection), 
			CollisionStatus.IntersectionStatus.IsInside => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static void smethod_25(double double_6, IEnumerable<IDrawObject> ienumerable_0, CommonEnums.eFlipType eFlipType_0)
	{
		foreach (IDrawObject item in ienumerable_0)
		{
			if (item is ArcTool)
			{
				UnitPoint[] points = item.ShapeParam.Points;
				UnitPoint[] array = new UnitPoint[points.Length];
				for (int i = 0; i < points.Length; i++)
				{
					UnitPoint unitPoint = default;
					unitPoint = ((eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points[i].X, double_6) : new UnitPoint(double_6, points[i].Y));
					ref UnitPoint reference = ref array[points.Length - i - 1];
					reference = PointHelper.GetRotatedPoint(points[i], unitPoint, 180.0);
				}
				item.ShapeParam.Points = array;
			}
			else
			{
				UnitPoint[] points2 = item.ShapeParam.Points;
				UnitPoint[] array2 = new UnitPoint[points2.Length];
				for (int j = 0; j < points2.Length; j++)
				{
					UnitPoint unitPoint2 = default;
					unitPoint2 = ((eFlipType_0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points2[j].X, double_6) : new UnitPoint(double_6, points2[j].Y));
					ref UnitPoint reference2 = ref array2[j];
					reference2 = PointHelper.GetRotatedPoint(points2[j], unitPoint2, 180.0);
				}
				item.ShapeParam.Points = array2;
			}
		}
	}

	private static void smethod_26(ref List<IDrawObject> list_0, LineTool lineTool_1)
	{
		double xWhole;
		if (lineTool_1.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool_1.LineParam.EndPoint.XWhole))
		{
			xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).XWhole;
			smethod_25(xWhole, list_0, CommonEnums.eFlipType.XFlip);
			return;
		}
		if (lineTool_1.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool_1.LineParam.EndPoint.YWhole))
		{
			xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).YWhole;
			smethod_25(xWhole, list_0, CommonEnums.eFlipType.YFlip);
			return;
		}
		double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
		UnitPoint unitPoint_0 = lineTool_1.LineParam.StartPoint;
		lineTool_1.RotateShape(0.0 - double_0, unitPoint_0);
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(0.0 - double_0, unitPoint_0);
		});
		xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).YWhole;
		smethod_25(xWhole, list_0, CommonEnums.eFlipType.YFlip);
		list_0.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(double_0, unitPoint_0);
		});
	}

	private static void smethod_27(ref CloseShapeTool closeShapeTool_0, LineTool lineTool_1)
	{
		List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		smethod_26(ref list_, lineTool_1);
		closeShapeTool_0.CloseShapeParam.DrawingObjects = list_;
	}

	public static void GetMirroredShape(ref CAMShapeTool camshapeTool_1, LineTool lineTool_1)
	{
		CloseShapeTool closeShapeTool_ = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
		smethod_27(ref closeShapeTool_, lineTool_1.Clone() as LineTool);
		camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_;
		for (int i = 0; i < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
		{
			CloseShapeTool closeShapeTool_2 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i];
			smethod_27(ref closeShapeTool_2, lineTool_1.Clone() as LineTool);
			camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i] = closeShapeTool_2;
		}
		for (int j = 0; j < camshapeTool_1.CAMShapeParam.MarkingShapes.Count; j++)
		{
			CloseShapeTool closeShapeTool_3 = camshapeTool_1.CAMShapeParam.MarkingShapes[j];
			smethod_27(ref closeShapeTool_3, lineTool_1.Clone() as LineTool);
			camshapeTool_1.CAMShapeParam.MarkingShapes[j] = closeShapeTool_3;
		}
		for (int k = 0; k < camshapeTool_1.CAMShapeParam.OpenShapes.Count; k++)
		{
			CloseShapeTool closeShapeTool_4 = camshapeTool_1.CAMShapeParam.OpenShapes[k];
			smethod_27(ref closeShapeTool_4, lineTool_1.Clone() as LineTool);
			camshapeTool_1.CAMShapeParam.OpenShapes[k] = closeShapeTool_4;
		}
		List<IDrawObject> list_ = camshapeTool_1.CAMShapeParam.CommonCutObjects.ToList();
		smethod_26(ref list_, lineTool_1.Clone() as LineTool);
	}

	private static double smethod_28(UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5)
	{
		return LineHelper.LineAngle(unitPoint_4, unitPoint_5) - LineHelper.LineAngle(unitPoint_3, unitPoint_2);
	}

	private static double smethod_29(Edge edge_0, Edge edge_1)
	{
		double num = LineHelper.LineAngle(edge_0.EndPoint, edge_0.StartPoint);
		double num2 = (edge_0.EndPoint.IsEqual(edge_1.StartPoint) ? LineHelper.LineAngle(edge_1.StartPoint, edge_1.EndPoint) : LineHelper.LineAngle(edge_1.EndPoint, edge_1.StartPoint));
		return (360.0 + (num2 - num)) % 360.0;
	}

	private static double smethod_30(UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4)
	{
		double num = PointHelper.Distance(unitPoint_2, unitPoint_3);
		double num2 = PointHelper.Distance(unitPoint_2, unitPoint_4);
		double num3 = PointHelper.Distance(unitPoint_3, unitPoint_4);
		return ConversionHelper.RadiansToDegrees(Math.Acos((num * num + num2 * num2 - num3 * num3) / (2.0 * num * num2)));
	}

	private static bool smethod_31(RectangleF rectangleF_2, RectangleF rectangleF_3)
	{
		if (rectangleF_3.X.LessThanInP4(rectangleF_2.X + rectangleF_2.Width) && rectangleF_2.X.LessThanInP4(rectangleF_3.X + rectangleF_3.Width) && rectangleF_3.Y.LessThanInP4(rectangleF_2.Y + rectangleF_2.Height))
		{
			return rectangleF_2.Y.LessThanInP4(rectangleF_3.Y + rectangleF_3.Height);
		}
		return false;
	}

	private static bool smethod_32(RectangleF rectangleF_2, RectangleF rectangleF_3, int int_6)
	{
		if (rectangleF_3.X.LessThanInPrecision(rectangleF_2.X + rectangleF_2.Width, int_6) && rectangleF_2.X.LessThanInPrecision(rectangleF_3.X + rectangleF_3.Width, int_6) && rectangleF_3.Y.LessThanInPrecision(rectangleF_2.Y + rectangleF_2.Height, int_6))
		{
			return rectangleF_2.Y.LessThanInPrecision(rectangleF_3.Y + rectangleF_3.Height, int_6);
		}
		return false;
	}

	public LineTool GetMaxLenIntersectedLine(LightLineParameter lightLineParameter_0, List<IShapeParameter> list_0)
	{
		double tolerance = CommonConstants.LineIntersectionTolerance;
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint iP = default;
		UnitPoint iP2 = default;
		foreach (IShapeParameter item in list_0)
		{
			if (item is LightCurveParameter)
			{
				LightCurveParameter curve = item as LightCurveParameter;
				int num = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, lightLineParameter_0, tolerance, ref iP, ref iP2);
				if (num != 0 && num != 2 && num == 1)
				{
					list.Add(iP);
				}
			}
			else if (item is LightLineParameter)
			{
				LightLineParameter lightLineParameter = item as LightLineParameter;
				switch (ShapeIntersectionHelperExtended.LineLineIntersectionExtended(lightLineParameter, lightLineParameter_0, tolerance, ref iP))
				{
				case 1:
					list.Add(iP);
					break;
				default:
					list.Add((lightLineParameter.Y1 > lightLineParameter.Y2) ? new UnitPoint(lightLineParameter.X1, lightLineParameter.Y1) : new UnitPoint(lightLineParameter.X2, lightLineParameter.Y2));
					break;
				case 0:
					break;
				}
			}
		}
		List<UnitPoint> list2 = list.Distinct(new UnitPointComparer(1E-05)).ToList();
		LineTool result = null;
		double num2 = -1.0;
		for (int i = 0; i < list2.Count; i++)
		{
			for (int j = i + 1; j < list2.Count; j++)
			{
				double num3 = PointHelper.Distance(list2[i], list2[j]);
				if (num3 > num2)
				{
					result = LineTool.GetLine(new LineParameter(list2[i], list2[j]));
					num2 = num3;
				}
			}
		}
		return result;
	}

	private LineTool method_21(IEnumerable<UnitPoint> ienumerable_0)
	{
		ienumerable_0.Max((UnitPoint unitPoint_2) => unitPoint_2.XWhole);
		double num = ienumerable_0.Max((UnitPoint unitPoint_2) => unitPoint_2.YWhole);
		double num2 = ienumerable_0.Min((UnitPoint unitPoint_2) => unitPoint_2.XWhole);
		double num3 = ienumerable_0.Min((UnitPoint unitPoint_2) => unitPoint_2.YWhole);
		UnitPoint p = (from unitPoint_2 in ienumerable_0
			orderby unitPoint_2.XWhole, unitPoint_2.YWhole
			select unitPoint_2).First();
		UnitPoint p2 = (from unitPoint_2 in ienumerable_0
			orderby unitPoint_2.XWhole descending, unitPoint_2.YWhole
			select unitPoint_2).First();
		LineTool line = LineTool.GetLine(new LineParameter(p, p2));
		UnitPoint p3 = LineHelper.LineMidpointWhole(line.LineParam.StartPoint, line.LineParam.EndPoint);
		double num4 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
		double num5 = PointHelper.Distance(num2, num3, num2, num);
		num4 -= 90.0;
		UnitPoint p4 = HitUtil.LineEndpointFloating(p3, ConversionHelper.DegressToRadians(num4), num5, bool_0: false);
		return LineTool.GetLine(new LineParameter(p3, p4));
	}

	private static List<Edge> smethod_33(List<ShapesMatrixEntry> list_0)
	{
		List<Edge> list_1 = new List<Edge>();
		if (list_0.Count == 0)
		{
			return list_1;
		}
		foreach (IDrawObject item in list_0.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.CommonDrawObjs))
		{
			if (item is PolyLineTool)
			{
				smethod_34(item as PolyLineTool).ForEach((LineTool lineTool_0) =>
				{
					list_1.Add(new Edge(lineTool_0));
				});
				continue;
			}
			if (item is LineTool)
			{
				list_1.Add(new Edge(item as LineTool));
				continue;
			}
			if (item is CurveTool)
			{
				list_1.Add(new Edge(item as CurveTool));
				continue;
			}
			throw new NotImplementedException();
		}
		return list_1;
	}

	private static List<LineTool> smethod_34(PolyLineTool polyLineTool_0)
	{
		List<UnitPoint> polylinePoints = polyLineTool_0.PolyLineParam.PolylinePoints;
		List<LineTool> list = new List<LineTool>();
		for (int i = 0; i < polylinePoints.Count - 1; i++)
		{
			list.Add(LineTool.GetLine(new LineParameter(polylinePoints[i], polylinePoints[i + 1])));
		}
		return list;
	}

	private static List<IDrawObject> smethod_35(IEnumerable<IDrawObject> ienumerable_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (ienumerable_0.Count() == 0)
		{
			return list;
		}
		foreach (IDrawObject item in ienumerable_0)
		{
			if (item is PolyLineTool)
			{
				list.AddRange(smethod_34(item as PolyLineTool));
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<IDrawObject> smethod_36(IEnumerable<IDrawObject> ienumerable_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject item in ienumerable_0)
		{
			if (item.ObjectType == CommonEnums.eShape.Curve)
			{
				CurveParameter curveParameter = (CurveParameter)item.ShapeParam;
				if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
				{
					curveParameter.ChangeParameterOrder();
				}
				IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle)
				{
					IsGenerated = curveParameter.IsGenerated,
					IsLastCut = curveParameter.IsLastCut,
					CutEdgeNotCutEdgeInfo = curveParameter.CutEdgeNotCutEdgeInfo.Clone()
				});
				drawObject.Id = item.Id;
				list.Add(drawObject);
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static RectangleF smethod_37(RectangleF rectangleF_2, RectangleF rectangleF_3)
	{
		UnitPoint unitPoint_ = new UnitPoint(rectangleF_3.Left, rectangleF_3.Top);
		UnitPoint unitPoint_2 = new UnitPoint(rectangleF_3.Left, rectangleF_3.Bottom);
		UnitPoint unitPoint_3 = new UnitPoint(rectangleF_3.Right, rectangleF_3.Top);
		UnitPoint unitPoint_4 = new UnitPoint(rectangleF_3.Right, rectangleF_3.Bottom);
		unitPoint_ = smethod_38(rectangleF_2, unitPoint_);
		unitPoint_2 = smethod_38(rectangleF_2, unitPoint_2);
		unitPoint_3 = smethod_38(rectangleF_2, unitPoint_3);
		unitPoint_4 = smethod_38(rectangleF_2, unitPoint_4);
		rectangleF_3.Location = new PointF(unitPoint_.XWhole, unitPoint_.YWhole);
		rectangleF_3.Width = unitPoint_3.XWhole - unitPoint_.XWhole;
		rectangleF_3.Height = unitPoint_2.YWhole - unitPoint_.YWhole;
		return rectangleF_3;
	}

	private static UnitPoint smethod_38(RectangleF rectangleF_2, UnitPoint unitPoint_2)
	{
		double num = unitPoint_2.XWhole - rectangleF_2.Left;
		double num2 = rectangleF_2.Right - unitPoint_2.XWhole;
		double num3 = unitPoint_2.YWhole - rectangleF_2.Top;
		double num4 = rectangleF_2.Bottom - unitPoint_2.YWhole;
		UnitPoint result = unitPoint_2;
		if (num3 < 0.0 || num2 < 0.0 || num4 < 0.0 || num < 0.0)
		{
			if (num3 < 0.0)
			{
				result.YWhole -= num3;
			}
			if (num2 < 0.0)
			{
				result.XWhole += num2;
			}
			if (num4 < 0.0)
			{
				result.YWhole += num4;
			}
			if (num < 0.0)
			{
				result.XWhole -= num;
			}
		}
		return result;
	}

	private static CAMShapeTool smethod_39(CAMShapeTool camshapeTool_1, int int_6)
	{
		smethod_40(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, int_6);
		camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
		camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_40(closeShapeTool_0.CloseShapeParam.DrawingObjects, int_6);
			closeShapeTool_0.ForceUpdate();
		});
		smethod_40(camshapeTool_1.CAMShapeParam.CommonCutObjects, int_6);
		return camshapeTool_1;
	}

	private static void smethod_40(List<IDrawObject> list_0, int int_6)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			UnitPoint[] array = new UnitPoint[drawObject.ShapeParam.Points.Length];
			for (int j = 0; j < drawObject.ShapeParam.Points.Length; j++)
			{
				UnitPoint unitPoint = drawObject.ShapeParam.Points[j];
				ref UnitPoint reference = ref array[j];
				reference = new UnitPoint(unitPoint.XWhole.Round(int_6), unitPoint.YWhole.Round(int_6));
			}
			drawObject.ShapeParam.Points = array;
		}
	}

	[CompilerGenerated]
	private static double smethod_41(LineTool lineTool_1)
	{
		return (lineTool_1.ShapeParam as LineParameter).Length;
	}

	[CompilerGenerated]
	private static ShapesMatrixEntry smethod_42(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0;
	}

	[CompilerGenerated]
	private static bool smethod_43(KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0)
	{
		return keyValuePair_0.Value.Count > 0;
	}

	[CompilerGenerated]
	private void method_22(CAMShapeTool camshapeTool_1)
	{
		CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camshapeTool_1.Clone());
	}

	[CompilerGenerated]
	private static IEnumerable<Edge> smethod_44(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AllEdges;
	}

	[CompilerGenerated]
	private static void smethod_45(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}

	[CompilerGenerated]
	private static IEnumerable<Edge> smethod_46(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AllEdges;
	}

	[CompilerGenerated]
	private static bool smethod_47(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static double smethod_48(IDrawObject idrawObject_0)
	{
		return (idrawObject_0.ShapeParam as LineParameter).Length;
	}

	[CompilerGenerated]
	private bool method_23(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AssociatedCloseShape.IsPointInside(MousePoint);
	}

	[CompilerGenerated]
	private static void smethod_49(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.ForceUpdate();
	}

	[CompilerGenerated]
	private static void smethod_50(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is LineTool)
		{
			idrawObject_0.ShapeParam.ChangeParameterOrder();
		}
	}

	[CompilerGenerated]
	private static void smethod_51(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is LineTool)
		{
			idrawObject_0.ShapeParam.ChangeParameterOrder();
		}
	}

	[CompilerGenerated]
	private static bool smethod_52(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is LineTool;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_53(IDrawObject idrawObject_0)
	{
		return idrawObject_0;
	}

	[CompilerGenerated]
	private static RectangleF smethod_54(IDrawObject idrawObject_0)
	{
		return idrawObject_0.GetBoundingRect();
	}

	[CompilerGenerated]
	private static bool smethod_55(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Key is LineTool;
	}

	[CompilerGenerated]
	private static double smethod_56(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Location.X;
	}

	[CompilerGenerated]
	private static double smethod_57(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Location.Y;
	}

	[CompilerGenerated]
	private static double smethod_58(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Width;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_59(IDrawObject idrawObject_0)
	{
		return idrawObject_0;
	}

	[CompilerGenerated]
	private static RectangleF smethod_60(IDrawObject idrawObject_0)
	{
		return idrawObject_0.GetBoundingRect();
	}

	[CompilerGenerated]
	private static bool smethod_61(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Key is LineTool;
	}

	[CompilerGenerated]
	private static double smethod_62(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Location.X;
	}

	[CompilerGenerated]
	private static double smethod_63(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Location.Y;
	}

	[CompilerGenerated]
	private static double smethod_64(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Width;
	}

	[CompilerGenerated]
	private static UnitPoint smethod_65(LineTool lineTool_1)
	{
		return LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_66(LineTool lineTool_1)
	{
		return LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
	}

	[CompilerGenerated]
	private static bool smethod_67(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static IEnumerable<Edge> smethod_68(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.CommonDrawObjs.Select((IDrawObject idrawObject_0) => new Edge(idrawObject_0));
	}

	[CompilerGenerated]
	private static bool smethod_69(Edge edge_0)
	{
		return !edge_0.IsAdded;
	}

	[CompilerGenerated]
	private static double smethod_70(Edge edge_0)
	{
		return edge_0.BoundingRectangle.Location.X;
	}

	[CompilerGenerated]
	private static double smethod_71(Edge edge_0)
	{
		return edge_0.BoundingRectangle.Location.Y;
	}

	[CompilerGenerated]
	private static bool smethod_72(Edge edge_0)
	{
		return !edge_0.IsAdded;
	}

	[CompilerGenerated]
	private static bool smethod_73(Edge edge_0)
	{
		return !edge_0.IsAdded;
	}

	[CompilerGenerated]
	private static bool smethod_74(Edge edge_0)
	{
		return edge_0 != null;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_75(Edge edge_0)
	{
		return edge_0.DrawObject;
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_76(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.GetPolylinePoints(isAllPoints: false);
	}

	[CompilerGenerated]
	private static void smethod_77(Edge edge_0)
	{
		edge_0.IsAdded = false;
	}

	[CompilerGenerated]
	private static bool smethod_78(Edge edge_0)
	{
		return !edge_0.IsAdded;
	}

	[CompilerGenerated]
	private static Edge smethod_79(IDrawObject idrawObject_0)
	{
		return new Edge(idrawObject_0);
	}

	[CompilerGenerated]
	private static IEnumerable<Edge> smethod_80(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AvailableEdges;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_81(Edge edge_0)
	{
		return edge_0.DrawObject;
	}

	[CompilerGenerated]
	private static bool smethod_82(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects.Count > 1;
	}

	[CompilerGenerated]
	private static IEnumerable<CloseShapeTool> smethod_83(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects;
	}

	[CompilerGenerated]
	private static IEnumerable<Edge> smethod_84(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AvailableEdges;
	}

	[CompilerGenerated]
	private static double smethod_85(Edge edge_0)
	{
		return edge_0.BoundingRectangle.Location.X;
	}

	[CompilerGenerated]
	private static double smethod_86(Edge edge_0)
	{
		return edge_0.BoundingRectangle.Location.Y;
	}

	[CompilerGenerated]
	private static bool smethod_87(Edge edge_0)
	{
		return edge_0 != null;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_88(Edge edge_0)
	{
		return edge_0.DrawObject;
	}

	[CompilerGenerated]
	private static void smethod_89(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.IsOuterShape = false;
	}

	[CompilerGenerated]
	private static void smethod_90(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.ClearParentObjects();
	}

	[CompilerGenerated]
	private static IDrawObject smethod_91(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}

	[CompilerGenerated]
	private static IDrawObject smethod_92(IDrawObject idrawObject_0)
	{
		IDrawObject drawObject = idrawObject_0.Clone();
		drawObject.IsSelected = false;
		drawObject.Id = idrawObject_0.Id;
		return drawObject;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_93(IDrawObject idrawObject_0)
	{
		IDrawObject drawObject = idrawObject_0.Clone();
		drawObject.IsSelected = false;
		return drawObject;
	}

	[CompilerGenerated]
	private static double smethod_94(LineTool lineTool_1)
	{
		return lineTool_1.GetBoundingRect().Location.X;
	}

	[CompilerGenerated]
	private static double smethod_95(LineTool lineTool_1)
	{
		return lineTool_1.GetBoundingRect().Location.Y;
	}

	[CompilerGenerated]
	private static bool smethod_96(LineTool lineTool_1)
	{
		return lineTool_1 != null;
	}

	[CompilerGenerated]
	private static IEnumerable<string> smethod_97(List<string> list_0)
	{
		return list_0;
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_98(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.Points;
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_99(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.Points;
	}

	[CompilerGenerated]
	private static double smethod_100(UnitPoint unitPoint_2)
	{
		return unitPoint_2.X;
	}

	[CompilerGenerated]
	private static double smethod_101(UnitPoint unitPoint_2)
	{
		return unitPoint_2.Y;
	}

	[CompilerGenerated]
	private static LineTool smethod_102(Class1918 class1918_0)
	{
		return class1918_0.Line;
	}

	[CompilerGenerated]
	private static bool smethod_103(Class1918 class1918_0)
	{
		return class1918_0.Boolean_0;
	}

	[CompilerGenerated]
	private static string smethod_104(Class1918 class1918_0)
	{
		return class1918_0.Line.Id;
	}

	[CompilerGenerated]
	private static LineTool smethod_105(Class1918 class1918_0)
	{
		return class1918_0.Line;
	}

	[CompilerGenerated]
	private static Edge smethod_106(Class1918 class1918_0)
	{
		return new Edge(class1918_0.Line);
	}

	[CompilerGenerated]
	private static bool smethod_107(Class1918 class1918_0)
	{
		return class1918_0.Boolean_0;
	}

	[CompilerGenerated]
	private static string smethod_108(Class1918 class1918_0)
	{
		return class1918_0.Line.Id;
	}

	[CompilerGenerated]
	private static ShapesMatrixEntry smethod_109(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0;
	}

	[CompilerGenerated]
	private static bool smethod_110(KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0)
	{
		return keyValuePair_0.Value.Count > 0;
	}

	[CompilerGenerated]
	private static double smethod_111(UnitPoint unitPoint_2)
	{
		return unitPoint_2.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_112(UnitPoint unitPoint_2)
	{
		return unitPoint_2.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_113(UnitPoint unitPoint_2)
	{
		return unitPoint_2.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_114(UnitPoint unitPoint_2)
	{
		return unitPoint_2.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_115(UnitPoint unitPoint_2)
	{
		return unitPoint_2.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_116(UnitPoint unitPoint_2)
	{
		return unitPoint_2.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_117(UnitPoint unitPoint_2)
	{
		return unitPoint_2.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_118(UnitPoint unitPoint_2)
	{
		return unitPoint_2.YWhole;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_119(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.CommonDrawObjs;
	}
}
