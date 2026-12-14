using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls;

public partial class UcButtonsControl : UserControlBase, INotifyPropertyChanged, IComponentConnector
{
	public delegate void OnOkButtonClcikDelegate();

	public delegate void OnCancelButtonClcikDelegate();

	private OnOkButtonClcikDelegate onOkButtonClcikDelegate_0;

	private OnCancelButtonClcikDelegate onCancelButtonClcikDelegate_0;

	public static readonly DependencyProperty OkButtonAccessibility = DependencyProperty.Register("ButtonOkIsEnable", typeof(bool), typeof(UcButtonsControl), new PropertyMetadata(true));

	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	private bool bool_0;

	public bool ButtonOkIsEnable
	{
		get
		{
			return (bool)GetValue(OkButtonAccessibility);
		}
		set
		{
			SetValue(OkButtonAccessibility, value);
			OnChange("ButtonOkIsEnable");
		}
	}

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

	public event OnOkButtonClcikDelegate OnOkButtonClcik
	{
		add
		{
			OnOkButtonClcikDelegate onOkButtonClcikDelegate = onOkButtonClcikDelegate_0;
			OnOkButtonClcikDelegate onOkButtonClcikDelegate2;
			do
			{
				onOkButtonClcikDelegate2 = onOkButtonClcikDelegate;
				OnOkButtonClcikDelegate value2 = (OnOkButtonClcikDelegate)Delegate.Combine(onOkButtonClcikDelegate2, value);
				onOkButtonClcikDelegate = Interlocked.CompareExchange(ref onOkButtonClcikDelegate_0, value2, onOkButtonClcikDelegate2);
			}
			while ((object)onOkButtonClcikDelegate != onOkButtonClcikDelegate2);
		}
		remove
		{
			OnOkButtonClcikDelegate onOkButtonClcikDelegate = onOkButtonClcikDelegate_0;
			OnOkButtonClcikDelegate onOkButtonClcikDelegate2;
			do
			{
				onOkButtonClcikDelegate2 = onOkButtonClcikDelegate;
				OnOkButtonClcikDelegate value2 = (OnOkButtonClcikDelegate)Delegate.Remove(onOkButtonClcikDelegate2, value);
				onOkButtonClcikDelegate = Interlocked.CompareExchange(ref onOkButtonClcikDelegate_0, value2, onOkButtonClcikDelegate2);
			}
			while ((object)onOkButtonClcikDelegate != onOkButtonClcikDelegate2);
		}
	}

	public event OnCancelButtonClcikDelegate OnCancelButtonClcik
	{
		add
		{
			OnCancelButtonClcikDelegate onCancelButtonClcikDelegate = onCancelButtonClcikDelegate_0;
			OnCancelButtonClcikDelegate onCancelButtonClcikDelegate2;
			do
			{
				onCancelButtonClcikDelegate2 = onCancelButtonClcikDelegate;
				OnCancelButtonClcikDelegate value2 = (OnCancelButtonClcikDelegate)Delegate.Combine(onCancelButtonClcikDelegate2, value);
				onCancelButtonClcikDelegate = Interlocked.CompareExchange(ref onCancelButtonClcikDelegate_0, value2, onCancelButtonClcikDelegate2);
			}
			while ((object)onCancelButtonClcikDelegate != onCancelButtonClcikDelegate2);
		}
		remove
		{
			OnCancelButtonClcikDelegate onCancelButtonClcikDelegate = onCancelButtonClcikDelegate_0;
			OnCancelButtonClcikDelegate onCancelButtonClcikDelegate2;
			do
			{
				onCancelButtonClcikDelegate2 = onCancelButtonClcikDelegate;
				OnCancelButtonClcikDelegate value2 = (OnCancelButtonClcikDelegate)Delegate.Remove(onCancelButtonClcikDelegate2, value);
				onCancelButtonClcikDelegate = Interlocked.CompareExchange(ref onCancelButtonClcikDelegate_0, value2, onCancelButtonClcikDelegate2);
			}
			while ((object)onCancelButtonClcikDelegate != onCancelButtonClcikDelegate2);
		}
	}

	public UcButtonsControl()
	{
		InitializeComponent();
		DataContext = this;
	}

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		if (onOkButtonClcikDelegate_0 != null)
		{
			FrameworkElement frameworkElement = method_0();
			if (frameworkElement != null && !frameworkElement.Equals(btnOk))
			{
				method_1(frameworkElement);
			}
			onOkButtonClcikDelegate_0();
		}
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		if (onCancelButtonClcikDelegate_0 != null)
		{
			onCancelButtonClcikDelegate_0();
		}
	}

	private FrameworkElement method_0()
	{
		IInputElement focusedElement = Keyboard.FocusedElement;
		if (focusedElement != null && focusedElement is FrameworkElement)
		{
			return focusedElement as FrameworkElement;
		}
		return null;
	}

	private void method_1(FrameworkElement frameworkElement_0, FocusNavigationDirection focusNavigationDirection_0 = FocusNavigationDirection.Next)
	{
		frameworkElement_0?.MoveFocus(new TraversalRequest(focusNavigationDirection_0));
	}

	protected void OnChange(string string_0)
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_0));
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_2(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
