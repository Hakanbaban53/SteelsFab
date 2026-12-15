using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Shapes.DataClasses.ConnectPartData;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CommonResources;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command;

public class ConnectPartsManuallyCommand : BaseCommand
{
	private class Class1943
	{
		public IDrawObject idrawObject_0;

		public UnitPoint unitPoint_0;

		public Class1943(IDrawObject idrawObject_1, UnitPoint unitPoint_1)
		{
			idrawObject_0 = idrawObject_1;
			unitPoint_0 = unitPoint_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class1944
	{
		public UnitPoint unitPoint_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.IsPointOnOrInside(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1945
	{
		public ConnectionData connectionData_0;

		public IDrawObject idrawObject_0;

		public IDrawObject idrawObject_1;

		public List<IDrawObject> list_0;

		public IDrawObject idrawObject_2;

		public ConnectPartsManuallyCommand connectPartsManuallyCommand_0;

		private static Func<IDrawObject, bool> func_0;

		public bool method_0(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(connectionData_0.ShapeData1.EffectiveObject1.Id);
		}

		public bool method_1(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(connectionData_0.ShapeData1.EffectiveObject2.Id);
		}

		public bool method_2(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(idrawObject_2.Id);
		}

		public bool method_3(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(idrawObject_2.Id);
		}

		public bool method_4(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(idrawObject_1.Id);
		}

		public bool method_5(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(idrawObject_0.Id);
		}

		public bool method_6(IDrawObject idrawObject_3)
		{
			return list_0.FirstOrDefault((IDrawObject drawObject) => drawObject is LineTool && (drawObject as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(idrawObject_3.Id) ?? false;
		}

		public bool method_7(IDrawObject idrawObject_3)
		{
			return list_0.FirstOrDefault((IDrawObject drawObject) => drawObject is CurveTool && connectPartsManuallyCommand_0.method_30((drawObject as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(idrawObject_3.Id) ?? false;
		}

		private static bool smethod_0(IDrawObject idrawObject_3)
		{
			if (idrawObject_3 is LineTool)
			{
				return (idrawObject_3 as LineTool).LineParam.Length.EqualsInPrecision4(0.0);
			}
			return false;
		}

		private bool method_8(IDrawObject idrawObject_3)
		{
			if (idrawObject_3 is CurveTool)
			{
				return connectPartsManuallyCommand_0.method_30((idrawObject_3 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1946
	{
		public IDrawObject idrawObject_0;

		public IDrawObject idrawObject_1;

		public ConnectionData connectionData_0;

		public List<IDrawObject> list_0;

		public IDrawObject idrawObject_2;

		public ConnectPartsManuallyCommand connectPartsManuallyCommand_0;

		private static Func<IDrawObject, bool> func_0;

		public bool method_0(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(connectionData_0.ShapeData1.EffectiveObject1.Id);
		}

		public bool method_1(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(connectionData_0.ShapeData1.EffectiveObject2.Id);
		}

		public bool method_2(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(idrawObject_2.Id);
		}

		public bool method_3(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(idrawObject_2.Id);
		}

		public bool method_4(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(idrawObject_1.Id);
		}

		public bool method_5(IDrawObject idrawObject_3)
		{
			return idrawObject_3.Id.Equals(idrawObject_0.Id);
		}

		public bool method_6(IDrawObject idrawObject_3)
		{
			return list_0.FirstOrDefault((IDrawObject drawObject) => drawObject is LineTool && (drawObject as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(idrawObject_3.Id) ?? false;
		}

		public bool method_7(IDrawObject idrawObject_3)
		{
			return list_0.FirstOrDefault((IDrawObject drawObject) => drawObject is CurveTool && connectPartsManuallyCommand_0.method_30((drawObject as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(idrawObject_3.Id) ?? false;
		}

		private static bool smethod_0(IDrawObject idrawObject_3)
		{
			if (idrawObject_3 is LineTool)
			{
				return (idrawObject_3 as LineTool).LineParam.Length.EqualsInPrecision4(0.0);
			}
			return false;
		}

		private bool method_8(IDrawObject idrawObject_3)
		{
			if (idrawObject_3 is CurveTool)
			{
				return connectPartsManuallyCommand_0.method_30((idrawObject_3 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1947
	{
		public IDrawObject idrawObject_0;

		public IDrawObject idrawObject_1;

		public IDrawObject idrawObject_2;

		public IDrawObject idrawObject_3;

		public ConnectionData connectionData_0;

		public List<IDrawObject> list_0;

		public List<IDrawObject> list_1;

		public IDrawObject idrawObject_4;

		public IDrawObject idrawObject_5;

		public ConnectPartsManuallyCommand connectPartsManuallyCommand_0;

		private static Func<IDrawObject, bool> func_0;

		private static Func<IDrawObject, bool> func_1;

		public bool method_0(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(connectionData_0.ShapeData1.EffectiveObject1.Id);
		}

		public bool method_1(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(connectionData_0.ShapeData1.EffectiveObject2.Id);
		}

		public bool method_2(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(idrawObject_4.Id);
		}

		public bool method_3(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(idrawObject_4.Id);
		}

		public bool method_4(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(idrawObject_3.Id);
		}

		public bool method_5(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(idrawObject_2.Id);
		}

		public bool method_6(IDrawObject idrawObject_6)
		{
			return list_0.FirstOrDefault((IDrawObject drawObject) => drawObject is LineTool && (drawObject as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(idrawObject_6.Id) ?? false;
		}

		public bool method_7(IDrawObject idrawObject_6)
		{
			return list_0.FirstOrDefault((IDrawObject drawObject) => drawObject is CurveTool && connectPartsManuallyCommand_0.method_30((drawObject as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(idrawObject_6.Id) ?? false;
		}

		public bool method_8(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(connectionData_0.ShapeData2.EffectiveObject1.Id);
		}

		public bool method_9(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(connectionData_0.ShapeData2.EffectiveObject2.Id);
		}

		public bool method_10(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(idrawObject_5.Id);
		}

		public bool method_11(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(idrawObject_5.Id);
		}

		public bool method_12(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(idrawObject_1.Id);
		}

		public bool method_13(IDrawObject idrawObject_6)
		{
			return idrawObject_6.Id.Equals(idrawObject_0.Id);
		}

		public bool method_14(IDrawObject idrawObject_6)
		{
			return list_1.FirstOrDefault((IDrawObject drawObject) => drawObject is LineTool && (drawObject as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(idrawObject_6.Id) ?? false;
		}

		public bool method_15(IDrawObject idrawObject_6)
		{
			return list_1.FirstOrDefault((IDrawObject drawObject) => drawObject is CurveTool && connectPartsManuallyCommand_0.method_30((drawObject as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(idrawObject_6.Id) ?? false;
		}

		private static bool smethod_0(IDrawObject idrawObject_6)
		{
			if (idrawObject_6 is LineTool)
			{
				return (idrawObject_6 as LineTool).LineParam.Length.EqualsInPrecision4(0.0);
			}
			return false;
		}

		private bool method_16(IDrawObject idrawObject_6)
		{
			if (idrawObject_6 is CurveTool)
			{
				return connectPartsManuallyCommand_0.method_30((idrawObject_6 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0);
			}
			return false;
		}

		private static bool smethod_1(IDrawObject idrawObject_6)
		{
			if (idrawObject_6 is LineTool)
			{
				return (idrawObject_6 as LineTool).LineParam.Length.EqualsInPrecision4(0.0);
			}
			return false;
		}

		private bool method_17(IDrawObject idrawObject_6)
		{
			if (idrawObject_6 is CurveTool)
			{
				return connectPartsManuallyCommand_0.method_30((idrawObject_6 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0);
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class1948
	{
		public ConnectPartsManuallyCommand connectPartsManuallyCommand_0;

		public UnitPoint unitPoint_0;

		public double method_0(UnitPoint unitPoint_1)
		{
			return PointHelper.Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole, bool_0: false);
		}

		public double method_1(Class1943 class1943_0)
		{
			return PointHelper.Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, class1943_0.unitPoint_0.XWhole, class1943_0.unitPoint_0.YWhole, bool_0: true);
		}
	}

	[CompilerGenerated]
	private sealed class Class1949
	{
		public Class1948 class1948_0;

		public IDrawObject idrawObject_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return !idrawObject_0.PointInObject(class1948_0.connectPartsManuallyCommand_0.CurrentCanvas, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1950
	{
		public Class1948 class1948_0;

		public IDrawObject idrawObject_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return !idrawObject_0.PointInObject(class1948_0.connectPartsManuallyCommand_0.CurrentCanvas, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1951
	{
		public double double_0;

		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public double method_0(UnitPoint unitPoint_2)
		{
			return PointHelper.Distance(unitPoint_1.XWhole, unitPoint_1.YWhole, unitPoint_2.XWhole, unitPoint_2.YWhole, bool_0: true);
		}

		public double method_1(Class1943 class1943_0)
		{
			return PointHelper.Distance(unitPoint_1.XWhole, unitPoint_1.YWhole, class1943_0.unitPoint_0.XWhole, class1943_0.unitPoint_0.YWhole, bool_0: true);
		}

		public double method_2(UnitPoint unitPoint_2)
		{
			return PointHelper.Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_2.XWhole, unitPoint_2.YWhole, bool_0: true);
		}

		public double method_3(Class1943 class1943_0)
		{
			return PointHelper.Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, class1943_0.unitPoint_0.XWhole, class1943_0.unitPoint_0.YWhole, bool_0: true);
		}
	}

	[CompilerGenerated]
	private sealed class Class1952
	{
		public Class1951 class1951_0;

		public IDrawObject idrawObject_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return !ShapeHelper.smethod_105(idrawObject_0, unitPoint_0, class1951_0.double_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1953
	{
		public Class1951 class1951_0;

		public IDrawObject idrawObject_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return !ShapeHelper.smethod_105(idrawObject_0, unitPoint_0, class1951_0.double_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1954
	{
		public ConnectPartsManuallyCommand connectPartsManuallyCommand_0;

		public UnitPoint unitPoint_0;

		public double method_0(UnitPoint unitPoint_1)
		{
			return PointHelper.Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, unitPoint_1.XWhole, unitPoint_1.YWhole, bool_0: false);
		}

		public double method_1(Class1943 class1943_0)
		{
			return PointHelper.Distance(unitPoint_0.XWhole, unitPoint_0.YWhole, class1943_0.unitPoint_0.XWhole, class1943_0.unitPoint_0.YWhole, bool_0: true);
		}
	}

	[CompilerGenerated]
	private sealed class Class1955
	{
		public Class1954 class1954_0;

		public IDrawObject idrawObject_0;

		public bool method_0(UnitPoint unitPoint_0)
		{
			return !idrawObject_0.PointInObject(class1954_0.connectPartsManuallyCommand_0.CurrentCanvas, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1956
	{
		public CAMShapeTool shape;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.CommoncutGroupId == shape.CommoncutGroupId;
		}
	}

	[CompilerGenerated]
	private sealed class Class1957
	{
		public List<UnitPoint> list_0;

		public LineParameter lineParam;

		public double method_0(UnitPoint unitPoint_0)
		{
			return PointHelper.Distance(lineParam.StartPoint, unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class1958
	{
		public Class1957 class1957_0;

		public List<UnitPoint> list_0;

		public void method_0(int int_0)
		{
			UnitPoint unitPoint_ = UnitPoint.Empty;
			LineHelper.LinesIntersect(list_0[int_0], list_0[int_0 + 1], class1957_0.lineParam.StartPoint, class1957_0.lineParam.EndPoint, ref unitPoint_, bool_0: false, bool_1: true);
			if (!unitPoint_.IsEmpty)
			{
				class1957_0.list_0.Add(unitPoint_);
			}
		}
	}

	private readonly PartConnectionEventArgs partConnectionEventArgs_0;

	private static int int_0;

	private double double_0;

	private string string_0 = string.Empty;

	private LineTool lineTool_1;

	private LineTool lineTool_2;

	private LineTool lineTool_3;

	private LineTool lineTool_4;

	private UnitPoint unitPoint_1;

	[CompilerGenerated]
	private IDrawObject idrawObject_0;

	[CompilerGenerated]
	private IDrawObject idrawObject_1;

	[CompilerGenerated]
	private UnitPoint unitPoint_2;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private List<ConnectionData> list_0;

	[CompilerGenerated]
	private ConnectingResult connectingResult_0;

	[CompilerGenerated]
	private ConnectingResult connectingResult_1;

	[CompilerGenerated]
	private CAMShapeTool camshapeTool_0;

	[CompilerGenerated]
	private CAMShapeTool camshapeTool_1;

	[CompilerGenerated]
	private IDrawObject idrawObject_2;

	[CompilerGenerated]
	private IDrawObject idrawObject_3;

	[CompilerGenerated]
	private UnitPoint unitPoint_3;

	[CompilerGenerated]
	private UnitPoint unitPoint_4;

	private IDrawObject PreviousObject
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

	private IDrawObject NextObject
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

	private UnitPoint CornerConnectingPoint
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

	public bool IsCurrentConnectionOnCorner
	{
		[CompilerGenerated]
		get
		{
			return bool_3;
		}
		[CompilerGenerated]
		set
		{
			bool_3 = value;
		}
	}

	public List<ConnectionData> ConnectionData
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

	public ConnectingResult ConnectingResultA
	{
		[CompilerGenerated]
		get
		{
			return connectingResult_0;
		}
		[CompilerGenerated]
		set
		{
			connectingResult_0 = value;
		}
	}

	public ConnectingResult ConnectingResultB
	{
		[CompilerGenerated]
		get
		{
			return connectingResult_1;
		}
		[CompilerGenerated]
		set
		{
			connectingResult_1 = value;
		}
	}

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
			return idrawObject_2;
		}
		[CompilerGenerated]
		set
		{
			idrawObject_2 = value;
		}
	}

	private IDrawObject Object2
	{
		[CompilerGenerated]
		get
		{
			return idrawObject_3;
		}
		[CompilerGenerated]
		set
		{
			idrawObject_3 = value;
		}
	}

	private UnitPoint PointOnShape1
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

	private UnitPoint PointOnShape2
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_4;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_4 = value;
		}
	}

	public ConnectPartsManuallyCommand()
	{
		partConnectionEventArgs_0 = new PartConnectionEventArgs
		{
			IsNewPart = true
		};
		LineOffset = -1.0;
		CaptureSnapPoint = true;
		ConnectionData = new List<ConnectionData>();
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
				if (IsCurrentConnectionOnCorner)
				{
					method_13(mousePoint);
				}
				else
				{
					method_10(mousePoint);
				}
			}
		}
		else
		{
			MousePoint = mousePoint;
			if (commandSenderType == CommandEnums.CommandSenderType.MouseDown && !method_21(MousePoint))
			{
				CurrentCanvas.SetCommand(new NoneCommand());
			}
			ShowCommandStatus(CurrentCommandStatusExtended);
			CurrentCanvas.DoInvalidate();
		}
	}

	public override void Cancel()
	{
		method_25();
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

	private void method_1(CAMShapeTool camshapeTool_2, CAMShapeTool camshapeTool_3, ref ConnectionData connectionData_0, ConnectingResult connectingResult_2, ConnectingResult connectingResult_3)
	{
		if (connectionData_0 == null || connectionData_0.ConnectionLine1 == null || connectionData_0.ConnectionLine2 == null)
		{
			return;
		}
		LineTool connectionLine = connectionData_0.ConnectionLine1;
		LineTool connectionLine2 = connectionData_0.ConnectionLine2;
		if (!ConnectPartCommandHelper.IsValidConnection(connectionLine, connectionLine2, camshapeTool_2, camshapeTool_3, CurrentCanvas as WPFCamCanvas))
		{
			MessageBoxResult dialogResult = Common.ShowMessage(CustomResourceManager.GetUIMessage("INVALID_PART_CONNECTION_MESSAGE"), CustomResourceManager.GetUIMessage("INVALID_PART_CONNECTION"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (dialogResult == MessageBoxResult.No || dialogResult == MessageBoxResult.Cancel)
			{
				return;
			}
		}
		UnitPoint unitPoint = UnitPoint.Null;
		UnitPoint unitPoint2 = UnitPoint.Null;
		List<Class1943> list = method_27(unitPoint_1, MousePoint, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects);
		if (!list.IsNullOrEmpty())
		{
			unitPoint = list.First().unitPoint_0;
			unitPoint2 = list.Last().unitPoint_0;
		}
		List<IDrawObject> list2 = ConnectPartCommandHelper.UpdateCloseShape(connectingResult_2.OuterCloseShapeDrawObjects, connectionData_0.ShapeData1.EffectiveObject1, connectionData_0.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint, CurrentCanvas, bool_0: true, ref connectionData_0);
		List<IDrawObject> collection = ConnectPartCommandHelper.UpdateCloseShape(connectingResult_3.OuterCloseShapeDrawObjects, connectionData_0.ShapeData2.EffectiveObject1, connectionData_0.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint2, CurrentCanvas, bool_0: false, ref connectionData_0);
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(wPFCamCanvas, CamShapeTool1, CamShapeTool2, null, connectionLine, connectionLine2))
		{
			return;
		}
		list2.AddRange(collection);
		list2.Add(connectionLine);
		list2.Add(connectionLine2);
		List<CloseShapeTool> list3 = camshapeTool_2.CAMShapeParam.ClosedShapeInnerObjects.ToList();
		list3.AddRange(camshapeTool_3.CAMShapeParam.ClosedShapeInnerObjects.ToList());
		List<CloseShapeTool> list4 = camshapeTool_2.CAMShapeParam.MarkingShapes.ToList();
		list4.AddRange(camshapeTool_3.CAMShapeParam.MarkingShapes.ToList());
		List<CloseShapeTool> list5 = camshapeTool_2.CAMShapeParam.OpenShapes.ToList();
		list5.AddRange(camshapeTool_3.CAMShapeParam.OpenShapes.ToList());
		List<IDrawObject> list6 = camshapeTool_2.CAMShapeParam.CommonCutObjects.ToList();
		list6.AddRange(camshapeTool_3.CAMShapeParam.CommonCutObjects.ToList());
		List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list2);
		if (closeShapes.IsNullOrEmpty())
		{
			method_25();
			return;
		}
		closeShapes.AddRange(list3);
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, list4, list5, list6);
		if (cAMShapeTool == null)
		{
			method_25();
			return;
		}
		cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
		cAMShapeTool.DrawingFillColor = camshapeTool_2.DrawingFillColor;
		int_0++;
		if (!camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
		}
		if (!camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
			}
			else
			{
				cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange(new List<ConnectionData>(camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList));
			}
		}
		if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			connectionData_0.ConnectionIndex = int_0;
			connectionData_0.ParticipantCamShapes.Add(camshapeTool_2);
			connectionData_0.ParticipantCamShapes.Add(camshapeTool_3);
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(new List<ConnectionData> { connectionData_0 });
		}
		else
		{
			connectionData_0.ConnectionIndex = int_0;
			ConnectionData connectionData = connectionData_0;
			if (camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				connectionData_0.ParticipantCamShapes.Add(camshapeTool_2);
			}
			else
			{
				ConnectionData connectionData2 = camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
				if (connectionData2 != null)
				{
					connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
				}
			}
			if (camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				connectionData_0.ParticipantCamShapes.Add(camshapeTool_3);
			}
			else
			{
				ConnectionData connectionData3 = camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
				if (connectionData3 != null)
				{
					connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
				}
			}
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_0);
		}
		Dictionary<string, UndoRedoPartConnectionData> dictionary = null;
		if (camshapeTool_2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
			}
			method_29(wPFCamCanvas, camshapeTool_2, dictionary);
		}
		if (camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
			}
			method_29(wPFCamCanvas, camshapeTool_3, dictionary);
		}
		ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_2);
		ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_3);
		WPFCamCanvas wPFCamCanvas2 = CurrentCanvas as WPFCamCanvas;
		wPFCamCanvas2.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_2);
		wPFCamCanvas2.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_3);
		ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, camshapeTool_2, camshapeTool_3);
		if (string_0 == string.Empty)
		{
			string_0 = ApplicationExtensions.GetUniqueGroupPartFileName();
		}
		cAMShapeTool.Data = string_0;
		new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, string_0);
		ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
		wPFCamCanvas.DataModel.DeselectedAllShapes();
		partConnectionEventArgs_0.IsNewPart = partConnectionEventArgs_0.PartData.Count == 0;
		partConnectionEventArgs_0.PartData.Add(camshapeTool_2.Data);
		partConnectionEventArgs_0.PartData.Add(camshapeTool_3.Data);
		partConnectionEventArgs_0.PartData.Remove(string_0);
		partConnectionEventArgs_0.ConnectedShape = cAMShapeTool;
		partConnectionEventArgs_0.ConnectingLines.Clear();
		partConnectionEventArgs_0.ConnectingLines.Add(connectionLine);
		partConnectionEventArgs_0.ConnectingLines.Add(connectionLine2);
		List<LineTool> collection2 = new List<LineTool>();
		List<CAMShapeTool> list7 = new List<CAMShapeTool>();
		list7.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_2, ref collection2));
		list7.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_3, ref collection2));
		partConnectionEventArgs_0.RealShapesToConnect = list7;
		partConnectionEventArgs_0.ConnectingLines.InsertRange(0, collection2);
		CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(camshapeTool_2, camshapeTool_3, cAMShapeTool, dictionary));
		ConnectPartCommandHelper.ConnectPartManually_OnPartConnected(CurrentCanvas as WPFCamCanvas, partConnectionEventArgs_0);
	}

	private ConnectionData method_2(UnitPoint unitPoint_5, UnitPoint unitPoint_6, List<IDrawObject> list_1, List<IDrawObject> list_2)
	{
		double lineOffset = LineOffset;
		ConnectionData connectionData = new ConnectionData();
		connectionData.ShapeData1.CamShapeId = CamShapeTool1.UniqueID;
		connectionData.ShapeData2.CamShapeId = CamShapeTool2.UniqueID;
		ConnectionData connectionData2 = connectionData;
		List<LineTool> connectingLinesFromPoints = GetConnectingLinesFromPoints(unitPoint_5, unitPoint_6, lineOffset);
		LineTool lineTool = connectingLinesFromPoints[0];
		LineTool lineTool2 = connectingLinesFromPoints[1];
		List<Class1943> list = method_27(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, list_1, list_2);
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		LineParameter lineParameter = null;
		LineParameter lineParameter2 = null;
		if (list.Any())
		{
			Class1943 @class = list.First();
			Class1943 class2 = list.Last();
			connectionData2.ShapeData1.EffectiveObject1 = @class.idrawObject_0.CloneDrawingObjectWithSameId();
			connectionData2.ShapeData2.EffectiveObject1 = class2.idrawObject_0.CloneDrawingObjectWithSameId();
			lineParameter = new LineParameter(@class.unitPoint_0, class2.unitPoint_0);
		}
		List<Class1943> list2 = method_27(lineTool2.LineParam.EndPoint, lineTool2.LineParam.StartPoint, list_1, list_2);
		if (list2.IsNullOrEmpty())
		{
			return null;
		}
		if (list2.Any())
		{
			Class1943 class3 = list2.First();
			Class1943 class4 = list2.Last();
			if (!connectionData2.ShapeData1.EffectiveObject1.Id.Equals(class3.idrawObject_0.Id))
			{
				connectionData2.ShapeData1.EffectiveObject2 = class3.idrawObject_0.CloneDrawingObjectWithSameId();
			}
			if (!connectionData2.ShapeData2.EffectiveObject1.Id.Equals(class4.idrawObject_0.Id))
			{
				connectionData2.ShapeData2.EffectiveObject2 = class4.idrawObject_0.CloneDrawingObjectWithSameId();
			}
			lineParameter2 = new LineParameter(class4.unitPoint_0, class3.unitPoint_0);
			LineTool connectionLine = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter) as LineTool;
			LineTool connectionLine2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2) as LineTool;
			connectionData2.ConnectionLine1 = connectionLine;
			connectionData2.ConnectionLine2 = connectionLine2;
			if (connectionData2.ShapeData1.EffectiveObject2 == null)
			{
				Merge merge = new Merge();
				merge.ConnectionPoint1 = lineParameter.StartPoint;
				merge.ConnectionPoint2 = lineParameter2.EndPoint;
				Merge revertConnectionType = merge;
				connectionData2.ShapeData1.RevertConnectionType = revertConnectionType;
			}
			if (connectionData2.ShapeData2.EffectiveObject2 == null)
			{
				Merge merge2 = new Merge();
				merge2.ConnectionPoint1 = lineParameter2.StartPoint;
				merge2.ConnectionPoint2 = lineParameter.EndPoint;
				Merge revertConnectionType2 = merge2;
				connectionData2.ShapeData2.RevertConnectionType = revertConnectionType2;
			}
		}
		return connectionData2;
	}

	private ConnectionData method_3(ConnectingResult connectingResult_2, ConnectingResult connectingResult_3, double double_1, UnitPoint unitPoint_5, UnitPoint unitPoint_6, UnitPoint unitPoint_7, UnitPoint unitPoint_8)
	{
		ConnectionData connectionData = new ConnectionData();
		connectionData.ShapeData1.CamShapeId = CamShapeTool1.UniqueID;
		connectionData.ShapeData2.CamShapeId = CamShapeTool2.UniqueID;
		ConnectionData connectionData2 = connectionData;
		UnitPoint unitPoint = UnitPoint.Null;
		LineParameter lineParameter = null;
		LineParameter lineParameter2 = null;
		List<IDrawObject> list = method_24(connectingResult_2, CornerConnectingPoint, double_1);
		if (list == null)
		{
			return null;
		}
		IDrawObject drawObject = list.First();
		IDrawObject drawObject2 = list.Last();
		if (drawObject is LineTool && drawObject2 is LineTool)
		{
			unitPoint = method_14(drawObject as LineTool, drawObject2 as LineTool);
			if (unitPoint == UnitPoint.Null)
			{
				return null;
			}
			connectionData2.ShapeData1.EffectiveObject1 = drawObject.CloneDrawingObjectWithSameId();
			connectionData2.ShapeData1.EffectiveObject2 = drawObject2.CloneDrawingObjectWithSameId();
		}
		else if (drawObject is LineTool && drawObject2 is CurveTool)
		{
			unitPoint = method_15(drawObject as LineTool, drawObject2 as CurveTool);
			if (unitPoint == UnitPoint.Null)
			{
				return null;
			}
			connectionData2.ShapeData1.EffectiveObject1 = drawObject.CloneDrawingObjectWithSameId();
			connectionData2.ShapeData1.EffectiveObject2 = drawObject2.CloneDrawingObjectWithSameId();
		}
		else if (drawObject is CurveTool && drawObject2 is LineTool)
		{
			unitPoint = method_16(drawObject as CurveTool, drawObject2 as LineTool);
			if (unitPoint == UnitPoint.Null)
			{
				return null;
			}
			connectionData2.ShapeData1.EffectiveObject1 = drawObject.CloneDrawingObjectWithSameId();
			connectionData2.ShapeData1.EffectiveObject2 = drawObject2.CloneDrawingObjectWithSameId();
		}
		if (connectionData2.ShapeData1.EffectiveObject1 == null && connectionData2.ShapeData1.EffectiveObject2 == null)
		{
			return null;
		}
		LineTool lineTool_ = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_7, unitPoint_8)) as LineTool;
		Class1943 @class = method_28(lineTool_, connectingResult_3.OuterCloseShapeDrawObjects, unitPoint);
		if (@class != null)
		{
			connectionData2.ShapeData2.EffectiveObject1 = @class.idrawObject_0.CloneDrawingObjectWithSameId();
			lineParameter = new LineParameter(unitPoint, @class.unitPoint_0);
		}
		if (connectionData2.ShapeData2.EffectiveObject1 == null)
		{
			return null;
		}
		List<Class1943> list2 = method_27(unitPoint_5, unitPoint_6, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects);
		if (list2.IsNullOrEmpty())
		{
			return null;
		}
		if (list2.Any())
		{
			Class1943 class2 = list2.First();
			Class1943 class3 = list2.Last();
			if (!connectionData2.ShapeData1.EffectiveObject1.Id.Equals(class2.idrawObject_0.Id))
			{
				connectionData2.ShapeData1.EffectiveObject2 = class2.idrawObject_0.CloneDrawingObjectWithSameId();
			}
			if (!connectionData2.ShapeData2.EffectiveObject1.Id.Equals(class3.idrawObject_0.Id))
			{
				connectionData2.ShapeData2.EffectiveObject2 = class3.idrawObject_0.CloneDrawingObjectWithSameId();
			}
			lineParameter2 = new LineParameter(class3.unitPoint_0, class2.unitPoint_0);
			LineTool connectionLine = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter) as LineTool;
			LineTool connectionLine2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter2) as LineTool;
			connectionData2.ConnectionLine1 = connectionLine;
			connectionData2.ConnectionLine2 = connectionLine2;
			if (connectionData2.ShapeData1.EffectiveObject2 == null)
			{
				Merge merge = new Merge();
				merge.ConnectionPoint1 = lineParameter.StartPoint;
				merge.ConnectionPoint2 = lineParameter2.EndPoint;
				Merge revertConnectionType = merge;
				connectionData2.ShapeData1.RevertConnectionType = revertConnectionType;
			}
			if (connectionData2.ShapeData2.EffectiveObject2 == null)
			{
				Merge merge2 = new Merge();
				merge2.ConnectionPoint1 = lineParameter2.StartPoint;
				merge2.ConnectionPoint2 = lineParameter.EndPoint;
				Merge revertConnectionType2 = merge2;
				connectionData2.ShapeData2.RevertConnectionType = revertConnectionType2;
			}
		}
		return connectionData2;
	}

	public static List<LineTool> GetConnectingLinesFromPoints(UnitPoint unitPoint_5, UnitPoint unitPoint_6, double double_1)
	{
		double num = LineHelper.LineAngle(unitPoint_5, unitPoint_6);
		double_1 /= 2.0;
		double num2 = ConversionHelper.DegressToRadians(num + 90.0);
		UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_5, num2, double_1, bool_0: false);
		UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_6, num2, double_1, bool_0: false);
		double num3 = ConversionHelper.DegressToRadians(num - 90.0);
		UnitPoint p3 = HitUtil.LineEndpointFloating(unitPoint_6, num3, double_1, bool_0: false);
		UnitPoint p4 = HitUtil.LineEndpointFloating(unitPoint_5, num3, double_1, bool_0: false);
		LineTool item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2)) as LineTool;
		LineTool item2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p3, p4)) as LineTool;
		List<LineTool> list = new List<LineTool>();
		list.Add(item);
		list.Add(item2);
		return list;
	}

	public List<LineTool> GetConnectingLinesFromPointsV2(UnitPoint unitPoint_5, UnitPoint unitPoint_6, double double_1, UnitPoint unitPoint_7, UnitPoint unitPoint_8, UnitPoint unitPoint_9, UnitPoint unitPoint_10, double double_2, double double_3, List<IDrawObject> list_1, List<IDrawObject> list_2, out bool bool_4)
	{
		bool_4 = true;
		double num = LineHelper.LineAngle(unitPoint_5, unitPoint_6);
		LineTool lineTool = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_5, unitPoint_6)) as LineTool;
		lineTool.LineParam.Angle = num;
		double num2 = LineHelper.AngleBetweenTwoLines(unitPoint_7, unitPoint_8, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
		double num3 = LineHelper.AngleBetweenTwoLines(unitPoint_9, unitPoint_10, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
		UnitPoint p = UnitPoint.Empty;
		UnitPoint p2 = UnitPoint.Empty;
		UnitPoint p3 = UnitPoint.Empty;
		UnitPoint p4 = UnitPoint.Empty;
		double double_4 = PointHelper.Distance(unitPoint_5, unitPoint_6);
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, ConversionHelper.DegressToRadians(0.0), double_4, bool_0: false);
		if (num2 > num3)
		{
			double num4 = ConversionHelper.DegressToRadians(double_3);
			double num5 = ConversionHelper.DegressToRadians(90.0);
			p = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, 0.0, bool_0: false);
			p2 = HitUtil.LineEndpointFloating(unitPoint, num4, 0.0, bool_0: false);
			p3 = HitUtil.LineEndpointFloating(unitPoint, num5, double_1, bool_0: false);
			p4 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num5, double_1, bool_0: false);
		}
		else if (num2 < num3)
		{
			double num4 = ConversionHelper.DegressToRadians(double_2);
			double num5 = ConversionHelper.DegressToRadians(-90.0);
			p = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, 0.0, bool_0: false);
			p2 = HitUtil.LineEndpointFloating(unitPoint, num4, 0.0, bool_0: false);
			p3 = HitUtil.LineEndpointFloating(unitPoint, num5, double_1, bool_0: false);
			p4 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num5, double_1, bool_0: false);
		}
		LineTool lineTool2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2)) as LineTool;
		LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p3, p4)) as LineTool;
		lineTool2.RotateShape(num, CornerConnectingPoint);
		lineTool3.RotateShape(num, CornerConnectingPoint);
		IDrawObject idrawObject_ = list_1.First();
		IDrawObject idrawObject_2 = list_1.Last();
		IDrawObject idrawObject_3 = list_2.First();
		IDrawObject idrawObject_4 = list_2.Last();
		if (num2 > num3)
		{
			List<LineTool> list = method_4(lineTool3, idrawObject_4, idrawObject_, unitPoint_6, unitPoint_5, LineOffset);
			lineTool3 = list[0];
			bool_4 = false;
		}
		else if (num2 < num3)
		{
			List<LineTool> list2 = new List<LineTool>();
			list2 = method_4(lineTool3, idrawObject_3, idrawObject_2, unitPoint_6, unitPoint_5, LineOffset);
			lineTool3 = list2[0];
			bool_4 = true;
		}
		if (!lineTool2.LineParam.StartPoint.EqualsInPrecision4(lineTool3.LineParam.EndPoint) && !lineTool2.LineParam.EndPoint.EqualsInPrecision4(lineTool3.LineParam.StartPoint))
		{
			List<LineTool> list3 = new List<LineTool>();
			list3.Add(lineTool2);
			list3.Add(lineTool3);
			return list3;
		}
		return null;
	}

	public List<LineTool> GetConnectingLinesFromPointsV3(UnitPoint unitPoint_5, UnitPoint unitPoint_6, double double_1, UnitPoint unitPoint_7, UnitPoint unitPoint_8, UnitPoint unitPoint_9, UnitPoint unitPoint_10, double double_2, double double_3, ref List<IDrawObject> list_1, ref List<IDrawObject> list_2, List<IDrawObject> list_3, List<IDrawObject> list_4, out bool bool_4)
	{
		bool_4 = true;
		double num = LineHelper.LineAngle(unitPoint_5, unitPoint_6);
		LineTool lineTool = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_5, unitPoint_6)) as LineTool;
		lineTool.LineParam.Angle = num;
		double num2 = LineHelper.AngleBetweenTwoLines(unitPoint_7, unitPoint_8, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
		double num3 = LineHelper.AngleBetweenTwoLines(unitPoint_9, unitPoint_10, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
		UnitPoint p = UnitPoint.Empty;
		UnitPoint p2 = UnitPoint.Empty;
		UnitPoint p3 = UnitPoint.Empty;
		UnitPoint p4 = UnitPoint.Empty;
		double double_4 = PointHelper.Distance(unitPoint_5, unitPoint_6);
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, ConversionHelper.DegressToRadians(0.0), double_4, bool_0: false);
		if (num2 > num3)
		{
			double num4 = ConversionHelper.DegressToRadians(double_3);
			double num5 = ConversionHelper.DegressToRadians(90.0);
			p = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, 0.0, bool_0: false);
			p2 = HitUtil.LineEndpointFloating(unitPoint, num4, 0.0, bool_0: false);
			p3 = HitUtil.LineEndpointFloating(unitPoint, num5, double_1, bool_0: false);
			p4 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num5, double_1, bool_0: false);
		}
		else if (num2 < num3)
		{
			double num4 = ConversionHelper.DegressToRadians(double_2);
			double num5 = ConversionHelper.DegressToRadians(-90.0);
			p = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, 0.0, bool_0: false);
			p2 = HitUtil.LineEndpointFloating(unitPoint, num4, 0.0, bool_0: false);
			p3 = HitUtil.LineEndpointFloating(unitPoint, num5, double_1, bool_0: false);
			p4 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num5, double_1, bool_0: false);
		}
		else if (num2.EqualsInPrecision4(num3))
		{
			double num4 = ConversionHelper.DegressToRadians(double_2);
			double num5 = ConversionHelper.DegressToRadians(-90.0);
			p = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, 0.0, bool_0: false);
			p2 = HitUtil.LineEndpointFloating(unitPoint, num4, 0.0, bool_0: false);
			p3 = HitUtil.LineEndpointFloating(unitPoint, num5, double_1, bool_0: false);
			p4 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num5, double_1, bool_0: false);
		}
		LineTool lineTool2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2)) as LineTool;
		LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p3, p4)) as LineTool;
		lineTool2.RotateShape(num, CornerConnectingPoint);
		lineTool3.RotateShape(num, CornerConnectingPoint);
		IDrawObject drawObject = list_1.First();
		IDrawObject drawObject2 = list_1.Last();
		IDrawObject drawObject3 = list_2.First();
		IDrawObject drawObject4 = list_2.Last();
		List<Class1943> list = method_27(lineTool3.LineParam.EndPoint, lineTool3.LineParam.StartPoint, list_3, list_4);
		if (list != null && list.Any())
		{
			if (list != null || list.Any())
			{
				Class1943 @class = list.First();
				Class1943 class2 = list.Last();
				if (num2 > num3)
				{
					drawObject4 = class2.idrawObject_0;
					drawObject = @class.idrawObject_0;
					list_2[1] = drawObject4;
					list_1[0] = drawObject;
					List<LineTool> list2 = method_4(lineTool3, drawObject4, drawObject, unitPoint_6, unitPoint_5, double_1);
					lineTool3 = list2[0];
					bool_4 = false;
				}
				else if (num2 < num3)
				{
					drawObject2 = @class.idrawObject_0;
					drawObject3 = class2.idrawObject_0;
					list_2[0] = drawObject3;
					list_1[1] = drawObject2;
					List<LineTool> list3 = new List<LineTool>();
					list3 = method_4(lineTool3, drawObject3, drawObject2, unitPoint_6, unitPoint_5, double_1);
					lineTool3 = list3[0];
					bool_4 = true;
				}
				else if (num2.EqualsInPrecision4(num3))
				{
					drawObject2 = @class.idrawObject_0;
					drawObject3 = class2.idrawObject_0;
					list_2[0] = drawObject3;
					list_1[1] = drawObject2;
					List<LineTool> list4 = new List<LineTool>();
					list4 = method_4(lineTool3, drawObject3, drawObject2, unitPoint_6, unitPoint_5, LineOffset);
					lineTool3 = list4[0];
					bool_4 = true;
				}
			}
			if (!lineTool2.LineParam.StartPoint.EqualsInPrecision4(lineTool3.LineParam.EndPoint) && !lineTool2.LineParam.EndPoint.EqualsInPrecision4(lineTool3.LineParam.StartPoint))
			{
				List<LineTool> list5 = new List<LineTool>();
				list5.Add(lineTool2);
				list5.Add(lineTool3);
				return list5;
			}
			return null;
		}
		return null;
	}

	private List<LineTool> method_4(LineTool lineTool_5, IDrawObject idrawObject_4, IDrawObject idrawObject_5, UnitPoint unitPoint_5, UnitPoint unitPoint_6, double double_1)
	{
		LineParameter lineToConnect = ConnectPartCommandHelper.GetLineToConnect(idrawObject_4, idrawObject_5, lineTool_5.LineParam, unitPoint_5, unitPoint_6, ref double_1);
		if (!lineToConnect.StartPoint.IsEmpty && !lineToConnect.EndPoint.IsEmpty)
		{
			LineTool item = ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineToConnect) as LineTool;
			List<LineTool> list = new List<LineTool>();
			list.Add(item);
			return list;
		}
		return null;
	}

	public IDrawObject GetObjectByPoint(UnitPoint unitPoint_5, CloseShapeTool closeShapeTool_0)
	{
		foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
		{
			if (drawingObject.PointInObject(CurrentCanvas, unitPoint_5))
			{
				return drawingObject;
			}
		}
		return null;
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

	private void method_6()
	{
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
		CamShapeTool1 = null;
		CamShapeTool2 = null;
		Object1 = null;
		Object2 = null;
		PointOnShape1 = UnitPoint.Empty;
		PointOnShape2 = UnitPoint.Empty;
	}

	private bool method_7()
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

	private void method_8(UnitPoint unitPoint_5, double double_1)
	{
		double double_2 = double_1 / 2.0;
		unitPoint_1 = unitPoint_5;
		CornerConnectingPoint = unitPoint_5;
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

	private void method_9(UnitPoint unitPoint_5, UnitPoint unitPoint_6, double double_1)
	{
		double double_2 = double_1 / 2.0;
		double num = ConversionHelper.DegressToRadians(-90.0);
		double num2 = ConversionHelper.DegressToRadians(90.0);
		double double_3 = PointHelper.Distance(unitPoint_5, unitPoint_6);
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_5, 0.0, double_3, bool_0: false);
		UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_5, num, double_2, bool_0: false);
		UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(unitPoint_5, num2, double_2, bool_0: false);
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

	private void method_10(UnitPoint unitPoint_5)
	{
		method_9(unitPoint_1, unitPoint_5, LineOffset);
		double degree = LineHelper.LineAngle(unitPoint_1, unitPoint_5);
		lineTool_1.RotateShape(degree, unitPoint_1);
		lineTool_2.RotateShape(degree, unitPoint_1);
		lineTool_3.RotateShape(degree, unitPoint_1);
		lineTool_4.RotateShape(degree, unitPoint_1);
	}

	private void method_11(UnitPoint unitPoint_5, double double_1)
	{
		CurveParameter curveParameter = null;
		LineParameter lineParameter = null;
		CurveParameter curveParameter2 = null;
		LineParameter lineParameter2 = null;
		if (PreviousObject is LineTool && NextObject is LineTool)
		{
			lineParameter = (NextObject as LineTool).LineParam;
			lineParameter2 = (PreviousObject as LineTool).LineParam;
			method_12(unitPoint_5, double_1, lineParameter.EndPoint, lineParameter.StartPoint, lineParameter2.EndPoint, lineParameter2.StartPoint, lineParameter.Angle, lineParameter2.Angle);
			return;
		}
		if (PreviousObject is CurveTool && NextObject is LineTool)
		{
			lineParameter = (NextObject as LineTool).LineParam;
			curveParameter2 = (PreviousObject as CurveTool).CurveParam;
			LineTool lineTool = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParameter2.ArcCenter, CornerConnectingPoint)) as LineTool;
			method_12(unitPoint_5, double_1, lineParameter.EndPoint, lineParameter.StartPoint, lineTool.LineParam.EndPoint, lineTool.LineParam.StartPoint, lineParameter.Angle, lineTool.LineParam.Angle);
		}
		if (PreviousObject is LineTool && NextObject is CurveTool)
		{
			curveParameter = (NextObject as CurveTool).CurveParam;
			lineParameter2 = (PreviousObject as LineTool).LineParam;
			LineTool lineTool2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParameter.ArcCenter, CornerConnectingPoint)) as LineTool;
			method_12(unitPoint_5, double_1, lineTool2.LineParam.EndPoint, lineTool2.LineParam.StartPoint, lineParameter2.EndPoint, lineParameter2.StartPoint, lineTool2.LineParam.Angle, lineParameter2.Angle);
		}
	}

	private void method_12(UnitPoint unitPoint_5, double double_1, UnitPoint unitPoint_6, UnitPoint unitPoint_7, UnitPoint unitPoint_8, UnitPoint unitPoint_9, double double_2, double double_3)
	{
		double angle = LineHelper.LineAngle(CornerConnectingPoint, unitPoint_5);
		LineTool lineTool = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(CornerConnectingPoint, unitPoint_5)) as LineTool;
		lineTool.LineParam.Angle = angle;
		double num = LineHelper.AngleBetweenTwoLines(unitPoint_6, unitPoint_7, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
		double num2 = LineHelper.AngleBetweenTwoLines(unitPoint_8, unitPoint_9, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
		double num3 = ConversionHelper.DegressToRadians(-90.0);
		double num4 = ConversionHelper.DegressToRadians(90.0);
		UnitPoint unitPoint = UnitPoint.Empty;
		UnitPoint unitPoint2 = UnitPoint.Empty;
		UnitPoint unitPoint3 = UnitPoint.Empty;
		UnitPoint unitPoint4 = UnitPoint.Empty;
		double double_4 = PointHelper.Distance(CornerConnectingPoint, unitPoint_5);
		UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(CornerConnectingPoint, ConversionHelper.DegressToRadians(0.0), double_4, bool_0: false);
		if (num > num2)
		{
			num3 = ConversionHelper.DegressToRadians(double_3);
			num4 = ConversionHelper.DegressToRadians(90.0);
			unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, num3, 0.0, bool_0: false);
			unitPoint2 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, double_1, bool_0: false);
			unitPoint3 = HitUtil.LineEndpointFloating(unitPoint5, num4, double_1, bool_0: false);
			unitPoint4 = HitUtil.LineEndpointFloating(unitPoint5, num3, 0.0, bool_0: false);
		}
		else if (num < num2)
		{
			num3 = ConversionHelper.DegressToRadians(double_2);
			num4 = ConversionHelper.DegressToRadians(-90.0);
			unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, num3, 0.0, bool_0: false);
			unitPoint2 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, double_1, bool_0: false);
			unitPoint3 = HitUtil.LineEndpointFloating(unitPoint5, num4, double_1, bool_0: false);
			unitPoint4 = HitUtil.LineEndpointFloating(unitPoint5, num3, 0.0, bool_0: false);
		}
		else if (num.EqualsInPrecision4(num2))
		{
			num3 = ConversionHelper.DegressToRadians(double_2);
			num4 = ConversionHelper.DegressToRadians(-90.0);
			unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, num3, 0.0, bool_0: false);
			unitPoint2 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, double_1, bool_0: false);
			unitPoint3 = HitUtil.LineEndpointFloating(unitPoint5, num4, double_1, bool_0: false);
			unitPoint4 = HitUtil.LineEndpointFloating(unitPoint5, num3, 0.0, bool_0: false);
		}
		lineTool_1.LineParam.StartPoint = unitPoint;
		lineTool_1.LineParam.EndPoint = unitPoint2;
		lineTool_2.LineParam.StartPoint = unitPoint2;
		lineTool_2.LineParam.EndPoint = unitPoint3;
		lineTool_3.LineParam.StartPoint = unitPoint3;
		lineTool_3.LineParam.EndPoint = unitPoint4;
		lineTool_4.LineParam.StartPoint = unitPoint4;
		lineTool_4.LineParam.EndPoint = unitPoint;
	}

	private void method_13(UnitPoint unitPoint_5)
	{
		method_11(unitPoint_5, LineOffset);
		double degree = LineHelper.LineAngle(CornerConnectingPoint, unitPoint_5);
		lineTool_1.RotateShape(degree, CornerConnectingPoint);
		lineTool_2.RotateShape(degree, CornerConnectingPoint);
		lineTool_3.RotateShape(degree, CornerConnectingPoint);
		lineTool_4.RotateShape(degree, CornerConnectingPoint);
	}

	public void InitializeProjectionLinesV2(UnitPoint unitPoint_5, double double_1, double double_2, ConnectingResult connectingResult_2)
	{
		int objectIndex = connectingResult_2.ObjectIndex;
		if (objectIndex.Equals(-1) || !connectingResult_2.OuterCloseShapeDrawObjects.Any())
		{
			return;
		}
		List<IDrawObject> outerCloseShapeDrawObjects = connectingResult_2.OuterCloseShapeDrawObjects;
		IDrawObject drawObject = outerCloseShapeDrawObjects[objectIndex];
		if (drawObject.ShapeParam.IsGeneratedObject())
		{
			int previousIndex = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
			if (previousIndex < 0)
			{
				return;
			}
			int nextIndex = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
			if (nextIndex >= 0)
			{
				PreviousObject = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
				NextObject = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
				if (PreviousObject is LineTool && NextObject is LineTool)
				{
					method_17(double_2);
				}
				else if ((PreviousObject is CurveTool && NextObject is LineTool) || (PreviousObject is LineTool && NextObject is CurveTool))
				{
					method_18(double_2);
				}
			}
			return;
		}
		UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
		UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
		bool flag = false;
		if (startPoint.IsConnected(unitPoint_5, double_1))
		{
			flag = true;
			int previousIndex2 = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
			if (previousIndex2 < 0)
			{
				return;
			}
			IDrawObject drawObject2 = outerCloseShapeDrawObjects[previousIndex2];
			if (ShapeHelper.GetEndPoint(drawObject2).IsConnected(endPoint))
			{
				PreviousObject = outerCloseShapeDrawObjects[previousIndex2].CloneDrawingObjectWithSameId();
				NextObject = drawObject.CloneDrawingObjectWithSameId();
			}
		}
		else if (!flag && endPoint.IsConnected(unitPoint_5, double_1))
		{
			flag = true;
			int nextIndex2 = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
			IDrawObject drawObject3 = outerCloseShapeDrawObjects[nextIndex2];
			if (ShapeHelper.GetStartPoint(drawObject3).IsConnected(endPoint, CommonConstants.MeetTolerance))
			{
				NextObject = outerCloseShapeDrawObjects[nextIndex2].CloneDrawingObjectWithSameId();
				PreviousObject = drawObject.CloneDrawingObjectWithSameId();
			}
		}
		if (flag)
		{
			if (PreviousObject is LineTool && NextObject is LineTool)
			{
				method_17(double_2);
			}
			else if ((PreviousObject is CurveTool && NextObject is LineTool) || (PreviousObject is LineTool && NextObject is CurveTool))
			{
				method_18(double_2);
			}
		}
	}

	private UnitPoint method_14(LineTool lineTool_5, LineTool lineTool_6, bool bool_4 = true)
	{
		if (lineTool_6 != null && lineTool_5 != null)
		{
			LineParameter lineParam = lineTool_5.LineParam;
			LineParameter lineParam2 = lineTool_6.LineParam;
			UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool_6, lineTool_5, bool_0: true, bool_1: true);
			if (unitPoint.IsNaN)
			{
				return UnitPoint.Null;
			}
			UnitPoint result = unitPoint;
			if (bool_4)
			{
				lineParam.EndPoint = unitPoint;
				lineParam2.StartPoint = unitPoint;
			}
			return result;
		}
		return UnitPoint.Null;
	}

	private UnitPoint method_15(LineTool lineTool_5, CurveTool curveTool_0, bool bool_4 = true)
	{
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint empty2 = UnitPoint.Empty;
		CurveParameter curveParameter = null;
		LineParameter lineParameter = null;
		if (lineTool_5 != null && curveTool_0 != null)
		{
			if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_5, ref empty, ref empty2, bool_0: false) == 0)
			{
				return UnitPoint.Null;
			}
			UnitPoint result = empty;
			curveParameter = curveTool_0.CurveParam;
			lineParameter = lineTool_5.LineParam;
			if (bool_4)
			{
				curveParameter.StartPoint = empty;
				lineParameter.EndPoint = empty;
			}
			return result;
		}
		return UnitPoint.Null;
	}

	private UnitPoint method_16(CurveTool curveTool_0, LineTool lineTool_5, bool bool_4 = true)
	{
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint empty2 = UnitPoint.Empty;
		CurveParameter curveParameter = null;
		LineParameter lineParameter = null;
		if (curveTool_0 != null && lineTool_5 != null)
		{
			if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_5, ref empty, ref empty2, bool_0: false) == 0)
			{
				return UnitPoint.Null;
			}
			UnitPoint result = empty;
			curveParameter = curveTool_0.CurveParam;
			lineParameter = lineTool_5.LineParam;
			if (bool_4)
			{
				curveParameter.EndPoint = empty;
				lineParameter.StartPoint = empty;
			}
			return result;
		}
		return UnitPoint.Null;
	}

	private void method_17(double double_1)
	{
		if (!(PreviousObject is LineTool) || !(NextObject is LineTool))
		{
			return;
		}
		LineParameter lineParam = (PreviousObject as LineTool).LineParam;
		LineParameter lineParam2 = (NextObject as LineTool).LineParam;
		UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(NextObject as LineTool, PreviousObject as LineTool, bool_0: true, bool_1: true);
		if (!unitPoint.IsNaN)
		{
			unitPoint_1 = unitPoint;
			CornerConnectingPoint = unitPoint;
			lineParam.EndPoint = unitPoint;
			lineParam2.StartPoint = unitPoint;
			if (!unitPoint.IsConnected(lineParam2.EndPoint))
			{
				NextObject.ShapeParam.ChangeParameterOrder();
			}
			method_19(double_1);
		}
	}

	private void method_18(double double_1)
	{
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint empty2 = UnitPoint.Empty;
		CurveParameter curveParameter = null;
		LineParameter lineParameter = null;
		if (PreviousObject is CurveTool && NextObject is LineTool)
		{
			CurveTool curveTool = PreviousObject as CurveTool;
			LineTool lineTool = NextObject as LineTool;
			if (IntersectionHelper.CurveLineIntersection(curveTool, lineTool, ref empty, ref empty2, bool_0: false) == 0)
			{
				return;
			}
			curveParameter = curveTool.CurveParam;
			lineParameter = lineTool.LineParam;
			curveParameter.EndPoint = empty;
			lineParameter.StartPoint = empty;
			if (!empty.IsConnected(lineParameter.EndPoint))
			{
				NextObject.ShapeParam.ChangeParameterOrder();
			}
		}
		if (PreviousObject is LineTool && NextObject is CurveTool)
		{
			LineTool lineTool2 = PreviousObject as LineTool;
			CurveTool curveTool2 = NextObject as CurveTool;
			if (IntersectionHelper.CurveLineIntersection(curveTool2, lineTool2, ref empty, ref empty2, bool_0: false) == 0)
			{
				return;
			}
			curveParameter = curveTool2.CurveParam;
			lineParameter = lineTool2.LineParam;
			curveParameter.StartPoint = empty;
			lineParameter.EndPoint = empty;
			if (!empty.IsConnected(curveParameter.EndPoint))
			{
				NextObject.ShapeParam.ChangeParameterOrder();
			}
		}
		if (!empty.IsNullOrEmpty() && !empty.IsNaN && !empty.IsEmpty)
		{
			CornerConnectingPoint = empty;
			method_19(double_1);
		}
	}

	private void method_19(double double_1)
	{
		double num = ConversionHelper.DegressToRadians(-90.0);
		double num2 = ConversionHelper.DegressToRadians(90.0);
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, num, 0.0, bool_0: false);
		UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num2, double_1, bool_0: false);
		lineTool_1 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint)) as LineTool;
		lineTool_1.LineParam.Angle = 0.0;
		lineTool_2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint2)) as LineTool;
		lineTool_2.LineParam.Angle = 90.0;
		lineTool_3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint2, unitPoint2)) as LineTool;
		lineTool_3.LineParam.Angle = 180.0;
		lineTool_4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint2, unitPoint)) as LineTool;
		lineTool_4.LineParam.Angle = 270.0;
	}

	private static int smethod_0(CloseShapeTool closeShapeTool_0, int int_1, UnitPoint unitPoint_5, double double_1)
	{
		List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
		IDrawObject idrawObject_ = drawingObjects[int_1];
		if (smethod_1(idrawObject_))
		{
			return int_1;
		}
		int num = ((int_1 == 0) ? (drawingObjects.Count - 1) : (int_1 - 1));
		UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_);
		UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_);
		double num2 = PointHelper.Distance(startPoint, unitPoint_5);
		double num3 = PointHelper.Distance(endPoint, unitPoint_5);
		bool flag = false;
		if (startPoint.IsConnected(unitPoint_5, double_1))
		{
			flag = true;
		}
		else if (!flag && endPoint.IsConnected(unitPoint_5, double_1))
		{
			flag = true;
		}
		if (!flag)
		{
			return int_1;
		}
		if (num2 < num3)
		{
			IDrawObject idrawObject_2 = drawingObjects[num];
			smethod_1(idrawObject_2);
			return num;
		}
		int nextIndex = ShapeHelper.GetNextIndex(int_1, drawingObjects.Count);
		IDrawObject idrawObject_3 = drawingObjects[nextIndex];
		if (smethod_1(idrawObject_3))
		{
			return nextIndex;
		}
		return int_1;
	}

	private ConnectingResult method_20(UnitPoint unitPoint_5, CAMShapeTool camshapeTool_2)
	{
		ConnectingResult connectingResult = new ConnectingResult();
		connectingResult.IsClickedOnSPorEP = false;
		connectingResult.ObjectIndex = -1;
		connectingResult.OuterCloseShapeDrawObjects = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
		ConnectingResult connectingResult2 = connectingResult;
		List<IDrawObject> list = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
		if (list.Count == 1 && list[0] is EllipseTool)
		{
			list = EllipseHelper.ConvertEllipseToLines(list[0] as EllipseTool).Cast<IDrawObject>().ToList();
			if (list.Any())
			{
				List<IDrawObject> outerCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW, bool_0: true);
				connectingResult2.OuterCloseShapeDrawObjects = outerCloseShapeDrawObjects;
			}
		}
		try
		{
			CloseShapeTool closedShapeOuterLayer = camshapeTool_2.CAMShapeParam.ClosedShapeOuterLayer;
			if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint_5))
			{
				return connectingResult2;
			}
			WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
			ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wPFCamCanvas, MousePoint);
			if (@class == null || @class.Boolean_0)
			{
				connectingResult2.OuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(connectingResult2.OuterCloseShapeDrawObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
				return connectingResult2;
			}
			double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
			if (num > 3.0)
			{
				num = 3.0;
			}
			ShapeFinder.Class2134 class2 = ShapeFinder.smethod_7(@class, MousePoint, wPFCamCanvas, null, num);
			if (class2 == null || class2.Boolean_0)
			{
				return connectingResult2;
			}
			CloseShapeTool closeShapeTool = class2.CloseShapeTool_0.CloneWithSameId();
			List<IDrawObject> list2 = closeShapeTool.CloseShapeParam.DrawingObjects;
			int int_ = class2.Int32_0;
			if (list2.Count == 1 && list2[0] is EllipseTool)
			{
				list2 = EllipseHelper.ConvertEllipseToLines(list2[0] as EllipseTool).Cast<IDrawObject>().ToList();
				if (list2.Any())
				{
					list2 = (connectingResult2.OuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(list2, CommonEnums.eArc3PDirection.kCW, bool_0: true));
					closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
					closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list2);
					int num2 = ShapeFinder.smethod_8(closeShapeTool, unitPoint_5, num);
					int_ = num2;
				}
			}
			else
			{
				List<IDrawObject> list4 = ShapeHelper.ArrangeShapesInContinuousOrder(list2, CommonEnums.eArc3PDirection.kCW, bool_0: true);
				closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
				closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list4);
				int num3 = ShapeFinder.smethod_8(closeShapeTool, unitPoint_5, num);
				int_ = num3;
				connectingResult2.OuterCloseShapeDrawObjects = list4;
			}
			int_ = smethod_0(closeShapeTool, int_, unitPoint_5, num);
			IDrawObject drawObject = list2[int_];
			if (drawObject.ShapeParam.IsGeneratedObject())
			{
				ConnectingResult connectingResult3 = new ConnectingResult();
				connectingResult3.IsClickedOnSPorEP = true;
				connectingResult3.ObjectIndex = int_;
				connectingResult3.OuterCloseShapeDrawObjects = list2;
				connectingResult2 = connectingResult3;
			}
			else
			{
				UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
				UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
				bool isClickedOnSPorEP = false;
				if (startPoint.IsConnected(unitPoint_5, num))
				{
					int previousIndex = ShapeHelper.GetPreviousIndex(int_, list2.Count);
					IDrawObject drawObject2 = list2[previousIndex];
					if (ShapeHelper.GetEndPoint(drawObject2).IsConnected(endPoint))
					{
						IDrawObject drawObject3 = list2[previousIndex].CloneDrawingObjectWithSameId();
						IDrawObject drawObject4 = drawObject.CloneDrawingObjectWithSameId();
						if (drawObject3 is LineTool && drawObject4 is LineTool && LineHelper.FindApparentIntersectPoint(drawObject4 as LineTool, drawObject3 as LineTool, bool_0: true, bool_1: true).IsNaN)
						{
							connectingResult2.IsClickedOnSPorEP = false;
							return connectingResult2;
						}
						if ((drawObject3 is CurveTool && drawObject4 is LineTool) || (drawObject4 is CurveTool && drawObject3 is LineTool))
						{
							connectingResult2.IsClickedOnSPorEP = false;
							return connectingResult2;
						}
					}
					isClickedOnSPorEP = true;
				}
				else if (endPoint.IsConnected(unitPoint_5, num))
				{
					int nextIndex = ShapeHelper.GetNextIndex(int_, list2.Count);
					IDrawObject drawObject5 = list2[nextIndex];
					if (ShapeHelper.GetStartPoint(drawObject5).IsConnected(endPoint, num))
					{
						IDrawObject drawObject6 = list2[nextIndex].CloneDrawingObjectWithSameId();
						IDrawObject drawObject7 = drawObject.CloneDrawingObjectWithSameId();
						if (drawObject7 is LineTool && drawObject6 is LineTool && LineHelper.FindApparentIntersectPoint(drawObject6 as LineTool, drawObject7 as LineTool, bool_0: true, bool_1: true).IsNaN)
						{
							connectingResult2.IsClickedOnSPorEP = false;
							return connectingResult2;
						}
						if ((drawObject7 is CurveTool && drawObject6 is LineTool) || (drawObject6 is CurveTool && drawObject7 is LineTool))
						{
							connectingResult2.IsClickedOnSPorEP = false;
							return connectingResult2;
						}
						if (drawObject7 is CurveTool && drawObject6 is CurveTool && !IntersectionHelper.CurveCurveIntersectionOrConnected(drawObject7.ShapeParam as CurveParameter, drawObject6.ShapeParam as CurveParameter))
						{
							connectingResult2.IsClickedOnSPorEP = false;
							connectingResult2.ObjectIndex = int_;
							return connectingResult2;
						}
					}
					isClickedOnSPorEP = true;
				}
				ConnectingResult connectingResult4 = new ConnectingResult();
				connectingResult4.IsClickedOnSPorEP = isClickedOnSPorEP;
				connectingResult4.ObjectIndex = int_;
				connectingResult4.OuterCloseShapeDrawObjects = list2;
				connectingResult2 = connectingResult4;
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return connectingResult2;
	}

	private static bool smethod_1(IDrawObject idrawObject_4)
	{
		if (!idrawObject_4.ShapeParam.IsGeneratedObject())
		{
			return false;
		}
		if (!(idrawObject_4 is CurveTool))
		{
			return idrawObject_4 is ArcTool;
		}
		return true;
	}

	private bool method_21(UnitPoint unitPoint_5)
	{
		if (!(CurrentCanvas is WPFCamCanvas wPFCamCanvas))
		{
			return false;
		}
		double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
		if (num > 3.0)
		{
			num = 3.0;
		}
		for (int i = 0; i < wPFCamCanvas.DataModel.ActiveDrawingObjects.Count; i++)
		{
			if (!(wPFCamCanvas.DataModel.DrawingObjects[i] is CAMShapeTool cAMShapeTool))
			{
				continue;
			}
			CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
			if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint_5) || cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsPointOnOrInside(unitPoint_5)))
			{
				continue;
			}
			switch (CurrentCommandStatusExtended)
			{
			case CommandEnums.CommandStatusExtended.Step1:
			{
				CamShapeTool1 = cAMShapeTool;
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
				method_0();
				if (LineOffset == -1.0)
				{
					method_6();
					break;
				}
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
				if (ConnectPartCommandHelper.IsConnectionOnAnotherConnectionOnCorner(wPFCamCanvas, unitPoint_5, cAMShapeTool.CAMShapeParam.ConnectionDataContainer))
				{
					CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
					return true;
				}
				ConnectingResult connectingResult2 = method_20(unitPoint_5, cAMShapeTool);
				IsCurrentConnectionOnCorner = connectingResult2.IsClickedOnSPorEP;
				ConnectingResultA = connectingResult2;
				if (!connectingResult2.IsClickedOnSPorEP)
				{
					method_8(unitPoint_5, LineOffset);
				}
				else
				{
					InitializeProjectionLinesV2(unitPoint_5, num, LineOffset, connectingResult2);
					if (lineTool_1 == null)
					{
						return false;
					}
				}
				wPFCamCanvas.DataModel.BackgroundLayer.AddObject(lineTool_1);
				wPFCamCanvas.DataModel.BackgroundLayer.AddObject(lineTool_2);
				wPFCamCanvas.DataModel.BackgroundLayer.AddObject(lineTool_3);
				wPFCamCanvas.DataModel.BackgroundLayer.AddObject(lineTool_4);
				return true;
			}
			case CommandEnums.CommandStatusExtended.Step3:
			{
				if (string.Equals(cAMShapeTool.UniqueID, CamShapeTool1.UniqueID))
				{
					break;
				}
				CamShapeTool2 = cAMShapeTool;
				if (ConnectPartCommandHelper.IsConnectionOnAnotherConnectionOnCorner(wPFCamCanvas, unitPoint_5, cAMShapeTool.CAMShapeParam.ConnectionDataContainer))
				{
					break;
				}
				ConnectingResult connectingResult = method_20(unitPoint_5, CamShapeTool2);
				if (!connectingResult.IsClickedOnSPorEP)
				{
					ConnectingResultB = connectingResult;
					if (!ConnectingResultA.IsClickedOnSPorEP)
					{
						ConnectionData connectionData_ = method_2(unitPoint_1, unitPoint_5, ConnectingResultA.OuterCloseShapeDrawObjects, ConnectingResultB.OuterCloseShapeDrawObjects);
						if (connectionData_ != null)
						{
							method_1(CamShapeTool1, CamShapeTool2, ref connectionData_, ConnectingResultA, ConnectingResultB);
						}
					}
					else
					{
						ConnectShapesForCornerToNonCorner(CamShapeTool1, CamShapeTool2, ConnectingResultA, ConnectingResultB, num, CornerConnectingPoint, unitPoint_5);
					}
				}
				else
				{
					ConnectingResultB = connectingResult;
					try
					{
						method_23(CamShapeTool1, CamShapeTool2, ConnectingResultA, ConnectingResultB, num);
					}
					catch (Exception exception_)
					{
						ExceptionHelper.LogError(exception_);
					}
				}
				CurrentCanvas.DoInvalidate();
				CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
				method_25();
				return true;
			}
			}
		}
		return true;
	}

	public void ConnectShapesForCornerToNonCorner(CAMShapeTool camshapeTool_2, CAMShapeTool camshapeTool_3, ConnectingResult connectingResult_2, ConnectingResult connectingResult_3, double double_1, ref ConnectionData connectionData_0)
	{
		UnitPoint unitPoint = UnitPoint.Null;
		UnitPoint unitPoint2 = UnitPoint.Null;
		ConnectionData connectionData_1 = connectionData_0;
		LineTool lineTool = null;
		LineTool lineTool2 = null;
		bool bool_ = true;
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(connectionData_1.ShapeData1.EffectiveObject1);
		list.Add(connectionData_1.ShapeData1.EffectiveObject2);
		List<IDrawObject> list_ = list;
		List<IDrawObject> list2 = new List<IDrawObject>();
		list2.Add(connectionData_1.ShapeData2.EffectiveObject1);
		list2.Add(connectionData_1.ShapeData2.EffectiveObject2);
		List<IDrawObject> list_2 = list2;
		IDrawObject idrawObject_0 = list_.First();
		IDrawObject idrawObject_1 = list_.Last();
		unitPoint2 = connectionData_1.ConnectionLine1.LineParam.EndPoint;
		if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
		{
			unitPoint = method_14(idrawObject_0 as LineTool, idrawObject_1 as LineTool);
			if (unitPoint == UnitPoint.Null)
			{
				return;
			}
			LineParameter lineParam = (idrawObject_1 as LineTool).LineParam;
			LineParameter lineParam2 = (idrawObject_0 as LineTool).LineParam;
			List<LineTool> connectingLinesFromPointsV = GetConnectingLinesFromPointsV3(unitPoint, unitPoint2, LineOffset, lineParam.StartPoint, lineParam.EndPoint, lineParam2.EndPoint, lineParam2.StartPoint, lineParam.Angle, lineParam2.Angle, ref list_, ref list_2, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects, out bool_);
			if (connectingLinesFromPointsV.IsNullOrEmpty())
			{
				return;
			}
			lineTool = connectingLinesFromPointsV[0];
			lineTool2 = connectingLinesFromPointsV[1];
		}
		else if (idrawObject_0 is CurveTool && idrawObject_1 is LineTool)
		{
			unitPoint = method_16(idrawObject_0 as CurveTool, idrawObject_1 as LineTool);
			if (unitPoint == UnitPoint.Null)
			{
				return;
			}
			LineParameter lineParam3 = (idrawObject_1 as LineTool).LineParam;
			CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
			LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParam.ArcCenter, CornerConnectingPoint)) as LineTool;
			List<LineTool> connectingLinesFromPointsV2 = GetConnectingLinesFromPointsV3(unitPoint, unitPoint2, LineOffset, lineParam3.StartPoint, lineParam3.EndPoint, lineTool3.LineParam.EndPoint, lineTool3.LineParam.StartPoint, lineParam3.Angle, lineTool3.LineParam.Angle, ref list_, ref list_2, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects, out bool_);
			if (connectingLinesFromPointsV2.IsNullOrEmpty())
			{
				return;
			}
			lineTool = connectingLinesFromPointsV2[0];
			lineTool2 = connectingLinesFromPointsV2[1];
		}
		else if (idrawObject_1 is CurveTool && idrawObject_0 is LineTool)
		{
			unitPoint = method_15(idrawObject_0 as LineTool, idrawObject_1 as CurveTool);
			if (unitPoint == UnitPoint.Null)
			{
				return;
			}
			CurveParameter curveParam2 = (idrawObject_1 as CurveTool).CurveParam;
			LineParameter lineParam4 = (idrawObject_0 as LineTool).LineParam;
			LineTool lineTool4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParam2.ArcCenter, CornerConnectingPoint)) as LineTool;
			List<LineTool> connectingLinesFromPointsV3 = GetConnectingLinesFromPointsV3(unitPoint, unitPoint2, LineOffset, lineTool4.LineParam.EndPoint, lineTool4.LineParam.StartPoint, lineParam4.EndPoint, lineParam4.StartPoint, lineParam4.Angle, lineTool4.LineParam.Angle, ref list_, ref list_2, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects, out bool_);
			if (connectingLinesFromPointsV3.IsNullOrEmpty())
			{
				return;
			}
			lineTool = connectingLinesFromPointsV3[0];
			lineTool2 = connectingLinesFromPointsV3[1];
		}
		if (!ConnectPartCommandHelper.IsValidConnection(lineTool, lineTool2, camshapeTool_2, camshapeTool_3, CurrentCanvas as WPFCamCanvas))
		{
			MessageBoxResult dialogResult = Common.ShowMessage(CustomResourceManager.GetUIMessage("INVALID_PART_CONNECTION_MESSAGE"), CustomResourceManager.GetUIMessage("INVALID_PART_CONNECTION"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (dialogResult == MessageBoxResult.No || dialogResult == MessageBoxResult.Cancel)
			{
				return;
			}
		}
		idrawObject_0 = list_.First();
		idrawObject_1 = list_.Last();
		if (!IsPossibleValidCornerConnectionBetween(list_))
		{
			return;
		}
		connectionData_1.ConnectionLine1 = lineTool;
		connectionData_1.ConnectionLine2 = lineTool2;
		connectionData_1.ShapeData1.CamShapeId = camshapeTool_2.UniqueID;
		connectionData_1.ShapeData1.EffectiveObject1 = idrawObject_0.CloneDrawingObjectWithSameId();
		connectionData_1.ShapeData1.EffectiveObject2 = idrawObject_1.CloneDrawingObjectWithSameId();
		List<IDrawObject> list_3 = new List<IDrawObject>();
		List<IDrawObject> list3 = new List<IDrawObject>();
		IDrawObject idrawObject_2 = null;
		list_3 = connectingResult_2.OuterCloseShapeDrawObjects;
		list3 = connectingResult_3.OuterCloseShapeDrawObjects;
		int int_ = list_3.FindIndex((IDrawObject drawObject3) => drawObject3.Id.Equals(connectionData_1.ShapeData1.EffectiveObject1.Id));
		int int_2 = list_3.FindIndex((IDrawObject drawObject3) => drawObject3.Id.Equals(connectionData_1.ShapeData1.EffectiveObject2.Id));
		List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_, int_2);
		List<IDrawObject> objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_2, int_);
		if (connectingResult_2.IsGeneratedObject)
		{
			idrawObject_2 = list_3[connectingResult_2.ObjectIndex];
		}
		if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_2 != null)
		{
			if (objectsBetweenIndexes.Any((IDrawObject drawObject3) => drawObject3.Id.Equals(idrawObject_2.Id)))
			{
				connectionData_1.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes.CloneWithSameId());
			}
			if (objectsBetweenIndexes2.Any((IDrawObject drawObject3) => drawObject3.Id.Equals(idrawObject_2.Id)))
			{
				connectionData_1.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes2.CloneWithSameId());
			}
		}
		int index = list_3.FindIndex((IDrawObject drawObject3) => drawObject3.Id.Equals(idrawObject_1.Id));
		IDrawObject drawObject = list_3[index];
		list_3.RemoveAt(index);
		list_3.Insert(index, idrawObject_1);
		int index2 = list_3.FindIndex((IDrawObject drawObject3) => drawObject3.Id.Equals(idrawObject_0.Id));
		IDrawObject drawObject2 = list_3[index2];
		list_3.RemoveAt(index2);
		list_3.Insert(index2, idrawObject_0);
		LineTool connectionLine = connectionData_1.ConnectionLine1;
		LineTool connectionLine2 = connectionData_1.ConnectionLine2;
		UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
		UnitPoint unitPoint_2 = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
		UnitPoint unitPoint3 = UnitPoint.Null;
		UnitPoint unitPoint4 = UnitPoint.Null;
		List<Class1943> list4 = method_27(unitPoint_, unitPoint_2, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects);
		if (!list4.IsNullOrEmpty())
		{
			unitPoint3 = list4.First().unitPoint_0;
			unitPoint4 = list4.Last().unitPoint_0;
		}
		if (bool_)
		{
			list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, connectionData_1.ShapeData1.EffectiveObject2, connectionData_1.ShapeData1.EffectiveObject1, connectionLine, connectionLine2, 0.01, bool_, bool_1: true, objectsBetweenIndexes, objectsBetweenIndexes2, CurrentCanvas, unitPoint3, ref connectionData_1);
			if (drawObject2 is LineTool)
			{
				(connectionData_1.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as LineParameter).EndPoint;
			}
			if (drawObject is LineTool)
			{
				(connectionData_1.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as LineParameter).StartPoint;
			}
			if (drawObject2 is CurveTool)
			{
				(connectionData_1.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as CurveParameter).EndPoint;
				connectionData_1.ShapeData1.EffectiveObject1 = drawObject2;
			}
			if (drawObject is CurveTool)
			{
				(connectionData_1.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as CurveParameter).StartPoint;
				connectionData_1.ShapeData1.EffectiveObject2 = drawObject;
			}
		}
		else
		{
			list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, connectionData_1.ShapeData1.EffectiveObject1, connectionData_1.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, bool_, bool_1: true, objectsBetweenIndexes, objectsBetweenIndexes2, CurrentCanvas, unitPoint3, ref connectionData_1);
			if (drawObject is LineTool)
			{
				(connectionData_1.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as LineParameter).StartPoint;
			}
			if (drawObject2 is LineTool)
			{
				(connectionData_1.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as LineParameter).EndPoint;
			}
			if (drawObject is CurveTool)
			{
				(connectionData_1.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as CurveParameter).StartPoint;
				connectionData_1.ShapeData1.EffectiveObject2 = drawObject;
			}
			if (drawObject2 is CurveTool)
			{
				(connectionData_1.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as CurveParameter).EndPoint;
				connectionData_1.ShapeData1.EffectiveObject1 = drawObject2;
			}
		}
		if (list_3 == null)
		{
			return;
		}
		list_3.RemoveAll((IDrawObject drawObject3) => list_3.FirstOrDefault((IDrawObject drawObject4) => drawObject4 is LineTool && (drawObject4 as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject3.Id) ?? false);
		list_3.RemoveAll((IDrawObject drawObject3) => list_3.FirstOrDefault((IDrawObject drawObject4) => drawObject4 is CurveTool && method_30((drawObject4 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject3.Id) ?? false);
		list3 = ConnectPartCommandHelper.UpdateCloseShape(connectingResult_3.OuterCloseShapeDrawObjects, connectionData_0.ShapeData2.EffectiveObject1, connectionData_0.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint4, CurrentCanvas, bool_0: false, ref connectionData_0);
		list_3.AddRange(list3);
		list_3.Add(connectionLine);
		list_3.Add(connectionLine2);
		List<CloseShapeTool> list5 = camshapeTool_2.CAMShapeParam.ClosedShapeInnerObjects.ToList();
		list5.AddRange(camshapeTool_3.CAMShapeParam.ClosedShapeInnerObjects.ToList());
		List<CloseShapeTool> list6 = camshapeTool_2.CAMShapeParam.MarkingShapes.ToList();
		list6.AddRange(camshapeTool_3.CAMShapeParam.MarkingShapes.ToList());
		List<CloseShapeTool> list7 = camshapeTool_2.CAMShapeParam.OpenShapes.ToList();
		list7.AddRange(camshapeTool_3.CAMShapeParam.OpenShapes.ToList());
		List<IDrawObject> list8 = camshapeTool_2.CAMShapeParam.CommonCutObjects.ToList();
		list8.AddRange(camshapeTool_3.CAMShapeParam.CommonCutObjects.ToList());
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list_3);
		if (closeShapes.IsNullOrEmpty())
		{
			method_25();
			return;
		}
		closeShapes.AddRange(list5);
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, list6, list7, list8);
		if (cAMShapeTool == null)
		{
			method_25();
			return;
		}
		cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
		cAMShapeTool.DrawingFillColor = camshapeTool_2.DrawingFillColor;
		int_0++;
		if (!camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
		}
		if (!camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
			}
			else
			{
				cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange(new List<ConnectionData>(camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList));
			}
		}
		if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			connectionData_1.ConnectionIndex = int_0;
			connectionData_1.ParticipantCamShapes.Add(camshapeTool_2);
			connectionData_1.ParticipantCamShapes.Add(camshapeTool_3);
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer();
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList = new List<ConnectionData> { connectionData_1 };
		}
		else
		{
			connectionData_1.ConnectionIndex = int_0;
			ConnectionData connectionData = connectionData_1;
			if (camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				connectionData_1.ParticipantCamShapes.Add(camshapeTool_2);
			}
			else
			{
				ConnectionData connectionData2 = camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
				if (connectionData2 != null)
				{
					connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
				}
			}
			if (camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				connectionData_1.ParticipantCamShapes.Add(camshapeTool_3);
			}
			else
			{
				ConnectionData connectionData3 = camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
				if (connectionData3 != null)
				{
					connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
				}
			}
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_1);
		}
		Dictionary<string, UndoRedoPartConnectionData> dictionary = null;
		if (camshapeTool_2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
			}
			method_29(wPFCamCanvas, camshapeTool_2, dictionary);
		}
		if (camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
			}
			method_29(wPFCamCanvas, camshapeTool_3, dictionary);
		}
		ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, camshapeTool_2, camshapeTool_3);
		if (string_0 == string.Empty)
		{
			string_0 = ApplicationExtensions.GetUniqueGroupPartFileName();
		}
		cAMShapeTool.Data = string_0;
		new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, string_0);
		ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_2);
		ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_3);
		WPFCamCanvas wPFCamCanvas2 = CurrentCanvas as WPFCamCanvas;
		wPFCamCanvas2.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_2);
		wPFCamCanvas2.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_3);
		ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
		wPFCamCanvas.DataModel.DeselectedAllShapes();
		partConnectionEventArgs_0.IsNewPart = partConnectionEventArgs_0.PartData.Count == 0;
		partConnectionEventArgs_0.PartData.Add(camshapeTool_2.Data);
		partConnectionEventArgs_0.PartData.Add(camshapeTool_3.Data);
		partConnectionEventArgs_0.PartData.Remove(string_0);
		partConnectionEventArgs_0.ConnectedShape = cAMShapeTool;
		partConnectionEventArgs_0.ConnectingLines.Clear();
		partConnectionEventArgs_0.ConnectingLines.Add(lineTool);
		partConnectionEventArgs_0.ConnectingLines.Add(lineTool2);
		List<LineTool> collection = new List<LineTool>();
		List<CAMShapeTool> list9 = new List<CAMShapeTool>();
		list9.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_2, ref collection));
		list9.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_3, ref collection));
		partConnectionEventArgs_0.RealShapesToConnect = list9;
		partConnectionEventArgs_0.ConnectingLines.InsertRange(0, collection);
		CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(camshapeTool_2, camshapeTool_3, cAMShapeTool, dictionary));
		ConnectPartCommandHelper.ConnectPartManually_OnPartConnected(CurrentCanvas as WPFCamCanvas, partConnectionEventArgs_0);
	}

	public void ConnectShapesForCornerToNonCorner(CAMShapeTool camshapeTool_2, CAMShapeTool camshapeTool_3, ConnectingResult connectingResult_2, ConnectingResult connectingResult_3, double double_1, UnitPoint unitPoint_5, UnitPoint unitPoint_6)
	{
		UnitPoint unitPoint = UnitPoint.Null;
		LineTool lineTool = null;
		LineTool lineTool2 = null;
		List<IDrawObject> list_ = new List<IDrawObject>();
		List<IDrawObject> list_2 = method_24(connectingResult_2, CornerConnectingPoint, double_1);
		if (list_2 == null)
		{
			return;
		}
		IDrawObject idrawObject_0 = list_2.First();
		IDrawObject idrawObject_1 = list_2.Last();
		if (idrawObject_0 is CurveTool && idrawObject_1 is CurveTool)
		{
			return;
		}
		bool bool_ = true;
		if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
		{
			unitPoint = method_14(idrawObject_0 as LineTool, idrawObject_1 as LineTool);
			if (unitPoint == UnitPoint.Null)
			{
				return;
			}
			LineParameter lineParam = (idrawObject_1 as LineTool).LineParam;
			LineParameter lineParam2 = (idrawObject_0 as LineTool).LineParam;
			List<LineTool> list = method_22(unitPoint_5, unitPoint_6, LineOffset, lineParam.StartPoint, lineParam.EndPoint, lineParam2.EndPoint, lineParam2.StartPoint, lineParam.Angle, lineParam2.Angle, ref list_2, out list_, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects, out bool_);
			if (list.IsNullOrEmpty())
			{
				return;
			}
			lineTool = list[0];
			lineTool2 = list[1];
		}
		else if (idrawObject_0 is CurveTool && idrawObject_1 is LineTool)
		{
			unitPoint = method_16(idrawObject_0 as CurveTool, idrawObject_1 as LineTool);
			if (unitPoint == UnitPoint.Null)
			{
				return;
			}
			LineParameter lineParam3 = (idrawObject_1 as LineTool).LineParam;
			CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
			LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParam.ArcCenter, CornerConnectingPoint)) as LineTool;
			List<LineTool> list2 = method_22(unitPoint_5, unitPoint_6, LineOffset, lineParam3.StartPoint, lineParam3.EndPoint, lineTool3.LineParam.EndPoint, lineTool3.LineParam.StartPoint, lineParam3.Angle, lineTool3.LineParam.Angle, ref list_2, out list_, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects, out bool_);
			if (list2.IsNullOrEmpty())
			{
				return;
			}
			lineTool = list2[0];
			lineTool2 = list2[1];
		}
		else if (idrawObject_1 is CurveTool && idrawObject_0 is LineTool)
		{
			unitPoint = method_15(idrawObject_0 as LineTool, idrawObject_1 as CurveTool);
			if (unitPoint == UnitPoint.Null)
			{
				return;
			}
			CurveParameter curveParam2 = (idrawObject_1 as CurveTool).CurveParam;
			LineParameter lineParam4 = (idrawObject_0 as LineTool).LineParam;
			LineTool lineTool4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParam2.ArcCenter, CornerConnectingPoint)) as LineTool;
			List<LineTool> list3 = method_22(unitPoint_5, unitPoint_6, LineOffset, lineTool4.LineParam.EndPoint, lineTool4.LineParam.StartPoint, lineParam4.EndPoint, lineParam4.StartPoint, lineParam4.Angle, lineTool4.LineParam.Angle, ref list_2, out list_, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects, out bool_);
			if (list3.IsNullOrEmpty())
			{
				return;
			}
			lineTool = list3[0];
			lineTool2 = list3[1];
		}
		ConnectionData connectionData_0 = new ConnectionData
		{
			ConnectionLine1 = lineTool,
			ConnectionLine2 = lineTool2,
			ShapeData1 = 
			{
				CamShapeId = camshapeTool_2.Id
			},
			ShapeData2 = 
			{
				CamShapeId = camshapeTool_3.Id
			}
		};
		idrawObject_0 = list_2.First();
		idrawObject_1 = list_2.Last();
		if (!IsPossibleValidCornerConnectionBetween(list_2))
		{
			return;
		}
		connectionData_0.ShapeData1.EffectiveObject1 = idrawObject_0.CloneDrawingObjectWithSameId();
		connectionData_0.ShapeData1.EffectiveObject2 = idrawObject_1.CloneDrawingObjectWithSameId();
		connectionData_0.ShapeData2.EffectiveObject1 = list_.First().CloneDrawingObjectWithSameId();
		if (!connectionData_0.ShapeData2.EffectiveObject1.Id.Equals(list_.Last().Id))
		{
			connectionData_0.ShapeData2.EffectiveObject2 = list_.Last().CloneDrawingObjectWithSameId();
		}
		if (connectionData_0.ShapeData1.EffectiveObject2 == null)
		{
			Merge merge = new Merge();
			merge.ConnectionPoint1 = lineTool.LineParam.StartPoint;
			merge.ConnectionPoint2 = lineTool2.LineParam.EndPoint;
			Merge revertConnectionType = merge;
			connectionData_0.ShapeData1.RevertConnectionType = revertConnectionType;
		}
		if (connectionData_0.ShapeData2.EffectiveObject2 == null)
		{
			Merge merge2 = new Merge();
			merge2.ConnectionPoint1 = lineTool2.LineParam.StartPoint;
			merge2.ConnectionPoint2 = lineTool.LineParam.EndPoint;
			Merge revertConnectionType2 = merge2;
			connectionData_0.ShapeData2.RevertConnectionType = revertConnectionType2;
		}
		List<IDrawObject> list_3 = new List<IDrawObject>();
		List<IDrawObject> list4 = new List<IDrawObject>();
		IDrawObject idrawObject_2 = null;
		list_3 = connectingResult_2.OuterCloseShapeDrawObjects;
		list4 = connectingResult_3.OuterCloseShapeDrawObjects;
		int int_ = list_3.FindIndex((IDrawObject drawObject3) => drawObject3.Id.Equals(connectionData_0.ShapeData1.EffectiveObject1.Id));
		int int_2 = list_3.FindIndex((IDrawObject drawObject3) => drawObject3.Id.Equals(connectionData_0.ShapeData1.EffectiveObject2.Id));
		List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_, int_2);
		List<IDrawObject> objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_2, int_);
		if (connectingResult_2.IsGeneratedObject)
		{
			idrawObject_2 = list_3[connectingResult_2.ObjectIndex];
		}
		if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_2 != null)
		{
			if (objectsBetweenIndexes.Any((IDrawObject drawObject3) => drawObject3.Id.Equals(idrawObject_2.Id)))
			{
				connectionData_0.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes.CloneWithSameId());
			}
			if (objectsBetweenIndexes2.Any((IDrawObject drawObject3) => drawObject3.Id.Equals(idrawObject_2.Id)))
			{
				connectionData_0.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes2.CloneWithSameId());
			}
		}
		int index = list_3.FindIndex((IDrawObject drawObject3) => drawObject3.Id.Equals(idrawObject_1.Id));
		IDrawObject drawObject = list_3[index];
		list_3.RemoveAt(index);
		list_3.Insert(index, idrawObject_1);
		int index2 = list_3.FindIndex((IDrawObject drawObject3) => drawObject3.Id.Equals(idrawObject_0.Id));
		IDrawObject drawObject2 = list_3[index2];
		list_3.RemoveAt(index2);
		list_3.Insert(index2, idrawObject_0);
		LineTool connectionLine = connectionData_0.ConnectionLine1;
		LineTool connectionLine2 = connectionData_0.ConnectionLine2;
		UnitPoint unitPoint_7 = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
		UnitPoint unitPoint_8 = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
		UnitPoint unitPoint2 = UnitPoint.Null;
		UnitPoint unitPoint3 = UnitPoint.Null;
		List<Class1943> list5 = method_27(unitPoint_7, unitPoint_8, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects);
		if (!list5.IsNullOrEmpty())
		{
			unitPoint2 = list5.First().unitPoint_0;
			unitPoint3 = list5.Last().unitPoint_0;
		}
		if (bool_)
		{
			list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, connectionData_0.ShapeData1.EffectiveObject2, connectionData_0.ShapeData1.EffectiveObject1, connectionLine, connectionLine2, 0.01, bool_, bool_1: true, objectsBetweenIndexes, objectsBetweenIndexes2, CurrentCanvas, unitPoint2, ref connectionData_0);
			if (drawObject2 is LineTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as LineParameter).EndPoint;
			}
			else if (drawObject2 is CurveTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as CurveParameter).EndPoint;
				connectionData_0.ShapeData1.EffectiveObject1 = drawObject2;
			}
			if (drawObject is LineTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as LineParameter).StartPoint;
			}
			else if (drawObject is CurveTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as CurveParameter).StartPoint;
				connectionData_0.ShapeData1.EffectiveObject2 = drawObject;
			}
		}
		else
		{
			list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, connectionData_0.ShapeData1.EffectiveObject1, connectionData_0.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, bool_, bool_1: true, objectsBetweenIndexes, objectsBetweenIndexes2, CurrentCanvas, unitPoint2, ref connectionData_0);
			if (drawObject is LineTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as LineParameter).StartPoint;
			}
			else if (drawObject is CurveTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as CurveParameter).StartPoint;
				connectionData_0.ShapeData1.EffectiveObject2 = drawObject;
			}
			if (drawObject2 is LineTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as LineParameter).EndPoint;
			}
			else if (drawObject2 is CurveTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as CurveParameter).EndPoint;
				connectionData_0.ShapeData1.EffectiveObject1 = drawObject2;
			}
		}
		if (list_3 == null)
		{
			return;
		}
		list_3.RemoveAll((IDrawObject drawObject3) => list_3.FirstOrDefault((IDrawObject drawObject4) => drawObject4 is LineTool && (drawObject4 as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject3.Id) ?? false);
		list_3.RemoveAll((IDrawObject drawObject3) => list_3.FirstOrDefault((IDrawObject drawObject4) => drawObject4 is CurveTool && method_30((drawObject4 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject3.Id) ?? false);
		list4 = ConnectPartCommandHelper.UpdateCloseShape(connectingResult_3.OuterCloseShapeDrawObjects, connectionData_0.ShapeData2.EffectiveObject1, connectionData_0.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint3, CurrentCanvas, bool_0: false, ref connectionData_0);
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(wPFCamCanvas, CamShapeTool1, CamShapeTool2, null, connectionLine, connectionLine2))
		{
			return;
		}
		list_3.AddRange(list4);
		list_3.Add(connectionLine);
		list_3.Add(connectionLine2);
		List<CloseShapeTool> list6 = camshapeTool_2.CAMShapeParam.ClosedShapeInnerObjects.ToList();
		list6.AddRange(camshapeTool_3.CAMShapeParam.ClosedShapeInnerObjects.ToList());
		List<CloseShapeTool> list7 = camshapeTool_2.CAMShapeParam.MarkingShapes.ToList();
		list7.AddRange(camshapeTool_3.CAMShapeParam.MarkingShapes.ToList());
		List<CloseShapeTool> list8 = camshapeTool_2.CAMShapeParam.OpenShapes.ToList();
		list8.AddRange(camshapeTool_3.CAMShapeParam.OpenShapes.ToList());
		List<IDrawObject> list9 = camshapeTool_2.CAMShapeParam.CommonCutObjects.ToList();
		list9.AddRange(camshapeTool_3.CAMShapeParam.CommonCutObjects.ToList());
		List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list_3);
		if (closeShapes.IsNullOrEmpty())
		{
			method_25();
			return;
		}
		closeShapes.AddRange(list6);
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, list7, list8, list9);
		if (cAMShapeTool == null)
		{
			method_25();
			return;
		}
		cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
		cAMShapeTool.DrawingFillColor = camshapeTool_2.DrawingFillColor;
		int_0++;
		if (!camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
		}
		if (!camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
			}
			else
			{
				cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange(new List<ConnectionData>(camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList));
			}
		}
		if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			connectionData_0.ConnectionIndex = int_0;
			connectionData_0.ParticipantCamShapes.Add(camshapeTool_2);
			connectionData_0.ParticipantCamShapes.Add(camshapeTool_3);
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer();
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList = new List<ConnectionData> { connectionData_0 };
		}
		else
		{
			connectionData_0.ConnectionIndex = int_0;
			ConnectionData connectionData = connectionData_0;
			if (camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				connectionData_0.ParticipantCamShapes.Add(camshapeTool_2);
			}
			else
			{
				ConnectionData connectionData2 = camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
				if (connectionData2 != null)
				{
					connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
				}
			}
			if (camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				connectionData_0.ParticipantCamShapes.Add(camshapeTool_3);
			}
			else
			{
				ConnectionData connectionData3 = camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
				if (connectionData3 != null)
				{
					connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
				}
			}
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_0);
		}
		Dictionary<string, UndoRedoPartConnectionData> dictionary = null;
		if (camshapeTool_2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
			}
			method_29(wPFCamCanvas, camshapeTool_2, dictionary);
		}
		if (camshapeTool_3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
			}
			method_29(wPFCamCanvas, camshapeTool_3, dictionary);
		}
		ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, camshapeTool_2, camshapeTool_3);
		if (string_0 == string.Empty)
		{
			string_0 = ApplicationExtensions.GetUniqueGroupPartFileName();
		}
		cAMShapeTool.Data = string_0;
		new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, string_0);
		ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_2);
		ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_3);
		WPFCamCanvas wPFCamCanvas2 = CurrentCanvas as WPFCamCanvas;
		wPFCamCanvas2.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_2);
		wPFCamCanvas2.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_3);
		ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
		wPFCamCanvas.DataModel.DeselectedAllShapes();
		partConnectionEventArgs_0.IsNewPart = partConnectionEventArgs_0.PartData.Count == 0;
		partConnectionEventArgs_0.PartData.Add(camshapeTool_2.Data);
		partConnectionEventArgs_0.PartData.Add(camshapeTool_3.Data);
		partConnectionEventArgs_0.PartData.Remove(string_0);
		partConnectionEventArgs_0.ConnectedShape = cAMShapeTool;
		partConnectionEventArgs_0.ConnectingLines.Clear();
		partConnectionEventArgs_0.ConnectingLines.Add(lineTool);
		partConnectionEventArgs_0.ConnectingLines.Add(lineTool2);
		List<LineTool> collection = new List<LineTool>();
		List<CAMShapeTool> list10 = new List<CAMShapeTool>();
		list10.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_2, ref collection));
		list10.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_3, ref collection));
		partConnectionEventArgs_0.RealShapesToConnect = list10;
		partConnectionEventArgs_0.ConnectingLines.InsertRange(0, collection);
		CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(camshapeTool_2, camshapeTool_3, cAMShapeTool, dictionary));
		ConnectPartCommandHelper.ConnectPartManually_OnPartConnected(CurrentCanvas as WPFCamCanvas, partConnectionEventArgs_0);
	}

	private List<LineTool> method_22(UnitPoint unitPoint_5, UnitPoint unitPoint_6, double double_1, UnitPoint unitPoint_7, UnitPoint unitPoint_8, UnitPoint unitPoint_9, UnitPoint unitPoint_10, double double_2, double double_3, ref List<IDrawObject> list_1, out List<IDrawObject> list_2, List<IDrawObject> list_3, List<IDrawObject> list_4, out bool bool_4)
	{
		bool_4 = true;
		list_2 = new List<IDrawObject>();
		double num = LineHelper.LineAngle(unitPoint_5, unitPoint_6);
		LineTool lineTool = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_5, unitPoint_6)) as LineTool;
		lineTool.LineParam.Angle = num;
		double num2 = LineHelper.AngleBetweenTwoLines(unitPoint_7, unitPoint_8, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
		double num3 = LineHelper.AngleBetweenTwoLines(unitPoint_9, unitPoint_10, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
		UnitPoint p = UnitPoint.Empty;
		UnitPoint p2 = UnitPoint.Empty;
		UnitPoint p3 = UnitPoint.Empty;
		UnitPoint p4 = UnitPoint.Empty;
		double double_4 = PointHelper.Distance(unitPoint_5, unitPoint_6);
		UnitPoint unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, ConversionHelper.DegressToRadians(0.0), double_4, bool_0: false);
		if (num2 > num3)
		{
			double num4 = ConversionHelper.DegressToRadians(double_3);
			double num5 = ConversionHelper.DegressToRadians(90.0);
			p = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, 0.0, bool_0: false);
			p2 = HitUtil.LineEndpointFloating(unitPoint, num4, 0.0, bool_0: false);
			p3 = HitUtil.LineEndpointFloating(unitPoint, num5, double_1, bool_0: false);
			p4 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num5, double_1, bool_0: false);
		}
		else if (num2 < num3)
		{
			double num4 = ConversionHelper.DegressToRadians(double_2);
			double num5 = ConversionHelper.DegressToRadians(-90.0);
			p = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, 0.0, bool_0: false);
			p2 = HitUtil.LineEndpointFloating(unitPoint, num4, 0.0, bool_0: false);
			p3 = HitUtil.LineEndpointFloating(unitPoint, num5, double_1, bool_0: false);
			p4 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num5, double_1, bool_0: false);
		}
		else if (num2.EqualsInPrecision4(num3))
		{
			double num4 = ConversionHelper.DegressToRadians(double_2);
			double num5 = ConversionHelper.DegressToRadians(-90.0);
			p = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, 0.0, bool_0: false);
			p2 = HitUtil.LineEndpointFloating(unitPoint, num4, 0.0, bool_0: false);
			p3 = HitUtil.LineEndpointFloating(unitPoint, num5, double_1, bool_0: false);
			p4 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num5, double_1, bool_0: false);
		}
		LineTool lineTool2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p, p2)) as LineTool;
		LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p3, p4)) as LineTool;
		lineTool2.RotateShape(num, CornerConnectingPoint);
		lineTool3.RotateShape(num, CornerConnectingPoint);
		List<IDrawObject> list = new List<IDrawObject>();
		list.Add(lineTool2);
		list.Add(lineTool3);
		IDrawObject drawObject = list_1.First();
		IDrawObject drawObject2 = list_1.Last();
		Class1943 @class = method_28(lineTool2, list_4, unitPoint_5);
		if (@class == null)
		{
			return null;
		}
		Class1943 class2 = @class;
		LineParameter p5 = new LineParameter(unitPoint_5, class2.unitPoint_0);
		List<Class1943> list2 = method_27(lineTool3.LineParam.EndPoint, lineTool3.LineParam.StartPoint, list_3, list_4);
		if (list2 != null && list2.Any())
		{
			if (!list2.IsNullOrEmpty())
			{
				Class1943 class3 = list2.First();
				Class1943 class4 = list2.Last();
				list = new List<IDrawObject>();
				if (num2 > num3)
				{
					list_2.Add(class2.idrawObject_0);
					list_2.Add(class4.idrawObject_0);
					drawObject = class3.idrawObject_0;
					list_1[0] = drawObject;
					List<LineTool> list3 = method_4(lineTool3, list_2.Last(), drawObject, unitPoint_6, unitPoint_5, LineOffset);
					lineTool3 = list3[0];
					bool_4 = false;
				}
				else if (num2 < num3)
				{
					drawObject2 = class3.idrawObject_0;
					list_2.Add(class2.idrawObject_0);
					list_2.Add(class4.idrawObject_0);
					list_1[1] = drawObject2;
					List<LineTool> list4 = new List<LineTool>();
					list4 = method_4(lineTool3, list_2.Last(), drawObject2, unitPoint_6, unitPoint_5, LineOffset);
					lineTool3 = list4[0];
					bool_4 = true;
				}
				else if (num2.EqualsInPrecision4(num3))
				{
					drawObject2 = class3.idrawObject_0;
					list_2.Add(class2.idrawObject_0);
					list_2.Add(class4.idrawObject_0);
					list_1[1] = drawObject2;
					List<LineTool> list5 = new List<LineTool>();
					list5 = method_4(lineTool3, list_2.First(), drawObject2, unitPoint_6, unitPoint_5, LineOffset);
					lineTool3 = list5[0];
					bool_4 = true;
				}
			}
			lineTool2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(p5)) as LineTool;
			list.Add(lineTool2);
			list.Add(lineTool3);
			if (!lineTool2.LineParam.StartPoint.EqualsInPrecision4(lineTool3.LineParam.EndPoint) && !lineTool2.LineParam.EndPoint.EqualsInPrecision4(lineTool3.LineParam.StartPoint))
			{
				List<LineTool> list6 = new List<LineTool>();
				list6.Add(lineTool2);
				list6.Add(lineTool3);
				return list6;
			}
			return null;
		}
		return null;
	}

	private void method_23(CAMShapeTool camshapeTool_2, CAMShapeTool camshapeTool_3, ConnectingResult connectingResult_2, ConnectingResult connectingResult_3, double double_1)
	{
		UnitPoint unitPoint = UnitPoint.Null;
		UnitPoint unitPoint2 = UnitPoint.Null;
		LineTool lineTool = null;
		LineTool lineTool2 = null;
		List<IDrawObject> list_ = method_24(connectingResult_3, MousePoint, double_1);
		if (list_ == null)
		{
			return;
		}
		IDrawObject idrawObject_0 = list_.First();
		IDrawObject idrawObject_1 = list_.Last();
		if (idrawObject_0 is CurveTool && idrawObject_1 is CurveTool)
		{
			return;
		}
		if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
		{
			unitPoint2 = method_14(list_.First() as LineTool, list_.Last() as LineTool);
			if (unitPoint2 == UnitPoint.Null)
			{
				return;
			}
		}
		else if (idrawObject_0 is CurveTool && idrawObject_1 is LineTool)
		{
			unitPoint2 = method_16(idrawObject_0 as CurveTool, idrawObject_1 as LineTool);
			if (unitPoint2 == UnitPoint.Null)
			{
				return;
			}
		}
		else if (idrawObject_1 is CurveTool && idrawObject_0 is LineTool)
		{
			unitPoint2 = method_15(idrawObject_0 as LineTool, idrawObject_1 as CurveTool);
			if (unitPoint2 == UnitPoint.Null)
			{
				return;
			}
		}
		new List<IDrawObject>();
		List<IDrawObject> list_2 = method_24(connectingResult_2, CornerConnectingPoint, double_1);
		if (list_2 == null)
		{
			return;
		}
		IDrawObject idrawObject_2 = list_2.First();
		IDrawObject idrawObject_3 = list_2.Last();
		if (idrawObject_2 is CurveTool && idrawObject_3 is CurveTool)
		{
			return;
		}
		bool bool_ = true;
		if (idrawObject_2 is LineTool && idrawObject_3 is LineTool)
		{
			unitPoint = method_14(idrawObject_2 as LineTool, idrawObject_3 as LineTool);
			if (unitPoint == UnitPoint.Null)
			{
				return;
			}
			LineParameter lineParam = (idrawObject_3 as LineTool).LineParam;
			LineParameter lineParam2 = (idrawObject_2 as LineTool).LineParam;
			List<LineTool> connectingLinesFromPointsV = GetConnectingLinesFromPointsV3(unitPoint, unitPoint2, LineOffset, lineParam.StartPoint, lineParam.EndPoint, lineParam2.EndPoint, lineParam2.StartPoint, lineParam.Angle, lineParam2.Angle, ref list_2, ref list_, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects, out bool_);
			if (connectingLinesFromPointsV.IsNullOrEmpty())
			{
				return;
			}
			lineTool = connectingLinesFromPointsV[0];
			lineTool2 = connectingLinesFromPointsV[1];
		}
		else if (idrawObject_2 is CurveTool && idrawObject_3 is LineTool)
		{
			unitPoint = method_16(idrawObject_2 as CurveTool, idrawObject_3 as LineTool);
			if (unitPoint == UnitPoint.Null)
			{
				return;
			}
			LineParameter lineParam3 = (idrawObject_3 as LineTool).LineParam;
			CurveParameter curveParam = (idrawObject_2 as CurveTool).CurveParam;
			LineTool lineTool3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParam.ArcCenter, CornerConnectingPoint)) as LineTool;
			List<LineTool> connectingLinesFromPointsV2 = GetConnectingLinesFromPointsV3(unitPoint, unitPoint2, LineOffset, lineParam3.StartPoint, lineParam3.EndPoint, lineTool3.LineParam.EndPoint, lineTool3.LineParam.StartPoint, lineParam3.Angle, lineTool3.LineParam.Angle, ref list_2, ref list_, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects, out bool_);
			if (connectingLinesFromPointsV2.IsNullOrEmpty())
			{
				return;
			}
			lineTool = connectingLinesFromPointsV2[0];
			lineTool2 = connectingLinesFromPointsV2[1];
		}
		else if (idrawObject_3 is CurveTool && idrawObject_2 is LineTool)
		{
			unitPoint = method_15(idrawObject_2 as LineTool, idrawObject_3 as CurveTool);
			if (unitPoint == UnitPoint.Null)
			{
				return;
			}
			CurveParameter curveParam2 = (idrawObject_3 as CurveTool).CurveParam;
			LineParameter lineParam4 = (idrawObject_2 as LineTool).LineParam;
			LineTool lineTool4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveParam2.ArcCenter, CornerConnectingPoint)) as LineTool;
			List<LineTool> connectingLinesFromPointsV3 = GetConnectingLinesFromPointsV3(unitPoint, unitPoint2, LineOffset, lineTool4.LineParam.EndPoint, lineTool4.LineParam.StartPoint, lineParam4.EndPoint, lineParam4.StartPoint, lineParam4.Angle, lineTool4.LineParam.Angle, ref list_2, ref list_, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects, out bool_);
			if (connectingLinesFromPointsV3.IsNullOrEmpty())
			{
				return;
			}
			lineTool = connectingLinesFromPointsV3[0];
			lineTool2 = connectingLinesFromPointsV3[1];
		}
		if (!ConnectPartCommandHelper.IsValidConnection(lineTool, lineTool2, camshapeTool_2, camshapeTool_3, CurrentCanvas as WPFCamCanvas))
		{
			MessageBoxResult dialogResult = Common.ShowMessage(CustomResourceManager.GetUIMessage("INVALID_PART_CONNECTION_MESSAGE"), CustomResourceManager.GetUIMessage("INVALID_PART_CONNECTION"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
			if (dialogResult == MessageBoxResult.No || dialogResult == MessageBoxResult.Cancel)
			{
				return;
			}
		}
		idrawObject_2 = list_2.First();
		idrawObject_3 = list_2.Last();
		if (!IsPossibleValidCornerConnectionBetween(list_2))
		{
			return;
		}
		idrawObject_0 = list_.First();
		idrawObject_1 = list_.Last();
		if (!IsPossibleValidCornerConnectionBetween(list_))
		{
			return;
		}
		ConnectionData connectionData_0 = new ConnectionData
		{
			ConnectionLine1 = lineTool,
			ConnectionLine2 = lineTool2
		};
		connectionData_0.ShapeData1.CamShapeId = camshapeTool_2.UniqueID;
		connectionData_0.ShapeData1.EffectiveObject1 = idrawObject_2.CloneDrawingObjectWithSameId();
		connectionData_0.ShapeData1.EffectiveObject2 = idrawObject_3.CloneDrawingObjectWithSameId();
		connectionData_0.ShapeData2.CamShapeId = camshapeTool_3.UniqueID;
		connectionData_0.ShapeData2.EffectiveObject1 = idrawObject_0.CloneDrawingObjectWithSameId();
		connectionData_0.ShapeData2.EffectiveObject2 = idrawObject_1.CloneDrawingObjectWithSameId();
		List<IDrawObject> list_3 = new List<IDrawObject>();
		List<IDrawObject> list_4 = new List<IDrawObject>();
		IDrawObject idrawObject_4 = null;
		list_3 = connectingResult_2.OuterCloseShapeDrawObjects;
		list_4 = connectingResult_3.OuterCloseShapeDrawObjects;
		int int_ = list_3.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(connectionData_0.ShapeData1.EffectiveObject1.Id));
		int int_2 = list_3.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(connectionData_0.ShapeData1.EffectiveObject2.Id));
		List<IDrawObject> objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_, int_2);
		List<IDrawObject> objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_3, int_2, int_);
		if (connectingResult_2.IsGeneratedObject)
		{
			idrawObject_4 = list_3[connectingResult_2.ObjectIndex];
		}
		if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_4 != null)
		{
			if (objectsBetweenIndexes.Any((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_4.Id)))
			{
				connectionData_0.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes.CloneWithSameId());
			}
			if (objectsBetweenIndexes2.Any((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_4.Id)))
			{
				connectionData_0.ShapeData1.ListOfRemovedObjects.AddRange(objectsBetweenIndexes2.CloneWithSameId());
			}
		}
		int index = list_3.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_3.Id));
		IDrawObject drawObject = list_3[index];
		list_3.RemoveAt(index);
		list_3.Insert(index, idrawObject_3);
		int index2 = list_3.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_2.Id));
		IDrawObject drawObject2 = list_3[index2];
		list_3.RemoveAt(index2);
		list_3.Insert(index2, idrawObject_2);
		LineTool connectionLine = connectionData_0.ConnectionLine1;
		LineTool connectionLine2 = connectionData_0.ConnectionLine2;
		UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
		UnitPoint unitPoint_2 = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
		UnitPoint unitPoint3 = UnitPoint.Null;
		UnitPoint unitPoint4 = UnitPoint.Null;
		List<Class1943> list = method_27(unitPoint_, unitPoint_2, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects);
		if (!list.IsNullOrEmpty())
		{
			unitPoint3 = list.First().unitPoint_0;
			unitPoint4 = list.Last().unitPoint_0;
		}
		if (bool_)
		{
			list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, connectionData_0.ShapeData1.EffectiveObject2, connectionData_0.ShapeData1.EffectiveObject1, connectionLine, connectionLine2, 0.01, bool_, bool_1: true, objectsBetweenIndexes, objectsBetweenIndexes2, CurrentCanvas, unitPoint3, ref connectionData_0);
			if (drawObject2 is LineTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as LineParameter).EndPoint;
			}
			if (drawObject is LineTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as LineParameter).StartPoint;
			}
			if (drawObject2 is CurveTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as CurveParameter).EndPoint;
				connectionData_0.ShapeData1.EffectiveObject1 = drawObject2;
			}
			if (drawObject is CurveTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as CurveParameter).StartPoint;
				connectionData_0.ShapeData1.EffectiveObject2 = drawObject;
			}
		}
		else
		{
			list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3, connectionData_0.ShapeData1.EffectiveObject1, connectionData_0.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, bool_, bool_1: true, objectsBetweenIndexes, objectsBetweenIndexes2, CurrentCanvas, unitPoint3, ref connectionData_0);
			if (drawObject is LineTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as LineParameter).StartPoint;
			}
			if (drawObject2 is LineTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as LineParameter).EndPoint;
			}
			if (drawObject is CurveTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint2 = (drawObject.ShapeParam as CurveParameter).StartPoint;
				connectionData_0.ShapeData1.EffectiveObject2 = drawObject;
			}
			if (drawObject2 is CurveTool)
			{
				(connectionData_0.ShapeData1.RevertConnectionType as Meet).MeetingPoint1 = (drawObject2.ShapeParam as CurveParameter).EndPoint;
				connectionData_0.ShapeData1.EffectiveObject1 = drawObject2;
			}
		}
		if (list_3 != null)
		{
			list_3.RemoveAll((IDrawObject drawObject5) => list_3.FirstOrDefault((IDrawObject drawObject6) => drawObject6 is LineTool && (drawObject6 as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id) ?? false);
			list_3.RemoveAll((IDrawObject drawObject5) => list_3.FirstOrDefault((IDrawObject drawObject6) => drawObject6 is CurveTool && method_30((drawObject6 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id) ?? false);
		}
		IDrawObject idrawObject_5 = null;
		int_ = list_4.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(connectionData_0.ShapeData2.EffectiveObject1.Id));
		int_2 = list_4.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(connectionData_0.ShapeData2.EffectiveObject2.Id));
		objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_4, int_, int_2);
		objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_4, int_2, int_);
		if (connectingResult_3.IsGeneratedObject)
		{
			idrawObject_5 = list_4[connectingResult_3.ObjectIndex];
		}
		if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_5 != null)
		{
			if (objectsBetweenIndexes.Any((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_5.Id)))
			{
				connectionData_0.ShapeData2.ListOfRemovedObjects.AddRange(objectsBetweenIndexes.CloneWithSameId());
			}
			if (objectsBetweenIndexes2.Any((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_5.Id)))
			{
				connectionData_0.ShapeData2.ListOfRemovedObjects.AddRange(objectsBetweenIndexes2.CloneWithSameId());
			}
		}
		int index3 = list_4.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_1.Id));
		IDrawObject drawObject3 = list_4[index3];
		list_4.RemoveAt(index3);
		list_4.Insert(index3, idrawObject_1);
		int index4 = list_4.FindIndex((IDrawObject drawObject5) => drawObject5.Id.Equals(idrawObject_0.Id));
		IDrawObject drawObject4 = list_4[index4];
		list_4.RemoveAt(index4);
		list_4.Insert(index4, idrawObject_0);
		if (bool_)
		{
			list_4 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_4, connectionData_0.ShapeData2.EffectiveObject1, connectionData_0.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, !bool_, bool_1: false, objectsBetweenIndexes, objectsBetweenIndexes2, CurrentCanvas, unitPoint4, ref connectionData_0);
			if (drawObject3 is LineTool)
			{
				(connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint2 = (drawObject3.ShapeParam as LineParameter).StartPoint;
			}
			if (drawObject4 is LineTool)
			{
				(connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint1 = (drawObject4.ShapeParam as LineParameter).EndPoint;
			}
			if (drawObject3 is CurveTool)
			{
				(connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint2 = (drawObject3.ShapeParam as CurveParameter).StartPoint;
				connectionData_0.ShapeData2.EffectiveObject2 = drawObject3;
			}
			if (drawObject4 is CurveTool)
			{
				(connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint1 = (drawObject4.ShapeParam as CurveParameter).EndPoint;
				connectionData_0.ShapeData2.EffectiveObject1 = drawObject4;
			}
		}
		else
		{
			list_4 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_4, connectionData_0.ShapeData2.EffectiveObject2, connectionData_0.ShapeData2.EffectiveObject1, connectionLine, connectionLine2, 0.01, !bool_, bool_1: false, objectsBetweenIndexes, objectsBetweenIndexes2, CurrentCanvas, unitPoint4, ref connectionData_0);
			if (drawObject3 is LineTool)
			{
				(connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint2 = (drawObject3.ShapeParam as LineParameter).StartPoint;
			}
			if (drawObject4 is LineTool)
			{
				(connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint1 = (drawObject4.ShapeParam as LineParameter).EndPoint;
			}
			if (drawObject3 is CurveTool)
			{
				(connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint2 = (drawObject3.ShapeParam as CurveParameter).StartPoint;
				connectionData_0.ShapeData2.EffectiveObject2 = drawObject3;
			}
			if (drawObject4 is CurveTool)
			{
				(connectionData_0.ShapeData2.RevertConnectionType as Meet).MeetingPoint1 = (drawObject4.ShapeParam as CurveParameter).EndPoint;
				connectionData_0.ShapeData2.EffectiveObject1 = drawObject4;
			}
		}
		if (list_4 != null)
		{
			list_4.RemoveAll((IDrawObject drawObject5) => list_4.FirstOrDefault((IDrawObject drawObject6) => drawObject6 is LineTool && (drawObject6 as LineTool).LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id) ?? false);
			list_4.RemoveAll((IDrawObject drawObject5) => list_4.FirstOrDefault((IDrawObject drawObject6) => drawObject6 is CurveTool && method_30((drawObject6 as CurveTool).CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id) ?? false);
		}
		list_3.AddRange(list_4);
		list_3.Add(lineTool);
		list_3.Add(lineTool2);
		List<CloseShapeTool> list2 = camshapeTool_2.CAMShapeParam.ClosedShapeInnerObjects.ToList();
		list2.AddRange(camshapeTool_3.CAMShapeParam.ClosedShapeInnerObjects.ToList());
		List<CloseShapeTool> list3 = camshapeTool_2.CAMShapeParam.MarkingShapes.ToList();
		list3.AddRange(camshapeTool_3.CAMShapeParam.MarkingShapes.ToList());
		List<CloseShapeTool> list4 = camshapeTool_2.CAMShapeParam.OpenShapes.ToList();
		list4.AddRange(camshapeTool_3.CAMShapeParam.OpenShapes.ToList());
		List<IDrawObject> list5 = camshapeTool_2.CAMShapeParam.CommonCutObjects.ToList();
		list5.AddRange(camshapeTool_3.CAMShapeParam.CommonCutObjects.ToList());
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list_3);
		if (closeShapes.IsNullOrEmpty())
		{
			method_25();
			return;
		}
		closeShapes.AddRange(list2);
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, list3, list4, list5);
		if (cAMShapeTool == null)
		{
			method_25();
			return;
		}
		cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
		cAMShapeTool.DrawingFillColor = camshapeTool_2.DrawingFillColor;
		int_0++;
		if (!camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
		}
		if (!camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer(camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.ToList());
			}
			else
			{
				cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange(new List<ConnectionData>(camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList));
			}
		}
		if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
		{
			connectionData_0.ConnectionIndex = int_0;
			connectionData_0.ParticipantCamShapes.Add(camshapeTool_2);
			connectionData_0.ParticipantCamShapes.Add(camshapeTool_3);
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer();
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList = new List<ConnectionData> { connectionData_0 };
		}
		else
		{
			connectionData_0.ConnectionIndex = int_0;
			ConnectionData connectionData = connectionData_0;
			if (camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				connectionData_0.ParticipantCamShapes.Add(camshapeTool_2);
			}
			else
			{
				ConnectionData connectionData2 = camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
				if (connectionData2 != null)
				{
					connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
				}
			}
			if (camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				connectionData_0.ParticipantCamShapes.Add(camshapeTool_3);
			}
			else
			{
				ConnectionData connectionData3 = camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
				if (connectionData3 != null)
				{
					connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
				}
			}
			cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_0);
		}
		Dictionary<string, UndoRedoPartConnectionData> dictionary = null;
		if (camshapeTool_2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
			}
			method_29(wPFCamCanvas, camshapeTool_2, dictionary);
		}
		if (CamShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
			}
			method_29(wPFCamCanvas, camshapeTool_3, dictionary);
		}
		ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, camshapeTool_2, camshapeTool_3);
		if (string_0 == string.Empty)
		{
			string_0 = ApplicationExtensions.GetUniqueGroupPartFileName();
		}
		cAMShapeTool.Data = string_0;
		new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, string_0);
		ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_2);
		ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_3);
		WPFCamCanvas wPFCamCanvas2 = CurrentCanvas as WPFCamCanvas;
		wPFCamCanvas2.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_2);
		wPFCamCanvas2.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_3);
		ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
		wPFCamCanvas.DataModel.DeselectedAllShapes();
		partConnectionEventArgs_0.IsNewPart = partConnectionEventArgs_0.PartData.Count == 0;
		partConnectionEventArgs_0.PartData.Add(camshapeTool_2.Data);
		partConnectionEventArgs_0.PartData.Add(camshapeTool_3.Data);
		partConnectionEventArgs_0.PartData.Remove(string_0);
		partConnectionEventArgs_0.ConnectedShape = cAMShapeTool;
		partConnectionEventArgs_0.ConnectingLines.Clear();
		partConnectionEventArgs_0.ConnectingLines.Add(lineTool);
		partConnectionEventArgs_0.ConnectingLines.Add(lineTool2);
		List<LineTool> collection = new List<LineTool>();
		List<CAMShapeTool> list6 = new List<CAMShapeTool>();
		list6.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_2, ref collection));
		list6.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_3, ref collection));
		partConnectionEventArgs_0.RealShapesToConnect = list6;
		partConnectionEventArgs_0.ConnectingLines.InsertRange(0, collection);
		CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(camshapeTool_2, camshapeTool_3, cAMShapeTool, dictionary));
		ConnectPartCommandHelper.ConnectPartManually_OnPartConnected(CurrentCanvas as WPFCamCanvas, partConnectionEventArgs_0);
	}

	public bool IsPossibleValidCornerConnectionBetween(List<IDrawObject> list_1)
	{
		IDrawObject drawObject = list_1.First();
		IDrawObject drawObject2 = list_1.Last();
		UnitPoint empty = UnitPoint.Empty;
		if (drawObject is LineTool && drawObject2 is LineTool)
		{
			empty = method_14(drawObject as LineTool, drawObject2 as LineTool, bool_4: false);
			if (empty == UnitPoint.Null)
			{
				return false;
			}
		}
		else if (drawObject is CurveTool && drawObject2 is LineTool)
		{
			empty = method_16(drawObject as CurveTool, drawObject2 as LineTool, bool_4: false);
			if (empty == UnitPoint.Null)
			{
				return false;
			}
		}
		else if (drawObject2 is CurveTool && drawObject is LineTool)
		{
			empty = method_15(drawObject as LineTool, drawObject2 as CurveTool, bool_4: false);
			if (empty == UnitPoint.Null)
			{
				return false;
			}
		}
		return true;
	}

	private List<IDrawObject> method_24(ConnectingResult connectingResult_2, UnitPoint unitPoint_5, double double_1)
	{
		int objectIndex = connectingResult_2.ObjectIndex;
		if (objectIndex.Equals(-1))
		{
			return null;
		}
		if (!connectingResult_2.OuterCloseShapeDrawObjects.Any())
		{
			return null;
		}
		List<IDrawObject> outerCloseShapeDrawObjects = connectingResult_2.OuterCloseShapeDrawObjects;
		IDrawObject drawObject = outerCloseShapeDrawObjects[objectIndex];
		List<IDrawObject> result = null;
		if (drawObject.ShapeParam.IsGeneratedObject())
		{
			int previousIndex = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
			if (previousIndex < 0)
			{
				return null;
			}
			int nextIndex = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
			if (nextIndex < 0)
			{
				return null;
			}
			IDrawObject drawObject2 = outerCloseShapeDrawObjects[previousIndex].CloneDrawingObjectWithSameId();
			IDrawObject drawObject3 = outerCloseShapeDrawObjects[nextIndex].CloneDrawingObjectWithSameId();
			if (drawObject2 != null && drawObject3 != null)
			{
				List<IDrawObject> list = new List<IDrawObject>();
				list.Add(drawObject2);
				list.Add(drawObject3);
				result = list;
			}
		}
		else
		{
			UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
			UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
			IDrawObject drawObject4 = null;
			IDrawObject drawObject5 = null;
			bool flag = false;
			if (startPoint.IsConnected(unitPoint_5, double_1))
			{
				flag = true;
				int previousIndex2 = ShapeHelper.GetPreviousIndex(objectIndex, outerCloseShapeDrawObjects.Count);
				if (previousIndex2 < 0)
				{
					return null;
				}
				IDrawObject drawObject6 = outerCloseShapeDrawObjects[previousIndex2];
				if (ShapeHelper.GetEndPoint(drawObject6).IsConnected(endPoint, double_1))
				{
					drawObject4 = outerCloseShapeDrawObjects[previousIndex2].CloneDrawingObjectWithSameId();
					drawObject5 = drawObject.CloneDrawingObjectWithSameId();
				}
			}
			else if (!flag && endPoint.IsConnected(unitPoint_5, double_1))
			{
				flag = true;
				int nextIndex2 = ShapeHelper.GetNextIndex(objectIndex, outerCloseShapeDrawObjects.Count);
				IDrawObject drawObject7 = outerCloseShapeDrawObjects[nextIndex2];
				if (ShapeHelper.GetStartPoint(drawObject7).IsConnected(endPoint, double_1))
				{
					drawObject5 = outerCloseShapeDrawObjects[nextIndex2].CloneDrawingObjectWithSameId();
					drawObject4 = drawObject.CloneDrawingObjectWithSameId();
				}
			}
			if (!flag)
			{
				return null;
			}
			if (drawObject4 != null && drawObject5 != null)
			{
				List<IDrawObject> list2 = new List<IDrawObject>();
				list2.Add(drawObject4);
				list2.Add(drawObject5);
				result = list2;
			}
		}
		return result;
	}

	private void method_25()
	{
		CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_1);
		CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_2);
		CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_3);
		CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(lineTool_4);
	}

	private void method_26(UnitPoint unitPoint_5, UnitPoint unitPoint_6)
	{
		LineParameter lineParam = new LineParameter(unitPoint_5, unitPoint_6);
		List<Class1943> list = new List<Class1943>();
		using (List<IDrawObject>.Enumerator enumerator = CamShapeTool1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Predicate<UnitPoint> predicate = null;
				IDrawObject idrawObject_0 = enumerator.Current;
				List<UnitPoint> intersectingPoint = GetIntersectingPoint(idrawObject_0, lineParam);
				predicate = (UnitPoint point) => !idrawObject_0.PointInObject(CurrentCanvas, point);
				intersectingPoint.RemoveAll(predicate);
				if (intersectingPoint.Count > 0)
				{
					UnitPoint unitPoint = intersectingPoint.OrderBy((UnitPoint unitPoint3) => PointHelper.Distance(unitPoint_6.XWhole, unitPoint_6.YWhole, unitPoint3.XWhole, unitPoint3.YWhole, bool_0: false)).ToList().First();
					list.Add(new Class1943(idrawObject_0, unitPoint));
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		Class1943 @class = list.OrderBy((Class1943 class1943_0) => PointHelper.Distance(unitPoint_6.XWhole, unitPoint_6.YWhole, class1943_0.unitPoint_0.XWhole, class1943_0.unitPoint_0.YWhole, bool_0: true)).ToList().First();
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
				predicate2 = (UnitPoint point) => !idrawObject_1.PointInObject(CurrentCanvas, point);
				intersectingPoint2.RemoveAll(predicate2);
				if (intersectingPoint2.Count > 0)
				{
					UnitPoint unitPoint2 = intersectingPoint2.OrderBy((UnitPoint unitPoint3) => PointHelper.Distance(PointOnShape1.XWhole, PointOnShape1.YWhole, unitPoint3.XWhole, unitPoint3.YWhole, bool_0: false)).ToList().First();
					list.Add(new Class1943(idrawObject_1, unitPoint2));
				}
			}
		}
		if (list.Count != 0)
		{
			Class1943 class2 = list.OrderBy((Class1943 class1943_0) => PointHelper.Distance(PointOnShape1.XWhole, PointOnShape1.YWhole, class1943_0.unitPoint_0.XWhole, class1943_0.unitPoint_0.YWhole, bool_0: true)).ToList().First();
			Object2 = class2.idrawObject_0;
			PointOnShape2 = class2.unitPoint_0;
		}
	}

	private List<Class1943> method_27(UnitPoint unitPoint_5, UnitPoint unitPoint_6, List<IDrawObject> list_1, List<IDrawObject> list_2)
	{
		LineParameter lineParam = new LineParameter(unitPoint_5, unitPoint_6);
		double double_0 = 0.01;
		List<Class1943> list = new List<Class1943>();
		List<Class1943> list2 = new List<Class1943>();
		using (List<IDrawObject>.Enumerator enumerator = list_1.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Predicate<UnitPoint> predicate = null;
				IDrawObject idrawObject_0 = enumerator.Current;
				List<UnitPoint> intersectingPoint = GetIntersectingPoint(idrawObject_0, lineParam);
				predicate = (UnitPoint unitPoint3) => !ShapeHelper.smethod_105(idrawObject_0, unitPoint3, double_0);
				intersectingPoint.RemoveAll(predicate);
				if (intersectingPoint.Count > 0)
				{
					UnitPoint unitPoint = intersectingPoint.OrderBy((UnitPoint unitPoint3) => PointHelper.Distance(unitPoint_6.XWhole, unitPoint_6.YWhole, unitPoint3.XWhole, unitPoint3.YWhole, bool_0: true)).ToList().First();
					list2.Add(new Class1943(idrawObject_0, unitPoint));
				}
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		Class1943 @class = list2.OrderBy((Class1943 class1943_0) => PointHelper.Distance(unitPoint_6.XWhole, unitPoint_6.YWhole, class1943_0.unitPoint_0.XWhole, class1943_0.unitPoint_0.YWhole, bool_0: true)).ToList().First();
		UnitPoint unitPoint_7 = @class.unitPoint_0;
		list.Add(@class);
		list2.Clear();
		using (List<IDrawObject>.Enumerator enumerator2 = list_2.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				Predicate<UnitPoint> predicate2 = null;
				IDrawObject idrawObject_1 = enumerator2.Current;
				List<UnitPoint> intersectingPoint2 = GetIntersectingPoint(idrawObject_1, lineParam);
				predicate2 = (UnitPoint unitPoint3) => !ShapeHelper.smethod_105(idrawObject_1, unitPoint3, double_0);
				intersectingPoint2.RemoveAll(predicate2);
				if (intersectingPoint2.Count > 0)
				{
					UnitPoint unitPoint2 = intersectingPoint2.OrderBy((UnitPoint unitPoint3) => PointHelper.Distance(unitPoint_7.XWhole, unitPoint_7.YWhole, unitPoint3.XWhole, unitPoint3.YWhole, bool_0: true)).ToList().First();
					list2.Add(new Class1943(idrawObject_1, unitPoint2));
				}
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		Class1943 item = list2.OrderBy((Class1943 class1943_0) => PointHelper.Distance(unitPoint_7.XWhole, unitPoint_7.YWhole, class1943_0.unitPoint_0.XWhole, class1943_0.unitPoint_0.YWhole, bool_0: true)).ToList().First();
		list.Add(item);
		return list;
	}

	private Class1943 method_28(LineTool lineTool_5, List<IDrawObject> list_1, UnitPoint unitPoint_5)
	{
		LineParameter lineParam = new LineParameter(lineTool_5.LineParam.StartPoint, lineTool_5.LineParam.EndPoint);
		List<Class1943> list = new List<Class1943>();
		List<Class1943> list2 = new List<Class1943>();
		using (List<IDrawObject>.Enumerator enumerator = list_1.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Predicate<UnitPoint> predicate = null;
				IDrawObject idrawObject_0 = enumerator.Current;
				List<UnitPoint> intersectingPoint = GetIntersectingPoint(idrawObject_0, lineParam);
				predicate = (UnitPoint point) => !idrawObject_0.PointInObject(CurrentCanvas, point);
				intersectingPoint.RemoveAll(predicate);
				if (intersectingPoint.Count > 0)
				{
					UnitPoint unitPoint = intersectingPoint.OrderBy((UnitPoint unitPoint2) => PointHelper.Distance(unitPoint_5.XWhole, unitPoint_5.YWhole, unitPoint2.XWhole, unitPoint2.YWhole, bool_0: false)).ToList().First();
					list2.Add(new Class1943(idrawObject_0, unitPoint));
				}
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		Class1943 @class = list2.OrderBy((Class1943 class1943_0) => PointHelper.Distance(unitPoint_5.XWhole, unitPoint_5.YWhole, class1943_0.unitPoint_0.XWhole, class1943_0.unitPoint_0.YWhole, bool_0: true)).ToList().First();
		list.Add(@class);
		return @class;
	}

	private void method_29(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_2, Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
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
			double length = lineParam.Length;
			UnitPoint unitPoint = HitUtil.LineEndpointFloating(lineParam.StartPoint, num, length, bool_0: false);
			UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(lineParam.StartPoint, num + Math.PI, length, bool_0: false);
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
				UnitPoint empty = UnitPoint.Empty;
				LineHelper.LinesIntersect(list_1[int_0], list_1[int_0 + 1], lineParam.StartPoint, lineParam.EndPoint, ref empty, bool_0: false, bool_1: true);
				if (!empty.IsEmpty)
				{
					list_0.Add(empty);
				}
			});
			break;
		}
		}
		return list_0;
	}

	private double method_30(double double_1)
	{
		return double_1.RoundToSmallPrecision() % 360.0;
	}

	[CompilerGenerated]
	private double method_31(UnitPoint unitPoint_5)
	{
		return PointHelper.Distance(PointOnShape1.XWhole, PointOnShape1.YWhole, unitPoint_5.XWhole, unitPoint_5.YWhole, bool_0: false);
	}

	[CompilerGenerated]
	private double method_32(Class1943 class1943_0)
	{
		return PointHelper.Distance(PointOnShape1.XWhole, PointOnShape1.YWhole, class1943_0.unitPoint_0.XWhole, class1943_0.unitPoint_0.YWhole, bool_0: true);
	}
}
