using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;

namespace SteelsCAM.CadCam.Command;

public class ModifyLeadOnCanvasCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2072
	{
		public WPFCamCanvas camCanvas;

		public ModifyLeadOnCanvasCommand modifyLeadOnCanvasCommand_0;

		public void method_0()
		{
			camCanvas.ToolPath[modifyLeadOnCanvasCommand_0.mSelectedLeadPoint.LeadPointIndex] = modifyLeadOnCanvasCommand_0.mSelectedLeadPoint.LeadPoint;
		}
	}

	[CompilerGenerated]
	private sealed class Class2073
	{
		public int int_0;

		public AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0;

		public ToolPath toolPath_0;

		public void method_0()
		{
			toolPath_0[int_0] = autoOrderedCommonCutCloseShapeLeadPoint_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2074
	{
		public WPFCamCanvas camCanvas;

		public LeadPoint leadPoint_0;

		public LeadPoint leadPoint_1;

		public int int_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != leadPoint_1.CamShape.UniqueID;
		}

		public void method_1()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_2()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_3()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_4()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public bool method_5(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != leadPoint_1.CamShape.UniqueID;
		}

		public void method_6()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_7()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_8()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_9()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public bool method_10(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != leadPoint_1.CamShape.UniqueID;
		}

		public void method_11()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_12()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_13()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_14()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public bool method_15(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != leadPoint_1.CamShape.UniqueID;
		}

		public void method_16()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_17()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_18()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_19()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public bool method_20(CAMShapeTool camshapeTool_0)
		{
			if (camshapeTool_0.UniqueID != leadPoint_1.CamShape.UniqueID)
			{
				return camshapeTool_0.CommoncutGroupId != leadPoint_1.CamShape.CommoncutGroupId;
			}
			return false;
		}

		public void method_21()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_22()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_23()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_24()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public bool method_25(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != leadPoint_1.CamShape.UniqueID;
		}

		public void method_26()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_27()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}

		public void method_28()
		{
			camCanvas.ToolPath[int_0] = leadPoint_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2075
	{
		public WPFCamCanvas camCanvas;

		public SelectedLeadPoint selectedLeadPoint_0;

		public bool method_0(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID;
		}

		public void method_1()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_2()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_3()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_4()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_5()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public bool method_6(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID;
		}

		public void method_7()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_8()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_9()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public bool method_10(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID;
		}

		public void method_11()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_12()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_13()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public bool method_14(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID;
		}

		public void method_15()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_16()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_17()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public bool method_18(CAMShapeTool camshapeTool_0)
		{
			if (camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID)
			{
				return camshapeTool_0.CommoncutGroupId != selectedLeadPoint_0.LeadPoint.CamShape.CommoncutGroupId;
			}
			return false;
		}

		public void method_19()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_20()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_21()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public bool method_22(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID;
		}

		public void method_23()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_24()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_25()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public bool method_26(CAMShapeTool camshapeTool_0)
		{
			return camshapeTool_0.UniqueID != selectedLeadPoint_0.LeadPoint.CamShape.UniqueID;
		}

		public void method_27()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_28()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}

		public void method_29()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}
	}

	[CompilerGenerated]
	private sealed class Class2076
	{
		public WPFCamCanvas camCanvas;

		public SelectedLeadPoint selectedLeadPoint_0;

		public void method_0()
		{
			camCanvas.ToolPath[selectedLeadPoint_0.LeadPointIndex] = selectedLeadPoint_0.OriginalLeadPoint;
		}
	}

	[CompilerGenerated]
	private sealed class Class2077
	{
		public int int_0;

		public AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0;

		public ToolPath toolPath_0;

		public void method_0()
		{
			toolPath_0[int_0] = autoOrderedCommonCutCloseShapeLeadPoint_0;
		}
	}

	private LeadPoint leadPoint_0;

	private LeadPoint leadPoint_1;

	private int int_0 = -1;

	private LeadPoint leadPoint_2;

	private LeadPoint leadPoint_3;

	private int int_1 = -1;

	private bool bool_3 = true;

	[CompilerGenerated]
	private UnitPoint unitPoint_1;

	[CompilerGenerated]
	private IDrawObject idrawObject_0;

	[CompilerGenerated]
	private SelectedLeadPoint selectedLeadPoint_0;

	[CompilerGenerated]
	private CommonEnums.ApplyOperationMode applyOperationMode_0;

	[CompilerGenerated]
	private static Func<AutoOrderedCommonCutCloseShapeLeadPoint, bool> func_0;

	[CompilerGenerated]
	private static Func<AutoOrderedCommonCutCloseShapeLeadPoint, int> func_1;

	[CompilerGenerated]
	private static Func<IGrouping<int, AutoOrderedCommonCutCloseShapeLeadPoint>, List<AutoOrderedCommonCutCloseShapeLeadPoint>> func_2;

	[CompilerGenerated]
	private static Func<AutoOrderedCommonCutCloseShapeLeadPoint, bool> func_3;

	[CompilerGenerated]
	private static Func<AutoOrderedCommonCutCloseShapeLeadPoint, int> func_4;

	[CompilerGenerated]
	private static Func<IGrouping<int, AutoOrderedCommonCutCloseShapeLeadPoint>, List<AutoOrderedCommonCutCloseShapeLeadPoint>> func_5;

	private UnitPoint LastMousePoint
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

	private IDrawObject SelectedLeadObject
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

	private SelectedLeadPoint mSelectedLeadPoint
	{
		[CompilerGenerated]
		get
		{
			return selectedLeadPoint_0;
		}
		[CompilerGenerated]
		set
		{
			selectedLeadPoint_0 = value;
		}
	}

	private CommonEnums.ApplyOperationMode mApplyOperationMode
	{
		[CompilerGenerated]
		get
		{
			return applyOperationMode_0;
		}
		[CompilerGenerated]
		set
		{
			applyOperationMode_0 = value;
		}
	}

	public ModifyLeadOnCanvasCommand()
	{
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
	}

	public ModifyLeadOnCanvasCommand(CommonEnums.ApplyOperationMode applyOperationMode_1)
	{
		mApplyOperationMode = applyOperationMode_1;
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			MousePoint = mousePoint;
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseDown:
				method_9();
				break;
			case CommandEnums.CommandSenderType.MouseMove:
				method_10();
				break;
			}
			CurrentCanvas.DoInvalidate();
		}
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			MousePoint = mousePoint;
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseDown:
				method_9();
				break;
			case CommandEnums.CommandSenderType.MouseMove:
				method_10();
				break;
			}
			CurrentCanvas.DoInvalidate();
		}
	}

	public override void Cancel()
	{
		method_21(CurrentCanvas as WPFCamCanvas, mSelectedLeadPoint, bool_4: true);
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string empty = string.Empty;
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.Step1:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD");
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_APPLICATION_ON_THE_WINDOW");
			break;
		}
		CurrentCanvas.SetStatusBarMessage(empty, string_);
	}

	private void method_0(LeadPoint leadPoint_4)
	{
		leadPoint_1 = leadPoint_4.Clone() as LeadPoint;
	}

	private bool method_1(CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_4, bool bool_4, bool bool_5, WPFCamCanvas wpfcamCanvas_0 = null)
	{
		if (!(leadPoint_4 is LastCutCloseShapeLeadPoint) && !(leadPoint_4 is LastCutEdgeLeadPoint))
		{
			_ = Configuration.GetConfiguration().DefaultLeadSettings;
			bool flag = leadPoint_4.LeadOutLength > 0.0;
			bool flag2 = leadPoint_4.LeadInLength > 0.0;
			bool flag3 = leadPoint_4.LeadOutLength > 0.0;
			bool flag4 = leadPoint_4.LeadInLength > 0.0;
			bool flag5;
			if (bool_4)
			{
				double double_ = ShapeHelper.smethod_86(leadPoint_4.LeadInObject);
				if (double_.EqualsInPrecision4(-1.0) || double_.EqualsInPrecision4(0.0))
				{
					flag2 = false;
				}
				if (flag2 && !bool_5)
				{
					if (!(flag5 = method_2(closeShapeTool_0, leadPoint_4.LeadInPoint, leadPoint_4.IsOuterLead)))
					{
						return false;
					}
				}
				else
				{
					flag5 = true;
				}
				double double_2 = ShapeHelper.smethod_86(leadPoint_4.LeadOutObject);
				if (double_2.EqualsInPrecision4(-1.0) || double_2.EqualsInPrecision4(0.0))
				{
					flag = false;
				}
				if (flag5 && flag && bool_5 && !(flag5 = method_2(closeShapeTool_0, leadPoint_4.LeadOutPoint, leadPoint_4.IsOuterLead)))
				{
					return false;
				}
			}
			else
			{
				bool flag6 = !(leadPoint_4 is BevelCloseShapeLeadPoint) && !(leadPoint_4 is BevelLeadPoint) && leadPoint_4.DrawObjects.First().BevelOperationMode == CommonEnums.BevelOperationMode.Bevel;
				double double_3 = ShapeHelper.smethod_86(leadPoint_4.LeadInObject);
				if (double_3.EqualsInPrecision4(-1.0) || double_3.EqualsInPrecision4(0.0))
				{
					flag4 = false;
				}
				if (flag4 && !flag6 && !bool_5)
				{
					if (!(flag5 = method_2(closeShapeTool_0, leadPoint_4.LeadInPoint, leadPoint_4.IsOuterLead)))
					{
						return false;
					}
				}
				else
				{
					flag5 = true;
				}
				double double_4 = ShapeHelper.smethod_86(leadPoint_4.LeadOutObject);
				if (double_4.EqualsInPrecision4(-1.0) || double_4.EqualsInPrecision4(0.0))
				{
					flag3 = false;
				}
				if (flag5 && flag3 && bool_5 && !(flag5 = method_2(closeShapeTool_0, leadPoint_4.LeadOutPoint, leadPoint_4.IsOuterLead)))
				{
					return false;
				}
				CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = ((!bool_5) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly);
				flag5 = LeadHelper.CheckLeadPointInsideCanvasForModifyLead(leadPoint_4, checkLeadPointValidation_);
			}
			return flag5;
		}
		return true;
	}

	private bool method_2(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_2, bool bool_4)
	{
		return true;
	}

	private bool method_3()
	{
		if (!(CurrentCanvas is WPFCamCanvas wPFCamCanvas))
		{
			return false;
		}
		if (method_5(wPFCamCanvas, wPFCamCanvas.ToolPath))
		{
			return true;
		}
		return false;
	}

	private bool method_4(ToolPath toolPath_0)
	{
		if (toolPath_0.Count < 2)
		{
			return false;
		}
		return true;
	}

	private bool method_5(WPFCamCanvas wpfcamCanvas_0, ToolPath toolPath_0)
	{
		if (!method_4(toolPath_0))
		{
			return false;
		}
		foreach (LeadPoint item in toolPath_0)
		{
			if (item.LeadInObject == null || item.LeadOutObject == null || item is AutoOrderedCommonCutCloseShapeLeadPoint)
			{
				continue;
			}
			if (item is BevelCloseShapeLeadPoint)
			{
				if (method_7(wpfcamCanvas_0, toolPath_0, item as BevelCloseShapeLeadPoint))
				{
					return true;
				}
			}
			else if (method_6(wpfcamCanvas_0, toolPath_0, item))
			{
				return true;
			}
		}
		return false;
	}

	private bool method_6(WPFCamCanvas wpfcamCanvas_0, ToolPath toolPath_0, LeadPoint leadPoint_4)
	{
		if (leadPoint_4.LeadInObject.PointInObject(wpfcamCanvas_0, MousePoint))
		{
			leadPoint_0 = leadPoint_4.Clone() as LeadPoint;
			SelectedLeadObject = leadPoint_0.LeadInObject;
			bool_3 = false;
			int_0 = toolPath_0.IndexOf(leadPoint_4);
			leadPoint_0.IsModified = true;
			method_0(leadPoint_4);
			return true;
		}
		if (leadPoint_4.LeadOutObject.PointInObject(wpfcamCanvas_0, MousePoint))
		{
			_ = leadPoint_4.OriginalDrawObject;
			leadPoint_0 = leadPoint_4.Clone() as LeadPoint;
			SelectedLeadObject = leadPoint_0.LeadOutObject;
			bool_3 = true;
			int_0 = toolPath_0.IndexOf(leadPoint_4);
			leadPoint_0.IsModified = true;
			method_0(leadPoint_4);
			return true;
		}
		return false;
	}

	private bool method_7(WPFCamCanvas wpfcamCanvas_0, ToolPath toolPath_0, BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0)
	{
		int num = 0;
		BevelLeadPoint bevelLeadPoint;
		while (true)
		{
			if (num < bevelCloseShapeLeadPoint_0.BevelLeadPoints.Count)
			{
				bool flag = false;
				bevelLeadPoint = bevelCloseShapeLeadPoint_0.BevelLeadPoints[num];
				leadPoint_0 = bevelCloseShapeLeadPoint_0.Clone() as LeadPoint;
				BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint_0 as BevelCloseShapeLeadPoint;
				if (bevelLeadPoint.LeadInObject.PointInObject(wpfcamCanvas_0, MousePoint))
				{
					SelectedLeadObject = bevelCloseShapeLeadPoint.BevelLeadPoints[num].LeadInObject;
					leadPoint_2 = bevelCloseShapeLeadPoint.BevelLeadPoints[num];
					bool_3 = false;
					flag = true;
				}
				if (bevelLeadPoint.LeadOutObject.PointInObject(wpfcamCanvas_0, MousePoint))
				{
					if (bevelLeadPoint.OriginalDrawObject != null && !(bevelLeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape)
					{
						return false;
					}
					SelectedLeadObject = bevelCloseShapeLeadPoint.BevelLeadPoints[num].LeadOutObject;
					leadPoint_2 = bevelCloseShapeLeadPoint.BevelLeadPoints[num];
					bool_3 = true;
					flag = true;
				}
				if (flag)
				{
					break;
				}
				num++;
				continue;
			}
			return false;
		}
		int_1 = num;
		method_8(bevelLeadPoint);
		int_0 = toolPath_0.IndexOf(bevelCloseShapeLeadPoint_0);
		leadPoint_0.IsModified = true;
		method_0(bevelCloseShapeLeadPoint_0);
		return true;
	}

	private void method_8(BevelLeadPoint bevelLeadPoint_0)
	{
		leadPoint_3 = bevelLeadPoint_0.Clone() as BevelLeadPoint;
	}

	private void method_9()
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		switch (CurrentOperationStatus)
		{
		case CommandEnums.CommandStatus.ModifyLeadCommandStartSelection:
			mSelectedLeadPoint = LeadSelectionHelper.GetLeadPoint(wPFCamCanvas, MousePoint);
			if (mSelectedLeadPoint != null && method_23(mSelectedLeadPoint.OriginalLeadPoint) && (!(mSelectedLeadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint) || !mSelectedLeadPoint.IsLeadOutSelected || !ShapeHelper.smethod_86(mSelectedLeadPoint.OriginalChildLeadPoint.LeadOutObject).EqualsInPrecision4(0.0)))
			{
				CurrentOperationStatus = CommandEnums.CommandStatus.ModifyLeadCommandStartEdit;
			}
			break;
		case CommandEnums.CommandStatus.ModifyLeadCommandStartEdit:
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
			mApplyOperationMode = LeadSelectionHelper.ShowSelectOperationDialog(mApplyOperationMode);
			if (CurrentCanvas.CurrentCommand is ModifyLeadParentCommand)
			{
				(CurrentCanvas.CurrentCommand as ModifyLeadParentCommand).SetOperationMode(mApplyOperationMode);
			}
			if (mApplyOperationMode == CommonEnums.ApplyOperationMode.Cancel)
			{
				method_21(wPFCamCanvas, mSelectedLeadPoint, bool_4: true);
				break;
			}
			LeadHelper.SetLeadValidationParameters();
			wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			switch (mApplyOperationMode)
			{
			case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
				method_20(wPFCamCanvas, mSelectedLeadPoint);
				break;
			case CommonEnums.ApplyOperationMode.SamePositionParts:
				if (method_20(wPFCamCanvas, mSelectedLeadPoint))
				{
					bool flag2 = false;
					if (mSelectedLeadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
					{
						flag2 = (mSelectedLeadPoint.OriginalLeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
					}
					if (!flag2)
					{
						method_14(wPFCamCanvas, mSelectedLeadPoint, bool_4: true);
					}
					else
					{
						method_15(wPFCamCanvas, mSelectedLeadPoint, bool_4: true);
					}
				}
				break;
			case CommonEnums.ApplyOperationMode.AllIdenticalParts:
				if (method_20(wPFCamCanvas, mSelectedLeadPoint))
				{
					bool flag = false;
					if (mSelectedLeadPoint.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
					{
						flag = (mSelectedLeadPoint.OriginalLeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
					}
					if (!flag)
					{
						method_14(wPFCamCanvas, mSelectedLeadPoint, bool_4: false);
					}
					else
					{
						method_15(wPFCamCanvas, mSelectedLeadPoint, bool_4: false);
					}
				}
				break;
			}
			wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CurrentOperationStatus = CommandEnums.CommandStatus.ModifyLeadCommandStartSelection;
			CurrentCanvas.DoInvalidate();
			LeadHelper.smethod_5();
			CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
			break;
		}
	}

	private void method_10()
	{
		if (CurrentOperationStatus == CommandEnums.CommandStatus.ModifyLeadCommandStartEdit)
		{
			WPFCamCanvas camCanvas = CurrentCanvas as WPFCamCanvas;
			method_11(camCanvas, mSelectedLeadPoint, MousePoint);
			camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				camCanvas.ToolPath[mSelectedLeadPoint.LeadPointIndex] = mSelectedLeadPoint.LeadPoint;
			});
			LastMousePoint = MousePoint;
		}
	}

	private void method_11(WPFCamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_1, UnitPoint unitPoint_2)
	{
		if (selectedLeadPoint_1 == null)
		{
			return;
		}
		if (selectedLeadPoint_1.IsLeadOutSelected)
		{
			selectedLeadPoint_1.LeadObject.PointToEdit = selectedLeadPoint_1.LeadObject.ShapeParam.Points.Count() - 1;
			if (selectedLeadPoint_1.LeadObject is ArcTool)
			{
				selectedLeadPoint_1.LeadObject.PointToEdit = 3;
			}
		}
		else if (selectedLeadPoint_1.LeadObject is ArcTool)
		{
			selectedLeadPoint_1.LeadObject.PointToEdit = 2;
		}
		double num = 0.0;
		double num2 = 0.0;
		if (selectedLeadPoint_1.LeadObject.ObjectType == CommonEnums.eShape.Line)
		{
			num = (selectedLeadPoint_1.LeadObject as LineTool).LineParam.Angle;
		}
		selectedLeadPoint_1.LeadObject.OnMouseMove(CurrentCanvas, unitPoint_2);
		if (selectedLeadPoint_1.LeadObject is ArcTool)
		{
			if (selectedLeadPoint_1.LeadObject is ArcTool { ArcParam: var arcParam })
			{
				UnitPoint unitPoint = (selectedLeadPoint_1.IsLeadOutSelected ? arcParam.StartPoint : arcParam.EndPoint);
				UnitPoint unitPoint2 = unitPoint_2;
				double double_ = PointHelper.Distance(arcParam.CenterPoint, unitPoint2).RoundToSmallPrecision();
				double double_2 = (selectedLeadPoint_1.IsLeadOutSelected ? arcParam.StartAngle : arcParam.EndAngle);
				double double_3 = ConversionHelper.DegressToRadians(double_2);
				UnitPoint unitPoint3 = CircleHelper.PointOnCircle(arcParam.CenterPoint, double_, double_3);
				double num3 = unitPoint.XWhole - unitPoint3.XWhole;
				double num4 = unitPoint.YWhole - unitPoint3.YWhole;
				UnitPoint c = new UnitPoint(arcParam.CenterPoint.XWhole + num3, arcParam.CenterPoint.YWhole + num4);
				double_ = PointHelper.Distance(c, unitPoint).RoundToSmallPrecision();
				double double_4 = LineHelper.LineAngle(c, unitPoint2);
				unitPoint2 = CircleHelper.PointOnCircleAtAngle(c, double_, double_4);
				ArcParameter arcParameter = new ArcParameter(c, double_, unitPoint2, unitPoint, arcParam.Direction);
				if (selectedLeadPoint_1.IsLeadOutSelected)
				{
					arcParameter = new ArcParameter(c, double_, unitPoint, unitPoint2, arcParam.Direction);
				}
				ShapeHelper.AssignExistingBevelParameter(arcParam, arcParameter);
				selectedLeadPoint_1.LeadObject.ShapeParam = arcParameter;
			}
		}
		else
		{
			num2 = (selectedLeadPoint_1.LeadObject as LineTool).LineParam.Angle;
		}
		if (selectedLeadPoint_1.LeadPointIndex == -1)
		{
			return;
		}
		double double_5 = num - num2;
		if (selectedLeadPoint_1.IsLeadOutSelected)
		{
			if (LeadHelper.smethod_111(selectedLeadPoint_1.OriginalLeadPoint))
			{
				selectedLeadPoint_1.ChildLeadPoint.LeadOutObject = selectedLeadPoint_1.LeadObject;
				method_18(selectedLeadPoint_1.ChildLeadPoint.Type, selectedLeadPoint_1.ChildLeadPoint.LeadOutObject, double_5, !selectedLeadPoint_1.IsLeadOutSelected);
			}
			else
			{
				selectedLeadPoint_1.LeadPoint.LeadOutObject = selectedLeadPoint_1.LeadObject;
				method_18(selectedLeadPoint_1.LeadPoint.Type, selectedLeadPoint_1.LeadPoint.LeadOutObject, double_5, !selectedLeadPoint_1.IsLeadOutSelected);
			}
		}
		else if (LeadHelper.smethod_111(selectedLeadPoint_1.OriginalLeadPoint))
		{
			selectedLeadPoint_1.ChildLeadPoint.LeadInObject = selectedLeadPoint_1.LeadObject;
			method_33(selectedLeadPoint_1.ChildLeadPoint, CurrentCanvas.ConfigurationSettings);
			method_18(selectedLeadPoint_1.ChildLeadPoint.Type, selectedLeadPoint_1.ChildLeadPoint.LeadInObject, double_5, !selectedLeadPoint_1.IsLeadOutSelected);
		}
		else
		{
			selectedLeadPoint_1.LeadPoint.LeadInObject = selectedLeadPoint_1.LeadObject;
			method_33(selectedLeadPoint_1.LeadPoint, CurrentCanvas.ConfigurationSettings);
			method_18(selectedLeadPoint_1.LeadPoint.Type, selectedLeadPoint_1.LeadPoint.LeadInObject, double_5, !selectedLeadPoint_1.IsLeadOutSelected);
		}
		if (LeadHelper.smethod_111(selectedLeadPoint_1.OriginalLeadPoint))
		{
			selectedLeadPoint_1.ChildLeadPoint.IsModified = true;
		}
		else
		{
			selectedLeadPoint_1.LeadPoint.IsModified = true;
		}
	}

	private bool method_12(SelectedLeadPoint selectedLeadPoint_1, LeadPoint leadPoint_4)
	{
		if (selectedLeadPoint_1 == null)
		{
			return false;
		}
		WPFCamCanvas wpfcamCanvas_ = CurrentCanvas as WPFCamCanvas;
		if (selectedLeadPoint_1.OriginalLeadPoint is BevelCloseShapeLeadPoint)
		{
			BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint_4 as BevelCloseShapeLeadPoint;
			bool flag = method_22(bevelCloseShapeLeadPoint);
			bool flag2 = method_22(selectedLeadPoint_1.LeadPoint as BevelCloseShapeLeadPoint);
			if (flag && !flag2)
			{
				return false;
			}
			if (!flag && flag2)
			{
				return false;
			}
			if (flag && flag2)
			{
				flag = true;
			}
			foreach (BevelLeadPoint bevelLeadPoint in bevelCloseShapeLeadPoint.BevelLeadPoints)
			{
				if (!flag || LeadHelper.smethod_84(selectedLeadPoint_1.ChildLeadPoint, bevelLeadPoint))
				{
					return method_13(!selectedLeadPoint_1.IsLeadOutSelected, selectedLeadPoint_1.OriginalChildLeadPoint, selectedLeadPoint_1.ChildLeadPoint, bevelLeadPoint);
				}
			}
		}
		else if (selectedLeadPoint_1.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
		{
			LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_4 as LastCutCloseShapeLeadPoint;
			foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
			{
				if (selectedLeadPoint_1.ChildLeadPoint.Type == lastCutEdgeLeadPoint.Type && (selectedLeadPoint_1.ChildLeadPoint as LastCutEdgeLeadPoint).HasLastCut == lastCutEdgeLeadPoint.HasLastCut)
				{
					return method_13(!selectedLeadPoint_1.IsLeadOutSelected, selectedLeadPoint_1.OriginalChildLeadPoint, selectedLeadPoint_1.ChildLeadPoint, lastCutEdgeLeadPoint);
				}
			}
		}
		else if (selectedLeadPoint_1.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
		{
			AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = selectedLeadPoint_1.ChildLeadPoint as AutoOrderedCommonCutLeadPoint;
			AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint_4 as AutoOrderedCommonCutCloseShapeLeadPoint;
			foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2 in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
			{
				if (selectedLeadPoint_1.ChildLeadPoint.IsOuterLead == autoOrderedCommonCutLeadPoint2.IsOuterLead)
				{
					bool flag3;
					if (!(flag3 = LeadHelper.smethod_84(selectedLeadPoint_1.ChildLeadPoint, autoOrderedCommonCutLeadPoint2)))
					{
						flag3 = ShapeHelper.smethod_95(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool);
					}
					if (flag3)
					{
						return method_13(!selectedLeadPoint_1.IsLeadOutSelected, selectedLeadPoint_1.OriginalChildLeadPoint, selectedLeadPoint_1.ChildLeadPoint, autoOrderedCommonCutLeadPoint2);
					}
				}
			}
		}
		else if (selectedLeadPoint_1.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
		{
			MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = leadPoint_4 as MicroJointCloseShapeLeadPoint;
			foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
			{
				if ((selectedLeadPoint_1.ChildLeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape)
				{
					if (!LeadHelper.smethod_85(selectedLeadPoint_1.ChildLeadPoint, microJointLeadPoint, selectedLeadPoint_1.OriginalChildLeadPoint.LeadInPoint, wpfcamCanvas_))
					{
						continue;
					}
				}
				else
				{
					CloseShapeTool closeShapeTool_ = selectedLeadPoint_1.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
					CloseShapeTool closeShapeTool_2 = microJointCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool;
					if (!LeadHelper.smethod_86(selectedLeadPoint_1.ChildLeadPoint, microJointLeadPoint, closeShapeTool_, closeShapeTool_2, selectedLeadPoint_1.OriginalChildLeadPoint.LeadInPoint, wpfcamCanvas_))
					{
						continue;
					}
				}
				return method_13(!selectedLeadPoint_1.IsLeadOutSelected, selectedLeadPoint_1.OriginalChildLeadPoint, selectedLeadPoint_1.ChildLeadPoint, microJointLeadPoint);
			}
		}
		else
		{
			if (!(selectedLeadPoint_1.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint))
			{
				return method_13(!selectedLeadPoint_1.IsLeadOutSelected, selectedLeadPoint_1.OriginalLeadPoint, selectedLeadPoint_1.LeadPoint, leadPoint_4);
			}
			CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint_4 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
			foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
			{
				if ((selectedLeadPoint_1.ChildLeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape)
				{
					if (!LeadHelper.smethod_85(selectedLeadPoint_1.ChildLeadPoint, cutEdgeNotCutEdgeLeadPoint, selectedLeadPoint_1.OriginalChildLeadPoint.LeadInPoint, wpfcamCanvas_))
					{
						continue;
					}
				}
				else
				{
					CloseShapeTool closeShapeTool_3 = selectedLeadPoint_1.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
					CloseShapeTool closeShapeTool_4 = cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool;
					if (!LeadHelper.smethod_86(selectedLeadPoint_1.ChildLeadPoint, cutEdgeNotCutEdgeLeadPoint, closeShapeTool_3, closeShapeTool_4, selectedLeadPoint_1.OriginalChildLeadPoint.LeadInPoint, wpfcamCanvas_))
					{
						continue;
					}
				}
				return method_13(!selectedLeadPoint_1.IsLeadOutSelected, selectedLeadPoint_1.OriginalChildLeadPoint, selectedLeadPoint_1.ChildLeadPoint, cutEdgeNotCutEdgeLeadPoint);
			}
		}
		return false;
	}

	private bool method_13(bool bool_4, LeadPoint leadPoint_4, LeadPoint leadPoint_5, LeadPoint leadPoint_6)
	{
		bool flag = false;
		if (bool_4)
		{
			if (leadPoint_5.LeadInObject.ObjectType == CommonEnums.eShape.Line && leadPoint_6.LeadInObject.ObjectType == CommonEnums.eShape.Line)
			{
				LineTool lineTool = leadPoint_4.LeadInObject as LineTool;
				LineTool lineTool2 = leadPoint_5.LeadInObject as LineTool;
				LineTool lineTool3 = leadPoint_6.LeadInObject as LineTool;
				LineTool lineTool4 = ShapeHelper.CloneDrawingObjectWithSameId(lineTool3) as LineTool;
				double num = lineTool.LineParam.Angle - lineTool2.LineParam.Angle;
				double double_ = lineTool3.LineParam.Angle - num + 180.0;
				UnitPoint startPoint = HitUtil.LineEndpointFloating(lineTool4.LineParam.EndPoint, ConversionHelper.DegressToRadians(double_), lineTool2.LineParam.Length, bool_0: false);
				lineTool4.LineParam.StartPoint = startPoint;
				leadPoint_6.LeadInObject = lineTool4;
				method_18(leadPoint_6.Type, leadPoint_6.LeadInObject, num, bool_4);
				CAxisHelper.UpdateCAxisAngles(leadPoint_6);
				flag = true;
			}
			if (leadPoint_5.LeadInObject.ObjectType == CommonEnums.eShape.Arc && leadPoint_6.LeadInObject.ObjectType == CommonEnums.eShape.Arc)
			{
				_ = leadPoint_4.LeadInObject;
				ArcTool arcTool = leadPoint_5.LeadInObject as ArcTool;
				ArcTool arcTool2 = leadPoint_6.LeadInObject as ArcTool;
				ArcTool arcTool3 = ShapeHelper.CloneDrawingObjectWithSameId(arcTool2) as ArcTool;
				ArcParameter arcParam = arcTool3.ArcParam;
				UnitPoint endPoint = arcParam.EndPoint;
				double endAngle = arcParam.EndAngle;
				UnitPoint unitPoint = CircleHelper.PointOnCircle(arcParam.CenterPoint, arcTool.ArcParam.Radius, ConversionHelper.DegressToRadians(endAngle));
				double num2 = endPoint.XWhole - unitPoint.XWhole;
				double num3 = endPoint.YWhole - unitPoint.YWhole;
				UnitPoint c = new UnitPoint(arcParam.CenterPoint.XWhole + num2, arcParam.CenterPoint.YWhole + num3);
				double double_2 = arcTool3.ArcParam.EndAngle - arcTool.ArcParam.SweepAngle;
				UnitPoint a = CircleHelper.PointOnCircle(c, arcTool.ArcParam.Radius, ConversionHelper.DegressToRadians(double_2));
				arcTool3.ShapeParam = new ArcParameter(c, arcTool.ArcParam.Radius, a, endPoint, arcParam.Direction);
				arcTool3.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(arcTool2.ShapeParam.Bevel);
				leadPoint_6.LeadInObject = arcTool3;
				method_18(leadPoint_6.Type, leadPoint_6.LeadInObject, 0.0, bool_4);
				flag = true;
			}
			if (leadPoint_5.LeadInObject.ObjectType == CommonEnums.eShape.Curve && leadPoint_6.LeadInObject.ObjectType == CommonEnums.eShape.Curve)
			{
				_ = leadPoint_4.LeadInObject;
				CurveTool curveTool = leadPoint_5.LeadInObject as CurveTool;
				CurveTool curveTool2 = leadPoint_6.LeadInObject as CurveTool;
				CurveTool curveTool3 = ShapeHelper.CloneDrawingObjectWithSameId(curveTool2) as CurveTool;
				CurveParameter curveParam = curveTool3.CurveParam;
				UnitPoint endPoint2 = curveParam.EndPoint;
				double endAngle2 = curveParam.EndAngle;
				UnitPoint unitPoint2 = CircleHelper.PointOnCircle(curveParam.CenterPoint, curveTool.CurveParam.Radius, ConversionHelper.DegressToRadians(endAngle2));
				double num4 = endPoint2.XWhole - unitPoint2.XWhole;
				double num5 = endPoint2.YWhole - unitPoint2.YWhole;
				UnitPoint centerPoint = new UnitPoint(curveParam.CenterPoint.XWhole + num4, curveParam.CenterPoint.YWhole + num5);
				double double_3 = curveTool3.CurveParam.EndAngle - curveTool.CurveParam.SweepAngle;
				UnitPoint startPoint2 = CircleHelper.PointOnCircle(centerPoint, curveTool.CurveParam.Radius, ConversionHelper.DegressToRadians(double_3));
				curveTool3.ShapeParam = new CurveParameter(centerPoint, curveTool.CurveParam.Radius, startPoint2, endPoint2, curveParam.Direction);
				curveTool3.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool2.ShapeParam.Bevel);
				leadPoint_6.LeadInObject = curveTool3;
				method_18(leadPoint_6.Type, leadPoint_6.LeadInObject, 0.0, bool_4);
				flag = true;
			}
			if (flag)
			{
				method_33(leadPoint_6, CurrentCanvas.ConfigurationSettings);
			}
		}
		else
		{
			if (leadPoint_5.LeadOutObject.ObjectType == CommonEnums.eShape.Line && leadPoint_6.LeadOutObject.ObjectType == CommonEnums.eShape.Line)
			{
				LineTool lineTool5 = leadPoint_4.LeadOutObject as LineTool;
				LineTool lineTool6 = leadPoint_5.LeadOutObject as LineTool;
				LineTool lineTool7 = leadPoint_6.LeadOutObject as LineTool;
				LineTool lineTool8 = ShapeHelper.CloneDrawingObjectWithSameId(lineTool7) as LineTool;
				double num6 = lineTool5.LineParam.Angle - lineTool6.LineParam.Angle;
				double double_4 = lineTool7.LineParam.Angle - num6;
				UnitPoint endPoint3 = HitUtil.LineEndpointFloating(lineTool8.LineParam.StartPoint, ConversionHelper.DegressToRadians(double_4), lineTool6.LineParam.Length, bool_0: false);
				lineTool8.LineParam.EndPoint = endPoint3;
				leadPoint_6.LeadOutObject = lineTool8;
				method_18(leadPoint_6.Type, leadPoint_6.LeadOutObject, num6, !bool_4);
				CAxisHelper.UpdateCAxisAngles(leadPoint_6);
				CAxisHelper.UpdateCAxisAngles(leadPoint_6);
				flag = true;
			}
			if (leadPoint_5.LeadOutObject.ObjectType == CommonEnums.eShape.Arc && leadPoint_6.LeadOutObject.ObjectType == CommonEnums.eShape.Arc)
			{
				_ = leadPoint_4.LeadOutObject;
				ArcTool arcTool4 = leadPoint_5.LeadOutObject as ArcTool;
				ArcTool arcTool5 = leadPoint_6.LeadOutObject as ArcTool;
				ArcTool arcTool6 = ShapeHelper.CloneDrawingObjectWithSameId(arcTool5) as ArcTool;
				ArcParameter arcParam2 = arcTool6.ArcParam;
				UnitPoint startPoint3 = arcParam2.StartPoint;
				double startAngle = arcParam2.StartAngle;
				UnitPoint unitPoint3 = CircleHelper.PointOnCircle(arcParam2.CenterPoint, arcTool4.ArcParam.Radius, ConversionHelper.DegressToRadians(startAngle));
				double num7 = startPoint3.XWhole - unitPoint3.XWhole;
				double num8 = startPoint3.YWhole - unitPoint3.YWhole;
				UnitPoint c2 = new UnitPoint(arcParam2.CenterPoint.XWhole + num7, arcParam2.CenterPoint.YWhole + num8);
				double double_5 = arcTool6.ArcParam.StartAngle + arcTool4.ArcParam.SweepAngle;
				UnitPoint a2 = CircleHelper.PointOnCircle(c2, arcTool4.ArcParam.Radius, ConversionHelper.DegressToRadians(double_5));
				arcTool6.ShapeParam = new ArcParameter(c2, arcTool4.ArcParam.Radius, startPoint3, a2, arcParam2.Direction);
				arcTool6.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(arcTool5.ShapeParam.Bevel);
				leadPoint_6.LeadOutObject = arcTool6;
				method_18(leadPoint_6.Type, leadPoint_6.LeadOutObject, 0.0, !bool_4);
				flag = true;
			}
			if (leadPoint_5.LeadOutObject.ObjectType == CommonEnums.eShape.Curve && leadPoint_6.LeadOutObject.ObjectType == CommonEnums.eShape.Curve)
			{
				_ = leadPoint_4.LeadOutObject;
				CurveTool curveTool4 = leadPoint_5.LeadOutObject as CurveTool;
				CurveTool curveTool5 = leadPoint_6.LeadOutObject as CurveTool;
				CurveTool curveTool6 = ShapeHelper.CloneDrawingObjectWithSameId(curveTool5) as CurveTool;
				CurveParameter curveParam2 = curveTool6.CurveParam;
				UnitPoint startPoint4 = curveParam2.StartPoint;
				double startAngle2 = curveParam2.StartAngle;
				UnitPoint unitPoint4 = CircleHelper.PointOnCircle(curveParam2.CenterPoint, curveTool4.CurveParam.Radius, ConversionHelper.DegressToRadians(startAngle2));
				double num9 = startPoint4.XWhole - unitPoint4.XWhole;
				double num10 = startPoint4.YWhole - unitPoint4.YWhole;
				UnitPoint centerPoint2 = new UnitPoint(curveParam2.CenterPoint.XWhole + num9, curveParam2.CenterPoint.YWhole + num10);
				double double_6 = curveTool6.CurveParam.StartAngle + curveTool4.CurveParam.SweepAngle;
				UnitPoint endPoint4 = CircleHelper.PointOnCircle(centerPoint2, curveTool4.CurveParam.Radius, ConversionHelper.DegressToRadians(double_6));
				curveTool6.ShapeParam = new CurveParameter(centerPoint2, curveTool4.CurveParam.Radius, startPoint4, endPoint4, curveParam2.Direction);
				curveTool6.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool5.ShapeParam.Bevel);
				leadPoint_6.LeadOutObject = curveTool6;
				method_18(leadPoint_6.Type, leadPoint_6.LeadOutObject, 0.0, !bool_4);
				flag = true;
			}
		}
		if (flag)
		{
			leadPoint_6.IsModified = true;
		}
		return flag;
	}

	private bool method_14(WPFCamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_1, bool bool_4)
	{
		bool flag = false;
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		CAMShapeTool camShape = selectedLeadPoint_1.OriginalLeadPoint.CamShape;
		CloseShapeTool closeShapeTool_ = selectedLeadPoint_1.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
		List<CloseShapeTool> list_ = ShapeHelper.smethod_72(camShape, closeShapeTool_, selectedLeadPoint_1.Type);
		flag = method_17(wpfcamCanvas_0, toolPath, list_, selectedLeadPoint_1);
		Dictionary<CAMShapeTool, string> dictionary = new Dictionary<CAMShapeTool, string>();
		foreach (LeadPoint item in toolPath.ToList())
		{
			if (object.ReferenceEquals(item, selectedLeadPoint_1) || !smethod_0(selectedLeadPoint_1, item, bool_4))
			{
				continue;
			}
			if (!dictionary.ContainsKey(item.CamShape))
			{
				dictionary.Add(item.CamShape, null);
				item.CamShape.UpdateMeasurementsAndLocation();
			}
			int int_ = toolPath.IndexOf(item);
			if (!int_.Equals(-1))
			{
				LeadPoint leadPoint = item.Clone() as LeadPoint;
				if (!method_12(selectedLeadPoint_1, leadPoint))
				{
					continue;
				}
				method_19(wpfcamCanvas_0, item, leadPoint, int_, selectedLeadPoint_1.IsLeadOutSelected);
				List<CloseShapeTool> list_2 = ShapeHelper.smethod_75(item.CamShape, list_, selectedLeadPoint_1.Type);
				method_17(wpfcamCanvas_0, toolPath, list_2, selectedLeadPoint_1);
				ShapeHelper.smethod_79(list_2);
			}
			flag = true;
		}
		ShapeHelper.smethod_79(list_);
		return flag;
	}

	private void method_15(WPFCamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_1, bool bool_4)
	{
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		CAMShapeTool camShape = selectedLeadPoint_1.OriginalLeadPoint.CamShape;
		List<AutoOrderedCommonCutCloseShapeLeadPoint> source = (from autoOrderedCommonCutCloseShapeLeadPoint_0 in toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()
			where autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut
			select autoOrderedCommonCutCloseShapeLeadPoint_0).ToList();
		List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list = (from autoOrderedCommonCutCloseShapeLeadPoint_0 in source
			group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId into igrouping_0
			select igrouping_0.ToList()).ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<CAMShapeTool> list_ = wpfcamCanvas_0.GetCamShapes().ToList();
		AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = selectedLeadPoint_1.LeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
		AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = selectedLeadPoint_1.ChildLeadPoint as AutoOrderedCommonCutLeadPoint;
		_ = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
		if (!autoOrderedCommonCutLeadPoint.IsOuterLead)
		{
			List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list2 = new List<Tuple<AutoOrderedCommonCutLeadPoint, int>>();
			for (int num = 0; num < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; num++)
			{
				AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num];
				if (autoOrderedCommonCutLeadPoint2 != null && autoOrderedCommonCutLeadPoint2 != autoOrderedCommonCutLeadPoint && autoOrderedCommonCutLeadPoint2.IsOuterLead == autoOrderedCommonCutLeadPoint.IsOuterLead)
				{
					CloseShapeTool closeShapeTool = autoOrderedCommonCutLeadPoint2.OriginalSideCloseShape;
					if (closeShapeTool == null)
					{
						closeShapeTool = autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool;
					}
					if (closeShapeTool != null && ShapeHelper.smethod_95(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool))
					{
						list2.Add(Tuple.Create(autoOrderedCommonCutLeadPoint2, num));
					}
				}
			}
			if (list2 != null && list2.Count > 0)
			{
				method_16(selectedLeadPoint_1.IsLeadOutSelected, selectedLeadPoint_1.LeadPointIndex, wpfcamCanvas_0, selectedLeadPoint_1.OriginalLeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutCloseShapeLeadPoint, selectedLeadPoint_1.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, list2, toolPath, list_);
			}
		}
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			List<AutoOrderedCommonCutCloseShapeLeadPoint> list3 = list[num2];
			if (list3 == null || list3.Count == 0)
			{
				continue;
			}
			AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint2 = list3.FirstOrDefault();
			if (autoOrderedCommonCutCloseShapeLeadPoint2 == null || camShape.CommoncutGroupId == autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.CommoncutGroupId || (autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.UniqueID != camShape.UniqueID && autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.Id != camShape.Id && Convert.ToString(autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.Data) != Convert.ToString(camShape.Data)))
			{
				continue;
			}
			int num3 = toolPath.IndexOf(autoOrderedCommonCutCloseShapeLeadPoint2);
			if (num3 < 0 || (bool_4 && !ShapeHelper.smethod_93(camShape, autoOrderedCommonCutCloseShapeLeadPoint2.CamShape)) || !(autoOrderedCommonCutCloseShapeLeadPoint2.Clone() is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint3))
			{
				continue;
			}
			autoOrderedCommonCutCloseShapeLeadPoint3.CamShape.UpdateMeasurementsAndLocation();
			List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list4 = new List<Tuple<AutoOrderedCommonCutLeadPoint, int>>();
			for (int num4 = 0; num4 < autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints.Count; num4++)
			{
				AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint3 = autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints[num4];
				if (autoOrderedCommonCutLeadPoint3 != null && autoOrderedCommonCutLeadPoint.IsOuterLead == autoOrderedCommonCutLeadPoint3.IsOuterLead)
				{
					CloseShapeTool closeShapeTool2 = autoOrderedCommonCutLeadPoint3.OriginalSideCloseShape;
					if (closeShapeTool2 == null)
					{
						closeShapeTool2 = autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool;
					}
					if (closeShapeTool2 != null && ShapeHelper.smethod_95(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool))
					{
						list4.Add(Tuple.Create(autoOrderedCommonCutLeadPoint3, num4));
					}
				}
			}
			if (list4 != null && list4.Count != 0)
			{
				method_16(selectedLeadPoint_1.IsLeadOutSelected, num3, wpfcamCanvas_0, autoOrderedCommonCutCloseShapeLeadPoint2, autoOrderedCommonCutCloseShapeLeadPoint3, selectedLeadPoint_1.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, list4, toolPath, list_);
			}
		}
	}

	internal bool method_16(bool bool_4, int int_2, WPFCamCanvas wpfcamCanvas_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_1, LeadPoint leadPoint_4, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0, List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list_0, ToolPath toolPath_0, List<CAMShapeTool> list_1)
	{
		if (autoOrderedCommonCutCloseShapeLeadPoint_1 != null && leadPoint_4 != null && autoOrderedCommonCutLeadPoint_0 != null && list_0 != null)
		{
			bool flag = false;
			int num = 0;
			while (true)
			{
				if (num < list_0.Count)
				{
					int item = list_0[num].Item2;
					AutoOrderedCommonCutLeadPoint item2 = list_0[num].Item1;
					if (method_13(!bool_4, leadPoint_4, autoOrderedCommonCutLeadPoint_0, item2))
					{
						Tuple<bool, bool> tuple = LeadHelper.smethod_119(bool_4, autoOrderedCommonCutCloseShapeLeadPoint_1, item2, list_1, ref flag);
						if (!tuple.Item1 || !tuple.Item2)
						{
							break;
						}
						autoOrderedCommonCutCloseShapeLeadPoint_1.AutoOrderedCommonCutLeadPoints.RemoveAt(item);
						autoOrderedCommonCutCloseShapeLeadPoint_1.AutoOrderedCommonCutLeadPoints.Insert(item, item2);
						num++;
						continue;
					}
					return false;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					toolPath_0[int_2] = autoOrderedCommonCutCloseShapeLeadPoint_0;
				});
				toolPath_0[int_2] = autoOrderedCommonCutCloseShapeLeadPoint_1;
				return true;
			}
			return false;
		}
		return false;
	}

	private bool method_17(WPFCamCanvas wpfcamCanvas_0, ToolPath toolPath_0, List<CloseShapeTool> list_0, SelectedLeadPoint selectedLeadPoint_1)
	{
		bool result = false;
		if (list_0 != null && list_0.Count != 0)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				CloseShapeTool closeShapeTool = list_0[i];
				if (closeShapeTool == null)
				{
					continue;
				}
				LeadPoint leadPoint = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool.Id, selectedLeadPoint_1.Type);
				if (leadPoint != null && LeadHelper.smethod_89(selectedLeadPoint_1.OriginalLeadPoint) == LeadHelper.smethod_89(leadPoint))
				{
					int int_ = toolPath_0.IndexOf(leadPoint);
					LeadPoint leadPoint2 = leadPoint.Clone() as LeadPoint;
					if (method_12(selectedLeadPoint_1, leadPoint2))
					{
						method_19(wpfcamCanvas_0, leadPoint, leadPoint2, int_, selectedLeadPoint_1.IsLeadOutSelected);
						result = true;
					}
				}
			}
			return result;
		}
		return result;
	}

	private void method_18(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_1, double double_0, bool bool_4)
	{
		if (bevelCuttingType_0 == BevelCuttingType.Side || idrawObject_1.ShapeParam.Bevel == null)
		{
			return;
		}
		if (bool_4)
		{
			if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
			{
				LineTool lineTool = idrawObject_1 as LineTool;
				lineTool.ShapeParam.Bevel.CAxisStartAngle = lineTool.ShapeParam.Bevel.CAxisStartAngle - double_0;
				lineTool.ShapeParam.Bevel.CAxisEndAngle = lineTool.ShapeParam.Bevel.CAxisEndAngle - double_0;
			}
			else if (idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
			{
				ArcTool arcTool = idrawObject_1 as ArcTool;
				double cAxisEndAngle = arcTool.ShapeParam.Bevel.CAxisEndAngle;
				double sweepAngle = arcTool.ArcParam.SweepAngle;
				arcTool.ShapeParam.Bevel.CAxisStartAngle = cAxisEndAngle - sweepAngle;
			}
			else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
			{
				CurveTool curveTool = idrawObject_1 as CurveTool;
				double cAxisEndAngle2 = curveTool.ShapeParam.Bevel.CAxisEndAngle;
				double sweepAngle2 = curveTool.CurveParam.SweepAngle;
				curveTool.ShapeParam.Bevel.CAxisStartAngle = cAxisEndAngle2 - sweepAngle2;
			}
		}
		else if (idrawObject_1.ObjectType == CommonEnums.eShape.Line)
		{
			LineTool lineTool2 = idrawObject_1 as LineTool;
			lineTool2.ShapeParam.Bevel.CAxisStartAngle = lineTool2.ShapeParam.Bevel.CAxisStartAngle - double_0;
			lineTool2.ShapeParam.Bevel.CAxisEndAngle = lineTool2.ShapeParam.Bevel.CAxisEndAngle - double_0;
		}
		else if (idrawObject_1.ObjectType == CommonEnums.eShape.Arc)
		{
			ArcTool arcTool2 = idrawObject_1 as ArcTool;
			double cAxisStartAngle = arcTool2.ShapeParam.Bevel.CAxisStartAngle;
			double sweepAngle3 = arcTool2.ArcParam.SweepAngle;
			arcTool2.ShapeParam.Bevel.CAxisEndAngle = cAxisStartAngle + sweepAngle3;
		}
		else if (idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
		{
			CurveTool curveTool2 = idrawObject_1 as CurveTool;
			double cAxisStartAngle2 = curveTool2.ShapeParam.Bevel.CAxisStartAngle;
			double sweepAngle4 = curveTool2.CurveParam.SweepAngle;
			curveTool2.ShapeParam.Bevel.CAxisEndAngle = cAxisStartAngle2 + sweepAngle4;
		}
	}

	private bool method_19(WPFCamCanvas wpfcamCanvas_0, LeadPoint leadPoint_4, LeadPoint leadPoint_5, int int_2, bool bool_4)
	{
		CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = ((!bool_4) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly);
		if (leadPoint_4 is BevelCloseShapeLeadPoint)
		{
			BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = leadPoint_4 as BevelCloseShapeLeadPoint;
			bool flag;
			if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
			{
				flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, leadPoint_5.Type);
			}
			if (!flag)
			{
				bool flag2 = !bevelCloseShapeLeadPoint.OriginalSideCloseShape.IsOuterShape;
				CloseShapeTool closeShapeTool_ = BevelShapeHelper.smethod_6(leadPoint_5 as BevelCloseShapeLeadPoint);
				BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint2 = leadPoint_5 as BevelCloseShapeLeadPoint;
				LeadPoint leadPoint_6 = bevelCloseShapeLeadPoint2.BevelLeadPoints[0];
				bool flag3;
				if (flag3 = method_1(closeShapeTool_, ref leadPoint_6, flag2, bool_4, wpfcamCanvas_0))
				{
					flag3 = LeadHelper.smethod_1(leadPoint_6, checkLeadPointValidation_);
				}
				if (flag3)
				{
					flag3 = LeadStrategyHelper.smethod_69(leadPoint_6, !flag2);
					CAxisHelper.UpdateCAxisAngles(leadPoint_6);
				}
				if (flag3)
				{
					List<CAMShapeTool> ienumerable_ = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
						where camshapeTool_0.UniqueID != leadPoint_5.CamShape.UniqueID
						select camshapeTool_0).ToList();
					if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_6, ienumerable_))
					{
						LeadHelper.WarnLeadIntersectsWithNestedShapes();
						wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
						{
							wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
						});
						if (Class206.bool_3)
						{
							wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
							return true;
						}
						return false;
					}
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
					});
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
					return true;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
				});
				return false;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
			});
			wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
			return true;
		}
		if (leadPoint_5 is LastCutCloseShapeLeadPoint)
		{
			SelectedLeadPoint selectedLeadPoint = mSelectedLeadPoint;
			LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = leadPoint_5 as LastCutCloseShapeLeadPoint;
			LeadPoint leadPoint_7 = null;
			foreach (LastCutEdgeLeadPoint lastCutEdgeLeadPoint in lastCutCloseShapeLeadPoint.LastCutEdgeLeadPoints)
			{
				if (selectedLeadPoint.ChildLeadPoint.Type == lastCutEdgeLeadPoint.Type && (selectedLeadPoint.ChildLeadPoint as LastCutEdgeLeadPoint).HasLastCut == lastCutEdgeLeadPoint.HasLastCut)
				{
					leadPoint_7 = lastCutEdgeLeadPoint;
					break;
				}
			}
			if (leadPoint_7 != null)
			{
				bool flag4 = !(leadPoint_5.OriginalDrawObject as CloseShapeTool).IsOuterShape;
				CloseShapeTool closeShapeTool = LastCutEdgeHelper.smethod_0(leadPoint_5 as LastCutCloseShapeLeadPoint, leadPoint_7.Type);
				closeShapeTool.IsOuterShape = !flag4;
				bool flag5;
				if (flag5 = method_1(closeShapeTool, ref leadPoint_7, flag4, bool_4, wpfcamCanvas_0))
				{
					flag5 = LeadHelper.smethod_1(leadPoint_7, checkLeadPointValidation_);
				}
				if (flag5)
				{
					flag5 = LeadStrategyHelper.smethod_69(leadPoint_7, !flag4);
					CAxisHelper.UpdateCAxisAngles(leadPoint_7);
				}
				if (flag5)
				{
					List<CAMShapeTool> ienumerable_2 = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
						where camshapeTool_0.UniqueID != leadPoint_5.CamShape.UniqueID
						select camshapeTool_0).ToList();
					if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_7, ienumerable_2))
					{
						LeadHelper.WarnLeadIntersectsWithNestedShapes();
						wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
						{
							wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
						});
						if (Class206.bool_3)
						{
							wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
							return true;
						}
						return false;
					}
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
					});
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
					return true;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
				});
				return false;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
			});
			wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
			return true;
		}
		if (leadPoint_5 is MicroJointCloseShapeLeadPoint)
		{
			SelectedLeadPoint selectedLeadPoint2 = mSelectedLeadPoint;
			MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = leadPoint_5 as MicroJointCloseShapeLeadPoint;
			bool flag6 = !(microJointCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
			CloseShapeTool closeShapeTool_2 = MicroJointHelper.smethod_5(microJointCloseShapeLeadPoint, bool_0: true);
			LeadPoint leadPoint_8 = null;
			foreach (MicroJointLeadPoint microJointLeadPoint in microJointCloseShapeLeadPoint.MicroJointLeadPoints)
			{
				if (LeadHelper.smethod_84(selectedLeadPoint2.ChildLeadPoint, microJointLeadPoint))
				{
					leadPoint_8 = microJointLeadPoint;
					break;
				}
			}
			if (leadPoint_8 != null)
			{
				bool flag7;
				if (flag7 = method_1(closeShapeTool_2, ref leadPoint_8, flag6, bool_4, wpfcamCanvas_0))
				{
					flag7 = LeadHelper.smethod_1(leadPoint_8, checkLeadPointValidation_);
				}
				if (flag7)
				{
					flag7 = LeadStrategyHelper.smethod_69(leadPoint_8, !flag6);
					CAxisHelper.UpdateCAxisAngles(leadPoint_8);
				}
				if (flag7)
				{
					List<CAMShapeTool> ienumerable_3 = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
						where camshapeTool_0.UniqueID != leadPoint_5.CamShape.UniqueID
						select camshapeTool_0).ToList();
					if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_8, ienumerable_3))
					{
						LeadHelper.WarnLeadIntersectsWithNestedShapes();
						wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
						{
							wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
						});
						if (Class206.bool_3)
						{
							wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
							return true;
						}
						return false;
					}
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
					});
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
					return true;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
				});
				return false;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
			});
			wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
			return true;
		}
		if (leadPoint_5 is CutEdgeNotCutEdgeCloseShapeLeadPoint)
		{
			SelectedLeadPoint selectedLeadPoint3 = mSelectedLeadPoint;
			CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint_5 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
			bool flag8 = !(cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
			CloseShapeTool closeShapeTool_3 = CutEdgeNotCutEdgeHelper.smethod_20(BevelCuttingType.Side, cutEdgeNotCutEdgeCloseShapeLeadPoint);
			LeadPoint leadPoint_9 = null;
			foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
			{
				if (LeadHelper.smethod_84(selectedLeadPoint3.ChildLeadPoint, cutEdgeNotCutEdgeLeadPoint))
				{
					leadPoint_9 = cutEdgeNotCutEdgeLeadPoint;
					break;
				}
			}
			if (leadPoint_9 != null)
			{
				bool flag9;
				if (!(flag9 = method_1(closeShapeTool_3, ref leadPoint_9, flag8, bool_4, wpfcamCanvas_0)))
				{
					LeadHelper.smethod_4(bool_2: true);
				}
				flag9 = true;
				if (flag9 = LeadHelper.smethod_1(leadPoint_9, checkLeadPointValidation_))
				{
					flag9 = LeadStrategyHelper.smethod_69(leadPoint_9, !flag8);
					CAxisHelper.UpdateCAxisAngles(leadPoint_9);
				}
				if (flag9)
				{
					List<CAMShapeTool> ienumerable_4 = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
						where camshapeTool_0.UniqueID != leadPoint_5.CamShape.UniqueID
						select camshapeTool_0).ToList();
					if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_9, ienumerable_4))
					{
						LeadHelper.WarnLeadIntersectsWithNestedShapes();
						wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
						{
							wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
						});
						if (Class206.bool_3)
						{
							wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
							return true;
						}
						return false;
					}
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
					});
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
					return true;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
				});
				return false;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
			});
			wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
			return true;
		}
		if (leadPoint_5 is AutoOrderedCommonCutCloseShapeLeadPoint)
		{
			SelectedLeadPoint selectedLeadPoint4 = mSelectedLeadPoint;
			AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint_5 as AutoOrderedCommonCutCloseShapeLeadPoint;
			List<CAMShapeTool> list_ = (from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
				where camshapeTool_0.UniqueID != leadPoint_5.CamShape.UniqueID && camshapeTool_0.CommoncutGroupId != leadPoint_5.CamShape.CommoncutGroupId
				select camshapeTool_0).ToList();
			bool flag10 = false;
			LeadPoint leadPoint = null;
			foreach (AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint in autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints)
			{
				if (LeadHelper.smethod_84(selectedLeadPoint4.ChildLeadPoint, autoOrderedCommonCutLeadPoint))
				{
					leadPoint = autoOrderedCommonCutLeadPoint;
					break;
				}
			}
			if (leadPoint != null)
			{
				Tuple<bool, bool> tuple = LeadHelper.smethod_119(selectedLeadPoint4.IsLeadOutSelected, autoOrderedCommonCutCloseShapeLeadPoint, leadPoint as AutoOrderedCommonCutLeadPoint, list_, ref flag10);
				if (tuple.Item1 && tuple.Item2)
				{
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
					});
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
					return true;
				}
				if (!tuple.Item2)
				{
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
					});
					if (flag10)
					{
						LeadHelper.WarnLeadIntersectsWithNestedShapes();
						if (Class206.bool_3)
						{
							wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
							return true;
						}
						return false;
					}
					return false;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
				});
				return false;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
			});
			return false;
		}
		CloseShapeTool closeShapeTool_4 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_5.DrawObjects);
		bool flag11 = !(leadPoint_5 is OuterCloseShapeLeadPoint);
		bool flag12;
		if (flag12 = method_1(closeShapeTool_4, ref leadPoint_5, flag11, bool_4, wpfcamCanvas_0))
		{
			flag12 = LeadHelper.smethod_1(leadPoint_5, checkLeadPointValidation_);
		}
		if (flag12)
		{
			flag12 = LeadStrategyHelper.smethod_69(leadPoint_5, !flag11);
			CAxisHelper.UpdateCAxisAngles(leadPoint_5);
		}
		if (flag12)
		{
			List<CAMShapeTool> ienumerable_5 = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects.OfType<CAMShapeTool>()
				where camshapeTool_0.UniqueID != leadPoint_5.CamShape.UniqueID
				select camshapeTool_0).ToList();
			if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_5, ienumerable_5))
			{
				LeadHelper.WarnLeadIntersectsWithNestedShapes();
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
				});
				if (Class206.bool_3)
				{
					wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
					return true;
				}
				return false;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
			});
			wpfcamCanvas_0.ToolPath[int_2] = leadPoint_5;
			return true;
		}
		wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
		{
			wpfcamCanvas_0.ToolPath[int_2] = leadPoint_4;
		});
		return false;
	}

	private bool method_20(WPFCamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_1)
	{
		CommonEnums.CheckLeadPointValidation checkLeadPointValidation_ = ((!selectedLeadPoint_1.IsLeadOutSelected) ? CommonEnums.CheckLeadPointValidation.LeadInOnly : CommonEnums.CheckLeadPointValidation.LeadOutOnly);
		if (selectedLeadPoint_1.OriginalLeadPoint is BevelCloseShapeLeadPoint)
		{
			BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = selectedLeadPoint_1.OriginalLeadPoint as BevelCloseShapeLeadPoint;
			bool flag;
			if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape)))
			{
				flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint.OriginalSideCloseShape, selectedLeadPoint_1.Type);
			}
			if (!flag)
			{
				bool flag2 = !bevelCloseShapeLeadPoint.OriginalSideCloseShape.IsOuterShape;
				CloseShapeTool closeShapeTool_ = BevelShapeHelper.smethod_6(selectedLeadPoint_1.LeadPoint as BevelCloseShapeLeadPoint);
				LeadPoint leadPoint_ = selectedLeadPoint_1.ChildLeadPoint;
				bool flag3;
				if (flag3 = method_1(closeShapeTool_, ref leadPoint_, flag2, selectedLeadPoint_1.IsLeadOutSelected, wpfcamCanvas_0))
				{
					flag3 = LeadHelper.smethod_1(leadPoint_, checkLeadPointValidation_);
				}
				if (flag3)
				{
					flag3 = LeadStrategyHelper.smethod_69(leadPoint_, !flag2);
					CAxisHelper.UpdateCAxisAngles(leadPoint_);
					if (selectedLeadPoint_1.ChildLeadPoint.IsModified)
					{
						selectedLeadPoint_1.ChildLeadPoint.UpdateLeadObjectLength(selectedLeadPoint_1.ChildLeadPoint, selectedLeadPoint_1.IsLeadOutSelected ? selectedLeadPoint_1.ChildLeadPoint.LeadOutObject : selectedLeadPoint_1.ChildLeadPoint.LeadInObject, selectedLeadPoint_1.IsLeadOutSelected);
					}
				}
				if (flag3)
				{
					List<CAMShapeTool> ienumerable_ = (from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
						where camshapeTool_0.UniqueID != selectedLeadPoint_1.LeadPoint.CamShape.UniqueID
						select camshapeTool_0).ToList();
					if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_, ienumerable_))
					{
						LeadHelper.WarnLeadIntersectsWithNestedShapes();
						wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
						{
							wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
						});
						if (Class206.bool_3)
						{
							wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
							return true;
						}
						return false;
					}
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
					});
					wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
					return true;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
				});
				return false;
			}
			bool flag4 = !bevelCloseShapeLeadPoint.OriginalSideCloseShape.IsOuterShape;
			LeadPoint childLeadPoint = selectedLeadPoint_1.ChildLeadPoint;
			bool flag5;
			if (flag5 = LeadStrategyHelper.smethod_69(childLeadPoint, !flag4))
			{
				flag5 = LeadHelper.smethod_1(childLeadPoint, checkLeadPointValidation_);
			}
			if (flag5)
			{
				CAxisHelper.UpdateCAxisAngles(childLeadPoint);
				if (selectedLeadPoint_1.ChildLeadPoint.IsModified)
				{
					selectedLeadPoint_1.ChildLeadPoint.UpdateLeadObjectLength(selectedLeadPoint_1.ChildLeadPoint, selectedLeadPoint_1.IsLeadOutSelected ? selectedLeadPoint_1.ChildLeadPoint.LeadOutObject : selectedLeadPoint_1.ChildLeadPoint.LeadInObject, selectedLeadPoint_1.IsLeadOutSelected);
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
				});
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
			}
			else
			{
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
				});
			}
			return true;
		}
		if (selectedLeadPoint_1.OriginalLeadPoint is LastCutCloseShapeLeadPoint)
		{
			LeadPoint leadPoint_2 = selectedLeadPoint_1.ChildLeadPoint;
			bool flag6 = !(selectedLeadPoint_1.LeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
			CloseShapeTool closeShapeTool = LastCutEdgeHelper.smethod_0(selectedLeadPoint_1.LeadPoint as LastCutCloseShapeLeadPoint, leadPoint_2.Type);
			closeShapeTool.IsOuterShape = !flag6;
			bool flag7;
			if (flag7 = method_1(closeShapeTool, ref leadPoint_2, flag6, selectedLeadPoint_1.IsLeadOutSelected, wpfcamCanvas_0))
			{
				flag7 = LeadHelper.smethod_1(leadPoint_2, checkLeadPointValidation_);
			}
			if (flag7)
			{
				flag7 = LeadStrategyHelper.smethod_69(leadPoint_2, !flag6);
				CAxisHelper.UpdateCAxisAngles(leadPoint_2);
				if (selectedLeadPoint_1.ChildLeadPoint.IsModified)
				{
					selectedLeadPoint_1.ChildLeadPoint.UpdateLeadObjectLength(selectedLeadPoint_1.ChildLeadPoint, selectedLeadPoint_1.IsLeadOutSelected ? selectedLeadPoint_1.ChildLeadPoint.LeadOutObject : selectedLeadPoint_1.ChildLeadPoint.LeadInObject, selectedLeadPoint_1.IsLeadOutSelected);
				}
			}
			if (flag7)
			{
				List<CAMShapeTool> ienumerable_2 = (from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
					where camshapeTool_0.UniqueID != selectedLeadPoint_1.LeadPoint.CamShape.UniqueID
					select camshapeTool_0).ToList();
				if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_2, ienumerable_2))
				{
					LeadHelper.WarnLeadIntersectsWithNestedShapes();
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
					});
					if (Class206.bool_3)
					{
						wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
						return true;
					}
					return false;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
				});
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
				return true;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
			});
			return false;
		}
		if (selectedLeadPoint_1.OriginalLeadPoint is MicroJointCloseShapeLeadPoint)
		{
			LeadPoint leadPoint_3 = selectedLeadPoint_1.ChildLeadPoint;
			bool flag8 = !(selectedLeadPoint_1.LeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
			CloseShapeTool closeShapeTool2 = MicroJointHelper.smethod_5(selectedLeadPoint_1.LeadPoint as MicroJointCloseShapeLeadPoint, bool_0: true);
			closeShapeTool2.IsOuterShape = !flag8;
			bool flag9;
			if (flag9 = method_1(closeShapeTool2, ref leadPoint_3, flag8, selectedLeadPoint_1.IsLeadOutSelected, wpfcamCanvas_0))
			{
				flag9 = LeadHelper.smethod_1(leadPoint_3, checkLeadPointValidation_);
			}
			if (flag9)
			{
				flag9 = LeadStrategyHelper.smethod_69(leadPoint_3, !flag8);
				CAxisHelper.UpdateCAxisAngles(leadPoint_3);
				if (selectedLeadPoint_1.ChildLeadPoint.IsModified)
				{
					selectedLeadPoint_1.ChildLeadPoint.UpdateLeadObjectLength(selectedLeadPoint_1.ChildLeadPoint, selectedLeadPoint_1.IsLeadOutSelected ? selectedLeadPoint_1.ChildLeadPoint.LeadOutObject : selectedLeadPoint_1.ChildLeadPoint.LeadInObject, selectedLeadPoint_1.IsLeadOutSelected);
				}
			}
			if (flag9)
			{
				List<CAMShapeTool> ienumerable_3 = (from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
					where camshapeTool_0.UniqueID != selectedLeadPoint_1.LeadPoint.CamShape.UniqueID
					select camshapeTool_0).ToList();
				if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_3, ienumerable_3))
				{
					LeadHelper.WarnLeadIntersectsWithNestedShapes();
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
					});
					if (Class206.bool_3)
					{
						wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
						return true;
					}
					return false;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
				});
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
				return true;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
			});
			return false;
		}
		if (selectedLeadPoint_1.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
		{
			LeadPoint leadPoint_4 = selectedLeadPoint_1.ChildLeadPoint;
			bool flag10 = !(selectedLeadPoint_1.LeadPoint.OriginalDrawObject as CloseShapeTool).IsOuterShape;
			CloseShapeTool closeShapeTool3 = CutEdgeNotCutEdgeHelper.smethod_20(BevelCuttingType.Side, selectedLeadPoint_1.LeadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint);
			closeShapeTool3.IsOuterShape = !flag10;
			bool flag11;
			if (!(flag11 = method_1(closeShapeTool3, ref leadPoint_4, flag10, selectedLeadPoint_1.IsLeadOutSelected, wpfcamCanvas_0)))
			{
				LeadHelper.smethod_4(bool_2: true);
			}
			flag11 = true;
			if (flag11 = LeadHelper.smethod_1(leadPoint_4, checkLeadPointValidation_))
			{
				flag11 = LeadStrategyHelper.smethod_69(leadPoint_4, !flag10);
				CAxisHelper.UpdateCAxisAngles(leadPoint_4);
				if (selectedLeadPoint_1.ChildLeadPoint.IsModified)
				{
					selectedLeadPoint_1.ChildLeadPoint.UpdateLeadObjectLength(selectedLeadPoint_1.ChildLeadPoint, selectedLeadPoint_1.IsLeadOutSelected ? selectedLeadPoint_1.ChildLeadPoint.LeadOutObject : selectedLeadPoint_1.ChildLeadPoint.LeadInObject, selectedLeadPoint_1.IsLeadOutSelected);
				}
			}
			if (flag11)
			{
				List<CAMShapeTool> ienumerable_4 = (from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
					where camshapeTool_0.UniqueID != selectedLeadPoint_1.LeadPoint.CamShape.UniqueID
					select camshapeTool_0).ToList();
				if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_4, ienumerable_4))
				{
					LeadHelper.WarnLeadIntersectsWithNestedShapes();
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
					});
					if (Class206.bool_3)
					{
						wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
						return true;
					}
					return false;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
				});
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
				return true;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
			});
			return false;
		}
		if (selectedLeadPoint_1.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
		{
			List<CAMShapeTool> list_ = (from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
				where camshapeTool_0.UniqueID != selectedLeadPoint_1.LeadPoint.CamShape.UniqueID && camshapeTool_0.CommoncutGroupId != selectedLeadPoint_1.LeadPoint.CamShape.CommoncutGroupId
				select camshapeTool_0).ToList();
			bool flag12 = false;
			Tuple<bool, bool> tuple = LeadHelper.smethod_119(selectedLeadPoint_1.IsLeadOutSelected, selectedLeadPoint_1.LeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, selectedLeadPoint_1.ChildLeadPoint as AutoOrderedCommonCutLeadPoint, list_, ref flag12);
			if (tuple.Item1 && tuple.Item2)
			{
				if (selectedLeadPoint_1.ChildLeadPoint.IsModified)
				{
					selectedLeadPoint_1.ChildLeadPoint.UpdateLeadObjectLength(selectedLeadPoint_1.ChildLeadPoint, selectedLeadPoint_1.IsLeadOutSelected ? selectedLeadPoint_1.ChildLeadPoint.LeadOutObject : selectedLeadPoint_1.ChildLeadPoint.LeadInObject, selectedLeadPoint_1.IsLeadOutSelected);
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
				});
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
				return true;
			}
			if (!tuple.Item2)
			{
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
				});
				if (flag12)
				{
					LeadHelper.WarnLeadIntersectsWithNestedShapes();
					if (Class206.bool_3)
					{
						wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
						return true;
					}
					return false;
				}
				return false;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
			});
			return false;
		}
		if (!(selectedLeadPoint_1.OriginalLeadPoint is OpenShapeLeadPoint) && !(selectedLeadPoint_1.OriginalLeadPoint is MarkingShapeLeadPoint))
		{
			CloseShapeTool closeShapeTool_2 = CloseShapeTool.CreateCloseShapeFromShapes(selectedLeadPoint_1.LeadPoint.DrawObjects);
			bool flag13 = !(selectedLeadPoint_1.LeadPoint is OuterCloseShapeLeadPoint);
			LeadPoint leadPoint_5 = selectedLeadPoint_1.LeadPoint;
			bool flag14;
			if (flag14 = method_1(closeShapeTool_2, ref leadPoint_5, flag13, selectedLeadPoint_1.IsLeadOutSelected, wpfcamCanvas_0))
			{
				flag14 = LeadHelper.smethod_1(leadPoint_5, checkLeadPointValidation_);
			}
			if (flag14)
			{
				flag14 = LeadStrategyHelper.smethod_69(leadPoint_5, !flag13);
				CAxisHelper.UpdateCAxisAngles(leadPoint_5);
				if (selectedLeadPoint_1.LeadPoint.IsModified)
				{
					selectedLeadPoint_1.LeadPoint.UpdateLeadObjectLength(selectedLeadPoint_1.LeadPoint, selectedLeadPoint_1.IsLeadOutSelected ? selectedLeadPoint_1.LeadPoint.LeadOutObject : selectedLeadPoint_1.LeadPoint.LeadInObject, selectedLeadPoint_1.IsLeadOutSelected);
				}
			}
			if (flag14)
			{
				List<CAMShapeTool> ienumerable_5 = (from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
					where camshapeTool_0.UniqueID != selectedLeadPoint_1.LeadPoint.CamShape.UniqueID
					select camshapeTool_0).ToList();
				if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint_1.LeadPoint, ienumerable_5))
				{
					LeadHelper.WarnLeadIntersectsWithNestedShapes();
					wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
					{
						wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
					});
					if (Class206.bool_3)
					{
						wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
						return true;
					}
					return false;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
				});
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
				return true;
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
			});
			return false;
		}
		List<CAMShapeTool> ienumerable_6 = (from camshapeTool_0 in wpfcamCanvas_0.GetCurrentCamShapes()
			where camshapeTool_0.UniqueID != selectedLeadPoint_1.LeadPoint.CamShape.UniqueID
			select camshapeTool_0).ToList();
		if (LeadValidationHelper.CheckLeadPointCamShapeIntersection(selectedLeadPoint_1.LeadPoint, ienumerable_6))
		{
			LeadHelper.WarnLeadIntersectsWithNestedShapes();
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
			});
			if (Class206.bool_3)
			{
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
				return true;
			}
			return false;
		}
		wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
		{
			wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
		});
		wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.LeadPoint;
		return true;
	}

	private void method_21(WPFCamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_1, bool bool_4)
	{
		if (selectedLeadPoint_1 == null)
		{
			return;
		}
		if (bool_4)
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
			});
		}
		else
		{
			wpfcamCanvas_0.ToolPath[selectedLeadPoint_1.LeadPointIndex] = selectedLeadPoint_1.OriginalLeadPoint;
		}
	}

	private bool method_22(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0)
	{
		bool flag;
		if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint_0.OriginalSideCloseShape)))
		{
			flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(bevelCloseShapeLeadPoint_0.OriginalSideCloseShape, bevelCloseShapeLeadPoint_0.Type);
		}
		if (!flag)
		{
			flag = bevelCloseShapeLeadPoint_0.BevelLeadPoints.Count > 1;
		}
		return flag;
	}

	private bool method_23(LeadPoint leadPoint_4)
	{
		if (leadPoint_4 is MarkingShapeLeadPoint && !(leadPoint_4 is OpenShapeLeadPoint))
		{
			return false;
		}
		if (leadPoint_4 is CutEdgeNotCutEdgeCloseShapeLeadPoint && CommonCutHelper.HasCommonCut(leadPoint_4.OriginalDrawObject as CloseShapeTool))
		{
			return false;
		}
		return true;
	}

	public void ModifyLeadViaInputDialog(SelectedLeadPoint selectedLeadPoint_1)
	{
		if (selectedLeadPoint_1 == null || !method_24(selectedLeadPoint_1.OriginalLeadPoint))
		{
			return;
		}
		double num = method_25(selectedLeadPoint_1);
		if (!(num < 0.0))
		{
			mApplyOperationMode = LeadSelectionHelper.ShowSelectOperationDialog(mApplyOperationMode);
			if (CurrentCanvas.CurrentCommand is ModifyLeadParentCommand)
			{
				(CurrentCanvas.CurrentCommand as ModifyLeadParentCommand).SetOperationMode(mApplyOperationMode);
			}
			if (mApplyOperationMode != CommonEnums.ApplyOperationMode.Cancel)
			{
				method_26(selectedLeadPoint_1, num);
			}
		}
	}

	private bool method_24(LeadPoint leadPoint_4)
	{
		if (leadPoint_4 is CutEdgeNotCutEdgeCloseShapeLeadPoint && CommonCutHelper.HasCommonCut(leadPoint_4.OriginalDrawObject as CloseShapeTool))
		{
			return false;
		}
		return true;
	}

	private double method_25(SelectedLeadPoint selectedLeadPoint_1)
	{
		LeadLengthInputParam leadLengthInputParam = new LeadLengthInputParam();
		leadLengthInputParam.LeadInLength = ShapeHelper.smethod_86((selectedLeadPoint_1.OriginalChildLeadPoint == null) ? selectedLeadPoint_1.OriginalLeadPoint.LeadInObject : selectedLeadPoint_1.OriginalChildLeadPoint.LeadInObject).Round(2);
		LeadLengthInputParam object_ = leadLengthInputParam;
		FrmPropertyGridDialog frmPropertyGridDialog = new FrmPropertyGridDialog(CommonEnums.PropertyGridUserControlType.LeadLength, object_, useApplyButton: true);
		if (!frmPropertyGridDialog.ShowModal())
		{
			return -1.0;
		}
		return ((LeadLengthInputParam)frmPropertyGridDialog.GetModifiedData())?.LeadInLength ?? (-1.0);
	}

	private void method_26(SelectedLeadPoint selectedLeadPoint_1, double double_0)
	{
		if (!(CurrentCanvas is WPFCamCanvas wPFCamCanvas))
		{
			return;
		}
		LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
		LeadHelper.SetLeadValidationParameters();
		wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		method_27(selectedLeadPoint_1, double_0);
		switch (mApplyOperationMode)
		{
		case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
			method_20(wPFCamCanvas, selectedLeadPoint_1);
			break;
		case CommonEnums.ApplyOperationMode.SamePositionParts:
			if (method_20(wPFCamCanvas, selectedLeadPoint_1))
			{
				bool flag2 = false;
				if (selectedLeadPoint_1.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
				{
					flag2 = (selectedLeadPoint_1.OriginalLeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
				}
				if (!flag2)
				{
					method_28(wPFCamCanvas, selectedLeadPoint_1, bool_4: true, double_0);
				}
				else
				{
					method_29(wPFCamCanvas, selectedLeadPoint_1, bool_4: true, double_0);
				}
			}
			break;
		case CommonEnums.ApplyOperationMode.AllIdenticalParts:
			if (method_20(wPFCamCanvas, selectedLeadPoint_1))
			{
				bool flag = false;
				if (selectedLeadPoint_1.OriginalLeadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
				{
					flag = (selectedLeadPoint_1.OriginalLeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).IsSliceCut;
				}
				if (!flag)
				{
					method_28(wPFCamCanvas, selectedLeadPoint_1, bool_4: false, double_0);
				}
				else
				{
					method_29(wPFCamCanvas, selectedLeadPoint_1, bool_4: false, double_0);
				}
			}
			break;
		}
		wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private bool method_27(SelectedLeadPoint selectedLeadPoint_1, double double_0)
	{
		if (selectedLeadPoint_1 != null && selectedLeadPoint_1.LeadPointIndex != -1)
		{
			double num = -1.0;
			if (selectedLeadPoint_1.LeadObject is ArcTool)
			{
				if (!(selectedLeadPoint_1.LeadObject is ArcTool arcTool))
				{
					return false;
				}
				ArcParameter arcParameter = arcTool.ArcParam.CloneParameter() as ArcParameter;
				if (double_0.EqualsInPrecision4(0.0))
				{
					if (!selectedLeadPoint_1.IsLeadOutSelected)
					{
						ArcParameter arcParameter2 = new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndPoint, arcParameter.EndPoint, arcParameter.Direction);
						arcParameter2.Bevel = BevelShapeHelper.CloneBevelParameters(arcTool.ArcParam.Bevel);
						arcParameter = arcParameter2;
					}
				}
				else
				{
					double arcSweepAngle = ArcHelper.GetArcSweepAngle(arcParameter.Radius, double_0);
					if (!selectedLeadPoint_1.IsLeadOutSelected)
					{
						double double_1 = arcParameter.EndAngle - arcSweepAngle;
						UnitPoint a = CircleHelper.PointOnCircle(arcParameter.CenterPoint, arcParameter.Radius, ConversionHelper.DegressToRadians(double_1));
						ArcParameter arcParameter3 = new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, a, arcParameter.EndPoint, arcParameter.Direction);
						arcParameter3.Bevel = BevelShapeHelper.CloneBevelParameters(arcTool.ArcParam.Bevel);
						arcParameter = arcParameter3;
					}
				}
				selectedLeadPoint_1.LeadObject.ShapeParam = arcParameter;
			}
			else
			{
				if (!(selectedLeadPoint_1.LeadObject is LineTool lineTool))
				{
					return false;
				}
				LineParameter lineParameter = lineTool.LineParam.CloneParameter() as LineParameter;
				if (lineParameter.Length.GreaterThanInP4(0.0))
				{
					num = LineHelper.LineAngle(lineParameter.StartPoint, lineParameter.EndPoint);
				}
				else
				{
					num = ((selectedLeadPoint_1.ChildLeadPoint == null) ? selectedLeadPoint_1.LeadPoint.PreviousLeadInObjectAngle : selectedLeadPoint_1.ChildLeadPoint.PreviousLeadInObjectAngle);
				}
				if (double_0.EqualsInPrecision4(0.0))
				{
					if (!selectedLeadPoint_1.IsLeadOutSelected)
					{
						lineParameter.StartPoint = lineParameter.EndPoint;
					}
				}
				else if (!selectedLeadPoint_1.IsLeadOutSelected)
				{
					UnitPoint startPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(num + 180.0), double_0, bool_0: false);
					lineParameter.StartPoint = startPoint;
				}
				selectedLeadPoint_1.LeadObject.ShapeParam = lineParameter;
			}
			if (selectedLeadPoint_1.IsLeadOutSelected)
			{
				if (!(selectedLeadPoint_1.OriginalLeadPoint is BevelCloseShapeLeadPoint) && !(selectedLeadPoint_1.OriginalLeadPoint is LastCutCloseShapeLeadPoint) && !(selectedLeadPoint_1.OriginalLeadPoint is MicroJointCloseShapeLeadPoint) && !(selectedLeadPoint_1.OriginalLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint))
				{
					selectedLeadPoint_1.LeadPoint.LeadOutObject = selectedLeadPoint_1.LeadObject;
					selectedLeadPoint_1.LeadPoint.LeadOutLength = double_0;
				}
				else
				{
					selectedLeadPoint_1.ChildLeadPoint.LeadOutObject = selectedLeadPoint_1.LeadObject;
					selectedLeadPoint_1.ChildLeadPoint.LeadOutLength = double_0;
				}
			}
			else if (LeadHelper.smethod_111(selectedLeadPoint_1.OriginalLeadPoint))
			{
				if (num != -1.0)
				{
					selectedLeadPoint_1.ChildLeadPoint.PreviousLeadInObjectAngle = num;
				}
				selectedLeadPoint_1.ChildLeadPoint.LeadInObject = selectedLeadPoint_1.LeadObject;
				selectedLeadPoint_1.ChildLeadPoint.LeadInLength = double_0;
				method_33(selectedLeadPoint_1.ChildLeadPoint, CurrentCanvas.ConfigurationSettings);
			}
			else
			{
				if (num != -1.0)
				{
					selectedLeadPoint_1.LeadPoint.PreviousLeadInObjectAngle = num;
				}
				selectedLeadPoint_1.LeadPoint.LeadInObject = selectedLeadPoint_1.LeadObject;
				selectedLeadPoint_1.LeadPoint.LeadInLength = double_0;
				method_33(selectedLeadPoint_1.LeadPoint, CurrentCanvas.ConfigurationSettings);
			}
			if (LeadHelper.smethod_111(selectedLeadPoint_1.OriginalLeadPoint))
			{
				selectedLeadPoint_1.ChildLeadPoint.IsModified = true;
			}
			else
			{
				selectedLeadPoint_1.LeadPoint.IsModified = true;
			}
			return true;
		}
		return false;
	}

	private void method_28(WPFCamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_1, bool bool_4, double double_0)
	{
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		CAMShapeTool camShape = selectedLeadPoint_1.OriginalLeadPoint.CamShape;
		CloseShapeTool closeShapeTool_ = selectedLeadPoint_1.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
		List<CloseShapeTool> list = null;
		if (selectedLeadPoint_1.OriginalLeadPoint is OpenShapeLeadPoint)
		{
			list = ShapeHelper.smethod_74(selectedLeadPoint_1.Type, closeShapeTool_, camShape.CAMShapeParam.OpenShapes);
		}
		else
		{
			list = ((!(selectedLeadPoint_1.OriginalLeadPoint is MarkingShapeLeadPoint)) ? ShapeHelper.smethod_72(camShape, closeShapeTool_, selectedLeadPoint_1.Type) : ShapeHelper.smethod_74(selectedLeadPoint_1.Type, closeShapeTool_, camShape.CAMShapeParam.MarkingShapes));
		}
		method_32(wpfcamCanvas_0, toolPath, list, selectedLeadPoint_1, double_0);
		foreach (LeadPoint item in toolPath.ToList())
		{
			if (smethod_0(selectedLeadPoint_1, item, bool_4))
			{
				item.CamShape.UpdateMeasurementsAndLocation();
				SelectedLeadPoint selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_1, item, toolPath, wpfcamCanvas_0);
				if (selectedLeadPoint != null && !selectedLeadPoint.LeadPointIndex.Equals(-1) && method_27(selectedLeadPoint, double_0))
				{
					method_20(wpfcamCanvas_0, selectedLeadPoint);
					List<CloseShapeTool> list2 = null;
					if (selectedLeadPoint_1.OriginalLeadPoint is OpenShapeLeadPoint)
					{
						list2 = ShapeHelper.smethod_77(selectedLeadPoint_1.Type, list, item.CamShape.CAMShapeParam.OpenShapes);
					}
					else
					{
						list2 = ((!(selectedLeadPoint_1.OriginalLeadPoint is MarkingShapeLeadPoint)) ? ShapeHelper.smethod_75(item.CamShape, list, selectedLeadPoint_1.Type) : ShapeHelper.smethod_77(selectedLeadPoint_1.Type, list, item.CamShape.CAMShapeParam.MarkingShapes));
					}
					method_32(wpfcamCanvas_0, toolPath, list2, selectedLeadPoint_1, double_0);
					ShapeHelper.smethod_79(list2);
				}
			}
		}
		ShapeHelper.smethod_79(list);
	}

	private void method_29(WPFCamCanvas wpfcamCanvas_0, SelectedLeadPoint selectedLeadPoint_1, bool bool_4, double double_0)
	{
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		CAMShapeTool camShape = selectedLeadPoint_1.OriginalLeadPoint.CamShape;
		List<AutoOrderedCommonCutCloseShapeLeadPoint> source = (from autoOrderedCommonCutCloseShapeLeadPoint_0 in toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()
			where autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut
			select autoOrderedCommonCutCloseShapeLeadPoint_0).ToList();
		List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list = (from autoOrderedCommonCutCloseShapeLeadPoint_0 in source
			group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId into igrouping_0
			select igrouping_0.ToList()).ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<CAMShapeTool> list_ = wpfcamCanvas_0.GetCamShapes().ToList();
		AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = selectedLeadPoint_1.LeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
		AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = selectedLeadPoint_1.ChildLeadPoint as AutoOrderedCommonCutLeadPoint;
		_ = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
		if (!autoOrderedCommonCutLeadPoint.IsOuterLead)
		{
			List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list2 = new List<Tuple<AutoOrderedCommonCutLeadPoint, int>>();
			for (int num = 0; num < autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Count; num++)
			{
				AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[num];
				if (autoOrderedCommonCutLeadPoint2 != null && autoOrderedCommonCutLeadPoint2 != autoOrderedCommonCutLeadPoint && autoOrderedCommonCutLeadPoint2.IsOuterLead == autoOrderedCommonCutLeadPoint.IsOuterLead)
				{
					CloseShapeTool closeShapeTool = autoOrderedCommonCutLeadPoint2.OriginalSideCloseShape;
					if (closeShapeTool == null)
					{
						closeShapeTool = autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool;
					}
					if (closeShapeTool != null && ShapeHelper.smethod_95(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool))
					{
						list2.Add(Tuple.Create(autoOrderedCommonCutLeadPoint2, num));
					}
				}
			}
			if (list2 != null && list2.Count > 0)
			{
				method_30(selectedLeadPoint_1.IsLeadOutSelected, selectedLeadPoint_1.LeadPointIndex, wpfcamCanvas_0, selectedLeadPoint_1.OriginalLeadPoint as AutoOrderedCommonCutCloseShapeLeadPoint, autoOrderedCommonCutCloseShapeLeadPoint, selectedLeadPoint_1.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, list2, toolPath, list_, double_0);
			}
		}
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			List<AutoOrderedCommonCutCloseShapeLeadPoint> list3 = list[num2];
			if (list3 == null || list3.Count == 0)
			{
				continue;
			}
			AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint2 = list3.FirstOrDefault();
			if (autoOrderedCommonCutCloseShapeLeadPoint2 == null || camShape.CommoncutGroupId == autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.CommoncutGroupId || (autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.UniqueID != camShape.UniqueID && autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.Id != camShape.Id && Convert.ToString(autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.Data) != Convert.ToString(camShape.Data)))
			{
				continue;
			}
			int num3 = toolPath.IndexOf(autoOrderedCommonCutCloseShapeLeadPoint2);
			if (num3 < 0 || (bool_4 && !ShapeHelper.smethod_93(camShape, autoOrderedCommonCutCloseShapeLeadPoint2.CamShape)) || !(autoOrderedCommonCutCloseShapeLeadPoint2.Clone() is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint3))
			{
				continue;
			}
			autoOrderedCommonCutCloseShapeLeadPoint3.CamShape.UpdateMeasurementsAndLocation();
			List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list4 = new List<Tuple<AutoOrderedCommonCutLeadPoint, int>>();
			for (int num4 = 0; num4 < autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints.Count; num4++)
			{
				AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint3 = autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints[num4];
				if (autoOrderedCommonCutLeadPoint3 != null && autoOrderedCommonCutLeadPoint.IsOuterLead == autoOrderedCommonCutLeadPoint3.IsOuterLead)
				{
					CloseShapeTool closeShapeTool2 = autoOrderedCommonCutLeadPoint3.OriginalSideCloseShape;
					if (closeShapeTool2 == null)
					{
						closeShapeTool2 = autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool;
					}
					if (closeShapeTool2 != null && ShapeHelper.smethod_95(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool))
					{
						list4.Add(Tuple.Create(autoOrderedCommonCutLeadPoint3, num4));
					}
				}
			}
			if (list4 != null && list4.Count != 0)
			{
				method_30(selectedLeadPoint_1.IsLeadOutSelected, num3, wpfcamCanvas_0, autoOrderedCommonCutCloseShapeLeadPoint2, autoOrderedCommonCutCloseShapeLeadPoint3, selectedLeadPoint_1.OriginalChildLeadPoint, autoOrderedCommonCutLeadPoint, list4, toolPath, list_, double_0);
			}
		}
	}

	private bool method_30(bool bool_4, int int_2, WPFCamCanvas wpfcamCanvas_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_1, LeadPoint leadPoint_4, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0, List<Tuple<AutoOrderedCommonCutLeadPoint, int>> list_0, ToolPath toolPath_0, List<CAMShapeTool> list_1, double double_0)
	{
		if (autoOrderedCommonCutCloseShapeLeadPoint_1 != null && leadPoint_4 != null && autoOrderedCommonCutLeadPoint_0 != null && list_0 != null)
		{
			bool flag = false;
			int num = 0;
			while (true)
			{
				if (num < list_0.Count)
				{
					int item = list_0[num].Item2;
					AutoOrderedCommonCutLeadPoint item2 = list_0[num].Item1;
					if (method_31(bool_4, item2, double_0))
					{
						Tuple<bool, bool> tuple = LeadHelper.smethod_119(bool_4, autoOrderedCommonCutCloseShapeLeadPoint_1, item2, list_1, ref flag);
						if (!tuple.Item1 || !tuple.Item2)
						{
							break;
						}
						autoOrderedCommonCutCloseShapeLeadPoint_1.AutoOrderedCommonCutLeadPoints.RemoveAt(item);
						autoOrderedCommonCutCloseShapeLeadPoint_1.AutoOrderedCommonCutLeadPoints.Insert(item, item2);
						num++;
						continue;
					}
					return false;
				}
				wpfcamCanvas_0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					toolPath_0[int_2] = autoOrderedCommonCutCloseShapeLeadPoint_0;
				});
				toolPath_0[int_2] = autoOrderedCommonCutCloseShapeLeadPoint_1;
				return true;
			}
			return false;
		}
		return false;
	}

	private bool method_31(bool bool_4, LeadPoint leadPoint_4, double double_0)
	{
		double num = -1.0;
		IDrawObject drawObject = (bool_4 ? leadPoint_4.LeadOutObject : leadPoint_4.LeadInObject);
		if (drawObject is ArcTool)
		{
			if (!(drawObject is ArcTool arcTool))
			{
				return false;
			}
			ArcParameter arcParameter = arcTool.ArcParam.CloneParameter() as ArcParameter;
			if (double_0.EqualsInPrecision4(0.0))
			{
				if (!bool_4)
				{
					ArcParameter arcParameter2 = new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.EndPoint, arcParameter.EndPoint, arcParameter.Direction);
					arcParameter2.Bevel = BevelShapeHelper.CloneBevelParameters(arcTool.ArcParam.Bevel);
					arcParameter = arcParameter2;
				}
			}
			else
			{
				double arcSweepAngle = ArcHelper.GetArcSweepAngle(arcParameter.Radius, double_0);
				if (!bool_4)
				{
					double double_1 = arcParameter.EndAngle - arcSweepAngle;
					UnitPoint a = CircleHelper.PointOnCircle(arcParameter.CenterPoint, arcParameter.Radius, ConversionHelper.DegressToRadians(double_1));
					ArcParameter arcParameter3 = new ArcParameter(arcParameter.CenterPoint, arcParameter.Radius, a, arcParameter.EndPoint, arcParameter.Direction);
					arcParameter3.Bevel = BevelShapeHelper.CloneBevelParameters(arcTool.ArcParam.Bevel);
					arcParameter = arcParameter3;
				}
			}
			drawObject.ShapeParam = arcParameter;
		}
		else
		{
			if (!(drawObject is LineTool lineTool))
			{
				return false;
			}
			LineParameter lineParameter = lineTool.LineParam.CloneParameter() as LineParameter;
			num = ((!lineParameter.Length.GreaterThanInP4(0.0)) ? (leadPoint_4?.PreviousLeadInObjectAngle ?? leadPoint_4.PreviousLeadInObjectAngle) : LineHelper.LineAngle(lineParameter.StartPoint, lineParameter.EndPoint));
			if (double_0.EqualsInPrecision4(0.0))
			{
				if (!bool_4)
				{
					lineParameter.StartPoint = lineParameter.EndPoint;
				}
			}
			else if (!bool_4)
			{
				UnitPoint startPoint = HitUtil.LineEndpointFloating(lineParameter.EndPoint, ConversionHelper.DegressToRadians(num + 180.0), double_0, bool_0: false);
				lineParameter.StartPoint = startPoint;
			}
			drawObject.ShapeParam = lineParameter;
		}
		if (bool_4)
		{
			leadPoint_4.LeadOutObject = drawObject;
			leadPoint_4.LeadOutLength = double_0;
		}
		else
		{
			leadPoint_4.LeadInObject = drawObject;
			leadPoint_4.LeadInLength = double_0;
			method_33(leadPoint_4, CurrentCanvas.ConfigurationSettings);
		}
		return true;
	}

	private void method_32(WPFCamCanvas wpfcamCanvas_0, ToolPath toolPath_0, List<CloseShapeTool> list_0, SelectedLeadPoint selectedLeadPoint_1, double double_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		foreach (CloseShapeTool item in list_0)
		{
			LeadPoint leadPoint = toolPath_0.FindLeadPointByCloseShapeID(item.Id, selectedLeadPoint_1.Type);
			if (leadPoint != null)
			{
				SelectedLeadPoint selectedLeadPoint = LeadSelectionHelper.ConvertLeadPointToSelectedLeadPoint(selectedLeadPoint_1, leadPoint, toolPath_0, wpfcamCanvas_0);
				if (selectedLeadPoint != null && method_27(selectedLeadPoint, double_0))
				{
					method_20(wpfcamCanvas_0, selectedLeadPoint);
				}
			}
		}
	}

	private static bool smethod_0(SelectedLeadPoint selectedLeadPoint_1, LeadPoint leadPoint_4, bool bool_4)
	{
		if (leadPoint_4 == null)
		{
			return false;
		}
		if (leadPoint_4 is OriginLeadPoint)
		{
			return false;
		}
		if (leadPoint_4 is RemnantLeadPoint)
		{
			return false;
		}
		if (selectedLeadPoint_1.Type != leadPoint_4.Type)
		{
			return false;
		}
		if (LeadHelper.smethod_89(selectedLeadPoint_1.OriginalLeadPoint) != LeadHelper.smethod_89(leadPoint_4))
		{
			return false;
		}
		CAMShapeTool camShape = selectedLeadPoint_1.OriginalLeadPoint.CamShape;
		CloseShapeTool closeShapeTool = selectedLeadPoint_1.OriginalLeadPoint.OriginalDrawObject as CloseShapeTool;
		if (camShape == leadPoint_4.CamShape)
		{
			return false;
		}
		if (bool_4)
		{
			double double_ = leadPoint_4.CamShape.RotationAngle + leadPoint_4.CamShape.RotationAngleAdjusted;
			double double_2 = camShape.RotationAngle + camShape.RotationAngleAdjusted;
			bool flag = double_.EqualsInPrecision4Rounded(double_2);
			_ = leadPoint_4.CamShape.RotationAngle % 360.0;
			_ = camShape.RotationAngle % 360.0;
			if (!flag)
			{
				return false;
			}
		}
		CloseShapeTool closeShapeTool2 = leadPoint_4.OriginalDrawObject as CloseShapeTool;
		if (!(closeShapeTool2.FamilyId == closeShapeTool.FamilyId))
		{
			return false;
		}
		return true;
	}

	private void method_33(LeadPoint leadPoint_4, Configuration configuration_0)
	{
		if (LeadHelper.smethod_108(leadPoint_4))
		{
			if (configuration_0 == null)
			{
				configuration_0 = Configuration.GetConfiguration();
			}
			LeadHelper.smethod_110(leadPoint_4, Class208.smethod_1(configuration_0, leadPoint_4.IsOuterLead), configuration_0.IsLaserMachine);
		}
	}

	[CompilerGenerated]
	private static bool smethod_1(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
	{
		return autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut;
	}

	[CompilerGenerated]
	private static int smethod_2(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
	{
		return autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId;
	}

	[CompilerGenerated]
	private static List<AutoOrderedCommonCutCloseShapeLeadPoint> smethod_3(IGrouping<int, AutoOrderedCommonCutCloseShapeLeadPoint> igrouping_0)
	{
		return igrouping_0.ToList();
	}

	[CompilerGenerated]
	private static bool smethod_4(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
	{
		return autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut;
	}

	[CompilerGenerated]
	private static int smethod_5(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
	{
		return autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId;
	}

	[CompilerGenerated]
	private static List<AutoOrderedCommonCutCloseShapeLeadPoint> smethod_6(IGrouping<int, AutoOrderedCommonCutCloseShapeLeadPoint> igrouping_0)
	{
		return igrouping_0.ToList();
	}
}
