using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command;

public class ZoomWindowCommand : BaseCommand
{
	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			MousePoint = mousePoint;
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseDown:
				method_0();
				break;
			case CommandEnums.CommandSenderType.MouseMove:
				method_1();
				break;
			case CommandEnums.CommandSenderType.MouseUp:
				method_2();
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
			if (commandSenderType == CommandEnums.CommandSenderType.MouseUp)
			{
				method_2();
			}
			CurrentCanvas.DoInvalidate();
		}
	}

	public override void Cancel()
	{
		CurrentCanvas.SelectionRectangle = null;
		CurrentCanvas.SetCommand(new SelectCommand());
	}

	private void method_0()
	{
		if (CurrentCanvas.Parent is ZoomControl zoomControl)
		{
			int num = Convert.ToInt32(zoomControl.ZoomPercentage / zoomControl.MeasurementFactor);
			int num2 = Convert.ToInt32(zoomControl.MaxZoom * 100.0);
			if (num != num2)
			{
				CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
				CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
			}
		}
	}

	private void method_1()
	{
		if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2 && CurrentCanvas.SelectionRectangle != null)
		{
			CurrentCanvas.SelectionRectangle.SetMousePoint(new UnitPoint(MousePoint));
		}
	}

	private void method_2()
	{
		if (CurrentCanvas.SelectionRectangle != null)
		{
			method_3(CurrentCanvas.SelectionRectangle.ScreenRect());
		}
	}

	private void method_3(RectangleF rectangleF_0)
	{
		CurrentCanvas.DirectXCanvas.FitToWindow(rectangleF_0);
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
		CurrentCanvas.SelectionRectangle = null;
		CurrentCanvas.DirectXCanvas.DoInvalidate();
	}

	public void ZoomParticularBoundingArea(RectangleF rectangleF_0)
	{
		method_3(rectangleF_0);
	}

	private RectangleF method_4(RectangleF rectangleF_0, double double_0)
	{
		UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(rectangleF_0);
		rectangleF_0.Width *= double_0;
		rectangleF_0.Height *= double_0;
		UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(rectangleF_0);
		rectangleF_0.Offset(unitPoint.X - unitPoint2.X, unitPoint.Y - unitPoint2.Y);
		return rectangleF_0;
	}

	private double method_5(ZoomControl zoomControl_0, RectangleF rectangleF_0)
	{
		double num = Math.Min((zoomControl_0.ActualWidth - zoomControl_0.FitToWindowOffset.Width) / rectangleF_0.Width, (zoomControl_0.ActualHeight - zoomControl_0.FitToWindowOffset.Height) / rectangleF_0.Height);
		num -= num * 0.1;
		if (num < 0.001)
		{
			num = 0.1;
		}
		return num;
	}
}
