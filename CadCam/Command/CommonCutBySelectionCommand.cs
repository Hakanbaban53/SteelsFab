using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command;

public class CommonCutBySelectionCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class873
	{
		private sealed class Class874
		{
			public Class873 class873_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return camshapeTool_1 == camshapeTool_0;
			}
		}

		private sealed class Class875
		{
			public Class873 class873_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return camshapeTool_1 == camshapeTool_0;
			}
		}

		private sealed class Class876
		{
			public Class873 class873_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return camshapeTool_1 == camshapeTool_0;
			}
		}

		public UnitPoint unitPoint_0;

		public List<CAMShapeTool> list_0;

		public List<CAMShapeTool> list_1;

		public CAMShapeTool camshapeTool_0;

		public CAMShapeTool camshapeTool_1;

		public bool method_0(CAMShapeTool camshapeTool_2)
		{
			if (camshapeTool_2.CommoncutGroupId == camshapeTool_0.CommoncutGroupId)
			{
				return camshapeTool_2 != camshapeTool_0;
			}
			return false;
		}

		public bool method_1(CAMShapeTool camshapeTool_2)
		{
			return list_0.Any((CAMShapeTool cAMShapeTool) => cAMShapeTool == camshapeTool_2);
		}

		public bool method_2(CAMShapeTool camshapeTool_2)
		{
			if (camshapeTool_2.CommoncutGroupId == camshapeTool_1.CommoncutGroupId)
			{
				return camshapeTool_2 != camshapeTool_1;
			}
			return false;
		}

		public void method_3(CAMShapeTool camshapeTool_2)
		{
			camshapeTool_2.Move(unitPoint_0);
			camshapeTool_2.UpdateMeasurementsAndLocation();
		}

		public bool method_4(CAMShapeTool camshapeTool_2)
		{
			return list_1.Any((CAMShapeTool cAMShapeTool) => cAMShapeTool == camshapeTool_2);
		}

		public bool method_5(CAMShapeTool camshapeTool_2)
		{
			return list_1.Any((CAMShapeTool cAMShapeTool) => cAMShapeTool == camshapeTool_2);
		}

		public void method_6(CAMShapeTool camshapeTool_2)
		{
			camshapeTool_2.CommoncutGroupId = camshapeTool_1.CommoncutGroupId;
		}
	}

	[CompilerGenerated]
	private sealed class Class877
	{
		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.Move(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class878
	{
		public Class877 class877_0;

		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.Move(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class879
	{
		public ToolPath toolPath_0;

		public CAMShapeTool camshapeTool_0;

		public CAMShapeTool camshapeTool_1;

		public bool method_0(CAMShapeTool camshapeTool_2)
		{
			return camshapeTool_2.CommoncutGroupId == camshapeTool_0.CommoncutGroupId;
		}

		public bool method_1(CAMShapeTool camshapeTool_2)
		{
			return camshapeTool_2.CommoncutGroupId == camshapeTool_1.CommoncutGroupId;
		}

		public bool method_2(CAMShapeTool camshapeTool_2)
		{
			return toolPath_0.FindLeadPointIndex(camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer) != -1;
		}

		public bool method_3(CAMShapeTool camshapeTool_2)
		{
			return toolPath_0.FindLeadPointIndex(camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer) != -1;
		}
	}

	[CompilerGenerated]
	private sealed class Class880
	{
		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public List<CloseShapeTool> list_2;

		public List<CloseShapeTool> list_3;

		public CommonCutBySelectionCommand commonCutBySelectionCommand_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			list_1.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		}

		public void method_2(CAMShapeTool camshapeTool_0)
		{
			list_2.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects);
		}

		public void method_3(CAMShapeTool camshapeTool_0)
		{
			list_3.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects);
		}

		public bool method_4(List<IDrawObject> list_4)
		{
			return IntersectionHelper.CheckIntersection(list_4, list_1).Intersection == CollisionStatus.IntersectionStatus.Intersection;
		}

		public bool method_5(List<IDrawObject> list_4)
		{
			return IntersectionHelper.CheckIntersection(list_4, list_0).Intersection == CollisionStatus.IntersectionStatus.Intersection;
		}
	}

	[CompilerGenerated]
	private sealed class Class881
	{
		public Class880 class880_0;

		public UnitPoint unitPoint_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_0))
			{
				return !camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointOn(unitPoint_0, bool_0: true);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class882
	{
		public Class880 class880_0;

		public UnitPoint unitPoint_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_0))
			{
				return !camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointOn(unitPoint_0, bool_0: true);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class883
	{
		public LineTool lineTool_0;

		public LineTool lineTool_1;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Contains(lineTool_0);
		}

		public bool method_1(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Contains(lineTool_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class884
	{
		public double double_0;
	}

	[CompilerGenerated]
	private sealed class Class885
	{
		public Class884 class884_0;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public bool method_0(IDrawObject idrawObject_0)
		{
			if (!idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_0, class884_0.double_0))
			{
				return idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_0, class884_0.double_0);
			}
			return true;
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			if (!idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_1, class884_0.double_0))
			{
				return idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_1, class884_0.double_0);
			}
			return true;
		}

		public bool method_2(UnitPoint unitPoint_2)
		{
			return !unitPoint_2.IsEqual(unitPoint_1);
		}

		public bool method_3(UnitPoint unitPoint_2)
		{
			return !unitPoint_2.IsEqual(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class886
	{
		public Class884 class884_0;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public bool method_0(IDrawObject idrawObject_0)
		{
			if (!idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_0, class884_0.double_0))
			{
				return idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_0, class884_0.double_0);
			}
			return true;
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			if (!idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_1, class884_0.double_0))
			{
				return idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_1, class884_0.double_0);
			}
			return true;
		}

		public bool method_2(UnitPoint unitPoint_2)
		{
			return !unitPoint_2.IsEqual(unitPoint_1);
		}

		public bool method_3(UnitPoint unitPoint_2)
		{
			return !unitPoint_2.IsEqual(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class887
	{
		public List<LineTool> list_0;

		private static Func<IDrawObject, bool> func_0;

		private static Func<LineTool, bool> func_1;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			List<LineTool> source = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).Cast<LineTool>().ToList();
			list_0.AddRange(source.Where((LineTool lineTool_0) => lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider || lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList());
		}

		private static bool smethod_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
		}

		private static bool smethod_1(LineTool lineTool_0)
		{
			if (lineTool_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider)
			{
				return lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class Class888
	{
		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			list_1.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		}
	}

	[CompilerGenerated]
	private sealed class Class889
	{
		public Class888 class888_0;

		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.MoveShape(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class890
	{
		public Class889 class889_0;

		public Class888 class888_0;

		public UnitPoint unitPoint_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.MoveShape(unitPoint_0);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class891
	{
		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public CommonCutBySelectionCommand commonCutBySelectionCommand_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			list_1.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		}
	}

	[CompilerGenerated]
	private sealed class Class892
	{
		public Class891 class891_0;

		public UnitPoint[] points;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return class891_0.commonCutBySelectionCommand_0.method_18(idrawObject_0, points.First());
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return class891_0.commonCutBySelectionCommand_0.method_18(idrawObject_0, points.Last());
		}
	}

	[CompilerGenerated]
	private sealed class Class893
	{
		private sealed class Class894
		{
			public Class893 class893_0;

			public LineTool lineTool_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0 == lineTool_0);
			}

			public bool method_1(IDrawObject idrawObject_0)
			{
				return idrawObject_0 == lineTool_0;
			}
		}

		private sealed class Class895
		{
			public Class893 class893_0;

			public LineTool lineTool_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0 == lineTool_0);
			}

			public bool method_1(IDrawObject idrawObject_0)
			{
				return idrawObject_0 == lineTool_0;
			}
		}

		public List<LineTool> list_0;

		public CommonCutBySelectionCommand commonCutBySelectionCommand_0;

		public List<CAMShapeTool> list_1;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			List<LineTool> collection = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line && commonCutBySelectionCommand_0.method_11(idrawObject_0)).Cast<LineTool>().ToList();
			list_0.AddRange(collection);
		}

		public void method_1(LineTool lineTool_0)
		{
			list_0.Remove(lineTool_0);
			lineTool_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
			CAMShapeTool cAMShapeTool = list_1.First((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0 == lineTool_0));
			List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
			int num = drawingObjects.IndexOf(lineTool_0);
			int index = ((num == 0) ? (drawingObjects.Count - 1) : (num - 1));
			int index2 = ((num != drawingObjects.Count - 1) ? (num + 1) : 0);
			IDrawObject drawObject = drawingObjects[index];
			if (drawObject.ShapeParam.IsGenerated && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
			{
				drawObject.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
			}
			IDrawObject drawObject2 = drawingObjects[index2];
			if (drawObject2.ShapeParam.IsGenerated && drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
			{
				drawObject2.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
			}
		}

		public void method_2(LineTool lineTool_0)
		{
			list_0.Remove(lineTool_0);
			lineTool_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
			CAMShapeTool cAMShapeTool = list_1.First((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0 == lineTool_0));
			List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
			int num = drawingObjects.IndexOf(lineTool_0);
			int index = ((num == 0) ? (drawingObjects.Count - 1) : (num - 1));
			int index2 = ((num != drawingObjects.Count - 1) ? (num + 1) : 0);
			IDrawObject drawObject = drawingObjects[index];
			if (drawObject.ShapeParam.IsGenerated && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
			{
				drawObject.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
			}
			IDrawObject drawObject2 = drawingObjects[index2];
			if (drawObject2.ShapeParam.IsGenerated && drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
			{
				drawObject2.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
			}
		}

		private bool method_3(IDrawObject idrawObject_0)
		{
			if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
			{
				return commonCutBySelectionCommand_0.method_11(idrawObject_0);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class896
	{
		public Class893 class893_0;

		public List<LineTool> list_0;

		public void method_0(LineTool lineTool_0)
		{
			list_0.Remove(lineTool_0);
		}

		public void method_1(LineTool lineTool_0)
		{
			list_0.Remove(lineTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class897
	{
		private sealed class Class898
		{
			public Class897 class897_0;

			public LineTool lineTool_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0 == lineTool_0);
			}

			public bool method_1(IDrawObject idrawObject_0)
			{
				return idrawObject_0 == lineTool_0;
			}
		}

		public List<LineTool> list_0;

		public List<CAMShapeTool> list_1;

		private static Func<IDrawObject, bool> func_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			List<LineTool> collection = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).Cast<LineTool>().ToList();
			list_0.AddRange(collection);
		}

		public void method_1(LineTool lineTool_0)
		{
			list_0.Remove(lineTool_0);
		}

		public void method_2(LineTool lineTool_0)
		{
			list_0.Remove(lineTool_0);
		}

		public void method_3(LineTool lineTool_0)
		{
			lineTool_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
			CAMShapeTool cAMShapeTool = list_1.First((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0 == lineTool_0));
			List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
			int num = drawingObjects.IndexOf(lineTool_0);
			int index = ((num == 0) ? (drawingObjects.Count - 1) : (num - 1));
			int index2 = ((num != drawingObjects.Count - 1) ? (num + 1) : 0);
			IDrawObject drawObject = drawingObjects[index];
			if (drawObject.ShapeParam.IsGenerated)
			{
				drawObject.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
			}
			IDrawObject drawObject2 = drawingObjects[index2];
			if (drawObject2.ShapeParam.IsGenerated)
			{
				drawObject2.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
			}
		}

		private static bool smethod_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
		}
	}

	[CompilerGenerated]
	private sealed class Class899
	{
		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CommoncutGroupId == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class900
	{
		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CommoncutGroupId == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class901
	{
		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CommoncutGroupId == int_0;
		}
	}

	private CAMShapeTool camshapeTool_0;

	private CAMShapeTool camshapeTool_1;

	private LineTool lineTool_1;

	private LineTool lineTool_2;

	private CommonCutCombination commonCutCombination_0;

	private List<IDrawObject> list_0 = new List<IDrawObject>();

	private List<IDrawObject> list_1 = new List<IDrawObject>();

	private CAMShapeTool camshapeTool_2;

	private Avalonia.Controls.Window window_0;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_2;

	[CompilerGenerated]
	private static Func<CloseShapeTool, List<IDrawObject>> func_3;

	[CompilerGenerated]
	private static Func<CloseShapeTool, List<IDrawObject>> func_4;

	[CompilerGenerated]
	private static Action<IDrawObject> action_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_1;

	[CompilerGenerated]
	private static Action<IDrawObject> action_2;

	[CompilerGenerated]
	private static Action<IDrawObject> action_3;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_5;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_6;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_7;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_8;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_9;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_10;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_11;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_12;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_13;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_14;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_15;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_16;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_17;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_18;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_19;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_20;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_21;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_22;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_23;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_24;

	[CompilerGenerated]
	private static Func<LineTool, double> func_25;

	[CompilerGenerated]
	private static Func<LineTool, double> func_26;

	[CompilerGenerated]
	private static Action<LineTool> action_4;

	[CompilerGenerated]
	private static Action<LineTool> action_5;

	[CompilerGenerated]
	private static Action<LineTool> action_6;

	[CompilerGenerated]
	private static Action<LineTool> action_7;

	[CompilerGenerated]
	private static Func<LineTool, double> func_27;

	[CompilerGenerated]
	private static Action<LineTool> action_8;

	[CompilerGenerated]
	private static Func<LineTool, double> func_28;

	[CompilerGenerated]
	private static Func<LineTool, double> func_29;

	[CompilerGenerated]
	private static Func<CAMShapeTool, List<LineTool>> func_30;

	[CompilerGenerated]
	private static Func<CAMShapeTool, List<LineTool>> func_31;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_32;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_33;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_34;

	[CompilerGenerated]
	private static Func<UnitPoint, double> func_35;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_36;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_37;

	[CompilerGenerated]
	private static Func<LineTool, double> func_38;

	[CompilerGenerated]
	private static Action<LineTool> action_9;

	[CompilerGenerated]
	private static Action<LineTool> action_10;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_39;

	[CompilerGenerated]
	private static Action<IDrawObject> action_11;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_40;

	[CompilerGenerated]
	private static Action<IDrawObject> action_12;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_41;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_42;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_43;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_44;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_45;

	[CompilerGenerated]
	private static Action<IDrawObject> action_13;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_46;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_47;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_48;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_49;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_50;

	[CompilerGenerated]
	private static Func<int, bool> func_51;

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

	public CommonCutBySelectionCommand()
	{
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (commandSenderType != CommandEnums.CommandSenderType.MouseMove)
		{
			return;
		}
		if (!method_0(mousePoint) && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			camshapeTool_2 = method_1(mousePoint);
			if (camshapeTool_2 != null)
			{
				List<CAMShapeTool> list = FindCommonCutShapes(CurrentCanvas.DataModel.ActiveLayer.Objects.OfType<CAMShapeTool>().ToList(), camshapeTool_2.CommoncutGroupId);
				if (list.Count == 0)
				{
					list.Add(camshapeTool_2);
				}
				CommonCutGuideHelper.Initialize(CurrentCanvas, list, mousePoint);
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
			}
		}
		else if (!method_3(mousePoint))
		{
			method_2();
		}
		if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
		{
			commonCutCombination_0 = CommonCutGuideHelper.GetCommonCutGuide(CurrentCanvas, mousePoint);
		}
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (commandSenderType != CommandEnums.CommandSenderType.MouseUp || commonCutCombination_0 == null)
		{
			return;
		}
		camshapeTool_1 = commonCutCombination_0.SelectedCamShape;
		lineTool_2 = commonCutCombination_0.SelectedLine;
		camshapeTool_0 = commonCutCombination_0.DestinationCamShape;
		lineTool_1 = commonCutCombination_0.DestinationLine;
		if (camshapeTool_1 == null || lineTool_2 == null || camshapeTool_0 == null || lineTool_1 == null)
		{
			return;
		}
		_ = (CurrentCanvas as WPFCamCanvas).ToolPath;
		if (!method_3(mousePoint) || !method_7(camshapeTool_0, camshapeTool_1))
		{
			return;
		}
		if (!method_8(camshapeTool_0, camshapeTool_1, lineTool_1, lineTool_2))
		{
			DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_FAIL_HAS_MICROJOINT"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			return;
		}
		bool flag = method_14(lineTool_1, LineHelper.LineMidpoint(lineTool_2.LineParam.StartPoint, lineTool_2.LineParam.EndPoint));
		bool flag2;
		if (!(flag2 = method_4(CurrentCanvas, camshapeTool_0, lineTool_1, camshapeTool_1, lineTool_2, flag, bool_4: false)))
		{
			flag2 = method_4(CurrentCanvas, camshapeTool_0, lineTool_1, camshapeTool_1, lineTool_2, !flag, bool_4: true);
		}
		if (!flag2)
		{
			double cuttingOffset = CurrentCanvas.ConfigurationSettings.CuttingOffset;
			if (camshapeTool_0.CommoncutGroupId <= 0)
			{
				GeneratedCurveAddRemoveHelper.AddGeneratedCurves(camshapeTool_0, cuttingOffset);
			}
			if (camshapeTool_1.CommoncutGroupId <= 0)
			{
				GeneratedCurveAddRemoveHelper.AddGeneratedCurves(camshapeTool_1, cuttingOffset);
			}
		}
		else
		{
			camshapeTool_0.SetDirtyFlagOn();
			camshapeTool_1.SetDirtyFlagOn();
		}
		CurrentCanvas.DoInvalidate();
		method_2();
	}

	public override void Cancel()
	{
		CommonCutGuideHelper.SetArrowCursor(CurrentCanvas);
		GuideTool.RemoveGuideFromCanvas(CurrentCanvas, CommonEnums.eShape.CommonCutGuide);
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string statusBarMessage = CurrentCanvas.GetStatusBarMessage("COMMONCUTSELECTION");
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.Step1:
			string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_ARROW_TO_PERFORM_COMMON_CUT");
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_ARROW_TO_PERFORM_COMMON_CUT");
			break;
		}
		CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
	}

	public void Reset()
	{
		method_2();
	}

	private bool method_0(UnitPoint unitPoint_1)
	{
		if (camshapeTool_2 == null)
		{
			return false;
		}
		if (camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer.IsPointOnOrInside(unitPoint_1))
		{
			return true;
		}
		return false;
	}

	private CAMShapeTool method_1(UnitPoint unitPoint_1)
	{
		foreach (CAMShapeTool item in CurrentCanvas.DataModel.ActiveLayer.Objects.OfType<CAMShapeTool>().ToList())
		{
			if (item.PointInObject(CurrentCanvas, unitPoint_1))
			{
				return item;
			}
		}
		return null;
	}

	private void method_2()
	{
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
		camshapeTool_2 = null;
		camshapeTool_0 = null;
		camshapeTool_1 = null;
		lineTool_1 = null;
		lineTool_2 = null;
		commonCutCombination_0 = null;
		GuideTool.RemoveGuideFromCanvas(CurrentCanvas, CommonEnums.eShape.CommonCutGuide);
		CommonCutGuideHelper.SetArrowCursor(CurrentCanvas);
		list_0.Clear();
		list_1.Clear();
	}

	private bool method_3(UnitPoint unitPoint_1)
	{
		if (!CurrentCanvas.DataModel.TemporaryLayer.GuideObjects.Exists((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.CommonCutGuide))
		{
			return false;
		}
		GuideTool guideTool_ = CurrentCanvas.DataModel.TemporaryLayer.GuideObjects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.CommonCutGuide) as GuideTool;
		return CommonCutGuideHelper.IsMousePointInArrowRange(guideTool_, unitPoint_1);
	}

	private bool method_4(WPFCommonCanvas wpfcommonCanvas_1, CAMShapeTool camshapeTool_3, LineTool lineTool_3, CAMShapeTool camshapeTool_4, LineTool lineTool_4, bool bool_3, bool bool_4)
	{
		if (!CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_4, lineTool_3))
		{
			return false;
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		List<IDrawObject> list = camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId();
		GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(camshapeTool_3);
		wpfcommonCanvas_1.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camshapeTool_3.UniqueID, camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.Id, list));
		List<IDrawObject> list2 = camshapeTool_4.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId();
		GeneratedCurveAddRemoveHelper.RemoveGeneratedCurves(camshapeTool_4);
		wpfcommonCanvas_1.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(camshapeTool_4.UniqueID, camshapeTool_4.CAMShapeParam.ClosedShapeOuterLayer.Id, list2));
		UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
		CommonEnums.eOperationMode mode = lineTool_4.OperationMode.Mode;
		CommonEnums.eOperationMode mode2 = lineTool_3.OperationMode.Mode;
		UnitPoint unitPoint_0 = unitPoint;
		_ = lineTool_4.LineParam.StartPoint;
		_ = lineTool_4.LineParam.EndPoint;
		_ = lineTool_3.LineParam.StartPoint;
		_ = lineTool_3.LineParam.EndPoint;
		wpfcommonCanvas_1.MCoOrdinateSystem.GetHitWidth();
		camshapeTool_4.Clone();
		_ = lineTool_3.LineParam.Length;
		_ = lineTool_4.LineParam.Length;
		UnitPoint unitPoint2 = method_13(camshapeTool_0, lineTool_3, camshapeTool_1, lineTool_4, bool_3);
		camshapeTool_4.Move(unitPoint2);
		unitPoint_0 += unitPoint2;
		lineTool_4.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
		lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
		camshapeTool_4.UpdateMeasurementsAndLocation();
		List<CAMShapeTool> list3 = wpfcommonCanvas_1.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
		List<CAMShapeTool> list_0 = new List<CAMShapeTool> { camshapeTool_3 };
		if (camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			list_0.AddRange(list3.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_3.CommoncutGroupId && cAMShapeTool != camshapeTool_3).ToList());
		}
		list3.RemoveAll((CAMShapeTool cAMShapeTool) => list_0.Any((CAMShapeTool cAMShapeTool2) => cAMShapeTool2 == cAMShapeTool));
		List<CAMShapeTool> list_1 = new List<CAMShapeTool> { camshapeTool_4 };
		if (camshapeTool_4.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			list_1.AddRange(list3.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_4.CommoncutGroupId && cAMShapeTool != camshapeTool_4).ToList());
			list_1.Skip(1).ToList().ForEach((CAMShapeTool cAMShapeTool) =>
			{
				cAMShapeTool.Move(unitPoint_0);
				cAMShapeTool.UpdateMeasurementsAndLocation();
			});
		}
		list3.RemoveAll((CAMShapeTool cAMShapeTool) => list_1.Any((CAMShapeTool cAMShapeTool2) => cAMShapeTool2 == cAMShapeTool));
		list_0.RemoveAll((CAMShapeTool cAMShapeTool) => list_1.Any((CAMShapeTool cAMShapeTool2) => cAMShapeTool2 == cAMShapeTool));
		wpfcommonCanvas_1.DoInvalidate();
		UnitPoint unitPoint_1 = UnitPoint.Empty;
		if (!method_9(list_0, lineTool_3, list_1, lineTool_4, ref unitPoint_1))
		{
			if (bool_4)
			{
				DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_FAIL_ON_SELECTED_EDGES"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			}
			method_5(list_1, lineTool_3, lineTool_4, mode, mode2, unitPoint_1, unitPoint_0);
			return false;
		}
		if (method_6(list3, list_1))
		{
			if (bool_4)
			{
				DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_FAIL_INTERSECTION_WITH_OTHERS"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			}
			method_5(list_1, lineTool_3, lineTool_4, mode, mode2, unitPoint_1, unitPoint_0);
			return false;
		}
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		foreach (IDrawObject informerDrawingObject in wpfcommonCanvas_1.DataModel.InformerDrawingObjects)
		{
			if (informerDrawingObject is UsedPortionTool)
			{
				list4.Add((CAMShapeTool)informerDrawingObject.Clone());
			}
		}
		if (method_6(list4, list_1))
		{
			if (bool_4)
			{
				DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("SHAPE_OUT_OF_SHEET_OR_INTERSECT_WITH"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			}
			method_5(list_1, lineTool_3, lineTool_4, mode, mode2, unitPoint_1, unitPoint_0);
			return false;
		}
		if (unitPoint_1 != UnitPoint.Empty)
		{
			unitPoint_0 += unitPoint_1;
		}
		if (camshapeTool_3.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)
		{
			camshapeTool_3.CommoncutGroupId = ApplicationExtensions.GetNextBaseIndex();
		}
		int commoncutGroupId = camshapeTool_4.CommoncutGroupId;
		camshapeTool_4.CommoncutGroupId = camshapeTool_3.CommoncutGroupId;
		list_1.ForEach((CAMShapeTool cAMShapeTool) =>
		{
			cAMShapeTool.CommoncutGroupId = camshapeTool_4.CommoncutGroupId;
		});
		List<CAMShapeTool> list5 = new List<CAMShapeTool>();
		list5.AddRange(list_0);
		list5.AddRange(list_1);
		method_19(list5);
		CurrentCanvas.DataModel.CommonCutObjects(unitPoint_0, list_1, this.list_0, this.list_1, commoncutGroupId, camshapeTool_4.CommoncutGroupId);
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		return true;
	}

	private void method_5(List<CAMShapeTool> list_2, LineTool lineTool_3, LineTool lineTool_4, CommonEnums.eOperationMode eOperationMode_0, CommonEnums.eOperationMode eOperationMode_1, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		if (unitPoint_1 != UnitPoint.Empty)
		{
			UnitPoint unitPoint_3 = default;
			ref UnitPoint reference = ref unitPoint_3;
			reference = new UnitPoint(0.0 - unitPoint_1.XWhole, 0.0 - unitPoint_1.YWhole);
			list_2.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				camshapeTool_0.Move(unitPoint_3);
				camshapeTool_0.UpdateMeasurementsAndLocation();
			});
		}
		UnitPoint unitPoint_4 = default;
		ref UnitPoint reference2 = ref unitPoint_4;
		reference2 = new UnitPoint(0.0 - unitPoint_2.XWhole, 0.0 - unitPoint_2.YWhole);
		list_2.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.Move(unitPoint_4);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		});
		lineTool_4.OperationMode.Mode = eOperationMode_0;
		lineTool_3.OperationMode.Mode = eOperationMode_1;
	}

	private bool method_6(List<CAMShapeTool> list_2, List<CAMShapeTool> list_3)
	{
		for (int i = 0; i < list_2.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_2[i];
			for (int j = 0; j < list_3.Count; j++)
			{
				CAMShapeTool cAMShapeTool2 = list_3[j];
				CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer;
				ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, closedShapeOuterLayer);
				if (manualNestingCollisionResult.IntersectionResult != IntersectionDetectionHelper.IntersectionResult.Intersection)
				{
					for (int k = 0; k < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; k++)
					{
						CloseShapeTool closeShapeTool_ = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[k];
						manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_, closedShapeOuterLayer);
						if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
						{
							return true;
						}
					}
					for (int l = 0; l < cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Count; l++)
					{
						CloseShapeTool closeShapeTool_2 = cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects[l];
						manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_2, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
						if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
						{
							return true;
						}
					}
					continue;
				}
				return true;
			}
		}
		return false;
	}

	private bool method_7(CAMShapeTool camshapeTool_3, CAMShapeTool camshapeTool_4)
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		ToolPath toolPath_0 = wPFCamCanvas.ToolPath;
		List<CAMShapeTool> source = wPFCamCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		list.Add(camshapeTool_3);
		List<CAMShapeTool> list2 = list;
		if (camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			list2.AddRange(source.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_3.CommoncutGroupId).ToList());
		}
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		list3.Add(camshapeTool_4);
		List<CAMShapeTool> list4 = list3;
		if (camshapeTool_4.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			list4.AddRange(source.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_4.CommoncutGroupId).ToList());
		}
		if (!list2.Any((CAMShapeTool cAMShapeTool) => toolPath_0.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer) != -1) && !list4.Any((CAMShapeTool cAMShapeTool) => toolPath_0.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer) != -1))
		{
			if (CommonCutLeadPatternSelectionHelper.IsPatternExist(list4))
			{
				DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_FAIL_HAS_PATTERN"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
				return false;
			}
			if (CommonCutLeadPatternSelectionHelper.IsPatternExist(list2))
			{
				DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_FAIL_HAS_PATTERN"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
				return false;
			}
			if (!list2.Any((CAMShapeTool cAMShapeTool) => BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut(cAMShapeTool)) && !list4.Any((CAMShapeTool cAMShapeTool) => BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut(cAMShapeTool)))
			{
				return true;
			}
			DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_FAIL_HAS_BEVEL"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			return false;
		}
		DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_FAIL_LEAD_ALREADY_EXISTS"), CommonFunction.GetUIMessage("COMMONCUT_FAIL"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
		return false;
	}

	private bool method_8(CAMShapeTool camshapeTool_3, CAMShapeTool camshapeTool_4, LineTool lineTool_3, LineTool lineTool_4)
	{
		if (!LeadHelper.HasMicroJoint(camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer) && !LeadHelper.HasMicroJoint(camshapeTool_4.CAMShapeParam.ClosedShapeOuterLayer))
		{
			return true;
		}
		double double_ = 0.5;
		IDrawObject drawObject = ShapeHelper.smethod_64(lineTool_3, camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		IDrawObject drawObject2 = ShapeHelper.smethod_65(lineTool_3, camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		IDrawObject drawObject3 = ShapeHelper.smethod_64(lineTool_4, camshapeTool_4.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		IDrawObject drawObject4 = ShapeHelper.smethod_65(lineTool_4, camshapeTool_4.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		if (drawObject is LineTool && drawObject.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint && (drawObject as LineTool).LineParam.Angle.EqualsInPrecision(lineTool_3.LineParam.Angle, double_))
		{
			return false;
		}
		if (drawObject2 is LineTool && drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint && (drawObject2 as LineTool).LineParam.Angle.EqualsInPrecision(lineTool_3.LineParam.Angle, double_))
		{
			return false;
		}
		if (drawObject3 is LineTool && drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint && (drawObject3 as LineTool).LineParam.Angle.EqualsInPrecision(lineTool_4.LineParam.Angle, double_))
		{
			return false;
		}
		if (drawObject4 is LineTool && drawObject4.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint && (drawObject4 as LineTool).LineParam.Angle.EqualsInPrecision(lineTool_4.LineParam.Angle, double_))
		{
			return false;
		}
		return true;
	}

	private bool method_9(List<CAMShapeTool> list_2, LineTool lineTool_3, List<CAMShapeTool> list_3, LineTool lineTool_4, ref UnitPoint unitPoint_1)
	{
		List<CAMShapeTool> list_4 = list_2.Where((CAMShapeTool camshapeTool_3) => camshapeTool_3 != camshapeTool_0).ToList();
		if (!method_16(list_4, lineTool_3, list_3, lineTool_4, ref unitPoint_1))
		{
			method_21("Adjustment fail");
			return false;
		}
		List<IDrawObject> list_5 = new List<IDrawObject>();
		List<IDrawObject> list_6 = new List<IDrawObject>();
		list_2.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_5.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		});
		list_3.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_6.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		});
		List<IDrawObject> list = new List<IDrawObject>();
		List<IDrawObject> list2 = new List<IDrawObject>();
		List<IDrawObject> list3 = new List<IDrawObject>();
		List<IDrawObject> list4 = new List<IDrawObject>();
		list2.Add(lineTool_3);
		list4.Add(lineTool_4);
		for (int num = 0; num < list_5.Count; num++)
		{
			if (!(list_5[num] is LineTool lineTool) || !method_11(lineTool))
			{
				continue;
			}
			for (int num2 = 0; num2 < list_6.Count; num2++)
			{
				if (!(list_6[num2] is LineTool lineTool2) || !method_11(lineTool2) || !CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool2, lineTool))
				{
					continue;
				}
				CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool.LineParam, lineTool2.LineParam);
				if (lineOverLapType == CommonEnums.LineOverLapType.NoOverlap || !method_10(list_2, lineTool, list_3, lineTool2))
				{
					continue;
				}
				if (lineOverLapType == CommonEnums.LineOverLapType.PartialOverlap)
				{
					method_21("Partial Overlapping", "CheckAndUpdateCommonCutWithOthers");
				}
				if (lineTool2.LineParam.Length > lineTool.LineParam.Length)
				{
					list3.Add(lineTool2);
					list2.Add(lineTool);
					continue;
				}
				list4.Add(lineTool2);
				if (lineTool.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
				{
					list.Add(lineTool);
				}
			}
		}
		List<IDrawObject> list5 = list_5.ToList();
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			int num4 = list5.IndexOf(list[num3]);
			if (num4 != -1)
			{
				int index = ((num4 == 0) ? (list5.Count - 1) : (num4 - 1));
				int index2 = ((num4 != list5.Count - 1) ? (num4 + 1) : 0);
				IDrawObject drawObject = list5[index];
				IDrawObject drawObject2 = list5[index2];
				list5.RemoveAt(num4);
				if (drawObject.ShapeParam.IsGenerated)
				{
					list5.Remove(drawObject);
				}
				if (drawObject2.ShapeParam.IsGenerated)
				{
					list5.Remove(drawObject2);
				}
			}
		}
		for (int num5 = 0; num5 < list2.Count; num5++)
		{
			int num6 = list5.IndexOf(list2[num5]);
			if (num6 != -1)
			{
				int index3 = ((num6 == 0) ? (list5.Count - 1) : (num6 - 1));
				int index4 = ((num6 != list5.Count - 1) ? (num6 + 1) : 0);
				IDrawObject drawObject3 = list5[index3];
				IDrawObject drawObject4 = list5[index4];
				list5.RemoveAt(num6);
				if (drawObject3.ShapeParam.IsGenerated)
				{
					list5.Remove(drawObject3);
				}
				if (drawObject4.ShapeParam.IsGenerated)
				{
					list5.Remove(drawObject4);
				}
			}
		}
		List<IDrawObject> list6 = list_6.ToList();
		for (int num7 = 0; num7 < list3.Count; num7++)
		{
			int num8 = list6.IndexOf(list3[num7]);
			if (num8 != -1)
			{
				int index5 = ((num8 == 0) ? (list6.Count - 1) : (num8 - 1));
				int index6 = ((num8 != list6.Count - 1) ? (num8 + 1) : 0);
				IDrawObject drawObject5 = list6[index5];
				IDrawObject drawObject6 = list6[index6];
				list6.RemoveAt(num8);
				if (drawObject5.ShapeParam.IsGenerated)
				{
					list6.Remove(drawObject5);
				}
				if (drawObject6.ShapeParam.IsGenerated)
				{
					list6.Remove(drawObject6);
				}
			}
		}
		for (int num9 = 0; num9 < list4.Count; num9++)
		{
			int num10 = list6.IndexOf(list4[num9]);
			if (num10 != -1)
			{
				int index7 = ((num10 == 0) ? (list6.Count - 1) : (num10 - 1));
				int index8 = ((num10 != list6.Count - 1) ? (num10 + 1) : 0);
				IDrawObject drawObject7 = list6[index7];
				IDrawObject drawObject8 = list6[index8];
				list6.RemoveAt(num10);
				if (drawObject7.ShapeParam.IsGenerated)
				{
					list6.Remove(drawObject7);
				}
				if (drawObject8.ShapeParam.IsGenerated)
				{
					list6.Remove(drawObject8);
				}
			}
		}
		foreach (IDrawObject item in list5)
		{
			if (item.ShapeParam.IsGenerated)
			{
				continue;
			}
			UnitPoint[] polylinePoints = item.GetPolylinePoints(isAllPoints: false);
			UnitPoint[] array = polylinePoints;
			for (int num11 = 0; num11 < array.Length; num11++)
			{
				Func<CAMShapeTool, bool> func = null;
				UnitPoint unitPoint_2 = array[num11];
				func = (CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_2) && !camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointOn(unitPoint_2, bool_0: true);
				if (list_3.Any(func))
				{
					return false;
				}
			}
		}
		foreach (IDrawObject item2 in list6)
		{
			if (item2.ShapeParam.IsGenerated)
			{
				continue;
			}
			UnitPoint[] polylinePoints2 = item2.GetPolylinePoints(isAllPoints: false);
			UnitPoint[] array2 = polylinePoints2;
			for (int num12 = 0; num12 < array2.Length; num12++)
			{
				Func<CAMShapeTool, bool> func2 = null;
				UnitPoint unitPoint_3 = array2[num12];
				func2 = (CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_3) && !camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointOn(unitPoint_3, bool_0: true);
				if (list_2.Any(func2))
				{
					return false;
				}
			}
		}
		CollisionStatus collisionStatus = IntersectionHelper.CheckIntersection(list5, list6);
		if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
		{
			return false;
		}
		List<CloseShapeTool> list_7 = new List<CloseShapeTool>();
		list_2.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_7.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects);
		});
		List<CloseShapeTool> list_8 = new List<CloseShapeTool>();
		list_3.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_8.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects);
		});
		List<List<IDrawObject>> source = list_7.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList();
		if (source.Any((List<IDrawObject> list7) => IntersectionHelper.CheckIntersection(list7, list_6).Intersection == CollisionStatus.IntersectionStatus.Intersection))
		{
			return false;
		}
		List<List<IDrawObject>> source2 = list_8.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList();
		if (source2.Any((List<IDrawObject> list7) => IntersectionHelper.CheckIntersection(list7, list_5).Intersection == CollisionStatus.IntersectionStatus.Intersection))
		{
			return false;
		}
		if (ShapeIntersectionRemovalHelper.IsShapeIntersection(list_7, list_8))
		{
			return false;
		}
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
		});
		list2.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
		});
		list3.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
		});
		list4.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
		});
		return true;
	}

	private bool method_10(List<CAMShapeTool> list_2, LineTool lineTool_3, List<CAMShapeTool> list_3, LineTool lineTool_4)
	{
		UnitPoint unitPoint = LineHelper.LineMidpointWhole(lineTool_3.LineParam.StartPoint, lineTool_3.LineParam.EndPoint);
		double double_ = ConversionHelper.DegressToRadians(lineTool_3.LineParam.Angle % 180.0 + 90.0);
		UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint, double_, CommonConstants.MMScan, bool_0: false);
		UnitPoint unitPoint3 = LineHelper.LineMidpointWhole(lineTool_4.LineParam.StartPoint, lineTool_4.LineParam.EndPoint);
		double_ = ConversionHelper.DegressToRadians(lineTool_4.LineParam.Angle % 180.0 + 90.0);
		UnitPoint unitPoint4 = HitUtil.LineEndpointFloating(unitPoint3, double_, CommonConstants.MMScan, bool_0: false);
		CAMShapeTool cAMShapeTool = list_2.FirstOrDefault((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Contains(lineTool_3));
		if (cAMShapeTool == null)
		{
			return false;
		}
		CAMShapeTool cAMShapeTool2 = list_3.FirstOrDefault((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Contains(lineTool_4));
		if (cAMShapeTool2 == null)
		{
			return false;
		}
		return cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint2) != cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint4);
	}

	private bool method_11(IDrawObject idrawObject_0)
	{
		CommonEnums.eOperationMode mode = idrawObject_0.OperationMode.Mode;
		if (mode != CommonEnums.eOperationMode.CommonCutConsider && mode != CommonEnums.eOperationMode.CommoncutIgnore)
		{
			return mode == CommonEnums.eOperationMode.Cutting;
		}
		return true;
	}

	private UnitPoint method_12(LineTool lineTool_3, LineTool lineTool_4, bool bool_3)
	{
		if (bool_3)
		{
			UnitPoint unitPoint = (from unitPoint_1 in lineTool_3.LineParam.Points
				orderby unitPoint_1.XWhole.RoundToThreePrecision(), unitPoint_1.YWhole.RoundToThreePrecision()
				select unitPoint_1).First();
			UnitPoint unitPoint2 = (from unitPoint_1 in lineTool_4.LineParam.Points
				orderby unitPoint_1.XWhole.RoundToThreePrecision(), unitPoint_1.YWhole.RoundToThreePrecision()
				select unitPoint_1).First();
			return unitPoint - unitPoint2;
		}
		UnitPoint unitPoint3 = (from unitPoint_1 in lineTool_3.LineParam.Points
			orderby unitPoint_1.XWhole.RoundToThreePrecision() descending, unitPoint_1.YWhole.RoundToThreePrecision() descending
			select unitPoint_1).First();
		UnitPoint unitPoint4 = (from unitPoint_1 in lineTool_4.LineParam.Points
			orderby unitPoint_1.XWhole.RoundToThreePrecision() descending, unitPoint_1.YWhole.RoundToThreePrecision() descending
			select unitPoint_1).First();
		return unitPoint3 - unitPoint4;
	}

	private UnitPoint method_13(CAMShapeTool camshapeTool_3, LineTool lineTool_3, CAMShapeTool camshapeTool_4, LineTool lineTool_4, bool bool_3)
	{
		double double_0 = CurrentCanvas.ConfigurationSettings.ToleranceValue;
		if (bool_3)
		{
			UnitPoint unitPoint_0 = (from unitPoint13 in lineTool_3.LineParam.Points
				orderby unitPoint13.XWhole.RoundToThreePrecision(), unitPoint13.YWhole.RoundToThreePrecision()
				select unitPoint13).First();
			UnitPoint unitPoint_1 = (from unitPoint13 in lineTool_4.LineParam.Points
				orderby unitPoint13.XWhole.RoundToThreePrecision(), unitPoint13.YWhole.RoundToThreePrecision()
				select unitPoint13).First();
			List<IDrawObject> list = camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
			list.Remove(lineTool_3);
			IDrawObject drawObject = list.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_0, double_0) || idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_0, double_0));
			List<IDrawObject> list2 = camshapeTool_4.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
			list2.Remove(lineTool_4);
			IDrawObject drawObject2 = list2.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_1, double_0) || idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_1, double_0));
			if (!drawObject.ShapeParam.IsGenerated && drawObject2.ShapeParam.IsGenerated && (drawObject2 is ArcTool || drawObject2 is CurveTool))
			{
				ArcParameter arcParameter = ((drawObject2 is CurveTool) ? ArcHelper.ConvertCurveToArc(drawObject2 as CurveTool).ArcParam : (drawObject2.ShapeParam as ArcParameter));
				UnitPoint unitPoint = lineTool_4.LineParam.Points.First((UnitPoint unitPoint13) => !unitPoint13.IsEqual(unitPoint_1));
				double double_1 = LineHelper.LineAngle(unitPoint, unitPoint_1);
				double double_2 = ConversionHelper.DegressToRadians(double_1);
				UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_1, double_2, arcParameter.Radius, bool_0: false);
				UnitPoint unitPoint3 = LineHelper.LinesIntersectPoint(unitPoint_1, unitPoint2, arcParameter.CenterPoint, arcParameter.ArcCenter, bool_0: true, bool_1: true);
				if ((drawObject2 as ArcTool).GetBoundingRect().ContainsIn4Precision(unitPoint3.XWhole, unitPoint3.YWhole))
				{
					unitPoint2 = unitPoint3;
				}
				return unitPoint_0 - unitPoint2;
			}
			if (drawObject.ShapeParam.IsGenerated && !drawObject2.ShapeParam.IsGenerated && (drawObject is ArcTool || drawObject is CurveTool))
			{
				ArcParameter arcParameter2 = ((drawObject is CurveTool) ? ArcHelper.ConvertCurveToArc(drawObject as CurveTool).ArcParam : (drawObject.ShapeParam as ArcParameter));
				UnitPoint unitPoint4 = lineTool_3.LineParam.Points.First((UnitPoint unitPoint13) => !unitPoint13.IsEqual(unitPoint_0));
				double double_3 = LineHelper.LineAngle(unitPoint4, unitPoint_0);
				double double_4 = ConversionHelper.DegressToRadians(double_3);
				UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(unitPoint_0, double_4, arcParameter2.Radius, bool_0: false);
				UnitPoint unitPoint6 = LineHelper.LinesIntersectPoint(unitPoint_0, unitPoint5, arcParameter2.CenterPoint, arcParameter2.ArcCenter, bool_0: true, bool_1: true);
				if ((drawObject as ArcTool).GetBoundingRect().ContainsIn4Precision(unitPoint6.XWhole, unitPoint6.YWhole))
				{
					unitPoint5 = unitPoint6;
				}
				return unitPoint5 - unitPoint_1;
			}
			return unitPoint_0 - unitPoint_1;
		}
		UnitPoint unitPoint_2 = (from unitPoint13 in lineTool_3.LineParam.Points
			orderby unitPoint13.XWhole.RoundToThreePrecision() descending, unitPoint13.YWhole.RoundToThreePrecision() descending
			select unitPoint13).First();
		UnitPoint unitPoint_3 = (from unitPoint13 in lineTool_4.LineParam.Points
			orderby unitPoint13.XWhole.RoundToThreePrecision() descending, unitPoint13.YWhole.RoundToThreePrecision() descending
			select unitPoint13).First();
		List<IDrawObject> list3 = camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
		list3.Remove(lineTool_3);
		IDrawObject drawObject3 = list3.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_2, double_0) || idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_2, double_0));
		List<IDrawObject> list4 = camshapeTool_4.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
		list4.Remove(lineTool_4);
		IDrawObject drawObject4 = list4.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Points.First().IsConnected(unitPoint_3, double_0) || idrawObject_0.ShapeParam.Points.Last().IsConnected(unitPoint_3, double_0));
		if (!drawObject3.ShapeParam.IsGenerated && drawObject4.ShapeParam.IsGenerated && (drawObject4 is ArcTool || drawObject4 is CurveTool))
		{
			ArcParameter arcParameter3 = ((drawObject4 is CurveTool) ? ArcHelper.ConvertCurveToArc(drawObject4 as CurveTool).ArcParam : (drawObject4.ShapeParam as ArcParameter));
			UnitPoint unitPoint7 = lineTool_4.LineParam.Points.First((UnitPoint unitPoint13) => !unitPoint13.IsEqual(unitPoint_3));
			double double_5 = LineHelper.LineAngle(unitPoint7, unitPoint_3);
			double double_6 = ConversionHelper.DegressToRadians(double_5);
			UnitPoint unitPoint8 = HitUtil.LineEndpointFloating(unitPoint_3, double_6, arcParameter3.Radius, bool_0: false);
			UnitPoint unitPoint9 = LineHelper.LinesIntersectPoint(unitPoint_3, unitPoint8, arcParameter3.CenterPoint, arcParameter3.ArcCenter, bool_0: true, bool_1: true);
			if (((drawObject4 is CurveTool) ? (drawObject4 as CurveTool).GetBoundingRect() : (drawObject4 as ArcTool).GetBoundingRect()).ContainsIn4Precision(unitPoint9.XWhole, unitPoint9.YWhole))
			{
				unitPoint8 = unitPoint9;
			}
			return unitPoint_2 - unitPoint8;
		}
		if (drawObject3.ShapeParam.IsGenerated && !drawObject4.ShapeParam.IsGenerated && (drawObject3 is ArcTool || drawObject3 is CurveTool))
		{
			ArcParameter arcParameter4 = ((drawObject3 is CurveTool) ? ArcHelper.ConvertCurveToArc(drawObject3 as CurveTool).ArcParam : (drawObject3.ShapeParam as ArcParameter));
			UnitPoint unitPoint10 = lineTool_3.LineParam.Points.First((UnitPoint unitPoint13) => !unitPoint13.IsEqual(unitPoint_2));
			double double_7 = LineHelper.LineAngle(unitPoint10, unitPoint_2);
			double double_8 = ConversionHelper.DegressToRadians(double_7);
			UnitPoint unitPoint11 = HitUtil.LineEndpointFloating(unitPoint_2, double_8, arcParameter4.Radius, bool_0: false);
			UnitPoint unitPoint12 = LineHelper.LinesIntersectPoint(unitPoint_2, unitPoint11, arcParameter4.CenterPoint, arcParameter4.ArcCenter, bool_0: true, bool_1: true);
			if (((drawObject3 is CurveTool) ? (drawObject3 as CurveTool).GetBoundingRect() : (drawObject3 as ArcTool).GetBoundingRect()).ContainsIn4Precision(unitPoint12.XWhole, unitPoint12.YWhole))
			{
				unitPoint11 = unitPoint12;
			}
			return unitPoint11 - unitPoint_3;
		}
		return unitPoint_2 - unitPoint_3;
	}

	private bool method_14(LineTool lineTool_3, UnitPoint unitPoint_1)
	{
		UnitPoint unitPoint = (from unitPoint3 in lineTool_3.LineParam.Points
			orderby unitPoint3.XWhole.RoundToThreePrecision(), unitPoint3.YWhole.RoundToThreePrecision()
			select unitPoint3).First();
		UnitPoint unitPoint2 = (from unitPoint3 in lineTool_3.LineParam.Points
			orderby unitPoint3.XWhole.RoundToThreePrecision() descending, unitPoint3.YWhole.RoundToThreePrecision() descending
			select unitPoint3).First();
		return PointHelper.Distance(unitPoint, unitPoint_1).LessThanInPrecision(PointHelper.Distance(unitPoint2, unitPoint_1), 2);
	}

	private void method_15(List<CAMShapeTool> list_2)
	{
		List<LineTool> list_3 = new List<LineTool>();
		list_2.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			List<LineTool> source = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).Cast<LineTool>().ToList();
			list_3.AddRange(source.Where((LineTool lineTool_0) => lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider || lineTool_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList());
		});
		for (int num = 0; num < list_3.Count; num++)
		{
			LineTool lineTool = list_3[num];
			List<LineTool> list = new List<LineTool>();
			List<LineTool> list2 = new List<LineTool>();
			for (int num2 = 0; num2 < list_3.Count; num2++)
			{
				if (num != num2)
				{
					LineTool lineTool2 = list_3[num2];
					switch (LineHelper.IsLinesOverlapping(lineTool.LineParam, lineTool2.LineParam))
					{
					case CommonEnums.LineOverLapType.FullOverlap:
						lineTool.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
						lineTool2.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
						list.Add(lineTool);
						list2.Add(lineTool2);
						break;
					case CommonEnums.LineOverLapType.Line2FullyInsideLine1:
						lineTool.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
						lineTool2.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
						list.Add(lineTool);
						list2.Add(lineTool2);
						break;
					case CommonEnums.LineOverLapType.Line1FullyInsideLine2:
						lineTool.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
						lineTool2.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
						list.Add(lineTool2);
						list2.Add(lineTool);
						break;
					}
				}
			}
			if (list.Sum((LineTool lineTool_3) => lineTool_3.LineParam.Length) < list2.Sum((LineTool lineTool_3) => lineTool_3.LineParam.Length))
			{
				list.ForEach((LineTool lineTool_3) =>
				{
					lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
				});
				list2.ForEach((LineTool lineTool_3) =>
				{
					lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
				});
				list_1.AddRange(list);
				list_0.AddRange(list2);
			}
			else
			{
				list.ForEach((LineTool lineTool_3) =>
				{
					lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
				});
				list2.ForEach((LineTool lineTool_3) =>
				{
					lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
				});
				list_1.AddRange(list2);
				list_0.AddRange(list);
			}
		}
	}

	private bool method_16(List<CAMShapeTool> list_2, LineTool lineTool_3, List<CAMShapeTool> list_3, LineTool lineTool_4, ref UnitPoint unitPoint_1)
	{
		List<IDrawObject> list_4 = new List<IDrawObject>();
		List<IDrawObject> list_5 = new List<IDrawObject>();
		list_2.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_4.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		});
		list_3.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_5.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		});
		List<IDrawObject> list = list_4.ToList();
		list.Remove(lineTool_3);
		List<IDrawObject> list2 = list_5.ToList();
		list2.Remove(lineTool_4);
		CollisionStatus collisionStatus = method_17(list_2, list_3, CurrentCanvas);
		if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.Intersection)
		{
			return true;
		}
		UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
		bool result = true;
		UnitPoint unitPoint_3 = default;
		for (int num = 0; num < list.Count; num++)
		{
			IDrawObject idrawObject_ = list[num];
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				IDrawObject idrawObject_2 = list2[num2];
				collisionStatus = IntersectionHelper.CheckIntersection(idrawObject_, idrawObject_2);
				if (collisionStatus.Intersection != CollisionStatus.IntersectionStatus.Intersection)
				{
					continue;
				}
				result = false;
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
				UnitPoint unitPoint2 = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
				double double_ = ConversionHelper.DegressToRadians(lineTool_3.LineParam.Angle);
				UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(unitPoint2, double_, CommonConstants.MMScan, bool_0: false);
				UnitPoint unitPoint_2 = unitPoint3 - unitPoint2;
				unitPoint += unitPoint_2;
				list_3.ForEach((CAMShapeTool camshapeTool_0) =>
				{
					camshapeTool_0.MoveShape(unitPoint_2);
					camshapeTool_0.UpdateMeasurementsAndLocation();
				});
				if (LineHelper.IsLinesOverlapping(lineTool_3.LineParam, lineTool_4.LineParam) != CommonEnums.LineOverLapType.NoOverlap)
				{
					num = -1;
					num2 = -1;
					result = true;
					continue;
				}
				ref UnitPoint reference = ref unitPoint_3;
				reference = new UnitPoint(0.0 - unitPoint.XWhole, 0.0 - unitPoint.YWhole);
				list_3.ForEach((CAMShapeTool camshapeTool_0) =>
				{
					camshapeTool_0.MoveShape(unitPoint_3);
					camshapeTool_0.UpdateMeasurementsAndLocation();
				});
				return false;
			}
		}
		unitPoint_1 = unitPoint;
		return result;
	}

	private CollisionStatus method_17(List<CAMShapeTool> list_2, List<CAMShapeTool> list_3, WPFCommonCanvas wpfcommonCanvas_1)
	{
		List<IDrawObject> list_4 = new List<IDrawObject>();
		List<IDrawObject> list_5 = new List<IDrawObject>();
		list_2.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_4.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		});
		list_3.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_5.AddRange(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		});
		for (int num = 0; num < list_2.Count; num++)
		{
			CAMShapeTool cAMShapeTool = list_2[num];
			for (int num2 = 0; num2 < list_3.Count; num2++)
			{
				CAMShapeTool cAMShapeTool2 = list_3[num2];
				UnitPoint centerOfGravityPoint = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint;
				if (!cAMShapeTool.IsIntersectWith(cAMShapeTool2))
				{
					continue;
				}
				if (!cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(centerOfGravityPoint) || !cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(centerOfGravityPoint))
				{
					List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
					List<IDrawObject> drawingObjects2 = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
					for (int num3 = 0; num3 < drawingObjects2.Count; num3++)
					{
						IDrawObject drawObject = drawingObjects2[num3];
						if (!drawObject.ShapeParam.IsGenerated)
						{
							UnitPoint[] points = drawObject.ShapeParam.Points;
							if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(points.First()) && !drawingObjects.Any((IDrawObject idrawObject_0) => method_18(idrawObject_0, points.First())))
							{
								return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
							}
							if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(points.Last()) && !drawingObjects.Any((IDrawObject idrawObject_0) => method_18(idrawObject_0, points.Last())))
							{
								return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
							}
						}
					}
					continue;
				}
				return new CollisionStatus(CollisionStatus.IntersectionStatus.Intersection);
			}
		}
		return new CollisionStatus(CollisionStatus.IntersectionStatus.NoIntersection);
	}

	private bool method_18(IDrawObject idrawObject_0, UnitPoint unitPoint_1)
	{
		double num = 0.001;
		return idrawObject_0.ObjectType switch
		{
			CommonEnums.eShape.Curve => ArcHelper.IsPointOnCurve(idrawObject_0.ShapeParam as CurveParameter, unitPoint_1, num), 
			CommonEnums.eShape.Line => LineHelper.IsFloatingPointInLine(idrawObject_0.ShapeParam as LineParameter, unitPoint_1, num), 
			CommonEnums.eShape.Arc => ArcHelper.IsPointOnArc(idrawObject_0.ShapeParam as ArcParameter, unitPoint_1, num), 
			_ => false, 
		};
	}

	private void method_19(List<CAMShapeTool> list_2)
	{
		List<LineTool> list_3 = new List<LineTool>();
		list_2.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			List<LineTool> collection = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line && method_11(idrawObject_0)).Cast<LineTool>().ToList();
			list_3.AddRange(collection);
		});
		list_3 = list_3.OrderByDescending((LineTool lineTool_3) => lineTool_3.LineParam.Length).ToList();
		list_3.ForEach((LineTool lineTool_3) =>
		{
			lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
		});
		List<IDrawObject> list = new List<IDrawObject>();
		int num;
		for (num = 0; num < list_3.Count; num++)
		{
			LineTool lineTool = list_3[num];
			List<LineTool> list_4 = list_3.Skip(num + 1).ToList();
			List<LineTool> list2 = method_20(lineTool, list_4);
			if (list2.Count == 0)
			{
				list.Add(lineTool);
				list_3.RemoveAt(num);
				num--;
			}
			else
			{
				list2.ForEach((LineTool lineTool_0) =>
				{
					list_4.Remove(lineTool_0);
				});
				List<LineTool> list3 = list2.ToList();
				List<LineTool> list4 = new List<LineTool>();
				list4.Add(lineTool);
				List<LineTool> list5 = list4;
				while (true)
				{
					bool flag = false;
					bool flag2 = false;
					List<LineTool> list6 = new List<LineTool>();
					List<LineTool> list7 = new List<LineTool>();
					for (int num2 = 0; num2 < list2.Count; num2++)
					{
						LineTool lineTool2 = list2[num2];
						list_4.Remove(lineTool2);
						List<LineTool> list8 = method_20(lineTool2, list_4);
						if (!flag2)
						{
							flag2 = list8.Count > 0;
						}
						if (!flag2)
						{
							continue;
						}
						list8.ForEach((LineTool lineTool_0) =>
						{
							list_4.Remove(lineTool_0);
						});
						list5.AddRange(list8);
						list7.AddRange(list8);
						for (int num3 = 0; num3 < list8.Count; num3++)
						{
							LineTool lineTool3 = list8[num3];
							list_4.Remove(lineTool3);
							List<LineTool> list9 = method_20(lineTool3, list_4);
							if (!flag)
							{
								flag = list9.Count > 0;
							}
							list3.AddRange(list9);
							list6.AddRange(list9);
						}
					}
					if (!flag)
					{
						break;
					}
					list2 = list6;
				}
				double num4 = list5.Sum((LineTool lineTool_3) => lineTool_3.LineParam.Length);
				double num5 = list3.Sum((LineTool lineTool_3) => lineTool_3.LineParam.Length);
				List<LineTool> list10;
				List<LineTool> list11;
				if (num5 > num4)
				{
					list10 = list3;
					list11 = list5;
				}
				else
				{
					list10 = list5;
					list11 = list3;
				}
				list10.ForEach((LineTool lineTool_0) =>
				{
					list_3.Remove(lineTool_0);
					lineTool_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
					CAMShapeTool cAMShapeTool = list_2.First((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0 == lineTool_0));
					List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
					int num6 = drawingObjects.IndexOf(lineTool_0);
					int index = ((num6 == 0) ? (drawingObjects.Count - 1) : (num6 - 1));
					int index2 = ((num6 != drawingObjects.Count - 1) ? (num6 + 1) : 0);
					IDrawObject drawObject = drawingObjects[index];
					if (drawObject.ShapeParam.IsGenerated && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
					{
						drawObject.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
					}
					IDrawObject drawObject2 = drawingObjects[index2];
					if (drawObject2.ShapeParam.IsGenerated && drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
					{
						drawObject2.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
					}
				});
				list11.ForEach((LineTool lineTool_0) =>
				{
					list_3.Remove(lineTool_0);
					lineTool_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
					CAMShapeTool cAMShapeTool = list_2.First((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0 == lineTool_0));
					List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
					int num6 = drawingObjects.IndexOf(lineTool_0);
					int index = ((num6 == 0) ? (drawingObjects.Count - 1) : (num6 - 1));
					int index2 = ((num6 != drawingObjects.Count - 1) ? (num6 + 1) : 0);
					IDrawObject drawObject = drawingObjects[index];
					if (drawObject.ShapeParam.IsGenerated && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
					{
						drawObject.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
					}
					IDrawObject drawObject2 = drawingObjects[index2];
					if (drawObject2.ShapeParam.IsGenerated && drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
					{
						drawObject2.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
					}
				});
				num--;
			}
		}
		method_21(list.Count.ToString());
	}

	public void ProcessCommoncutLinesByLengthForMoveLead(List<CAMShapeTool> list_2)
	{
		method_19(list_2);
	}

	private List<LineTool> method_20(LineTool lineTool_3, List<LineTool> list_2)
	{
		List<LineTool> list = new List<LineTool>();
		for (int i = 0; i < list_2.Count; i++)
		{
			LineTool lineTool = list_2[i];
			CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool_3.LineParam, lineTool.LineParam);
			if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
			{
				list.Add(lineTool);
			}
		}
		return list;
	}

	private void method_21(string string_0, string string_1 = "")
	{
	}

	private UnitPoint method_22(LineTool lineTool_3, LineTool lineTool_4)
	{
		UnitPoint endPoint = lineTool_4.LineParam.EndPoint;
		UnitPoint result = method_23(lineTool_3, endPoint, bool_3: false);
		if (!result.IsEmpty)
		{
			return result;
		}
		endPoint = lineTool_4.LineParam.StartPoint;
		result = method_23(lineTool_3, endPoint, bool_3: false);
		if (!result.IsEmpty)
		{
			return result;
		}
		endPoint = lineTool_3.LineParam.StartPoint;
		result = method_23(lineTool_4, endPoint, bool_3: true);
		if (!result.IsEmpty)
		{
			return result;
		}
		endPoint = lineTool_3.LineParam.EndPoint;
		return method_23(lineTool_4, endPoint, bool_3: true);
	}

	private UnitPoint method_23(LineTool lineTool_3, UnitPoint unitPoint_1, bool bool_3)
	{
		UnitPoint unitPoint = unitPoint_1;
		LineParameter lineParameter = new LineParameter(unitPoint, new UnitPoint(unitPoint.XWhole + 1.0, unitPoint.YWhole));
		if (lineTool_3.LineParam.Angle.Round() % 180.0 == 0.0)
		{
			lineParameter = new LineParameter(unitPoint, new UnitPoint(unitPoint.XWhole, unitPoint.YWhole + 1.0));
		}
		UnitPoint unitPoint_2 = UnitPoint.Empty;
		if (!LineHelper.LinesIntersect(lineParameter.StartPoint, lineParameter.EndPoint, lineTool_3.LineParam.StartPoint, lineTool_3.LineParam.EndPoint, ref unitPoint_2, bool_0: true, bool_1: false))
		{
			return UnitPoint.Empty;
		}
		if (bool_3)
		{
			return unitPoint - unitPoint_2;
		}
		return unitPoint_2 - unitPoint;
	}

	private UnitPoint method_24(LineTool lineTool_3, LineTool lineTool_4, List<CAMShapeTool> list_2)
	{
		method_15(list_2);
		List<List<LineTool>> list = list_2.Select((CAMShapeTool camshapeTool_3) => camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider).Cast<LineTool>().ToList()).ToList();
		List<List<LineTool>> list2 = list_2.Select((CAMShapeTool camshapeTool_3) => camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).Cast<LineTool>().ToList()).ToList();
		List<LineTool> list3 = new List<LineTool>();
		list.ForEach(list3.AddRange);
		List<LineTool> list4 = new List<LineTool>();
		list2.ForEach(list4.AddRange);
		UnitPoint unitPoint = (from unitPoint_1 in lineTool_3.LineParam.Points
			orderby unitPoint_1.XWhole, unitPoint_1.YWhole
			select unitPoint_1).First();
		UnitPoint unitPoint2 = (from unitPoint_1 in lineTool_4.LineParam.Points
			orderby unitPoint_1.XWhole, unitPoint_1.YWhole
			select unitPoint_1).First();
		return unitPoint - unitPoint2;
	}

	private void method_25(List<CAMShapeTool> list_2)
	{
		List<LineTool> list_3 = new List<LineTool>();
		list_2.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			List<LineTool> collection = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line).Cast<LineTool>().ToList();
			list_3.AddRange(collection);
		});
		list_3 = list_3.OrderByDescending((LineTool lineTool_3) => lineTool_3.LineParam.Length).ToList();
		list_3.ForEach((LineTool lineTool_3) =>
		{
			lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
		});
		for (int num = 0; num < list_3.Count; num++)
		{
			LineTool lineTool = list_3[num];
			List<LineTool> list = new List<LineTool>();
			List<LineTool> list2 = new List<LineTool>();
			for (int num2 = num + 1; num2 < list_3.Count; num2++)
			{
				LineTool lineTool2 = list_3[num2];
				CommonEnums.LineOverLapType lineOverLapType = LineHelper.IsLinesOverlapping(lineTool.LineParam, lineTool2.LineParam);
				if (lineOverLapType != CommonEnums.LineOverLapType.NoOverlap)
				{
					if (!list.Contains(lineTool))
					{
						list.Add(lineTool);
					}
					if (!list2.Contains(lineTool2))
					{
						list2.Add(lineTool2);
					}
				}
			}
			if (list.Count <= 0 || list2.Count <= 0)
			{
				continue;
			}
			list.ForEach((LineTool lineTool_0) =>
			{
				list_3.Remove(lineTool_0);
			});
			list2.ForEach((LineTool lineTool_0) =>
			{
				list_3.Remove(lineTool_0);
			});
			num--;
			list.ForEach((LineTool lineTool_3) =>
			{
				lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
			});
			list2.ForEach((LineTool lineTool_0) =>
			{
				lineTool_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
				CAMShapeTool cAMShapeTool = list_2.First((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0 == lineTool_0));
				List<IDrawObject> drawingObjects = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
				int num3 = drawingObjects.IndexOf(lineTool_0);
				int index = ((num3 == 0) ? (drawingObjects.Count - 1) : (num3 - 1));
				int index2 = ((num3 != drawingObjects.Count - 1) ? (num3 + 1) : 0);
				IDrawObject drawObject = drawingObjects[index];
				if (drawObject.ShapeParam.IsGenerated)
				{
					drawObject.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
				}
				IDrawObject drawObject2 = drawingObjects[index2];
				if (drawObject2.ShapeParam.IsGenerated)
				{
					drawObject2.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
				}
			});
		}
	}

	private void method_26(CAMShapeTool camshapeTool_3)
	{
		List<IDrawObject> source = camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
		List<IDrawObject> list = source.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider).ToList();
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
		});
		List<IDrawObject> list2 = source.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList();
		list2.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
		});
	}

	public void PrepeareShapeForToolPathGeneration(List<CAMShapeTool> list_2)
	{
		List<CAMShapeTool> list = list_2.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list[i];
			if (cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
			{
				int int_0 = cAMShapeTool.CommoncutGroupId;
				List<CAMShapeTool> list2 = list.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CommoncutGroupId == int_0).ToList();
				list = list.Except(list2).ToList();
				method_19(list2);
			}
		}
	}

	public void ExplodeSelectedCommoncutShapes()
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		List<CAMShapeTool> list = wPFCamCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsSelected).Cast<CAMShapeTool>().ToList();
		if (list.Count == 0)
		{
			DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			return;
		}
		list = list.Where((CAMShapeTool camshapeTool_3) => camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId).ToList();
		if (list != null && list.Count != 0)
		{
			MessageBoxResult dialogResult = DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("COMMONCUT_EXPLODE_CONFIRMATION_MESSAGE"), CommonFunction.GetUIMessage("COMMONCUT_EXPLODE"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dialogResult != MessageBoxResult.Yes)
			{
				return;
			}
			CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			List<int> list2 = list.Select((CAMShapeTool camshapeTool_3) => camshapeTool_3.CommoncutGroupId).Distinct().ToList();
			using (List<int>.Enumerator enumerator = list2.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Func<CAMShapeTool, bool> func = null;
					int int_0 = enumerator.Current;
					List<CAMShapeTool> source = list;
					func = (CAMShapeTool camshapeTool_0) => camshapeTool_0.CommoncutGroupId == int_0;
					List<CAMShapeTool> list3 = source.Where(func).ToList();
					foreach (CAMShapeTool item in list3)
					{
						UnitPoint unitPoint = new UnitPoint(0.0, 0.0);
						List<IDrawObject> ienumerable_ = item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList();
						List<IDrawObject> ienumerable_2 = item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider).ToList();
						int commoncutGroupId = item.CommoncutGroupId;
						CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoCommonCut(unitPoint, new List<IDrawObject> { item }, ienumerable_2, ienumerable_, commoncutGroupId, CommonConstants.DefaultCommonCutGroupId));
						wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(item);
						item.CommoncutGroupId = CommonConstants.DefaultCommonCutGroupId;
						item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider || idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList().ForEach((IDrawObject idrawObject_0) =>
						{
							idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
						});
						List<IDrawObject> list4 = item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.CloneWithSameId();
						GeneratedCurveAddRemoveHelper.AddGeneratedCurves(item, CurrentCanvas.ConfigurationSettings.CuttingOffset);
						CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoShapeModify(item.UniqueID, item.CAMShapeParam.ClosedShapeOuterLayer.Id, list4));
					}
				}
			}
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			wPFCamCanvas.DataModel.RemoveSelectedObjects();
		}
		else
		{
			DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("SHAPES_ARE_ALREADY_EXPLODED"), CommonFunction.GetUIMessage("Explode"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			wPFCamCanvas.DataModel.RemoveSelectedObjects();
		}
	}

	public void GenerateLead()
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		List<CAMShapeTool> list = wPFCamCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsSelected).Cast<CAMShapeTool>().ToList();
		if (list.Count == 0)
		{
			DialogHelper.ShowMessage(ParentWindow, CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			return;
		}
		list = list.Where((CAMShapeTool camshapeTool_3) => camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId).ToList();
		method_19(list);
		Func<bool> func = null;
		for (int num = 0; num < list.Count; num++)
		{
			CAMShapeTool cAMShapeTool = list[num];
			LeadPointValidityInput leadPointValidityInput_ = LeadPointValidityInput.EnableValidationConditions();
			Configuration configurationSettings = wPFCamCanvas.ConfigurationSettings;
			NewLeadPointInput newLeadPointInput = new NewLeadPointInput(null, cAMShapeTool, new List<CAMShapeTool>(), leadPointValidityInput_, func, configurationSettings);
			List<LeadPoint> list2 = new List<LeadPoint>();
			CAMShapeParameter cAMShapeParam = cAMShapeTool.CAMShapeParam;
			if (cAMShapeParam.MarkingShapes != null && cAMShapeParam.MarkingShapes.Count > 0)
			{
				foreach (CloseShapeTool markingShape in cAMShapeParam.MarkingShapes)
				{
					NewLeadPointInput newLeadPointInput_ = new NewLeadPointInput(markingShape, newLeadPointInput.TargetCamShape, newLeadPointInput.NestedShapes, newLeadPointInput.Validity, newLeadPointInput.WarnIntersectionAction, newLeadPointInput.Configuration);
					LeadPoint leadPoint = LeadPointFactory.smethod_0(newLeadPointInput_);
					if (leadPoint != null)
					{
						list2.Add(leadPoint);
					}
				}
			}
			if (cAMShapeParam.ClosedShapeInnerObjects != null && cAMShapeParam.ClosedShapeInnerObjects.Count > 0)
			{
				List<CloseShapeTool> innerCloseShapesInCuttingOrder = CuttingOrderHelper.GetInnerCloseShapesInCuttingOrder(cAMShapeParam.ClosedShapeInnerObjects, newLeadPointInput.Configuration);
				cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects = innerCloseShapesInCuttingOrder;
				for (int num2 = 0; num2 < innerCloseShapesInCuttingOrder.Count; num2++)
				{
					CloseShapeTool targetShape = innerCloseShapesInCuttingOrder[num2];
					newLeadPointInput.TargetShape = targetShape;
					LeadPoint leadPoint2 = LeadPointFactory.smethod_6(newLeadPointInput);
					if (leadPoint2 != null)
					{
						list2.Add(leadPoint2);
					}
				}
			}
			if (cAMShapeParam.OpenShapes != null && cAMShapeParam.OpenShapes.Count > 0)
			{
				foreach (CloseShapeTool openShape in cAMShapeParam.OpenShapes)
				{
					NewLeadPointInput newLeadPointInput_2 = new NewLeadPointInput(openShape, newLeadPointInput.TargetCamShape, newLeadPointInput.NestedShapes, newLeadPointInput.Validity, newLeadPointInput.WarnIntersectionAction, newLeadPointInput.Configuration);
					LeadPoint leadPoint3 = LeadPointFactory.smethod_3(newLeadPointInput_2);
					if (leadPoint3 != null)
					{
						list2.Add(leadPoint3);
					}
				}
			}
			newLeadPointInput.TargetShape = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
			LeadPoint leadPoint4 = LeadPointFactory.smethod_25(newLeadPointInput);
			if (leadPoint4 != null)
			{
				list2.Add(leadPoint4);
			}
			wPFCamCanvas.ToolPath.AddRange(list2);
		}
		wPFCamCanvas.DataModel.RemoveSelectedObjects();
	}

	private List<CloseShapeTool> method_27(List<IDrawObject> list_2)
	{
		List<IDrawObject> list = list_2.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).ToList();
		if (list.Count == 0)
		{
			CloseShapeTool item = CloseShapeTool.CreateCloseShapeFromShapes(list_2.ToList());
			List<CloseShapeTool> list2 = new List<CloseShapeTool>();
			list2.Add(item);
			return list2;
		}
		List<IDrawObject> list3 = list_2.ToList();
		for (int num = 0; num < list.Count; num++)
		{
			int num2 = list3.IndexOf(list[num]);
			List<IDrawObject> list4 = list3.Skip(num2 + 1).ToList();
			list4.AddRange(list3.Take(num2).ToList());
			list3 = list4;
		}
		list_2 = list3;
		if (list_2.Count == 0)
		{
			return new List<CloseShapeTool>();
		}
		if (list_2.Count == 1)
		{
			CloseShapeTool item2 = CloseShapeTool.CreateCloseShapeFromShapes(list_2.ToList());
			List<CloseShapeTool> list5 = new List<CloseShapeTool>();
			list5.Add(item2);
			return list5;
		}
		List<CloseShapeTool> list6 = new List<CloseShapeTool>();
		List<IDrawObject> list7 = new List<IDrawObject>();
		double meetTolerance = CommonConstants.MeetTolerance;
		for (int num3 = 0; num3 < list_2.Count - 1; num3++)
		{
			IDrawObject drawObject = list_2[num3];
			IDrawObject drawObject2 = list_2[num3 + 1];
			list7.Add(drawObject);
			List<UnitPoint> source = drawObject.ShapeParam.Points.ToList();
			List<UnitPoint> source2 = drawObject2.ShapeParam.Points.ToList();
			if (!source.First().EqualsInPrecision(source2.First(), meetTolerance) && !source.First().EqualsInPrecision(source2.Last(), meetTolerance) && !source.Last().EqualsInPrecision(source2.First(), meetTolerance) && !source.Last().EqualsInPrecision(source2.Last(), meetTolerance))
			{
				CloseShapeTool item3 = CloseShapeTool.CreateCloseShapeFromShapes(list7.ToList());
				list6.Add(item3);
				list7.Clear();
				if (num3 + 1 == list_2.Count - 1)
				{
					list7.Add(drawObject2);
					CloseShapeTool item4 = CloseShapeTool.CreateCloseShapeFromShapes(list7.ToList());
					list6.Add(item4);
					list7.Clear();
					break;
				}
			}
			else if (num3 + 1 == list_2.Count - 1)
			{
				list7.Add(drawObject2);
				CloseShapeTool item5 = CloseShapeTool.CreateCloseShapeFromShapes(list7.ToList());
				list6.Add(item5);
				list7.Clear();
				break;
			}
		}
		return list6;
	}

	public static void UpdateCommonCutGroupID(List<CAMShapeTool> list_2)
	{
		List<int> list = (from int_0 in list_2.Select((CAMShapeTool camshapeTool_3) => camshapeTool_3.CommoncutGroupId).Distinct()
			where int_0 != CommonConstants.DefaultCommonCutGroupId
			select int_0).ToList();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int num = 0; num < list.Count; num++)
		{
			dictionary.Add(list[num], ApplicationExtensions.GetNextBaseIndex());
		}
		for (int num2 = 0; num2 < list_2.Count; num2++)
		{
			if (list_2[num2].CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
			{
				list_2[num2].CommoncutGroupId = dictionary[list_2[num2].CommoncutGroupId];
			}
		}
	}

	public static List<CAMShapeTool> FindCommonCutShapes(List<CAMShapeTool> list_2, int int_0)
	{
		if (int_0 <= CommonConstants.DefaultCommonCutGroupId)
		{
			return new List<CAMShapeTool>();
		}
		return list_2.Where((CAMShapeTool camshapeTool_0) => camshapeTool_0.CommoncutGroupId == int_0).ToList();
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.CommonCutGuide;
	}

	[CompilerGenerated]
	private static bool smethod_1(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.CommonCutGuide;
	}

	[CompilerGenerated]
	private static bool smethod_2(CAMShapeTool camshapeTool_3)
	{
		return BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut(camshapeTool_3);
	}

	[CompilerGenerated]
	private static bool smethod_3(CAMShapeTool camshapeTool_3)
	{
		return BevelShapeHelper.HasAnyBevelCloseShapeForCommonCut(camshapeTool_3);
	}

	[CompilerGenerated]
	private bool method_28(CAMShapeTool camshapeTool_3)
	{
		return camshapeTool_3 != camshapeTool_0;
	}

	[CompilerGenerated]
	private static List<IDrawObject> smethod_4(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects;
	}

	[CompilerGenerated]
	private static List<IDrawObject> smethod_5(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects;
	}

	[CompilerGenerated]
	private static void smethod_6(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static void smethod_7(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static void smethod_8(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static void smethod_9(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static double smethod_10(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_11(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_12(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_13(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_14(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_15(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_16(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_17(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_18(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_19(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_20(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_21(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_22(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_23(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_24(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_25(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_26(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_27(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_28(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_29(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole.RoundToThreePrecision();
	}

	[CompilerGenerated]
	private static double smethod_30(LineTool lineTool_3)
	{
		return lineTool_3.LineParam.Length;
	}

	[CompilerGenerated]
	private static double smethod_31(LineTool lineTool_3)
	{
		return lineTool_3.LineParam.Length;
	}

	[CompilerGenerated]
	private static void smethod_32(LineTool lineTool_3)
	{
		lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static void smethod_33(LineTool lineTool_3)
	{
		lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static void smethod_34(LineTool lineTool_3)
	{
		lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static void smethod_35(LineTool lineTool_3)
	{
		lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static double smethod_36(LineTool lineTool_3)
	{
		return lineTool_3.LineParam.Length;
	}

	[CompilerGenerated]
	private static void smethod_37(LineTool lineTool_3)
	{
		lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static double smethod_38(LineTool lineTool_3)
	{
		return lineTool_3.LineParam.Length;
	}

	[CompilerGenerated]
	private static double smethod_39(LineTool lineTool_3)
	{
		return lineTool_3.LineParam.Length;
	}

	[CompilerGenerated]
	private static List<LineTool> smethod_40(CAMShapeTool camshapeTool_3)
	{
		return camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider).Cast<LineTool>().ToList();
	}

	[CompilerGenerated]
	private static List<LineTool> smethod_41(CAMShapeTool camshapeTool_3)
	{
		return camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore).Cast<LineTool>().ToList();
	}

	[CompilerGenerated]
	private static double smethod_42(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_43(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static double smethod_44(UnitPoint unitPoint_1)
	{
		return unitPoint_1.XWhole;
	}

	[CompilerGenerated]
	private static double smethod_45(UnitPoint unitPoint_1)
	{
		return unitPoint_1.YWhole;
	}

	[CompilerGenerated]
	private static bool smethod_46(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static bool smethod_47(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static double smethod_48(LineTool lineTool_3)
	{
		return lineTool_3.LineParam.Length;
	}

	[CompilerGenerated]
	private static void smethod_49(LineTool lineTool_3)
	{
		lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static void smethod_50(LineTool lineTool_3)
	{
		lineTool_3.OperationMode.Mode = CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static bool smethod_51(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static void smethod_52(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static bool smethod_53(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static void smethod_54(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.MicroJoint;
	}

	[CompilerGenerated]
	private static bool smethod_55(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsSelected;
	}

	[CompilerGenerated]
	private static bool smethod_56(CAMShapeTool camshapeTool_3)
	{
		return camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static int smethod_57(CAMShapeTool camshapeTool_3)
	{
		return camshapeTool_3.CommoncutGroupId;
	}

	[CompilerGenerated]
	private static bool smethod_58(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static bool smethod_59(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider;
	}

	[CompilerGenerated]
	private static void smethod_60(IDrawObject idrawObject_0)
	{
		idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
	}

	[CompilerGenerated]
	private static bool smethod_61(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider)
		{
			return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_62(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsSelected;
	}

	[CompilerGenerated]
	private static bool smethod_63(CAMShapeTool camshapeTool_3)
	{
		return camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static bool smethod_64(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.CommoncutIgnore;
	}

	[CompilerGenerated]
	private static int smethod_65(CAMShapeTool camshapeTool_3)
	{
		return camshapeTool_3.CommoncutGroupId;
	}

	[CompilerGenerated]
	private static bool smethod_66(int int_0)
	{
		return int_0 != CommonConstants.DefaultCommonCutGroupId;
	}
}
