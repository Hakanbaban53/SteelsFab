using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Key = Avalonia.Input.Key;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class MoveCommand : BaseCommand
{
	private class Class2078
	{
		private UnitPoint unitPoint_0 = default;

		private double double_0;

		private double double_1;

		public UnitPoint UnitPoint_0
		{
			get
			{
				return unitPoint_0;
			}
			set
			{
				unitPoint_0 = value;
				Double_0 = unitPoint_0.X;
				Double_1 = unitPoint_0.Y;
			}
		}

		public double Double_0
		{
			get
			{
				return unitPoint_0.X;
			}
			set
			{
				unitPoint_0 = new UnitPoint(value.RoundToThreePrecision(), unitPoint_0.YWhole.RoundToThreePrecision());
			}
		}

		public double Double_1
		{
			get
			{
				return unitPoint_0.Y;
			}
			set
			{
				unitPoint_0 = new UnitPoint(unitPoint_0.XWhole.RoundToThreePrecision(), value.RoundToThreePrecision());
			}
		}

		[LocalizedDescription("Distance_Between")]
		[LocCategory("")]
		[LocalizedDisplayName("Distance_Between")]
		public double Double_2
		{
			get
			{
				return double_0;
			}
			set
			{
				double_0 = value.RoundToThreePrecision();
			}
		}

		[LocalizedDisplayName("Angle")]
		[LocalizedDescription("Angle")]
		[LocCategory("")]
		public double Angle
		{
			get
			{
				return double_1;
			}
			set
			{
				double_1 = value.RoundToThreePrecision();
			}
		}

		public Class2078()
		{
		}

		public Class2078(UnitPoint unitPoint_1, double double_2, double double_3)
		{
			unitPoint_0 = unitPoint_1;
			double_0 = double_2;
			double_1 = double_3;
		}
	}

	[CompilerGenerated]
	private sealed class Class2079
	{
		public MovingCamShapeData movingCamShapeData_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, movingCamShapeData_0.Offset);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, movingCamShapeData_0.ShadowOffset);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private sealed class Class2080
	{
		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2081
	{
		public SheetInfo sheetInfo_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			sheetInfo_0.ActiveLayer.AddObject(camshapeTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2082
	{
		public Class2081 class2081_0;

		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.UniqueID == camshapeTool_0.UniqueID;
		}
	}

	[CompilerGenerated]
	private sealed class Class2083
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			if (leadPoint_0.CamShape != null && leadPoint_0.CamShape.CAMShapeParam.ClosedShapeOuterLayer.IsSelected)
			{
				return leadPoint_0.CamShape.CAMShapeParam.ClosedShapeOuterLayer.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.Id;
			}
			return false;
		}
	}

	private double double_0 = double.NaN;

	private WPFCommonCanvas wpfcommonCanvas_1;

	private UcDrawingInputControlBase ucDrawingInputControlBase_0;

	private bool bool_3;

	private double double_1;

	private UnitPoint unitPoint_1 = UnitPoint.Empty;

	private UnitPoint unitPoint_2 = UnitPoint.Empty;

	public CrossSheetCommands CrossSheetCommandHelper;

	private EventHandler eventHandler_0;

	private EventHandler eventHandler_1;

	private EventHandler eventHandler_2;

	private EventHandler eventHandler_3;

	private BackgroundWorker backgroundWorker_0 = new BackgroundWorker();

	private UnitPoint unitPoint_3 = new UnitPoint(0.0, 0.0);

	private UnitPoint unitPoint_4 = new UnitPoint(0.0, 0.0);

	[CompilerGenerated]
	private bool bool_4;

	[CompilerGenerated]
	private CommonEnums.eCommandType eCommandType_0;

	[CompilerGenerated]
	private double double_2;

	[CompilerGenerated]
	private UnitPoint unitPoint_5;

	[CompilerGenerated]
	private UnitPoint unitPoint_6;

	[CompilerGenerated]
	private UnitPoint unitPoint_7;

	private bool mCanShowMoveCursor
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	public CommonEnums.eCommandType ParentCommandType
	{
		[CompilerGenerated]
		get
		{
			return eCommandType_0;
		}
		[CompilerGenerated]
		set
		{
			eCommandType_0 = value;
		}
	}

	public MoveParameter CommandParam { get; set; }

	public override WPFCommonCanvas CurrentCanvas
	{
		get
		{
			return wpfcommonCanvas_1;
		}
		set
		{
			wpfcommonCanvas_1 = value;
			method_10();
		}
	}

	public double RotationAngle
	{
		[CompilerGenerated]
		get
		{
			return double_2;
		}
		[CompilerGenerated]
		set
		{
			double_2 = value;
		}
	}

	public UnitPoint RotationReferencePoint
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_5;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_5 = value;
		}
	}

	public UnitPoint MousePointAtTypeOfRotation
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_6;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_6 = value;
		}
	}

	public UnitPoint OffsetToMaintainReferencePointLocation
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_7;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_7 = value;
		}
	}

	public event EventHandler OnManualNestingPartCopied
	{
		add
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler OnGroupingCompleted
	{
		add
		{
			EventHandler eventHandler = eventHandler_1;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_1;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler OnCrossSheetCompleted
	{
		add
		{
			EventHandler eventHandler = eventHandler_2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler OnConnectedShapeFittingCompleted
	{
		add
		{
			EventHandler eventHandler = eventHandler_3;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_3, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_3;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_3, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public MoveCommand(CommonEnums.eCommandType eCommandType_1)
	{
		CaptureSnapPoint = true;
		CommandParam = new MoveParameter();
		ParentCommandType = eCommandType_1;
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
	}

	public MoveCommand(CommonEnums.eCommandType eCommandType_1, UcDrawingInputControlBase ucDrawingInputControlBase_1)
	{
		CommandParam = new MoveParameter();
		ParentCommandType = eCommandType_1;
		CanCompleteExecution = true;
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
		ucDrawingInputControlBase_0 = ucDrawingInputControlBase_1;
	}

	public override void Execute()
	{
		if (!CanExecute())
		{
			return;
		}
		ShowCommandStatus();
		if (!method_9())
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.Step1:
			method_0(CommandParam.MousePoint);
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			method_1(CommandParam.MousePoint);
			break;
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!CanExecute())
		{
			return;
		}
		ShowCommandStatus();
		if (!method_9())
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		CommandParam.MousePoint = mousePoint;
		MousePoint = mousePoint;
		switch (commandSenderType)
		{
		case CommandEnums.CommandSenderType.MouseDown:
			method_0(CommandParam.MousePoint);
			break;
		case CommandEnums.CommandSenderType.MouseMove:
			unitPoint_3 = mousePoint;
			method_1(CommandParam.MousePoint);
			break;
		case CommandEnums.CommandSenderType.MouseDownRight:
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
			method_3(CommandParam.MousePoint);
			break;
		}
		CurrentCanvas.DoInvalidate();
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!CanExecute())
		{
			return;
		}
		if (!method_9())
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		CommandParam.MousePoint = mousePoint;
		MousePoint = mousePoint;
		switch (commandSenderType)
		{
		case CommandEnums.CommandSenderType.MouseDown:
			method_0(CommandParam.MousePoint);
			break;
		case CommandEnums.CommandSenderType.MouseMove:
			method_1(CommandParam.MousePoint);
			break;
		case CommandEnums.CommandSenderType.MouseDownRight:
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
			method_3(CommandParam.MousePoint);
			break;
		}
		CurrentCanvas.DoInvalidate();
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.KeySenderType keySenderType, Key key)
	{
		if (CanExecute())
		{
			CommandParam.MousePoint = mousePoint;
			MousePoint = mousePoint;
			if (keySenderType == CommandEnums.KeySenderType.KeyDown)
			{
				method_2(key);
			}
		}
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string string_2 = string.Empty;
		if (ParentCommandType == CommonEnums.eCommandType.Move)
		{
			string_2 = CurrentCanvas.GetStatusBarMessage("MOVESHAPE");
			switch (CurrentCommandStatusExtended)
			{
			case CommandEnums.CommandStatusExtended.OperationFailed:
				string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
				break;
			case CommandEnums.CommandStatusExtended.Step1:
				string_ = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
				break;
			case CommandEnums.CommandStatusExtended.Step2:
				string_ = CurrentCanvas.GetStatusBarMessage("RIGHT_CLICK_THE_MOUSE");
				break;
			case CommandEnums.CommandStatusExtended.Step3:
				string_ = CurrentCanvas.GetStatusBarMessage("INPUT_DISTANCE_AND_ANGLE");
				break;
			}
		}
		if (ParentCommandType == CommonEnums.eCommandType.Copy)
		{
			string_2 = CurrentCanvas.GetStatusBarMessage("COPYSHAPE");
			switch (CurrentCommandStatusExtended)
			{
			case CommandEnums.CommandStatusExtended.OperationFailed:
				string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
				break;
			case CommandEnums.CommandStatusExtended.Step1:
				string_ = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
				break;
			case CommandEnums.CommandStatusExtended.Step2:
				string_ = CurrentCanvas.GetStatusBarMessage("RIGHT_CLICK_THE_MOUSE");
				break;
			case CommandEnums.CommandStatusExtended.Step3:
				string_ = CurrentCanvas.GetStatusBarMessage("INPUT_DISTANCE_BETWEEN_ANGLE");
				break;
			}
		}
		CurrentCanvas.SetStatusBarMessage(string_2, string_);
	}

	public override void Complete()
	{
		method_2(Key.Enter);
	}

	public override void Cancel()
	{
		method_14();
	}

	public void ToggleRotation()
	{
		bool_3 = !bool_3;
		if (bool_3)
		{
			if (method_6())
			{
				CurrentCanvas.SetCommand(new RotateCommand(bool_4: true));
				CurrentCanvas.SetCursor(CommonEnums.CursorType.Rotate);
				return;
			}
			CurrentCanvas.SetCursor(CommonEnums.CursorType.Rotate);
			unitPoint_1 = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes));
			unitPoint_2 = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.CopyOfCAMShapes));
			double_1 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint_1, CommandParam.MousePoint, 0.0));
			CreateGuideLine(unitPoint_2, MousePoint);
			if (GuideLine != null)
			{
				double_0 = LineHelper.LineAngle(GuideLine.LineParam.StartPoint, GuideLine.LineParam.EndPoint);
			}
			return;
		}
		MovingCamShapeData movingCamShapeData_0 = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData;
		CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, movingCamShapeData_0.Offset);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		});
		CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, movingCamShapeData_0.ShadowOffset);
			camshapeTool_0.UpdateMeasurementsAndLocation();
		});
		method_4();
		CurrentCanvas.SetCursor(CommonEnums.CursorType.Move);
		unitPoint_1 = UnitPoint.Empty;
		unitPoint_2 = UnitPoint.Empty;
		double_1 = 0.0;
		DeleteGuideLine();
		if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry is TempCamLayerGeometry tempCamLayerGeometry)
		{
			CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.method_1();
			tempCamLayerGeometry.UpdateGeometry();
		}
		CurrentCanvas.DoInvalidate();
	}

	public bool InRotationMode()
	{
		return bool_3;
	}

	public bool CanShowMoveCursor()
	{
		return mCanShowMoveCursor;
	}

	private void method_0(UnitPoint unitPoint_8)
	{
		if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
		{
			unitPoint_8 = method_15(unitPoint_8);
		}
		if (CurrentCanvas is WPFCamCanvas)
		{
			method_7(unitPoint_8);
		}
		else
		{
			if (ucDrawingInputControlBase_0 != null)
			{
				CommandParam.MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, CommandParam.MousePoint, null);
			}
			CurrentCanvas.MCommandHelper.HandleMouseDownForMove(CommandParam.MousePoint, ParentCommandType);
		}
		if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			if (CurrentCanvas is WPFCadCanvas)
			{
				CreateGuideLine(CommandParam.MousePoint);
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
				if (ucDrawingInputControlBase_0 != null)
				{
					ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, CommandParam.MousePoint, null);
				}
			}
		}
		else if ((CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 || CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3) && CurrentCanvas is WPFCadCanvas)
		{
			if (ParentCommandType == CommonEnums.eCommandType.Move)
			{
				DeleteGuideLine();
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
			}
			if (ucDrawingInputControlBase_0 != null)
			{
				ucDrawingInputControlBase_0.OnCompleteAndRepeate(CurrentCommandStatusExtended);
			}
		}
	}

	private void method_1(UnitPoint unitPoint_8)
	{
		unitPoint_8 = method_15(unitPoint_8);
		if (CurrentCanvas is WPFCamCanvas)
		{
			method_8(CurrentCanvas.ConfigurationSettings.DistanceBetweenShapes, unitPoint_8);
			return;
		}
		if (ucDrawingInputControlBase_0 != null)
		{
			unitPoint_8 = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, unitPoint_8, null);
		}
		CurrentCanvas.MCommandHelper.HandleMouseMoveForMoveQuick(unitPoint_8);
		UpdateGuideLine(bool_3: false, unitPoint_8);
	}

	private void method_2(Key key_0)
	{
		if (key_0 == Key.Enter && ucDrawingInputControlBase_0 != null)
		{
			ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, CommandParam.MousePoint, null, Key.Enter);
			if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
			{
				method_1(CommandParam.MousePoint);
				method_0(CommandParam.MousePoint);
			}
			else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && ucDrawingInputControlBase_0.CanStartOnKeyDown())
			{
				UnitPoint mousePoint = CommandParam.MousePoint;
				method_0(CommandParam.MousePoint);
				method_1(mousePoint);
			}
		}
	}

	private void method_3(UnitPoint unitPoint_8)
	{
		if ((ParentCommandType != CommonEnums.eCommandType.Copy && ParentCommandType != CommonEnums.eCommandType.Move) || !(CurrentCanvas is WPFCadCanvas))
		{
			return;
		}
		CurrentCanvas.MCommandHelper.OriginPoint = unitPoint_8;
		UnitPoint originPoint = CurrentCanvas.MCommandHelper.OriginPoint;
		UnitPoint unitPoint_9 = unitPoint_8;
		double num = PointHelper.Distance(originPoint, unitPoint_9);
		double double_ = LineHelper.LineAngle(originPoint, unitPoint_9);
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.LstOriginals);
		originPoint = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
		Class2078 gparam_ = new Class2078(originPoint, num, double_);
		Class2078 dialogInputV = DialogHelper.GetDialogInputV2(gparam_);
		if (dialogInputV == null)
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
			method_1(unitPoint_9);
			return;
		}
		if (CurrentCanvas.MCommandHelper.LstOriginals.Count == 0 && (ParentCommandType == CommonEnums.eCommandType.Copy || ParentCommandType == CommonEnums.eCommandType.Move))
		{
			foreach (IDrawObject selectedObject in CurrentCanvas.DataModel.SelectedObjects)
			{
				CurrentCanvas.MCommandHelper.LstOriginals.Add(selectedObject);
				IDrawObject drawObject = selectedObject.Clone();
				CurrentCanvas.MCommandHelper.LstCopy.Add(drawObject);
				CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.BackgroundLayer, drawObject);
			}
			CurrentCanvas.DataModel.RemoveSelectedObjects();
			CurrentCanvas.MCommandHelper.OriginPoint = unitPoint_8;
		}
		boundingRectangle = RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.LstOriginals);
		dialogInputV.UnitPoint_0 = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
		originPoint = dialogInputV.UnitPoint_0;
		CurrentCanvas.MCommandHelper.OriginPoint = originPoint;
		double_ = dialogInputV.Angle;
		num = dialogInputV.Double_2;
		double num2 = ConversionHelper.DegressToRadians(double_);
		unitPoint_9 = HitUtil.LineEndpointFloating(originPoint, num2, num, bool_0: false);
		RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(CurrentCanvas.MCommandHelper.LstCopy);
		UnitPoint unitPoint_10 = unitPoint_9 - new UnitPoint(boundingRectangle2.Left, boundingRectangle2.Top);
		CurrentCanvas.MCommandHelper.LstCopy.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.Move(unitPoint_10);
		});
		CommandParam.MousePoint = unitPoint_9;
		method_0(unitPoint_9);
	}

	private void method_4()
	{
		List<CAMShapeTool> shadowCopyOfCAMShapes = CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes;
		List<CAMShapeTool> copyOfCAMShapes = CurrentCanvas.MCommandHelper.CopyOfCAMShapes;
		_ = CommandParam.MousePoint;
		double rotationAngle = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle;
		RotationHelper.RotateParts(CurrentCanvas as WPFCamCanvas, shadowCopyOfCAMShapes, rotationAngle, unitPoint_1, bool_0: false);
		RotationHelper.RotateParts(CurrentCanvas as WPFCamCanvas, copyOfCAMShapes, rotationAngle, unitPoint_2, bool_0: false);
	}

	private void method_5()
	{
		UnitPoint mousePoint = CommandParam.MousePoint;
		double rotationAngle = (double_1 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint_1, mousePoint, 0.0)));
		CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle = rotationAngle;
		CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowRotationReferencePoint = unitPoint_1;
		CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint = unitPoint_2;
		UpdateGuideLine(bool_3: false, MousePoint);
		if (GuideLine != null)
		{
			double_0 = GuideLine.LineParam.Angle;
		}
	}

	private bool method_6()
	{
		return CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.Count == 0;
	}

	private void method_7(UnitPoint unitPoint_8)
	{
		WPFCamCanvas wPFCamCanvas = (WPFCamCanvas)CurrentCanvas;
		if (wPFCamCanvas.CrossSheetDragInProgress)
			return;

		if (wPFCamCanvas.AllowDrop && wPFCamCanvas.DirectXCanvas?.CanvasD2D.CurrentPointerPress is { } press)
		{
			wPFCamCanvas.CrossSheetDragInProgress = true;
			try
			{
				var data = new Avalonia.Input.DataTransfer();
				data.Add(Avalonia.Input.DataTransferItem.Create(CrossSheetCommands.DragFormat, new byte[] { 1 }));
				var drag = Avalonia.Input.DragDrop.DoDragDropAsync(press, data, Avalonia.Input.DragDropEffects.Link);
				if (!drag.IsCompleted)
				{
					var frame = new Avalonia.Threading.DispatcherFrame();
					drag.GetAwaiter().OnCompleted(() => frame.Continue = false);
					Avalonia.Threading.Dispatcher.UIThread.PushFrame(frame);
				}
				drag.GetAwaiter().GetResult();
			}
			finally
			{
				wPFCamCanvas.CrossSheetDragInProgress = false;
			}
		}
		CrossSheetCommandHelper = ((WPFCamCanvas)CurrentCanvas).CrossSheetCommandHelper;
		if (CrossSheetCommandHelper != null)
		{
			bool flag = CurrentCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesAcrossSheetsExtended(ref unitPoint_8, ParentCommandType, CrossSheetCommandHelper, wPFCamCanvas);
			if (CrossSheetCommandHelper.OperationStatus == CrossSheetCommands.Status.Completed)
			{
				if (!SheetHelper.LoadSheet(CrossSheetCommandHelper.OriginSheetName, out var sheetInfo_0))
				{
					return;
				}
				List<CAMShapeTool> allCamShapes = sheetInfo_0.GetAllCamShapes();
				foreach (CAMShapeTool camshapeTool_0 in CrossSheetCommandHelper.Shapes)
				{
					allCamShapes.RemoveAll((CAMShapeTool cAMShapeTool) => cAMShapeTool.UniqueID == camshapeTool_0.UniqueID);
				}
				sheetInfo_0.ActiveLayer.DeleteAll();
				allCamShapes.ForEach((CAMShapeTool drawobject) =>
				{
					sheetInfo_0.ActiveLayer.AddObject(drawobject);
				});
				SheetHelper.SaveSheet(sheetInfo_0);
				if (eventHandler_2 != null)
				{
					eventHandler_2(CrossSheetCommandHelper, null);
				}
				CrossSheetCommandHelper = null;
			}
		}
		else
		{
			if (bool_3)
			{
				ToggleRotation();
			}
			bool flag;
			if (!(flag = CurrentCanvas.MCommandHelper.HandleMouseDownForMoveCAMShapesExtended(wPFCamCanvas.DataModel.SelectedObjects.ToList(), ref unitPoint_8, ParentCommandType, wPFCamCanvas)))
			{
				mCanShowMoveCursor = true;
				wPFCamCanvas.SetCursor(CommonEnums.CursorType.Move);
			}
			else
			{
				mCanShowMoveCursor = false;
			}
			if (flag)
			{
				DeleteGuideLine();
				wPFCamCanvas.DataModel.RemoveSelectedObjects();
				if (ParentCommandType == CommonEnums.eCommandType.Copy)
				{
					if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry is TempCamLayerGeometry tempCamLayerGeometry)
					{
						CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.method_1();
						tempCamLayerGeometry.UpdateGeometry();
					}
					if (eventHandler_0 != null)
					{
						eventHandler_0(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, null);
					}
				}
				else
				{
					if (ParentCommandType == CommonEnums.eCommandType.GroupObjects)
					{
						if (eventHandler_1 != null)
						{
							eventHandler_1(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, null);
						}
						return;
					}
					if (ParentCommandType == CommonEnums.eCommandType.ConnectObjects)
					{
						if (eventHandler_3 != null)
						{
							eventHandler_3(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, null);
						}
						return;
					}
					if (ParentCommandType == CommonEnums.eCommandType.Move)
					{
						CurrentCanvas.SetCommand(new SelectCommand());
					}
				}
				if (wPFCamCanvas.ToolPath.Count > 0)
				{
					foreach (IDrawObject selectedObject in wPFCamCanvas.DataModel.SelectedObjects)
					{
						try
						{
							CAMShapeTool camshapeTool_1 = (CAMShapeTool)selectedObject;
							if (camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.IsSelected)
							{
								wPFCamCanvas.ToolPath.RemoveAll((LeadPoint leadPoint_0) => leadPoint_0.CamShape != null && leadPoint_0.CamShape.CAMShapeParam.ClosedShapeOuterLayer.IsSelected && leadPoint_0.CamShape.CAMShapeParam.ClosedShapeOuterLayer.Id == camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.Id);
							}
						}
						catch (Exception exception_)
						{
							ExceptionHelper.LogError(exception_);
						}
					}
					if (ParentCommandType == CommonEnums.eCommandType.Move)
					{
						wPFCamCanvas.DataModel.RemoveSelectedObjects();
					}
				}
				wPFCamCanvas.DataModel.UpdateRTree();
			}
		}
		wPFCamCanvas.DoInvalidate();
	}

	private void method_8(double double_3, UnitPoint unitPoint_8)
	{
		if (!bool_3)
		{
			CurrentCanvas.MCommandHelper.HandleMouseMoveCAMShapeForMoveExtended(double_3, ref unitPoint_8);
		}
		else
		{
			method_5();
		}
	}

	private bool method_9()
	{
		return true;
	}

	private void method_10()
	{
		if (CurrentCanvas is WPFCadCanvas)
		{
			CaptureSnapPoint = true;
		}
	}

	private void method_11(UnitPoint unitPoint_8)
	{
		if (!backgroundWorker_0.IsBusy)
		{
			unitPoint_4 = unitPoint_8;
			backgroundWorker_0.RunWorkerAsync();
		}
	}

	private void method_12()
	{
		double num = LineHelper.LineAngleR(unitPoint_3, unitPoint_4, 0.0);
		UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(unitPoint_3, num, 1.0, bool_0: false);
		while (LineHelper.IsPointInLine(unitPoint_3, unitPoint_4, unitPoint_, CommonConstants.PointTolerance))
		{
			method_8(CurrentCanvas.ConfigurationSettings.DistanceBetweenShapes, unitPoint_);
			unitPoint_3 = unitPoint_;
			unitPoint_ = HitUtil.LineEndpointFloating(unitPoint_3, num, 1.0, bool_0: false);
		}
	}

	private void method_13()
	{
		backgroundWorker_0.WorkerSupportsCancellation = true;
		backgroundWorker_0.WorkerReportsProgress = true;
		backgroundWorker_0.DoWork += backgroundWorker_0_DoWork;
		backgroundWorker_0.RunWorkerCompleted += backgroundWorker_0_RunWorkerCompleted;
	}

	private void backgroundWorker_0_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		backgroundWorker_0.CancelAsync();
		unitPoint_3 = unitPoint_4;
	}

	private void backgroundWorker_0_DoWork(object sender, DoWorkEventArgs e)
	{
		method_12();
	}

	private void method_14()
	{
		DeleteGuideLine();
		CurrentCanvas.DataModel.TemporaryLayer.DeleteAll();
		ucDrawingInputControlBase_0 = null;
	}

	private UnitPoint method_15(UnitPoint unitPoint_8)
	{
		if (CurrentCanvas.CanDrawStraight && !CurrentCanvas.MCommandHelper.OriginPoint.IsNullOrEmpty())
		{
			unitPoint_8 = WPFCommandHelper.GetAngleSnapPoints(CurrentCanvas.MCommandHelper.OriginPoint, unitPoint_8);
			CommandParam.MousePoint = unitPoint_8;
		}
		return unitPoint_8;
	}

	private UnitPoint method_16(UnitPoint unitPoint_8, UnitPoint unitPoint_9)
	{
		if (CurrentCanvas.CanDrawStraight && !unitPoint_8.IsNullOrEmpty())
		{
			unitPoint_9 = WPFCommandHelper.GetAngleSnapPoints(unitPoint_8, unitPoint_9);
			CommandParam.MousePoint = unitPoint_9;
		}
		return unitPoint_9;
	}
}
