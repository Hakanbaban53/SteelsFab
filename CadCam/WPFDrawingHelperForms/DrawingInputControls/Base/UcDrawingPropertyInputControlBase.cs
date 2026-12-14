using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;

public class UcDrawingPropertyInputControlBase : UserControlBase, INotifyPropertyChanged
{
	protected dynamic _InputParameter;

	private PropertyChangedEventHandler propertyChangedEventHandler_0;

	[CompilerGenerated]
	private CommonEnums.eShape eShape_0;

	public CommonEnums.eShape ShapeType
	{
		[CompilerGenerated]
		get
		{
			return eShape_0;
		}
		[CompilerGenerated]
		set
		{
			eShape_0 = value;
		}
	}

	public dynamic InputParameter
	{
		get
		{
			return _InputParameter;
		}
		private set
		{
			_InputParameter = value;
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

	public UcDrawingPropertyInputControlBase()
	{
	}

	public UcDrawingPropertyInputControlBase(dynamic object_0)
		: this()
	{
		InputParameter = (object)object_0;
	}

	public void SetButtonEvents(UcButtonsControl ucButtonsControl_0)
	{
		if (ucButtonsControl_0 != null)
		{
			ucButtonsControl_0.OnOkButtonClcik += method_0;
			ucButtonsControl_0.OnCancelButtonClcik += method_1;
		}
	}

	public IShapeParameter GetUpdatedShapeParameter()
	{
		if (InputParameter == null)
		{
			return null;
		}
		return InputParameter.GetUpdatedParameter();
	}

	public dynamic GetUpdatedParameters()
	{
		if (InputParameter == null)
		{
			return null;
		}
		return InputParameter;
	}

	protected void OnPropertyChanged(string string_0)
	{
		if (propertyChangedEventHandler_0 != null)
		{
			propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_0));
		}
	}

	private void method_0()
	{
		Window window = method_2();
		if (window != null)
		{
			try
			{
				window.DialogResult = true;
			}
			catch (InvalidOperationException)
			{
			}
			window.Close();
		}
	}

	private void method_1()
	{
		Window window = method_2();
		if (window != null)
		{
			try
			{
				window.DialogResult = false;
			}
			catch (InvalidOperationException)
			{
			}
			window.Close();
		}
	}

	private Window method_2()
	{
		return Window.GetWindow(this);
	}
}
