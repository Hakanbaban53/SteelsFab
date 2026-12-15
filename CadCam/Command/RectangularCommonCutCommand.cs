using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class RectangularCommonCutCommand : BaseCommand
{
	public delegate void AutoCommonCutPartCutOrderPostEventHandler();

	[CompilerGenerated]
	private sealed class Class1054
	{
		private sealed class Class1055
		{
			public Class1054 class1054_0;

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
	private sealed class Class1056
	{
		public Class1054 class1054_0;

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
	private sealed class Class1057
	{
		public Class1056 class1056_0;

		public Class1054 class1054_0;

		public KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0;

		public void method_0(Edge edge_0)
		{
			KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = keyValuePair_0;
			keyValuePair.Key.AddCommonDrawObjId(edge_0.DrawObject.Id);
			edge_0.IsAdded = true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1058
	{
		public List<IDrawObject> list_0;

		public RectangularCommonCutCommand rectangularCommonCutCommand_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == (list_0.First() as CAMShapeTool).UniqueID;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1059
	{
		public Class1058 class1058_0;

		public CAMShapeTool shape;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null)
			{
				return leadPoint_0.CamShape.UniqueID == shape.UniqueID;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1060
	{
		public int int_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.IsSelected = false;
			camshapeTool_0.CommoncutGroupId = int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1061
	{
		public int int_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.IsSelected = false;
			camshapeTool_0.CommoncutGroupId = int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1062
	{
		public int int_0;

		public bool method_0(int int_1)
		{
			return int_1 != int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class1063
	{
		public int int_0;

		public int int_1;

		public List<IDrawObject> list_0;

		private static Func<IDrawObject, bool> func_0;

		public void method_0(List<CAMShapeTool> list_1)
		{
			int_0 += list_1.Count;
		}

		public bool method_1(int int_2)
		{
			return int_2 != int_1;
		}

		public void method_2(CAMShapeTool camshapeTool_0)
		{
			list_0.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider).ToList());
		}

		private static bool smethod_0(IDrawObject idrawObject_0)
		{
			if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
			{
				return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1064
	{
		public Class1063 class1063_0;

		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1065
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
	private sealed class Class1066
	{
		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}
	}

	[CompilerGenerated]
	private sealed class Class1067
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
	private sealed class Class1068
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
	private sealed class Class1069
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
	private sealed class Class1070
	{
		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.Move(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class1071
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
	private sealed class Class1072
	{
		public Class1071 class1071_0;

		public double double_0;

		public double double_1;

		public bool method_0(LineTool lineTool_0)
		{
			if (!smethod_11(double_0, double_1, lineTool_0.LineParam.StartPoint.YWhole) && !smethod_11(double_0, double_1, lineTool_0.LineParam.EndPoint.YWhole))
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
	private sealed class Class1073
	{
		public Class1071 class1071_0;

		public double double_0;

		public double double_1;

		public bool method_0(LineTool lineTool_0)
		{
			if (!smethod_11(double_0, double_1, lineTool_0.LineParam.StartPoint.XWhole) && !smethod_11(double_0, double_1, lineTool_0.LineParam.EndPoint.XWhole))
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
	private sealed class Class1074
	{
		public List<LineTool> list_0;

		public double double_0;

		public UnitPoint unitPoint_0;

		public LineTool lineTool_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.AddRange((from lineTool_1 in camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
				where lineTool_1 != lineTool_0 && lineTool_1.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && lineTool_1.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore
				select lineTool_1).ToList());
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

		public bool method_4(LineTool lineTool_1)
		{
			if (lineTool_1 != lineTool_0 && lineTool_1.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider)
			{
				return lineTool_1.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1075
	{
		public Class1074 class1074_0;

		public double double_0;

		public double double_1;

		public bool method_0(LineTool lineTool_0)
		{
			if (!smethod_11(double_0, double_1, lineTool_0.LineParam.StartPoint.YWhole) && !smethod_11(double_0, double_1, lineTool_0.LineParam.EndPoint.YWhole))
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
	private sealed class Class1076
	{
		public Class1074 class1074_0;

		public double double_0;

		public double double_1;

		public bool method_0(LineTool lineTool_0)
		{
			if (!smethod_11(double_0, double_1, lineTool_0.LineParam.StartPoint.XWhole) && !smethod_11(double_0, double_1, lineTool_0.LineParam.EndPoint.XWhole))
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
	private sealed class Class1077
	{
		public CloseShapeTool closeShapeTool_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return unitPoint_0.EqualsInPrecision4(closeShapeTool_0.CenterOfGravityPoint);
		}
	}

	[CompilerGenerated]
	private sealed class Class1078
	{
		private sealed class Class1079
		{
			public Class1078 class1078_0;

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
	private sealed class Class1080
	{
		public Class1078 class1078_0;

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
	private sealed class Class1081
	{
		public Class1080 class1080_0;

		public Class1078 class1078_0;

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
			double num = smethod_33(edge_0, edge_2);
			double num2 = smethod_33(edge_0, edge_3);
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
	private sealed class Class1082
	{
		public Edge edge_0;

		public List<string> list_0;

		public bool method_0(Edge edge_1)
		{
			return edge_1.Id.Equals(edge_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1083
	{
		public Class1082 class1082_0;

		public Edge edge_0;

		public string string_0;

		public Edge edge_1;

		public bool method_0(Edge edge_2)
		{
			if (!edge_2.Id.Equals(string_0))
			{
				return !class1082_0.list_0.Contains(edge_2.Id);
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
			double num = smethod_33(edge_0, edge_2);
			double num2 = smethod_33(edge_0, edge_3);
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
	private sealed class Class1084
	{
		public CommonCutShapeDetails commonCutShapeDetails_0;

		public List<LineTool> list_0;
	}

	[CompilerGenerated]
	private sealed class Class1085
	{
		private sealed class Class1086
		{
			public Class1085 class1085_0;

			public Class1084 class1084_0;

			public string string_0;

			public bool method_0(IDrawObject idrawObject_0)
			{
				return idrawObject_0.Id.Equals(string_0);
			}
		}

		public Class1084 class1084_0;

		public List<IDrawObject> list_0;

		public void method_0(string string_0)
		{
			Class1084 class1084_0 = this.class1084_0;
			int num = list_0.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
			if (num != -1)
			{
				list_0.RemoveAt(num);
				this.class1084_0.commonCutShapeDetails_0.CollidableEdges.Add(this.class1084_0.list_0[num].Id);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class1087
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
	private sealed class Class1088
	{
		public LineTool lineTool_0;

		public bool method_0(LineTool lineTool_1)
		{
			return lineTool_1.Id.Equals(lineTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1089
	{
		public Class1088 class1088_0;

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
			double num = smethod_32(lineTool_2.LineParam.StartPoint, lineTool_2.LineParam.EndPoint, lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
			num = (360.0 + num) % 360.0;
			double num2 = smethod_32(lineTool_3.LineParam.StartPoint, lineTool_3.LineParam.EndPoint, lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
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
	private sealed class Class1090
	{
		public LineTool lineTool_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Equals(lineTool_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class1091
	{
		public LineParameter l1;

		public bool method_0(LineTool lineTool_0)
		{
			return l1.EndPoint.IsEqual(lineTool_0.LineParam.StartPoint);
		}
	}

	[CompilerGenerated]
	private sealed class Class1092
	{
		public RectangleF rectangleF_0;

		public bool method_0(ShapesMatrixEntry shapesMatrixEntry_0)
		{
			return shapesMatrixEntry_0.AssociatedCloseShape.BoundingBox.IntersectsWith(rectangleF_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1093
	{
		public Class1092 class1092_0;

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
	private sealed class Class1094
	{
		private sealed class Class1095
		{
			public Class1094 class1094_0;

			public Class1092 class1092_0;

			public string string_0;

			public bool method_0(IDrawObject idrawObject_0)
			{
				return idrawObject_0.Id.Equals(string_0);
			}
		}

		public Class1092 class1092_0;

		public List<string> list_0;

		public CloseShapeTool closeShapeTool_0;

		public IEnumerable<IDrawObject> method_0(string string_0)
		{
			Class1092 class1092_0 = this.class1092_0;
			return closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0.Id.Equals(list_0.First());
		}
	}

	[CompilerGenerated]
	private sealed class Class1096
	{
		public Class1094 class1094_0;

		public Class1092 class1092_0;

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
	private sealed class Class1097
	{
		public Class1096 class1096_0;

		public Class1094 class1094_0;

		public Class1092 class1092_0;

		public KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0;

		public void method_0(Edge edge_0)
		{
			KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair = keyValuePair_0;
			keyValuePair.Key.AddCommonDrawObjId(edge_0.DrawObject.Id);
			edge_0.IsAdded = true;
		}
	}

	[CompilerGenerated]
	private sealed class Class1098
	{
		public Class1094 class1094_0;

		public Class1092 class1092_0;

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
	private sealed class Class1099
	{
		public RectangleF rectangleF_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.BoundingBox.IntersectsWith(rectangleF_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1100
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
	private sealed class Class1101
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return smethod_27(unitPoint_1, unitPoint_0, 0.001);
		}

		public bool method_1(UnitPoint unitPoint_1)
		{
			return smethod_27(unitPoint_1, unitPoint_0, 0.001);
		}
	}

	[CompilerGenerated]
	private sealed class Class1102
	{
		public UnitPoint unitPoint_0;

		public bool method_0(UnitPoint unitPoint_1)
		{
			return smethod_27(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
		}

		public bool method_1(UnitPoint unitPoint_1)
		{
			return !smethod_27(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
		}

		public bool method_2(UnitPoint unitPoint_1)
		{
			return smethod_27(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
		}
	}

	[CompilerGenerated]
	private sealed class Class1103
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
	private sealed class Class1104
	{
		public List<Edge> list_0;

		public void method_0(LineTool lineTool_0)
		{
			list_0.Add(new Edge(lineTool_0));
		}
	}

	[CompilerGenerated]
	private sealed class Class1105
	{
		public int int_0;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			smethod_44(closeShapeTool_0.CloseShapeParam.DrawingObjects, int_0);
			closeShapeTool_0.ForceUpdate();
		}
	}

	[CompilerGenerated]
	private sealed class Class1106
	{
		public UnitPoint unitPoint_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.BoundingBoxCenter.EqualsInPrecision(unitPoint_0, 0.09);
		}
	}

	[CompilerGenerated]
	private sealed class Class1107
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.BoundingBoxCenter.EqualsInPrecision(camshapeTool_0.BoundingBoxCenter, 0.09);
		}
	}

	[CompilerGenerated]
	private sealed class Class1108
	{
		public UnitPoint unitPoint_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.BoundingBoxCenter.EqualsInPrecision(unitPoint_0, 0.09);
		}
	}

	[CompilerGenerated]
	private sealed class Class1109
	{
		public UnitPoint unitPoint_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return new UnitPoint(camshapeTool_0.BoundingBox.Location).EqualsInPrecision(unitPoint_0, 0.09);
		}
	}

	[CompilerGenerated]
	private sealed class Class1110
	{
		private sealed class Class1111
		{
			public Class1110 class1110_0;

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
	private sealed class Class1112
	{
		private sealed class Class1113
		{
			public Class1112 class1112_0;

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
	private sealed class Class1114
	{
		public RectangleF rectangleF_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1115
	{
		public RectangleF rectangleF_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_0);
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

	private static List<CAMShapeTool> list_0 = new List<CAMShapeTool>();

	private RectangleF rectangleF_0;

	private int int_4;

	private bool bool_4;

	private bool bool_5;

	private RectangleF rectangleF_1;

	private int int_5 = -1;

	private static double double_4 = 0.0;

	private static double double_5 = 0.0;

	private int int_6;

	private int int_7;

	private List<CAMShapeTool> list_1 = new List<CAMShapeTool>();

	private List<List<CAMShapeTool>> list_2 = new List<List<CAMShapeTool>>();

	private bool bool_6;

	private Avalonia.Controls.Window window_0;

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
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_4;

	[CompilerGenerated]
	private static Func<CAMShapeTool, string> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_6;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_7;

	[CompilerGenerated]
	private static Func<CAMShapeTool, string> func_8;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_9;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<Edge>> func_10;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_11;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_12;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_13;

	[CompilerGenerated]
	private static Func<IDrawObject, double> func_14;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_1;

	[CompilerGenerated]
	private static Action<IDrawObject> action_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_15;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_16;

	[CompilerGenerated]
	private static Func<IDrawObject, RectangleF> func_17;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, bool> func_18;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_19;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_20;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_21;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_22;

	[CompilerGenerated]
	private static Func<IDrawObject, RectangleF> func_23;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, bool> func_24;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_25;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_26;

	[CompilerGenerated]
	private static Func<KeyValuePair<IDrawObject, RectangleF>, double> func_27;

	[CompilerGenerated]
	private static Func<LineTool, UnitPoint> func_28;

	[CompilerGenerated]
	private static Func<LineTool, UnitPoint> func_29;

	[CompilerGenerated]
	private static Func<LineTool, UnitPoint> func_30;

	[CompilerGenerated]
	private static Func<LineTool, UnitPoint> func_31;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_32;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<Edge>> func_33;

	[CompilerGenerated]
	private static Func<Edge, bool> func_34;

	[CompilerGenerated]
	private static Func<Edge, double> func_35;

	[CompilerGenerated]
	private static Func<Edge, double> func_36;

	[CompilerGenerated]
	private static Func<Edge, bool> func_37;

	[CompilerGenerated]
	private static Func<Edge, bool> func_38;

	[CompilerGenerated]
	private static Func<Edge, bool> func_39;

	[CompilerGenerated]
	private static Func<Edge, IDrawObject> func_40;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<UnitPoint>> func_41;

	[CompilerGenerated]
	private static Action<Edge> action_3;

	[CompilerGenerated]
	private static Func<Edge, bool> func_42;

	[CompilerGenerated]
	private static Func<IDrawObject, Edge> func_43;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<Edge>> func_44;

	[CompilerGenerated]
	private static Func<Edge, IDrawObject> func_45;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_46;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<CloseShapeTool>> func_47;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<Edge>> func_48;

	[CompilerGenerated]
	private static Func<Edge, double> func_49;

	[CompilerGenerated]
	private static Func<Edge, double> func_50;

	[CompilerGenerated]
	private static Func<Edge, bool> func_51;

	[CompilerGenerated]
	private static Func<Edge, IDrawObject> func_52;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_4;

	[CompilerGenerated]
	private static Action<CloseShapeTool> action_5;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_53;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_54;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_55;

	[CompilerGenerated]
	private static Func<LineTool, double> func_56;

	[CompilerGenerated]
	private static Func<LineTool, double> func_57;

	[CompilerGenerated]
	private static Func<LineTool, bool> func_58;

	[CompilerGenerated]
	private static Func<List<string>, IEnumerable<string>> func_59;

	[CompilerGenerated]
	private static Func<IDrawObject, IEnumerable<UnitPoint>> func_60;

	[CompilerGenerated]
	private static Func<IDrawObject, IEnumerable<UnitPoint>> func_61;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_62;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_63;

	[CompilerGenerated]
	private static Func<Class1918, LineTool> func_64;

	[CompilerGenerated]
	private static Func<Class1918, bool> func_65;

	[CompilerGenerated]
	private static Func<Class1918, string> func_66;

	[CompilerGenerated]
	private static Func<Class1918, LineTool> func_67;

	[CompilerGenerated]
	private static Func<Class1918, Edge> func_68;

	[CompilerGenerated]
	private static Func<Class1918, bool> func_69;

	[CompilerGenerated]
	private static Func<Class1918, string> func_70;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, ShapesMatrixEntry> func_71;

	[CompilerGenerated]
	private static Func<KeyValuePair<ShapesMatrixEntry, List<Edge>>, bool> func_72;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_73;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_74;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_75;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_76;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_77;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_78;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_79;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_80;

	[CompilerGenerated]
	private static Func<ShapesMatrixEntry, IEnumerable<IDrawObject>> func_81;

	[CompilerGenerated]
	private static Func<IDrawObject, UnitPoint> func_82;

	[CompilerGenerated]
	private static Func<IDrawObject, UnitPoint> func_83;

	[CompilerGenerated]
	private static Func<IDrawObject, UnitPoint> func_84;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CloseShapeTool> func_85;

	[CompilerGenerated]
	private static Func<CAMShapeTool, CloseShapeTool> func_86;

	private Avalonia.Controls.Window ParentWindow
	{
		get
		{
			if (window_0 != null)
			{
				return window_0;
			}
			window_0 = GetParentWindow();
			return window_0;
		}
	}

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
			ManualCommonCutType = CommonEnums.ManualCommonCutType.MovementFirst;
			ManualCommonCutLevel = CommonEnums.ManualCommonCutLevel.MultipleLines;
			CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelect;
			method_3();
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
					method_4();
					bool_3 = true;
				}
				else
				{
					method_5();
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

	public override void Cancel()
	{
		if (CurrentOperationStatus != CommandEnums.CommandStatus.CommonCutEdgeSelect)
		{
			UndoRedoCommand undoRedoCommand = new UndoRedoCommand(CommonEnums.eCommandType.Undo);
			undoRedoCommand.CurrentCanvas = CurrentCanvas;
			UndoRedoCommand undoRedoCommand2 = undoRedoCommand;
			undoRedoCommand2.Execute();
		}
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
		GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(camshapeTool_1);
		if (camshapeTool_1 == null)
		{
			return null;
		}
		camshapeTool_1 = smethod_43(camshapeTool_1.Clone() as CAMShapeTool, 3);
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
				closeShapeTool_0.FamilyId = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer.FamilyId;
				camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0;
				HashSet<string> hashSet_0 = new HashSet<string>();
				List<CloseShapeTool> list = new List<CloseShapeTool>();
				list.Add(closedShapeOuterLayer);
				if (!smethod_22(list, closeShapeTool_0, ref hashSet_0))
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
						goto IL_041e;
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
				goto IL_041e;
				IL_041e:
				MirroredCommonCut mirroredCommonCut = new MirroredCommonCut();
				mirroredCommonCut.ModifiedShape = camshapeTool_2.Clone() as CAMShapeTool;
				mirroredCommonCut.OriginalShape = camshapeTool_1.Clone() as CAMShapeTool;
				mirroredCommonCut.RefLine = lineTool2;
				mirroredCommonCut.Parent = normalCommonCut2;
				MirroredCommonCut commonCutType_ = mirroredCommonCut;
				shapesMatrix.AddShapesMatrixEntry(closeShapeTool_0.CenterOfGravityPoint, list2, closeShapeTool_0, camshapeTool_2, commonCutType_, hashSet_0.ToList());
				smethod_16(shapesMatrix);
				if (shapesMatrix.OuterCloseshape != null)
				{
					smethod_15(shapesMatrix);
					smethod_14(shapesMatrix);
					CAMShapeTool cAMShapeTool = smethod_17(shapesMatrix);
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
			if (!method_1(wpfcamCanvas_, camshapeTool_))
			{
				break;
			}
			if (CurrentCanvas.DataModel.SelectedObjects.Any((IDrawObject idrawObject_0) => (idrawObject_0 as CAMShapeTool).CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId))
			{
				List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.Cast<CAMShapeTool>().ToList();
				List<int> list2 = list.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId).Distinct().ToList();
				if (list2 == null)
				{
					break;
				}
				if (list2.Count > 1)
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
					CurrentCanvas.SetCommand(new NoneCommand());
					CurrentCanvas.DataModel.RemoveSelectedObjects();
					break;
				}
				List<string> list3 = list.Select((CAMShapeTool cAMShapeTool) => cAMShapeTool.Id).Distinct().ToList();
				if (list3 == null)
				{
					break;
				}
				if (list3.Count > 1)
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
					CurrentCanvas.SetCommand(new NoneCommand());
					CurrentCanvas.DataModel.RemoveSelectedObjects();
					break;
				}
				bool flag = false;
				foreach (CAMShapeTool item in list)
				{
					if (flag = method_2(item, wpfcamCanvas_))
					{
						camshapeTool_0 = item.Clone() as CAMShapeTool;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
				list_0.Clear();
				list_0.AddRange(list);
				CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
			}
			else
			{
				if (!method_2(camshapeTool_, wpfcamCanvas_))
				{
					break;
				}
				CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelected;
			}
			if (!bool_3)
			{
				method_4();
				bool_3 = true;
			}
			break;
		}
		case CommandEnums.CommandStatus.CommonCutEdgeSelected:
			if (bool_3)
			{
				method_6();
			}
			CurrentOperationStatus = CommandEnums.CommandStatus.None;
			break;
		}
	}

	private bool method_1(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_1)
	{
		if (wpfcamCanvas_0.ToolPath.FindLeadPointIndex(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer) != -1)
		{
			DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_FAIL_LEAD_ALREADY_EXISTS"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			return false;
		}
		if (LeadHelper.HasMicroJoint(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer))
		{
			DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_FAIL_HAS_MICROJOINT"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			return false;
		}
		if (BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut(camshapeTool_1))
		{
			DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_FAIL_HAS_BEVEL"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			return false;
		}
		return true;
	}

	private bool method_2(CAMShapeTool camshapeTool_1, WPFCamCanvas wpfcamCanvas_0)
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

	private void method_3()
	{
		shapesMatrix_0 = new ShapesMatrix();
		List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
		if (list.Count == 0)
		{
			CurrentCanvas.SetCommand(new NoneCommand());
		}
		else if (!(CurrentCanvas is WPFCadCanvas))
		{
			bool_3 = false;
			CurrentOperationStatus = CommandEnums.CommandStatus.CommonCutEdgeSelect;
		}
	}

	private void method_4()
	{
		CAMShapeTool cAMShapeTool = null;
		shapesMatrix_0 = new ShapesMatrix();
		List<IDrawObject> list_0 = CurrentCanvas.DataModel.SelectedObjects.ToList();
		if (list_0.Count == 0)
		{
			CurrentCanvas.SetCommand(new NoneCommand());
		}
		else
		{
			if (CurrentCanvas is WPFCadCanvas)
			{
				return;
			}
			WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
			if (list_0.Any((IDrawObject idrawObject_0) => (idrawObject_0 as CAMShapeTool).CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId))
			{
				List<CAMShapeTool> list = list_0.Cast<CAMShapeTool>().ToList();
				List<int> list2 = list.Select((CAMShapeTool camshapeTool_1) => camshapeTool_1.CommoncutGroupId).Distinct().ToList();
				if (list2 == null)
				{
					return;
				}
				if (list2.Count > 1)
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
					CurrentCanvas.SetCommand(new NoneCommand());
					CurrentCanvas.DataModel.RemoveSelectedObjects();
					return;
				}
				List<string> list3 = list.Select((CAMShapeTool camshapeTool_1) => camshapeTool_1.Id).Distinct().ToList();
				if (list3 == null)
				{
					return;
				}
				if (list3.Count > 1)
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_SHAPES_FOR_RECTANGULAR_COMMON_CUT"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
					CurrentCanvas.SetCommand(new NoneCommand());
					CurrentCanvas.DataModel.RemoveSelectedObjects();
					return;
				}
				bool_6 = true;
				cAMShapeTool = list.First();
				if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_2(0.01))
				{
					bool_5 = true;
				}
				if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_3(0.01))
				{
					bool_4 = true;
				}
				using (List<CAMShapeTool>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Predicate<LeadPoint> predicate = null;
						CAMShapeTool shape = enumerator.Current;
						ToolPath toolPath = wPFCamCanvas.ToolPath;
						predicate = (LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == shape.UniqueID;
						toolPath.RemoveAll(predicate);
					}
				}
				list.ForEach((CAMShapeTool camshapeTool_1) =>
				{
					this.list_1.Add(camshapeTool_1.Clone() as CAMShapeTool);
				});
				camshapeTool_0 = smethod_43(camshapeTool_0.Clone() as CAMShapeTool, 3);
				CAMShapeTool cAMShapeTool2 = list_0.First() as CAMShapeTool;
				GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(cAMShapeTool);
				string string_ = Convert.ToString(cAMShapeTool2.Data);
				IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(string_, wPFCamCanvas);
				if (partInfoFromData == null)
				{
					return;
				}
				partInfoFromData.UpdateNestedPartQuantity(-this.list_1.Count, wPFCamCanvas.CurrentSheetReplicateCount);
				int_4 = PartPanelHelper.GetRemainingShapeCount(partInfoFromData, wPFCamCanvas.CurrentSheetReplicateCount);
				CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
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
					CAMShapeTool cAMShapeTool3 = camshapeTool_0.Clone() as CAMShapeTool;
					LineTool lineTool_ = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(int_5);
					List<CAMShapeTool> list_1 = list_0.Cast<CAMShapeTool>().ToList();
					double_4 = smethod_10(list_1, lineTool_, bool_7: true);
					double_5 = smethod_10(list_1, lineTool_, bool_7: false);
				}
				List<IDrawObject> list4 = new List<IDrawObject>();
				foreach (CAMShapeTool item in list)
				{
					list4.AddRange(item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).ToList());
				}
				list4 = ShapeHelper.ArrangeShapesInContinuousOrder(list4, CommonEnums.eArc3PDirection.kCW);
				int num3 = 0;
				while (true)
				{
					if (num3 < list4.Count)
					{
						IDrawObject drawObject = list4[num3];
						if (drawObject is LineTool && drawObject.PointInObject(wPFCamCanvas, MousePoint))
						{
							break;
						}
						num3++;
						continue;
					}
					return;
				}
				int_5 = num3;
				return;
			}
			bool_6 = false;
			cAMShapeTool = list_0.First() as CAMShapeTool;
			GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(cAMShapeTool);
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_2(0.01))
			{
				bool_5 = true;
			}
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.smethod_3(0.01))
			{
				bool_4 = true;
			}
			CAMShapeTool cAMShapeTool4 = cAMShapeTool.Clone() as CAMShapeTool;
			cAMShapeTool = cAMShapeTool4;
			camshapeTool_0 = cAMShapeTool;
			wPFCamCanvas.ToolPath.RemoveAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.UniqueID == (list_0.First() as CAMShapeTool).UniqueID);
			camshapeTool_0 = smethod_43(camshapeTool_0.Clone() as CAMShapeTool, 3);
			CAMShapeTool cAMShapeTool5 = list_0.First() as CAMShapeTool;
			string string_2 = Convert.ToString(cAMShapeTool5.Data);
			IPartInfo partInfoFromData2 = PartPanelHelper.GetPartInfoFromData(string_2, wPFCamCanvas);
			if (partInfoFromData2 != null)
			{
				partInfoFromData2.UpdateNestedPartQuantity(-1, wPFCamCanvas.CurrentSheetReplicateCount);
				int_4 = PartPanelHelper.GetRemainingShapeCount(partInfoFromData2, wPFCamCanvas.CurrentSheetReplicateCount);
				CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
				CurrentCanvas.DataModel.DeleteSelectedObjects();
				Configuration configuration2 = Configuration.GetConfiguration();
				double num4 = configuration2.SheetWidth - configuration2.SheetLeftMargin - configuration2.SheetRightMargin;
				double num5 = configuration2.SheetHeight - configuration2.SheetTopMargin - configuration2.SheetBottomMargin;
				double sheetLeftMargin2 = configuration2.SheetLeftMargin;
				double sheetTopMargin2 = configuration2.SheetTopMargin;
				rectangleF_1 = new RectangleF(sheetLeftMargin2, sheetTopMargin2, num4, num5);
				rectangleF_0 = RectangleF.Empty;
				bool_3 = true;
				if (ManualCommonCutType == CommonEnums.ManualCommonCutType.MovementFirst)
				{
					CAMShapeTool cAMShapeTool6 = camshapeTool_0.Clone() as CAMShapeTool;
					LineTool lineTool_2 = cAMShapeTool6.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>().ElementAt(int_5);
					double_4 = smethod_9(cAMShapeTool6.CAMShapeParam.ClosedShapeOuterLayer, lineTool_2, bool_7: true);
					double_5 = smethod_9(cAMShapeTool6.CAMShapeParam.ClosedShapeOuterLayer, lineTool_2, bool_7: false);
				}
			}
		}
	}

	private void method_5()
	{
		try
		{
			if (!method_8(shapesMatrix_0))
			{
				return;
			}
			if (bool_6)
			{
				if (list_2.Count <= 0)
				{
					return;
				}
				CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
				int num = 0;
				{
					foreach (List<CAMShapeTool> item in list_2)
					{
						if (item.Count == 0)
						{
							continue;
						}
						num += item.Count;
						if (num <= int_4)
						{
							item.ForEach((CAMShapeTool camshapeTool_1) =>
							{
								CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camshapeTool_1.Clone());
							});
						}
					}
					return;
				}
			}
			if (list_1.Count > 0)
			{
				CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
				list_1.ForEach((CAMShapeTool camshapeTool_1) =>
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

	private void method_6()
	{
		CurrentCanvas.DataModel.BackgroundLayer.DeleteAll();
		if (CurrentCanvas is WPFCamCanvas)
		{
			if (bool_6)
			{
				if (list_2.Count > 0)
				{
					int num = 0;
					List<CAMShapeTool> list = new List<CAMShapeTool>();
					foreach (List<CAMShapeTool> item in list_2)
					{
						if (item.Count != 0)
						{
							num += item.Count;
							if (num <= int_4)
							{
								list.AddRange(item);
							}
						}
					}
					if (list.Count > 0)
					{
						CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
						List<CAMShapeTool> shapesInCuttingOrder = CuttingOrderHelper.GetShapesInCuttingOrder(list);
						CurrentCanvas.DataModel.RectangularCommonCutObjects(shapesInCuttingOrder);
						CommonCutBySelectionCommand commonCutBySelectionCommand = new CommonCutBySelectionCommand();
						foreach (CAMShapeTool item2 in shapesInCuttingOrder)
						{
							List<IDrawObject> list2 = item2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId();
							GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(item2);
							CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(item2.UniqueID, item2.CAMShapeParam.ClosedShapeOuterLayer.Id, list2));
						}
						commonCutBySelectionCommand.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder);
						int int_0 = ApplicationExtensions.GetNextBaseIndex();
						shapesInCuttingOrder.ForEach((CAMShapeTool camshapeTool_0) =>
						{
							camshapeTool_0.IsSelected = false;
							camshapeTool_0.CommoncutGroupId = int_0;
						});
						WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
						PartPanelHelper.GetPartInfoFromData(camshapeTool_0.Data.ToString(), wPFCamCanvas)?.UpdateNestedPartQuantity(shapesInCuttingOrder.Count, wPFCamCanvas.CurrentSheetReplicateCount);
						CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
					}
				}
			}
			else if (list_1.Count > 0)
			{
				CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
				List<CAMShapeTool> shapesInCuttingOrder2 = CuttingOrderHelper.GetShapesInCuttingOrder(list_1);
				CurrentCanvas.DataModel.RectangularCommonCutObjects(shapesInCuttingOrder2);
				CommonCutBySelectionCommand commonCutBySelectionCommand2 = new CommonCutBySelectionCommand();
				foreach (CAMShapeTool item3 in shapesInCuttingOrder2)
				{
					List<IDrawObject> list3 = item3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId();
					GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(item3);
					CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(item3.UniqueID, item3.CAMShapeParam.ClosedShapeOuterLayer.Id, list3));
				}
				commonCutBySelectionCommand2.ProcessCommoncutLinesByLengthForMoveLead(shapesInCuttingOrder2);
				int int_1 = ApplicationExtensions.GetNextBaseIndex();
				shapesInCuttingOrder2.ForEach((CAMShapeTool camshapeTool_0) =>
				{
					camshapeTool_0.IsSelected = false;
					camshapeTool_0.CommoncutGroupId = int_1;
				});
				WPFCamCanvas wPFCamCanvas2 = CurrentCanvas as WPFCamCanvas;
				PartPanelHelper.GetPartInfoFromData(camshapeTool_0.Data.ToString(), wPFCamCanvas2)?.UpdateNestedPartQuantity(shapesInCuttingOrder2.Count, wPFCamCanvas2.CurrentSheetReplicateCount);
				CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			}
		}
		CurrentCanvas.SetCommand(new NoneCommand());
	}

	private bool method_7()
	{
		UnitPoint unitPoint_ = smethod_42(rectangleF_1, MousePoint);
		RectangleF rectangleF_ = smethod_12(camshapeTool_0, unitPoint_);
		if (bool_6)
		{
			rectangleF_ = smethod_13(unitPoint_);
		}
		if (!rectangleF_.Equals(rectangleF_0))
		{
			if (!rectangleF_1.ContainsIn4Precision(rectangleF_))
			{
				rectangleF_ = smethod_41(rectangleF_1, rectangleF_);
			}
			rectangleF_0 = rectangleF_;
			if (bool_6)
			{
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
				int_6 = Convert.ToInt32(rectangleF_0.Height / boundingRectangle.Height);
				int_7 = Convert.ToInt32(rectangleF_0.Width / boundingRectangle.Width);
			}
			else
			{
				int_6 = Convert.ToInt32(rectangleF_0.Height / camshapeTool_0.BoundingBox.Height);
				int_7 = Convert.ToInt32(rectangleF_0.Width / camshapeTool_0.BoundingBox.Width);
			}
			return true;
		}
		return false;
	}

	private bool method_8(ShapesMatrix shapesMatrix_1)
	{
		switch (ManualCommonCutLevel)
		{
		default:
			return false;
		case CommonEnums.ManualCommonCutLevel.MultipleLines:
			if (bool_6)
			{
				return method_11(list_1);
			}
			return method_10();
		case CommonEnums.ManualCommonCutLevel.SingleLine:
			return method_14(shapesMatrix_1);
		}
	}

	private void method_9(ShapesMatrix shapesMatrix_1)
	{
		foreach (Edge item in shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges))
		{
			item.IsAdded = false;
		}
		smethod_16(shapesMatrix_1);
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

	private bool method_10()
	{
		if (!method_7())
		{
			return false;
		}
		list_1.Clear();
		list_1.Add(camshapeTool_0);
		RectangleF rectangleF_ = rectangleF_0;
		rectangleF_.Inflate(1.0, 1.0);
		method_12(0, 1, list_1.Last(), rectangleF_, bool_7: false);
		return true;
	}

	private bool method_11(List<CAMShapeTool> list_3)
	{
		if (!method_7())
		{
			return false;
		}
		list_2.Clear();
		list_2.Add(list_3.ToList());
		bool bool_ = false;
		RectangleF rectangleF_ = rectangleF_0;
		rectangleF_.Inflate(1.0, 1.0);
		List<CAMShapeTool> list_4 = list_2.Last();
		int num = 1;
		List<CAMShapeTool> list = list_2.Last();
		for (int i = 0; i < int_6; i++)
		{
			for (int j = num; j < int_7; j++)
			{
				method_13(i, j, list_4, rectangleF_, bool_);
				list_4 = list_2.Last();
				if (j == 0)
				{
					list = list_2.Last();
				}
			}
			num = 0;
			list_4 = list;
		}
		return true;
	}

	private void method_12(int int_8, int int_9, CAMShapeTool camshapeTool_1, RectangleF rectangleF_2, bool bool_7)
	{
		CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
		List<IDrawObject> list = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).ToList();
		IDrawObject item = list[int_5];
		list = list.OrderByDescending((IDrawObject idrawObject_0) => (idrawObject_0.ShapeParam as LineParameter).Length).ToList();
		int int_10 = list.IndexOf(item);
		List<int> list2 = new List<int>();
		if (int_10 != -1)
		{
			list2.Add(int_10);
			list2.AddRange(from num2 in Enumerable.Range(0, list.Count)
				where num2 != int_10
				select num2);
		}
		else
		{
			list2.AddRange(Enumerable.Range(0, list.Count));
		}
		List<IDrawObject> list_ = smethod_3(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		bool flag = false;
		foreach (int item2 in list2)
		{
			IDrawObject drawObject = list[item2];
			RectangleF rectangleF = method_22(int_8);
			RectangleF rectangleF2 = rectangleF;
			rectangleF2.Inflate(1.0, 1.0);
			foreach (CommonCutType item3 in method_16(cAMShapeTool, drawObject as LineTool, list_))
			{
				CAMShapeTool modifiedShape = item3.ModifiedShape;
				CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
				if (closeShapeTool == null)
				{
					continue;
				}
				closeShapeTool.FamilyId = modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.FamilyId;
				modifiedShape.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
				if (!rectangleF_2.ContainsIn4Precision(closeShapeTool.BoundingBox) || !rectangleF2.ContainsIn4Precision(closeShapeTool.BoundingBox))
				{
					continue;
				}
				if (list_1.Count >= int_4)
				{
					break;
				}
				if (!method_28(modifiedShape.BoundingBoxCenter) && !method_32(closeShapeTool))
				{
					HashSet<string> hashSet_ = new HashSet<string>();
					HashSet<string> hashSet_2 = new HashSet<string>();
					List<string> list_2 = new List<string>();
					modifiedShape = modifiedShape.Clone() as CAMShapeTool;
					if (method_35(closeShapeTool, ref hashSet_, ref hashSet_2, ref list_2, drawObject.Id, bool_7: false, bool_7))
					{
						list_1.Add(modifiedShape);
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (list_1.Count >= int_4)
		{
			return;
		}
		int_9++;
		CAMShapeTool camshapeTool_2 = list_1.Last();
		if (int_9 >= int_7)
		{
			int_8++;
			if (int_8 >= int_6)
			{
				return;
			}
			int num = list_1.Count - int_7;
			if (num < 0 || num > list_1.Count - 1)
			{
				return;
			}
			int_9 = 0;
			camshapeTool_2 = list_1[num];
		}
		method_12(int_8, int_9, camshapeTool_2, rectangleF_2, bool_7);
	}

	private void method_13(int int_8, int int_9, List<CAMShapeTool> list_3, RectangleF rectangleF_2, bool bool_7)
	{
		int int_10 = 0;
		list_2.ForEach((List<CAMShapeTool> list5) =>
		{
			int_10 += list5.Count;
		});
		Configuration configurationSettings = CurrentCanvas.ConfigurationSettings;
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (CAMShapeTool item2 in list_3)
		{
			list.AddRange(item2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting).ToList());
		}
		list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW);
		IDrawObject item = list[int_5];
		list = list.OrderByDescending((IDrawObject idrawObject_0) => (idrawObject_0.ShapeParam as LineParameter).Length).ToList();
		int int_11 = list.IndexOf(item);
		List<int> list2 = new List<int>();
		if (int_11 != -1)
		{
			list2.Add(int_11);
			list2.AddRange(from num in Enumerable.Range(0, list.Count)
				where num != int_11
				select num);
		}
		else
		{
			list2.AddRange(Enumerable.Range(0, list.Count));
		}
		List<IDrawObject> list_4 = new List<IDrawObject>();
		list_3.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_4.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore && idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider).ToList());
		});
		List<IDrawObject> list_5 = smethod_3(list_4);
		bool flag = false;
		bool flag2 = false;
		RectangleF rectangleF = method_23(int_8);
		RectangleF rectangleF2 = rectangleF;
		rectangleF2.Inflate(1.0, 1.0);
		foreach (int item3 in list2)
		{
			IDrawObject drawObject = list[item3];
			List<List<CAMShapeTool>> list3 = new List<List<CAMShapeTool>>();
			list3 = method_17(list_3, drawObject as LineTool, list_5);
			foreach (List<CAMShapeTool> item4 in list3)
			{
				if (item4.Count < list_3.Count)
				{
					continue;
				}
				List<CAMShapeTool> list4 = new List<CAMShapeTool>();
				foreach (CAMShapeTool item5 in item4)
				{
					CAMShapeTool cAMShapeTool = item5;
					CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
					if (closeShapeTool != null)
					{
						cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool;
						list4.Add(cAMShapeTool);
					}
				}
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list4);
				if (!rectangleF_2.ContainsIn4Precision(boundingRectangle) || !rectangleF2.ContainsIn4Precision(boundingRectangle))
				{
					continue;
				}
				if (int_10 < int_4)
				{
					if (!method_29(list4) && !method_34(list4))
					{
						List<CAMShapeTool> list_6 = new List<CAMShapeTool>();
						list4.ForEach((CAMShapeTool camshapeTool_0) =>
						{
							list_6.Add(camshapeTool_0.Clone() as CAMShapeTool);
						});
						HashSet<string> hashSet_ = new HashSet<string>();
						HashSet<string> hashSet_2 = new HashSet<string>();
						List<string> list_7 = new List<string>();
						if (method_36(list4, ref hashSet_, ref hashSet_2, ref list_7, drawObject.Id, bool_7: false, bool_7))
						{
							list_2.Add(list_6);
							flag = true;
							break;
						}
					}
					continue;
				}
				flag2 = true;
				break;
			}
			if (flag || flag2)
			{
				break;
			}
		}
		foreach (List<CAMShapeTool> item6 in list_2.ToList())
		{
			if (item6.Count == 0)
			{
				list_2.Remove(item6);
			}
		}
	}

	private bool method_14(ShapesMatrix shapesMatrix_1)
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
		method_15(shapesMatrix_1.ShapesMatrixEntries.Last().CommonCutType, rectangleF_, shapesMatrix_1, bool_);
		return true;
	}

	private void method_15(CommonCutType commonCutType_0, RectangleF rectangleF_2, ShapesMatrix shapesMatrix_1, bool bool_7)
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
			foreach (CommonCutType item2 in method_16(camshapeTool_0, item as LineTool, list_))
			{
				CAMShapeTool modifiedShape = item2.ModifiedShape;
				CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, configurationSettings.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
				if (closeShapeTool == null)
				{
					continue;
				}
				closeShapeTool.FamilyId = modifiedShape.CAMShapeParam.ClosedShapeOuterLayer.FamilyId;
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
					bool bool_8 = ManualCommonCutType != CommonEnums.ManualCommonCutType.MovementFirst;
					HashSet<string> hashSet_2 = new HashSet<string>();
					List<string> list_2 = new List<string>();
					modifiedShape = modifiedShape.Clone() as CAMShapeTool;
					if (smethod_21(shapesMatrix_1.ShapesMatrixEntries, closeShapeTool, ref hashSet_, ref hashSet_2, ref list_2, item.Id, bool_8, bool_7))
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

	private List<CommonCutType> method_16(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_3)
	{
		return ManualCommonCutType switch
		{
			CommonEnums.ManualCommonCutType.MirrorFirst => method_18(camshapeTool_1, lineTool_1, list_3), 
			CommonEnums.ManualCommonCutType.RotationFirst => method_19(camshapeTool_1, lineTool_1, list_3), 
			CommonEnums.ManualCommonCutType.MovementFirst => method_20(camshapeTool_1, lineTool_1, list_3), 
			_ => method_18(camshapeTool_1, lineTool_1, list_3), 
		};
	}

	private List<List<CAMShapeTool>> method_17(List<CAMShapeTool> list_3, LineTool lineTool_1, List<IDrawObject> list_4)
	{
		return method_21(list_3, lineTool_1, list_4);
	}

	private List<CommonCutType> method_18(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_3)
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

	private List<CommonCutType> method_19(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_3)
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

	private List<CommonCutType> method_20(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_3)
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
		CAMShapeTool camshapeTool_3 = camshapeTool_1.Clone() as CAMShapeTool;
		LineTool lineTool2 = lineTool_1.Clone() as LineTool;
		lineTool2.Id = lineTool_1.Id;
		foreach (CAMShapeTool item in smethod_7(camshapeTool_3, lineTool2))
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

	private List<List<CAMShapeTool>> method_21(List<CAMShapeTool> list_3, LineTool lineTool_1, List<IDrawObject> list_4)
	{
		List<List<CAMShapeTool>> list = new List<List<CAMShapeTool>>();
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		foreach (CAMShapeTool item in list_3)
		{
			list2.Add(item.Clone() as CAMShapeTool);
		}
		LineTool lineTool = lineTool_1.Clone() as LineTool;
		lineTool.Id = lineTool_1.Id;
		List<CAMShapeTool> list3 = smethod_6(list2, lineTool);
		if (list3 != null)
		{
			List<CAMShapeTool> list_5 = new List<CAMShapeTool>();
			list3.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				list_5.Add(camshapeTool_0.Clone() as CAMShapeTool);
			});
			list.Add(list_5);
		}
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		foreach (CAMShapeTool item2 in list_3)
		{
			list4.Add(item2.Clone() as CAMShapeTool);
		}
		LineTool lineTool2 = lineTool_1.Clone() as LineTool;
		lineTool2.Id = lineTool_1.Id;
		foreach (List<CAMShapeTool> item3 in smethod_8(list4, lineTool2))
		{
			if (item3 != null)
			{
				list.Insert(0, item3);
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

	private static CAMShapeTool smethod_1(CAMShapeTool camshapeTool_1, LineTool lineTool_1, List<IDrawObject> list_3)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		list.AddRange(list_3);
		LineTool lineTool = (from lineTool3 in list_3.OfType<LineTool>()
			where lineTool3.LineParam.StartPoint.IsConnected(lineTool_1.LineParam.StartPoint) && lineTool3.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.EndPoint)
			select lineTool3).FirstOrDefault();
		if (lineTool == null)
		{
			return null;
		}
		list.Remove(lineTool);
		CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		int num = list_3.IndexOf(lineTool);
		int count = list_3.Count;
		cAMShapeTool.RotateShape(180.0, camshapeTool_1.CenterOfGravityPoint);
		LineTool lineTool2;
		if (!smethod_2(list_3, lineTool))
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
			IntersectionDetectionHelper.IntersectionResult intersectionResult = smethod_25(xWhole, yWhole, xWhole2, yWhole2, xWhole3, yWhole3, xWhole4, yWhole4, ref double_, ref double_2);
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

	private static List<IDrawObject> smethod_3(List<IDrawObject> list_3)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		Dictionary<IDrawObject, RectangleF> source = list_3.ToDictionary((IDrawObject idrawObject_0) => idrawObject_0, (IDrawObject idrawObject_0) => idrawObject_0.GetBoundingRect());
		IDrawObject key = (from keyValuePair_0 in source
			where keyValuePair_0.Key is LineTool
			orderby keyValuePair_0.Value.Location.X, keyValuePair_0.Value.Location.Y, keyValuePair_0.Value.Width
			select keyValuePair_0).First().Key;
		int num = list_3.IndexOf(key);
		if (num != 0)
		{
			list.AddRange(list_3.Skip(num));
			list.AddRange(list_3.Take(num));
			return list;
		}
		return list_3;
	}

	private static IDrawObject smethod_4(List<IDrawObject> list_3, int int_8)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		Dictionary<IDrawObject, RectangleF> source = list_3.ToDictionary((IDrawObject idrawObject_0) => idrawObject_0, (IDrawObject idrawObject_0) => idrawObject_0.GetBoundingRect());
		IDrawObject key = (from keyValuePair_0 in source
			where keyValuePair_0.Key is LineTool
			orderby keyValuePair_0.Value.Location.X, keyValuePair_0.Value.Location.Y, keyValuePair_0.Value.Width
			select keyValuePair_0).First().Key;
		int num = list_3.IndexOf(key);
		if (num != 0)
		{
			list.AddRange(list_3.Skip(num));
			list.AddRange(list_3.Take(num));
			return list[int_8];
		}
		return list_3[int_8];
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
		if (smethod_36(camshapeTool_2.BoundingBox, cAMShapeTool.BoundingBox, 3))
		{
			return null;
		}
		UnitPoint offSet = FindOffsetToMove(camshapeTool_2.CurrentLocation.Location, cAMShapeTool);
		cAMShapeTool.Move(offSet);
		cAMShapeTool.UpdateMeasurementsAndLocation();
		return cAMShapeTool;
	}

	public static UnitPoint FindOffsetToMove(PointF pointF_0, CAMShapeTool camshapeTool_1)
	{
		UnitPoint unitPoint = new UnitPoint(camshapeTool_1.BoundingBox.Location) - camshapeTool_1.GeometryOffset;
		RectangleF rectangleF = new RectangleF(new PointF(unitPoint.XWhole, unitPoint.YWhole), camshapeTool_1.BoundingBox.Size);
		if (rectangleF.Location.X == pointF_0.X && rectangleF.Location.Y == pointF_0.Y)
		{
			return UnitPoint.Empty;
		}
		UnitPoint result = new UnitPoint(0.0 - rectangleF.Location.X + pointF_0.X, 0.0 - rectangleF.Location.Y + pointF_0.Y);
		return result;
	}

	private static List<CAMShapeTool> smethod_6(List<CAMShapeTool> list_3, LineTool lineTool_1)
	{
		if (lineTool_1 == null)
		{
			return null;
		}
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		foreach (CAMShapeTool item in list_3)
		{
			list.Add(item.Clone() as CAMShapeTool);
			list2.Add(item.Clone() as CAMShapeTool);
		}
		LineTool line = LineTool.GetLine(new LineParameter(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint));
		for (int i = 0; i < list2.Count; i++)
		{
			CAMShapeTool camshapeTool_ = list2[i];
			GetMirroredShape(ref camshapeTool_, line);
			camshapeTool_.UpdateMeasurementsAndLocation();
			foreach (CAMShapeTool item2 in list)
			{
				if (smethod_36(camshapeTool_.BoundingBox, item2.BoundingBox, 3))
				{
					return null;
				}
			}
		}
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
		RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list);
		UnitPoint unitPoint_0 = default;
		ref UnitPoint reference = ref unitPoint_0;
		reference = new UnitPoint(boundingRectangle.Left - boundingRectangle2.Left, boundingRectangle.Top - boundingRectangle2.Top);
		list.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			cAMShapeTool.Move(unitPoint_0);
			cAMShapeTool.UpdateMeasurementsAndLocation();
		});
		return list;
	}

	private static List<CAMShapeTool> smethod_7(CAMShapeTool camshapeTool_1, LineTool lineTool_1)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		RectangleF boundingBox = camshapeTool_1.BoundingBox;
		boundingBox.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
		CAMShapeTool cAMShapeTool = camshapeTool_1.Clone() as CAMShapeTool;
		cAMShapeTool.Move(new UnitPoint(double_4, 0.0));
		cAMShapeTool.UpdateMeasurementsAndLocation();
		RectangleF boundingBox2 = cAMShapeTool.BoundingBox;
		boundingBox2.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
		if (smethod_36(boundingBox2, boundingBox, 3))
		{
			list.Add(cAMShapeTool);
		}
		CAMShapeTool cAMShapeTool2 = camshapeTool_1.Clone() as CAMShapeTool;
		cAMShapeTool2.Move(new UnitPoint(0.0, double_5));
		cAMShapeTool2.UpdateMeasurementsAndLocation();
		RectangleF boundingBox3 = cAMShapeTool2.BoundingBox;
		boundingBox3.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
		if (smethod_36(boundingBox3, boundingBox, 3))
		{
			list.Add(cAMShapeTool2);
		}
		return list;
	}

	private static List<List<CAMShapeTool>> smethod_8(List<CAMShapeTool> list_3, LineTool lineTool_1)
	{
		List<List<CAMShapeTool>> list = new List<List<CAMShapeTool>>();
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_3);
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		for (int i = 0; i < list_3.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_3[i].Clone() as CAMShapeTool;
			cAMShapeTool.Move(new UnitPoint(double_4, 0.0));
			cAMShapeTool.UpdateMeasurementsAndLocation();
			list2.Add(cAMShapeTool);
		}
		RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list2);
		boundingRectangle2.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
		if (smethod_36(boundingRectangle2, boundingRectangle, 3))
		{
			list.Add(list2);
		}
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		for (int j = 0; j < list_3.Count; j++)
		{
			CAMShapeTool cAMShapeTool2 = list_3[j];
			CAMShapeTool cAMShapeTool3 = cAMShapeTool2.Clone() as CAMShapeTool;
			cAMShapeTool3.Move(new UnitPoint(0.0, double_5));
			cAMShapeTool3.UpdateMeasurementsAndLocation();
			list3.Add(cAMShapeTool3);
		}
		RectangleF boundingRectangle3 = RectangleHelper.GetBoundingRectangle(list3);
		boundingRectangle3.Inflate(CommonConstants.DigitOneTolerance, CommonConstants.DigitOneTolerance);
		if (smethod_36(boundingRectangle3, boundingRectangle, 3))
		{
			list.Add(list3);
		}
		return list;
	}

	private static double smethod_9(CloseShapeTool closeShapeTool_0, LineTool lineTool_1, bool bool_7)
	{
		List<LineTool> source = (from lineTool in closeShapeTool_0.CloseShapeParam.DrawingObjects.OfType<LineTool>()
			where lineTool != lineTool_1
			select lineTool).ToList();
		double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint) % 180.0;
		UnitPoint unitPoint_0 = LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
		List<LineTool> source2 = source.Where((LineTool lineTool) => LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint) % 180.0 == double_0).ToList();
		if (bool_7)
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
					if (!smethod_11(double_1, double_2, lineTool.LineParam.StartPoint.YWhole) && !smethod_11(double_1, double_2, lineTool.LineParam.EndPoint.YWhole))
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
				where smethod_11(double_3, double_4, lineTool.LineParam.StartPoint.XWhole) || smethod_11(double_3, double_4, lineTool.LineParam.EndPoint.XWhole) || (lineTool.LineParam.StartPoint.XWhole <= double_3 && lineTool.LineParam.EndPoint.XWhole >= double_4)
				select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)).ToList();
			if (list2.Count > 0)
			{
				return list2.Max((UnitPoint unitPoint) => Math.Abs(unitPoint.YWhole - unitPoint_0.YWhole));
			}
		}
		return 0.0;
	}

	private static double smethod_10(List<CAMShapeTool> list_3, LineTool lineTool_1, bool bool_7)
	{
		List<LineTool> list_4 = new List<LineTool>();
		list_3.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_4.AddRange((from lineTool in camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.OfType<LineTool>()
				where lineTool != lineTool_1 && lineTool.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && lineTool.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore
				select lineTool).ToList());
		});
		double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint) % 180.0;
		UnitPoint unitPoint_0 = LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
		List<LineTool> source = list_4.Where((LineTool lineTool) => LineHelper.LineAngle(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint) % 180.0 == double_0).ToList();
		if (bool_7)
		{
			double double_1 = lineTool_1.LineParam.StartPoint.YWhole;
			double double_2 = lineTool_1.LineParam.EndPoint.YWhole;
			if (double_1 > double_2)
			{
				double num = double_1;
				double_1 = double_2;
				double_2 = num;
			}
			List<UnitPoint> list = (from lineTool in source.Where((LineTool lineTool) =>
				{
					if (!smethod_11(double_1, double_2, lineTool.LineParam.StartPoint.YWhole) && !smethod_11(double_1, double_2, lineTool.LineParam.EndPoint.YWhole))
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
			List<UnitPoint> list2 = (from lineTool in source
				where smethod_11(double_3, double_4, lineTool.LineParam.StartPoint.XWhole) || smethod_11(double_3, double_4, lineTool.LineParam.EndPoint.XWhole) || (lineTool.LineParam.StartPoint.XWhole <= double_3 && lineTool.LineParam.EndPoint.XWhole >= double_4)
				select LineHelper.LineMidpointWhole(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint)).ToList();
			if (list2.Count > 0)
			{
				return list2.Max((UnitPoint unitPoint) => Math.Abs(unitPoint.YWhole - unitPoint_0.YWhole));
			}
		}
		return 0.0;
	}

	private static bool smethod_11(double double_6, double double_7, double double_8)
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

	private static RectangleF smethod_12(CAMShapeTool camshapeTool_1, UnitPoint unitPoint_1)
	{
		double num = unitPoint_1.XWhole - camshapeTool_1.CurrentLocation.X;
		double num2 = unitPoint_1.YWhole - camshapeTool_1.CurrentLocation.Y;
		if (num > 0.0 && num2 > 0.0)
		{
			num2 += camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
			num += camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
			return new RectangleF(camshapeTool_1.CurrentLocation.X, camshapeTool_1.CurrentLocation.Y, num, num2);
		}
		if (num > 0.0 && num2 < 0.0)
		{
			double left = camshapeTool_1.CurrentLocation.Left;
			double yWhole = unitPoint_1.YWhole;
			num2 = Math.Abs(camshapeTool_1.CurrentLocation.Bottom - unitPoint_1.YWhole);
			double num3 = camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
			num2 += num3;
			yWhole -= num3;
			num += camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
			return new RectangleF(left, yWhole, num, num2);
		}
		if (num < 0.0 && num2 > 0.0)
		{
			double xWhole = unitPoint_1.XWhole;
			double top = camshapeTool_1.CurrentLocation.Top;
			num = camshapeTool_1.CurrentLocation.Right - unitPoint_1.XWhole;
			num2 = unitPoint_1.YWhole - camshapeTool_1.CurrentLocation.Top;
			num2 += camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
			double num4 = camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
			num += num4;
			xWhole -= num4;
			return new RectangleF(xWhole, top, num, num2);
		}
		double xWhole2 = unitPoint_1.XWhole;
		double yWhole2 = unitPoint_1.YWhole;
		num = camshapeTool_1.CurrentLocation.Right - unitPoint_1.XWhole;
		num2 = camshapeTool_1.CurrentLocation.Bottom - unitPoint_1.YWhole;
		double num5 = camshapeTool_1.BoundingBox.Width - num % camshapeTool_1.BoundingBox.Width;
		double num6 = camshapeTool_1.BoundingBox.Height - num2 % camshapeTool_1.BoundingBox.Height;
		num += num5;
		num2 += num6;
		xWhole2 -= num5;
		yWhole2 -= num6;
		return new RectangleF(xWhole2, yWhole2, num, num2);
	}

	private static RectangleF smethod_13(UnitPoint unitPoint_1)
	{
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
		double num = unitPoint_1.XWhole - boundingRectangle.Location.X;
		double num2 = unitPoint_1.YWhole - boundingRectangle.Location.Y;
		if (num > 0.0 && num2 > 0.0)
		{
			num2 += boundingRectangle.Height - num2 % boundingRectangle.Height;
			num += boundingRectangle.Width - num % boundingRectangle.Width;
			return new RectangleF(boundingRectangle.Location.X, boundingRectangle.Location.Y, num, num2);
		}
		if (num > 0.0 && num2 < 0.0)
		{
			double left = boundingRectangle.Left;
			double yWhole = unitPoint_1.YWhole;
			num2 = Math.Abs(boundingRectangle.Bottom - unitPoint_1.YWhole);
			double num3 = boundingRectangle.Height - num2 % boundingRectangle.Height;
			num2 += num3;
			yWhole -= num3;
			num += boundingRectangle.Width - num % boundingRectangle.Width;
			return new RectangleF(left, yWhole, num, num2);
		}
		if (num < 0.0 && num2 > 0.0)
		{
			double xWhole = unitPoint_1.XWhole;
			double top = boundingRectangle.Top;
			num = boundingRectangle.Right - unitPoint_1.XWhole;
			num2 = unitPoint_1.YWhole - boundingRectangle.Top;
			num2 += boundingRectangle.Height - num2 % boundingRectangle.Height;
			double num4 = boundingRectangle.Width - num % boundingRectangle.Width;
			num += num4;
			xWhole -= num4;
			return new RectangleF(xWhole, top, num, num2);
		}
		double xWhole2 = unitPoint_1.XWhole;
		double yWhole2 = unitPoint_1.YWhole;
		num = boundingRectangle.Right - unitPoint_1.XWhole;
		num2 = boundingRectangle.Bottom - unitPoint_1.YWhole;
		double num5 = boundingRectangle.Width - num % boundingRectangle.Width;
		double num6 = boundingRectangle.Height - num2 % boundingRectangle.Height;
		num += num5;
		num2 += num6;
		xWhole2 -= num5;
		yWhole2 -= num6;
		return new RectangleF(xWhole2, yWhole2, num, num2);
	}

	private RectangleF method_22(int int_8, CAMShapeTool camshapeTool_1 = null)
	{
		if (camshapeTool_1 == null)
		{
			camshapeTool_1 = camshapeTool_0;
		}
		double num = MousePoint.XWhole - camshapeTool_1.CurrentLocation.X;
		double num2 = MousePoint.YWhole - camshapeTool_1.CurrentLocation.Y;
		if (num > 0.0 && num2 > 0.0)
		{
			return new RectangleF(rectangleF_0.Left, rectangleF_0.Top + (double)int_8 * camshapeTool_1.BoundingBox.Height, rectangleF_0.Width, camshapeTool_1.BoundingBox.Height);
		}
		if (num > 0.0 && num2 < 0.0)
		{
			return new RectangleF(rectangleF_0.Left, camshapeTool_1.BoundingBox.Top - (double)int_8 * camshapeTool_1.BoundingBox.Height, rectangleF_0.Width, camshapeTool_1.BoundingBox.Height);
		}
		if (num < 0.0 && num2 > 0.0)
		{
			return new RectangleF(rectangleF_0.Left, rectangleF_0.Top + (double)int_8 * camshapeTool_1.BoundingBox.Height, rectangleF_0.Width, camshapeTool_1.BoundingBox.Height);
		}
		return new RectangleF(rectangleF_0.Left, camshapeTool_1.BoundingBox.Top - (double)int_8 * camshapeTool_1.BoundingBox.Height, rectangleF_0.Width, camshapeTool_1.BoundingBox.Height);
	}

	private RectangleF method_23(int int_8)
	{
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
		double num = MousePoint.XWhole - boundingRectangle.X;
		double num2 = MousePoint.YWhole - boundingRectangle.Y;
		if (num > 0.0 && num2 > 0.0)
		{
			return new RectangleF(rectangleF_0.Left, rectangleF_0.Top + (double)int_8 * boundingRectangle.Height, rectangleF_0.Width, boundingRectangle.Height);
		}
		if (num > 0.0 && num2 < 0.0)
		{
			return new RectangleF(rectangleF_0.Left, boundingRectangle.Top - (double)int_8 * boundingRectangle.Height, rectangleF_0.Width, boundingRectangle.Height);
		}
		if (num < 0.0 && num2 > 0.0)
		{
			return new RectangleF(rectangleF_0.Left, rectangleF_0.Top + (double)int_8 * boundingRectangle.Height, rectangleF_0.Width, boundingRectangle.Height);
		}
		return new RectangleF(rectangleF_0.Left, boundingRectangle.Top - (double)int_8 * boundingRectangle.Height, rectangleF_0.Width, boundingRectangle.Height);
	}

	private List<CAMShapeTool> method_24(CAMShapeTool camshapeTool_1, RectangleF rectangleF_2, List<UnitPoint> list_3)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		UnitPoint centerOfGravityPoint = camshapeTool_1.CenterOfGravityPoint;
		if (!rectangleF_2.ContainsIn4Precision(centerOfGravityPoint.XWhole, centerOfGravityPoint.YWhole))
		{
			return list;
		}
		list_3.Add(centerOfGravityPoint);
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
				closeShapeTool_0.FamilyId = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.FamilyId;
				cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0;
				if (rectangleF_2.ContainsIn4Precision(closeShapeTool_0.CenterOfGravityPoint.XWhole, closeShapeTool_0.CenterOfGravityPoint.YWhole) && !list_3.Any((UnitPoint unitPoint_0) => unitPoint_0.EqualsInPrecision4(closeShapeTool_0.CenterOfGravityPoint)))
				{
					list2.Add(cAMShapeTool.Clone() as CAMShapeTool);
				}
			}
		}
		foreach (CAMShapeTool item2 in list2)
		{
			list.Add(item2);
			list.AddRange(method_24(item2, rectangleF_2, list_3));
		}
		return list;
	}

	private static void smethod_14(ShapesMatrix shapesMatrix_1)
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
					double num4 = smethod_33(edge_1, edge);
					double num5 = smethod_33(edge_1, edge2);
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
			List<IDrawObject> list4 = list2.Select((Edge edge) => edge.DrawObject).ToList();
			PolyLineTool polyLineTool_0 = PolyLineTool.GetPolyLine(ShapeHelper.GetShapePoints(list4).ToArray());
			ienumerable_0.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetPolylinePoints(isAllPoints: false)).ToArray();
			if (ienumerable_0.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(polyLineTool_0.PolyLineParam.Points.First(), bool_0: true)) && ienumerable_0.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOn(polyLineTool_0.PolyLineParam.Points.Last(), bool_0: true)))
			{
				if (shapesMatrix_1.CommonCutObjects.Count > 0)
				{
					UnitPoint unitPoint_ = shapesMatrix_1.CommonCutObjects.Last().ShapeParam.Points.Last();
					UnitPoint unitPoint = polyLineTool_0.ShapeParam.Points.First();
					UnitPoint unitPoint2 = polyLineTool_0.ShapeParam.Points.Last();
					if (PointHelper.Distance(unitPoint, unitPoint_) > PointHelper.Distance(unitPoint2, unitPoint_))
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

	private static void smethod_15(ShapesMatrix shapesMatrix_1)
	{
		List<Edge> source = shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AvailableEdges).ToList();
		List<IDrawObject> list = source.Select((Edge edge_0) => edge_0.DrawObject).ToList();
		List<CloseShapeTool> closedShape = CloseShapeTool.GetClosedShape(list, CommonConstants.MeetTolerance, bool_0: false, bool_1: false, bool_2: false);
		closedShape = closedShape.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Count > 1).ToList();
		shapesMatrix_1.Holes = closedShape;
		if (shapesMatrix_1.ShapesMatrixEntries[0].AssociatedCamShape.CAMShapeParam.CommonCutObjects.Count > 0)
		{
			IEnumerable<CloseShapeTool> collection = shapesMatrix_1.ShapesMatrixEntries.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects);
			shapesMatrix_1.TempHoles.AddRange(collection);
		}
	}

	private static void smethod_16(ShapesMatrix shapesMatrix_1)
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
				double num4 = smethod_33(edge_1, edge);
				double num5 = smethod_33(edge_1, edge2);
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

	private static CAMShapeTool smethod_17(ShapesMatrix shapesMatrix_1)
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

	private static CAMShapeTool smethod_18(CAMShapeTool camshapeTool_1)
	{
		PointF location = camshapeTool_1.CurrentLocation.Location;
		double rotationAngle = camshapeTool_1.RotationAngle;
		object data = camshapeTool_1.Data;
		string drawingFillColor = camshapeTool_1.DrawingFillColor;
		List<IDrawObject> source = Class2453.smethod_0(camshapeTool_1.Data as string).Open(camshapeTool_1.Data as string);
		if (source.OfType<CAMShapeTool>().Count() > 0)
		{
			camshapeTool_1 = source.OfType<CAMShapeTool>().First();
		}
		else
		{
			source = CorrectContourCommand.CorrectShapesForCam(source);
			camshapeTool_1 = new CAMShapeTool(source);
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
			camshapeTool_1.CAMShapeParam.CommonCutObjects.AddRange(smethod_39(ienumerable_));
			camshapeTool_1.Data = data;
			camshapeTool_1.DrawingFillColor = drawingFillColor;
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
			smethod_30(ref list_1, lineTool);
			CloseShapeTool closeShapeTool = CloseShapeTool.GetClosedShape(list_1, configuration.ToleranceValue, bool_0: false, bool_1: false).FirstOrDefault();
			if (closeShapeTool == null)
			{
				continue;
			}
			HashSet<string> hashSet_ = new HashSet<string>();
			if (!smethod_22(list, closeShapeTool, ref hashSet_))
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

	private List<string> method_25(Dictionary<string, UnitPoint> dictionary_0, RectangleF rectangleF_2)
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
						double num4 = smethod_32(unitPoint, unitPoint_, unitPoint, item.Value);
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

	private void method_26(List<LineTool> list_3, RectangleF rectangleF_2)
	{
		List<LineTool> list = new List<LineTool>();
		LineTool lineTool_0 = (from lineTool2 in list_3
			orderby lineTool2.GetBoundingRect().Location.X, lineTool2.GetBoundingRect().Location.Y
			select lineTool2).First();
		List<IDrawObject> list2 = new List<IDrawObject>();
		list2.Add(lineTool_0);
		List<IDrawObject> list3 = list2;
		ShapeHelper.GetDirection(ShapeHelper.GetShapePoints(list3));
		int index = list_3.FindIndex((LineTool lineTool2) => lineTool2.Id.Equals(lineTool_0.Id));
		string id = list_3[index].Id;
		list.Add(list_3[index]);
		int num = 0;
		while (true)
		{
			LineTool lineTool_1 = list[num];
			string string_0 = list[num].Id;
			IEnumerable<LineTool> source = from lineTool2 in list_3.Select((LineTool lineTool2) =>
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
				double num4 = smethod_32(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint, lineTool_1.LineParam.EndPoint, lineTool_1.LineParam.StartPoint);
				num4 = (360.0 + num4) % 360.0;
				double num5 = smethod_32(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint, lineTool_1.LineParam.EndPoint, lineTool_1.LineParam.StartPoint);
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

	private static List<IDrawObject> smethod_19(IEnumerable<LineParameter> ienumerable_0, CloseShapeTool closeShapeTool_0)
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

	private static List<LineTool> smethod_20(List<LineTool> list_3)
	{
		List<LineTool> list = new List<LineTool>();
		int num = 0;
		while (num < list_3.Count)
		{
			LineParameter l1 = list_3[num].LineParam;
			int num2 = list_3.FindLastIndex((LineTool lineTool_0) => l1.EndPoint.IsEqual(lineTool_0.LineParam.StartPoint));
			if (num2 > -1)
			{
				l1.EndPoint = list_3[num2].LineParam.EndPoint;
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

	private static bool smethod_21(List<ShapesMatrixEntry> list_3, CloseShapeTool closeShapeTool_0, ref HashSet<string> hashSet_0, ref HashSet<string> hashSet_1, ref List<string> list_4, string string_0, bool bool_7, bool bool_8)
	{
		list_4 = new List<string>();
		RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
		rectangleF_0.Inflate(1.0, 1.0);
		IEnumerable<ShapesMatrixEntry> enumerable = list_3.Where((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AssociatedCloseShape.BoundingBox.IntersectsWith(rectangleF_0));
		foreach (ShapesMatrixEntry item in enumerable)
		{
			CloseShapeTool associatedCloseShape = item.AssociatedCloseShape;
			List<string> list_5 = new List<string>();
			Dictionary<string, List<string>> dictionary_ = new Dictionary<string, List<string>>();
			ManualNestingCollisionResult manualNestingCollisionResult = smethod_23(associatedCloseShape, closeShapeTool_0, ref list_5, ref dictionary_);
			if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
			{
				return false;
			}
		}
		foreach (ShapesMatrixEntry item2 in enumerable)
		{
			CloseShapeTool associatedCloseShape2 = item2.AssociatedCloseShape;
			List<string> list_6 = new List<string>();
			Dictionary<string, List<string>> dictionary_2 = new Dictionary<string, List<string>>();
			ManualNestingCollisionResult manualNestingCollisionResult2 = smethod_23(associatedCloseShape2, closeShapeTool_0, ref list_6, ref dictionary_2);
			if (manualNestingCollisionResult2.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
			{
				continue;
			}
			if (!bool_7 && dictionary_2.Count > 0)
			{
				List<Class1918> list = new List<Class1918>();
				List<Class1918> list2 = new List<Class1918>();
				List<string> list_7 = dictionary_2.Keys.Distinct().ToList();
				List<IDrawObject> source = associatedCloseShape2.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => list_7.Contains(idrawObject_0.Id)).ToList();
				List<string> list_8 = dictionary_2.Values.SelectMany((List<string> result) => result).Distinct().ToList();
				List<IDrawObject> source2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => list_8.Contains(idrawObject_0.Id)).ToList();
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
				closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_8.Contains(idrawObject_0.Id));
				closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list2.Select((Class1918 class1918_0) => class1918_0.Line));
				foreach (string item4 in from class1918_0 in list2
					where class1918_0.Boolean_0
					select class1918_0.Line.Id)
				{
					hashSet_1.Add(item4);
				}
				closeShapeTool_0.ForceUpdate();
				item2.AllEdges.RemoveAll((Edge edge_0) => list_7.Contains(edge_0.DrawObject.Id));
				item2.AssociatedCloseShape.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_7.Contains(idrawObject_0.Id));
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
			if (list_6.Count <= 0)
			{
				continue;
			}
			foreach (string item6 in list_6)
			{
				hashSet_0.Add(item6);
			}
			List<string> list_9 = list_6;
			CloseShapeTool closeShapeTool_1 = closeShapeTool_0;
			if (list_9.Count <= 1 && (list_9.Count <= 0 || !bool_8))
			{
				if (list_9.Count <= 0)
				{
					continue;
				}
				int num = closeShapeTool_1.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(list_9.First()));
				if (num > -1)
				{
					list_4.Add(closeShapeTool_1.CloseShapeParam.DrawingObjects[num].Id);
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
			list_4.AddRange(list_9);
			int num3 = 0;
			foreach (IDrawObject item7 in list_4.SelectMany((string value2) => closeShapeTool_1.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(value2))))
			{
				LineTool lineTool = item7 as LineTool;
				UnitPoint unitPoint_3 = lineTool.LineParam.StartPoint;
				UnitPoint unitPoint_4 = lineTool.LineParam.EndPoint;
				Dictionary<ShapesMatrixEntry, List<Edge>> source4 = list_3.ToDictionary((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0, (ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.AllEdges.Where((Edge edge_0) =>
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
			if (num3 < list_4.Count)
			{
			}
		}
		return true;
	}

	private static bool smethod_22(IEnumerable<CloseShapeTool> ienumerable_0, CloseShapeTool closeShapeTool_0, ref HashSet<string> hashSet_0)
	{
		RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
		rectangleF_0.Inflate(1.0, 1.0);
		IEnumerable<CloseShapeTool> enumerable = ienumerable_0.Where((CloseShapeTool closeShapeTool) => closeShapeTool.BoundingBox.IntersectsWith(rectangleF_0));
		foreach (CloseShapeTool item in enumerable)
		{
			List<string> list_ = new List<string>();
			ManualNestingCollisionResult manualNestingCollisionResult = smethod_24(item, closeShapeTool_0, ref list_);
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

	private static ManualNestingCollisionResult smethod_23(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref List<string> list_3, ref Dictionary<string, List<string>> dictionary_0)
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
							list_3.Add(item2.OriginalDrawing.Id);
							break;
						case IntersectionDetectionHelper.IntersectionResult.Intersection:
						{
							CollisionStatus collisionStatus_ = new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
							return smethod_28(collisionStatus_);
						}
						}
					}
					else
					{
						LightCurveParameter lightCurveParameter_ = item2 as LightCurveParameter;
						CollisionStatus collisionStatus = CurveLineIntersectionOnly(lightCurveParameter_, lightLineParameter_, closeShapeTool_0);
						if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_28(collisionStatus);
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
						return smethod_28(collisionStatus2);
					}
				}
				else
				{
					LightCurveParameter lightCurveParameter_3 = item3 as LightCurveParameter;
					CollisionStatus collisionStatus3 = CurveCurveIntersectionOnly(lightCurveParameter_2, lightCurveParameter_3, closeShapeTool_0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_28(collisionStatus3);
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

	private static ManualNestingCollisionResult smethod_24(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref List<string> list_3)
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
							list_3.Add(item2.OriginalDrawing.Id);
						}
						if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
						{
							CollisionStatus collisionStatus_ = new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
							return smethod_28(collisionStatus_);
						}
					}
					else
					{
						LightCurveParameter lightCurveParameter_ = item2 as LightCurveParameter;
						CollisionStatus collisionStatus = CurveLineIntersectionOnly(lightCurveParameter_, lightLineParameter_, closeShapeTool_0);
						if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							return smethod_28(collisionStatus);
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
						return smethod_28(collisionStatus2);
					}
				}
				else
				{
					LightCurveParameter lightCurveParameter_3 = item3 as LightCurveParameter;
					CollisionStatus collisionStatus3 = CurveCurveIntersectionOnly(lightCurveParameter_2, lightCurveParameter_3, closeShapeTool_0);
					if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						return smethod_28(collisionStatus3);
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
			if (lightLineParameter_1.Points.Any((UnitPoint unitPoint_1) => smethod_27(unitPoint_1, unitPoint_0, 0.001)))
			{
				UnitPoint unitPoint = LineHelper.LineMidpoint(lightLineParameter_1.Points[0], lightLineParameter_1.Points[1]);
				result = ((closeShapeTool_0.IsPointInside(unitPoint) && !closeShapeTool_0.IsPointOn(unitPoint, bool_0: true)) ? IntersectionDetectionHelper.IntersectionResult.Intersection : ((IntersectionDetectionHelper.IntersectionResult)10));
			}
			else if (lightLineParameter_0.Points.Any((UnitPoint unitPoint_1) => smethod_27(unitPoint_1, unitPoint_0, 0.001)))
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
				func = (UnitPoint unitPoint_1) => smethod_27(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance);
				if (points.Any(func))
				{
					UnitPoint unitPoint = lightLineParameter_0.Points.Where((UnitPoint unitPoint_1) => !smethod_27(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance)).First();
					if (!closeShapeTool_0.IsPointInside(unitPoint) || closeShapeTool_0.IsPointOn(unitPoint, bool_0: true))
					{
						collisionStatus.Intersection = CollisionStatus.IntersectionStatus.NoIntersection;
						continue;
					}
					collisionStatus.Intersection = CollisionStatus.IntersectionStatus.Intersection;
					break;
				}
				if (lightCurveParameter_0.Points.Any((UnitPoint unitPoint_1) => smethod_27(unitPoint_1, unitPoint_0, CommonConstants.IntersectionTestTolerance)))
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

	private static IntersectionDetectionHelper.IntersectionResult smethod_25(double double_6, double double_7, double double_8, double double_9, double double_10, double double_11, double double_12, double double_13, ref double double_14, ref double double_15, double double_16 = double.NaN)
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

	private static bool smethod_26(UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		if (unitPoint_1.XWhole.EqualsInPrecision4(unitPoint_2.XWhole))
		{
			return unitPoint_1.YWhole.EqualsInPrecision4(unitPoint_2.YWhole);
		}
		return false;
	}

	private static bool smethod_27(UnitPoint unitPoint_1, UnitPoint unitPoint_2, double double_6)
	{
		if (unitPoint_1.XWhole.EqualsInPrecision(unitPoint_2.XWhole, double_6))
		{
			return unitPoint_1.YWhole.EqualsInPrecision(unitPoint_2.YWhole, double_6);
		}
		return false;
	}

	public static IntersectionDetectionHelper.IntersectionResult LineLineIntersection(UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, ref UnitPoint unitPoint_5)
	{
		double double_ = double.NaN;
		double double_2 = double.NaN;
		IntersectionDetectionHelper.IntersectionResult intersectionResult2;
		if ((smethod_26(unitPoint_1, unitPoint_3) && smethod_26(unitPoint_2, unitPoint_4)) || (smethod_26(unitPoint_1, unitPoint_4) && smethod_26(unitPoint_2, unitPoint_3)))
		{
			IntersectionDetectionHelper.IntersectionResult intersectionResult = (IntersectionDetectionHelper.IntersectionResult)9;
			intersectionResult2 = (IntersectionDetectionHelper.IntersectionResult)9;
		}
		else
		{
			IntersectionDetectionHelper.IntersectionResult intersectionResult = smethod_25(unitPoint_1.X, unitPoint_1.Y, unitPoint_2.X, unitPoint_2.Y, unitPoint_3.X, unitPoint_3.Y, unitPoint_4.X, unitPoint_4.Y, ref double_, ref double_2, 0.01);
			intersectionResult2 = intersectionResult;
			switch (intersectionResult2)
			{
			case IntersectionDetectionHelper.IntersectionResult.Intersection:
				if (!double.IsNaN(double_))
				{
					unitPoint_5 = new UnitPoint(double_, double_2);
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
		if (unitPoint_1.X.EqualsInPrecision4(unitPoint_2.X) && unitPoint_3.X.EqualsInPrecision4(unitPoint_4.X) && unitPoint_1.X.EqualsInPrecision4(unitPoint_4.X))
		{
			double y;
			double y2;
			if (unitPoint_1.Y > unitPoint_2.Y)
			{
				y = unitPoint_1.Y;
				y2 = unitPoint_2.Y;
			}
			else
			{
				y = unitPoint_2.Y;
				y2 = unitPoint_1.Y;
			}
			double y3;
			double y4;
			if (unitPoint_3.Y > unitPoint_4.Y)
			{
				y3 = unitPoint_3.Y;
				y4 = unitPoint_4.Y;
			}
			else
			{
				y3 = unitPoint_4.Y;
				y4 = unitPoint_3.Y;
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
		if (unitPoint_1.Y.EqualsInPrecision4(unitPoint_2.Y) && unitPoint_3.Y.EqualsInPrecision4(unitPoint_4.Y) && unitPoint_1.Y.EqualsInPrecision4(unitPoint_4.Y))
		{
			double x;
			double x2;
			if (unitPoint_1.X > unitPoint_2.X)
			{
				x = unitPoint_1.X;
				x2 = unitPoint_2.X;
			}
			else
			{
				x = unitPoint_2.X;
				x2 = unitPoint_1.X;
			}
			double x3;
			double x4;
			if (unitPoint_3.X > unitPoint_4.X)
			{
				x3 = unitPoint_3.X;
				x4 = unitPoint_4.X;
			}
			else
			{
				x3 = unitPoint_4.X;
				x4 = unitPoint_3.X;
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

	private static ManualNestingCollisionResult smethod_28(CollisionStatus collisionStatus_0)
	{
		return collisionStatus_0.Intersection switch
		{
			CollisionStatus.IntersectionStatus.NoIntersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection), 
			CollisionStatus.IntersectionStatus.Intersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection), 
			CollisionStatus.IntersectionStatus.IsInside => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static void smethod_29(double double_6, IEnumerable<IDrawObject> ienumerable_0, CommonEnums.eFlipType eFlipType_0)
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

	private static void smethod_30(ref List<IDrawObject> list_3, LineTool lineTool_1)
	{
		double xWhole;
		if (lineTool_1.LineParam.StartPoint.XWhole.EqualsInPrecision4(lineTool_1.LineParam.EndPoint.XWhole))
		{
			xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).XWhole;
			smethod_29(xWhole, list_3, CommonEnums.eFlipType.XFlip);
			return;
		}
		if (lineTool_1.LineParam.StartPoint.YWhole.EqualsInPrecision4(lineTool_1.LineParam.EndPoint.YWhole))
		{
			xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).YWhole;
			smethod_29(xWhole, list_3, CommonEnums.eFlipType.YFlip);
			return;
		}
		double double_0 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
		UnitPoint unitPoint_0 = lineTool_1.LineParam.StartPoint;
		lineTool_1.RotateShape(0.0 - double_0, unitPoint_0);
		list_3.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(0.0 - double_0, unitPoint_0);
		});
		xWhole = LineHelper.LineMidpoint(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint).YWhole;
		smethod_29(xWhole, list_3, CommonEnums.eFlipType.YFlip);
		list_3.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.RotateShape(double_0, unitPoint_0);
		});
	}

	private static void smethod_31(ref CloseShapeTool closeShapeTool_0, LineTool lineTool_1)
	{
		List<IDrawObject> list_ = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		smethod_30(ref list_, lineTool_1);
		closeShapeTool_0.CloseShapeParam.DrawingObjects = list_;
	}

	public static void GetMirroredShape(ref CAMShapeTool camshapeTool_1, LineTool lineTool_1)
	{
		CloseShapeTool closeShapeTool_ = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
		smethod_31(ref closeShapeTool_, lineTool_1.Clone() as LineTool);
		camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_;
		camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
		for (int i = 0; i < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
		{
			CloseShapeTool closeShapeTool_2 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i];
			smethod_31(ref closeShapeTool_2, lineTool_1.Clone() as LineTool);
			camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i] = closeShapeTool_2;
		}
		for (int j = 0; j < camshapeTool_1.CAMShapeParam.MarkingShapes.Count; j++)
		{
			CloseShapeTool closeShapeTool_3 = camshapeTool_1.CAMShapeParam.MarkingShapes[j];
			smethod_31(ref closeShapeTool_3, lineTool_1.Clone() as LineTool);
			camshapeTool_1.CAMShapeParam.MarkingShapes[j] = closeShapeTool_3;
		}
		for (int k = 0; k < camshapeTool_1.CAMShapeParam.OpenShapes.Count; k++)
		{
			CloseShapeTool closeShapeTool_4 = camshapeTool_1.CAMShapeParam.OpenShapes[k];
			smethod_31(ref closeShapeTool_4, lineTool_1.Clone() as LineTool);
			camshapeTool_1.CAMShapeParam.OpenShapes[k] = closeShapeTool_4;
		}
		List<IDrawObject> list_ = camshapeTool_1.CAMShapeParam.CommonCutObjects.ToList();
		smethod_30(ref list_, lineTool_1.Clone() as LineTool);
	}

	private static double smethod_32(UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4)
	{
		return LineHelper.LineAngle(unitPoint_3, unitPoint_4) - LineHelper.LineAngle(unitPoint_2, unitPoint_1);
	}

	private static double smethod_33(Edge edge_0, Edge edge_1)
	{
		double num = LineHelper.LineAngle(edge_0.EndPoint, edge_0.StartPoint);
		double num2 = (edge_0.EndPoint.IsEqual(edge_1.StartPoint) ? LineHelper.LineAngle(edge_1.StartPoint, edge_1.EndPoint) : LineHelper.LineAngle(edge_1.EndPoint, edge_1.StartPoint));
		return (360.0 + (num2 - num)) % 360.0;
	}

	private static double smethod_34(UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3)
	{
		double num = PointHelper.Distance(unitPoint_1, unitPoint_2);
		double num2 = PointHelper.Distance(unitPoint_1, unitPoint_3);
		double num3 = PointHelper.Distance(unitPoint_2, unitPoint_3);
		return ConversionHelper.RadiansToDegrees(Math.Acos((num * num + num2 * num2 - num3 * num3) / (2.0 * num * num2)));
	}

	private static bool smethod_35(RectangleF rectangleF_2, RectangleF rectangleF_3)
	{
		if (rectangleF_3.X.LessThanInP4(rectangleF_2.X + rectangleF_2.Width) && rectangleF_2.X.LessThanInP4(rectangleF_3.X + rectangleF_3.Width) && rectangleF_3.Y.LessThanInP4(rectangleF_2.Y + rectangleF_2.Height))
		{
			return rectangleF_2.Y.LessThanInP4(rectangleF_3.Y + rectangleF_3.Height);
		}
		return false;
	}

	private static bool smethod_36(RectangleF rectangleF_2, RectangleF rectangleF_3, int int_8)
	{
		if (rectangleF_3.X.LessThanInPrecision(rectangleF_2.X + rectangleF_2.Width, int_8) && rectangleF_2.X.LessThanInPrecision(rectangleF_3.X + rectangleF_3.Width, int_8) && rectangleF_3.Y.LessThanInPrecision(rectangleF_2.Y + rectangleF_2.Height, int_8))
		{
			return rectangleF_2.Y.LessThanInPrecision(rectangleF_3.Y + rectangleF_3.Height, int_8);
		}
		return false;
	}

	public LineTool GetMaxLenIntersectedLine(LightLineParameter lightLineParameter_0, List<IShapeParameter> list_3)
	{
		double tolerance = CommonConstants.LineIntersectionTolerance;
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint iP = default;
		UnitPoint iP2 = default;
		foreach (IShapeParameter item in list_3)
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

	private LineTool method_27(IEnumerable<UnitPoint> ienumerable_0)
	{
		ienumerable_0.Max((UnitPoint unitPoint_1) => unitPoint_1.XWhole);
		double num = ienumerable_0.Max((UnitPoint unitPoint_1) => unitPoint_1.YWhole);
		double num2 = ienumerable_0.Min((UnitPoint unitPoint_1) => unitPoint_1.XWhole);
		double num3 = ienumerable_0.Min((UnitPoint unitPoint_1) => unitPoint_1.YWhole);
		UnitPoint p = (from unitPoint_1 in ienumerable_0
			orderby unitPoint_1.XWhole, unitPoint_1.YWhole
			select unitPoint_1).First();
		UnitPoint p2 = (from unitPoint_1 in ienumerable_0
			orderby unitPoint_1.XWhole descending, unitPoint_1.YWhole
			select unitPoint_1).First();
		LineTool line = LineTool.GetLine(new LineParameter(p, p2));
		UnitPoint p3 = LineHelper.LineMidpointWhole(line.LineParam.StartPoint, line.LineParam.EndPoint);
		double num4 = LineHelper.LineAngle(line.LineParam.StartPoint, line.LineParam.EndPoint);
		double num5 = PointHelper.Distance(num2, num3, num2, num);
		num4 -= 90.0;
		UnitPoint p4 = HitUtil.LineEndpointFloating(p3, ConversionHelper.DegressToRadians(num4), num5, bool_0: false);
		return LineTool.GetLine(new LineParameter(p3, p4));
	}

	private static List<Edge> smethod_37(List<ShapesMatrixEntry> list_3)
	{
		List<Edge> list_4 = new List<Edge>();
		if (list_3.Count == 0)
		{
			return list_4;
		}
		foreach (IDrawObject item in list_3.SelectMany((ShapesMatrixEntry shapesMatrixEntry_0) => shapesMatrixEntry_0.CommonDrawObjs))
		{
			if (item is PolyLineTool)
			{
				smethod_38(item as PolyLineTool).ForEach((LineTool lineTool_0) =>
				{
					list_4.Add(new Edge(lineTool_0));
				});
				continue;
			}
			if (item is LineTool)
			{
				list_4.Add(new Edge(item as LineTool));
				continue;
			}
			if (item is CurveTool)
			{
				list_4.Add(new Edge(item as CurveTool));
				continue;
			}
			throw new NotImplementedException();
		}
		return list_4;
	}

	private static List<LineTool> smethod_38(PolyLineTool polyLineTool_0)
	{
		List<UnitPoint> polylinePoints = polyLineTool_0.PolyLineParam.PolylinePoints;
		List<LineTool> list = new List<LineTool>();
		for (int i = 0; i < polylinePoints.Count - 1; i++)
		{
			list.Add(LineTool.GetLine(new LineParameter(polylinePoints[i], polylinePoints[i + 1])));
		}
		return list;
	}

	private static List<IDrawObject> smethod_39(IEnumerable<IDrawObject> ienumerable_0)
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
				list.AddRange(smethod_38(item as PolyLineTool));
			}
			else
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static List<IDrawObject> smethod_40(IEnumerable<IDrawObject> ienumerable_0)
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
					IsGenerated = curveParameter.IsGenerated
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

	private static RectangleF smethod_41(RectangleF rectangleF_2, RectangleF rectangleF_3)
	{
		UnitPoint unitPoint_ = new UnitPoint(rectangleF_3.Left, rectangleF_3.Top);
		UnitPoint unitPoint_2 = new UnitPoint(rectangleF_3.Left, rectangleF_3.Bottom);
		UnitPoint unitPoint_3 = new UnitPoint(rectangleF_3.Right, rectangleF_3.Top);
		UnitPoint unitPoint_4 = new UnitPoint(rectangleF_3.Right, rectangleF_3.Bottom);
		unitPoint_ = smethod_42(rectangleF_2, unitPoint_);
		unitPoint_2 = smethod_42(rectangleF_2, unitPoint_2);
		unitPoint_3 = smethod_42(rectangleF_2, unitPoint_3);
		unitPoint_4 = smethod_42(rectangleF_2, unitPoint_4);
		rectangleF_3.Location = new PointF(unitPoint_.XWhole, unitPoint_.YWhole);
		rectangleF_3.Width = unitPoint_3.XWhole - unitPoint_.XWhole;
		rectangleF_3.Height = unitPoint_2.YWhole - unitPoint_.YWhole;
		return rectangleF_3;
	}

	private static UnitPoint smethod_42(RectangleF rectangleF_2, UnitPoint unitPoint_1)
	{
		double num = unitPoint_1.XWhole - rectangleF_2.Left;
		double num2 = rectangleF_2.Right - unitPoint_1.XWhole;
		double num3 = unitPoint_1.YWhole - rectangleF_2.Top;
		double num4 = rectangleF_2.Bottom - unitPoint_1.YWhole;
		UnitPoint result = unitPoint_1;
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

	private static CAMShapeTool smethod_43(CAMShapeTool camshapeTool_1, int int_8)
	{
		smethod_44(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, int_8);
		camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.ForceUpdate();
		camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
		{
			smethod_44(closeShapeTool_0.CloseShapeParam.DrawingObjects, int_8);
			closeShapeTool_0.ForceUpdate();
		});
		smethod_44(camshapeTool_1.CAMShapeParam.CommonCutObjects, int_8);
		return camshapeTool_1;
	}

	private static void smethod_44(List<IDrawObject> list_3, int int_8)
	{
		for (int i = 0; i < list_3.Count; i++)
		{
			IDrawObject drawObject = list_3[i];
			UnitPoint[] array = new UnitPoint[drawObject.ShapeParam.Points.Length];
			for (int j = 0; j < drawObject.ShapeParam.Points.Length; j++)
			{
				UnitPoint unitPoint = drawObject.ShapeParam.Points[j];
				ref UnitPoint reference = ref array[j];
				reference = new UnitPoint(unitPoint.XWhole.Round(int_8), unitPoint.YWhole.Round(int_8));
			}
			drawObject.ShapeParam.Points = array;
		}
	}

	private bool method_28(UnitPoint unitPoint_1)
	{
		return list_1.Any((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingBoxCenter.EqualsInPrecision(unitPoint_1, 0.09));
	}

	private bool method_29(List<CAMShapeTool> list_3)
	{
		foreach (List<CAMShapeTool> item in list_2)
		{
			using List<CAMShapeTool>.Enumerator enumerator2 = list_3.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				Func<CAMShapeTool, bool> func = null;
				CAMShapeTool camshapeTool_0 = enumerator2.Current;
				func = (CAMShapeTool cAMShapeTool) => cAMShapeTool.BoundingBoxCenter.EqualsInPrecision(camshapeTool_0.BoundingBoxCenter, 0.09);
				if (item.Any(func))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool method_30(UnitPoint unitPoint_1)
	{
		using (List<List<CAMShapeTool>>.Enumerator enumerator = list_2.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				List<CAMShapeTool> current = enumerator.Current;
				return current.Any((CAMShapeTool camshapeTool_0) => camshapeTool_0.BoundingBoxCenter.EqualsInPrecision(unitPoint_1, 0.09));
			}
		}
		return false;
	}

	private bool method_31(UnitPoint unitPoint_1)
	{
		return list_1.Any((CAMShapeTool camshapeTool_0) => new UnitPoint(camshapeTool_0.BoundingBox.Location).EqualsInPrecision(unitPoint_1, 0.09));
	}

	private bool method_32(CloseShapeTool closeShapeTool_0)
	{
		UnitPoint[] ienumerable_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.Select((IDrawObject idrawObject_0) =>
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
		return IsIntersectWithOthers(ienumerable_);
	}

	private bool method_33(CloseShapeTool closeShapeTool_0)
	{
		UnitPoint[] ienumerable_ = closeShapeTool_0.CloseShapeParam.DrawingObjects.Select((IDrawObject idrawObject_0) =>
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
		return IsIntersectWithOthers(ienumerable_);
	}

	private bool method_34(List<CAMShapeTool> list_3)
	{
		List<UnitPoint> ienumerable_ = new List<UnitPoint>();
		foreach (CAMShapeTool item in list_3)
		{
			CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
			closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Select((IDrawObject idrawObject_0) =>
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
		}
		return IsIntersectWithOthersForMultiSelect(ienumerable_);
	}

	public bool IsIntersectWithOthers(IEnumerable<UnitPoint> ienumerable_0)
	{
		return list_1.Select((CAMShapeTool camshapeTool_1) => camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer).Any((CloseShapeTool closeShapeTool_0) => ienumerable_0.Any((UnitPoint unitPoint_0) => !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0)));
	}

	public bool IsIntersectWithOthersForMultiSelect(IEnumerable<UnitPoint> ienumerable_0)
	{
		using (List<List<CAMShapeTool>>.Enumerator enumerator = list_2.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				List<CAMShapeTool> current = enumerator.Current;
				return current.Select((CAMShapeTool camshapeTool_1) => camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer).Any((CloseShapeTool closeShapeTool_0) => ienumerable_0.Any((UnitPoint unitPoint_0) => !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0)));
			}
		}
		return false;
	}

	private bool method_35(CloseShapeTool closeShapeTool_0, ref HashSet<string> hashSet_0, ref HashSet<string> hashSet_1, ref List<string> list_3, string string_0, bool bool_7, bool bool_8)
	{
		list_3 = new List<string>();
		RectangleF rectangleF_0 = closeShapeTool_0.BoundingBox;
		rectangleF_0.Inflate(1.0, 1.0);
		IEnumerable<CAMShapeTool> enumerable = list_1.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_0));
		foreach (CAMShapeTool item in enumerable)
		{
			CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
			List<string> list_4 = new List<string>();
			Dictionary<string, List<string>> dictionary_ = new Dictionary<string, List<string>>();
			ManualNestingCollisionResult manualNestingCollisionResult = smethod_23(closedShapeOuterLayer, closeShapeTool_0, ref list_4, ref dictionary_);
			if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
			{
				return false;
			}
		}
		return true;
	}

	private bool method_36(List<CAMShapeTool> list_3, ref HashSet<string> hashSet_0, ref HashSet<string> hashSet_1, ref List<string> list_4, string string_0, bool bool_7, bool bool_8)
	{
		foreach (CAMShapeTool item in list_3)
		{
			CloseShapeTool closedShapeOuterLayer = item.CAMShapeParam.ClosedShapeOuterLayer;
			list_4 = new List<string>();
			RectangleF rectangleF_0 = closedShapeOuterLayer.BoundingBox;
			rectangleF_0.Inflate(1.0, 1.0);
			List<CAMShapeTool> list = new List<CAMShapeTool>();
			foreach (List<CAMShapeTool> item2 in list_2)
			{
				list.AddRange(item2.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.BoundingBox.IntersectsWith(rectangleF_0)));
			}
			foreach (CAMShapeTool item3 in list)
			{
				CloseShapeTool closedShapeOuterLayer2 = item3.CAMShapeParam.ClosedShapeOuterLayer;
				List<string> list_5 = new List<string>();
				Dictionary<string, List<string>> dictionary_ = new Dictionary<string, List<string>>();
				ManualNestingCollisionResult manualNestingCollisionResult = smethod_23(closedShapeOuterLayer2, closedShapeOuterLayer, ref list_5, ref dictionary_);
				if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection)
				{
					return false;
				}
			}
			foreach (CAMShapeTool item4 in list)
			{
				CloseShapeTool closedShapeOuterLayer3 = item4.CAMShapeParam.ClosedShapeOuterLayer;
				List<string> list_6 = new List<string>();
				Dictionary<string, List<string>> dictionary_2 = new Dictionary<string, List<string>>();
				smethod_23(closedShapeOuterLayer3, closedShapeOuterLayer, ref list_6, ref dictionary_2);
			}
		}
		return true;
	}

	[CompilerGenerated]
	private static double smethod_45(LineTool lineTool_1)
	{
		return (lineTool_1.ShapeParam as LineParameter).Length;
	}

	[CompilerGenerated]
	private static ShapesMatrixEntry smethod_46(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0;
	}

	[CompilerGenerated]
	private static bool smethod_47(KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0)
	{
		return keyValuePair_0.Value.Count > 0;
	}

	[CompilerGenerated]
	private static bool smethod_48(IDrawObject idrawObject_0)
	{
		return (idrawObject_0 as CAMShapeTool).CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static int smethod_49(CAMShapeTool camshapeTool_1)
	{
		return camshapeTool_1.CommoncutGroupId;
	}

	[CompilerGenerated]
	private static string smethod_50(CAMShapeTool camshapeTool_1)
	{
		return camshapeTool_1.Id;
	}

	[CompilerGenerated]
	private static bool smethod_51(IDrawObject idrawObject_0)
	{
		return (idrawObject_0 as CAMShapeTool).CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static int smethod_52(CAMShapeTool camshapeTool_1)
	{
		return camshapeTool_1.CommoncutGroupId;
	}

	[CompilerGenerated]
	private static string smethod_53(CAMShapeTool camshapeTool_1)
	{
		return camshapeTool_1.Id;
	}

	[CompilerGenerated]
	private void method_37(CAMShapeTool camshapeTool_1)
	{
		list_1.Add(camshapeTool_1.Clone() as CAMShapeTool);
	}

	[CompilerGenerated]
	private static bool smethod_54(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting;
		}
		return false;
	}

	[CompilerGenerated]
	private void method_38(CAMShapeTool camshapeTool_1)
	{
		CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camshapeTool_1.Clone());
	}

	[CompilerGenerated]
	private void method_39(CAMShapeTool camshapeTool_1)
	{
		CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, camshapeTool_1.Clone());
	}

	[CompilerGenerated]
	private static IEnumerable<Edge> smethod_55(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AllEdges;
	}

	[CompilerGenerated]
	private static bool smethod_56(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static double smethod_57(IDrawObject idrawObject_0)
	{
		return (idrawObject_0.ShapeParam as LineParameter).Length;
	}

	[CompilerGenerated]
	private static bool smethod_58(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Cutting;
		}
		return false;
	}

	[CompilerGenerated]
	private static double smethod_59(IDrawObject idrawObject_0)
	{
		return (idrawObject_0.ShapeParam as LineParameter).Length;
	}

	[CompilerGenerated]
	private bool method_40(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AssociatedCloseShape.IsPointInside(MousePoint);
	}

	[CompilerGenerated]
	private static void smethod_60(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.ForceUpdate();
	}

	[CompilerGenerated]
	private static void smethod_61(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is LineTool)
		{
			idrawObject_0.ShapeParam.ChangeParameterOrder();
		}
	}

	[CompilerGenerated]
	private static void smethod_62(IDrawObject idrawObject_0)
	{
		if (idrawObject_0 is LineTool)
		{
			idrawObject_0.ShapeParam.ChangeParameterOrder();
		}
	}

	[CompilerGenerated]
	private static bool smethod_63(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is LineTool;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_64(IDrawObject idrawObject_0)
	{
		return idrawObject_0;
	}

	[CompilerGenerated]
	private static RectangleF smethod_65(IDrawObject idrawObject_0)
	{
		return idrawObject_0.GetBoundingRect();
	}

	[CompilerGenerated]
	private static bool smethod_66(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Key is LineTool;
	}

	[CompilerGenerated]
	private static double smethod_67(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Location.X;
	}

	[CompilerGenerated]
	private static double smethod_68(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Location.Y;
	}

	[CompilerGenerated]
	private static double smethod_69(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Width;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_70(IDrawObject idrawObject_0)
	{
		return idrawObject_0;
	}

	[CompilerGenerated]
	private static RectangleF smethod_71(IDrawObject idrawObject_0)
	{
		return idrawObject_0.GetBoundingRect();
	}

	[CompilerGenerated]
	private static bool smethod_72(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Key is LineTool;
	}

	[CompilerGenerated]
	private static double smethod_73(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Location.X;
	}

	[CompilerGenerated]
	private static double smethod_74(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Location.Y;
	}

	[CompilerGenerated]
	private static double smethod_75(KeyValuePair<IDrawObject, RectangleF> keyValuePair_0)
	{
		return keyValuePair_0.Value.Width;
	}

	[CompilerGenerated]
	private static UnitPoint smethod_76(LineTool lineTool_1)
	{
		return LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_77(LineTool lineTool_1)
	{
		return LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_78(LineTool lineTool_1)
	{
		return LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
	}

	[CompilerGenerated]
	private static UnitPoint smethod_79(LineTool lineTool_1)
	{
		return LineHelper.LineMidpointWhole(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
	}

	[CompilerGenerated]
	private static bool smethod_80(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static IEnumerable<Edge> smethod_81(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.CommonDrawObjs.Select((IDrawObject idrawObject_0) => new Edge(idrawObject_0));
	}

	[CompilerGenerated]
	private static bool smethod_82(Edge edge_0)
	{
		return !edge_0.IsAdded;
	}

	[CompilerGenerated]
	private static double smethod_83(Edge edge_0)
	{
		return edge_0.BoundingRectangle.Location.X;
	}

	[CompilerGenerated]
	private static double smethod_84(Edge edge_0)
	{
		return edge_0.BoundingRectangle.Location.Y;
	}

	[CompilerGenerated]
	private static bool smethod_85(Edge edge_0)
	{
		return !edge_0.IsAdded;
	}

	[CompilerGenerated]
	private static bool smethod_86(Edge edge_0)
	{
		return !edge_0.IsAdded;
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
	private static IEnumerable<UnitPoint> smethod_89(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.GetPolylinePoints(isAllPoints: false);
	}

	[CompilerGenerated]
	private static void smethod_90(Edge edge_0)
	{
		edge_0.IsAdded = false;
	}

	[CompilerGenerated]
	private static bool smethod_91(Edge edge_0)
	{
		return !edge_0.IsAdded;
	}

	[CompilerGenerated]
	private static Edge smethod_92(IDrawObject idrawObject_0)
	{
		return new Edge(idrawObject_0);
	}

	[CompilerGenerated]
	private static IEnumerable<Edge> smethod_93(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AvailableEdges;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_94(Edge edge_0)
	{
		return edge_0.DrawObject;
	}

	[CompilerGenerated]
	private static bool smethod_95(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects.Count > 1;
	}

	[CompilerGenerated]
	private static IEnumerable<CloseShapeTool> smethod_96(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects;
	}

	[CompilerGenerated]
	private static IEnumerable<Edge> smethod_97(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.AvailableEdges;
	}

	[CompilerGenerated]
	private static double smethod_98(Edge edge_0)
	{
		return edge_0.BoundingRectangle.Location.X;
	}

	[CompilerGenerated]
	private static double smethod_99(Edge edge_0)
	{
		return edge_0.BoundingRectangle.Location.Y;
	}

	[CompilerGenerated]
	private static bool smethod_100(Edge edge_0)
	{
		return edge_0 != null;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_101(Edge edge_0)
	{
		return edge_0.DrawObject;
	}

	[CompilerGenerated]
	private static void smethod_102(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.IsOuterShape = false;
	}

	[CompilerGenerated]
	private static void smethod_103(CloseShapeTool closeShapeTool_0)
	{
		closeShapeTool_0.ClearParentObjects();
	}

	[CompilerGenerated]
	private static IDrawObject smethod_104(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}

	[CompilerGenerated]
	private static IDrawObject smethod_105(IDrawObject idrawObject_0)
	{
		IDrawObject drawObject = idrawObject_0.Clone();
		drawObject.IsSelected = false;
		drawObject.Id = idrawObject_0.Id;
		return drawObject;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_106(IDrawObject idrawObject_0)
	{
		IDrawObject drawObject = idrawObject_0.Clone();
		drawObject.IsSelected = false;
		return drawObject;
	}

	[CompilerGenerated]
	private static double smethod_107(LineTool lineTool_1)
	{
		return lineTool_1.GetBoundingRect().Location.X;
	}

	[CompilerGenerated]
	private static double smethod_108(LineTool lineTool_1)
	{
		return lineTool_1.GetBoundingRect().Location.Y;
	}

	[CompilerGenerated]
	private static bool smethod_109(LineTool lineTool_1)
	{
		return lineTool_1 != null;
	}

	[CompilerGenerated]
	private static IEnumerable<string> smethod_110(List<string> list_3)
	{
		return list_3;
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_111(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.Points;
	}

	[CompilerGenerated]
	private static IEnumerable<UnitPoint> smethod_112(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ShapeParam.Points;
	}

	[CompilerGenerated]
	private static double smethod_113(UnitPoint unitPoint_1)
	{
		return unitPoint_1.X;
	}

	[CompilerGenerated]
	private static double smethod_114(UnitPoint unitPoint_1)
	{
		return unitPoint_1.Y;
	}

	[CompilerGenerated]
	private static LineTool smethod_115(Class1918 class1918_0)
	{
		return class1918_0.Line;
	}

	[CompilerGenerated]
	private static bool smethod_116(Class1918 class1918_0)
	{
		return class1918_0.Boolean_0;
	}

	[CompilerGenerated]
	private static string smethod_117(Class1918 class1918_0)
	{
		return class1918_0.Line.Id;
	}

	[CompilerGenerated]
	private static LineTool smethod_118(Class1918 class1918_0)
	{
		return class1918_0.Line;
	}

	[CompilerGenerated]
	private static Edge smethod_119(Class1918 class1918_0)
	{
		return new Edge(class1918_0.Line);
	}

	[CompilerGenerated]
	private static bool smethod_120(Class1918 class1918_0)
	{
		return class1918_0.Boolean_0;
	}

	[CompilerGenerated]
	private static string smethod_121(Class1918 class1918_0)
	{
		return class1918_0.Line.Id;
	}

	[CompilerGenerated]
	private static ShapesMatrixEntry smethod_122(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0;
	}

	[CompilerGenerated]
	private static bool smethod_123(KeyValuePair<ShapesMatrixEntry, List<Edge>> keyValuePair_0)
	{
		return keyValuePair_0.Value.Count > 0;
	}

	[CompilerGenerated]
	private static double smethod_124(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_125(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_126(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_127(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_128(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_129(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_130(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_131(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_132(ShapesMatrixEntry shapesMatrixEntry_0)
	{
		return shapesMatrixEntry_0.CommonDrawObjs;
	}

	[CompilerGenerated]
	private static UnitPoint smethod_133(IDrawObject idrawObject_0)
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
	private static UnitPoint smethod_134(IDrawObject idrawObject_0)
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
	private static UnitPoint smethod_135(IDrawObject idrawObject_0)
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
	private static CloseShapeTool smethod_136(CAMShapeTool camshapeTool_1)
	{
		return camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_137(CAMShapeTool camshapeTool_1)
	{
		return camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
	}
}
