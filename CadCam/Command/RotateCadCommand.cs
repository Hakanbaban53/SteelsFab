using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Input;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.Command;

public class RotateCadCommand : BaseCommand
{
	private List<IDrawObject> list_0 = new List<IDrawObject>();

	private List<DimensionToolV7> list_1 = new List<DimensionToolV7>();

	private List<IDrawObject> list_2 = new List<IDrawObject>();

	private List<IDrawObject> list_3 = new List<IDrawObject>();

	private List<DimensionToolV7> list_4 = new List<DimensionToolV7>();

	private List<DimensionToolV7> list_5 = new List<DimensionToolV7>();

	private double double_0 = double.NaN;

	private bool bool_3;

	private bool bool_4;

	private UcDrawingInputControlBase ucDrawingInputControlBase_0;

	[CompilerGenerated]
	private double double_1;

	[CompilerGenerated]
	private double double_2;

	[CompilerGenerated]
	private UnitPoint unitPoint_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, IDrawObject> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	[CompilerGenerated]
	private static Action<IDrawObject> action_0;

	private double _ReferenceLineAngle
	{
		[CompilerGenerated]
		get
		{
			return double_1;
		}
		[CompilerGenerated]
		set
		{
			double_1 = value;
		}
	}

	private double _RotationAngle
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

	private UnitPoint _ReferencePoint
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_1;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_1 = value;
		}
	}

	public RotateCadCommand()
	{
		CaptureSnapPoint = true;
	}

	public RotateCadCommand(UcDrawingInputControlBase ucDrawingInputControlBase_1)
	{
		CaptureSnapPoint = true;
		CanCompleteExecution = true;
		ucDrawingInputControlBase_0 = ucDrawingInputControlBase_1;
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
			method_1();
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			MousePoint = mousePoint;
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseDown:
				method_3();
				break;
			case CommandEnums.CommandSenderType.MouseMove:
				method_8();
				break;
			case CommandEnums.CommandSenderType.MouseDownRight:
				method_6();
				break;
			case CommandEnums.CommandSenderType.MouseUp:
				break;
			}
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.KeySenderType keySenderType, Key key)
	{
		if (CanExecute())
		{
			MousePoint = mousePoint;
			if (keySenderType == CommandEnums.KeySenderType.KeyDown)
			{
				method_10(key);
			}
			CurrentCanvas.DoInvalidate();
		}
	}

	public override void Complete()
	{
		method_10(Key.Return);
	}

	public override void Cancel()
	{
		method_15();
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas == null)
		{
			return false;
		}
		if (CurrentCanvas.DataModel.SelectedCount == 0 && WPFManualNesting.CurrentShape == null && CurrentCanvas.MCommandHelper.CopyOfCAMShapes.Count == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			CurrentCanvas.SetCommand(new NoneCommand());
			return false;
		}
		return true;
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string statusBarMessage = CurrentCanvas.GetStatusBarMessage("ROTATECAD");
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.OperationFailed:
			string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
			break;
		case CommandEnums.CommandStatusExtended.Step1:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_REFERENCE_POINT");
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			string_ = CurrentCanvas.GetStatusBarMessage("RIGHT_CLICK_THE_MOUSE") + " | " + CurrentCanvas.GetStatusBarMessage("REFERENCE_POINT") + " = " + _ReferencePoint.X.RoundToThreePrecision() + " : " + _ReferencePoint.Y.RoundToThreePrecision() + " | " + CurrentCanvas.GetStatusBarMessage("ROTATION_ANGLE") + ": " + _ReferenceLineAngle;
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			string_ = CurrentCanvas.GetStatusBarMessage("INPUT_ROTATE_ANGLE");
			break;
		}
		CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
	}

	private void method_0()
	{
		List<IDrawObject> list = CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension).ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			IDrawObject drawObject2 = drawObject.Clone();
			List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(CurrentCanvas, drawObject);
			if (!list2.IsNullOrEmpty())
			{
				for (int j = 0; j < list2.Count; j++)
				{
					DimensionToolV7 dimensionToolV = list2[j];
					int num = list_4.IndexOf(dimensionToolV);
					if (num < 0)
					{
						DimensionToolV7 dimensionToolV2 = dimensionToolV.Clone() as DimensionToolV7;
						dimensionToolV2.UpdateOwnerObject(drawObject, drawObject2);
						list_4.Add(dimensionToolV);
						list_5.Add(dimensionToolV2);
					}
					else
					{
						list_5.ElementAtOrDefault(num)?.UpdateOwnerObject(drawObject, drawObject2);
					}
				}
			}
			list_3.Add(drawObject2);
		}
		bool_3 = false;
	}

	private void method_1()
	{
		List<IDrawObject> list = CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Dimension).ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		List<DimensionToolV7> allDimensionShapes = CurrentCanvas.GetAllDimensionShapes();
		Dictionary<DimensionToolV7, object> dictionary = new Dictionary<DimensionToolV7, object>();
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			IDrawObject item = drawObject.Clone();
			List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(drawObject, allDimensionShapes);
			if (!list2.IsNullOrEmpty())
			{
				foreach (DimensionToolV7 item2 in list2)
				{
					if (!dictionary.ContainsKey(item2))
					{
						dictionary.Add(item2, null);
					}
				}
			}
			list_0.Add(drawObject);
			list_2.Add(item);
		}
		if (!dictionary.IsNullOrEmpty())
		{
			list_1.AddRange(dictionary.Keys);
			dictionary = new Dictionary<DimensionToolV7, object>();
		}
		CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, list_2);
		bool_3 = true;
	}

	private void method_2()
	{
		if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			if (ucDrawingInputControlBase_0 != null)
			{
				MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
			}
			CreateGuideLine(MousePoint, MousePoint);
			if (GuideLine != null)
			{
				_ReferencePoint = GuideLine.LineParam.StartPoint;
				double_0 = LineHelper.LineAngle(GuideLine.LineParam.StartPoint, GuideLine.LineParam.EndPoint);
			}
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
			if (ucDrawingInputControlBase_0 != null)
			{
				ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, null);
			}
		}
		else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
		{
			method_13();
		}
	}

	private void method_3()
	{
		if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			if (ucDrawingInputControlBase_0 != null)
			{
				MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
			}
			CreateGuideLine(MousePoint, MousePoint);
			if (GuideLine != null)
			{
				_ReferencePoint = GuideLine.LineParam.StartPoint;
				double_0 = LineHelper.LineAngle(GuideLine.LineParam.StartPoint, GuideLine.LineParam.EndPoint);
			}
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
			if (ucDrawingInputControlBase_0 != null)
			{
				ucDrawingInputControlBase_0.OnMouseLeftButtonDown(CurrentCommandStatusExtended, MousePoint, null);
			}
		}
		else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
		{
			method_14();
		}
	}

	private void method_4()
	{
		if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
		{
			return;
		}
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
		Rotation rotation = new Rotation();
		rotation.Degree = Math.Round(double_0, 0);
		Rotation selectedObject = rotation;
		FrmInputDialog frmInputDialog = new FrmInputDialog();
		frmInputDialog.PropInputDialog.SelectedObject = selectedObject;
		FrmInputDialog frmInputDialog2 = frmInputDialog;
		frmInputDialog2.ShowDialog();
		if (frmInputDialog2.IsOkClicked)
		{
			selectedObject = (Rotation)frmInputDialog2.PropInputDialog.SelectedObject;
			UnitPoint unitPoint = UnitPoint.Empty;
			if (GuideLine != null)
			{
				unitPoint = GuideLine.LineParam.StartPoint;
			}
			DeleteGuideLine();
			CurrentCanvas.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsRotateObject).ToList().ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
			List<IDrawObject> collection = CurrentCanvas.DataModel.SelectedObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
			list_3.Clear();
			list_3.AddRange(collection);
			if (DimensionUpdateHelper.IsAnyDimensionExistOnCanvas(CurrentCanvas))
			{
				bool_4 = true;
				DimensionUpdateHelper.ApplyNewShapeAssociation = true;
				DimensionUpdateHelper.ClearOriginalCloneObjectMapping();
				DimensionUpdateHelper.MapOriginalCloneObject(CurrentCanvas.DataModel.SelectedObjects.ToList(), list_3);
			}
			method_11(list_3, selectedObject.Degree, unitPoint, bool_5: true);
			CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.BackgroundLayer, list_3);
			DimensionUpdateHelper.ReferencePoint = unitPoint;
			DimensionUpdateHelper.RotationAngle = selectedObject.Degree;
			List<IDrawObject> list = CurrentCanvas.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsRotateObject).ToList();
			list.ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
			CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			if (bool_4)
			{
				DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, CurrentCanvas.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Rotate);
			}
			DimensionUpdateHelper.ApplyNewShapeAssociation = false;
			if (bool_4)
			{
				DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, CurrentCanvas.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Delete);
			}
			foreach (IDrawObject item in CurrentCanvas.DataModel.SelectedObjects.ToList())
			{
				foreach (ICanvasLayer canvasLayer in CurrentCanvas.DataModel.CanvasLayers)
				{
					int num = canvasLayer.Objects.ToList().IndexOf(item);
					if (num != -1)
					{
						CurrentCanvas.DataModel.RemoveAt(canvasLayer, num);
					}
				}
			}
			foreach (IDrawObject item2 in list)
			{
				item2.IsRotateObject = false;
				item2.IsSelected = false;
				CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, item2);
			}
			CurrentCanvas.DataModel.RemoveSelectedObjects();
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CurrentCanvas.SetCommand(new NoneCommand());
			CurrentCanvas.DoInvalidate();
		}
		else
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
		}
	}

	private void method_5()
	{
		if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
		{
			return;
		}
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
		Rotation rotation = new Rotation();
		rotation.Degree = Math.Round(double_0, 0);
		Rotation selectedObject = rotation;
		FrmInputDialog frmInputDialog = new FrmInputDialog();
		frmInputDialog.PropInputDialog.SelectedObject = selectedObject;
		FrmInputDialog frmInputDialog2 = frmInputDialog;
		frmInputDialog2.ShowDialog();
		if (!frmInputDialog2.IsOkClicked)
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
			return;
		}
		selectedObject = (Rotation)frmInputDialog2.PropInputDialog.SelectedObject;
		double degree = selectedObject.Degree - _RotationAngle;
		_RotationAngle = selectedObject.Degree;
		for (int i = 0; i < list_3.Count; i++)
		{
			list_3[i].RotateShape(degree, _ReferencePoint);
		}
		method_13();
	}

	private void method_6()
	{
		if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
			Rotation rotation = new Rotation();
			rotation.Degree = Math.Round(double_0, 0);
			Rotation selectedObject = rotation;
			FrmInputDialog frmInputDialog = new FrmInputDialog();
			frmInputDialog.PropInputDialog.SelectedObject = selectedObject;
			FrmInputDialog frmInputDialog2 = frmInputDialog;
			frmInputDialog2.ShowDialog();
			if (!frmInputDialog2.IsOkClicked)
			{
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
				return;
			}
			selectedObject = (Rotation)frmInputDialog2.PropInputDialog.SelectedObject;
			_ = selectedObject.Degree;
			_ = _RotationAngle;
			_RotationAngle = selectedObject.Degree;
			method_14();
		}
	}

	private void method_7()
	{
		if (CurrentCanvas.DataModel.SelectedObjects.Count() == 0)
		{
			return;
		}
		if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
		{
			if (ucDrawingInputControlBase_0 != null)
			{
				MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
			}
			CurrentCanvas.DoInvalidate();
			return;
		}
		if (!bool_3 && GuideLine.LineParam.Length > 0.0)
		{
			bool_3 = true;
			CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.BackgroundLayer, list_3);
		}
		if (CurrentCanvas.CanDrawStraight)
		{
			MousePoint = WPFCommandHelper.GetAngleSnapPoints(GuideLine.LineParam.StartPoint, MousePoint);
		}
		if (CurrentCanvas.CanRotateWithInterval)
		{
			MousePoint = WPFCommandHelper.GetAngleSnapPointsAtInterval(GuideLine.LineParam.StartPoint, MousePoint, 5.0);
		}
		if (ucDrawingInputControlBase_0 != null)
		{
			MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
		}
		UpdateGuideLine(bool_3: false, MousePoint);
		double num = LineHelper.LineAngle(GuideLine.LineParam.StartPoint, GuideLine.LineParam.EndPoint);
		double num2 = num - double_0;
		double_0 = num;
		method_11(list_3, num2, GuideLine.LineParam.StartPoint, bool_5: true);
		_ReferenceLineAngle = Math.Round(num, 0);
		_RotationAngle += num2;
		ShowCommandStatus(CurrentCommandStatusExtended);
		CurrentCanvas.DoInvalidate();
	}

	private void method_8()
	{
		if (CurrentCanvas.DataModel.SelectedObjects.Count() == 0)
		{
			return;
		}
		if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
		{
			if (ucDrawingInputControlBase_0 != null)
			{
				MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
			}
			CurrentCanvas.DoInvalidate();
			return;
		}
		if (CurrentCanvas.CanDrawStraight)
		{
			MousePoint = WPFCommandHelper.GetAngleSnapPoints(GuideLine.LineParam.StartPoint, MousePoint);
		}
		if (CurrentCanvas.CanRotateWithInterval)
		{
			MousePoint = WPFCommandHelper.GetAngleSnapPointsAtInterval(GuideLine.LineParam.StartPoint, MousePoint, 5.0);
		}
		if (ucDrawingInputControlBase_0 != null)
		{
			MousePoint = ucDrawingInputControlBase_0.GetMousePoint(CurrentCommandStatusExtended, MousePoint, null);
		}
		UpdateGuideLine(bool_3: false, MousePoint);
		if (GuideLine.LineParam.Length <= 0.0)
		{
			ShowCommandStatus(CurrentCommandStatusExtended);
			CurrentCanvas.DoInvalidate();
			return;
		}
		double angle = GuideLine.LineParam.Angle;
		double num = angle - double_0;
		double_0 = angle;
		_ReferenceLineAngle = Math.Round(angle, 0);
		_RotationAngle += num;
		ShowCommandStatus(CurrentCommandStatusExtended);
		CurrentCanvas.DoInvalidate();
	}

	private void method_9(Key key_0)
	{
		if ((key_0 == Key.Return || key_0 == Key.Return) && ucDrawingInputControlBase_0 != null)
		{
			ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, null, Key.Return);
			if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
			{
				method_7();
				method_2();
			}
			else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && ucDrawingInputControlBase_0.CanStartOnKeyDown())
			{
				UnitPoint mousePoint = MousePoint;
				method_2();
				MousePoint = mousePoint;
				method_7();
			}
		}
	}

	private void method_10(Key key_0)
	{
		if ((key_0 == Key.Return || key_0 == Key.Return) && ucDrawingInputControlBase_0 != null)
		{
			ucDrawingInputControlBase_0.OnKeyDown(CurrentCommandStatusExtended, MousePoint, null, Key.Return);
			if (ucDrawingInputControlBase_0.CanCompleteOnKeyDown())
			{
				method_8();
				method_3();
			}
			else if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1 && ucDrawingInputControlBase_0.CanStartOnKeyDown())
			{
				UnitPoint mousePoint = MousePoint;
				method_3();
				MousePoint = mousePoint;
				method_8();
			}
		}
	}

	private void method_11(List<IDrawObject> list_6, double double_3, UnitPoint unitPoint_2, bool bool_5)
	{
		for (int i = 0; i < list_6.Count; i++)
		{
			IDrawObject drawObject = list_6[i];
			drawObject.RotateShape(double_3, unitPoint_2);
			drawObject.IsRotateObject = bool_5;
		}
	}

	private void method_12(List<IDrawObject> list_6, double double_3, UnitPoint unitPoint_2, bool bool_5)
	{
		for (int i = 0; i < list_6.Count; i++)
		{
			IDrawObject drawObject = list_6[i];
			drawObject.RotateShape(double_3, unitPoint_2);
			drawObject.IsRotateObject = bool_5;
		}
	}

	private void method_13()
	{
		ucDrawingInputControlBase_0 = null;
		DeleteGuideLine();
		list_3.ForEach(CurrentCanvas.DataModel.BackgroundLayer.DeleteObject);
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			if (drawObject.ObjectType == CommonEnums.eShape.Image)
			{
				int index = CurrentCanvas.DataModel.ImageLayer.Objects.ToList().IndexOf(drawObject);
				CurrentCanvas.DataModel.RemoveAt(CurrentCanvas.DataModel.ImageLayer, index);
				continue;
			}
			foreach (ICanvasLayer canvasLayer in CurrentCanvas.DataModel.CanvasLayers)
			{
				int num = canvasLayer.Objects.ToList().IndexOf(drawObject);
				if (num != -1)
				{
					CurrentCanvas.DataModel.RemoveAt(canvasLayer, num);
				}
			}
		}
		if (!list_4.IsNullOrEmpty())
		{
			for (int j = 0; j < list_4.Count; j++)
			{
				CurrentCanvas.DataModel.DeleteObject(CurrentCanvas.DataModel.DimensionLayer, list_4[j]);
			}
		}
		if (!list_5.IsNullOrEmpty())
		{
			for (int k = 0; k < list_5.Count; k++)
			{
				DimensionToolV7 dimensionToolV = list_5[k];
				dimensionToolV.RotateDimension(_RotationAngle, _ReferencePoint);
				CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.DimensionLayer, dimensionToolV);
			}
		}
		for (int l = 0; l < list_3.Count; l++)
		{
			IDrawObject drawObject2 = list_3[l];
			drawObject2.IsRotateObject = false;
			drawObject2.IsSelected = false;
			if (drawObject2.ObjectType == CommonEnums.eShape.Image)
			{
				CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ImageLayer, drawObject2);
			}
			else
			{
				CurrentCanvas.DataModel.AddObject(CurrentCanvas.DataModel.ActiveLayer, drawObject2);
			}
		}
		CurrentCanvas.DataModel.RemoveSelectedObjects();
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		CurrentCanvas.SetCommand(new NoneCommand());
		CurrentCanvas.DoInvalidate();
	}

	private void method_14()
	{
		ucDrawingInputControlBase_0 = null;
		DeleteGuideLine();
		CurrentCanvas.DataModel.ClearTemporaryLayer();
		foreach (IDrawObject item in list_0)
		{
			item.IsRotateObject = false;
			item.RotateShape(_RotationAngle, _ReferencePoint);
			item.UpdateInRTree();
		}
		foreach (DimensionToolV7 item2 in list_1)
		{
			item2.RotateDimension(_RotationAngle, _ReferencePoint);
			item2.UpdateInRTree();
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCAD(_RotationAngle, _ReferencePoint, list_0));
		CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionV7(_RotationAngle, _ReferencePoint, list_1));
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		CurrentCanvas.DataModel.RemoveSelectedObjects();
		CurrentCanvas.DataModel.UpdateRTree();
		CurrentCanvas.SetCommand(new NoneCommand());
		CurrentCanvas.DoInvalidate();
		list_0 = new List<IDrawObject>();
		list_1 = new List<DimensionToolV7>();
	}

	private void method_15()
	{
		DeleteGuideLine();
		ucDrawingInputControlBase_0 = null;
		CurrentCanvas.DataModel.ClearTemporaryLayer();
		CurrentCanvas.DataModel.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
		{
			idrawObject_0.IsRotateObject = false;
		});
		list_0 = new List<IDrawObject>();
		list_1 = new List<DimensionToolV7>();
		list_2 = new List<IDrawObject>();
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsRotateObject;
	}

	[CompilerGenerated]
	private static IDrawObject smethod_1(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Clone();
	}

	[CompilerGenerated]
	private static bool smethod_2(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsRotateObject;
	}

	[CompilerGenerated]
	private static void smethod_3(IDrawObject idrawObject_0)
	{
		idrawObject_0.IsRotateObject = false;
	}
}
