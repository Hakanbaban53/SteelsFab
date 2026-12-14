using System.Collections.Generic;
using System.Windows;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;

namespace SteelsCAM.CadCam.Command;

public class ZoomCommand : BaseCommand
{
	private ZoomControl zoomControl;

	private double double_0;

	private double double_1;

	private Stack<double> stack_0 = new Stack<double>();

	private Stack<double> stack_1 = new Stack<double>();

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (CanExecute())
		{
			Point point = CurrentCanvas.PointToScreen(mousePoint.DrawingPoint);
			zoomControl.LastMouseLocation = zoomControl.PointFromScreen(point);
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseDownRight:
				method_1();
				break;
			case CommandEnums.CommandSenderType.MouseDown:
				method_0();
				break;
			}
		}
	}

	public override void Cancel()
	{
		CurrentCanvas.SelectionRectangle = null;
		CurrentCanvas.SetCommand(new SelectCommand());
	}

	public ZoomCommand(ZoomControl zoomControl_0)
	{
		zoomControl = zoomControl_0;
		double_1 = zoomControl_0.MaxZoom * 100.0;
		double_0 = zoomControl_0.MinZoom * 100.0;
	}

	private void method_0()
	{
		if (zoomControl.ZoomPercentage.Round() != double_1.Round())
		{
			method_2(zoomControl, bool_3: true);
			double num = zoomControl.ScaleByFactor * 100.0 * zoomControl.MeasurementFactor;
			double num2 = zoomControl.ZoomPercentage + num;
			if (num2 > double_1)
			{
				num2 = double_1;
			}
			zoomControl.ZoomPercentage = num2;
		}
	}

	private void method_1()
	{
		if (zoomControl.ZoomPercentage.Round() != double_0.Round())
		{
			method_2(zoomControl, bool_3: false);
			double num = zoomControl.ScaleByFactor * 100.0 * zoomControl.MeasurementFactor;
			double num2 = zoomControl.ZoomPercentage - num;
			if (num2 < double_0)
			{
				num2 = double_0;
			}
			zoomControl.ZoomPercentage = num2;
		}
	}

	private void method_2(ZoomControl zoomControl_0, bool bool_3)
	{
		int zoomFactor = zoomControl_0.ZoomCanvas.ConfigurationSettings.ZoomFactor;
		Stack<double> stack = stack_0;
		Stack<double> stack2 = stack_1;
		if (bool_3)
		{
			if (stack.Count > 0)
			{
				zoomControl_0.ScaleByFactor = stack.Pop();
			}
			else if (stack2.Count == 0)
			{
				stack2.Push(zoomControl_0.ScaleByFactor);
			}
			else if (zoomControl_0.Zoom < zoomControl_0.MaxZoom)
			{
				double num = zoomControl_0.ScaleByFactor + zoomControl_0.ScaleByFactor * (double)zoomFactor / 100.0;
				if (num > zoomControl_0.MaxZoom)
				{
					num = zoomControl_0.MaxZoom;
				}
				zoomControl_0.ScaleByFactor = num;
				stack2.Push(zoomControl_0.ScaleByFactor);
			}
		}
		else if (stack2.Count > 0)
		{
			zoomControl_0.ScaleByFactor = stack2.Pop();
		}
		else if (stack.Count == 0)
		{
			stack.Push(zoomControl_0.ScaleByFactor);
		}
		else if (zoomControl_0.Zoom > zoomControl_0.MinZoom)
		{
			double num2 = zoomControl_0.ScaleByFactor + zoomControl_0.ScaleByFactor * (double)zoomFactor / 100.0;
			if (num2 < zoomControl_0.MinZoom)
			{
				num2 = zoomControl_0.MinZoom;
			}
			zoomControl_0.ScaleByFactor = num2;
			stack.Push(zoomControl_0.ScaleByFactor);
		}
	}
}
