using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command;

public class ConnectPartsAutomaticallyCommand_old : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2107
	{
		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Remove(camshapeTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2108
	{
		public CloseShapeTool closeShapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return closeShapeTool_0.IsPointInside(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.PolylinePoints.First());
		}
	}

	[CompilerGenerated]
	private sealed class Class2109
	{
		public Class2108 class2108_0;

		public UnitPoint unitPoint_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2110
	{
		private sealed class Class2111
		{
			public Class2110 class2110_0;

			public IDrawObject idrawObject_0;

			public bool method_0(LineTool lineTool_0)
			{
				return lineTool_0.FamilyId == idrawObject_0.FamilyId;
			}
		}

		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public List<LineTool> list_2;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return list_2.Any((LineTool lineTool_0) => lineTool_0.FamilyId == idrawObject_0.FamilyId);
		}

		public int method_1(IDrawObject idrawObject_0)
		{
			return list_0.IndexOf(idrawObject_0);
		}

		public void method_2(IDrawObject idrawObject_0)
		{
			list_1.Remove(idrawObject_0);
		}

		public void method_3(IDrawObject idrawObject_0)
		{
			list_1.Remove(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2112
	{
		public List<CAMShapeTool> list_0;

		public ConnectPartsAutomaticallyCommand_old connectPartsAutomaticallyCommand_old_0;
	}

	[CompilerGenerated]
	private sealed class Class2113
	{
		public Class2112 class2112_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
		{
			return dictionary_0.Values.Any((UndoRedoPartConnectionData undoRedoPartConnectionData_0) => undoRedoPartConnectionData_0.CommonCutGroupId == camshapeTool_0.CommoncutGroupId);
		}

		public bool method_1(UndoRedoPartConnectionData undoRedoPartConnectionData_0)
		{
			return undoRedoPartConnectionData_0.CommonCutGroupId == camshapeTool_0.CommoncutGroupId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2114
	{
		private sealed class Class2115
		{
			public Class2114 class2114_0;

			public Class2113 class2113_0;

			public Class2112 class2112_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(int int_0)
			{
				return int_0 == camshapeTool_0.CommoncutGroupId;
			}
		}

		public Class2113 class2113_0;

		public Class2112 class2112_0;

		public IEnumerable<int> ienumerable_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			Class2113 class2113_0 = this.class2113_0;
			Class2112 class2112_0 = this.class2112_0;
			return ienumerable_0.Any((int int_0) => int_0 == camshapeTool_0.CommoncutGroupId);
		}
	}

	[CompilerGenerated]
	private sealed class Class2116
	{
		public Class2112 class2112_0;

		public int int_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.CommoncutGroupId = class2112_0.list_0[int_0].CommoncutGroupId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2117
	{
		public Class2116 class2116_0;

		public Class2112 class2112_0;

		public int int_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			if (idrawObject_0 is CAMShapeTool)
			{
				return (idrawObject_0 as CAMShapeTool).CommoncutGroupId == int_0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2118
	{
		public CAMShapeTool shape;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CommoncutGroupId == shape.CommoncutGroupId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2119
	{
		public int int_0;

		public bool method_0(KeyValuePair<CAMShapeTool, int> keyValuePair_0)
		{
			return keyValuePair_0.Key.CommoncutGroupId == int_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2120
	{
		public List<CAMShapeTool> list_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Remove(camshapeTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2121
	{
		public WPFCamCanvas camCanvas;

		public ConnectedPartInfo connectedPartInfo_0;

		public void method_0()
		{
			camCanvas.PartsCollection.Add(connectedPartInfo_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2122
	{
		public UnitPoint unitPoint_0;

		public double method_0(UnitPoint unitPoint_1)
		{
			return PointHelper.Distance(unitPoint_1, unitPoint_0);
		}
	}

	private readonly PartConnectionEventArgs partConnectionEventArgs_0;

	private List<List<CAMShapeTool>> list_0 = new List<List<CAMShapeTool>>();

	[CompilerGenerated]
	private NestingTaskContext nestingTaskContext_0;

	[CompilerGenerated]
	private double double_0;

	[CompilerGenerated]
	private List<CAMShapeTool> list_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, bool> func_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_2;

	[CompilerGenerated]
	private static Func<int, int> func_3;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_4;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_5;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_6;

	[CompilerGenerated]
	private static Func<IDrawObject, CloseShapeTool> func_7;

	[CompilerGenerated]
	private static Func<List<LineTool>, double> func_8;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_9;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_10;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_11;

	[CompilerGenerated]
	private static Func<IDrawObject, CloseShapeTool> func_12;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_13;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, UndoRedoPartConnectionData>, UndoRedoPartConnectionData> func_14;

	[CompilerGenerated]
	private static Func<UndoRedoPartConnectionData, int> func_15;

	[CompilerGenerated]
	private static Func<int, bool> func_16;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_17;

	[CompilerGenerated]
	private static Func<int, bool> func_18;

	[CompilerGenerated]
	private static Func<UndoRedoPartConnectionData, bool> func_19;

	[CompilerGenerated]
	private static Func<UndoRedoPartConnectionData, int> func_20;

	[CompilerGenerated]
	private static Func<UndoRedoPartConnectionData, bool> func_21;

	[CompilerGenerated]
	private static Func<UndoRedoPartConnectionData, int> func_22;

	[CompilerGenerated]
	private static Func<LineTool, double> func_23;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_24;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_25;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_26;

	[CompilerGenerated]
	private static Func<IDrawObject, CloseShapeTool> func_27;

	[CompilerGenerated]
	private static Func<List<LineTool>, double> func_28;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_29;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_30;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_31;

	[CompilerGenerated]
	private static Func<IDrawObject, CloseShapeTool> func_32;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_33;

	[CompilerGenerated]
	private static Func<LineTool, double> func_34;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_35;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_36;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_37;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_38;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_39;

	[CompilerGenerated]
	private static Func<IDrawObject, CloseShapeTool> func_40;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_41;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_42;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_43;

	[CompilerGenerated]
	private static Func<IDrawObject, CloseShapeTool> func_44;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_45;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_46;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_47;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_48;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_49;

	[CompilerGenerated]
	private static Func<CloseShapeTool, CloseShapeTool> func_50;

	[CompilerGenerated]
	private static Func<IDrawObject, CloseShapeTool> func_51;

	[CompilerGenerated]
	private static Func<IDrawObject, CloseShapeTool> func_52;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<IDrawObject>> func_53;

	[CompilerGenerated]
	private static Func<CloseShapeTool, IEnumerable<IDrawObject>> func_54;

	public NestingTaskContext ConnectPartTaskContext
	{
		[CompilerGenerated]
		get
		{
			return nestingTaskContext_0;
		}
		[CompilerGenerated]
		set
		{
			nestingTaskContext_0 = value;
		}
	}

	public double LineOffset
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

	public List<CAMShapeTool> SelectedShapes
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

	public ConnectPartsAutomaticallyCommand_old()
	{
		partConnectionEventArgs_0 = new PartConnectionEventArgs
		{
			IsNewPart = true
		};
	}

	public override void Execute()
	{
		if (!CanExecute())
		{
			return;
		}
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
		LineOffset = ConnectPartCommandHelper.GetLineOffset(CurrentCanvas, ConnectPartTaskContext);
		if (LineOffset == -1.0)
		{
			ConnectPartTaskContext.StartNestingTask(() =>
			{
				ConnectPartTaskContext.CancelTask();
			});
			return;
		}
		ConnectPartTaskContext.ShowProgressbar();
		SelectedShapes = SelectedShapes.Where((CAMShapeTool camshapeTool_0) => !BevelShapeHelper.HasAnyBevelCloseShape(camshapeTool_0)).ToList();
		SelectedShapes = CuttingOrderHelper.SetShapesInOrder(SelectedShapes, Configuration.GetConfiguration());
		ConnectPartTaskContext.ReportProgress(0.0, CommonFunction.GetUIMessage("PART_CONNECTION_IN_PROGRESS"), CommonFunction.GetUIMessage("PLEASE_WAIT"));
		ConnectPartTaskContext.StartNestingTask(() =>
		{
			method_1();
		});
	}

	private List<CAMShapeTool> method_0(List<CAMShapeTool> list_2)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		CAMShapeTool item = list_2[0];
		list.Add(item);
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
		list_2.RemoveAt(0);
		for (int i = 0; i < list_2.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_2[i];
			if (boundingRectangle.IntersectsWith(cAMShapeTool.BoundingBox))
			{
				list.Add(cAMShapeTool);
				boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
				list_2.RemoveAt(i);
				i = -1;
			}
		}
		list_2.InsertRange(0, list);
		return list_2;
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string empty = string.Empty;
		CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
		if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			string_ = CurrentCanvas.GetStatusBarMessage("INPUT_THE_CONNECTION_WIDTH");
		}
		CurrentCanvas.SetStatusBarMessage(empty, string_);
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas != null)
		{
			return SelectedShapes.Count > 0;
		}
		return false;
	}

	private void method_1()
	{
		method_2(SelectedShapes);
		foreach (List<CAMShapeTool> item in list_0)
		{
			method_10(item);
		}
	}

	private void method_2(List<CAMShapeTool> list_2)
	{
		for (int i = 0; i < list_2.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list_2[i];
			for (int j = 0; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
			{
				CloseShapeTool closeShapeTool_ = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
				List<CAMShapeTool> list = method_3(closeShapeTool_, list_2);
				if (list.Count > 0)
				{
					list_0.Add(list);
					list.ForEach((CAMShapeTool camshapeTool_0) =>
					{
						list_2.Remove(camshapeTool_0);
					});
				}
			}
		}
		if (list_2.Count > 0)
		{
			list_0.Add(list_2);
		}
	}

	private List<CAMShapeTool> method_3(CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_2)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		list.AddRange(list_2.Where((CAMShapeTool camshapeTool_0) => closeShapeTool_0.IsPointInside(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.PolylinePoints.First())));
		for (int num = 0; num < list.Count; num++)
		{
			UnitPoint unitPoint_0 = list[num].CAMShapeParam.ClosedShapeOuterLayer.PolylinePoints.First();
			if (list.Skip(num + 1).Any((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_0)))
			{
				list.RemoveAt(num);
				num--;
			}
		}
		return list;
	}

	[Obsolete]
	private void method_4(List<CAMShapeTool> list_2)
	{
		CAMShapeTool cAMShapeTool = null;
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<List<CAMShapeTool>> list2 = new List<List<CAMShapeTool>>();
		List<List<LineTool>> list3 = new List<List<LineTool>>();
		bool flag = false;
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		List<LineTool> list5 = new List<LineTool>();
		int count = list_2.Count;
		for (int i = 0; i < list_2.Count - 1; i++)
		{
			method_14();
			CAMShapeTool cAMShapeTool2 = list_2[i];
			CAMShapeTool cAMShapeTool3 = list_2[i + 1];
			if (ConnectPartCommandHelper.IsSameCommonCutGroupId(cAMShapeTool2, cAMShapeTool3))
			{
				if (cAMShapeTool != null)
				{
					list.Add(cAMShapeTool);
					list2.Add(list4.ToList());
					list3.Add(list5.ToList());
					list4.Clear();
					list5.Clear();
					cAMShapeTool = null;
				}
				continue;
			}
			if (list4.Count == 0)
			{
				list4.Add(list_2[i]);
			}
			CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer;
			CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer;
			List<CAMShapeTool> list6 = new List<CAMShapeTool>();
			List<List<LineTool>> list7 = new List<List<LineTool>>();
			for (int j = 0; j < closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count; j++)
			{
				IDrawObject drawObject = closedShapeOuterLayer.CloseShapeParam.DrawingObjects[j];
				if (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
				{
					continue;
				}
				for (int k = 0; k < closedShapeOuterLayer2.CloseShapeParam.DrawingObjects.Count; k++)
				{
					IDrawObject drawObject2 = closedShapeOuterLayer2.CloseShapeParam.DrawingObjects[k];
					if (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
					{
						method_20(drawObject, drawObject2, out var unitPoint_, out var unitPoint_2);
						CAMShapeTool camshapeTool_ = null;
						LineTool lineTool_ = null;
						LineTool lineTool_2 = null;
						if (flag = method_18(cAMShapeTool2, cAMShapeTool3, drawObject, drawObject2, unitPoint_, unitPoint_2, out camshapeTool_, out lineTool_, out lineTool_2))
						{
							camshapeTool_.DrawingFillColor = cAMShapeTool2.DrawingFillColor;
							ConnectPartCommandHelper.UpdateCommonCutGroupId(CurrentCanvas as WPFCamCanvas, camshapeTool_, cAMShapeTool2, cAMShapeTool3);
							list6.Add(camshapeTool_);
							list7.Add(new List<LineTool> { lineTool_, lineTool_2 });
						}
					}
				}
			}
			if (list6.Count > 0)
			{
				cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Area();
				cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.Area();
				CAMShapeTool item = list6.OrderBy((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer.Area()).First();
				int index = list6.IndexOf(item);
				List<LineTool> item2 = list7[index];
				if (list6.Count == 0)
				{
					list6.Add(item);
					list7.Add(item2);
				}
				CAMShapeTool camshapeTool_2 = list6.OrderBy((CAMShapeTool cAMShapeTool4) => cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer.Area()).First();
				cAMShapeTool = camshapeTool_2;
				ConnectPartCommandHelper.SetOuterCloseShapeDirection(ref camshapeTool_2);
				index = list6.IndexOf(camshapeTool_2);
				item2 = list7[index];
				list5.AddRange(item2);
				ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, cAMShapeTool2);
				ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, cAMShapeTool3);
				WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
				wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool2);
				wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool3);
				ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, camshapeTool_2);
				list_2.RemoveRange(i, 2);
				if (list_2.Count > i)
				{
					list_2.Insert(i, camshapeTool_2);
				}
				else
				{
					list_2.Add(camshapeTool_2);
				}
				i--;
				list4.Add(cAMShapeTool3);
			}
			else if (!flag)
			{
				if (cAMShapeTool != null)
				{
					list.Add(cAMShapeTool);
					list2.Add(list4.ToList());
					list3.Add(list5.ToList());
				}
				list4.Clear();
				list5.Clear();
				cAMShapeTool = null;
			}
			ConnectPartTaskContext.ReportProgress((double)(count - list_2.Count) / (double)count * 100.0, string.Empty, string.Empty);
		}
		if (list4.Count > 0 && cAMShapeTool != null)
		{
			list.Add(cAMShapeTool);
			list2.Add(list4);
			list3.Add(list5);
		}
		for (int num = 0; num < list.Count; num++)
		{
			List<LineTool> list_3 = list3[num];
			partConnectionEventArgs_0.IsNewPart = true;
			method_19(list[num], list2[num], list_3);
		}
		CurrentCanvas.DataModel.RemoveSelectedObjects();
		CurrentCanvas.Dispatcher.EnsureUIThread(() =>
		{
			CurrentCanvas.DoInvalidate();
		});
	}

	private void method_5(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<IDrawObject> list_2, UnitPoint unitPoint_1, out List<IDrawObject> list_3, out List<IDrawObject> list_4)
	{
		if (unitPoint_1.IsEmpty)
		{
			_ = closeShapeTool_0.CenterOfGravityPoint;
		}
		_ = closeShapeTool_1.CenterOfGravityPoint;
		list_3 = new List<IDrawObject>();
		list_4 = new List<IDrawObject>();
		if (list_2 != null && list_2.Count != 0)
		{
			RectangleF rectangleF = RectangleF.Union(RectangleHelper.GetBoundingRectangle(list_2), closeShapeTool_1.GetBoundingRect());
			foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
			{
				RectangleF boundingRect = drawingObject.GetBoundingRect();
				if (boundingRect.Width == 0.0)
				{
					boundingRect.Width = 0.1;
				}
				if (boundingRect.Height == 0.0)
				{
					boundingRect.Height = 0.1;
				}
				if ((rectangleF.IntersectsWith(boundingRect) || rectangleF.Contains(boundingRect)) && !list_2.Contains(drawingObject))
				{
					list_2.Add(drawingObject);
				}
			}
		}
		else
		{
			list_2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
		}
		list_3 = list_2.ToList();
		list_4 = closeShapeTool_1.CloseShapeParam.DrawingObjects.ToList();
	}

	private List<CAMShapeTool> method_6(List<CAMShapeTool> list_2)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		list.Add(list_2[0]);
		list_2.RemoveAt(0);
		CAMShapeTool cAMShapeTool = null;
		double lineOffset = LineOffset;
		while (list_2.Count > 0)
		{
			cAMShapeTool = list.Last();
			UnitPoint centerOfGravityPoint = cAMShapeTool.CenterOfGravityPoint;
			CAMShapeTool cAMShapeTool2 = null;
			for (int i = 0; i < list_2.Count; i++)
			{
				CAMShapeTool cAMShapeTool3 = list_2[i];
				UnitPoint centerOfGravityPoint2 = cAMShapeTool3.CenterOfGravityPoint;
				IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(centerOfGravityPoint, centerOfGravityPoint2));
				RectangleF boundingRect = drawObject.GetBoundingRect();
				if (boundingRect.Width == 0.0)
				{
					boundingRect.Width = 0.1;
				}
				if (boundingRect.Height == 0.0)
				{
					boundingRect.Height = 0.1;
				}
				bool flag = false;
				List<LineTool> connectingLinesFromPoints = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(centerOfGravityPoint, centerOfGravityPoint2, lineOffset);
				double distanceBetweenShapes = CurrentCanvas.ConfigurationSettings.DistanceBetweenShapes;
				List<LineTool> connectingLinesFromPoints2 = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(centerOfGravityPoint, centerOfGravityPoint2, lineOffset + distanceBetweenShapes * 2.0);
				for (int j = 0; j < list_2.Count; j++)
				{
					CAMShapeTool cAMShapeTool4 = list_2[j];
					if (cAMShapeTool3 == cAMShapeTool4 || cAMShapeTool == cAMShapeTool4)
					{
						continue;
					}
					List<IDrawObject> drawingObjects = cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
					for (int k = 0; k < drawingObjects.Count; k++)
					{
						IDrawObject drawObject2 = drawingObjects[k];
						RectangleF boundingRect2 = drawObject2.GetBoundingRect();
						if (boundingRect2.Width == 0.0)
						{
							boundingRect2.Width = 0.1;
						}
						if (boundingRect2.Height == 0.0)
						{
							boundingRect2.Height = 0.1;
						}
						if (IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints[0]).Intersection != CollisionStatus.IntersectionStatus.Intersection && IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints[1]).Intersection != CollisionStatus.IntersectionStatus.Intersection)
						{
							if (IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints2[0]).Intersection == CollisionStatus.IntersectionStatus.Intersection || IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints2[1]).Intersection == CollisionStatus.IntersectionStatus.Intersection)
							{
								flag = true;
								break;
							}
							continue;
						}
						flag = true;
						break;
					}
					if (flag)
					{
						break;
					}
				}
				if (!flag)
				{
					cAMShapeTool2 = cAMShapeTool3;
					break;
				}
			}
			if (cAMShapeTool2 == null)
			{
				list.Add(list_2[0]);
				list_2.RemoveAt(0);
			}
			else
			{
				list.Add(cAMShapeTool2);
				list_2.Remove(cAMShapeTool2);
				cAMShapeTool2 = null;
			}
		}
		return list;
	}

	[Obsolete]
	private List<CAMShapeTool> method_7(List<CAMShapeTool> list_2)
	{
		List<CAMShapeTool> list = list_2.ToList();
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list2.Add(list_2[0]);
		list_2.RemoveAt(0);
		CAMShapeTool cAMShapeTool = null;
		double lineOffset = LineOffset;
		double distanceBetweenShapes = CurrentCanvas.ConfigurationSettings.DistanceBetweenShapes;
		double double_ = lineOffset + distanceBetweenShapes * 2.0;
		while (list_2.Count > 0)
		{
			cAMShapeTool = list2.Last();
			UnitPoint centerOfGravityPoint = cAMShapeTool.CenterOfGravityPoint;
			CAMShapeTool cAMShapeTool2 = null;
			for (int i = 0; i < list_2.Count; i++)
			{
				CAMShapeTool cAMShapeTool3 = list_2[i];
				UnitPoint centerOfGravityPoint2 = cAMShapeTool3.CenterOfGravityPoint;
				IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(centerOfGravityPoint, centerOfGravityPoint2));
				RectangleF boundingRect = drawObject.GetBoundingRect();
				if (boundingRect.Width == 0.0)
				{
					boundingRect.Width = 0.1;
				}
				if (boundingRect.Height == 0.0)
				{
					boundingRect.Height = 0.1;
				}
				bool flag = false;
				List<LineTool> connectingLinesFromPoints = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(centerOfGravityPoint, centerOfGravityPoint2, lineOffset);
				ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(centerOfGravityPoint, centerOfGravityPoint2, double_);
				for (int j = 0; j < list.Count; j++)
				{
					CAMShapeTool cAMShapeTool4 = list[j];
					if (cAMShapeTool3 == cAMShapeTool4 || cAMShapeTool == cAMShapeTool4)
					{
						continue;
					}
					List<IDrawObject> drawingObjects = cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
					for (int k = 0; k < drawingObjects.Count; k++)
					{
						IDrawObject drawObject2 = drawingObjects[k];
						RectangleF boundingRect2 = drawObject2.GetBoundingRect();
						if (boundingRect2.Width == 0.0)
						{
							boundingRect2.Width = 0.1;
						}
						if (boundingRect2.Height == 0.0)
						{
							boundingRect2.Height = 0.1;
						}
						if (IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints[0]).Intersection == CollisionStatus.IntersectionStatus.Intersection || IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints[1]).Intersection == CollisionStatus.IntersectionStatus.Intersection)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				if (!flag)
				{
					if (cAMShapeTool2 == null)
					{
						cAMShapeTool2 = cAMShapeTool3;
					}
					else if (PointHelper.Distance(centerOfGravityPoint, cAMShapeTool2.CenterOfGravityPoint) > PointHelper.Distance(centerOfGravityPoint, centerOfGravityPoint2))
					{
						cAMShapeTool2 = cAMShapeTool3;
					}
				}
			}
			if (cAMShapeTool2 == null)
			{
				list2.Add(list_2[0]);
				list_2.RemoveAt(0);
			}
			else
			{
				list2.Add(cAMShapeTool2);
				list_2.Remove(cAMShapeTool2);
				cAMShapeTool2 = null;
			}
		}
		return list2;
	}

	private bool method_8(CAMShapeTool camshapeTool_0, List<CloseShapeTool> list_2, List<CloseShapeTool> list_3, List<CloseShapeTool> list_4, List<CloseShapeTool> list_5, bool bool_3)
	{
		List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
		if (closeShapes != null && closeShapes.Count != 0)
		{
			camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Clear();
			camshapeTool_0.CAMShapeParam.OpenShapes.Clear();
			camshapeTool_0.CAMShapeParam.MarkingShapes.Clear();
			camshapeTool_0.CAMShapeParam.CommonCutObjects.Clear();
			camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer = closeShapes[0];
			camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.AddRange(list_2.ToList());
			camshapeTool_0.CAMShapeParam.OpenShapes.AddRange(list_3);
			camshapeTool_0.CAMShapeParam.MarkingShapes.AddRange(list_4);
			camshapeTool_0.CAMShapeParam.CommonCutObjects.AddRange(list_5);
			if (bool_3)
			{
				list_2.Clear();
				list_3.Clear();
				list_4.Clear();
				list_5.Clear();
			}
			camshapeTool_0.InvalidateOverlayGeometry();
			return true;
		}
		return false;
	}

	private List<IDrawObject> method_9(CAMShapeTool camshapeTool_0, List<LineTool> list_2, UnitPoint unitPoint_1)
	{
		List<IDrawObject> list_3 = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
		List<IDrawObject> list = list_3.Where((IDrawObject idrawObject_0) => list_2.Any((LineTool lineTool_0) => lineTool_0.FamilyId == idrawObject_0.FamilyId)).ToList();
		List<int> source = (from idrawObject_0 in list
			select list_3.IndexOf(idrawObject_0) into int_0
			orderby int_0
			select int_0).ToList();
		List<IDrawObject> collection = list_3.Take(source.First()).ToList();
		List<IDrawObject> list2 = list_3.Skip(source.Last() + 1).ToList();
		list2.AddRange(collection);
		List<IDrawObject> list_4 = list_3.ToList();
		list2.ForEach((IDrawObject idrawObject_0) =>
		{
			list_4.Remove(idrawObject_0);
		});
		list.ForEach((IDrawObject idrawObject_0) =>
		{
			list_4.Remove(idrawObject_0);
		});
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
		if (unitPoint.IsConnected(unitPoint_1))
		{
			return list2;
		}
		return list_4;
	}

	private void method_10(List<CAMShapeTool> list_2)
	{
		if (list_2.Count < 2)
		{
			return;
		}
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		CAMShapeTool cAMShapeTool = null;
		List<CAMShapeTool> list_3 = new List<CAMShapeTool>();
		List<List<CAMShapeTool>> list = new List<List<CAMShapeTool>>();
		List<List<LineTool>> list2 = new List<List<LineTool>>();
		bool flag = false;
		List<CAMShapeTool> list3 = new List<CAMShapeTool>();
		List<LineTool> list4 = new List<LineTool>();
		int count = list_2.Count;
		UnitPoint unitPoint_ = UnitPoint.Empty;
		List<IDrawObject> list_4 = null;
		list_2 = method_6(list_2);
		List<CloseShapeTool> list5 = new List<CloseShapeTool>();
		List<CloseShapeTool> list6 = new List<CloseShapeTool>();
		List<CloseShapeTool> list7 = new List<CloseShapeTool>();
		List<CloseShapeTool> list8 = new List<CloseShapeTool>();
		List<Dictionary<string, UndoRedoPartConnectionData>> list9 = new List<Dictionary<string, UndoRedoPartConnectionData>>();
		Dictionary<string, UndoRedoPartConnectionData> dictionary = null;
		HashSet<int> hashSet = new HashSet<int>();
		for (int i = 0; i < list_2.Count - 1; i++)
		{
			method_14();
			CAMShapeTool cAMShapeTool2 = list_2[i];
			CAMShapeTool cAMShapeTool3 = list_2[i + 1];
			if (!hashSet.Contains(cAMShapeTool3.CommoncutGroupId) && !ConnectPartCommandHelper.IsSameCommonCutGroupId(cAMShapeTool2, cAMShapeTool3))
			{
				if (list3.Count == 0)
				{
					list3.Add(list_2[i]);
					list5.Clear();
					list6.Clear();
					list7.Clear();
					list8.Clear();
					unitPoint_ = UnitPoint.Empty;
					list_4 = null;
					list5.AddRange(cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
					list6.AddRange(cAMShapeTool2.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
					list7.AddRange(cAMShapeTool2.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
					list8.AddRange(cAMShapeTool2.CAMShapeParam.CommonCutObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone() as CloseShapeTool));
				}
				CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer;
				CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer;
				List<CAMShapeTool> list10 = new List<CAMShapeTool>();
				List<List<LineTool>> list11 = new List<List<LineTool>>();
				method_5(closedShapeOuterLayer, closedShapeOuterLayer2, list_4, unitPoint_, out var list_5, out var list_6);
				for (int num = 0; num < list_5.Count; num++)
				{
					IDrawObject drawObject = list_5[num];
					if (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
					{
						continue;
					}
					for (int num2 = 0; num2 < list_6.Count; num2++)
					{
						IDrawObject drawObject2 = list_6[num2];
						if (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
						{
							method_20(drawObject, drawObject2, out var unitPoint_2, out var unitPoint_3);
							CAMShapeTool camshapeTool_ = null;
							LineTool lineTool_ = null;
							LineTool lineTool_2 = null;
							if (flag = method_17(cAMShapeTool2, cAMShapeTool3, drawObject, drawObject2, unitPoint_2, unitPoint_3, list3, out camshapeTool_, out lineTool_, out lineTool_2))
							{
								camshapeTool_.DrawingFillColor = cAMShapeTool2.DrawingFillColor;
								list10.Add(camshapeTool_);
								list11.Add(new List<LineTool> { lineTool_, lineTool_2 });
							}
						}
					}
				}
				if (list10.Count > 0)
				{
					List<LineTool> list12 = list11.OrderBy((List<LineTool> source) => source.Sum((LineTool lineTool) => lineTool.LineParam.Length)).First();
					int index = list11.IndexOf(list12);
					CAMShapeTool cAMShapeTool4 = list10[index];
					list5.AddRange(cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
					list6.AddRange(cAMShapeTool3.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
					list7.AddRange(cAMShapeTool3.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
					list8.AddRange(cAMShapeTool3.CAMShapeParam.CommonCutObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone() as CloseShapeTool));
					while (list10.Count > 0 && !method_8(cAMShapeTool4, list5, list6, list7, list8, bool_3: false))
					{
						list10.RemoveAt(index);
						list11.RemoveAt(index);
						if (list10.Count == 0)
						{
							break;
						}
						cAMShapeTool4 = list10.OrderBy((CAMShapeTool cAMShapeTool6) => cAMShapeTool6.CAMShapeParam.ClosedShapeOuterLayer.Area()).First();
						index = list10.IndexOf(cAMShapeTool4);
						list12 = list11[index];
					}
					if (list10.Count == 0)
					{
						list_3.Add(cAMShapeTool);
						list.Add(list3.ToList());
						list2.Add(list4.ToList());
						list3.Clear();
						list4.Clear();
						cAMShapeTool = null;
						unitPoint_ = UnitPoint.Empty;
						list_4 = null;
						list_2.RemoveAt(0);
						i--;
						if (dictionary.IsNullOrEmpty())
						{
							list9.Add(null);
							continue;
						}
						list9.Add(dictionary);
						dictionary = null;
						continue;
					}
					CAMShapeTool camshapeTool_2 = cAMShapeTool4;
					cAMShapeTool = camshapeTool_2;
					ConnectPartCommandHelper.SetOuterCloseShapeDirection(ref camshapeTool_2);
					list4.AddRange(list12);
					if (cAMShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
					{
						hashSet.Add(cAMShapeTool2.CommoncutGroupId);
					}
					if (cAMShapeTool3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
					{
						hashSet.Add(cAMShapeTool3.CommoncutGroupId);
					}
					if (cAMShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
					{
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
						}
						method_11(wPFCamCanvas, cAMShapeTool2, dictionary);
					}
					if (cAMShapeTool3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
					{
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
						}
						method_11(wPFCamCanvas, cAMShapeTool3, dictionary);
					}
					camshapeTool_2.CommoncutGroupId = ((cAMShapeTool2.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId) ? cAMShapeTool2.CommoncutGroupId : cAMShapeTool3.CommoncutGroupId);
					if (camshapeTool_2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && hashSet.Contains(camshapeTool_2.CommoncutGroupId))
					{
						Dictionary<string, UndoRedoPartConnectionData> dictionary2 = list9.FirstOrDefault((Dictionary<string, UndoRedoPartConnectionData> dictionary_0) => dictionary_0.Values.Any((UndoRedoPartConnectionData undoRedoPartConnectionData_0) => undoRedoPartConnectionData_0.CommonCutGroupId == camshapeTool_2.CommoncutGroupId));
						if (!dictionary2.IsNullOrEmpty())
						{
							IEnumerable<int> ienumerable_0 = from keyValuePair_0 in dictionary2
								select keyValuePair_0.Value into undoRedoPartConnectionData_0
								select undoRedoPartConnectionData_0.CommonCutGroupId into num4
								where num4 != CommonConstants.DefaultCommonCutGroupId
								select num4;
							if (!ienumerable_0.IsNullOrEmpty())
							{
								ienumerable_0 = ienumerable_0.Distinct();
								CAMShapeTool cAMShapeTool5 = list_3.FirstOrDefault((CAMShapeTool cAMShapeTool6) => ienumerable_0.Any((int num4) => num4 == cAMShapeTool6.CommoncutGroupId));
								if (cAMShapeTool5 != null)
								{
									camshapeTool_2.CommoncutGroupId = cAMShapeTool5.CommoncutGroupId;
								}
							}
						}
					}
					list_2.RemoveRange(i, 2);
					if (list_2.Count > i)
					{
						list_2.Insert(i, camshapeTool_2);
					}
					else
					{
						list_2.Add(camshapeTool_2);
					}
					i--;
					list3.Add(cAMShapeTool3);
					unitPoint_ = cAMShapeTool3.CenterOfGravityPoint;
					list_4 = method_9(camshapeTool_2, list12, cAMShapeTool3.BoundingBoxCenter);
				}
				else if (!flag)
				{
					if (cAMShapeTool != null)
					{
						method_8(cAMShapeTool2, list5, list6, list7, list8, bool_3: true);
						list_3.Add(cAMShapeTool);
						list.Add(list3.ToList());
						list2.Add(list4.ToList());
						if (dictionary.IsNullOrEmpty())
						{
							list9.Add(null);
						}
						else
						{
							list9.Add(dictionary);
							dictionary = null;
						}
					}
					list3.Clear();
					list4.Clear();
					cAMShapeTool = null;
					unitPoint_ = UnitPoint.Empty;
					list_4 = null;
				}
				ConnectPartTaskContext.ReportProgress((double)(count - list_2.Count) / (double)count * 100.0, string.Empty, string.Empty);
			}
			else if (cAMShapeTool != null)
			{
				list_3.Add(cAMShapeTool);
				list.Add(list3.ToList());
				list2.Add(list4.ToList());
				if (dictionary.IsNullOrEmpty())
				{
					list9.Add(null);
				}
				else
				{
					list9.Add(dictionary);
					dictionary = null;
				}
				list3.Clear();
				list4.Clear();
				cAMShapeTool = null;
			}
		}
		if (list3.Count > 0 && cAMShapeTool != null)
		{
			list_3.Add(cAMShapeTool);
			list.Add(list3);
			list2.Add(list4);
			if (dictionary.IsNullOrEmpty())
			{
				list9.Add(null);
			}
			else
			{
				list9.Add(dictionary);
				dictionary = null;
			}
		}
		foreach (List<CAMShapeTool> item in list)
		{
			foreach (CAMShapeTool item2 in item)
			{
				ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, item2);
				wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(item2);
			}
		}
		int int_0;
		for (int_0 = 0; int_0 < list_3.Count; int_0++)
		{
			ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, list_3[int_0]);
			IEnumerable<int> enumerable = (from cAMShapeTool6 in list[int_0]
				select cAMShapeTool6.CommoncutGroupId into num4
				where num4 != CommonConstants.DefaultCommonCutGroupId
				select num4).Distinct();
			if (enumerable != null && enumerable.Count() > 0)
			{
				Dictionary<string, UndoRedoPartConnectionData> dictionary3 = list9[int_0];
				if (dictionary3 == null)
				{
					continue;
				}
				foreach (int item3 in (from undoRedoPartConnectionData_0 in dictionary3.Values
					where undoRedoPartConnectionData_0.CommonCutGroupId != CommonConstants.DefaultCommonCutGroupId
					select undoRedoPartConnectionData_0.CommonCutGroupId).Distinct())
				{
					for (int num3 = 0; num3 <= int_0; num3++)
					{
						Dictionary<string, UndoRedoPartConnectionData> dictionary4 = list9[num3];
						if (dictionary4 == null)
						{
							continue;
						}
						IEnumerable<int> enumerable2 = (from undoRedoPartConnectionData_0 in dictionary4.Values
							where undoRedoPartConnectionData_0.CommonCutGroupId != CommonConstants.DefaultCommonCutGroupId
							select undoRedoPartConnectionData_0.CommonCutGroupId).Distinct();
						foreach (int int_1 in enumerable2)
						{
							if (int_1 == item3)
							{
								List<CAMShapeTool> list13 = wPFCamCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool && (idrawObject_0 as CAMShapeTool).CommoncutGroupId == int_1).Cast<CAMShapeTool>().ToList();
								list13.ForEach((CAMShapeTool cAMShapeTool6) =>
								{
									cAMShapeTool6.CommoncutGroupId = list_3[int_0].CommoncutGroupId;
								});
							}
						}
					}
				}
			}
			List<LineTool> list_7 = list2[int_0];
			partConnectionEventArgs_0.IsNewPart = true;
			method_19(dictionary_0: (list9.Count <= int_0) ? null : list9[int_0], camshapeTool_0: list_3[int_0], list_2: list[int_0], list_3: list_7);
		}
		CurrentCanvas.DataModel.RemoveSelectedObjects();
		CurrentCanvas.Dispatcher.EnsureUIThread(() =>
		{
			CurrentCanvas.DoInvalidate();
		});
	}

	private void method_11(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
	{
		IEnumerable<CAMShapeTool> enumerable = from cAMShapeTool in wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
			where cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId
			select cAMShapeTool;
		foreach (CAMShapeTool item in enumerable)
		{
			if (!dictionary_0.ContainsKey(item.UniqueID))
			{
				dictionary_0[item.UniqueID] = new UndoRedoPartConnectionData
				{
					Camshape = item,
					CommonCutGroupId = item.CommoncutGroupId
				};
			}
		}
	}

	[Obsolete]
	private void method_12(List<CAMShapeTool> list_2)
	{
		if (list_2.Count < 2)
		{
			return;
		}
		CAMShapeTool cAMShapeTool = null;
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<List<CAMShapeTool>> list2 = new List<List<CAMShapeTool>>();
		List<List<LineTool>> list3 = new List<List<LineTool>>();
		bool flag = false;
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		List<LineTool> list5 = new List<LineTool>();
		int count = list_2.Count;
		UnitPoint unitPoint_ = UnitPoint.Empty;
		List<IDrawObject> list_3 = null;
		list_2 = method_6(list_2);
		List<CloseShapeTool> list6 = new List<CloseShapeTool>();
		List<CloseShapeTool> list7 = new List<CloseShapeTool>();
		List<CloseShapeTool> list8 = new List<CloseShapeTool>();
		List<CloseShapeTool> list9 = new List<CloseShapeTool>();
		Dictionary<CAMShapeTool, int> dictionary = new Dictionary<CAMShapeTool, int>();
		for (int i = 0; i < list_2.Count; i++)
		{
			method_14();
			CAMShapeTool cAMShapeTool2 = list_2[i];
			if (cAMShapeTool2.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId && !dictionary.ContainsKey(cAMShapeTool2))
			{
				dictionary[cAMShapeTool2] = cAMShapeTool2.CommoncutGroupId;
			}
		}
		for (int j = 0; j < list_2.Count - 1; j++)
		{
			method_14();
			CAMShapeTool cAMShapeTool3 = list_2[j];
			CAMShapeTool cAMShapeTool4 = list_2[j + 1];
			if (cAMShapeTool3.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId && !dictionary.ContainsKey(cAMShapeTool3))
			{
				dictionary[cAMShapeTool3] = cAMShapeTool3.CommoncutGroupId;
			}
			if (cAMShapeTool4.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId && !dictionary.ContainsKey(cAMShapeTool4))
			{
				dictionary[cAMShapeTool4] = cAMShapeTool4.CommoncutGroupId;
			}
			if (ConnectPartCommandHelper.IsSameCommonCutGroupId(cAMShapeTool3, cAMShapeTool4))
			{
				if (cAMShapeTool != null)
				{
					list.Add(cAMShapeTool);
					list2.Add(list4.ToList());
					list3.Add(list5.ToList());
					list4.Clear();
					list5.Clear();
					cAMShapeTool = null;
				}
				continue;
			}
			if (list4.Count == 0)
			{
				list4.Add(list_2[j]);
				list6.Clear();
				list7.Clear();
				list8.Clear();
				list9.Clear();
				unitPoint_ = UnitPoint.Empty;
				list_3 = null;
				list6.AddRange(cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
				list7.AddRange(cAMShapeTool3.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
				list8.AddRange(cAMShapeTool3.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
				list9.AddRange(cAMShapeTool3.CAMShapeParam.CommonCutObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone() as CloseShapeTool));
			}
			CloseShapeTool closedShapeOuterLayer = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer;
			CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer;
			List<CAMShapeTool> list10 = new List<CAMShapeTool>();
			List<List<LineTool>> list11 = new List<List<LineTool>>();
			method_5(closedShapeOuterLayer, closedShapeOuterLayer2, list_3, unitPoint_, out var list_4, out var list_5);
			for (int num = 0; num < list_4.Count; num++)
			{
				IDrawObject drawObject = list_4[num];
				if (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
				{
					continue;
				}
				for (int num2 = 0; num2 < list_5.Count; num2++)
				{
					IDrawObject drawObject2 = list_5[num2];
					if (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
					{
						method_20(drawObject, drawObject2, out var unitPoint_2, out var unitPoint_3);
						CAMShapeTool camshapeTool_ = null;
						LineTool lineTool_ = null;
						LineTool lineTool_2 = null;
						if (flag = method_18(cAMShapeTool3, cAMShapeTool4, drawObject, drawObject2, unitPoint_2, unitPoint_3, out camshapeTool_, out lineTool_, out lineTool_2))
						{
							camshapeTool_.DrawingFillColor = cAMShapeTool3.DrawingFillColor;
							ConnectPartCommandHelper.UpdateCommonCutGroupId(CurrentCanvas as WPFCamCanvas, camshapeTool_, cAMShapeTool3, cAMShapeTool4);
							list10.Add(camshapeTool_);
							list11.Add(new List<LineTool> { lineTool_, lineTool_2 });
						}
					}
				}
			}
			if (list10.Count > 0)
			{
				List<LineTool> list12 = list11.OrderBy((List<LineTool> source) => source.Sum((LineTool lineTool) => lineTool.LineParam.Length)).First();
				int index = list11.IndexOf(list12);
				CAMShapeTool cAMShapeTool5 = list10[index];
				list6.AddRange(cAMShapeTool4.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
				list7.AddRange(cAMShapeTool4.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
				list8.AddRange(cAMShapeTool4.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
				list9.AddRange(cAMShapeTool4.CAMShapeParam.CommonCutObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone() as CloseShapeTool));
				while (list10.Count > 0 && !method_8(cAMShapeTool5, list6, list7, list8, list9, bool_3: false))
				{
					list10.RemoveAt(index);
					list11.RemoveAt(index);
					if (list10.Count == 0)
					{
						break;
					}
					cAMShapeTool5 = list10.OrderBy((CAMShapeTool cAMShapeTool6) => cAMShapeTool6.CAMShapeParam.ClosedShapeOuterLayer.Area()).First();
					index = list10.IndexOf(cAMShapeTool5);
					list12 = list11[index];
				}
				if (list10.Count == 0)
				{
					list.Add(cAMShapeTool);
					list2.Add(list4.ToList());
					list3.Add(list5.ToList());
					list4.Clear();
					list5.Clear();
					cAMShapeTool = null;
					unitPoint_ = UnitPoint.Empty;
					list_3 = null;
					list_2.RemoveAt(0);
					j--;
					continue;
				}
				CAMShapeTool camshapeTool_2 = cAMShapeTool5;
				cAMShapeTool = camshapeTool_2;
				ConnectPartCommandHelper.SetOuterCloseShapeDirection(ref camshapeTool_2);
				list5.AddRange(list12);
				ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, cAMShapeTool3);
				ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, cAMShapeTool4);
				WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
				wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool3);
				wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool4);
				ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, camshapeTool_2);
				list_2.RemoveRange(j, 2);
				if (list_2.Count > j)
				{
					list_2.Insert(j, camshapeTool_2);
				}
				else
				{
					list_2.Add(camshapeTool_2);
				}
				j--;
				list4.Add(cAMShapeTool4);
				unitPoint_ = cAMShapeTool4.CenterOfGravityPoint;
				list_3 = method_9(camshapeTool_2, list12, cAMShapeTool4.BoundingBoxCenter);
			}
			else if (!flag)
			{
				if (cAMShapeTool != null)
				{
					method_8(cAMShapeTool3, list6, list7, list8, list9, bool_3: true);
					list.Add(cAMShapeTool);
					list2.Add(list4.ToList());
					list3.Add(list5.ToList());
				}
				list4.Clear();
				list5.Clear();
				cAMShapeTool = null;
				unitPoint_ = UnitPoint.Empty;
				list_3 = null;
			}
			ConnectPartTaskContext.ReportProgress((double)(count - list_2.Count) / (double)count * 100.0, string.Empty, string.Empty);
		}
		if (list4.Count > 0 && cAMShapeTool != null)
		{
			list.Add(cAMShapeTool);
			list2.Add(list4);
			list3.Add(list5);
		}
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			List<LineTool> list_6 = list3[num3];
			partConnectionEventArgs_0.IsNewPart = true;
			Dictionary<string, UndoRedoPartConnectionData> dictionary2 = null;
			List<CAMShapeTool> list13 = list2[num3];
			int int_0 = list13[0].CommoncutGroupId;
			if (int_0 != CommonConstants.DefaultCommonCutGroupId)
			{
				IEnumerable<KeyValuePair<CAMShapeTool, int>> enumerable = dictionary.Where((KeyValuePair<CAMShapeTool, int> keyValuePair_0) => keyValuePair_0.Key.CommoncutGroupId == int_0);
				dictionary2 = new Dictionary<string, UndoRedoPartConnectionData>();
				foreach (KeyValuePair<CAMShapeTool, int> item in enumerable)
				{
					dictionary2[item.Key.UniqueID] = new UndoRedoPartConnectionData
					{
						Camshape = item.Key,
						CommonCutGroupId = item.Value
					};
				}
			}
			method_19(list[num3], list2[num3], list_6, dictionary2);
		}
		CurrentCanvas.DataModel.RemoveSelectedObjects();
		CurrentCanvas.Dispatcher.EnsureUIThread(() =>
		{
			CurrentCanvas.DoInvalidate();
		});
	}

	[Obsolete]
	private void method_13(List<CAMShapeTool> list_2)
	{
		CAMShapeTool cAMShapeTool = null;
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		List<List<CAMShapeTool>> list2 = new List<List<CAMShapeTool>>();
		List<List<LineTool>> list3 = new List<List<LineTool>>();
		bool flag = false;
		List<CAMShapeTool> list4 = new List<CAMShapeTool>();
		List<LineTool> list5 = new List<LineTool>();
		int count = list_2.Count;
		UnitPoint unitPoint_ = UnitPoint.Empty;
		List<IDrawObject> list_3 = null;
		list_2 = method_6(list_2);
		List<CloseShapeTool> list6 = new List<CloseShapeTool>();
		List<CloseShapeTool> list7 = new List<CloseShapeTool>();
		List<CloseShapeTool> list8 = new List<CloseShapeTool>();
		List<CloseShapeTool> list9 = new List<CloseShapeTool>();
		bool flag2 = true;
		for (int i = 0; i < list_2.Count - 1; i++)
		{
			method_14();
			CAMShapeTool cAMShapeTool2 = list_2[i];
			CAMShapeTool cAMShapeTool3 = list_2[i + 1];
			if (ConnectPartCommandHelper.IsSameCommonCutGroupId(cAMShapeTool2, cAMShapeTool3))
			{
				if (cAMShapeTool != null)
				{
					list.Add(cAMShapeTool);
					list2.Add(list4.ToList());
					list3.Add(list5.ToList());
					list4.Clear();
					list5.Clear();
					cAMShapeTool = null;
				}
				continue;
			}
			if (list4.Count == 0)
			{
				list4.Add(list_2[i]);
			}
			CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer;
			CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer;
			List<CAMShapeTool> list10 = new List<CAMShapeTool>();
			List<List<LineTool>> list11 = new List<List<LineTool>>();
			method_5(closedShapeOuterLayer, closedShapeOuterLayer2, list_3, unitPoint_, out var list_4, out var list_5);
			for (int j = 0; j < list_4.Count; j++)
			{
				IDrawObject drawObject = list_4[j];
				if (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
				{
					continue;
				}
				for (int k = 0; k < list_5.Count; k++)
				{
					IDrawObject drawObject2 = list_5[k];
					if (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
					{
						method_20(drawObject, drawObject2, out var unitPoint_2, out var unitPoint_3);
						CAMShapeTool camshapeTool_ = null;
						LineTool lineTool_ = null;
						LineTool lineTool_2 = null;
						if (flag = method_16(closedShapeOuterLayer, closedShapeOuterLayer2, drawObject, drawObject2, unitPoint_2, unitPoint_3, list_2.Skip(2).ToList(), out camshapeTool_, out lineTool_, out lineTool_2))
						{
							camshapeTool_.DrawingFillColor = cAMShapeTool2.DrawingFillColor;
							ConnectPartCommandHelper.UpdateCommonCutGroupId(CurrentCanvas as WPFCamCanvas, camshapeTool_, cAMShapeTool2, cAMShapeTool3);
							list10.Add(camshapeTool_);
							list11.Add(new List<LineTool> { lineTool_, lineTool_2 });
						}
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (list10.Count > 0)
			{
				cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.Area();
				cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.Area();
				CAMShapeTool cAMShapeTool4 = list10.OrderBy((CAMShapeTool cAMShapeTool5) => cAMShapeTool5.CAMShapeParam.ClosedShapeOuterLayer.Area()).First();
				int index = list10.IndexOf(cAMShapeTool4);
				List<LineTool> list12 = list11[index];
				while (list10.Count > 0 && !method_8(cAMShapeTool4, list6, list7, list8, list9, bool_3: false))
				{
					list10.RemoveAt(index);
					list11.RemoveAt(index);
					if (list10.Count == 0)
					{
						break;
					}
					cAMShapeTool4 = list10.OrderBy((CAMShapeTool cAMShapeTool5) => cAMShapeTool5.CAMShapeParam.ClosedShapeOuterLayer.Area()).First();
					index = list10.IndexOf(cAMShapeTool4);
					list12 = list11[index];
				}
				if (list10.Count == 0)
				{
					method_8(cAMShapeTool2, list6, list7, list8, list9, bool_3: true);
					list.Add(cAMShapeTool);
					list2.Add(list4.ToList());
					list3.Add(list5.ToList());
					list4.Clear();
					list5.Clear();
					cAMShapeTool = null;
					unitPoint_ = UnitPoint.Empty;
					list_3 = null;
					list_2.RemoveAt(0);
					i--;
					continue;
				}
				CAMShapeTool camshapeTool_2 = cAMShapeTool4;
				cAMShapeTool = camshapeTool_2;
				ConnectPartCommandHelper.SetOuterCloseShapeDirection(ref camshapeTool_2);
				list5.AddRange(list12);
				ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, cAMShapeTool2);
				ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, cAMShapeTool3);
				WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
				wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool2);
				wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool3);
				ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, camshapeTool_2);
				list_2.RemoveRange(i, 2);
				if (list_2.Count > i)
				{
					list_2.Insert(i, camshapeTool_2);
				}
				else
				{
					list_2.Add(camshapeTool_2);
				}
				i--;
				list4.Add(cAMShapeTool3);
				unitPoint_ = cAMShapeTool3.CenterOfGravityPoint;
				list_3 = method_9(camshapeTool_2, list12, cAMShapeTool3.BoundingBoxCenter);
				if (flag2)
				{
					list6.AddRange(cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
					list7.AddRange(cAMShapeTool2.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
					list8.AddRange(cAMShapeTool2.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
					list9.AddRange(cAMShapeTool2.CAMShapeParam.CommonCutObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone() as CloseShapeTool));
					flag2 = false;
				}
				list6.AddRange(cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
				list7.AddRange(cAMShapeTool3.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
				list8.AddRange(cAMShapeTool3.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
				list9.AddRange(cAMShapeTool3.CAMShapeParam.CommonCutObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone() as CloseShapeTool));
				if (i + 1 == list_2.Count - 1 && !method_8(camshapeTool_2, list6, list7, list8, list9, bool_3: true))
				{
					method_8(cAMShapeTool2, list6, list7, list8, list9, bool_3: true);
					camshapeTool_2 = cAMShapeTool2;
				}
			}
			else if (!flag)
			{
				if (cAMShapeTool != null)
				{
					method_8(cAMShapeTool2, list6, list7, list8, list9, bool_3: true);
					list.Add(cAMShapeTool);
					list2.Add(list4.ToList());
					list3.Add(list5.ToList());
				}
				list4.Clear();
				list5.Clear();
				cAMShapeTool = null;
				unitPoint_ = UnitPoint.Empty;
				list_3 = null;
			}
			ConnectPartTaskContext.ReportProgress((double)(count - list_2.Count) / (double)count * 100.0, string.Empty, string.Empty);
		}
		if (list4.Count > 0 && cAMShapeTool != null)
		{
			list.Add(cAMShapeTool);
			list2.Add(list4);
			list3.Add(list5);
		}
		for (int num = 0; num < list.Count; num++)
		{
			List<LineTool> list_6 = list3[num];
			partConnectionEventArgs_0.IsNewPart = true;
			method_19(list[num], list2[num], list_6);
		}
		CurrentCanvas.DataModel.RemoveSelectedObjects();
		CurrentCanvas.Dispatcher.EnsureUIThread(() =>
		{
			CurrentCanvas.DoInvalidate();
		});
	}

	private void method_14()
	{
		if (ConnectPartTaskContext.CancellationToken.IsCancellationRequested)
		{
			ConnectPartTaskContext.CancellationToken.ThrowIfCancellationRequested();
		}
	}

	[Obsolete]
	private bool method_15(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_1, UnitPoint unitPoint_2, out CAMShapeTool camshapeTool_2, out LineTool lineTool_1, out LineTool lineTool_2)
	{
		double offsetValue = LineOffset;
		camshapeTool_2 = null;
		lineTool_1 = null;
		lineTool_2 = null;
		List<LineTool> connectingLinesFromPoints = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(unitPoint_1, unitPoint_2, offsetValue);
		LineTool lineTool = connectingLinesFromPoints[0];
		LineTool lineTool2 = connectingLinesFromPoints[1];
		LineParameter lineToConnect = ConnectPartCommandHelper.GetLineToConnect(idrawObject_0, idrawObject_1, lineTool.LineParam, unitPoint_1, unitPoint_2, ref offsetValue);
		LineParameter lineToConnect2 = ConnectPartCommandHelper.GetLineToConnect(idrawObject_1, idrawObject_0, lineTool2.LineParam, unitPoint_2, unitPoint_1, ref offsetValue);
		LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect) as LineTool;
		LineTool lineTool4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect2) as LineTool;
		if (!lineToConnect.StartPoint.EqualsInPrecision4(lineToConnect2.EndPoint) && !lineToConnect.EndPoint.EqualsInPrecision4(lineToConnect2.StartPoint))
		{
			List<IDrawObject> list = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
			list.Remove(idrawObject_0);
			List<IDrawObject> list2 = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
			list2.Remove(idrawObject_1);
			if (!IsLineSelfIntersecting(list, lineTool3.LineParam) && !IsLineSelfIntersecting(list, lineTool4.LineParam))
			{
				if (!IsLineSelfIntersecting(list2, lineTool3.LineParam) && !IsLineSelfIntersecting(list2, lineTool4.LineParam))
				{
					List<CAMShapeTool> list3 = CurrentCanvas.DataModel.DrawingObjects.Cast<CAMShapeTool>().ToList();
					list3.Remove(camshapeTool_0);
					list3.Remove(camshapeTool_1);
					int num = 0;
					while (true)
					{
						if (num < list3.Count)
						{
							List<IDrawObject> drawingObjects = list3[num].CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
							if (IsLineSelfIntersecting(drawingObjects, lineTool3.LineParam) || IsLineSelfIntersecting(drawingObjects, lineTool4.LineParam))
							{
								break;
							}
							num++;
							continue;
						}
						List<IDrawObject> list4 = ConnectPartCommandHelper.UpdateShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, idrawObject_0, lineTool3, lineTool4);
						List<IDrawObject> collection = ConnectPartCommandHelper.UpdateShape(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer, idrawObject_1, lineTool4, lineTool3);
						list4.AddRange(collection);
						list4.Add(lineTool3);
						list4.Add(lineTool4);
						List<CloseShapeTool> list5 = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool).ToList();
						list5.AddRange(camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool).ToList());
						List<CloseShapeTool> list6 = camshapeTool_0.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool).ToList();
						list6.AddRange(camshapeTool_1.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool).ToList());
						List<CloseShapeTool> list7 = camshapeTool_0.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool).ToList();
						list7.AddRange(camshapeTool_1.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool).ToList());
						List<CloseShapeTool> list8 = camshapeTool_0.CAMShapeParam.CommonCutObjects.Select((IDrawObject drawObject) => drawObject.Clone() as CloseShapeTool).ToList();
						list8.AddRange(camshapeTool_1.CAMShapeParam.CommonCutObjects.Select((IDrawObject drawObject) => drawObject.Clone() as CloseShapeTool).ToList());
						List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list4);
						if (closeShapes != null && closeShapes.Count != 0)
						{
							closeShapes.AddRange(list5);
							camshapeTool_2 = CAMShapeTool.CreateCAMShape(closeShapes, list6, list7, list8);
							if (camshapeTool_2 == null)
							{
								return false;
							}
							camshapeTool_2.UniqueID = IDrawObject.GenerateNewID("CAM");
							lineTool_1 = lineTool3;
							lineTool_2 = lineTool4;
							return true;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	[Obsolete]
	private bool method_16(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_1, UnitPoint unitPoint_2, List<CAMShapeTool> list_2, out CAMShapeTool camshapeTool_0, out LineTool lineTool_1, out LineTool lineTool_2)
	{
		double offsetValue = LineOffset;
		camshapeTool_0 = null;
		lineTool_1 = null;
		lineTool_2 = null;
		List<LineTool> connectingLinesFromPoints = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(unitPoint_1, unitPoint_2, offsetValue);
		LineTool lineTool = connectingLinesFromPoints[0];
		LineTool lineTool2 = connectingLinesFromPoints[1];
		LineParameter lineToConnect = ConnectPartCommandHelper.GetLineToConnect(idrawObject_0, idrawObject_1, lineTool.LineParam, unitPoint_1, unitPoint_2, ref offsetValue);
		LineParameter lineToConnect2 = ConnectPartCommandHelper.GetLineToConnect(idrawObject_1, idrawObject_0, lineTool2.LineParam, unitPoint_2, unitPoint_1, ref offsetValue);
		LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect) as LineTool;
		LineTool lineTool4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect2) as LineTool;
		if (!lineToConnect.StartPoint.EqualsInPrecision4(lineToConnect2.EndPoint) && !lineToConnect.EndPoint.EqualsInPrecision4(lineToConnect2.StartPoint))
		{
			List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
			list.Remove(idrawObject_0);
			List<IDrawObject> list2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.ToList();
			list2.Remove(idrawObject_1);
			if (!IsLineSelfIntersecting(list, lineTool3.LineParam) && !IsLineSelfIntersecting(list, lineTool4.LineParam))
			{
				if (!IsLineSelfIntersecting(list2, lineTool3.LineParam) && !IsLineSelfIntersecting(list2, lineTool4.LineParam))
				{
					int num = 0;
					while (true)
					{
						if (num < list_2.Count)
						{
							List<IDrawObject> drawingObjects = list_2[num].CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
							if (IsLineSelfIntersecting(drawingObjects, lineTool3.LineParam) || IsLineSelfIntersecting(drawingObjects, lineTool4.LineParam))
							{
								break;
							}
							num++;
							continue;
						}
						List<IDrawObject> list3 = ConnectPartCommandHelper.UpdateShape(closeShapeTool_0, idrawObject_0, lineTool3, lineTool4);
						List<IDrawObject> collection = ConnectPartCommandHelper.UpdateShape(closeShapeTool_1, idrawObject_1, lineTool4, lineTool3);
						list3.Add(lineTool3);
						list3.AddRange(collection);
						list3.Add(lineTool4);
						List<IDrawObject> drawingObjects2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
						closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
						CloseShapeTool closeShapeTool = closeShapeTool_0.Clone() as CloseShapeTool;
						closeShapeTool.CloseShapeParam.DrawingObjects = list3;
						closeShapeTool_0.CloseShapeParam.DrawingObjects = drawingObjects2;
						camshapeTool_0 = CAMShapeTool.CreateCAMShape(new List<CloseShapeTool> { closeShapeTool }, null, null);
						if (camshapeTool_0 == null)
						{
							return false;
						}
						camshapeTool_0.UniqueID = IDrawObject.GenerateNewID("CAM");
						lineTool_1 = lineTool3;
						lineTool_2 = lineTool4;
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private bool method_17(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_1, UnitPoint unitPoint_2, List<CAMShapeTool> list_2, out CAMShapeTool camshapeTool_2, out LineTool lineTool_1, out LineTool lineTool_2)
	{
		double offsetValue = LineOffset;
		camshapeTool_2 = null;
		lineTool_1 = null;
		lineTool_2 = null;
		List<LineTool> connectingLinesFromPoints = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(unitPoint_1, unitPoint_2, offsetValue);
		LineTool lineTool = connectingLinesFromPoints[0];
		LineTool lineTool2 = connectingLinesFromPoints[1];
		LineParameter lineToConnect = ConnectPartCommandHelper.GetLineToConnect(idrawObject_0, idrawObject_1, lineTool.LineParam, unitPoint_1, unitPoint_2, ref offsetValue);
		LineParameter lineToConnect2 = ConnectPartCommandHelper.GetLineToConnect(idrawObject_1, idrawObject_0, lineTool2.LineParam, unitPoint_2, unitPoint_1, ref offsetValue);
		LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect) as LineTool;
		LineTool lineTool4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect2) as LineTool;
		if (!lineToConnect.StartPoint.EqualsInPrecision4(lineToConnect2.EndPoint) && !lineToConnect.EndPoint.EqualsInPrecision4(lineToConnect2.StartPoint))
		{
			CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
			CloseShapeTool closedShapeOuterLayer2 = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
			List<IDrawObject> list = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
			list.Remove(idrawObject_0);
			List<IDrawObject> list2 = closedShapeOuterLayer2.CloseShapeParam.DrawingObjects.ToList();
			list2.Remove(idrawObject_1);
			if (!IsLineSelfIntersecting(list, lineTool3.LineParam) && !IsLineSelfIntersecting(list, lineTool4.LineParam))
			{
				if (!IsLineSelfIntersecting(list2, lineTool3.LineParam) && !IsLineSelfIntersecting(list2, lineTool4.LineParam))
				{
					List<IDrawObject> drawingObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList();
					if (!IsLineSelfIntersecting(drawingObjects, lineTool3.LineParam) && !IsLineSelfIntersecting(drawingObjects, lineTool4.LineParam))
					{
						List<CAMShapeTool> list_3 = CurrentCanvas.DataModel.DrawingObjects.Cast<CAMShapeTool>().ToList();
						list_2.ForEach((CAMShapeTool item) =>
						{
							list_3.Remove(item);
						});
						list_3.Remove(camshapeTool_0);
						list_3.Remove(camshapeTool_1);
						int num = 0;
						while (true)
						{
							if (num < list_3.Count)
							{
								List<IDrawObject> drawingObjects2 = list_3[num].CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
								if (IsLineSelfIntersecting(drawingObjects2, lineTool3.LineParam) || IsLineSelfIntersecting(drawingObjects2, lineTool4.LineParam))
								{
									break;
								}
								num++;
								continue;
							}
							List<IDrawObject> list3 = ConnectPartCommandHelper.UpdateShape(closedShapeOuterLayer, idrawObject_0, lineTool3, lineTool4);
							List<IDrawObject> collection = ConnectPartCommandHelper.UpdateShape(closedShapeOuterLayer2, idrawObject_1, lineTool4, lineTool3);
							list3.Add(lineTool3);
							list3.AddRange(collection);
							list3.Add(lineTool4);
							List<IDrawObject> drawingObjects3 = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
							closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
							CloseShapeTool closeShapeTool = closedShapeOuterLayer.Clone() as CloseShapeTool;
							closeShapeTool.CloseShapeParam.DrawingObjects = list3;
							closedShapeOuterLayer.CloseShapeParam.DrawingObjects = drawingObjects3;
							camshapeTool_2 = CAMShapeTool.CreateCAMShape(new List<CloseShapeTool> { closeShapeTool }, null, null);
							if (camshapeTool_2 == null)
							{
								return false;
							}
							camshapeTool_2.UniqueID = IDrawObject.GenerateNewID("CAM");
							lineTool_1 = lineTool3;
							lineTool_2 = lineTool4;
							return true;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private bool method_18(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_1, UnitPoint unitPoint_2, out CAMShapeTool camshapeTool_2, out LineTool lineTool_1, out LineTool lineTool_2)
	{
		double offsetValue = LineOffset;
		camshapeTool_2 = null;
		lineTool_1 = null;
		lineTool_2 = null;
		List<LineTool> connectingLinesFromPoints = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(unitPoint_1, unitPoint_2, offsetValue);
		LineTool lineTool = connectingLinesFromPoints[0];
		LineTool lineTool2 = connectingLinesFromPoints[1];
		LineParameter lineToConnect = ConnectPartCommandHelper.GetLineToConnect(idrawObject_0, idrawObject_1, lineTool.LineParam, unitPoint_1, unitPoint_2, ref offsetValue);
		LineParameter lineToConnect2 = ConnectPartCommandHelper.GetLineToConnect(idrawObject_1, idrawObject_0, lineTool2.LineParam, unitPoint_2, unitPoint_1, ref offsetValue);
		LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect) as LineTool;
		LineTool lineTool4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect2) as LineTool;
		if (!lineToConnect.StartPoint.EqualsInPrecision4(lineToConnect2.EndPoint) && !lineToConnect.EndPoint.EqualsInPrecision4(lineToConnect2.StartPoint))
		{
			CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
			CloseShapeTool closedShapeOuterLayer2 = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
			List<IDrawObject> list = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
			list.Remove(idrawObject_0);
			List<IDrawObject> list2 = closedShapeOuterLayer2.CloseShapeParam.DrawingObjects.ToList();
			list2.Remove(idrawObject_1);
			if (!IsLineSelfIntersecting(list, lineTool3.LineParam) && !IsLineSelfIntersecting(list, lineTool4.LineParam))
			{
				if (!IsLineSelfIntersecting(list2, lineTool3.LineParam) && !IsLineSelfIntersecting(list2, lineTool4.LineParam))
				{
					List<IDrawObject> drawingObjects = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList();
					if (!IsLineSelfIntersecting(drawingObjects, lineTool3.LineParam) && !IsLineSelfIntersecting(drawingObjects, lineTool4.LineParam))
					{
						List<CAMShapeTool> list3 = CurrentCanvas.DataModel.DrawingObjects.Cast<CAMShapeTool>().ToList();
						list3.Remove(camshapeTool_0);
						list3.Remove(camshapeTool_1);
						int num = 0;
						while (true)
						{
							if (num < list3.Count)
							{
								List<IDrawObject> drawingObjects2 = list3[num].CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
								if (IsLineSelfIntersecting(drawingObjects2, lineTool3.LineParam) || IsLineSelfIntersecting(drawingObjects2, lineTool4.LineParam))
								{
									break;
								}
								num++;
								continue;
							}
							List<IDrawObject> list4 = ConnectPartCommandHelper.UpdateShape(closedShapeOuterLayer, idrawObject_0, lineTool3, lineTool4);
							List<IDrawObject> collection = ConnectPartCommandHelper.UpdateShape(closedShapeOuterLayer2, idrawObject_1, lineTool4, lineTool3);
							list4.Add(lineTool3);
							list4.AddRange(collection);
							list4.Add(lineTool4);
							List<IDrawObject> drawingObjects3 = closedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
							closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
							CloseShapeTool closeShapeTool = closedShapeOuterLayer.Clone() as CloseShapeTool;
							closeShapeTool.CloseShapeParam.DrawingObjects = list4;
							closedShapeOuterLayer.CloseShapeParam.DrawingObjects = drawingObjects3;
							camshapeTool_2 = CAMShapeTool.CreateCAMShape(new List<CloseShapeTool> { closeShapeTool }, null, null);
							if (camshapeTool_2 == null)
							{
								return false;
							}
							camshapeTool_2.UniqueID = IDrawObject.GenerateNewID("CAM");
							lineTool_1 = lineTool3;
							lineTool_2 = lineTool4;
							return true;
						}
						return false;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private void method_19(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_2, List<LineTool> list_3, Dictionary<string, UndoRedoPartConnectionData> dictionary_0 = null)
	{
		if (camshapeTool_0 == null)
		{
			return;
		}
		string fileName = (string)(camshapeTool_0.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
		new CCAImportExport().Save(new List<IDrawObject> { camshapeTool_0 }, fileName);
		List<LineTool> collection = new List<LineTool>();
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		foreach (CAMShapeTool item in list_2)
		{
			list.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, item, ref collection));
		}
		List<LineTool> list2 = new List<LineTool>();
		list2.AddRange(collection);
		list2.AddRange(list_3);
		CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnectionAutomatically(list_2, camshapeTool_0, dictionary_0));
		camshapeTool_0.IsSelected = false;
		CAMShapeTool camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
		WPFCamCanvas camCanvas = CurrentCanvas as WPFCamCanvas;
		ConnectedPartInfo connectedPartInfo_0 = PartPanelHelper.CreateConnectedPart(camshapeTool_1, list, list2, camCanvas);
		connectedPartInfo_0.NestedParts = 1;
		CurrentCanvas.Dispatcher.EnsureUIThread(() =>
		{
			camCanvas.PartsCollection.Add(connectedPartInfo_0);
		});
	}

	private static bool IsLineSelfIntersecting(IEnumerable<IDrawObject> drawingObjects, LineParameter lineParameter)
	{
		CollisionStatus collisionStatus = new CollisionStatus();
		foreach (IDrawObject drawingObject in drawingObjects)
		{
			switch (drawingObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
				collisionStatus = ShapeIntersectionHelperExtended.LineCurveIntersection(lineParameter, drawingObject.ShapeParam as CurveParameter, CommonConstants.IntersectionTestTolerance);
				break;
			case CommonEnums.eShape.Line:
				collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersection(drawingObject.ShapeParam as LineParameter, lineParameter, CommonConstants.LineIntersectionTestTolerance);
				break;
			case CommonEnums.eShape.Circle:
				collisionStatus = ShapeIntersectionHelperExtended.LineCircleIntersection(lineParameter, drawingObject.ShapeParam as CircleParameter, CommonConstants.IntersectionTestTolerance);
				break;
			case CommonEnums.eShape.Arc:
			{
				CurveParameter curveParameter = (drawingObject.ShapeParam as ArcParameter).GetCurveParameter();
				collisionStatus = ShapeIntersectionHelperExtended.LineCurveIntersection(lineParameter, curveParameter, CommonConstants.IntersectionTestTolerance);
				break;
			}
			default:
			{
				UnitPoint[] polylinePoints2 = drawingObject.GetPolylinePoints(isAllPoints: true);
				for (int j = 0; j < polylinePoints2.Length - 1; j++)
				{
					LineParameter fixedLine2 = new LineParameter(polylinePoints2[j], polylinePoints2[j + 1]);
					collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersection(fixedLine2, lineParameter, CommonConstants.LineIntersectionTestTolerance);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
				}
				break;
			}
			case CommonEnums.eShape.PolyLine:
			{
				PolyLineTool polyLineTool = drawingObject as PolyLineTool;
				List<UnitPoint> polylinePoints = polyLineTool.PolyLineParam.PolylinePoints;
				for (int i = 0; i < polylinePoints.Count - 1; i++)
				{
					LineParameter fixedLine = new LineParameter(polylinePoints[i], polylinePoints[i + 1]);
					collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersection(fixedLine, lineParameter, CommonConstants.LineIntersectionTestTolerance);
					if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
					{
						break;
					}
				}
				break;
			}
			}
			if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
			{
				break;
			}
		}
		return collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection;
	}

	private void method_20(IDrawObject idrawObject_0, IDrawObject idrawObject_1, out UnitPoint unitPoint_1, out UnitPoint unitPoint_2)
	{
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			CurveParameter curveParam5 = idrawObject_0.ShapeParam as CurveParameter;
			switch (idrawObject_1.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter2 = idrawObject_1.ShapeParam as CurveParameter;
				unitPoint_1 = GetCurvePointToConnect(curveParam5, curveParameter2.CenterPoint);
				unitPoint_2 = GetCurvePointToConnect(curveParameter2, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParameter5 = idrawObject_1.ShapeParam as CircleParameter;
				unitPoint_1 = GetCurvePointToConnect(curveParam5, circleParameter5.CenterPoint);
				unitPoint_2 = GetCirclePointToConnect(circleParameter5, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParameter2 = idrawObject_1.ShapeParam as ArcParameter;
				unitPoint_1 = GetCurvePointToConnect(curveParam5, arcParameter2.CenterPoint);
				unitPoint_2 = GetArcPointToConnect(arcParameter2, unitPoint_1);
				break;
			}
			default:
				unitPoint_2 = smethod_0(idrawObject_1);
				unitPoint_1 = GetCurvePointToConnect(curveParam5, unitPoint_2);
				break;
			case CommonEnums.eShape.Ellipse:
			{
				EllipseParameter ellipseParameter3 = idrawObject_1.ShapeParam as EllipseParameter;
				unitPoint_1 = GetCurvePointToConnect(curveParam5, ellipseParameter3.CenterPoint);
				unitPoint_2 = GetEllipsePointToConnect(ellipseParameter3, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.PolyLine:
			{
				PolyLineParameter polylinePram7 = idrawObject_1.ShapeParam as PolyLineParameter;
				unitPoint_2 = GetPolyLinePointToConnect(polylinePram7, idrawObject_0);
				unitPoint_1 = GetCurvePointToConnect(curveParam5, unitPoint_2);
				break;
			}
			}
			break;
		}
		case CommonEnums.eShape.Line:
			unitPoint_1 = smethod_0(idrawObject_0);
			switch (idrawObject_1.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParam4 = idrawObject_1.ShapeParam as CurveParameter;
				unitPoint_2 = GetCurvePointToConnect(curveParam4, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParam2 = idrawObject_1.ShapeParam as CircleParameter;
				unitPoint_2 = GetCirclePointToConnect(circleParam2, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParam5 = idrawObject_1.ShapeParam as ArcParameter;
				unitPoint_2 = GetArcPointToConnect(arcParam5, unitPoint_1);
				break;
			}
			default:
			{
				LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
				double lineAngleR = LineHelper.LineAngleR(lineParameter.StartPoint, lineParameter.EndPoint, 0.0) + Math.PI / 2.0;
				unitPoint_2 = GetLinePointToConnect(idrawObject_1.ShapeParam as LineParameter, unitPoint_1, lineAngleR);
				double double_ = LineHelper.LineAngle(unitPoint_1, unitPoint_2) % 180.0;
				double double_2 = ConversionHelper.RadiansToDegrees(lineAngleR) % 180.0;
				if (!double_.EqualsInPrecision4(double_2))
				{
					UnitPoint unitPoint = smethod_0(idrawObject_1);
					LineParameter lineParameter2 = idrawObject_1.ShapeParam as LineParameter;
					double lineAngleR2 = LineHelper.LineAngleR(lineParameter2.StartPoint, lineParameter2.EndPoint, 0.0) + Math.PI / 2.0;
					UnitPoint linePointToConnect = GetLinePointToConnect(lineParameter, unitPoint, lineAngleR2);
					double double_3 = LineHelper.LineAngle(linePointToConnect, unitPoint) % 180.0;
					double double_4 = ConversionHelper.RadiansToDegrees(lineAngleR2) % 180.0;
					if (double_3.EqualsInPrecision4(double_4))
					{
						unitPoint_1 = linePointToConnect;
						unitPoint_2 = unitPoint;
					}
				}
				break;
			}
			case CommonEnums.eShape.Ellipse:
			{
				EllipseParameter ellipseParam4 = idrawObject_1.ShapeParam as EllipseParameter;
				unitPoint_2 = GetEllipsePointToConnect(ellipseParam4, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.PolyLine:
			{
				PolyLineParameter polylinePram6 = idrawObject_1.ShapeParam as PolyLineParameter;
				unitPoint_2 = GetPolyLinePointToConnect(polylinePram6, unitPoint_1);
				break;
			}
			}
			break;
		case CommonEnums.eShape.Circle:
		{
			CircleParameter circleParameter3 = idrawObject_0.ShapeParam as CircleParameter;
			switch (idrawObject_1.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParam3 = idrawObject_1.ShapeParam as CurveParameter;
				unitPoint_2 = GetCurvePointToConnect(curveParam3, circleParameter3.CenterPoint);
				unitPoint_1 = GetCirclePointToConnect(circleParameter3, unitPoint_2);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParameter4 = idrawObject_1.ShapeParam as CircleParameter;
				unitPoint_1 = GetCirclePointToConnect(circleParameter3, circleParameter4.CenterPoint);
				unitPoint_2 = GetCirclePointToConnect(circleParameter4, circleParameter3.CenterPoint);
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParam4 = idrawObject_1.ShapeParam as ArcParameter;
				unitPoint_2 = GetArcPointToConnect(arcParam4, circleParameter3.CenterPoint);
				unitPoint_1 = GetCirclePointToConnect(circleParameter3, unitPoint_2);
				break;
			}
			default:
				unitPoint_2 = smethod_0(idrawObject_1);
				unitPoint_1 = GetCirclePointToConnect(circleParameter3, unitPoint_2);
				break;
			case CommonEnums.eShape.Ellipse:
			{
				EllipseParameter ellipseParam3 = idrawObject_1.ShapeParam as EllipseParameter;
				unitPoint_2 = GetEllipsePointToConnect(ellipseParam3, circleParameter3.CenterPoint);
				unitPoint_1 = GetCirclePointToConnect(circleParameter3, unitPoint_2);
				break;
			}
			case CommonEnums.eShape.PolyLine:
			{
				PolyLineParameter polylinePram5 = idrawObject_1.ShapeParam as PolyLineParameter;
				unitPoint_2 = GetPolyLinePointToConnect(polylinePram5, idrawObject_0);
				unitPoint_1 = GetCirclePointToConnect(circleParameter3, unitPoint_2);
				break;
			}
			}
			break;
		}
		case CommonEnums.eShape.Arc:
		{
			ArcParameter arcParam3 = idrawObject_0.ShapeParam as ArcParameter;
			switch (idrawObject_1.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter = idrawObject_1.ShapeParam as CurveParameter;
				unitPoint_1 = GetArcPointToConnect(arcParam3, curveParameter.CenterPoint);
				unitPoint_2 = GetCurvePointToConnect(curveParameter, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParameter2 = idrawObject_1.ShapeParam as CircleParameter;
				unitPoint_1 = GetArcPointToConnect(arcParam3, circleParameter2.CenterPoint);
				unitPoint_2 = GetCirclePointToConnect(circleParameter2, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParameter = idrawObject_1.ShapeParam as ArcParameter;
				unitPoint_1 = GetArcPointToConnect(arcParam3, arcParameter.CenterPoint);
				unitPoint_2 = GetArcPointToConnect(arcParameter, unitPoint_1);
				break;
			}
			default:
				unitPoint_2 = smethod_0(idrawObject_1);
				unitPoint_1 = GetArcPointToConnect(arcParam3, unitPoint_2);
				break;
			case CommonEnums.eShape.Ellipse:
			{
				EllipseParameter ellipseParameter2 = idrawObject_1.ShapeParam as EllipseParameter;
				unitPoint_1 = GetArcPointToConnect(arcParam3, ellipseParameter2.CenterPoint);
				unitPoint_2 = GetEllipsePointToConnect(ellipseParameter2, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.PolyLine:
			{
				PolyLineParameter polylinePram4 = idrawObject_1.ShapeParam as PolyLineParameter;
				unitPoint_2 = GetPolyLinePointToConnect(polylinePram4, idrawObject_0);
				unitPoint_1 = GetArcPointToConnect(arcParam3, unitPoint_2);
				break;
			}
			}
			break;
		}
		default:
			unitPoint_1 = UnitPoint.Null;
			unitPoint_2 = UnitPoint.Null;
			break;
		case CommonEnums.eShape.Ellipse:
		{
			EllipseParameter ellipseParameter = idrawObject_0.ShapeParam as EllipseParameter;
			switch (idrawObject_1.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParam2 = idrawObject_1.ShapeParam as CurveParameter;
				unitPoint_2 = GetCurvePointToConnect(curveParam2, ellipseParameter.CenterPoint);
				unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, unitPoint_2);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParameter = idrawObject_1.ShapeParam as CircleParameter;
				unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, circleParameter.CenterPoint);
				unitPoint_2 = GetCirclePointToConnect(circleParameter, ellipseParameter.CenterPoint);
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParam2 = idrawObject_1.ShapeParam as ArcParameter;
				unitPoint_2 = GetArcPointToConnect(arcParam2, ellipseParameter.CenterPoint);
				unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, unitPoint_2);
				break;
			}
			default:
				unitPoint_2 = smethod_0(idrawObject_1);
				unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, unitPoint_2);
				break;
			case CommonEnums.eShape.Ellipse:
			{
				EllipseParameter ellipseParam2 = idrawObject_1.ShapeParam as EllipseParameter;
				unitPoint_2 = GetEllipsePointToConnect(ellipseParam2, ellipseParameter.CenterPoint);
				unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, unitPoint_2);
				break;
			}
			case CommonEnums.eShape.PolyLine:
			{
				PolyLineParameter polylinePram3 = idrawObject_1.ShapeParam as PolyLineParameter;
				unitPoint_2 = GetPolyLinePointToConnect(polylinePram3, idrawObject_0);
				unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, unitPoint_2);
				break;
			}
			}
			break;
		}
		case CommonEnums.eShape.PolyLine:
		{
			PolyLineParameter polylinePram = idrawObject_0.ShapeParam as PolyLineParameter;
			unitPoint_1 = GetPolyLinePointToConnect(polylinePram, idrawObject_1);
			switch (idrawObject_1.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParam = idrawObject_1.ShapeParam as CurveParameter;
				unitPoint_2 = GetCurvePointToConnect(curveParam, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParam = idrawObject_1.ShapeParam as CircleParameter;
				unitPoint_2 = GetCirclePointToConnect(circleParam, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParam = idrawObject_1.ShapeParam as ArcParameter;
				unitPoint_2 = GetArcPointToConnect(arcParam, unitPoint_1);
				break;
			}
			default:
				unitPoint_2 = smethod_0(idrawObject_1);
				unitPoint_1 = GetPolyLinePointToConnect(polylinePram, unitPoint_2);
				break;
			case CommonEnums.eShape.Ellipse:
			{
				EllipseParameter ellipseParam = idrawObject_1.ShapeParam as EllipseParameter;
				unitPoint_2 = GetEllipsePointToConnect(ellipseParam, unitPoint_1);
				break;
			}
			case CommonEnums.eShape.PolyLine:
			{
				PolyLineParameter polylinePram2 = idrawObject_1.ShapeParam as PolyLineParameter;
				unitPoint_2 = GetPolyLinePointToConnect(polylinePram2, unitPoint_1);
				break;
			}
			}
			break;
		}
		}
	}

	private static UnitPoint smethod_0(IDrawObject idrawObject_0)
	{
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Line:
		{
			LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
			return new UnitPoint(LineHelper.LineMidpointWhole(lineParameter.StartPoint, lineParameter.EndPoint));
		}
		default:
			return UnitPoint.Null;
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Curve:
		{
			if (idrawObject_0 is CurveTool)
			{
				CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
				return curveParameter.ArcCenter;
			}
			ArcParameter arcParameter = idrawObject_0.ShapeParam as ArcParameter;
			return arcParameter.ArcCenter;
		}
		}
	}

	private static UnitPoint GetCirclePointToConnect(CircleParameter circleParam, UnitPoint referancePoint)
	{
		double double_ = LineHelper.LineAngleR(circleParam.CenterPoint, referancePoint, 0.0);
		return CircleHelper.PointOnCircle(circleParam.CenterPoint, circleParam.Radius, double_);
	}

	private static UnitPoint GetEllipsePointToConnect(EllipseParameter ellipseParam, UnitPoint referancePoint)
	{
		double angleR = LineHelper.LineAngleR(ellipseParam.CenterPoint, referancePoint, 0.0);
		return EllipseHelper.GetPointOnEllipseUsingLinearEqn(ellipseParam, angleR);
	}

	private static UnitPoint GetArcPointToConnect(ArcParameter arcParam, UnitPoint referancePoint)
	{
		double angle = LineHelper.LineAngle(arcParam.CenterPoint, referancePoint);
		if (arcParam.IsAngleOnArc(angle, 0.1))
		{
			double double_ = ConversionHelper.DegressToRadians(angle);
			return CircleHelper.PointOnCircle(arcParam.CenterPoint, arcParam.Radius, double_);
		}
		return arcParam.ArcCenter;
	}

	private static UnitPoint GetCurvePointToConnect(CurveParameter curveParam, UnitPoint referancePoint)
	{
		double angle = LineHelper.LineAngle(curveParam.CenterPoint, referancePoint);
		if (curveParam.IsAngleOnCurve(angle, 0.1))
		{
			double double_ = ConversionHelper.DegressToRadians(angle);
			return CircleHelper.PointOnCircle(curveParam.CenterPoint, curveParam.Radius, double_);
		}
		return curveParam.ArcCenter;
	}

	private UnitPoint GetLinePointToConnect(LineParameter lineParam, UnitPoint referancePoint, double lineAngleR)
	{
		double sheetWidth = CurrentCanvas.ConfigurationSettings.SheetWidth;
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(referancePoint, lineAngleR, sheetWidth, bool_0: false);
		UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(referancePoint, lineAngleR, 0.0 - sheetWidth, bool_0: false);
		UnitPoint result = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, lineParam.StartPoint, lineParam.EndPoint);
		if (result.IsEmpty)
		{
			return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
		}
		return result;
	}

	private UnitPoint GetPolyLinePointToConnect(PolyLineParameter polylinePram, UnitPoint referancePoint)
	{
		return polylinePram.PolylinePoints.OrderBy((UnitPoint unitPoint_1) => PointHelper.Distance(unitPoint_1, referancePoint)).First();
	}

	private UnitPoint GetPolyLinePointToConnect(PolyLineParameter polylinePram, IDrawObject object2)
	{
		List<UnitPoint> list = object2.GetPolylinePoints(isAllPoints: false).ToList();
		List<UnitPoint> polylinePoints = polylinePram.PolylinePoints;
		UnitPoint result = polylinePoints[0];
		double num = PointHelper.Distance(result, list[0]);
		for (int i = 0; i < polylinePoints.Count; i++)
		{
			UnitPoint unitPoint = polylinePoints[i];
			for (int j = 0; j < list.Count; j++)
			{
				double num2 = PointHelper.Distance(unitPoint, list[j]);
				if (num2 < num)
				{
					num = num2;
					result = unitPoint;
				}
			}
		}
		return result;
	}

	private List<CAMShapeTool> method_21(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		List<CAMShapeTool> list = ienumerable_0.ToList();
		CAMShapeTool cAMShapeTool = list[0];
		List<CAMShapeTool> list2 = new List<CAMShapeTool>();
		list2.Add(cAMShapeTool);
		List<CAMShapeTool> list3 = list2;
		list.RemoveAt(0);
		while (list.Count > 0)
		{
			int index = 0;
			CAMShapeTool cAMShapeTool2 = list[0];
			double num = PointHelper.Distance(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint);
			for (int i = 1; i < list.Count; i++)
			{
				CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
				CloseShapeTool closedShapeOuterLayer2 = list[i].CAMShapeParam.ClosedShapeOuterLayer;
				if (PointHelper.Distance(closedShapeOuterLayer2.CenterOfGravityPoint, closedShapeOuterLayer.CenterOfGravityPoint) < num)
				{
					index = i;
				}
			}
			cAMShapeTool2 = list[index];
			cAMShapeTool = cAMShapeTool2;
			list.RemoveAt(index);
			list3.Add(cAMShapeTool2);
		}
		return list3;
	}

	private static double smethod_1(double double_1, double double_2, double double_3, double double_4)
	{
		return double_1 * double_4 - double_3 * double_2;
	}

	private static double smethod_2(IList<UnitPoint> ilist_0)
	{
		if (ilist_0.Count < 3)
		{
			return 0.0;
		}
		double num = smethod_1(ilist_0[ilist_0.Count - 1].X, ilist_0[ilist_0.Count - 1].Y, ilist_0[0].X, ilist_0[0].Y);
		for (int i = 1; i < ilist_0.Count; i++)
		{
			num += smethod_1(ilist_0[i - 1].X, ilist_0[i - 1].Y, ilist_0[i].X, ilist_0[i].Y);
		}
		return Math.Abs(num) / 2.0;
	}

	private double method_22(CloseShapeTool closeShapeTool_0)
	{
		return smethod_2(closeShapeTool_0.PolylinePoints);
	}

	private double method_23(CloseShapeTool closeShapeTool_0)
	{
		double num = 0.0;
		foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			switch (drawingObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveParameter curveParameter = drawingObject.ShapeParam as CurveParameter;
				num += Math.PI * 2.0 * curveParameter.Radius * (curveParameter.SweepAngle / 360.0);
				break;
			}
			case CommonEnums.eShape.Line:
			{
				LineParameter lineParameter = drawingObject.ShapeParam as LineParameter;
				num += PointHelper.Distance(lineParameter.StartPoint, lineParameter.EndPoint);
				break;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleParameter circleParameter = drawingObject.ShapeParam as CircleParameter;
				num += Math.PI * 2.0 * circleParameter.Radius;
				break;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcParameter arcParameter = drawingObject.ShapeParam as ArcParameter;
				num += Math.PI * 2.0 * arcParameter.Radius * (arcParameter.SweepAngle / 360.0);
				break;
			}
			}
		}
		return num;
	}

	[CompilerGenerated]
	private void method_24()
	{
		ConnectPartTaskContext.CancelTask();
	}

	[CompilerGenerated]
	private static bool smethod_3(CAMShapeTool camshapeTool_0)
	{
		return !BevelShapeHelper.HasAnyBevelCloseShape(camshapeTool_0);
	}

	[CompilerGenerated]
	private void method_25()
	{
		method_1();
	}

	[CompilerGenerated]
	private static double smethod_4(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area();
	}

	[CompilerGenerated]
	private static double smethod_5(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area();
	}

	[CompilerGenerated]
	private void method_26()
	{
		CurrentCanvas.DoInvalidate();
	}

	[CompilerGenerated]
	private static int smethod_6(int int_0)
	{
		return int_0;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_7(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_8(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_9(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_10(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static double smethod_11(List<LineTool> list_2)
	{
		return list_2.Sum((LineTool lineTool_1) => lineTool_1.LineParam.Length);
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_12(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_13(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_14(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_15(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static double smethod_16(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area();
	}

	[CompilerGenerated]
	private static UndoRedoPartConnectionData smethod_17(KeyValuePair<string, UndoRedoPartConnectionData> keyValuePair_0)
	{
		return keyValuePair_0.Value;
	}

	[CompilerGenerated]
	private static int smethod_18(UndoRedoPartConnectionData undoRedoPartConnectionData_0)
	{
		return undoRedoPartConnectionData_0.CommonCutGroupId;
	}

	[CompilerGenerated]
	private static bool smethod_19(int int_0)
	{
		return int_0 != CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static int smethod_20(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CommoncutGroupId;
	}

	[CompilerGenerated]
	private static bool smethod_21(int int_0)
	{
		return int_0 != CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static bool smethod_22(UndoRedoPartConnectionData undoRedoPartConnectionData_0)
	{
		return undoRedoPartConnectionData_0.CommonCutGroupId != CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static int smethod_23(UndoRedoPartConnectionData undoRedoPartConnectionData_0)
	{
		return undoRedoPartConnectionData_0.CommonCutGroupId;
	}

	[CompilerGenerated]
	private static bool smethod_24(UndoRedoPartConnectionData undoRedoPartConnectionData_0)
	{
		return undoRedoPartConnectionData_0.CommonCutGroupId != CommonConstants.DefaultCommonCutGroupId;
	}

	[CompilerGenerated]
	private static int smethod_25(UndoRedoPartConnectionData undoRedoPartConnectionData_0)
	{
		return undoRedoPartConnectionData_0.CommonCutGroupId;
	}

	[CompilerGenerated]
	private void method_27()
	{
		CurrentCanvas.DoInvalidate();
	}

	[CompilerGenerated]
	private static double smethod_26(LineTool lineTool_1)
	{
		return lineTool_1.LineParam.Length;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_27(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_28(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_29(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_30(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static double smethod_31(List<LineTool> list_2)
	{
		return list_2.Sum((LineTool lineTool_1) => lineTool_1.LineParam.Length);
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_32(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_33(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_34(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_35(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static double smethod_36(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area();
	}

	[CompilerGenerated]
	private void method_28()
	{
		CurrentCanvas.DoInvalidate();
	}

	[CompilerGenerated]
	private static double smethod_37(LineTool lineTool_1)
	{
		return lineTool_1.LineParam.Length;
	}

	[CompilerGenerated]
	private static double smethod_38(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area();
	}

	[CompilerGenerated]
	private static double smethod_39(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Area();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_40(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_41(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_42(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_43(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_44(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_45(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_46(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_47(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private void method_29()
	{
		CurrentCanvas.DoInvalidate();
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_48(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_49(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_50(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_51(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_52(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_53(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_54(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_55(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone() as CloseShapeTool;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_56(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects;
	}

	[CompilerGenerated]
	private static IEnumerable<IDrawObject> smethod_57(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.CloseShapeParam.DrawingObjects;
	}
}
