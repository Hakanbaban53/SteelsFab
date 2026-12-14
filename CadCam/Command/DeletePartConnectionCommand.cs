using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.Command;

public class DeletePartConnectionCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class957
	{
		public object object_0;

		public bool method_0(IPartInfo ipartInfo_0)
		{
			return ipartInfo_0.Data.Equals(object_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class958
	{
		public WPFCamCanvas camCanvas;
	}

	[CompilerGenerated]
	private sealed class Class959
	{
		public Class958 class958_0;

		public CAMShapeTool camshapeTool_0;

		public ConnectedPartInfo connectedPartInfo_0;

		public bool method_0(IPartInfo ipartInfo_0)
		{
			return object.Equals(ipartInfo_0.Data, camshapeTool_0.Data);
		}

		public void method_1()
		{
			class958_0.camCanvas.PartsCollection.Add(connectedPartInfo_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class960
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
	private sealed class Class961
	{
		public WPFCamCanvas camCanvas;

		public ConnectedPartInfo connectedPartInfo_0;

		public DeletePartConnectionCommand deletePartConnectionCommand_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(IPartInfo ipartInfo_0)
		{
			return object.Equals(ipartInfo_0.Data, camshapeTool_0.Data);
		}

		public void method_1()
		{
			camCanvas.PartsCollection.Add(connectedPartInfo_0);
		}
	}

	[CompilerGenerated]
	private static Action<CAMShapeTool> action_0;

	public DeletePartConnectionCommand()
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
		CAMShapeTool cAMShapeTool = method_1(CurrentCanvas, unitPoint_1, out var connectionData_);
		if (connectionData_ == null)
		{
			DeletePartConnectionCommand_old deletePartConnectionCommand_old = new DeletePartConnectionCommand_old();
			deletePartConnectionCommand_old.CurrentCanvas = CurrentCanvas;
			DeletePartConnectionCommand_old deletePartConnectionCommand_old2 = deletePartConnectionCommand_old;
			deletePartConnectionCommand_old2.Execute(unitPoint_1, CommandEnums.CommandSenderType.MouseDown);
			return;
		}
		CAMShapeTool cAMShapeTool2 = cAMShapeTool.Clone() as CAMShapeTool;
		int index = cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.IndexOf(connectionData_);
		ConnectionData connectionData_2 = cAMShapeTool2.CAMShapeParam.ConnectionDataContainer.ConnectionsList[index];
		List<CAMShapeTool> list = ConnectPartCommandHelper.DeletePartConnectionV2(cAMShapeTool2, connectionData_2);
		if (!list.IsNullOrEmpty())
		{
			list.ForEach(method_6);
			ToolPath toolPath = (CurrentCanvas as WPFCamCanvas).ToolPath;
			int num = toolPath.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
			CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			if (num != -1)
			{
				toolPath.RemoveAt(num);
			}
			CurrentCanvas.DataModel.DeleteObject(cAMShapeTool);
			CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, ((IEnumerable<IDrawObject>)list).ToList());
			list.ForEach((CAMShapeTool camshapeTool_0) =>
			{
				camshapeTool_0.IsSelected = false;
			});
			CurrentCanvas.DataModel.RemoveSelectedObjects();
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CurrentCanvas.DoInvalidate();
		}
	}

	private CAMShapeTool method_1(WPFCommonCanvas wpfcommonCanvas_1, UnitPoint unitPoint_1, out ConnectionData connectionData_0)
	{
		connectionData_0 = null;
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
			ConnectionDataContainer connectionDataContainer = cAMShapeTool.CAMShapeParam.ConnectionDataContainer;
			if (connectionDataContainer.IsNullOrEmpty())
			{
				continue;
			}
			foreach (ConnectionData connections in connectionDataContainer.ConnectionsList)
			{
				if (connections.ConnectionLine1.PointInObject(wPFCamCanvas, unitPoint_1) || connections.ConnectionLine2.PointInObject(wPFCamCanvas, unitPoint_1))
				{
					connectionData_0 = connections;
					return cAMShapeTool;
				}
			}
		}
		return null;
	}

	private IDrawObject method_2(CAMShapeTool camshapeTool_0, UnitPoint unitPoint_1)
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

	private ConnectedPartInfo method_3(object object_0)
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		IPartInfo partInfo = wPFCamCanvas.PartsCollection.FirstOrDefault((IPartInfo ipartInfo_0) => ipartInfo_0.Data.Equals(object_0));
		return partInfo as ConnectedPartInfo;
	}

	private List<CAMShapeTool> method_4(List<CAMShapeTool> list_0, List<LineTool> list_1)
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
						CAMShapeTool cAMShapeTool2 = method_5(camshapeTool_0, cAMShapeTool, lineTool, lineTool2, unitPoint_, unitPoint_2);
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

	private CAMShapeTool method_5(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, LineTool lineTool_1, LineTool lineTool_2, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
	{
		IDrawObject drawObject = method_2(camshapeTool_0, unitPoint_1);
		IDrawObject drawObject2 = method_2(camshapeTool_1, unitPoint_2);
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

	private void method_6(CAMShapeTool camshapeTool_0)
	{
		WPFCamCanvas camCanvas = CurrentCanvas as WPFCamCanvas;
		if (!camCanvas.PartsCollection.Any((IPartInfo ipartInfo_0) => object.Equals(ipartInfo_0.Data, camshapeTool_0.Data)))
		{
			CAMShapeTool cAMShapeTool = camshapeTool_0.Clone() as CAMShapeTool;
			List<CAMShapeTool> participantCamShapes = cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes;
			List<LineTool> list_ = cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.SelectMany((ConnectionData connectionData_0) => method_7(connectionData_0)).ToList();
			ConnectedPartInfo connectedPartInfo_0 = PartPanelHelper.CreateConnectedPart(cAMShapeTool, participantCamShapes, list_, camCanvas);
			connectedPartInfo_0.NestedParts = 1;
			camCanvas.Dispatcher.EnsureUIThread(() =>
			{
				camCanvas.PartsCollection.Add(connectedPartInfo_0);
			});
		}
	}

	private List<LineTool> method_7(ConnectionData connectionData_0)
	{
		List<LineTool> list = new List<LineTool>();
		list.Add(connectionData_0.ConnectionLine1);
		list.Add(connectionData_0.ConnectionLine2);
		return list;
	}

	[CompilerGenerated]
	private static void smethod_0(CAMShapeTool camshapeTool_0)
	{
		camshapeTool_0.IsSelected = false;
	}

	[CompilerGenerated]
	private IEnumerable<LineTool> method_8(ConnectionData connectionData_0)
	{
		return method_7(connectionData_0);
	}
}
