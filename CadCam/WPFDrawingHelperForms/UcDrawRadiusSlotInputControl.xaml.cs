using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcDrawRadiusSlotInputControl : UcDrawingInputControlBase, IComponentConnector
{
	private UnitPointProperty unitPointProperty_0;

	private bool bool_0;

	public UnitPointProperty CenterPoint
	{
		get
		{
			return unitPointProperty_0;
		}
		private set
		{
			unitPointProperty_0 = value;
			OnPropertyChanged("CenterPoint");
		}
	}

	private UcDrawRadiusSlotInputControl()
	{
		InitializeComponent();
	}

	public UcDrawRadiusSlotInputControl(CommandEnums.CommandStatusExtended commandStatusExtended_0)
	{
		InitializeComponent();
		InitializeDrawingInputControl(commandStatusExtended_0);
	}

	private void UcDrawingInputControlBase_Loaded(object sender, RoutedEventArgs e)
	{
		DataContext = this;
		txtCenterPointX.Focus();
	}

	private void txtCenterPointX_LostFocus(object sender, RoutedEventArgs e)
	{
		method_5();
	}

	private void txtCenterPointY_LostFocus(object sender, RoutedEventArgs e)
	{
		method_6();
	}

	protected override void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
	{
		method_0();
		UpdateControl(commandStatus);
	}

	public override void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject, Key key)
	{
		if ((key != Key.Return && key != Key.Return) || (commandStatus != CommandEnums.CommandStatusExtended.None && commandStatus != CommandEnums.CommandStatusExtended.Step1))
		{
			return;
		}
		FrameworkElement focusedElement = GetFocusedElement();
		if (focusedElement == null)
		{
			return;
		}
		if (focusedElement.Equals(txtCenterPointX))
		{
			MoveFocus(txtCenterPointX, txtCenterPointY, method_3());
			if (CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked)
			{
				MoveFocus(txtCenterPointY, null);
				CenterPoint.SetPointYStatus(CommandEnums.InputPropertyStatus.Locked);
			}
		}
		else if (focusedElement.Equals(txtCenterPointY))
		{
			MoveFocus(txtCenterPointY, null);
			if (CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked)
			{
				CenterPoint.SetPointXStatus(CommandEnums.InputPropertyStatus.Locked);
			}
		}
	}

	public override void OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended commandStatus)
	{
		method_0();
		UpdateControl(commandStatus);
	}

	public override UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		if (commandStatus == CommandEnums.CommandStatusExtended.None || commandStatus == CommandEnums.CommandStatusExtended.Step1)
		{
			CenterPoint.SetPoint(mousePoint.XWhole, mousePoint.YWhole);
			mousePoint = CenterPoint.Point;
		}
		SelectAllText(GetFocusedElement());
		return mousePoint;
	}

	public override bool CanStartOnKeyDown()
	{
		if (CenterPoint.Status.XStatus != CommandEnums.InputPropertyStatus.Locked && CenterPoint.Status.YStatus != CommandEnums.InputPropertyStatus.Locked)
		{
			return false;
		}
		return true;
	}

	protected override void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
	{
		method_2(bool_1: true);
	}

	private void method_0()
	{
		if (CenterPoint == null)
		{
			CenterPoint = new UnitPointProperty(txtCenterPointX, txtCenterPointY);
		}
		else
		{
			CenterPoint.ResetStatus();
		}
	}

	private void method_1(Visibility visibility_0)
	{
		txtCenterPointX.Visibility = visibility_0;
		txtCenterPointY.Visibility = visibility_0;
		Visibility = visibility_0;
	}

	private void method_2(bool bool_1)
	{
		txtCenterPointX.IsEnabled = bool_1;
		txtCenterPointY.IsEnabled = bool_1;
	}

	private bool method_3()
	{
		if (!IsLostFocusEligible(txtCenterPointX))
		{
			return false;
		}
		double double_ = txtCenterPointX.Text.ConvertToDoubleSafe();
		if ((CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.XStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.X.EqualsInPrecision4(double_))
		{
			return true;
		}
		return false;
	}

	private bool method_4()
	{
		if (!IsLostFocusEligible(txtCenterPointY))
		{
			return false;
		}
		double double_ = txtCenterPointY.Text.ConvertToDoubleSafe();
		if ((CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Unlocked || CenterPoint.Status.YStatus == CommandEnums.InputPropertyStatus.Locked) && !CenterPoint.Point.Y.EqualsInPrecision4(double_))
		{
			return true;
		}
		return false;
	}

	private void method_5()
	{
		if (IsLostFocusEligible(txtCenterPointX))
		{
			CenterPoint.UpdatePointX();
		}
	}

	private void method_6()
	{
		if (IsLostFocusEligible(txtCenterPointY))
		{
			CenterPoint.UpdatePointY();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_7(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
