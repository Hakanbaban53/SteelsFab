using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command;

public class DeletePartConnectionCommand_old : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class1961
	{
		public double double_0;

		public List<CAMShapeTool> list_0;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public List<LineTool> list_1;

		public DeletePartConnectionCommand_old deletePartConnectionCommand_old_0;

		public UnitPoint unitPoint_2;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_2(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.MoveShape(unitPoint_1);
		}

		public void method_3(LineTool lineTool_0)
		{
			list_1.Add(lineTool_0.Clone() as LineTool);
		}

		public void method_4(LineTool lineTool_0)
		{
			lineTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_5(LineTool lineTool_0)
		{
			lineTool_0.Move(unitPoint_1);
		}

		public bool method_6(LineTool lineTool_0)
		{
			return lineTool_0.PointInObject(deletePartConnectionCommand_old_0.CurrentCanvas, unitPoint_2);
		}
	}

	[CompilerGenerated]
	private sealed class Class1962
	{
		public double double_0;

		public List<CAMShapeTool> list_0;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public List<LineTool> list_1;

		public DeletePartConnectionCommand_old deletePartConnectionCommand_old_0;

		public UnitPoint unitPoint_2;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_2(CAMShapeTool camshapeTool_0)
		{
			camshapeTool_0.MoveShape(unitPoint_1);
		}

		public void method_3(LineTool lineTool_0)
		{
			list_1.Add(lineTool_0.Clone() as LineTool);
		}

		public void method_4(LineTool lineTool_0)
		{
			lineTool_0.RotateShape(double_0, unitPoint_0);
		}

		public void method_5(LineTool lineTool_0)
		{
			lineTool_0.Move(unitPoint_1);
		}

		public bool method_6(LineTool lineTool_0)
		{
			return lineTool_0.PointInObject(deletePartConnectionCommand_old_0.CurrentCanvas, unitPoint_2);
		}
	}

	[CompilerGenerated]
	private sealed class Class1963
	{
		public object object_0;

		public bool method_0(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.Data.Equals(object_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1964
	{
		public WPFCamCanvas camCanvas;
	}

	[CompilerGenerated]
	private sealed class Class1965
	{
		public Class1964 class1964_0;

		public CAMShapeTool camshapeTool_0;

		public ConnectedPartInfo connectedPartInfo_0;

		public bool method_0(IPartInfo ipartInfo_0)
		{
			return object.Equals(ipartInfo_0.Data, camshapeTool_0.Data);
		}

		public void method_1()
		{
			class1964_0.camCanvas.PartsCollection.Add(connectedPartInfo_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1966
	{
		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public void method_0(CloseShapeTool closeShapeTool_0)
		{
			list_0.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
		}

		public void method_1(CloseShapeTool closeShapeTool_0)
		{
			list_1.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
		}
	}

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_0;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_1;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_2;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_3;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_4;

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_5;

	public DeletePartConnectionCommand_old()
	{
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		ShowCommandStatus();
		if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
		{
			method_0(mousePoint);
			CurrentCanvas.DoInvalidate();
		}
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string empty = string.Empty;
		CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
		if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_CONNECTION_TO_DELETE");
		}
		CurrentCanvas.SetStatusBarMessage(empty, string_);
	}

	private void method_0(UnitPoint unitPoint_1)
	{
		CAMShapeTool cAMShapeTool = method_2(CurrentCanvas, unitPoint_1);
		if (cAMShapeTool == null)
		{
			return;
		}
		ConnectedPartInfo connectedPartInfo = method_4(cAMShapeTool.Data);
		if (connectedPartInfo == null)
		{
			return;
		}
		double double_0 = cAMShapeTool.RotationAngle;
		_ = cAMShapeTool.BoundingBox;
		List<CAMShapeTool> list_0 = new List<CAMShapeTool>();
		connectedPartInfo.RealCamShapes.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		});
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
		UnitPoint unitPoint_2 = default;
		ref UnitPoint reference = ref unitPoint_2;
		reference = new UnitPoint(boundingRectangle.Left + boundingRectangle.Width / 2.0, boundingRectangle.Top + boundingRectangle.Height / 2.0);
		list_0.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.RotateShape(double_0, unitPoint_2);
		});
		list_0.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.UpdateMeasurementsAndLocation();
		});
		boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
		UnitPoint unitPoint_3 = default;
		ref UnitPoint reference2 = ref unitPoint_3;
		reference2 = new UnitPoint(cAMShapeTool.BoundingBox.Left - boundingRectangle.Left, cAMShapeTool.BoundingBox.Top - boundingRectangle.Top);
		list_0.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.MoveShape(unitPoint_3);
		});
		list_0.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.UpdateMeasurementsAndLocation();
		});
		List<LineTool> lines = connectedPartInfo.Lines;
		List<LineTool> list_1 = new List<LineTool>();
		lines.ForEach((LineTool lineTool_0) =>
		{
			list_1.Add(lineTool_0.Clone() as LineTool);
		});
		list_1.ForEach((LineTool lineTool_0) =>
		{
			lineTool_0.RotateShape(double_0, unitPoint_2);
		});
		list_1.ForEach((LineTool lineTool_0) =>
		{
			lineTool_0.Move(unitPoint_3);
		});
		LineTool lineTool = list_1.FirstOrDefault((LineTool lineTool_0) => lineTool_0.PointInObject(CurrentCanvas, unitPoint_1));
		if (lineTool == null)
		{
			return;
		}
		int num = list_1.IndexOf(lineTool);
		if (num % 2 != 0)
		{
			num--;
		}
		list_1.RemoveAt(num);
		list_1.RemoveAt(num);
		List<CAMShapeTool> list = ConnectPartCommandHelper.DeletePartConnection(cAMShapeTool, connectedPartInfo);
		if (list.Count == 0)
		{
			return;
		}
		List<CAMShapeTool> list2 = method_5(list, list_1);
		if (list2 != null && list2.Count > 0)
		{
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				CutEdgeNotCutEdgeHelper.smethod_17(list2[num2]);
			}
		}
		ToolPath toolPath = (CurrentCanvas as WPFCamCanvas).ToolPath;
		int num3 = toolPath.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		if (num3 != -1)
		{
			toolPath.RemoveAt(num3);
		}
		CurrentCanvas.DataModel.DeleteObject(cAMShapeTool);
		CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, ((IEnumerable<IDrawObject>)list2).ToList());
		list2.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.IsSelected = false;
		});
		CurrentCanvas.DataModel.RemoveSelectedObjects();
		CurrentCanvas.DoInvalidate();
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private void method_1(UnitPoint unitPoint_1)
	{
		CAMShapeTool cAMShapeTool = method_2(CurrentCanvas, unitPoint_1);
		if (cAMShapeTool == null)
		{
			return;
		}
		ConnectedPartInfo connectedPartInfo = method_4(cAMShapeTool.Data);
		if (connectedPartInfo == null)
		{
			return;
		}
		double double_0 = cAMShapeTool.RotationAngle;
		_ = cAMShapeTool.BoundingBox;
		List<CAMShapeTool> list_0 = new List<CAMShapeTool>();
		connectedPartInfo.RealCamShapes.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			list_0.Add(camshapeTool_0.Clone() as CAMShapeTool);
		});
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
		UnitPoint unitPoint_2 = default;
		ref UnitPoint reference = ref unitPoint_2;
		reference = new UnitPoint(boundingRectangle.Left + boundingRectangle.Width / 2.0, boundingRectangle.Top + boundingRectangle.Height / 2.0);
		list_0.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.RotateShape(double_0, unitPoint_2);
		});
		list_0.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.UpdateMeasurementsAndLocation();
		});
		boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
		UnitPoint unitPoint_3 = default;
		ref UnitPoint reference2 = ref unitPoint_3;
		reference2 = new UnitPoint(cAMShapeTool.BoundingBox.Left - boundingRectangle.Left, cAMShapeTool.BoundingBox.Top - boundingRectangle.Top);
		list_0.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.MoveShape(unitPoint_3);
		});
		list_0.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			camshapeTool_0.UpdateMeasurementsAndLocation();
		});
		List<LineTool> lines = connectedPartInfo.Lines;
		List<LineTool> list_1 = new List<LineTool>();
		lines.ForEach((LineTool lineTool_0) =>
		{
			list_1.Add(lineTool_0.Clone() as LineTool);
		});
		list_1.ForEach((LineTool lineTool_0) =>
		{
			lineTool_0.RotateShape(double_0, unitPoint_2);
		});
		list_1.ForEach((LineTool lineTool_0) =>
		{
			lineTool_0.Move(unitPoint_3);
		});
		LineTool lineTool = list_1.FirstOrDefault((LineTool lineTool_0) => lineTool_0.PointInObject(CurrentCanvas, unitPoint_1));
		if (lineTool != null)
		{
			int num = list_1.IndexOf(lineTool);
			if (num % 2 != 0)
			{
				num--;
			}
			list_1.RemoveAt(num);
			list_1.RemoveAt(num);
			List<CAMShapeTool> list = method_5(list_0, list_1);
			CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			CurrentCanvas.DataModel.DeleteObject(cAMShapeTool);
			CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, ((IEnumerable<IDrawObject>)list).ToList());
			list.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				camshapeTool_0.IsSelected = false;
			});
			CurrentCanvas.DataModel.RemoveSelectedObjects();
			CurrentCanvas.DoInvalidate();
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}
	}

	private CAMShapeTool method_2(WPFCommonCanvas wpfcommonCanvas_1, UnitPoint unitPoint_1)
	{
		if (!(wpfcommonCanvas_1 is WPFCamCanvas wPFCamCanvas))
		{
			return null;
		}
		for (int i = 0; i < wPFCamCanvas.DataModel.DrawingObjects.Count; i++)
		{
			if (!(wPFCamCanvas.DataModel.DrawingObjects[i] is CAMShapeTool cAMShapeTool))
			{
				continue;
			}
			CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
			for (int j = 0; j < closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count; j++)
			{
				IDrawObject drawObject = closedShapeOuterLayer.CloseShapeParam.DrawingObjects[j];
				if (drawObject.PointInObject(wPFCamCanvas, unitPoint_1))
				{
					return cAMShapeTool;
				}
			}
		}
		return null;
	}

	private IDrawObject method_3(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_1)
	{
		WPFCamCanvas canvas = CurrentCanvas as WPFCamCanvas;
		CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
		int num = 0;
		IDrawObject drawObject;
		while (true)
		{
			if (num < closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count)
			{
				drawObject = closedShapeOuterLayer.CloseShapeParam.DrawingObjects[num];
				if (drawObject.PointInObject(canvas, unitPoint_1))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		return drawObject;
	}

	private ConnectedPartInfo method_4(object object_0)
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		IPartInfo partInfo = wPFCamCanvas.PartsCollection.FirstOrDefault((IPartInfo ipartInfo_0) => ipartInfo_0.Data.Equals(object_0));
		return partInfo as ConnectedPartInfo;
	}

	private List<CAMShapeTool> method_5(List<CAMShapeTool> list_0, List<LineTool> list_1)
	{
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		WPFCamCanvas camCanvas = CurrentCanvas as WPFCamCanvas;
		while (list_0.Count > 0)
		{
			CAMShapeTool camshapeTool_0 = list_0[0];
			list_0.RemoveAt(0);
			List<CAMShapeTool> list2 = new List<CAMShapeTool>();
			list2.Add(camshapeTool_0.Clone() as CAMShapeTool);
			List<LineTool> list3 = new List<LineTool>();
			for (int i = 0; i < list_1.Count; i += 2)
			{
				if (i + 1 > list_1.Count)
				{
					continue;
				}
				LineTool lineTool = list_1[i];
				LineTool lineTool2 = list_1[i + 1];
				if (lineTool == null || lineTool2 == null)
				{
					break;
				}
				bool flag = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointOnOrInside(lineTool.LineParam.StartPoint);
				UnitPoint unitPoint_ = lineTool.LineParam.StartPoint;
				if (!flag)
				{
					flag = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointOnOrInside(lineTool.LineParam.EndPoint);
					unitPoint_ = lineTool.LineParam.EndPoint;
				}
				if (!flag)
				{
					continue;
				}
				int num = -1;
				for (num = 0; num < list_0.Count; num++)
				{
					CAMShapeTool cAMShapeTool = list_0[num];
					bool flag2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointOnOrInside(lineTool2.LineParam.StartPoint);
					UnitPoint unitPoint_2 = lineTool2.LineParam.StartPoint;
					if (!flag2)
					{
						flag2 = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointOnOrInside(lineTool2.LineParam.EndPoint);
						unitPoint_2 = lineTool2.LineParam.EndPoint;
					}
					if (flag2)
					{
						if (!camshapeTool_0.PointInObject(camCanvas, lineTool.LineParam.StartPoint))
						{
							LineTool lineTool3 = lineTool;
							lineTool = lineTool2;
							lineTool2 = lineTool3;
						}
						CAMShapeTool cAMShapeTool2 = method_6(camshapeTool_0, cAMShapeTool, lineTool, lineTool2, unitPoint_, unitPoint_2);
						if (cAMShapeTool2 != null)
						{
							list2.Add(cAMShapeTool.Clone() as CAMShapeTool);
							list3.Add(lineTool);
							list3.Add(lineTool2);
							camshapeTool_0 = cAMShapeTool2;
							list_0.RemoveAt(num);
							num--;
							list_1.RemoveAt(i);
							list_1.RemoveAt(i);
							i = -2;
							break;
						}
					}
				}
			}
			list.Add(camshapeTool_0);
			if (!camCanvas.PartsCollection.Any((IPartInfo ipartInfo_0) => object.Equals(ipartInfo_0.Data, camshapeTool_0.Data)))
			{
				ConnectedPartInfo connectedPartInfo_0 = PartPanelHelper.CreateConnectedPart(camshapeTool_0.Clone() as CAMShapeTool, list2, list3, camCanvas);
				connectedPartInfo_0.NestedParts = 1;
				camCanvas.Dispatcher.EnsureUIThread(() =>
				{
					camCanvas.PartsCollection.Add(connectedPartInfo_0);
				});
			}
		}
		return list;
	}

	private CAMShapeTool method_6(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, LineTool lineTool_1, LineTool lineTool_2, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		IDrawObject drawObject = method_3(camshapeTool_0, unitPoint_1);
		IDrawObject drawObject2 = method_3(camshapeTool_1, unitPoint_2);
		if (drawObject != null && drawObject2 != null)
		{
			List<IDrawObject> list_0 = ConnectPartCommandHelper.UpdateShape(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer, drawObject, lineTool_1, lineTool_2);
			camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				list_0.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
			});
			List<IDrawObject> list_1 = ConnectPartCommandHelper.UpdateShape(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer, drawObject2, lineTool_2, lineTool_1);
			camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
			{
				list_1.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
			});
			list_0.AddRange(list_1);
			list_0.Add(lineTool_1);
			list_0.Add(lineTool_2);
			List<CloseShapeTool> markingShapes = camshapeTool_0.CAMShapeParam.MarkingShapes;
			markingShapes.AddRange(camshapeTool_1.CAMShapeParam.MarkingShapes);
			List<CloseShapeTool> openShapes = camshapeTool_0.CAMShapeParam.OpenShapes;
			openShapes.AddRange(camshapeTool_1.CAMShapeParam.OpenShapes);
			List<IDrawObject> commonCutObjects = camshapeTool_0.CAMShapeParam.CommonCutObjects;
			commonCutObjects.AddRange(camshapeTool_1.CAMShapeParam.CommonCutObjects);
			_ = CurrentCanvas;
			List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list_0);
			CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, markingShapes, openShapes, commonCutObjects);
			if (cAMShapeTool == null)
			{
				return null;
			}
			cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
			cAMShapeTool.DrawingFillColor = camshapeTool_0.DrawingFillColor;
			string fileName = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
			new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, fileName);
			return cAMShapeTool;
		}
		return null;
	}

	[CompilerGenerated]
	private static void smethod_0(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_1(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_2(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.IsSelected = false;
	}

	[CompilerGenerated]
	private static void smethod_3(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_4(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.UpdateMeasurementsAndLocation();
	}

	[CompilerGenerated]
	private static void smethod_5(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.IsSelected = false;
	}
}
