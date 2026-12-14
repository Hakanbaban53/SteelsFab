using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Converters;
using SteelsCAM.CadCam.DrawingHelperForms;
using SteelsCAM.CadCam.WPFCustomControlsLib.NumericTextBox;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmInputDialogV2 : WindowBase, IComponentConnector, IStyleConnector
{
	[CompilerGenerated]
	private sealed class Class2425
	{
		public Grid grid_0;

		public void _003CInitializeInputParameters_003Eb__4(TextBlock txtBlock)
		{
			grid_0.Children.Add(txtBlock);
		}

		public void _003CInitializeInputParameters_003Eb__5(System.Windows.Controls.Control txtBlock)
		{
			grid_0.Children.Add(txtBlock);
		}

		public void _003CInitializeInputParameters_003Eb__6(TextBlock txtBlock)
		{
			grid_0.Children.Add(txtBlock);
		}

		public void _003CInitializeInputParameters_003Eb__7(System.Windows.Controls.Control txtBlock)
		{
			grid_0.Children.Add(txtBlock);
		}
	}

	[CompilerGenerated]
	private sealed class Class2426
	{
		public System.Windows.Controls.TextBox textBox_0;

		public void method_0(object sender, RoutedEventArgs e)
		{
			textBox_0.SelectAll();
		}
	}

	[CompilerGenerated]
	private sealed class Class2427
	{
		public Expander expander_0;

		public bool method_0(Expander expander_1)
		{
			return expander_1.Name != expander_0.Name;
		}
	}

	public static string FailedToAddDXFSheet;

	public static string ImportDxf;

	private bool bool_0;

	[CompilerGenerated]
	private object object_0;

	[CompilerGenerated]
	private static Func<IsUnsignedDoubleAttribute, bool> func_0;

	[CompilerGenerated]
	private static Func<Expander, bool> func_1;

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

	public FrmInputDialogV2()
	{
		InitializeComponent();
	}

	public FrmInputDialogV2(IShapeParameter inputParameter)
		: this()
	{
		SelectedObject = inputParameter.CloneParameter();
		method_1(GetDialogInputParam(SelectedObject as IShapeParameter));
	}

	public FrmInputDialogV2(object object_1, bool bool_1)
		: this()
	{
		if (!bool_1)
		{
			epdMouseInput.Visibility = Visibility.Collapsed;
		}
		SelectedObject = object_1;
		method_1(SelectedObject);
	}

	private void method_1(object object_1)
	{
		if (object_1 != null)
		{
			if (object_1 is NewSheetInputParam)
			{
				sheetHeading.Visibility = Visibility.Visible;
				MinWidth = Width;
				SizeToContent = SizeToContent.WidthAndHeight;
			}
			DataContext = object_1;
			InitializeInputParameters(object_1);
		}
	}

	private static object GetDialogInputParam(IShapeParameter inputParameter)
	{
		if (inputParameter is LineParameter)
		{
			return new LineInputParam(inputParameter as LineParameter);
		}
		if (inputParameter is RectangleParameter)
		{
			return new RectangleInputParam(inputParameter as RectangleParameter);
		}
		if (inputParameter is CircleParameter)
		{
			return new CircleInputParam(inputParameter as CircleParameter);
		}
		if (inputParameter is PolygonParameter)
		{
			return new PolygonInputParam(inputParameter as PolygonParameter);
		}
		if (inputParameter is EllipseParameter)
		{
			return new EllipseInputParam(inputParameter as EllipseParameter);
		}
		if (inputParameter is ArcParameter)
		{
			return new ArcInputParam(inputParameter as ArcParameter);
		}
		if (inputParameter is Arc3Parameter)
		{
			return new Arc3InputParam(inputParameter as Arc3Parameter);
		}
		if (inputParameter is PointParameter)
		{
			return new PointInputParam(inputParameter as PointParameter);
		}
		if (inputParameter is OvalParameter)
		{
			return new OvalInputParam(inputParameter as OvalParameter);
		}
		if (inputParameter is SplineParameter)
		{
			return new SplineInputParam(inputParameter as SplineParameter);
		}
		return null;
	}

	private void InitializeInputParameters(object inputParameter)
	{
		Dictionary<string, Dictionary<string, MemberInfo>> dictionary = new Dictionary<string, Dictionary<string, MemberInfo>>();
		PropertyInfo[] properties = inputParameter.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (FrmInputDialogV2Helper.IsValidMember(propertyInfo))
			{
				string memberCategory = FrmInputDialogV2Helper.GetMemberCategory(propertyInfo);
				if (!dictionary.ContainsKey(memberCategory))
				{
					dictionary.Add(memberCategory, new Dictionary<string, MemberInfo>());
				}
				string memberLabel = FrmInputDialogV2Helper.GetMemberLabel(propertyInfo);
				dictionary[memberCategory].Add(memberLabel, propertyInfo);
			}
		}
		MethodInfo[] methods = inputParameter.GetType().GetMethods(BindingFlags.Instance | BindingFlags.NonPublic);
		foreach (MethodInfo methodInfo in methods)
		{
			if (FrmInputDialogV2Helper.IsValidMember(methodInfo))
			{
				string memberCategory2 = FrmInputDialogV2Helper.GetMemberCategory(methodInfo);
				if (!dictionary.ContainsKey(memberCategory2))
				{
					dictionary.Add(memberCategory2, new Dictionary<string, MemberInfo>());
				}
				string memberLabel2 = FrmInputDialogV2Helper.GetMemberLabel(methodInfo);
				dictionary[memberCategory2].Add(memberLabel2, methodInfo);
			}
		}
		int num = 1;
		foreach (KeyValuePair<string, Dictionary<string, MemberInfo>> item2 in dictionary)
		{
			if (inputParameter is NewSheetInputParam && item2.Value.Count == 1)
			{
				var action = item2.Value.Single();
				if (action.Value is MethodInfo)
				{
					pnlRight.Children.Add(method_6(action.Key, "styleBtn", 0, 0, action.Value));
					continue;
				}
			}
			FrameworkElement frameworkElement = new ContentControl();
			Border border = new Border();
			border.Style = Resources["RoundBorder"] as Style;
			Grid grid_0 = new Grid();
			border.Child = grid_0;
			if (!string.IsNullOrEmpty(item2.Key))
			{
				frameworkElement = new Expander();
				Expander expander = frameworkElement as Expander;
				expander.Header = item2.Key;
				if (num == 1)
				{
					expander.IsExpanded = true;
				}
				expander.Name = "exp_" + num++;
				expander.SetValue(FrmInputDialogV2Helper.IsExpansionGroupProperty, true);
				expander.Expanded += method_7;
				expander.Content = border;
			}
			else
			{
				frameworkElement = new StackPanel();
				(frameworkElement as StackPanel).Children.Add(border);
			}
			grid_0.ColumnDefinitions.Add(new ColumnDefinition());
			int num2 = 0;
			for (int k = 0; k < item2.Value.Keys.Count; k++)
			{
				grid_0.RowDefinitions.Add(new RowDefinition
				{
					Height = new GridLength(15.0)
				});
				grid_0.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
				KeyValuePair<string, MemberInfo> item = item2.Value.ElementAt(k);
				List<KeyValuePair<string, MemberInfo>> list = new List<KeyValuePair<string, MemberInfo>>();
				list.Add(item);
				List<KeyValuePair<string, MemberInfo>> list_ = list;
				List<TextBlock> list2 = method_2(list_, "styleTxtBlock", num2);
				List<System.Windows.Controls.Control> list3 = method_3(list_, num2 + 1);
				list2.ForEach((TextBlock txtBlock) =>
				{
					grid_0.Children.Add(txtBlock);
				});
				list3.ForEach((System.Windows.Controls.Control txtBlock) =>
				{
					grid_0.Children.Add(txtBlock);
				});
				num2 += 2;
			}
			if (item2.Key.ToString().ToUpper().Contains("DXF") || item2.Key.ToString().ToUpper().Contains("STOCK"))
			{
				grid_0.RowDefinitions[0].Height = new GridLength(0.0);
			}
			if (frameworkElement is StackPanel)
			{
				pnlMain.Children.Add(frameworkElement);
			}
			else
			{
				pnlRight.Children.Add(frameworkElement);
			}
		}
		if (pnlRight.Children.Count == 0)
		{
			pnlRight.Visibility = Visibility.Collapsed;
		}
		foreach (Expander item3 in WPFCommon.GetTypedChild<Expander>(pnlMain))
		{
			item3.IsExpanded = true;
		}
		IEnumerable<Expander> typedChild = WPFCommon.GetTypedChild<Expander>(pnlRight);
		for (int num3 = 0; num3 < typedChild.Count(); num3++)
		{
			if (num3 != 0 && typedChild.ElementAt(num3) != null)
			{
				if (typedChild.ElementAt(num3).Header.ToString().ToUpper().Contains("DXF"))
				{
					typedChild.ElementAt(num3).IsExpanded = true;
				}
				else
				{
					typedChild.ElementAt(num3).IsExpanded = false;
				}
			}
		}
	}

	public static void ShowFailedToLoadDXFSheet()
	{
		Common.ShowMessage(FailedToAddDXFSheet, ImportDxf, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	private List<TextBlock> method_2(List<KeyValuePair<string, MemberInfo>> list_0, string string_0, int int_0)
	{
		List<TextBlock> list = new List<TextBlock>();
		int num = 0;
		foreach (KeyValuePair<string, MemberInfo> item in list_0)
		{
			if (item.Value is MethodInfo)
			{
				list.Add(method_4(string.Empty, string_0, num++, int_0));
			}
			else
			{
				list.Add(method_4(item.Key, string_0, num++, int_0));
			}
		}
		return list;
	}

	private List<System.Windows.Controls.Control> method_3(List<KeyValuePair<string, MemberInfo>> list_0, int int_0)
	{
		List<System.Windows.Controls.Control> list = new List<System.Windows.Controls.Control>();
		int num = 0;
		foreach (KeyValuePair<string, MemberInfo> item in list_0)
		{
			if (item.Value is MethodInfo)
			{
				list.Add(method_6(item.Key, "styleBtn", num++, int_0, item.Value));
			}
			else
			{
				list.Add(method_5("styleTxtBox", num++, int_0, item.Value));
			}
		}
		return list;
	}

	private TextBlock method_4(string string_0, string string_1, int int_0, int int_1)
	{
		TextBlock textBlock = new TextBlock();
		textBlock.Text = string_0;
		textBlock.Style = Resources[string_1] as Style;
		TextBlock textBlock2 = textBlock;
		textBlock2.SetValue(Grid.RowProperty, int_1);
		textBlock2.SetValue(Grid.ColumnProperty, int_0);
		return textBlock2;
	}

	private System.Windows.Controls.TextBox method_5(string string_0, int int_0, int int_1, MemberInfo memberInfo_0)
	{
		PropertyInfo propertyInfo = memberInfo_0 as PropertyInfo;
		System.Windows.Controls.TextBox textBox_0;
		if (propertyInfo != null && propertyInfo.PropertyType == typeof(double))
		{
			textBox_0 = new NumericTextBox();
		}
		else if (propertyInfo != null && propertyInfo.PropertyType == typeof(int))
		{
			textBox_0 = new NumericTextBox
			{
				TextBoxType = NumericTextBoxType.Int
			};
		}
		else
		{
			textBox_0 = new System.Windows.Controls.TextBox();
		}
		if (textBox_0 is NumericTextBox)
		{
			NumericTextBox numericTextBox = textBox_0 as NumericTextBox;
			List<IsUnsignedDoubleAttribute> source = memberInfo_0.GetCustomAttributes(typeof(IsUnsignedDoubleAttribute), inherit: false).Cast<IsUnsignedDoubleAttribute>().ToList();
			numericTextBox.IsInputPositiveOnly = source.Any((IsUnsignedDoubleAttribute isUnsignedDoubleAttribute_0) => isUnsignedDoubleAttribute_0.IsUnsignedDouble);
			List<MaxDoubleValueLengthAttribute> list = memberInfo_0.GetCustomAttributes(typeof(MaxDoubleValueLengthAttribute), inherit: false).Cast<MaxDoubleValueLengthAttribute>().ToList();
			if (!list.IsNullOrEmpty())
			{
				numericTextBox.MaxLength = list.First().MaxLength;
			}
			object[] customAttributes = memberInfo_0.GetCustomAttributes(typeof(NonZeroPositiveDoubleIndicatorAttribute), inherit: false);
			numericTextBox.IsInputNonZeroPositiveOnly = customAttributes.Length > 0;
		}
		textBox_0.Style = Resources[string_0] as Style;
		textBox_0.SetValue(Grid.RowProperty, int_1);
		textBox_0.SetValue(Grid.ColumnProperty, int_0);
		System.Windows.Data.Binding binding = new System.Windows.Data.Binding(memberInfo_0.Name);
		binding.Path = new PropertyPath(memberInfo_0.Name);
		if (propertyInfo != null && propertyInfo.PropertyType == typeof(double))
		{
			binding.Converter = new RoundDoubleToThreePrecisionConverter();
		}
		textBox_0.SetBinding(System.Windows.Controls.TextBox.TextProperty, binding);
		textBox_0.GotFocus += (object sender, RoutedEventArgs e) =>
		{
			textBox_0.SelectAll();
		};
		return textBox_0;
	}

	private System.Windows.Controls.Button method_6(string string_0, string string_1, int int_0, int int_1, MemberInfo memberInfo_0)
	{
		System.Windows.Controls.Button button = new System.Windows.Controls.Button();
		button.Style = Resources[string_1] as Style;
		System.Windows.Controls.Button button2 = button;
		button2.SetValue(Grid.RowProperty, int_1);
		button2.SetValue(Grid.ColumnProperty, int_0);
		button2.Content = string_0;
		EventInfo eventInfo = button2.GetType().GetEvent("Click");
		Type eventHandlerType = eventInfo.EventHandlerType;
		MethodInfo method = memberInfo_0 as MethodInfo;
		Delegate obj = Delegate.CreateDelegate(eventHandlerType, SelectedObject, method);
		MethodInfo addMethod = eventInfo.GetAddMethod();
		object[] parameters = new object[1] { obj };
		addMethod.Invoke(button2, parameters);
		return button2;
	}

	private void method_7(object sender, RoutedEventArgs e)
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
		if (WPFCommon.IsValid(this) && WPFCommon.IsValidData(SelectedObject))
		{
			DialogResult = true;
			Close();
		}
	}

	private void method_8(object sender, RoutedEventArgs e)
	{
		System.Windows.Controls.Button button = sender as System.Windows.Controls.Button;
		string text = button.Content as string;
		string resultText = text;
		if (text.Equals("tab", StringComparison.InvariantCultureIgnoreCase))
		{
			InputManager.Current.ProcessInput(new System.Windows.Input.KeyEventArgs(InputManager.Current.PrimaryKeyboardDevice, Keyboard.PrimaryDevice.ActiveSource, 0, Key.Tab)
			{
				RoutedEvent = Keyboard.KeyDownEvent
			});
			return;
		}
		if (text.Equals("del", StringComparison.InvariantCultureIgnoreCase))
		{
			InputManager.Current.ProcessInput(new System.Windows.Input.KeyEventArgs(InputManager.Current.PrimaryKeyboardDevice, Keyboard.PrimaryDevice.ActiveSource, 0, Key.Delete)
			{
				RoutedEvent = Keyboard.KeyDownEvent
			});
			return;
		}
		if (text.Equals("backspace", StringComparison.InvariantCultureIgnoreCase))
		{
			InputManager.Current.ProcessInput(new System.Windows.Input.KeyEventArgs(InputManager.Current.PrimaryKeyboardDevice, Keyboard.PrimaryDevice.ActiveSource, 0, Key.Back)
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

	private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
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
		System.Windows.Controls.TextBox textBox = WPFCommon.GetTypedChild<System.Windows.Controls.TextBox>(this).FirstOrDefault();
		if (textBox != null)
		{
			textBox.Focus();
			textBox.SelectAll();
		}
		FailedToAddDXFSheet = FindResource("FailedToAddDXFSheet").ToString();
		ImportDxf = FindResource("ImportDxf").ToString();
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_9(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private static bool smethod_2(IsUnsignedDoubleAttribute isUnsignedDoubleAttribute_0)
	{
		return isUnsignedDoubleAttribute_0.IsUnsignedDouble;
	}

	[CompilerGenerated]
	private static bool smethod_3(Expander expander_0)
	{
		if (expander_0 != null)
		{
			return (bool)expander_0.GetValue(FrmInputDialogV2Helper.IsExpansionGroupProperty);
		}
		return false;
	}

	[CompilerGenerated]
	private static void smethod_4(Expander expander_0)
	{
		expander_0.IsExpanded = false;
	}
}
