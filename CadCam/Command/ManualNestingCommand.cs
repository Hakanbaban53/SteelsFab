using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command;

public class ManualNestingCommand : BaseCommand
{
	public EventHandler OnManualNestingPartAdded;

	private bool bool_3;

	private double double_0;

	private UnitPoint unitPoint_1 = UnitPoint.Empty;

	private UnitPoint unitPoint_2 = UnitPoint.Empty;

	private UnitPoint unitPoint_3 = UnitPoint.Empty;

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!CanExecute())
		{
			return;
		}
		switch (commandSenderType)
		{
		case CommandEnums.CommandSenderType.MouseMove:
			if (bool_3)
			{
				method_2(mousePoint);
			}
			else
			{
				CurrentCanvas.MCommandHelper.HandleMouseMoveForManualNestingExtended(ref mousePoint);
			}
			break;
		case CommandEnums.CommandSenderType.MouseUp:
			method_0(mousePoint);
			break;
		}
		CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseMove:
				CurrentCanvas.MCommandHelper.HandleMouseMoveForManualNestingExtended(ref mousePoint);
				break;
			case CommandEnums.CommandSenderType.MouseUp:
				method_0(mousePoint);
				break;
			}
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
	}

	private void method_0(UnitPoint unitPoint_4)
	{
		if (bool_3)
		{
			ToggleRotation(unitPoint_4);
		}
		if (CurrentCanvas.MCommandHelper.HandleMouseUpForManualNestingExtended(unitPoint_4) && OnManualNestingPartAdded != null)
		{
			OnManualNestingPartAdded(null, null);
		}
	}

	public void ToggleRotation(UnitPoint unitPoint_4)
	{
		bool_3 = !bool_3;
		if (bool_3)
		{
			WPFManualNesting.CurrentShapeShadow.UpdateMeasurementsAndLocation();
			WPFManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
			WPFManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
			unitPoint_1 = RectangleHelper.RectangleCenterPoint(WPFManualNesting.CurrentShapeShadow.CurrentLocation);
			unitPoint_2 = RectangleHelper.RectangleCenterPoint(WPFManualNesting.CurrentShape.CurrentLocation);
			unitPoint_3 = RectangleHelper.RectangleCenterPoint(WPFManualNesting.CurrentShapeOffsetted.CurrentLocation);
			double_0 = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint_1, unitPoint_4, 0.0));
			return;
		}
		UnitPoint offset = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.Offset;
		WPFCommandHelper.MoveExceptOuter(WPFManualNesting.CurrentShape, offset);
		WPFCommandHelper.MoveExceptOuter(WPFManualNesting.CurrentShapeShadow, CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset);
		WPFManualNesting.CurrentShapeShadow.UpdateMeasurementsAndLocation();
		WPFManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
		method_1();
		WPFManualNesting.CurrentShapeShadow.UpdateMeasurementsAndLocation();
		WPFManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
		WPFManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
		unitPoint_1 = UnitPoint.Empty;
		unitPoint_2 = UnitPoint.Empty;
		unitPoint_3 = UnitPoint.Empty;
		double_0 = 0.0;
		if (CurrentCanvas.DataModel.TemporaryLayer.LayerGeometry is TempCamLayerGeometry tempCamLayerGeometry)
		{
			CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.method_1();
			tempCamLayerGeometry.UpdateGeometry();
		}
	}

	private void method_1()
	{
		double rotationAngle = CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle;
		WPFManualNesting.CurrentShapeShadow.RotateShape(rotationAngle, unitPoint_1);
		WPFManualNesting.CurrentShape.RotateShape(rotationAngle, unitPoint_2);
		WPFManualNesting.CurrentShapeOffsetted.RotateShape(rotationAngle, unitPoint_3);
	}

	private void method_2(UnitPoint unitPoint_4)
	{
		_ = WPFManualNesting.CurrentShapeShadow;
		_ = WPFManualNesting.CurrentShape;
		_ = WPFManualNesting.CurrentShapeOffsetted;
		double rotationAngle = ConversionHelper.RadiansToDegrees(LineHelper.LineAngleR(unitPoint_1, unitPoint_4, 0.0));
		CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationAngle = rotationAngle;
		CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.ShadowRotationReferencePoint = unitPoint_1;
		CurrentCanvas.MCommandHelper.ManualNestingMovingCamShapeData.RotationReferencePoint = unitPoint_2;
		double_0 = rotationAngle;
		CurrentCanvas.DoInvalidate();
	}
}
