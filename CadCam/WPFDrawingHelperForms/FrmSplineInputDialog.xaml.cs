using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CommonResources;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmSplineInputDialog : WindowBase, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private sealed class Class2410
	{
		public TextBox textBox_0;

		public void method_0(object sender, RoutedEventArgs e)
		{
			textBox_0.SelectAll();
		}
	}

	[CompilerGenerated]
	private sealed class Class2411
	{
		public Expander expander_0;

		public bool method_0(Expander expander_1)
		{
			return expander_1.Name != expander_0.Name;
		}
	}

	private bool bool_0;

	[CompilerGenerated]
	private object object_0;

	[CompilerGenerated]
	private static Func<Expander, bool> func_0;

	[CompilerGenerated]
	private static Action<Expander> action_0;

	public object SelectedObject
	{
		[CompilerGenerated]
		get
		{
			return object_0;
		}
		[CompilerGenerated]
		set
		{
			object_0 = value;
		}
	}

	public FrmSplineInputDialog(IShapeParameter inputParameter)
	{
		InitializeComponent();
		if (inputParameter != null)
		{
			SelectedObject = inputParameter.CloneParameter() as SplineParameter;
			DataContext = new SplineInputParam(SelectedObject as SplineParameter);
			method_2(inputParameter.Points.Count());
			method_1(txtX, "X");
			method_1(txtY, "Y");
			lblSelect.Text = Property.ControlPoint;
			lblX.Text = Property.ControlPoint + "-X";
			lblY.Text = Property.ControlPoint + "-Y";
		}
	}

	private void method_1(TextBox textBox_0, string string_0)
	{
		textBox_0.SetBinding(TextBox.TextProperty, new Binding(string_0)
		{
			Mode = BindingMode.TwoWay
		});
		textBox_0.GotFocus += (object sender, RoutedEventArgs e) =>
		{
			textBox_0.SelectAll();
		};
	}

	private void method_2(int int_0)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < int_0; i++)
		{
			list.Add(i + 1);
		}
		cmbIndex.ItemsSource = list;
		cmbIndex.SetBinding(Selector.SelectedIndexProperty, new Binding("Select")
		{
			Mode = BindingMode.TwoWay
		});
		(DataContext as SplineInputParam).Select = 0;
	}

	private void method_3(object sender, RoutedEventArgs e)
	{
		Expander expander_0 = sender as Expander;
		List<Expander> list = (from expander in WPFCommon.GetTypedChild<Expander>(this)
			where expander != null && (bool)expander.GetValue(FrmInputDialogV2Helper.IsExpansionGroupProperty)
			where expander.Name != expander_0.Name
			select expander).ToList();
		list.ForEach((Expander expander) =>
		{
			expander.IsExpanded = false;
		});
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void btnOk_Click(object sender, RoutedEventArgs e)
	{
		btnOk.Focus();
		if (WPFCommon.IsValid(this))
		{
			DialogResult = true;
			Close();
		}
	}

	private void method_4(object sender, RoutedEventArgs e)
	{
		Button button = sender as Button;
		string text = button.Content as string;
		string resultText = text;
		if (text.Equals("tab", StringComparison.InvariantCultureIgnoreCase))
		{
			InputManager.Current.ProcessInput(new KeyEventArgs(InputManager.Current.PrimaryKeyboardDevice, Keyboard.PrimaryDevice.ActiveSource, 0, Key.Tab)
			{
				RoutedEvent = Keyboard.KeyDownEvent
			});
			return;
		}
		if (text.Equals("del", StringComparison.InvariantCultureIgnoreCase))
		{
			InputManager.Current.ProcessInput(new KeyEventArgs(InputManager.Current.PrimaryKeyboardDevice, Keyboard.PrimaryDevice.ActiveSource, 0, Key.Delete)
			{
				RoutedEvent = Keyboard.KeyDownEvent
			});
			return;
		}
		if (text.Equals("backspace", StringComparison.InvariantCultureIgnoreCase))
		{
			InputManager.Current.ProcessInput(new KeyEventArgs(InputManager.Current.PrimaryKeyboardDevice, Keyboard.PrimaryDevice.ActiveSource, 0, Key.Back)
			{
				RoutedEvent = Keyboard.KeyDownEvent
			});
			return;
		}
		IInputElement focusedElement = Keyboard.FocusedElement;
		RoutedEvent previewTextInputEvent = TextCompositionManager.PreviewTextInputEvent;
		TextCompositionEventArgs e2 = new TextCompositionEventArgs(InputManager.Current.PrimaryKeyboardDevice, new TextComposition(InputManager.Current, focusedElement, resultText));
		e2.RoutedEvent = previewTextInputEvent;
		focusedElement.RaiseEvent(e2);
		if (!e2.Handled)
		{
			RoutedEvent textInputEvent = TextCompositionManager.TextInputEvent;
			focusedElement.RaiseEvent(new TextCompositionEventArgs(InputManager.Current.PrimaryKeyboardDevice, new TextComposition(InputManager.Current, focusedElement, resultText))
			{
				RoutedEvent = textInputEvent
			});
		}
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			btnCancel_Click(this, e);
		}
	}

	private void WindowBase_Loaded(object sender, RoutedEventArgs e)
	{
		if (DataContext == null)
		{
			Close();
			return;
		}
		TextBox textBox = WPFCommon.GetTypedChild<TextBox>(this).FirstOrDefault();
		if (textBox != null)
		{
			textBox.Focus();
			textBox.SelectAll();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_5(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private static bool smethod_2(Expander expander_0)
	{
		if (expander_0 != null)
		{
			return (bool)expander_0.GetValue(FrmInputDialogV2Helper.IsExpansionGroupProperty);
		}
		return false;
	}

	[CompilerGenerated]
	private static void smethod_3(Expander expander_0)
	{
		expander_0.IsExpanded = false;
	}
}
