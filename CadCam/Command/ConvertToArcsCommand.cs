using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.Directx2D;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class ConvertToArcsCommand : BaseCommand
{
	public delegate void DelUpdateCount(string string_0);

	public delegate void DelAssignContourNodes(int int_0, int int_1);

	[CompilerGenerated]
	private sealed class Class934
	{
		public List<IDrawObject> list_0;

		public ConvertToArcsCommand convertToArcsCommand_0;

		public void method_0()
		{
			convertToArcsCommand_0.method_4(list_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class935
	{
		public int int_0;

		public WPFCadCanvas cadCanvas;

		public int int_1;

		public int int_2;

		public ConvertToArcsCommand convertToArcsCommand_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			cadCanvas.DataModel.DeleteObject(idrawObject_0);
		}

		public void method_1()
		{
			DialogHelper.ShowMessage(convertToArcsCommand_0.ParentWindow, string.Format(CommonFunction.GetUIMessage("NODES_REDUCED_FROM_TO"), int_0, convertToArcsCommand_0.int_1) + Environment.NewLine + Environment.NewLine + string.Format("{0}{1}", CommonFunction.GetUIMessage("NUMBER_OF_ARCS"), int_1) + Environment.NewLine + string.Format("{0}{1}", CommonFunction.GetUIMessage("NUMBER_OF_LINES"), int_2), CommonFunction.GetUIMessage("CONVERT_TO_ARCS"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
		}
	}

	[CompilerGenerated]
	private sealed class Class936
	{
		private sealed class Class937
		{
			public Class936 class936_0;

			public IDrawObject idrawObject_0;

			public bool method_0(PointOfShape pointOfShape_0)
			{
				return pointOfShape_0.DrawObject.Id == idrawObject_0.Id;
			}
		}

		public double double_0;

		public List<List<IDrawObject>> list_0;

		public List<PointOfShape> list_1;

		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			if (idrawObject_0.IsCloseShape)
			{
				list_0.Add(new List<IDrawObject> { idrawObject_0 });
			}
			else if (idrawObject_0.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(idrawObject_0.ShapeParam.Points[0], idrawObject_0.ShapeParam.Points[1]) != 0.0)
			{
				smethod_0(list_1, idrawObject_0.Clone());
			}
		}

		public bool method_1(PointOfShape pointOfShape_0)
		{
			if (pointOfShape_0.PointOfObject.IsConnected(unitPoint_0, double_0) && pointOfShape_0.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
			{
				return pointOfShape_0.WhichPoint == CommonEnums.eShapePoints.End;
			}
			return false;
		}

		public bool method_2(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.PointOfObject.IsConnected(unitPoint_0, double_0);
		}

		public void method_3(IDrawObject idrawObject_0)
		{
			list_1.RemoveAll((PointOfShape pointOfShape_0) => pointOfShape_0.DrawObject.Id == idrawObject_0.Id);
		}
	}

	[CompilerGenerated]
	private sealed class Class938
	{
		public Class936 class936_0;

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
	private sealed class Class939
	{
		public Class936 class936_0;

		public IDrawObject idrawObject_0;

		public bool method_0(PointOfShape pointOfShape_0)
		{
			return pointOfShape_0.DrawObject == idrawObject_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class940
	{
		public double double_0;

		public bool method_0(List<IDrawObject> list_0)
		{
			if (list_0.Count == 1 && list_0[0].ObjectType == CommonEnums.eShape.Line)
			{
				return (list_0[0].ShapeParam as LineParameter).Length - double_0 <= 0.0;
			}
			return false;
		}
	}

	private Avalonia.Controls.Window window_0;

	public DelUpdateCount UpdateContourAndNodeCount;

	public DelAssignContourNodes HandleAssignContourNodes;

	private NestingTaskContext nestingTaskContext_0;

	private IBusyIndicator busyIndicator_0;

	private int int_0;

	private int int_1;

	private List<List<IDrawObject>> list_0 = new List<List<IDrawObject>>();

	[CompilerGenerated]
	private NestingTaskContext nestingTaskContext_1;

	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_0;

	[CompilerGenerated]
	private static Action<IDrawObject> action_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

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

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_7;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_8;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_1;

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

	public NestingTaskContext CorrectContourTaskContext
	{
		[CompilerGenerated]
		get
		{
			return nestingTaskContext_1;
		}
		[CompilerGenerated]
		set
		{
			nestingTaskContext_1 = value;
		}
	}

	public double Tolerance
	{
		[CompilerGenerated]
		get
		{
			return double_0;
		}
		[CompilerGenerated]
		set
		{
			double_0 = value;
		}
	}

	public int ContourCount => int_0;

	public int NodesCount => int_1;

	public ConvertToArcsCommand(IBusyIndicator busyIndicator_1)
	{
		busyIndicator_0 = busyIndicator_1;
		Tolerance = 0.1;
	}

	public override void Execute()
	{
		if (!CanExecute())
		{
			return;
		}
		if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			busyIndicator_0.IsBusy = true;
			CorrectContourTaskContext.ReportProgress(0.0, null, null);
			if (CurrentCanvas.DataModel.SelectedCount == 0)
			{
				CorrectContourTaskContext.StartNestingTask(() =>
				{
					method_4();
				});
				return;
			}
			List<IDrawObject> list_0 = CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension, CommonEnums.eShape.Image).ToList();
			if (!list_0.IsNullOrEmpty())
			{
				CorrectContourTaskContext.StartNestingTask(() =>
				{
					method_4(list_0);
				});
			}
		}
		else
		{
			busyIndicator_0.IsBusy = true;
			CorrectContourTaskContext.ReportProgress(0.0, null, null);
			CorrectContourTaskContext.StartNestingTask(() =>
			{
				ConvertToArcs();
			});
			CurrentCanvas.SetCommand(new NoneCommand());
			ShowCommandStatus(CommandEnums.CommandStatusExtended.None);
		}
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string string_2 = "Convert To Arcs";
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.OperationFailed:
			string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
			break;
		case CommandEnums.CommandStatusExtended.Step1:
			string_ = CurrentCanvas.GetStatusBarMessage("INPUT_TOLERANCE_VALUE_CLICK_APPLY");
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			string_ = CurrentCanvas.GetStatusBarMessage("INPUT_TOLERANCE_VALUE_CLICK_APPLY");
			break;
		}
		CurrentCanvas.SetStatusBarMessage(string_2, string_);
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas is WPFCadCanvas)
		{
			return CurrentCanvas.DataModel.SelectedCount > 0;
		}
		return false;
	}

	private void method_0()
	{
		if (CorrectContourTaskContext.CancellationToken.IsCancellationRequested)
		{
			CorrectContourTaskContext.CancellationToken.ThrowIfCancellationRequested();
		}
	}

	private void ConvertToArcs()
	{
		int int_0 = this.int_1;
		WPFCadCanvas cadCanvas = CurrentCanvas as WPFCadCanvas;
		List<IDrawObject> list = cadCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension, CommonEnums.eShape.Image).ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		cadCanvas.DataModel.RemoveSelectedObjects();
		List<IDrawObject> list2 = new List<IDrawObject>();
		cadCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Circle);
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			cadCanvas.DataModel.DeleteObject(idrawObject_0);
		});
		List<List<IDrawObject>> list3 = method_3(list, CurrentCanvas.ConfigurationSettings.ToleranceValue, bool_3: true, bool_4: true);
		if (list3.Count == 0)
		{
			return;
		}
		foreach (List<IDrawObject> item in list3)
		{
			item.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.IsSelected = false;
			});
			List<IDrawObject> list4 = method_2(item, Tolerance);
			if (list4.Count == 0)
			{
				list2.AddRange(item);
				continue;
			}
			list4.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.IsSelected = false;
			});
			list2.AddRange(list4);
			cadCanvas.DataModel.AddObjects(cadCanvas.DataModel.ActiveLayer, list4);
		}
		cadCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		method_4(list2);
		int int_1 = Enumerable.Count(list2, (IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Arc);
		int int_2 = Enumerable.Count(list2, (IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Line);
		List<PolyLineTool> list5 = list2.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine).Cast<PolyLineTool>().ToList();
		if (list5 != null && list5.Count > 0)
		{
			foreach (PolyLineTool item2 in list5)
			{
				List<LineTool> list6 = PolylineHelper.DividePolyLineToLines(item2);
				if (list6 != null && list6.Count != 0)
				{
					int_2 += list6.Count;
				}
			}
		}
		CurrentCanvas.DoInvalidate();
		CurrentCanvas.Dispatcher.EnsureUIThread(() =>
		{
			DialogHelper.ShowMessage(ParentWindow, string.Format(CommonFunction.GetUIMessage("NODES_REDUCED_FROM_TO"), int_0, this.int_1) + Environment.NewLine + Environment.NewLine + string.Format("{0}{1}", CommonFunction.GetUIMessage("NUMBER_OF_ARCS"), int_1) + Environment.NewLine + string.Format("{0}{1}", CommonFunction.GetUIMessage("NUMBER_OF_LINES"), int_2), CommonFunction.GetUIMessage("CONVERT_TO_ARCS"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
		});
	}

	private List<IDrawObject> method_1(IDrawObject idrawObject_0, double double_1)
	{
		List<UnitPoint> list;
		switch (idrawObject_0.ObjectType)
		{
		default:
			list = new List<UnitPoint>();
			break;
		case CommonEnums.eShape.Ellipse:
		case CommonEnums.eShape.PolyLine:
		case CommonEnums.eShape.Spline:
			list = idrawObject_0.GetPolylinePoints(isAllPoints: true).ToList();
			break;
		}
		List<UnitPoint> list2 = DouglasPeucker.DouglasPeuckerReduction(list, double_1);
		return Class202.smethod_1(list2);
	}

	private List<IDrawObject> method_2(List<IDrawObject> list_1, double double_1)
	{
		List<UnitPoint> list = new List<UnitPoint>();
		for (int i = 0; i < list_1.Count; i++)
		{
			IDrawObject drawObject = list_1[i];
			List<UnitPoint> list2 = drawObject.GetPolylinePoints(isAllPoints: true).ToList();
			if (i != 0 && i != list_1.Count - 1)
			{
				list2.RemoveAt(list2.Count - 1);
				list.AddRange(list2);
			}
			else
			{
				list.AddRange(list2);
			}
		}
		List<UnitPoint> list3 = DouglasPeucker.DouglasPeuckerReduction(list, double_1);
		if (double_1 > 0.0)
		{
			return Class202.smethod_1(list3);
		}
		List<IDrawObject> list4 = new List<IDrawObject>();
		for (int j = 0; j < list3.Count - 1; j++)
		{
			list4.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list3[j], list3[j + 1], isGenerated: false)));
		}
		return list4;
	}

	private List<List<IDrawObject>> method_3(List<IDrawObject> list_1, double double_1, bool bool_3, bool bool_4)
	{
		double double_2 = CommonConstants.ConnectionTolerance;
		list_1 = list_1.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.Dimension).ToList();
		list_1 = list_1.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.Insert).ToList();
		list_1 = list_1.Where((IDrawObject drawObject3) => drawObject3.ObjectType != CommonEnums.eShape.MText).ToList();
		for (int num = 0; num < list_1.Count; num++)
		{
			IDrawObject drawObject = list_1[num];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Point:
				list_1[num] = (drawObject as PointTool).GetIDrawForCAM();
				break;
			case CommonEnums.eShape.Arc3:
			{
				Arc3Tool arc3Tool = drawObject as Arc3Tool;
				list_1[num] = CurveTool.GetCurve(arc3Tool.Arc3Param.GetCurveParameter());
				break;
			}
			case CommonEnums.eShape.Arc:
				list_1[num] = ArcHelper.ConvertArcToCurve(drawObject as ArcTool);
				break;
			}
		}
		if (!bool_3)
		{
			list_1 = list_1.Where((IDrawObject drawObject3) => drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.Marking).ToList();
		}
		if (!bool_4)
		{
			list_1 = list_1.Where((IDrawObject drawObject3) => drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape).ToList();
		}
		List<List<IDrawObject>> list_2 = new List<List<IDrawObject>>();
		if (list_1.Count == 0)
		{
			return list_2;
		}
		List<PointOfShape> list_3 = new List<PointOfShape>();
		list_1.ForEach((IDrawObject drawObject3) =>
		{
			if (drawObject3.IsCloseShape)
			{
				list_2.Add(new List<IDrawObject> { drawObject3 });
			}
			else if (drawObject3.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(drawObject3.ShapeParam.Points[0], drawObject3.ShapeParam.Points[1]) != 0.0)
			{
				smethod_0(list_3, drawObject3.Clone());
			}
		});
		IDrawObject drawObject2 = null;
		UnitPoint unitPoint_0 = UnitPoint.Empty;
		CommonEnums.eShapePoints eShapePoints = CommonEnums.eShapePoints.Start;
		List<IDrawObject> list = null;
		bool flag = true;
		while (list_3.Count > 0)
		{
			if (drawObject2 == null)
			{
				flag = true;
				int num2 = -1;
				while (num2 < list_3.Count - 1)
				{
					num2++;
					if (list_3[num2].DrawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
					{
						break;
					}
				}
				drawObject2 = list_3[num2].DrawObject;
				unitPoint_0 = list_3[num2].PointOfObject;
				eShapePoints = list_3[num2].WhichPoint;
				list_3.RemoveAt(num2);
				List<IDrawObject> list2 = new List<IDrawObject>();
				list2.Add(drawObject2);
				list = list2;
			}
			int num3 = list_3.FindIndex((PointOfShape pointOfShape_0) => pointOfShape_0.PointOfObject.IsConnected(unitPoint_0, double_2) && pointOfShape_0.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop && pointOfShape_0.WhichPoint == CommonEnums.eShapePoints.End);
			int num4 = num3;
			if (num4 == -1)
			{
				num4 = list_3.FindIndex((PointOfShape pointOfShape_0) => pointOfShape_0.PointOfObject.IsConnected(unitPoint_0, double_2));
			}
			if (num4 == -1)
			{
				List<ShapeHelper.VertexConnection2> points = new List<ShapeHelper.VertexConnection2>();
				for (int num5 = 0; num5 < list_3.Count; num5++)
				{
					PointOfShape pointOfShape = list_3[num5];
					double double_3 = double.NaN;
					if (pointOfShape.PointOfObject.IsConnected(unitPoint_0, double_1, ref double_3))
					{
						points.Add(new ShapeHelper.VertexConnection2
						{
							Index = num5,
							Distance = double_3
						});
					}
				}
				ShapeHelper.VertexConnection2 vertexConnection = points.FirstOrDefault((ShapeHelper.VertexConnection2 vertexConnection2_0) => vertexConnection2_0.Distance == points.Min((ShapeHelper.VertexConnection2 vertexConnection2) => vertexConnection2.Distance));
				if (vertexConnection != null)
				{
					num4 = vertexConnection.Index;
				}
			}
			if (num4 != -1)
			{
				_ = list_3[num4];
				IDrawObject idrawObject_0 = list_3[num4].DrawObject;
				if (eShapePoints == list_3[num4].WhichPoint)
				{
					idrawObject_0.ShapeParam.ChangeParameterOrder();
				}
				list_3.RemoveAt(num4);
				if (list_3.Count == 0)
				{
					break;
				}
				int num6 = list_3.FindIndex((PointOfShape pointOfShape_0) => pointOfShape_0.DrawObject == idrawObject_0);
				if (num6 < 0)
				{
					if (list.Count > 0)
					{
						list_2.Add(list.ToList());
					}
					drawObject2 = null;
					list = null;
				}
				else
				{
					list.Insert(0, idrawObject_0);
					PointOfShape pointOfShape2 = list_3[num6];
					drawObject2 = pointOfShape2.DrawObject;
					unitPoint_0 = pointOfShape2.PointOfObject;
					list_3.Remove(pointOfShape2);
				}
				continue;
			}
			flag = false;
			list_2.Add(list.ToList());
			list.ForEach((IDrawObject drawObject3) =>
			{
				list_3.RemoveAll((PointOfShape pointOfShape_0) => pointOfShape_0.DrawObject.Id == drawObject3.Id);
			});
			list = null;
			drawObject2 = null;
		}
		if (flag && list != null && list.Count > 0)
		{
			list_2.Add(list);
		}
		return list_2;
	}

	private static void smethod_0(List<PointOfShape> list_1, IDrawObject idrawObject_0)
	{
		PointOfShape pointOfShape = new PointOfShape();
		pointOfShape.DrawObject = idrawObject_0;
		pointOfShape.PointOfObject = ShapeHelper.GetStartPoint(idrawObject_0);
		pointOfShape.WhichPoint = CommonEnums.eShapePoints.Start;
		PointOfShape item = pointOfShape;
		list_1.Add(item);
		PointOfShape pointOfShape2 = new PointOfShape();
		pointOfShape2.DrawObject = idrawObject_0;
		pointOfShape2.PointOfObject = ShapeHelper.GetEndPoint(idrawObject_0);
		pointOfShape2.WhichPoint = CommonEnums.eShapePoints.End;
		PointOfShape item2 = pointOfShape2;
		list_1.Add(item2);
	}

	public void CalculateContoursAndNodes()
	{
		if (CurrentCanvas.DataModel.SelectedCount == 0)
		{
			method_4();
		}
		else
		{
			method_4(CurrentCanvas.DataModel.SelectedObjects.ToList());
		}
	}

	private void method_4(List<IDrawObject> list_1 = null)
	{
		List<IDrawObject> list = ((list_1 != null) ? list_1 : CurrentCanvas.DataModel.DrawingObjects.ToList());
		if (list.Count != 0)
		{
			List<IDrawObject> list2 = list.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool || idrawObject_0.ObjectType == CommonEnums.eShape.MText).ToList();
			list2.ForEach(CurrentCanvas.DataModel.RemoveFromSelectedObjectList);
			list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool);
			List<List<IDrawObject>> list3 = smethod_1(list.ToList(), CorrectContourTaskContext);
			int_0 = list3.Count;
			int_1 = smethod_2(list);
			_ = $"Contour = {ContourCount},  Nodes = {NodesCount}";
			list_0 = list3;
			if (HandleAssignContourNodes != null)
			{
				HandleAssignContourNodes(ContourCount, NodesCount);
			}
		}
	}

	private static List<List<IDrawObject>> smethod_1(List<IDrawObject> list_1, NestingTaskContext nestingTaskContext_2)
	{
		double double_ = 0.1 * CommonConstants.MMScan;
		return smethod_3(list_1, double_, nestingTaskContext_2);
	}

	private static int smethod_2(List<IDrawObject> list_1)
	{
		int num = 0;
		foreach (IDrawObject item in list_1)
		{
			switch (item.ObjectType)
			{
			case CommonEnums.eShape.Spline:
				num += (item as SplineTool).SplineParam.ControlPoints.Count;
				break;
			case CommonEnums.eShape.Line:
			case CommonEnums.eShape.Arc:
			case CommonEnums.eShape.Curve:
				num++;
				break;
			case CommonEnums.eShape.Rectangle:
				num += 4;
				break;
			default:
				num += item.ShapeParam.Points.Length - 1;
				break;
			case CommonEnums.eShape.PolyLine:
				num += (item as PolyLineTool).PolyLineParam.PolylinePoints.Count - 1;
				break;
			case CommonEnums.eShape.Polygon:
				num += (item as PolygonTool).PolygonParam.Sides;
				break;
			case CommonEnums.eShape.Circle:
				break;
			}
		}
		return num;
	}

	private static List<List<IDrawObject>> smethod_3(List<IDrawObject> list_1, double double_1, NestingTaskContext nestingTaskContext_2)
	{
		string uIMessage = CommonFunction.GetUIMessage("ContourAndNodeCount");
		string uIMessage2 = CommonFunction.GetUIMessage("PLEASE_WAIT");
		List<List<IDrawObject>> list = new List<List<IDrawObject>>();
		int count = list_1.Count;
		while (list_1.Count > 0)
		{
			smethod_4(nestingTaskContext_2, new Class2047((count - list_1.Count) * 100 / count, uIMessage2, uIMessage));
			List<IDrawObject> list2 = new List<IDrawObject>();
			UnitPoint unitPoint = list_1[0].ShapeParam.Points.First();
			UnitPoint unitPoint2 = list_1[0].ShapeParam.Points.Last();
			list2.Add(list_1[0]);
			list_1.RemoveAt(0);
			for (int i = 0; i < list_1.Count; i++)
			{
				smethod_4(nestingTaskContext_2, null);
				if (unitPoint2.IsConnected(unitPoint))
				{
					break;
				}
				IDrawObject drawObject = list_1[i];
				UnitPoint unitPoint3 = drawObject.ShapeParam.Points.First();
				UnitPoint unitPoint4 = drawObject.ShapeParam.Points.Last();
				if (unitPoint2.IsConnected(unitPoint3, double_1))
				{
					unitPoint2 = unitPoint4;
					list2.Add(drawObject);
					list_1.RemoveAt(i);
					i = -1;
				}
				else if (unitPoint2.IsConnected(unitPoint4, double_1))
				{
					unitPoint2 = unitPoint3;
					drawObject.ShapeParam.ChangeParameterOrder();
					list2.Add(drawObject);
					list_1.RemoveAt(i);
					i = -1;
				}
			}
			for (int j = 0; j < list_1.Count; j++)
			{
				smethod_4(nestingTaskContext_2, null);
				if (unitPoint2.IsConnected(unitPoint))
				{
					break;
				}
				IDrawObject drawObject2 = list_1[j];
				UnitPoint unitPoint5 = drawObject2.ShapeParam.Points.First();
				UnitPoint unitPoint6 = drawObject2.ShapeParam.Points.Last();
				if (unitPoint.IsConnected(unitPoint5, double_1))
				{
					unitPoint = unitPoint6;
					drawObject2.ShapeParam.ChangeParameterOrder();
					list2.Insert(0, drawObject2);
					list_1.RemoveAt(j);
					j = -1;
				}
				else if (unitPoint.IsConnected(unitPoint6, double_1))
				{
					unitPoint = unitPoint5;
					list2.Insert(0, drawObject2);
					list_1.RemoveAt(j);
					j = -1;
				}
			}
			list.Add(list2);
		}
		list.RemoveAll((List<IDrawObject> list3) => list3.Count == 1 && list3[0].ObjectType == CommonEnums.eShape.Line && (list3[0].ShapeParam as LineParameter).Length - double_1 <= 0.0);
		return list;
	}

	private static void smethod_4(NestingTaskContext nestingTaskContext_2, Class2047 class2047_0)
	{
		if (nestingTaskContext_2 != null && nestingTaskContext_2.CancellationToken.IsCancellationRequested)
		{
			nestingTaskContext_2.CancellationToken.ThrowIfCancellationRequested();
			if (class2047_0 != null)
			{
				nestingTaskContext_2.ReportProgress(class2047_0.Double_0, class2047_0.String_1, class2047_0.String_0);
			}
		}
	}

	[CompilerGenerated]
	private void method_5()
	{
		method_4();
	}

	[CompilerGenerated]
	private void method_6()
	{
		ConvertToArcs();
	}

	[CompilerGenerated]
	private static bool smethod_5(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Circle;
	}

	[CompilerGenerated]
	private static void smethod_6(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}

	[CompilerGenerated]
	private static void smethod_7(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsSelected = false;
	}

	[CompilerGenerated]
	private static bool smethod_8(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Arc;
	}

	[CompilerGenerated]
	private static bool smethod_9(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Line;
	}

	[CompilerGenerated]
	private static bool smethod_10(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.PolyLine;
	}

	[CompilerGenerated]
	private static bool smethod_11(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Dimension;
	}

	[CompilerGenerated]
	private static bool smethod_12(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Insert;
	}

	[CompilerGenerated]
	private static bool smethod_13(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.MText;
	}

	[CompilerGenerated]
	private static bool smethod_14(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking;
	}

	[CompilerGenerated]
	private static bool smethod_15(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape;
	}

	[CompilerGenerated]
	private static bool smethod_16(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension && idrawObject_0.ObjectType != CommonEnums.eShape.ErrorTool)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.MText;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_17(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension && idrawObject_0.ObjectType != CommonEnums.eShape.MText)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool;
		}
		return true;
	}
}
