using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command;

public class MirrorCadCommand : BaseCommand
{
	private List<IDrawObject> list_0 = new List<IDrawObject>();

	private List<IDrawObject> list_1 = new List<IDrawObject>();

	private bool previewAdded;

	private bool bool_4;

	private CommonEnums.eFlipType eFlipType_0;

	internal Func<MessageBoxResult> ConfirmKeepOriginal { get; init; } = () =>
		Common.ShowMessage(CommonFunction.GetUIMessage("DO_YOU_WANT_TO_KEEP_ORIGINAL_SHAPES"),
			CommonFunction.GetUIMessage("MIRROR"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

	public MirrorCadCommand(CommonEnums.eFlipType eFlipType_1)
	{
		eFlipType_0 = eFlipType_1;
		CaptureSnapPoint = true;
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
			method_0();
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
				method_2();
				break;
			case CommandEnums.CommandSenderType.MouseUp:
			case CommandEnums.CommandSenderType.MouseDownRight:
				break;
			}
		}
	}

	public override void Cancel()
	{
		DeleteGuideLine();
		CurrentCanvas.DataModel.ClearTemporaryLayer();
		list_0 = new List<IDrawObject>();
		list_1 = new List<IDrawObject>();
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string statusBarMessage = CurrentCanvas.GetStatusBarMessage("MIRRORCAD");
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.OperationFailed:
			string_ = CurrentCanvas.GetStatusBarMessage("OPERATION_FAILED");
			break;
		case CommandEnums.CommandStatusExtended.Step1:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_MIRROR_LINE_FIRST_POINT");
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_MIRROR_LINE_SECOND_POINT");
			break;
		}
		CurrentCanvas.SetStatusBarMessage(statusBarMessage, string_);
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

	private void method_0()
	{
		List<IDrawObject> list = CurrentCanvas.DataModel.GetSelectedObjects(CommonEnums.eShape.Image, CommonEnums.eShape.Dimension).ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		previewAdded = false;
		foreach (IDrawObject item in list)
		{
			list_0.Add(item);
			list_1.Add(item.Clone());
		}
		List<IDrawObject> list_ = list_1.Where((IDrawObject idrawObject_0) => string.IsNullOrEmpty(idrawObject_0.MarkingGroupId)).ToList();
		CanvasCommandHelper.HandleFlipForCAD(list_, eFlipType_0);
		method_1();
		bool_4 = DimensionUpdateHelper.IsAnyDimensionExistOnCanvas(CurrentCanvas);
		if (bool_4)
		{
			DimensionUpdateHelper.AxisForFlip = -1.0;
			DimensionUpdateHelper.FlipType = eFlipType_0;
			DimensionUpdateHelper.ClearOriginalCloneObjectMapping();
			DimensionUpdateHelper.MapOriginalCloneObject(list_0, list_1);
		}
		list.Clear();
		list = new List<IDrawObject>();
	}

	private void method_1()
	{
		IEnumerable<IGrouping<string, IDrawObject>> enumerable = from idrawObject_0 in list_1
			where !string.IsNullOrEmpty(idrawObject_0.MarkingGroupId)
			group idrawObject_0 by idrawObject_0.MarkingGroupId;
		if (enumerable.IsNullOrEmpty())
		{
			return;
		}
		RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_1);
		foreach (IGrouping<string, IDrawObject> item in enumerable)
		{
			List<IDrawObject> list = item.ToList();
			if (!list.IsNullOrEmpty())
			{
				List<IDrawObject> list_ = list.CloneWithSameId();
				CanvasCommandHelper.HandleFlipForCAD(list_, eFlipType_0, boundingRectangle);
				RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list);
				UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
				CanvasCommandHelper.HandleFlipForCADV2(list, unitPoint);
				RectangleF boundingRectangle3 = RectangleHelper.GetBoundingRectangle(list_);
				UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle3);
				UnitPoint unitPoint_0 = unitPoint2 - unitPoint;
				list.ForEach((IDrawObject idrawObject_0) =>
				{
					idrawObject_0.Move(unitPoint_0);
				});
			}
		}
	}

	private void method_2()
	{
		if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
		{
			CurrentCanvas.DoInvalidate();
		}
		else if (!CurrentCanvas.DataModel.SelectedObjects.IsNullOrEmpty())
		{
			if (UpdateMirrorAxis() && !previewAdded)
			{
				previewAdded = true;
				CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.TemporaryLayer, list_1);
			}
			CurrentCanvas.DoInvalidate();
		}
	}

	private bool UpdateMirrorAxis()
	{
		var origin = GuideLine.LineParam.StartPoint;
		var end = CurrentCanvas.CanDrawStraight
			? CanvasCommandHelper.GetAngleSnapPoints(origin, MousePoint)
			: MousePoint;
		if (end.IsNullOrEmpty())
			return false;
		UpdateGuideLine(bool_3: false, end);
		if (GuideLine.LineParam.Length == 0.0)
			return false;
		DimensionUpdateHelper.ReferencePoint = origin;
		DimensionUpdateHelper.RotationAngle = 2.0 * GuideLine.LineParam.Angle;
		return true;
	}

	private void method_3()
	{
		if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			if (MousePoint.IsNullOrEmpty() || list_0.Count == 0)
				return;
			RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
			double num = MousePoint.Y - boundingRectangle.Bottom;
			double double_ = boundingRectangle.Height + num * 2.0;
			UnitPoint unitPoint = new UnitPoint(0.0, double_);
			foreach (IDrawObject item in list_1)
			{
				item.Move(unitPoint);
			}
			CreateGuideLine(MousePoint);
			DimensionUpdateHelper.OffsetPoint = unitPoint;
			DimensionUpdateHelper.RotationAngle = 0.0;
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
		}
		else
		{
			if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2 || !UpdateMirrorAxis())
			{
				return;
			}
			method_4(list_1, DimensionUpdateHelper.RotationAngle, GuideLine.LineParam.StartPoint, bool_5: true);
			DeleteGuideLine();
			CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			if (bool_4)
			{
				DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, list_0, CommonEnums.eCommandType.Mirror);
			}
			MessageBoxResult dialogResult = ConfirmKeepOriginal();
			if (dialogResult == MessageBoxResult.No)
			{
				if (bool_4)
				{
					DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, list_0, CommonEnums.eCommandType.Delete);
				}
				CurrentCanvas.DataModel.DeleteSelectedObjects();
			}
			foreach (IDrawObject item2 in list_1)
			{
				item2.IsMirrorObject = false;
				item2.IsMirrorObjectOriginal = false;
				item2.IsSelected = false;
			}
			CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list_1);
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CurrentCanvas.DataModel.ClearTemporaryLayer();
			CurrentCanvas.DataModel.RemoveSelectedObjects();
			CurrentCanvas.SetCommand(new NoneCommand());
			CurrentCanvas.DoInvalidate();
			list_0 = new List<IDrawObject>();
			list_1 = new List<IDrawObject>();
		}
	}

	private void method_4(List<IDrawObject> list_2, double double_1, UnitPoint unitPoint_1, bool bool_5)
	{
		foreach (IDrawObject item in list_2)
		{
			item.RotateShape(double_1, unitPoint_1);
			item.IsMirrorObject = bool_5;
		}
	}

}
