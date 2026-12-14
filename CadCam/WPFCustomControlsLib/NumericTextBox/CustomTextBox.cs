using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.NumericTextBox;

public class CustomTextBox : TextBox
{
	public static readonly DependencyProperty DefaultNullStringProperty = DependencyProperty.Register("NullOrDefaultString", typeof(string), typeof(CustomTextBox), new UIPropertyMetadata("DEFAULT"));

	[CompilerGenerated]
	private object object_0;

	public string DefaultNullString
	{
		get
		{
			return (string)GetValue(DefaultNullStringProperty);
		}
		set
		{
			SetValue(DefaultNullStringProperty, value);
		}
	}

	public object OldValue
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

	public CustomTextBox()
	{
		DataObject.AddCopyingHandler(this, method_1);
	}

	protected override void OnPreviewTextInput(TextCompositionEventArgs e)
	{
		string text = Text.Remove(SelectionStart, SelectionLength);
		text.Insert(CaretIndex, e.Text);
		base.OnPreviewTextInput(e);
	}

	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		if (e.Key == Key.Space)
		{
			e.Handled = true;
		}
		base.OnPreviewKeyDown(e);
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		if (e.Source is TextBox textBox)
		{
			if (!method_0(textBox.Text))
			{
				textBox.Text = OldValue as string;
			}
			base.OnLostFocus(e);
		}
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		TextBox textBox = e.OriginalSource as TextBox;
		textBox.SelectAll();
		OldValue = textBox.Text;
		base.OnGotFocus(e);
	}

	private bool method_0(object object_1)
	{
		if (object_1 is string)
		{
			return IsDoubleRealNumber(object_1 as string);
		}
		double d = object_1.ConvertToDoubleSafe().RoundToThreePrecision();
		if (!double.IsInfinity(d))
		{
			return !double.IsNaN(d);
		}
		return false;
	}

	public bool IsDoubleRealNumber(string string_0)
	{
		if (double.TryParse(string_0, out var result) && !double.IsNaN(result))
		{
			return !double.IsInfinity(result);
		}
		return false;
	}

	private void method_1(object sender, DataObjectCopyingEventArgs e)
	{
		if (e.IsDragDrop)
		{
			e.CancelCommand();
		}
	}
}
