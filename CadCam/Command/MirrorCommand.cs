using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class MirrorCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2071
	{
		public WPFCamCanvas camCanvas;

		public List<int> list_0;

		public CommonEnums.eFlipType eFlipType_0;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			bool bool_;
			if ((bool_ = !list_0.Contains(camshapeTool_0.CommoncutGroupId)) && camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !CutEdgeNotCutEdgeHelper.smethod_3(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
			{
				list_0.Add(camshapeTool_0.CommoncutGroupId);
			}
			if (!camCanvas.ToolPath.MirrorLeadPoints(camshapeTool_0, eFlipType_0, camCanvas, DimensionUpdateHelper.AxisForFlip, bool_))
			{
				camCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_0);
			}
		}
	}

	private EventHandler eventHandler_0;

	private CommonEnums.eFlipType eFlipType_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, string> func_1;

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
			method_0(eFlipType_0);
			CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
		}
	}

	public override bool CanExecute()
	{
		if (CurrentCanvas == null)
		{
			return false;
		}
		if (CurrentCanvas.DataModel.SelectedCount == 0 && WPFManualNesting.CurrentShape == null && CurrentCanvas.MCommandHelper.CopyOfCAMShapes.Count == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(new NoneCommand());
			return false;
		}
		if (CommonCutLeadPatternSelectionHelper.IsPatternExist(CurrentCanvas, bool_0: true, bool_1: true, bool_2: true))
		{
			return false;
		}
		return true;
	}

	public MirrorCommand(CommonEnums.eFlipType eFlipType_1)
	{
		eFlipType_0 = eFlipType_1;
	}

	private void method_0(CommonEnums.eFlipType eFlipType_1)
	{
		if (CurrentCanvas is WPFCamCanvas)
		{
			if (CurrentCanvas.CurrentCommand is ManualNestingCommand)
			{
				method_2(eFlipType_1);
			}
			else if (CurrentCanvas.CurrentCommand is MoveCommand)
			{
				switch ((CurrentCanvas.CurrentCommand as MoveCommand).ParentCommandType)
				{
				case CommonEnums.eCommandType.ManualNesting:
					method_2(eFlipType_1);
					break;
				case CommonEnums.eCommandType.Move:
					method_4(eFlipType_1);
					method_6(eFlipType_1);
					break;
				default:
					method_6(eFlipType_1);
					break;
				case CommonEnums.eCommandType.Copy:
					method_4(eFlipType_1);
					break;
				case CommonEnums.eCommandType.GroupObjects:
				case CommonEnums.eCommandType.ConnectObjects:
					method_5(eFlipType_1);
					break;
				}
			}
			else if (CurrentCanvas.CurrentCommand is CopyAsArrayCommand)
			{
				method_6(eFlipType_1);
				List<CAMShapeTool> ienumerable_ = CurrentCanvas.DataModel.TemporaryLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool).Cast<CAMShapeTool>().ToList();
				method_7(ienumerable_, eFlipType_1);
			}
			else
			{
				method_6(eFlipType_1);
			}
			CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry.ForceUpdateGeometry();
			CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.method_0();
		}
		else
		{
			List<IDrawObject> list_ = CurrentCanvas.DataModel.SelectedObjects.ToList();
			WPFCommandHelper.HandleFlipForCAD(list_, eFlipType_1);
			CurrentCanvas.DataModel.SetUndoRedoMirrorShapes(CurrentCanvas.DataModel.SelectedObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Id), eFlipType_1);
		}
		CurrentCanvas.DoInvalidate();
		if (CurrentCanvas is WPFCamCanvas)
		{
			LeadHelper.smethod_5();
		}
	}

	private void method_1(CommonEnums.eFlipType eFlipType_1)
	{
		switch (CurrentCanvas.CommandType)
		{
		case CommonEnums.eCommandType.Copy:
			method_4(eFlipType_1);
			break;
		case CommonEnums.eCommandType.ManualNesting:
			method_2(eFlipType_1);
			break;
		default:
			method_6(eFlipType_1);
			break;
		case CommonEnums.eCommandType.GroupObjects:
			method_5(eFlipType_1);
			break;
		}
		CurrentCanvas.DoInvalidate();
	}

	private void method_2(CommonEnums.eFlipType eFlipType_1)
	{
		method_3(eFlipType_1);
	}

	private void method_3(CommonEnums.eFlipType eFlipType_1)
	{
		if (WPFManualNesting.CurrentShape == null)
		{
			method_6(eFlipType_1);
			return;
		}
		WPFCommandHelper.MoveExceptOuter(WPFManualNesting.CurrentShapeShadow, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
		WPFCommandHelper.MoveExceptOuter(WPFManualNesting.CurrentShape, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
		method_7(new List<CAMShapeTool> { WPFManualNesting.CurrentShape }, eFlipType_1);
		method_7(new List<CAMShapeTool> { WPFManualNesting.CurrentShapeShadow }, eFlipType_1);
		UnitPoint offSet = WPFManualNesting.CurrentShapeShadow.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(WPFManualNesting.CurrentShapeOffsetted.BoundingBox);
		WPFManualNesting.CurrentShapeOffsetted.Move(offSet);
		WPFManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
	}

	private void method_4(CommonEnums.eFlipType eFlipType_1)
	{
		CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
		});
		CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
		});
		method_7(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, eFlipType_1);
		method_7(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes, eFlipType_1);
	}

	private void method_5(CommonEnums.eFlipType eFlipType_1)
	{
		CurrentCanvas.MCommandHelper.CopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
		});
		CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
		});
		method_7(CurrentCanvas.MCommandHelper.CopyOfCAMShapes, eFlipType_1);
		method_7(CurrentCanvas.MCommandHelper.OriginalCAMShapes, eFlipType_1);
		method_7(CurrentCanvas.MCommandHelper.ShadowCopyOfCAMShapes, eFlipType_1);
	}

	private void method_6(CommonEnums.eFlipType eFlipType_1)
	{
		WPFCamCanvas camCanvas = CurrentCanvas as WPFCamCanvas;
		List<CAMShapeTool> list = CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
		method_7(list, eFlipType_1);
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		List<int> list_0 = new List<int>();
		LeadHelper.smethod_112(bool_2: false);
		LeadHelper.smethod_4(bool_2: false, bool_3: true);
		LeadHelper.InitializeLeadValidationParameters(camCanvas);
		list.ForEach((CAMShapeTool camshapeTool_0) =>
		{
			bool flag;
			if ((flag = !list_0.Contains(camshapeTool_0.CommoncutGroupId)) && camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !CutEdgeNotCutEdgeHelper.smethod_3(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
			{
				list_0.Add(camshapeTool_0.CommoncutGroupId);
			}
			if (!camCanvas.ToolPath.MirrorLeadPoints(camshapeTool_0, eFlipType_1, camCanvas, DimensionUpdateHelper.AxisForFlip, flag))
			{
				camCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_0);
			}
		});
		DimensionUpdateHelper.FlipType = eFlipType_1;
		DimensionUpdateHelper.UpdateDimensions(CurrentCanvas, CurrentCanvas.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Mirror);
		LoopHelper.RemoveIntersectingLoops(camCanvas, list);
		CurrentCanvas.DataModel.SetUndoRedoMirrorShapes(from camshapeTool_0 in CurrentCanvas.DataModel.SelectedObjects.OfType<CAMShapeTool>()
			select camshapeTool_0.UniqueID, eFlipType_1);
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private void method_7(IEnumerable<CAMShapeTool> ienumerable_0, CommonEnums.eFlipType eFlipType_1)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (CAMShapeTool item in ienumerable_0)
		{
			list.Add(item);
			item.UpdateMeasurementsAndLocation();
			if (item.OffsettedPart != null)
			{
				list.Add(item.OffsettedPart);
				item.OffsettedPart.UpdateMeasurementsAndLocation();
			}
		}
		CurrentCanvas.MCommandHelper.HandleFlipForCAMWithoutIntersection(list, eFlipType_1);
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.ClosedShape:
				((CloseShapeTool)drawObject).UpdateMeasurementsAndLocation();
				break;
			case CommonEnums.eShape.CAMShape:
			{
				CAMShapeTool cAMShapeTool = (CAMShapeTool)drawObject;
				cAMShapeTool.UpdateMeasurementsAndLocation();
				cAMShapeTool.ResetDrawingGeometry();
				drawObject.UpdateInRTree();
				break;
			}
			}
		}
		CurrentCanvas.DataModel.UpdateRTree();
	}

	private void method_8(IEnumerable<CloseShapeTool> ienumerable_0, CommonEnums.eFlipType eFlipType_1)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (CloseShapeTool item in ienumerable_0)
		{
			list.Add(item);
			item.UpdateMeasurementsAndLocation();
		}
		CurrentCanvas.MCommandHelper.HandleFlipForCAMWithoutIntersection(list, eFlipType_1);
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			((CloseShapeTool)drawObject).UpdateMeasurementsAndLocation();
		}
	}

	[CompilerGenerated]
	private static bool smethod_0(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is CAMShapeTool;
	}

	[CompilerGenerated]
	private static string smethod_1(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Id;
	}

	[CompilerGenerated]
	private void method_9(CAMShapeTool camshapeTool_0)
	{
		WPFCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
	}

	[CompilerGenerated]
	private void method_10(CAMShapeTool camshapeTool_0)
	{
		WPFCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
	}

	[CompilerGenerated]
	private void method_11(CAMShapeTool camshapeTool_0)
	{
		WPFCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset);
	}

	[CompilerGenerated]
	private void method_12(CAMShapeTool camshapeTool_0)
	{
		WPFCommandHelper.MoveExceptOuter(camshapeTool_0, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
	}

	[CompilerGenerated]
	private static string smethod_2(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.UniqueID;
	}
}
