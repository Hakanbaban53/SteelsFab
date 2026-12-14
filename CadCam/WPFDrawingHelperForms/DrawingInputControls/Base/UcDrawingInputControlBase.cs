using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

public class UcDrawingInputControlBase : UserControlBase, INotifyPropertyChanged
{
	public delegate void DelegateHandlePreviewKeyDown(KeyEventArgs keyEventArgs_0);

	[CompilerGenerated]
	private sealed class Class2372
	{
		public Visibility visibility_0;

		public void method_0(FrameworkElement frameworkElement_0)
		{
			frameworkElement_0.Visibility = visibility_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2373
	{
		public bool bool_0;

		public void method_0(FrameworkElement frameworkElement_0)
		{
			frameworkElement_0.IsEnabled = bool_0;
		}
	}

	private DelegateHandlePreviewKeyDown delegateHandlePreviewKeyDown_0;

	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	public event PropertyChangedEventHandler PropertyChanged
	{
		add
		{
			PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
		remove
		{
			PropertyChangedEventHandler propertyChangedEventHandler = propertyChangedEventHandler_0;
			PropertyChangedEventHandler propertyChangedEventHandler2;
			do
			{
				propertyChangedEventHandler2 = propertyChangedEventHandler;
				PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
				propertyChangedEventHandler = Interlocked.CompareExchange(ref propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
			}
			while ((object)propertyChangedEventHandler != propertyChangedEventHandler2);
		}
	}

	public event DelegateHandlePreviewKeyDown HandlePreviewKeyDown
	{
		add
		{
			DelegateHandlePreviewKeyDown delegateHandlePreviewKeyDown = delegateHandlePreviewKeyDown_0;
			DelegateHandlePreviewKeyDown delegateHandlePreviewKeyDown2;
			do
			{
				delegateHandlePreviewKeyDown2 = delegateHandlePreviewKeyDown;
				DelegateHandlePreviewKeyDown value2 = (DelegateHandlePreviewKeyDown)Delegate.Combine(delegateHandlePreviewKeyDown2, value);
				delegateHandlePreviewKeyDown = Interlocked.CompareExchange(ref delegateHandlePreviewKeyDown_0, value2, delegateHandlePreviewKeyDown2);
			}
			while ((object)delegateHandlePreviewKeyDown != delegateHandlePreviewKeyDown2);
		}
		remove
		{
			DelegateHandlePreviewKeyDown delegateHandlePreviewKeyDown = delegateHandlePreviewKeyDown_0;
			DelegateHandlePreviewKeyDown delegateHandlePreviewKeyDown2;
			do
			{
				delegateHandlePreviewKeyDown2 = delegateHandlePreviewKeyDown;
				DelegateHandlePreviewKeyDown value2 = (DelegateHandlePreviewKeyDown)Delegate.Remove(delegateHandlePreviewKeyDown2, value);
				delegateHandlePreviewKeyDown = Interlocked.CompareExchange(ref delegateHandlePreviewKeyDown_0, value2, delegateHandlePreviewKeyDown2);
			}
			while ((object)delegateHandlePreviewKeyDown != delegateHandlePreviewKeyDown2);
		}
	}

	public UcDrawingInputControlBase()
	{
		IsHitTestVisible = false;
		FocusManager.SetIsFocusScope(this, value: true);
		KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Cycle);
	}

	private void UcDrawingInputControlBase_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape && delegateHandlePreviewKeyDown_0 != null)
		{
			delegateHandlePreviewKeyDown_0(e);
		}
	}

	protected virtual void InitializeDrawingInputControl(CommandEnums.CommandStatusExtended commandStatus)
	{
	}

	protected virtual void InitializeProperties()
	{
	}

	protected void SetControlsVisibility(Visibility visibility_0, params FrameworkElement[] frameworkElement_0)
	{
		if (!frameworkElement_0.IsNullOrEmpty())
		{
			if (visibility_0 == Visibility.Visible)
			{
				Visibility = visibility_0;
			}
			frameworkElement_0.ToList().ForEach((FrameworkElement frameworkElement) =>
			{
				frameworkElement.Visibility = visibility_0;
			});
		}
	}

	protected void EnableDisableControls(bool bool_0, params FrameworkElement[] frameworkElement_0)
	{
		if (!frameworkElement_0.IsNullOrEmpty())
		{
			frameworkElement_0.ToList().ForEach((FrameworkElement frameworkElement) =>
			{
				frameworkElement.IsEnabled = bool_0;
			});
		}
	}

	public virtual void OnKeyDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject, Key key)
	{
	}

	public virtual void OnMouseLeftButtonDown(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
	}

	public virtual void OnComplete()
	{
	}

	public virtual void OnCompleteAndRepeate(CommandEnums.CommandStatusExtended commandStatus)
	{
	}

	public virtual void OnCompleteAndRepeateNew(CommandEnums.CommandStatusExtended commandStatus)
	{
	}

	public virtual void OnContinue(CommandEnums.CommandStatusExtended commandStatus)
	{
	}

	protected void OnPropertyChanged(string string_0)
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_0));
		}
	}

	public virtual bool CanStartOnMouseLeftButtonDown()
	{
		return true;
	}

	public virtual bool CanCompleteOnMouseLeftButtonDown()
	{
		return true;
	}

	public virtual bool CanStartOnKeyDown()
	{
		return false;
	}

	public virtual bool CanContinueOnKeyDown(CommandEnums.CommandStatusExtended commandStatus)
	{
		return false;
	}

	public virtual bool CanCompleteOnKeyDown()
	{
		return false;
	}

	public virtual UnitPoint GetMousePoint(CommandEnums.CommandStatusExtended commandStatus, UnitPoint mousePoint, IDrawObject drawingObject)
	{
		return UnitPoint.Empty;
	}

	protected FrameworkElement GetFocusedElement()
	{
		IInputElement focusedElement = Keyboard.FocusedElement;
		if (focusedElement != null && focusedElement is FrameworkElement)
		{
			return focusedElement as FrameworkElement;
		}
		return null;
	}

	protected void SetFocus(FrameworkElement frameworkElement_0)
	{
		if (frameworkElement_0 != null)
		{
			FrameworkElement focusedElement = GetFocusedElement();
			if (focusedElement == null || !focusedElement.Equals(frameworkElement_0))
			{
				frameworkElement_0.Focus();
			}
		}
	}

	protected void MoveFocus(FrameworkElement frameworkElement_0, FrameworkElement frameworkElement_1, FocusNavigationDirection focusNavigationDirection_0 = FocusNavigationDirection.Next)
	{
		if (frameworkElement_0 != null)
		{
			if (frameworkElement_1 != null && frameworkElement_1.Visibility != Visibility.Visible)
			{
				frameworkElement_1.Visibility = Visibility.Visible;
			}
			frameworkElement_0.MoveFocus(new TraversalRequest(focusNavigationDirection_0));
		}
	}

	protected void MoveFocus(FrameworkElement frameworkElement_0, FrameworkElement frameworkElement_1, bool bool_0, FocusNavigationDirection focusNavigationDirection_0 = FocusNavigationDirection.Next)
	{
		if (frameworkElement_0 != null)
		{
			if (bool_0 && frameworkElement_1 != null && frameworkElement_1.Visibility != Visibility.Visible)
			{
				frameworkElement_1.Visibility = Visibility.Visible;
			}
			frameworkElement_0.MoveFocus(new TraversalRequest(focusNavigationDirection_0));
		}
	}

	protected bool IsLostFocusEligible(FrameworkElement frameworkElement_0)
	{
		if (frameworkElement_0 != null && frameworkElement_0.IsEnabled)
		{
			return true;
		}
		return false;
	}

	protected void SelectAllText(FrameworkElement frameworkElement_0)
	{
		if (frameworkElement_0 != null && frameworkElement_0 is TextBox textBox)
		{
			textBox.SelectAll();
		}
	}

	protected virtual void UpdateControl(CommandEnums.CommandStatusExtended commandStatus)
	{
	}
}
