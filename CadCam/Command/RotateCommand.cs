using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class RotateCommand : BaseCommand
{
	private class Class2090
	{
		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private double double_0;

		[CompilerGenerated]
		private Dictionary<int, LeadPoint> dictionary_0;

		public string String_0
		{
			[CompilerGenerated]
			get
			{
				return string_0;
			}
			[CompilerGenerated]
			set
			{
				string_0 = value;
			}
		}

		public double Double_0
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

		public Dictionary<int, LeadPoint> Dictionary_0
		{
			[CompilerGenerated]
			get
			{
				return dictionary_0;
			}
			[CompilerGenerated]
			set
			{
				dictionary_0 = value;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2091
	{
		public CAMShapeTool camshapeTool_0;

		public Class2090 class2090_0;

		public bool method_0(Class2090 class2090_1)
		{
			return class2090_1.String_0 == camshapeTool_0.UniqueID;
		}
	}

	[CompilerGenerated]
	private sealed class Class2092
	{
		public Class2091 class2091_0;

		public ToolPath toolPath_0;

		public void method_0()
		{
			foreach (KeyValuePair<int, LeadPoint> item in class2091_0.class2090_0.Dictionary_0)
			{
				toolPath_0[item.Key] = item.Value;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2093
	{
		public CAMShapeTool camshapeTool_0;

		public Class2090 class2090_0;

		public bool method_0(Class2090 class2090_1)
		{
			return class2090_1.String_0 == camshapeTool_0.UniqueID;
		}
	}

	[CompilerGenerated]
	private sealed class Class2094
	{
		public Class2093 class2093_0;

		public ToolPath toolPath_0;

		public void method_0()
		{
			foreach (KeyValuePair<int, LeadPoint> item in class2093_0.class2090_0.Dictionary_0)
			{
				toolPath_0[item.Key] = item.Value;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2095
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(Class2090 class2090_0)
		{
			return class2090_0.String_0 == camshapeTool_0.UniqueID;
		}
	}

	[CompilerGenerated]
	private sealed class Class2096
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(LeadPoint leadPoint_0)
		{
			return leadPoint_0.CamShape == camshapeTool_0;
		}
	}

	public bool IsRotateWithMouse;

	private double double_0 = double.NaN;

	private UnitPoint unitPoint_1;

	private LineTool lineTool_1;

	private EventHandler eventHandler_0;

	private double double_1;

	private UnitPoint unitPoint_2;

	private UnitPoint unitPoint_3 = UnitPoint.Null;

	private bool bool_3;

	private List<Class2090> list_0;

	private List<CAMShapeTool> list_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, IDrawObject> func_0;

	[CompilerGenerated]
	private static Func<CAMShapeTool, string> func_1;

	[CompilerGenerated]
	private static Func<CAMShapeTool, string> func_2;

	public event EventHandler OnManualNestingPartRotated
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

	public override void Execute()
	{
		if (CanExecute())
		{
			method_0();
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			MousePoint = mousePoint;
			if (commandSenderType == CommandEnums.CommandSenderType.MouseMove)
			{
				method_0();
			}
			else
			{
				DeleteGuideLine();
				method_11();
				CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
				CurrentCanvas.SetCommand(new NoneCommand());
			}
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
	}

	public override void Cancel()
	{
		if (CurrentCanvas != null && CurrentCanvas is WPFCamCanvas)
		{
			method_11();
		}
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas == null)
		{
			return false;
		}
		if (CurrentCanvas.DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(new NoneCommand());
			return false;
		}
		return true;
	}

	public RotateCommand(bool bool_4)
	{
		IsRotateWithMouse = bool_4;
		bool_3 = false;
	}

	private void method_0()
	{
		if (!(CurrentCanvas is WPFCamCanvas))
		{
			return;
		}
		if (IsRotateWithMouse)
		{
			if (!bool_3)
			{
				List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
				if (list != null && list.Count > 0)
				{
					method_15(CurrentCanvas as WPFCamCanvas, list);
				}
				method_16(IsRotateWithMouse);
				bool_3 = true;
				method_1();
			}
			method_9();
		}
		else
		{
			method_14();
			CurrentCanvas.DoInvalidate();
		}
		CurrentOperationStatus = CommandEnums.CommandStatus.RotateCamShape;
	}

	private void method_1()
	{
		List<CAMShapeTool> source = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
		List<IDrawObject> list = source.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.Clone()).ToList();
		list_1 = list.Cast<CAMShapeTool>().ToList();
		UnitPoint empty = UnitPoint.Empty;
		if (unitPoint_3.IsNull)
		{
			List<UnitPoint> list2 = new List<UnitPoint>();
			list2.Add(source.ElementAt(0).CenterOfGravityPoint);
			for (int num = 1; num < Enumerable.Count(source); num++)
			{
				list2.Add(source.ElementAt(num).CenterOfGravityPoint);
			}
			empty = ((ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list2)) is PolyLineTool polyLineTool) ? polyLineTool.Center : source.ElementAt(0).CenterOfGravityPoint);
			unitPoint_3 = empty;
		}
		else
		{
			empty = unitPoint_3;
		}
		CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, list);
	}

	public void ProcessRotateWithAngleForCAM()
	{
		if (WPFManualNesting.CurrentShape == null && CurrentCanvas.DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(CommonEnums.eCommandType.Select);
			return;
		}
		Rotation selectedObject = new Rotation();
		FrmInputDialog frmInputDialog = new FrmInputDialog();
		frmInputDialog.SelectedObject = selectedObject;
		FrmInputDialog frmInputDialog2 = frmInputDialog;
		frmInputDialog2.ShowModal();
		if (frmInputDialog2.IsOkClicked)
		{
			selectedObject = (Rotation)frmInputDialog2.SelectedObject;
			method_2(selectedObject.Degree);
		}
	}

	private void method_2(double double_2)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (WPFManualNesting.CurrentShape != null)
		{
			list.Add(WPFManualNesting.CurrentShape);
			list.Add(WPFManualNesting.CurrentShapeOffsetted);
			WPFManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
			WPFManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
			UnitPoint boundingBoxCenter = WPFManualNesting.CurrentShape.BoundingBoxCenter;
			CurrentCanvas.MCommandHelper.HandleRotate(double_2, boundingBoxCenter, list);
			DimensionUpdateHelper.RotationAngle = double_2;
			DimensionUpdateHelper.ReferencePoint = boundingBoxCenter;
			DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, CurrentCanvas.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Rotate);
			CurrentCanvas.DataModel.SetUndoRedoRotatedShapes((from camshapeTool_0 in CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()
				select camshapeTool_0.UniqueID).ToList(), double_2, boundingBoxCenter);
			WPFManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
			WPFManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
			UnitPoint shapeLastPosition = new UnitPoint(WPFManualNesting.CurrentShape.CurrentLocation.Location);
			WPFManualNesting.ShapeLastPosition = shapeLastPosition;
			if (eventHandler_0 != null)
			{
				eventHandler_0(null, null);
			}
		}
		else
		{
			switch (CurrentCanvas.CommandType)
			{
			case CommonEnums.eCommandType.Copy:
				method_3(double_2);
				break;
			default:
				method_5(double_2);
				break;
			case CommonEnums.eCommandType.GroupObjects:
				method_4(double_2);
				break;
			}
		}
	}

	private void method_3(double double_2)
	{
		method_6(CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ToList(), double_2);
	}

	private void method_4(double double_2)
	{
		method_6(CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ToList(), double_2);
		method_6(CurrentCanvas.MCommandHelper.OriginalCAMShapes, double_2);
	}

	private void method_5(double double_2)
	{
		RotationHelper.RotateSelectedOnly(CurrentCanvas, double_2);
		CurrentCanvas.SetCommand(new NoneCommand());
	}

	private void method_6(List<CAMShapeTool> list_2, double double_2)
	{
		RotationHelper.RotateParts(CurrentCanvas, list_2, double_2);
	}

	private void method_7()
	{
		if (CurrentCanvas.DataModel.SelectedCount == 0)
		{
			return;
		}
		List<UnitPoint> list = new List<UnitPoint>();
		UnitPoint unitPoint;
		if (unitPoint_3.IsNull)
		{
			IEnumerable<CAMShapeTool> source = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>();
			list.Add(source.ElementAt(0).CenterOfGravityPoint);
			for (int i = 1; i < source.Count(); i++)
			{
				list.Add(source.ElementAt(i).CenterOfGravityPoint);
			}
			unitPoint = (unitPoint_3 = ((ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list)) is PolyLineTool polyLineTool) ? polyLineTool.Center : source.ElementAt(0).CenterOfGravityPoint));
		}
		else
		{
			unitPoint = unitPoint_3;
		}
		double num = LineHelper.LineAngle(unitPoint, MousePoint);
		if (CurrentCanvas.Other1 == null)
		{
			CurrentCanvas.Other1 = num;
		}
		double num2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint, MousePoint, 0.0)) * Math.PI / 180.0;
		num2 = ((Convert.ToDouble(CurrentCanvas.Other1) > num) ? (0.0 - num2) : Math.Abs(num2));
		CurrentCanvas.Other1 = num;
		CurrentCanvas.MCommandHelper.HandleRotateForCAM(num2, unitPoint);
		unitPoint_2 = unitPoint;
		double_1 += num2;
		CurrentCanvas.DoInvalidate();
	}

	private void method_8()
	{
		if (CurrentCanvas is WPFCamCanvas && IsRotateWithMouse)
		{
			List<CAMShapeTool> source = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
			CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			DimensionUpdateHelper.RotationAngle = double_1;
			DimensionUpdateHelper.ReferencePoint = unitPoint_2;
			DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, CurrentCanvas.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Rotate);
			CurrentCanvas.DataModel.SetUndoRedoRotatedShapes(source.Select((CAMShapeTool camshapeTool_0) => camshapeTool_0.UniqueID).ToList(), double_1, unitPoint_2);
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}
	}

	private void method_9()
	{
		if (CurrentCanvas.DataModel.SelectedCount == 0)
		{
			return;
		}
		List<CAMShapeTool> source = list_1;
		UnitPoint empty = UnitPoint.Empty;
		if (unitPoint_3.IsNull)
		{
			List<UnitPoint> list = new List<UnitPoint>();
			list.Add(source.ElementAt(0).CenterOfGravityPoint);
			for (int i = 1; i < Enumerable.Count(source); i++)
			{
				list.Add(source.ElementAt(i).CenterOfGravityPoint);
			}
			empty = (unitPoint_3 = ((ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list)) is PolyLineTool polyLineTool) ? polyLineTool.Center : source.ElementAt(0).CenterOfGravityPoint));
		}
		else
		{
			empty = unitPoint_3;
		}
		double num = LineHelper.LineAngle(empty, MousePoint);
		if (CurrentCanvas.Other1 == null)
		{
			CurrentCanvas.Other1 = num;
		}
		double num2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(empty, MousePoint, 0.0)) * Math.PI / 180.0;
		num2 = ((Convert.ToDouble(CurrentCanvas.Other1) > num) ? (0.0 - num2) : Math.Abs(num2));
		num2 = num;
		CurrentCanvas.Other1 = num;
		CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle = num2;
		CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowRotationReferencePoint = empty;
		CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint = empty;
		unitPoint_2 = empty;
		double_1 += num2;
		if (IsRotateWithMouse)
		{
			UpdateGuideLine(bool_3: false, MousePoint);
		}
		CurrentCanvas.DoInvalidate();
	}

	private void method_10()
	{
		if (CurrentCanvas.DataModel.SelectedCount == 0)
		{
			return;
		}
		List<CAMShapeTool> source = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
		UnitPoint empty = UnitPoint.Empty;
		if (unitPoint_3.IsNull)
		{
			List<UnitPoint> list = new List<UnitPoint>();
			list.Add(source.ElementAt(0).CenterOfGravityPoint);
			for (int i = 1; i < Enumerable.Count(source); i++)
			{
				list.Add(source.ElementAt(i).CenterOfGravityPoint);
			}
			empty = (unitPoint_3 = ((ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, new PolyLineParameter(list)) is PolyLineTool polyLineTool) ? polyLineTool.Center : source.ElementAt(0).CenterOfGravityPoint));
		}
		else
		{
			empty = unitPoint_3;
		}
		double num = LineHelper.LineAngle(empty, MousePoint);
		if (CurrentCanvas.Other1 == null)
		{
			CurrentCanvas.Other1 = num;
		}
		double num2 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(empty, MousePoint, 0.0)) * Math.PI / 180.0;
		num2 = ((Convert.ToDouble(CurrentCanvas.Other1) > num) ? (0.0 - num2) : Math.Abs(num2));
		CurrentCanvas.Other1 = num;
		RotationHelper.RotateParts(CurrentCanvas as WPFCamCanvas, source, num2, empty, bool_0: false, bool_1: false, bool_2: false);
		unitPoint_2 = empty;
		double_1 += num2;
		if (IsRotateWithMouse)
		{
			UpdateGuideLine(bool_3: false, MousePoint);
		}
		CurrentCanvas.DoInvalidate();
	}

	private void method_11()
	{
		if (!IsRotateWithMouse)
		{
			return;
		}
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		List<CAMShapeTool> list = wPFCamCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
		double_1 = wPFCamCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle;
		UnitPoint rotationReferencePoint = wPFCamCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint;
		RotationHelper.RotateParts(CurrentCanvas as WPFCamCanvas, list, double_1, rotationReferencePoint, bool_0: false, bool_1: false, bool_2: false);
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		DimensionUpdateHelper.RotationAngle = 0.0;
		DimensionUpdateHelper.ReferencePoint = unitPoint_2;
		DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, CurrentCanvas.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Rotate, bool_3: false);
		List<DimensionToolV7> list2 = new List<DimensionToolV7>();
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool camshapeTool_0 = list[i];
			Class2090 class2090_0 = null;
			if (!list_0.IsNullOrEmpty())
			{
				class2090_0 = list_0.FirstOrDefault((Class2090 @class) => @class.String_0 == camshapeTool_0.UniqueID);
			}
			if (class2090_0 != null && !class2090_0.Dictionary_0.IsNullOrEmpty())
			{
				ToolPath toolPath_0 = wPFCamCanvas.ToolPath;
				CurrentCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					foreach (KeyValuePair<int, LeadPoint> item in class2090_0.Dictionary_0)
					{
						toolPath_0[item.Key] = item.Value;
					}
				});
			}
			if (!method_13(wPFCamCanvas, camshapeTool_0))
			{
				continue;
			}
			List<DimensionToolV7> ienumerable_ = DimensionHelper.FindAssociatedDimensions(camshapeTool_0, list2);
			if (ienumerable_.IsNullOrEmpty())
			{
				ienumerable_ = DimensionHelper.FindAssociatedDimensions(wPFCamCanvas, camshapeTool_0);
				if (!ienumerable_.IsNullOrEmpty())
				{
					for (int num = 0; num < ienumerable_.Count; num++)
					{
						DimensionToolV7 dimensionToolV = ienumerable_[num];
						wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV.Id, double_1, unitPoint_2));
						list2.Add(dimensionToolV);
					}
				}
			}
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(camshapeTool_0.UniqueID, double_1, unitPoint_2, false, false));
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private void method_12()
	{
		if (!IsRotateWithMouse)
		{
			return;
		}
		List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		DimensionUpdateHelper.RotationAngle = 0.0;
		DimensionUpdateHelper.ReferencePoint = unitPoint_2;
		DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, CurrentCanvas.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Rotate, bool_3: false);
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		List<DimensionToolV7> list2 = new List<DimensionToolV7>();
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool camshapeTool_0 = list[i];
			Class2090 class2090_0 = null;
			if (!list_0.IsNullOrEmpty())
			{
				class2090_0 = list_0.FirstOrDefault((Class2090 @class) => @class.String_0 == camshapeTool_0.UniqueID);
			}
			if (class2090_0 != null && !class2090_0.Dictionary_0.IsNullOrEmpty())
			{
				ToolPath toolPath_0 = wPFCamCanvas.ToolPath;
				CurrentCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					foreach (KeyValuePair<int, LeadPoint> item in class2090_0.Dictionary_0)
					{
						toolPath_0[item.Key] = item.Value;
					}
				});
			}
			if (!method_13(wPFCamCanvas, camshapeTool_0))
			{
				continue;
			}
			List<DimensionToolV7> ienumerable_ = DimensionHelper.FindAssociatedDimensions(camshapeTool_0, list2);
			if (ienumerable_.IsNullOrEmpty())
			{
				ienumerable_ = DimensionHelper.FindAssociatedDimensions(wPFCamCanvas, camshapeTool_0);
				if (!ienumerable_.IsNullOrEmpty())
				{
					for (int num = 0; num < ienumerable_.Count; num++)
					{
						DimensionToolV7 dimensionToolV = ienumerable_[num];
						wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV.Id, double_1, unitPoint_2));
						list2.Add(dimensionToolV);
					}
				}
			}
			CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle(camshapeTool_0.UniqueID, double_1, unitPoint_2, false, false));
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private bool method_13(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0)
	{
		if (camshapeTool_0 == null)
		{
			return false;
		}
		Class2090 @class = null;
		if (list_0 != null)
		{
			@class = list_0.FirstOrDefault((Class2090 class2090_0) => class2090_0.String_0 == camshapeTool_0.UniqueID);
		}
		if (@class == null)
		{
			return true;
		}
		double num = @class.Double_0;
		double rotationAngle = camshapeTool_0.RotationAngle;
		double num2 = rotationAngle - num;
		if (wpfcamCanvas_0.ToolPath.RotateLeadPoints(wpfcamCanvas_0, camshapeTool_0, num2, unitPoint_2, true, true))
		{
			return true;
		}
		wpfcamCanvas_0.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_0);
		return true;
	}

	private void method_14()
	{
		if (WPFManualNesting.CurrentShape == null && CurrentCanvas.DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(CommonEnums.eCommandType.Select);
			return;
		}
		Rotation rotation = new Rotation();
		rotation.Degree = CurrentCanvas.ConfigurationSettings.RotationAngle;
		List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
		RotationHelper.RotateParts(CurrentCanvas as WPFCamCanvas, list, rotation.Degree, bool_0: true);
		CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
		CurrentCanvas.SetCommand(new NoneCommand());
	}

	private void method_15(WPFCamCanvas wpfcamCanvas_0, List<CAMShapeTool> list_2)
	{
		list_0 = new List<Class2090>();
		if (wpfcamCanvas_0 == null || list_2 == null)
		{
			return;
		}
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		if (toolPath == null || toolPath.Count < 2)
		{
			return;
		}
		using List<CAMShapeTool>.Enumerator enumerator = list_2.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Func<LeadPoint, bool> func = null;
			CAMShapeTool camshapeTool_0 = enumerator.Current;
			func = (LeadPoint leadPoint_0) => leadPoint_0.CamShape == camshapeTool_0;
			List<LeadPoint> list = toolPath.Where(func).ToList();
			if (list == null || list.Count == 0)
			{
				break;
			}
			Dictionary<int, LeadPoint> dictionary = new Dictionary<int, LeadPoint>();
			foreach (LeadPoint item2 in list)
			{
				int key = toolPath.IndexOf(item2);
				dictionary.Add(key, item2.Clone() as LeadPoint);
			}
			Class2090 @class = new Class2090();
			@class.String_0 = camshapeTool_0.UniqueID;
			@class.Double_0 = camshapeTool_0.RotationAngle;
			@class.Dictionary_0 = dictionary;
			Class2090 item = @class;
			list_0.Add(item);
		}
	}

	private void method_16(bool bool_4)
	{
		if (bool_4)
		{
			List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
			if (list != null && list.Count != 0)
			{
				unitPoint_1 = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangle(list));
				CreateGuideLine(unitPoint_1, MousePoint);
			}
		}
	}

	[CompilerGenerated]
	private static IDrawObject smethod_0(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Clone();
	}

	[CompilerGenerated]
	private static string smethod_1(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.UniqueID;
	}

	[CompilerGenerated]
	private static string smethod_2(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.UniqueID;
	}
}
