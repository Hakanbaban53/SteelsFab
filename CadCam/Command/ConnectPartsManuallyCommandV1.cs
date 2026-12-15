using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CommonResources;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command;

public class ConnectPartsManuallyCommandV1 : BaseCommand
{
	private class Class923
	{
		public IDrawObject idrawObject_0;

		public UnitPoint unitPoint_0;

		public Class923(IDrawObject idrawObject_1, UnitPoint unitPoint_1)
		{
			idrawObject_0 = idrawObject_1;
			unitPoint_0 = unitPoint_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class924
	{
		public UnitPoint unitPoint_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.IsPointOnOrInside(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class925
	{
		public LineParameter lineParam;

		public ConnectPartsManuallyCommandV1 connectPartsManuallyCommandV1_0;

		public UnitPoint unitPoint_0;

		public double method_0(UnitPoint unitPoint_1)
		{
			return PointHelper.Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole, bool_0: false);
		}

		public double method_1(Class923 class923_0)
		{
			return PointHelper.Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, class923_0.unitPoint_0.XWhole, class923_0.unitPoint_0.YWhole, bool_0: true);
		}
	}

	[CompilerGenerated]
	private sealed class Class926
	{
		public Class925 class925_0;

		public IDrawObject idrawObject_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return !idrawObject_0.PointInObject(class925_0.connectPartsManuallyCommandV1_0.CurrentCanvas, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class927
	{
		public Class926 class926_0;

		public Class925 class925_0;

		public double double_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return !LineHelper.IsPointInLine(class925_0.lineParam, unitPoint_0, double_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class928
	{
		public Class925 class925_0;

		public IDrawObject idrawObject_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return !idrawObject_0.PointInObject(class925_0.connectPartsManuallyCommandV1_0.CurrentCanvas, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class929
	{
		public Class928 class928_0;

		public Class925 class925_0;

		public double double_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return !LineHelper.IsPointInLine(class925_0.lineParam, unitPoint_0, double_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class930
	{
		public CAMShapeTool shape;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CommoncutGroupId == shape.CommoncutGroupId;
		}
	}

	[CompilerGenerated]
	private sealed class Class931
	{
		public List<UnitPoint> list_0;

		public LineParameter lineParam;

		public double method_0(UnitPoint unitPoint_0)
		{
			return PointHelper.Distance(lineParam.StartPoint, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class932
	{
		public Class931 class931_0;

		public List<UnitPoint> list_0;

		public void method_0(int int_0)
		{
			UnitPoint unitPoint_ = UnitPoint.Empty;
			LineHelper.LinesIntersect(list_0[int_0], list_0[int_0 + 1], class931_0.lineParam.StartPoint, class931_0.lineParam.EndPoint, ref unitPoint_, bool_0: false, bool_1: true);
			if (!unitPoint_.IsEmpty)
			{
				class931_0.list_0.Add(unitPoint_);
			}
		}
	}

	private readonly PartConnectionEventArgs partConnectionEventArgs_0;

	private double double_0;

	private string string_0 = string.Empty;

	private LineTool lineTool_1;

	private LineTool lineTool_2;

	private LineTool lineTool_3;

	private LineTool lineTool_4;

	private UnitPoint unitPoint_1;

	[CompilerGenerated]
	private CAMShapeTool camshapeTool_0;

	[CompilerGenerated]
	private CAMShapeTool camshapeTool_1;

	[CompilerGenerated]
	private IDrawObject idrawObject_0;

	[CompilerGenerated]
	private IDrawObject idrawObject_1;

	[CompilerGenerated]
	private UnitPoint unitPoint_2;

	[CompilerGenerated]
	private UnitPoint unitPoint_3;

	public double LineOffset
	{
		get
		{
			return double_0;
		}
		set
		{
			double_0 = value;
		}
	}

	private CAMShapeTool CamShapeTool1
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

	private CAMShapeTool CamShapeTool2
	{
		[CompilerGenerated]
		get
		{
			return camshapeTool_1;
		}
		[CompilerGenerated]
		set
		{
			camshapeTool_1 = value;
		}
	}

	private IDrawObject Object1
	{
		[CompilerGenerated]
		get
		{
			return idrawObject_0;
		}
		[CompilerGenerated]
		set
		{
			idrawObject_0 = value;
		}
	}

	private IDrawObject Object2
	{
		[CompilerGenerated]
		get
		{
			return idrawObject_1;
		}
		[CompilerGenerated]
		set
		{
			idrawObject_1 = value;
		}
	}

	private UnitPoint PointOnShape1
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_2;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_2 = value;
		}
	}

	private UnitPoint PointOnShape2
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_3;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_3 = value;
		}
	}

	public ConnectPartsManuallyCommandV1()
	{
		partConnectionEventArgs_0 = new PartConnectionEventArgs
		{
			IsNewPart = true
		};
		LineOffset = -1.0;
		CaptureSnapPoint = true;
	}

	private void method_0()
	{
		if (LineOffset == -1.0)
		{
			LineOffset = ConnectPartCommandHelper.GetLineOffset(CurrentCanvas);
		}
	}

	public override void Execute()
	{
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!CanExecute())
		{
			return;
		}
		if (commandSenderType == CommandEnums.CommandSenderType.MouseMove)
		{
			if (CaptureSnapPoint)
			{
				CurrentCanvas.DoInvalidate();
			}
			if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
			{
				method_8(mousePoint);
			}
		}
		else
		{
			MousePoint = mousePoint;
			if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
			{
				method_9(MousePoint);
			}
			ShowCommandStatus(CurrentCommandStatusExtended);
			CurrentCanvas.DoInvalidate();
		}
	}

	public override void Cancel()
	{
		method_10();
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string empty = string.Empty;
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.Step1:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_CONNECTION_START_POINT");
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			string_ = CurrentCanvas.GetStatusBarMessage("INPUT_THE_CONNECTION_WIDTH");
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_CONNECTION_END_POINT");
			break;
		}
		CurrentCanvas.SetStatusBarMessage(empty, string_);
	}

	private void method_1()
	{
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.Step1:
			if (method_3())
			{
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
				method_0();
				if (LineOffset == -1.0)
				{
					method_4();
				}
				else
				{
					ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
				}
			}
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			if (method_3())
			{
				method_2(CamShapeTool1, CamShapeTool2, Object1, Object2, PointOnShape1, PointOnShape2);
				CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
			}
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			break;
		}
	}

	private void method_2(CAMShapeTool camshapeTool_2, CAMShapeTool camshapeTool_3, IDrawObject idrawObject_2, IDrawObject idrawObject_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5)
	{
		if (partConnectionEventArgs_0.PartData.Count > 0 && !object.Equals(camshapeTool_2.Data, string_0) && !object.Equals(camshapeTool_3.Data, string_0))
		{
			string_0 = string.Empty;
			partConnectionEventArgs_0.PartData.Clear();
			partConnectionEventArgs_0.IsNewPart = true;
		}
		double offsetValue = LineOffset;
		List<LineTool> connectingLinesFromPoints = GetConnectingLinesFromPoints(unitPoint_4, unitPoint_5, offsetValue);
		LineTool lineTool = connectingLinesFromPoints[0];
		LineTool lineTool2 = connectingLinesFromPoints[1];
		LineParameter lineToConnect = ConnectPartCommandHelper.GetLineToConnect(idrawObject_2, idrawObject_3, lineTool.LineParam, unitPoint_4, unitPoint_5, ref offsetValue);
		if (lineToConnect.StartPoint.IsEmpty || lineToConnect.EndPoint.IsEmpty)
		{
			return;
		}
		LineParameter lineToConnect2 = ConnectPartCommandHelper.GetLineToConnect(idrawObject_3, idrawObject_2, lineTool2.LineParam, unitPoint_5, unitPoint_4, ref offsetValue);
		if (lineToConnect2.StartPoint.IsEmpty || lineToConnect2.EndPoint.IsEmpty)
		{
			return;
		}
		LineTool item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect) as LineTool;
		LineTool item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect2) as LineTool;
		if (!ConnectPartCommandHelper.IsValidConnection(item, item2, camshapeTool_2, camshapeTool_3, CurrentCanvas as WPFCamCanvas))
		{
			MessageBoxResult dialogResult = Common.ShowMessage(CustomResourceManager.GetUIMessage("INVALID_PART_CONNECTION_MESSAGE"), CustomResourceManager.GetUIMessage("INVALID_PART_CONNECTION"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (dialogResult == MessageBoxResult.No)
			{
				return;
			}
		}
		List<IDrawObject> list = ConnectPartCommandHelper.UpdateShape(camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer, idrawObject_2, item, item2);
		List<IDrawObject> collection = ConnectPartCommandHelper.UpdateShape(camshapeTool_3.CAMShapeParam.ClosedShapeOuterLayer, idrawObject_3, item2, item);
		list.AddRange(collection);
		list.Add(item);
		list.Add(item2);
		List<CloseShapeTool> list2 = camshapeTool_2.CAMShapeParam.ClosedShapeInnerObjects.ToList();
		list2.AddRange(camshapeTool_3.CAMShapeParam.ClosedShapeInnerObjects.ToList());
		List<CloseShapeTool> list3 = camshapeTool_2.CAMShapeParam.MarkingShapes.ToList();
		list3.AddRange(camshapeTool_3.CAMShapeParam.MarkingShapes.ToList());
		List<CloseShapeTool> list4 = camshapeTool_2.CAMShapeParam.OpenShapes.ToList();
		list4.AddRange(camshapeTool_3.CAMShapeParam.OpenShapes.ToList());
		List<IDrawObject> list5 = camshapeTool_2.CAMShapeParam.CommonCutObjects.ToList();
		list5.AddRange(camshapeTool_3.CAMShapeParam.CommonCutObjects.ToList());
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list);
		closeShapes.AddRange(list2);
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, list3, list4, list5);
		if (cAMShapeTool == null)
		{
			method_10();
			return;
		}
		cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
		cAMShapeTool.DrawingFillColor = camshapeTool_2.DrawingFillColor;
		if (string_0 == string.Empty)
		{
			string_0 = ApplicationExtensions.GetUniqueGroupPartFileName();
		}
		cAMShapeTool.Data = string_0;
		new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, string_0);
		Dictionary<string, UndoRedoPartConnectionData> dictionary = null;
		if (camshapeTool_2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
			}
			method_12(wPFCamCanvas, camshapeTool_2, dictionary);
		}
		if (camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
			}
			method_12(wPFCamCanvas, camshapeTool_3, dictionary);
		}
		ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_2);
		ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_3);
		WPFCamCanvas wPFCamCanvas2 = CurrentCanvas as WPFCamCanvas;
		wPFCamCanvas2.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_2);
		wPFCamCanvas2.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_3);
		ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, camshapeTool_2, camshapeTool_3);
		ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
		wPFCamCanvas.DataModel.DeselectedAllShapes();
		partConnectionEventArgs_0.IsNewPart = partConnectionEventArgs_0.PartData.Count == 0;
		partConnectionEventArgs_0.PartData.Add(camshapeTool_2.Data);
		partConnectionEventArgs_0.PartData.Add(camshapeTool_3.Data);
		partConnectionEventArgs_0.PartData.Remove(string_0);
		partConnectionEventArgs_0.ConnectedShape = cAMShapeTool;
		partConnectionEventArgs_0.ConnectingLines.Clear();
		partConnectionEventArgs_0.ConnectingLines.Add(item);
		partConnectionEventArgs_0.ConnectingLines.Add(item2);
		List<LineTool> list_ = new List<LineTool>();
		List<CAMShapeTool> list6 = new List<CAMShapeTool>();
		list6.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_2, ref list_));
		list6.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_3, ref list_));
		partConnectionEventArgs_0.RealShapesToConnect = list6;
		partConnectionEventArgs_0.ConnectingLines.InsertRange(0, list_);
		CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(camshapeTool_2, camshapeTool_3, cAMShapeTool, dictionary));
		ConnectPartCommandHelper.ConnectPartManually_OnPartConnected(CurrentCanvas as WPFCamCanvas, partConnectionEventArgs_0);
	}

	public static List<LineTool> GetConnectingLinesFromPoints(UnitPoint unitPoint_4, UnitPoint unitPoint_5, double double_1)
	{
		double num = LineHelper.LineAngle(unitPoint_4, unitPoint_5);
		double_1 /= 2.0;
		double num2 = ConversionHelper.DegressToRadians(num + 90.0);
		UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_4, num2, double_1, bool_0: false);
		UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_5, num2, double_1, bool_0: false);
		double num3 = ConversionHelper.DegressToRadians(num - 90.0);
		UnitPoint p3 = HitUtil.LineEndpointFloating(unitPoint_5, num3, double_1, bool_0: false);
		UnitPoint p4 = HitUtil.LineEndpointFloating(unitPoint_4, num3, double_1, bool_0: false);
		LineTool item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2)) as LineTool;
		LineTool item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p3, p4)) as LineTool;
		List<LineTool> list = new List<LineTool>();
		list.Add(item);
		list.Add(item2);
		return list;
	}

	public IDrawObject GetObjectByPoint(UnitPoint unitPoint_4, CloseShapeTool closeShapeTool_0)
	{
		foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			if (drawingObject.PointInObject(CurrentCanvas, unitPoint_4))
			{
				return drawingObject;
			}
		}
		return null;
	}

	private bool method_3()
	{
		if (!(CurrentCanvas is WPFCamCanvas wPFCamCanvas))
		{
			return false;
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
				if (!drawObject.PointInObject(wPFCamCanvas, MousePoint))
				{
					continue;
				}
				switch (CurrentCommandStatusExtended)
				{
				case CommandEnums.CommandStatusExtended.Step3:
					if (!string.Equals(cAMShapeTool.UniqueID, CamShapeTool1.UniqueID))
					{
						CamShapeTool2 = cAMShapeTool;
						Object2 = drawObject;
						PointOnShape2 = MousePoint;
						return true;
					}
					break;
				case CommandEnums.CommandStatusExtended.Step1:
					CamShapeTool1 = cAMShapeTool;
					Object1 = drawObject;
					PointOnShape1 = MousePoint;
					return true;
				}
			}
		}
		return false;
	}

	private void method_4()
	{
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
		CamShapeTool1 = null;
		CamShapeTool2 = null;
		Object1 = null;
		Object2 = null;
		PointOnShape1 = UnitPoint.Empty;
		PointOnShape2 = UnitPoint.Empty;
	}

	private bool method_5()
	{
		if (!(CurrentCanvas is WPFCamCanvas wPFCamCanvas))
		{
			return false;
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
				if (!drawObject.PointInObject(wPFCamCanvas, MousePoint))
				{
					continue;
				}
				switch (CurrentCommandStatusExtended)
				{
				case CommandEnums.CommandStatusExtended.Step3:
					if (!string.Equals(cAMShapeTool.UniqueID, CamShapeTool1.UniqueID))
					{
						CamShapeTool2 = cAMShapeTool;
						Object2 = drawObject;
						PointOnShape2 = MousePoint;
						return true;
					}
					break;
				case CommandEnums.CommandStatusExtended.Step1:
					CamShapeTool1 = cAMShapeTool;
					Object1 = drawObject;
					PointOnShape1 = MousePoint;
					return true;
				}
			}
		}
		return false;
	}

	private void method_6(UnitPoint unitPoint_4, double double_1)
	{
		double double_2 = double_1 / 2.0;
		unitPoint_1 = unitPoint_4;
		double num = ConversionHelper.DegressToRadians(-90.0);
		double num2 = ConversionHelper.DegressToRadians(90.0);
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_1, num, double_2, bool_0: false);
		UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_1, num2, double_2, bool_0: false);
		lineTool_1 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint)) as LineTool;
		lineTool_1.LineParam.Angle = 0.0;
		lineTool_2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint2)) as LineTool;
		lineTool_2.LineParam.Angle = 90.0;
		lineTool_3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint2, unitPoint2)) as LineTool;
		lineTool_3.LineParam.Angle = 180.0;
		lineTool_4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint2, unitPoint)) as LineTool;
		lineTool_4.LineParam.Angle = 270.0;
	}

	private void method_7(UnitPoint unitPoint_4, UnitPoint unitPoint_5, double double_1)
	{
		double double_2 = double_1 / 2.0;
		double num = ConversionHelper.DegressToRadians(-90.0);
		double num2 = ConversionHelper.DegressToRadians(90.0);
		double double_3 = PointHelper.Distance(unitPoint_4, unitPoint_5);
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_4, 0.0, double_3, bool_0: false);
		UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_4, num, double_2, bool_0: false);
		UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(unitPoint_4, num2, double_2, bool_0: false);
		UnitPoint unitPoint4 = HitUtil.LineEndpointFloating(unitPoint, num, double_2, bool_0: false);
		UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(unitPoint, num2, double_2, bool_0: false);
		lineTool_1.LineParam.Angle = 0.0;
		lineTool_2.LineParam.Angle = 90.0;
		lineTool_3.LineParam.Angle = 180.0;
		lineTool_4.LineParam.Angle = 270.0;
		lineTool_1.LineParam.StartPoint = unitPoint2;
		lineTool_1.LineParam.EndPoint = unitPoint4;
		lineTool_2.LineParam.StartPoint = unitPoint4;
		lineTool_2.LineParam.EndPoint = unitPoint5;
		lineTool_3.LineParam.StartPoint = unitPoint5;
		lineTool_3.LineParam.EndPoint = unitPoint3;
		lineTool_4.LineParam.StartPoint = unitPoint3;
		lineTool_4.LineParam.EndPoint = unitPoint2;
	}

	private void method_8(UnitPoint unitPoint_4)
	{
		method_7(unitPoint_1, unitPoint_4, LineOffset);
		double degree = LineHelper.LineAngle(unitPoint_1, unitPoint_4);
		lineTool_1.RotateShape(degree, unitPoint_1);
		lineTool_2.RotateShape(degree, unitPoint_1);
		lineTool_3.RotateShape(degree, unitPoint_1);
		lineTool_4.RotateShape(degree, unitPoint_1);
	}

	private bool method_9(UnitPoint unitPoint_4)
	{
		if (!(CurrentCanvas is WPFCamCanvas wPFCamCanvas))
		{
			return false;
		}
		for (int i = 0; i < wPFCamCanvas.DataModel.ActiveDrawingObjects.Count; i++)
		{
			if (!(wPFCamCanvas.DataModel.DrawingObjects[i] is CAMShapeTool cAMShapeTool))
			{
				continue;
			}
			CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
			if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint_4) || cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOnOrInside(unitPoint_4)))
			{
				continue;
			}
			switch (CurrentCommandStatusExtended)
			{
			case CommandEnums.CommandStatusExtended.Step1:
				CamShapeTool1 = cAMShapeTool;
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
				method_0();
				if (LineOffset == -1.0)
				{
					method_4();
					break;
				}
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
				method_6(unitPoint_4, LineOffset);
				wPFCamCanvas.DataModel.BackgroundLayer.AddObject(lineTool_1);
				wPFCamCanvas.DataModel.BackgroundLayer.AddObject(lineTool_2);
				wPFCamCanvas.DataModel.BackgroundLayer.AddObject(lineTool_3);
				wPFCamCanvas.DataModel.BackgroundLayer.AddObject(lineTool_4);
				return true;
			case CommandEnums.CommandStatusExtended.Step3:
				if (!string.Equals(cAMShapeTool.UniqueID, CamShapeTool1.UniqueID))
				{
					CamShapeTool2 = cAMShapeTool;
					method_11(unitPoint_1, unitPoint_4);
					method_2(CamShapeTool1, CamShapeTool2, Object1, Object2, PointOnShape1, PointOnShape2);
					CurrentCanvas.DoInvalidate();
					CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
					method_10();
					return true;
				}
				break;
			}
		}
		return true;
	}

	private void method_10()
	{
		CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_1);
		CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_2);
		CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_3);
		CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_4);
	}

	private void method_11(UnitPoint unitPoint_4, UnitPoint unitPoint_5)
	{
		LineParameter lineParam = new LineParameter(unitPoint_4, unitPoint_5);
		List<Class923> list = new List<Class923>();
		using (List<IDrawObject>.Enumerator enumerator = CamShapeTool1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Predicate<UnitPoint> predicate = null;
				IDrawObject idrawObject_0 = enumerator.Current;
				List<UnitPoint> intersectingPoint = GetIntersectingPoint(idrawObject_0, lineParam);
				double double_0 = 0.01;
				intersectingPoint.RemoveAll((UnitPoint testPoint) => !LineHelper.IsPointInLine(lineParam, testPoint, double_0));
				predicate = (UnitPoint point) => !idrawObject_0.PointInObject(CurrentCanvas, point);
				intersectingPoint.RemoveAll(predicate);
				if (intersectingPoint.Count > 0)
				{
					UnitPoint unitPoint = intersectingPoint.OrderBy((UnitPoint unitPoint3) => PointHelper.Distance(unitPoint_5.XWhole, unitPoint_5.YWhole, unitPoint3.XWhole, unitPoint3.YWhole, bool_0: false)).ToList().First();
					list.Add(new Class923(idrawObject_0, unitPoint));
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		Class923 @class = list.OrderBy((Class923 class923_0) => PointHelper.Distance(unitPoint_5.XWhole, unitPoint_5.YWhole, class923_0.unitPoint_0.XWhole, class923_0.unitPoint_0.YWhole, bool_0: true)).ToList().First();
		Object1 = @class.idrawObject_0;
		PointOnShape1 = @class.unitPoint_0;
		list.Clear();
		using (List<IDrawObject>.Enumerator enumerator2 = CamShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				Predicate<UnitPoint> predicate2 = null;
				IDrawObject idrawObject_1 = enumerator2.Current;
				List<UnitPoint> intersectingPoint2 = GetIntersectingPoint(idrawObject_1, lineParam);
				double double_1 = 0.01;
				intersectingPoint2.RemoveAll((UnitPoint testPoint) => !LineHelper.IsPointInLine(lineParam, testPoint, double_1));
				predicate2 = (UnitPoint point) => !idrawObject_1.PointInObject(CurrentCanvas, point);
				intersectingPoint2.RemoveAll(predicate2);
				if (intersectingPoint2.Count > 0)
				{
					UnitPoint unitPoint2 = intersectingPoint2.OrderBy((UnitPoint unitPoint3) => PointHelper.Distance(PointOnShape1.XWhole, PointOnShape1.YWhole, unitPoint3.XWhole, unitPoint3.YWhole, bool_0: false)).ToList().First();
					list.Add(new Class923(idrawObject_1, unitPoint2));
				}
			}
		}
		if (list.Count != 0)
		{
			Class923 class2 = list.OrderBy((Class923 class923_0) => PointHelper.Distance(PointOnShape1.XWhole, PointOnShape1.YWhole, class923_0.unitPoint_0.XWhole, class923_0.unitPoint_0.YWhole, bool_0: true)).ToList().First();
			Object2 = class2.idrawObject_0;
			PointOnShape2 = class2.unitPoint_0;
		}
	}

	private void method_12(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_2, Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
	{
		IEnumerable<CAMShapeTool> enumerable = from cAMShapeTool in wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
			where cAMShapeTool.CommoncutGroupId == camshapeTool_2.CommoncutGroupId
			select cAMShapeTool;
		foreach (CAMShapeTool item in enumerable)
		{
			dictionary_0[item.UniqueID] = new UndoRedoPartConnectionData
			{
				Camshape = item,
				CommonCutGroupId = item.CommoncutGroupId
			};
		}
	}

	public static List<UnitPoint> GetIntersectingPoint(IDrawObject drawObject, LineParameter lineParam)
	{
		List<UnitPoint> list_0 = new List<UnitPoint>();
		LightLineParameter lightLineParameter = new LightLineParameter(lineParam);
		switch (drawObject.ObjectType)
		{
		case CommonEnums.eShape.Line:
		{
			LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
			UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParam.StartPoint, lineParam.EndPoint, bool_0: false, bool_1: true);
			if (!(unitPoint3 == UnitPoint.Empty))
			{
				list_0.Add(unitPoint3);
			}
			break;
		}
		case CommonEnums.eShape.Circle:
		{
			double double_ = 0.0;
			double double_2 = 0.0;
			double double_3 = 0.0;
			double double_4 = 0.0;
			CircleParameter circleParameter = drawObject.ShapeParam as CircleParameter;
			int num3 = CircleHelper.CircleLineIntersects(circleParameter.CenterPoint.XWhole, circleParameter.CenterPoint.YWhole, circleParameter.Radius, lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, ref double_, ref double_2, ref double_3, ref double_4);
			if (num3 > 0)
			{
				list_0.Add(new UnitPoint(double_, double_2));
				list_0.Add(new UnitPoint(double_3, double_4));
			}
			break;
		}
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Curve:
		{
			LightCurveParameter curve;
			if (drawObject.ObjectType == CommonEnums.eShape.Arc)
			{
				curve = (drawObject as ArcTool).ArcParam.GetLightCurveParameter();
			}
			else
			{
				CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
				curve = new LightCurveParameter(curveParameter.CenterPoint.XWhole, curveParameter.CenterPoint.YWhole, curveParameter.Radius, curveParameter.StartPoint.XWhole, curveParameter.StartPoint.YWhole, curveParameter.EndPoint.XWhole, curveParameter.EndPoint.YWhole, curveParameter.StartAngle, curveParameter.EndAngle, curveParameter.Direction);
			}
			UnitPoint iP = UnitPoint.Empty;
			UnitPoint iP2 = UnitPoint.Empty;
			double num = LineHelper.LineAngleR(lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, 0.0);
			UnitPoint unitPoint = HitUtil.LineEndpointFloating(lineParam.StartPoint, num, 10000.0, bool_0: false);
			UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(lineParam.StartPoint, num + Math.PI, 10000.0, bool_0: false);
			LightLineParameter line = new LightLineParameter(unitPoint.XWhole, unitPoint.YWhole, unitPoint2.XWhole, unitPoint2.YWhole);
			int num2 = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance, ref iP, ref iP2);
			if (num2 > 0)
			{
				list_0.Add(iP);
				list_0.Add(iP2);
			}
			break;
		}
		case CommonEnums.eShape.Ellipse:
		{
			EllipseTool ellipseTool_ = drawObject as EllipseTool;
			List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipseTool_, LineTool.GetLine(lineParam), bool_0: true, bool_1: true);
			if (intersectionPoint.Count > 0)
			{
				UnitPoint item = intersectionPoint.OrderBy((UnitPoint unitPoint_0) => PointHelper.Distance(lineParam.StartPoint, unitPoint_0)).First();
				list_0.Add(item);
			}
			break;
		}
		case CommonEnums.eShape.PolyLine:
		{
			PolyLineTool polyLineTool = drawObject as PolyLineTool;
			List<UnitPoint> list_1 = polyLineTool.PolyLineParam.PolylinePoints;
			Parallel.For(0, list_1.Count - 1, (int int_0) =>
			{
				UnitPoint unitPoint_ = UnitPoint.Empty;
				LineHelper.LinesIntersect(list_1[int_0], list_1[int_0 + 1], lineParam.StartPoint, lineParam.EndPoint, ref unitPoint_, bool_0: false, bool_1: true);
				if (!unitPoint_.IsEmpty)
				{
					list_0.Add(unitPoint_);
				}
			});
			break;
		}
		}
		return list_0;
	}

	[CompilerGenerated]
	private double method_13(UnitPoint unitPoint_4)
	{
		return PointHelper.Distance(PointOnShape1.XWhole, PointOnShape1.YWhole, unitPoint_4.XWhole, unitPoint_4.YWhole, bool_0: false);
	}

	[CompilerGenerated]
	private double method_14(Class923 class923_0)
	{
		return PointHelper.Distance(PointOnShape1.XWhole, PointOnShape1.YWhole, class923_0.unitPoint_0.XWhole, class923_0.unitPoint_0.YWhole, bool_0: true);
	}
}
