using System;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public abstract class BasePopup : Popup
{
	[CompilerGenerated]
	private sealed class Class2331
	{
		public BasePopup basePopup_0;

		public void method_0()
		{
			if (basePopup_0.Child != null && basePopup_0.Child.Visibility == Visibility.Visible)
			{
				basePopup_0.Child.Focus();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2332
	{
		public Visibility visibility_0;

		public BasePopup basePopup_0;

		public void method_0()
		{
			basePopup_0.Child.Visibility = visibility_0;
			if (visibility_0 == Visibility.Visible)
			{
				basePopup_0.Child.Focus();
			}
		}
	}

	public static readonly DependencyProperty TargetApplicationModeProperty = DependencyProperty.Register("TargetApplicationMode", typeof(CommonEnums.eApplicationMode), typeof(BasePopup));

	public static readonly DependencyProperty CurrentApplicationModeProperty = DependencyProperty.Register("CurrentApplicationMode", typeof(CommonEnums.eApplicationMode), typeof(BasePopup));

	public static readonly DependencyProperty IsInUseProperty = DependencyProperty.Register("IsInUse", typeof(bool), typeof(BasePopup), new PropertyMetadata(false));

	public static readonly DependencyProperty IsActiveProperty = DependencyProperty.Register("IsActive", typeof(bool), typeof(BasePopup), new PropertyMetadata(false, smethod_0));

	public CommonEnums.eApplicationMode TargetApplicationMode
	{
		get
		{
			return (CommonEnums.eApplicationMode)GetValue(TargetApplicationModeProperty);
		}
		set
		{
			SetValue(TargetApplicationModeProperty, value);
		}
	}

	public CommonEnums.eApplicationMode CurrentApplicationMode
	{
		get
		{
			return (CommonEnums.eApplicationMode)GetValue(CurrentApplicationModeProperty);
		}
		set
		{
			SetValue(CurrentApplicationModeProperty, value);
		}
	}

	public bool IsInUse
	{
		get
		{
			return (bool)GetValue(IsInUseProperty);
		}
		set
		{
			SetValue(IsInUseProperty, value);
		}
	}

	public bool IsActive
	{
		get
		{
			return (bool)GetValue(IsActiveProperty);
		}
		set
		{
			SetValue(IsActiveProperty, value);
		}
	}

	public BasePopup()
	{
		AllowsTransparency = true;
		IsHitTestVisible = false;
		Opened += BasePopup_Opened;
		Closed += BasePopup_Closed;
	}

	private void BasePopup_Opened(object sender, EventArgs e)
	{
		method_0();
	}

	private void BasePopup_Closed(object sender, EventArgs e)
	{
	}

	private static void smethod_0(DependencyObject dependencyObject_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		BasePopup basePopup = dependencyObject_0 as BasePopup;
		if (basePopup.IsEligible())
		{
			basePopup.HandleActiveStatusChanged((bool)dependencyPropertyChangedEventArgs_0.NewValue);
		}
	}

	public void OnWindowStateChanged(WindowState windowState_0)
	{
		if (this.IsEligible())
		{
			switch (windowState_0)
			{
			case WindowState.Minimized:
				SetCurrentValue(Popup.IsOpenProperty, false);
				break;
			case WindowState.Normal:
			case WindowState.Maximized:
				SetCurrentValue(Popup.IsOpenProperty, true);
				break;
			}
		}
	}

	private void method_0()
	{
		if (this.IsEligible())
		{
			FocusChildElement(this);
		}
	}

	protected void FocusChildElement(BasePopup basePopup_0)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			if (basePopup_0.Child != null && basePopup_0.Child.Visibility == Visibility.Visible)
			{
				basePopup_0.Child.Focus();
			}
		}), DispatcherPriority.Render, null);
	}

	private void method_1(Visibility visibility_0)
	{
		if (this.IsEligible())
		{
			ToggleChildVisibility(visibility_0, this);
		}
	}

	protected void ToggleChildVisibility(Visibility visibility_0, BasePopup basePopup_0)
	{
		Dispatcher.BeginInvoke((Action)(() =>
		{
			basePopup_0.Child.Visibility = visibility_0;
			if (visibility_0 == Visibility.Visible)
			{
				basePopup_0.Child.Focus();
			}
		}), DispatcherPriority.Render, null);
	}

	protected virtual void HandleActiveStatusChanged(bool bool_0)
	{
		SetCurrentValue(Popup.IsOpenProperty, bool_0);
	}
}
