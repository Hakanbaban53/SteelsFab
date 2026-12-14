using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.Command;

public class MoveLeadCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2084
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<AutoOrderedCommonCutCloseShapeLeadPoint> list_0)
		{
			return list_0?.Exists((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape == camshapeTool_0) ?? false;
		}

		public bool method_1(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
		{
			return autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape == camshapeTool_0;
		}

		public bool method_2(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
		{
			return autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape == camshapeTool_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2085
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(List<AutoOrderedCommonCutCloseShapeLeadPoint> list_0)
		{
			return list_0?.Exists((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId == camshapeTool_0.CommoncutGroupId) ?? false;
		}

		public bool method_1(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
		{
			return autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId == camshapeTool_0.CommoncutGroupId;
		}

		public bool method_2(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
		{
			return autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId == camshapeTool_0.CommoncutGroupId;
		}
	}

	private CommonEnums.ApplyOperationMode applyOperationMode_0 = CommonEnums.ApplyOperationMode.OnlyCurrentPart;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_0;

	[CompilerGenerated]
	private static Func<AutoOrderedCommonCutCloseShapeLeadPoint, bool> func_1;

	[CompilerGenerated]
	private static Func<AutoOrderedCommonCutCloseShapeLeadPoint, bool> func_2;

	[CompilerGenerated]
	private static Func<AutoOrderedCommonCutCloseShapeLeadPoint, int> func_3;

	[CompilerGenerated]
	private static Func<IGrouping<int, AutoOrderedCommonCutCloseShapeLeadPoint>, List<AutoOrderedCommonCutCloseShapeLeadPoint>> func_4;

	[CompilerGenerated]
	private static Func<AutoOrderedCommonCutCloseShapeLeadPoint, int> func_5;

	[CompilerGenerated]
	private static Func<IGrouping<int, AutoOrderedCommonCutCloseShapeLeadPoint>, List<AutoOrderedCommonCutCloseShapeLeadPoint>> func_6;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_7;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_8;

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseDown && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			method_1(mousePoint);
		}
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

	public MoveLeadCommand()
	{
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
	}

	public MoveLeadCommand(CommonEnums.ApplyOperationMode applyOperationMode_1)
	{
		applyOperationMode_0 = applyOperationMode_1;
	}

	private void method_0(UnitPoint unitPoint_1)
	{
		bool bool_ = true;
		WPFCamCanvas wPFCamCanvas = (WPFCamCanvas)CurrentCanvas;
		if (wPFCamCanvas.CurrentShape != CommonEnums.eShape.LeadInLeadOut)
		{
			return;
		}
		ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wPFCamCanvas, unitPoint_1, bool_0: false);
		if (@class == null || @class.BevelCuttingType_0 != BevelCuttingType.Side)
		{
			return;
		}
		IDrawObject iDrawObject_ = @class.IDrawObject_0;
		CAMShapeTool cAMShapeTool_ = @class.CAMShapeTool_0;
		bool boolean_ = @class.Boolean_0;
		LeadPoint leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(iDrawObject_);
		if (leadPoint == null)
		{
			leadPoint = wPFCamCanvas.ToolPath.FindSlicingLeadPoint(cAMShapeTool_);
		}
		if (leadPoint == null || leadPoint is RemnantLeadPoint || leadPoint is MicroJointCloseShapeLeadPoint || leadPoint is OpenShapeLeadPoint || leadPoint is MarkingShapeLeadPoint || leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint || leadPoint.Type != BevelCuttingType.Side)
		{
			return;
		}
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
		applyOperationMode_0 = LeadSelectionHelper.ShowSelectOperationDialog(applyOperationMode_0);
		if (CurrentCanvas.CurrentCommand is ModifyLeadParentCommand)
		{
			(CurrentCanvas.CurrentCommand as ModifyLeadParentCommand).SetOperationMode(applyOperationMode_0);
		}
		if (applyOperationMode_0 == CommonEnums.ApplyOperationMode.Cancel)
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
			return;
		}
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
		LeadHelper.SetLeadValidationParameters();
		wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		switch (applyOperationMode_0)
		{
		case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
			method_2(wPFCamCanvas, cAMShapeTool_, iDrawObject_, unitPoint_1, boolean_, ref bool_);
			break;
		case CommonEnums.ApplyOperationMode.SamePositionParts:
			method_4(wPFCamCanvas, cAMShapeTool_, iDrawObject_, unitPoint_1, @class.Boolean_0, bool_4: true);
			break;
		case CommonEnums.ApplyOperationMode.AllIdenticalParts:
			method_4(wPFCamCanvas, cAMShapeTool_, iDrawObject_, unitPoint_1, @class.Boolean_0, bool_4: false);
			break;
		}
		wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private void method_1(UnitPoint unitPoint_1)
	{
		bool bool_ = true;
		WPFCamCanvas wPFCamCanvas = (WPFCamCanvas)CurrentCanvas;
		if (wPFCamCanvas.CurrentShape != CommonEnums.eShape.LeadInLeadOut)
		{
			return;
		}
		ShapeFinder.Class2133 @class = ShapeFinder.smethod_9(wPFCamCanvas, unitPoint_1);
		if (@class == null)
		{
			return;
		}
		IDrawObject idrawObject_ = @class.IDrawObject_0;
		CAMShapeTool cAMShapeTool_ = @class.CAMShapeTool_0;
		bool boolean_ = @class.Boolean_0;
		LeadPoint leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(idrawObject_);
		if (leadPoint == null)
		{
			leadPoint = wPFCamCanvas.ToolPath.FindSlicingLeadPoint(cAMShapeTool_);
		}
		if (leadPoint == null && @class.BevelCuttingType_0 != BevelCuttingType.Side && @class.IDrawObject_1 != null)
		{
			leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(@class.IDrawObject_1);
			if (leadPoint != null)
			{
				idrawObject_ = @class.IDrawObject_1;
			}
		}
		if (!method_8(leadPoint))
		{
			return;
		}
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
		applyOperationMode_0 = LeadSelectionHelper.ShowSelectOperationDialog(applyOperationMode_0);
		if (CurrentCanvas.CurrentCommand is ModifyLeadParentCommand)
		{
			(CurrentCanvas.CurrentCommand as ModifyLeadParentCommand).SetOperationMode(applyOperationMode_0);
		}
		if (applyOperationMode_0 == CommonEnums.ApplyOperationMode.Cancel)
		{
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
			return;
		}
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
		LeadHelper.SetLeadValidationParameters();
		wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		switch (applyOperationMode_0)
		{
		case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
			method_2(wPFCamCanvas, cAMShapeTool_, idrawObject_, unitPoint_1, boolean_, ref bool_);
			break;
		case CommonEnums.ApplyOperationMode.SamePositionParts:
			method_4(wPFCamCanvas, cAMShapeTool_, idrawObject_, unitPoint_1, @class.Boolean_0, bool_4: true);
			break;
		case CommonEnums.ApplyOperationMode.AllIdenticalParts:
			method_4(wPFCamCanvas, cAMShapeTool_, idrawObject_, unitPoint_1, @class.Boolean_0, bool_4: false);
			break;
		}
		wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		CAxisHelper.ShowInvalidCAxisWarningMessage(wPFCamCanvas);
	}

	private bool method_2(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, IDrawObject idrawObject_0, UnitPoint unitPoint_1, bool bool_3, ref bool bool_4)
	{
		return LeadHelper.MoveLeadPointManually(idrawObject_0, camshapeTool_0, unitPoint_1, wpfcamCanvas_0, bool_3, ref bool_4);
	}

	private void method_3(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, IDrawObject idrawObject_0, UnitPoint unitPoint_1, bool bool_3)
	{
		Configuration configuration = Configuration.GetConfiguration();
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		bool flag = !(idrawObject_0 is CloseShapeTool);
		LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
		camshapeTool_0.UpdateMeasurementsAndLocation();
		UnitPoint centerOfGravityPoint = camshapeTool_0.CenterOfGravityPoint;
		UnitPoint unitPoint = UnitPoint.Empty;
		UnitPoint unitPoint2 = UnitPoint.Empty;
		UnitPoint unitPoint3 = UnitPoint.Empty;
		UnitPoint unitPoint4 = UnitPoint.Empty;
		double num = 0.0;
		if (camshapeTool_0.RotationAngle != 0.0)
		{
			num = camshapeTool_0.RotationAngle;
			unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.FirstRotation - num);
			unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.SecondRotation - num);
			unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
			unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.FourthRotation - num);
		}
		else
		{
			switch (camshapeTool_0.Rotation)
			{
			case 0:
			case 1:
				num = configuration.FirstRotation;
				unitPoint = unitPoint_1;
				unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
				unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
				unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
				break;
			case 2:
				num = configuration.SecondRotation;
				unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
				unitPoint2 = unitPoint_1;
				unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
				unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
				break;
			case 3:
				num = configuration.ThirdRotation;
				unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
				unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
				unitPoint3 = unitPoint_1;
				unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
				break;
			case 4:
				num = configuration.FourthRotation;
				unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
				unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
				unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
				unitPoint4 = unitPoint_1;
				break;
			}
		}
		List<CloseShapeTool> list = null;
		if (!flag && idrawObject_0 is CloseShapeTool)
		{
			CloseShapeTool closeShapeTool_ = idrawObject_0 as CloseShapeTool;
			list = ShapeHelper.smethod_72(camshapeTool_0, closeShapeTool_, BevelCuttingType.Side);
			method_7(wpfcamCanvas_0, toolPath, list, closeShapeTool_, unitPoint_1, leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
		}
		for (int i = 1; i < toolPath.Count && leadPointValidityInput.IsAllowedToContinue; i++)
		{
			LeadPoint leadPoint = toolPath[i];
			if (!method_8(leadPoint) || (leadPoint.CamShape.UniqueID != camshapeTool_0.UniqueID && leadPoint.CamShape.Id != camshapeTool_0.Id && Convert.ToString(leadPoint.CamShape.Data) != Convert.ToString(camshapeTool_0.Data)))
			{
				continue;
			}
			if (bool_3)
			{
				double double_ = leadPoint.CamShape.RotationAngle % 360.0;
				double double_2 = camshapeTool_0.RotationAngle % 360.0;
				if (!double_.EqualsInPrecision(double_2, 1.0))
				{
					continue;
				}
			}
			bool flag2;
			if (!(flag2 = LeadHelper.IsSliceCutLeadPoint(leadPoint)) && !(leadPoint.OriginalDrawObject.FamilyId == idrawObject_0.FamilyId))
			{
				continue;
			}
			int num2 = toolPath.FindLeadPointIndex(leadPoint.OriginalDrawObject);
			if (num2 == -1)
			{
				continue;
			}
			leadPoint.CamShape.UpdateMeasurementsAndLocation();
			UnitPoint centerOfGravityPoint2 = leadPoint.CamShape.CenterOfGravityPoint;
			UnitPoint unitPoint_2 = UnitPoint.Empty;
			if (camshapeTool_0 == leadPoint.CamShape)
			{
				unitPoint_2 = unitPoint_1;
			}
			else if (leadPoint.CamShape.RotationAngle != 0.0)
			{
				UnitPoint rotatedPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, leadPoint.CamShape.RotationAngle - num);
				unitPoint_2 = centerOfGravityPoint2 + (rotatedPoint - centerOfGravityPoint);
			}
			else
			{
				switch (leadPoint.CamShape.Rotation)
				{
				case 0:
				case 1:
					unitPoint_2 = centerOfGravityPoint2 + (unitPoint - centerOfGravityPoint);
					break;
				case 2:
					unitPoint_2 = centerOfGravityPoint2 + (unitPoint2 - centerOfGravityPoint);
					break;
				case 3:
					unitPoint_2 = centerOfGravityPoint2 + (unitPoint3 - centerOfGravityPoint);
					break;
				case 4:
					unitPoint_2 = centerOfGravityPoint2 + (unitPoint4 - centerOfGravityPoint);
					break;
				}
			}
			if (flag && leadPoint is CommonCutLeadPoint)
			{
				method_2(wpfcamCanvas_0, leadPoint.CamShape, leadPoint.OriginalDrawObject, unitPoint_2, bool_3: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
			}
			else if (leadPoint is CommonCutLeadPoint)
			{
				method_2(wpfcamCanvas_0, leadPoint.CamShape, leadPoint.CamShape.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_2, bool_3: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
			}
			else if (flag2)
			{
				unitPoint_2 = unitPoint_1;
				method_2(wpfcamCanvas_0, leadPoint.CamShape, leadPoint.CamShape.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_2, bool_3: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
			}
			else if (idrawObject_0 is CloseShapeTool)
			{
				bool bool_4 = !(idrawObject_0 is CloseShapeTool) || !(idrawObject_0 as CloseShapeTool).IsOuterShape;
				method_2(wpfcamCanvas_0, leadPoint.CamShape, leadPoint.OriginalDrawObject, unitPoint_2, bool_4, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
			}
			if (list != null)
			{
				List<CloseShapeTool> list_ = ShapeHelper.smethod_75(leadPoint.CamShape, list, BevelCuttingType.Side);
				CloseShapeTool closeShapeTool_2 = leadPoint.OriginalDrawObject as CloseShapeTool;
				method_7(wpfcamCanvas_0, toolPath, list_, closeShapeTool_2, unitPoint_2, leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
				ShapeHelper.smethod_79(list_);
			}
		}
		ShapeHelper.smethod_79(list);
	}

	private void method_4(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, IDrawObject idrawObject_0, UnitPoint unitPoint_1, bool bool_3, bool bool_4)
	{
		Configuration configuration = Configuration.GetConfiguration();
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
		bool flag = camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
		camshapeTool_0.UpdateMeasurementsAndLocation();
		UnitPoint centerOfGravityPoint = camshapeTool_0.CenterOfGravityPoint;
		UnitPoint unitPoint = UnitPoint.Empty;
		UnitPoint unitPoint2 = UnitPoint.Empty;
		UnitPoint unitPoint3 = UnitPoint.Empty;
		UnitPoint unitPoint4 = UnitPoint.Empty;
		double num = 0.0;
		if (camshapeTool_0.RotationAngle != 0.0)
		{
			num = camshapeTool_0.RotationAngle;
			unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.FirstRotation - num);
			unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.SecondRotation - num);
			unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
			unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.FourthRotation - num);
		}
		else
		{
			switch (camshapeTool_0.Rotation)
			{
			case 0:
			case 1:
				num = configuration.FirstRotation;
				unitPoint = unitPoint_1;
				unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
				unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
				unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
				break;
			case 2:
				num = configuration.SecondRotation;
				unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
				unitPoint2 = unitPoint_1;
				unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
				unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
				break;
			case 3:
				num = configuration.ThirdRotation;
				unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
				unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
				unitPoint3 = unitPoint_1;
				unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
				break;
			case 4:
				num = configuration.FourthRotation;
				unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
				unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
				unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
				unitPoint4 = unitPoint_1;
				break;
			}
		}
		if (!flag)
		{
			List<CloseShapeTool> list = null;
			if (idrawObject_0 is CloseShapeTool)
			{
				CloseShapeTool closeShapeTool_ = idrawObject_0 as CloseShapeTool;
				list = ShapeHelper.smethod_72(camshapeTool_0, closeShapeTool_, BevelCuttingType.Side);
				method_7(wpfcamCanvas_0, toolPath, list, closeShapeTool_, unitPoint_1, leadPointValidityInput.IsCheckIntersectionWithOtherShapes, bool_3);
			}
			if (BevelShapeHelper.HasAnyBevelCloseShape(camshapeTool_0))
			{
				bool bool_5 = false;
				method_2(wpfcamCanvas_0, camshapeTool_0, idrawObject_0 as CloseShapeTool, unitPoint_1, bool_3, ref bool_5);
			}
			List<LeadPoint> list2 = toolPath.Where((LeadPoint leadPoint_0) => !(leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)).ToList();
			for (int num2 = 1; num2 < list2.Count; num2++)
			{
				LeadPoint leadPoint = list2[num2];
				if (object.ReferenceEquals(camshapeTool_0, leadPoint.CamShape))
				{
					continue;
				}
				if (!leadPointValidityInput.IsAllowedToContinue)
				{
					break;
				}
				if (!method_8(leadPoint))
				{
					continue;
				}
				if (bool_4)
				{
					double double_ = leadPoint.CamShape.RotationAngle + leadPoint.CamShape.RotationAngleAdjusted;
					double double_2 = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
					if (!double_.EqualsInPrecision4Rounded(double_2))
					{
						continue;
					}
				}
				if (leadPoint.OriginalDrawObject.FamilyId != idrawObject_0.FamilyId)
				{
					continue;
				}
				int num3 = toolPath.FindLeadPointIndex(leadPoint.OriginalDrawObject);
				if (num3 != -1)
				{
					leadPoint.CamShape.UpdateMeasurementsAndLocation();
					UnitPoint unitPoint_2 = LeadHelper.smethod_124(camshapeTool_0, leadPoint.CamShape, centerOfGravityPoint, unitPoint_1, unitPoint, unitPoint2, unitPoint3, unitPoint4, num);
					if (idrawObject_0 is CloseShapeTool)
					{
						method_2(wpfcamCanvas_0, leadPoint.CamShape, leadPoint.OriginalDrawObject, unitPoint_2, bool_3, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
					}
					if (list != null)
					{
						List<CloseShapeTool> list_ = ShapeHelper.smethod_75(leadPoint.CamShape, list, BevelCuttingType.Side);
						CloseShapeTool closeShapeTool_2 = leadPoint.OriginalDrawObject as CloseShapeTool;
						method_7(wpfcamCanvas_0, toolPath, list_, closeShapeTool_2, unitPoint_2, leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
						ShapeHelper.smethod_79(list_);
					}
				}
			}
			ShapeHelper.smethod_79(list);
		}
		if (!flag)
		{
			return;
		}
		List<AutoOrderedCommonCutCloseShapeLeadPoint> source = toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>().ToList();
		List<AutoOrderedCommonCutCloseShapeLeadPoint> list3 = source.Where((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut).ToList();
		if (list3 != null && list3.Count > 0)
		{
			if (bool_3)
			{
				method_6(wpfcamCanvas_0, camshapeTool_0, idrawObject_0, centerOfGravityPoint, unitPoint_1, unitPoint, unitPoint2, unitPoint3, unitPoint4, num, leadPointValidityInput, bool_4);
			}
			if (!bool_3)
			{
				method_5(wpfcamCanvas_0, list3, camshapeTool_0, idrawObject_0, unitPoint_1, leadPointValidityInput, bool_4);
			}
		}
		List<AutoOrderedCommonCutCloseShapeLeadPoint> list4 = source.Where((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => !autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut).ToList();
		if (list4 == null || list4.Count <= 0)
		{
			return;
		}
		if (bool_3)
		{
			method_6(wpfcamCanvas_0, camshapeTool_0, idrawObject_0, centerOfGravityPoint, unitPoint_1, unitPoint, unitPoint2, unitPoint3, unitPoint4, num, leadPointValidityInput, bool_4);
		}
		if (bool_3)
		{
			return;
		}
		List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list5 = (from autoOrderedCommonCutCloseShapeLeadPoint_0 in list4
			group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId into igrouping_0
			select igrouping_0.ToList()).ToList();
		List<AutoOrderedCommonCutCloseShapeLeadPoint> list6 = list5.FirstOrDefault((List<AutoOrderedCommonCutCloseShapeLeadPoint> list8) => list8?.Exists((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape == camshapeTool_0) ?? false);
		if (list6 != null && list6.Count > 0)
		{
			AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = list6.FirstOrDefault((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape == camshapeTool_0);
			if (autoOrderedCommonCutCloseShapeLeadPoint != null && !bool_3)
			{
				method_2(wpfcamCanvas_0, autoOrderedCommonCutCloseShapeLeadPoint.CamShape, autoOrderedCommonCutCloseShapeLeadPoint.CamShape.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_1, bool_3: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
				list5.Remove(list6);
			}
		}
		for (int num4 = 0; num4 < list5.Count; num4++)
		{
			List<AutoOrderedCommonCutCloseShapeLeadPoint> list7 = list5[num4];
			if (list7 == null || list7.Count == 0)
			{
				continue;
			}
			AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint2 = list7.FirstOrDefault();
			if (autoOrderedCommonCutCloseShapeLeadPoint2 == null)
			{
				continue;
			}
			if (!leadPointValidityInput.IsAllowedToContinue)
			{
				break;
			}
			if ((!(autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.UniqueID != camshapeTool_0.UniqueID) || !(autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.Id != camshapeTool_0.Id) || !(Convert.ToString(autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.Data) != Convert.ToString(camshapeTool_0.Data))) && (!bool_4 || ShapeHelper.smethod_93(camshapeTool_0, autoOrderedCommonCutCloseShapeLeadPoint2.CamShape)) && !(autoOrderedCommonCutCloseShapeLeadPoint2.OriginalDrawObject.FamilyId != idrawObject_0.FamilyId))
			{
				int num5 = toolPath.FindLeadPointIndex(autoOrderedCommonCutCloseShapeLeadPoint2.OriginalDrawObject);
				if (num5 != -1)
				{
					autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.UpdateMeasurementsAndLocation();
					UnitPoint unitPoint_3 = LeadHelper.smethod_124(camshapeTool_0, autoOrderedCommonCutCloseShapeLeadPoint2.CamShape, centerOfGravityPoint, unitPoint_1, unitPoint, unitPoint2, unitPoint3, unitPoint4, num);
					method_2(wpfcamCanvas_0, autoOrderedCommonCutCloseShapeLeadPoint2.CamShape, autoOrderedCommonCutCloseShapeLeadPoint2.CamShape.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_3, bool_3: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
				}
			}
		}
	}

	private void method_5(WPFCamCanvas wpfcamCanvas_0, List<AutoOrderedCommonCutCloseShapeLeadPoint> list_0, CAMShapeTool camshapeTool_0, IDrawObject idrawObject_0, UnitPoint unitPoint_1, LeadPointValidityInput leadPointValidityInput_0, bool bool_3)
	{
		Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
		camshapeTool_0.UpdateMeasurementsAndLocation();
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list = (from autoOrderedCommonCutCloseShapeLeadPoint_0 in list_0
			group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId into igrouping_0
			select igrouping_0.ToList()).ToList();
		if (list == null || list.Count == 0)
		{
			return;
		}
		List<CAMShapeTool> list_1 = wpfcamCanvas_0.GetCamShapes().ToList();
		int num = -1;
		CloseShapeTool closeShapeTool = null;
		AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = null;
		Tuple<UnitPoint, UnitPoint, UnitPoint, UnitPoint> tuple = null;
		List<AutoOrderedCommonCutCloseShapeLeadPoint> list2 = list.FirstOrDefault((List<AutoOrderedCommonCutCloseShapeLeadPoint> list7) => list7?.Exists((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId == camshapeTool_0.CommoncutGroupId) ?? false);
		if (list2 != null && list2.Count > 0)
		{
			AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = list2.FirstOrDefault((AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0) => autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId == camshapeTool_0.CommoncutGroupId);
			if (autoOrderedCommonCutCloseShapeLeadPoint != null)
			{
				AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint;
				for (int num2 = 0; num2 < autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints.Count; num2++)
				{
					AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints[num2];
					if (autoOrderedCommonCutLeadPoint2 == null)
					{
						continue;
					}
					CloseShapeTool closeShapeTool2 = autoOrderedCommonCutLeadPoint2.OriginalSideCloseShape;
					if (closeShapeTool2 == null)
					{
						closeShapeTool2 = autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool;
					}
					if (closeShapeTool2 == null || !closeShapeTool2.PointInObject(wpfcamCanvas_0, unitPoint_1) || MicroJointHelper.HasMicroJoint(closeShapeTool2))
					{
						continue;
					}
					for (int num3 = 0; num3 < autoOrderedCommonCutLeadPoint2.DrawObjects.Count; num3++)
					{
						IDrawObject drawObject = autoOrderedCommonCutLeadPoint2.DrawObjects[num3];
						if (drawObject != null && drawObject.PointInObject(wpfcamCanvas_0, unitPoint_1) && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && drawObject.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
						{
							autoOrderedCommonCutLeadPoint = autoOrderedCommonCutLeadPoint2;
							break;
						}
					}
					if (autoOrderedCommonCutLeadPoint != null)
					{
						num = num2;
						break;
					}
				}
				if (autoOrderedCommonCutLeadPoint == null || num < 0)
				{
					return;
				}
				closeShapeTool = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
				if (closeShapeTool == null)
				{
					return;
				}
				tuple = method_10(configurationSettings, closeShapeTool, unitPoint_1, camshapeTool_0.RotationAngle, camshapeTool_0.Rotation);
				List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> list3 = new List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>>();
				list3.Add(Tuple.Create(autoOrderedCommonCutLeadPoint, unitPoint_1, num));
				List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> list4 = list3;
				if (!autoOrderedCommonCutLeadPoint.IsOuterLead)
				{
					for (int num4 = 0; num4 < autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints.Count; num4++)
					{
						AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint3 = autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints[num4];
						if (autoOrderedCommonCutLeadPoint3 == null || autoOrderedCommonCutLeadPoint3 == autoOrderedCommonCutLeadPoint || autoOrderedCommonCutLeadPoint.IsOuterLead != autoOrderedCommonCutLeadPoint3.IsOuterLead)
						{
							continue;
						}
						CloseShapeTool closeShapeTool3 = autoOrderedCommonCutLeadPoint3.OriginalSideCloseShape;
						if (closeShapeTool3 == null)
						{
							closeShapeTool3 = autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool;
						}
						if (closeShapeTool3 == null || !ShapeHelper.smethod_95(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool) || MicroJointHelper.HasMicroJoint(closeShapeTool3))
						{
							continue;
						}
						UnitPoint unitPoint = LeadHelper.smethod_125(closeShapeTool, autoOrderedCommonCutLeadPoint3.OriginalSideCloseShape, closeShapeTool.CenterOfGravityPoint, unitPoint_1, tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4, camshapeTool_0.RotationAngle, camshapeTool_0.RotationAngle, camshapeTool_0.Rotation);
						if (unitPoint.IsEmpty)
						{
							continue;
						}
						for (int num5 = 0; num5 < autoOrderedCommonCutLeadPoint3.DrawObjects.Count; num5++)
						{
							IDrawObject drawObject2 = autoOrderedCommonCutLeadPoint3.DrawObjects[num5];
							if (drawObject2 != null && drawObject2.PointInObject(wpfcamCanvas_0, unitPoint) && drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && drawObject2.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
							{
								list4.Add(Tuple.Create(autoOrderedCommonCutLeadPoint3, unitPoint, num4));
								break;
							}
						}
					}
				}
				if (!LeadHelper.smethod_34(wpfcamCanvas_0, autoOrderedCommonCutCloseShapeLeadPoint2, list4, toolPath, list_1, leadPointValidityInput_0))
				{
					return;
				}
				list.Remove(list2);
			}
		}
		for (int num6 = 0; num6 < list.Count; num6++)
		{
			List<AutoOrderedCommonCutCloseShapeLeadPoint> list5 = list[num6];
			if (list5 == null || list5.Count == 0)
			{
				continue;
			}
			AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint3 = list5.FirstOrDefault();
			if (autoOrderedCommonCutCloseShapeLeadPoint3 == null)
			{
				continue;
			}
			if (!leadPointValidityInput_0.IsAllowedToContinue)
			{
				break;
			}
			if ((autoOrderedCommonCutCloseShapeLeadPoint3.CamShape.UniqueID != camshapeTool_0.UniqueID && autoOrderedCommonCutCloseShapeLeadPoint3.CamShape.Id != camshapeTool_0.Id && Convert.ToString(autoOrderedCommonCutCloseShapeLeadPoint3.CamShape.Data) != Convert.ToString(camshapeTool_0.Data)) || (bool_3 && !ShapeHelper.smethod_93(camshapeTool_0, autoOrderedCommonCutCloseShapeLeadPoint3.CamShape)) || autoOrderedCommonCutCloseShapeLeadPoint3.OriginalDrawObject.FamilyId != idrawObject_0.FamilyId)
			{
				continue;
			}
			autoOrderedCommonCutCloseShapeLeadPoint3.CamShape.UpdateMeasurementsAndLocation();
			List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> list6 = new List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>>();
			for (int num7 = 0; num7 < autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints.Count; num7++)
			{
				AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint4 = autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints[num7];
				if (autoOrderedCommonCutLeadPoint4 == null || autoOrderedCommonCutLeadPoint.IsOuterLead != autoOrderedCommonCutLeadPoint4.IsOuterLead)
				{
					continue;
				}
				CloseShapeTool closeShapeTool4 = autoOrderedCommonCutLeadPoint4.OriginalSideCloseShape;
				if (closeShapeTool4 == null)
				{
					closeShapeTool4 = autoOrderedCommonCutLeadPoint4.OriginalDrawObject as CloseShapeTool;
				}
				if (closeShapeTool4 == null || !ShapeHelper.smethod_95(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint4.OriginalDrawObject as CloseShapeTool) || MicroJointHelper.HasMicroJoint(closeShapeTool4))
				{
					continue;
				}
				UnitPoint unitPoint2 = LeadHelper.smethod_125(closeShapeTool, autoOrderedCommonCutLeadPoint4.OriginalSideCloseShape, closeShapeTool.CenterOfGravityPoint, unitPoint_1, tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4, camshapeTool_0.RotationAngle, autoOrderedCommonCutCloseShapeLeadPoint3.CamShape.RotationAngle, autoOrderedCommonCutCloseShapeLeadPoint3.CamShape.Rotation);
				if (unitPoint2.IsEmpty)
				{
					continue;
				}
				for (int num8 = 0; num8 < autoOrderedCommonCutLeadPoint4.DrawObjects.Count; num8++)
				{
					IDrawObject drawObject3 = autoOrderedCommonCutLeadPoint4.DrawObjects[num8];
					if (drawObject3 != null && drawObject3.PointInObject(wpfcamCanvas_0, unitPoint2) && drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.CommonCutConsider && drawObject3.OperationMode.Mode != CommonEnums.eOperationMode.CommoncutIgnore)
					{
						list6.Add(Tuple.Create(autoOrderedCommonCutLeadPoint4, unitPoint2, num7));
						break;
					}
				}
			}
			if (list6 != null && list6.Count != 0 && !LeadHelper.smethod_34(wpfcamCanvas_0, autoOrderedCommonCutCloseShapeLeadPoint3, list6, toolPath, list_1, leadPointValidityInput_0))
			{
				break;
			}
		}
	}

	private void method_6(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, IDrawObject idrawObject_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, UnitPoint unitPoint_6, double double_0, LeadPointValidityInput leadPointValidityInput_0, bool bool_3)
	{
		ToolPath toolPath = wpfcamCanvas_0.ToolPath;
		List<CloseShapeTool> list = null;
		if (!(idrawObject_0 is CloseShapeTool))
		{
			return;
		}
		CloseShapeTool closeShapeTool = idrawObject_0 as CloseShapeTool;
		list = ShapeHelper.smethod_72(camshapeTool_0, closeShapeTool, BevelCuttingType.Side);
		if (list != null && list.Count > 0)
		{
			list.Add(closeShapeTool);
		}
		method_7(wpfcamCanvas_0, toolPath, list, closeShapeTool, unitPoint_2, leadPointValidityInput_0.IsCheckIntersectionWithOtherShapes);
		List<LeadPoint> list2 = toolPath.Where((LeadPoint leadPoint_0) => !(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !leadPoint_0.IsOuterLead).ToList();
		for (int num = 0; num < list2.Count; num++)
		{
			if (!leadPointValidityInput_0.IsAllowedToContinue)
			{
				break;
			}
			LeadPoint leadPoint = list2[num];
			if (method_8(leadPoint) && (!(leadPoint.CamShape.UniqueID != camshapeTool_0.UniqueID) || !(leadPoint.CamShape.Id != camshapeTool_0.Id) || !(Convert.ToString(leadPoint.CamShape.Data) != Convert.ToString(camshapeTool_0.Data))) && (!bool_3 || ShapeHelper.smethod_93(camshapeTool_0, leadPoint.CamShape)) && !(leadPoint.OriginalDrawObject.FamilyId != idrawObject_0.FamilyId))
			{
				leadPoint.CamShape.UpdateMeasurementsAndLocation();
				UnitPoint unitPoint_7 = LeadHelper.smethod_124(camshapeTool_0, leadPoint.CamShape, unitPoint_1, unitPoint_2, unitPoint_3, unitPoint_4, unitPoint_5, unitPoint_6, double_0);
				if (idrawObject_0 is CloseShapeTool)
				{
					method_2(wpfcamCanvas_0, leadPoint.CamShape, leadPoint.OriginalDrawObject, unitPoint_7, bool_3: true, ref leadPointValidityInput_0.IsCheckIntersectionWithOtherShapes);
				}
				if (list != null)
				{
					List<CloseShapeTool> list_ = ShapeHelper.smethod_75(leadPoint.CamShape, list, BevelCuttingType.Side);
					CloseShapeTool closeShapeTool_ = leadPoint.OriginalDrawObject as CloseShapeTool;
					method_7(wpfcamCanvas_0, toolPath, list_, closeShapeTool_, unitPoint_7, leadPointValidityInput_0.IsCheckIntersectionWithOtherShapes);
					ShapeHelper.smethod_79(list_);
				}
			}
		}
		ShapeHelper.smethod_79(list);
	}

	private void method_7(WPFCamCanvas wpfcamCanvas_0, ToolPath toolPath_0, List<CloseShapeTool> list_0, CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_1, bool bool_3, bool bool_4 = true)
	{
		CloseShapeTool closeShapeTool = closeShapeTool_0;
		if (closeShapeTool == null)
		{
			return;
		}
		LeadPoint leadPoint = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool.Id, BevelCuttingType.Side);
		if (leadPoint == null)
		{
			return;
		}
		UnitPoint unitPoint = closeShapeTool.CenterOfGravityPoint - closeShapeTool_0.CenterOfGravityPoint;
		UnitPoint unitPoint_2 = unitPoint_1 + unitPoint;
		if (!method_2(wpfcamCanvas_0, leadPoint.CamShape, leadPoint.OriginalDrawObject, unitPoint_2, bool_4, ref bool_3) || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			closeShapeTool = list_0[i];
			if (closeShapeTool == null || object.ReferenceEquals(closeShapeTool, closeShapeTool_0))
			{
				continue;
			}
			leadPoint = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool.Id, BevelCuttingType.Side);
			if (leadPoint != null)
			{
				UnitPoint unitPoint2 = unitPoint_1;
				if (!closeShapeTool.RotationAngle.EqualsInPrecision4(0.0))
				{
					unitPoint2 = PointHelper.GetRotatedPoint(unitPoint2, closeShapeTool_0.CenterOfGravityPoint, 0.0 - closeShapeTool.RotationAngle);
				}
				unitPoint = closeShapeTool.CenterOfGravityPoint - closeShapeTool_0.CenterOfGravityPoint;
				unitPoint_2 = unitPoint2 + unitPoint;
				method_2(wpfcamCanvas_0, leadPoint.CamShape, leadPoint.OriginalDrawObject, unitPoint_2, bool_3: true, ref bool_3);
			}
		}
	}

	private bool method_8(LeadPoint leadPoint_0)
	{
		if (leadPoint_0 == null)
		{
			return false;
		}
		if (!(leadPoint_0 is RemnantLeadPoint) && !(leadPoint_0 is MicroJointCloseShapeLeadPoint) && !(leadPoint_0 is OpenShapeLeadPoint) && !(leadPoint_0 is MarkingShapeLeadPoint) && !(leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint))
		{
			if (leadPoint_0 is BevelCloseShapeLeadPoint)
			{
				return method_9(leadPoint_0 as BevelCloseShapeLeadPoint);
			}
			if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint)
			{
				AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint_0 as AutoOrderedCommonCutCloseShapeLeadPoint;
				List<CloseShapeTool> list = new List<CloseShapeTool>();
				list.Add(autoOrderedCommonCutCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool);
				if (autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint))
				{
					return false;
				}
			}
			if (leadPoint_0.Type != BevelCuttingType.Side)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool method_9(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0)
	{
		if (bevelCloseShapeLeadPoint_0 == null)
		{
			return false;
		}
		if (BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint_0.OriginalSideCloseShape))
		{
			return false;
		}
		return true;
	}

	private Tuple<UnitPoint, UnitPoint, UnitPoint, UnitPoint> method_10(Configuration configuration_0, CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_1, double double_0, int int_0)
	{
		closeShapeTool_0.UpdateMeasurementsAndLocation();
		UnitPoint centerOfGravityPoint = closeShapeTool_0.CenterOfGravityPoint;
		UnitPoint item = UnitPoint.Empty;
		UnitPoint item2 = UnitPoint.Empty;
		UnitPoint item3 = UnitPoint.Empty;
		UnitPoint item4 = UnitPoint.Empty;
		double num = 0.0;
		if (double_0 != 0.0)
		{
			num = double_0;
			item = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration_0.FirstRotation - num);
			item2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration_0.SecondRotation - num);
			item3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration_0.ThirdRotation - num);
			item4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration_0.FourthRotation - num);
		}
		else
		{
			switch (int_0)
			{
			case 0:
			case 1:
				num = configuration_0.FirstRotation;
				item = unitPoint_1;
				item2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.SecondRotation - configuration_0.FirstRotation);
				item3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.ThirdRotation - configuration_0.FirstRotation);
				item4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FourthRotation - configuration_0.FirstRotation);
				break;
			case 2:
				num = configuration_0.SecondRotation;
				item = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FirstRotation - configuration_0.SecondRotation);
				item2 = unitPoint_1;
				item3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.ThirdRotation - configuration_0.SecondRotation);
				item4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FourthRotation - configuration_0.SecondRotation);
				break;
			case 3:
				num = configuration_0.ThirdRotation;
				item = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FirstRotation - configuration_0.ThirdRotation);
				item2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.SecondRotation - configuration_0.ThirdRotation);
				item3 = unitPoint_1;
				item4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FourthRotation - configuration_0.ThirdRotation);
				break;
			case 4:
				num = configuration_0.FourthRotation;
				item = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FirstRotation - configuration_0.FourthRotation);
				item2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.SecondRotation - configuration_0.FourthRotation);
				item3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.ThirdRotation - configuration_0.FourthRotation);
				item4 = unitPoint_1;
				break;
			}
		}
		return Tuple.Create(item, item2, item3, item4);
	}

	[CompilerGenerated]
	private static bool smethod_0(LeadPoint leadPoint_0)
	{
		return !(leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint);
	}

	[CompilerGenerated]
	private static bool smethod_1(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
	{
		return autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut;
	}

	[CompilerGenerated]
	private static bool smethod_2(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
	{
		return !autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut;
	}

	[CompilerGenerated]
	private static int smethod_3(AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0)
	{
		return autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape.CommoncutGroupId;
	}

	[CompilerGenerated]
	private static List<AutoOrderedCommonCutCloseShapeLeadPoint> smethod_4(IGrouping<int, AutoOrderedCommonCutCloseShapeLeadPoint> igrouping_0)
	{
		return igrouping_0.ToList();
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

	[CompilerGenerated]
	private static bool smethod_7(LeadPoint leadPoint_0)
	{
		if (!(leadPoint_0 is OriginLeadPoint) && leadPoint_0.CamShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
		{
			return !leadPoint_0.IsOuterLead;
		}
		return false;
	}

	[CompilerGenerated]
	private static bool smethod_8(IDrawObject idrawObject_0)
	{
		return idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint;
	}
}
