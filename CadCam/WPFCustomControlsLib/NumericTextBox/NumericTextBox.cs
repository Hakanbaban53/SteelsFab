using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.NumericTextBox;

public class NumericTextBox : TextBox
{
	public static readonly DependencyProperty DefaultNullStringProperty;

	public static readonly DependencyProperty TextBoxTypeProperty;

	public static readonly DependencyProperty IsInputPositiveOnlyProperty;

	public static readonly DependencyProperty IsInputNonZeroPositiveOnlyProperty;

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

	public NumericTextBoxType TextBoxType
	{
		get
		{
			return (NumericTextBoxType)GetValue(TextBoxTypeProperty);
		}
		set
		{
			SetValue(TextBoxTypeProperty, value);
		}
	}

	public bool IsInputPositiveOnly
	{
		get
		{
			return (bool)GetValue(IsInputPositiveOnlyProperty);
		}
		set
		{
			SetValue(IsInputPositiveOnlyProperty, value);
		}
	}

	public bool IsInputNonZeroPositiveOnly
	{
		get
		{
			return (bool)GetValue(IsInputNonZeroPositiveOnlyProperty);
		}
		set
		{
			SetValue(IsInputNonZeroPositiveOnlyProperty, value);
		}
	}

	static NumericTextBox()
	{
		DefaultNullStringProperty = DependencyProperty.Register("DefaultNullString", typeof(string), typeof(NumericTextBox), new UIPropertyMetadata("0"));
		TextBoxTypeProperty = DependencyProperty.Register("TextBoxType", typeof(NumericTextBoxType), typeof(NumericTextBox), new UIPropertyMetadata(NumericTextBoxType.Double));
		IsInputPositiveOnlyProperty = DependencyProperty.Register("IsInputPositiveOnly", typeof(bool), typeof(NumericTextBox), new UIPropertyMetadata(false));
		IsInputNonZeroPositiveOnlyProperty = DependencyProperty.Register("IsInputNonZeroPositiveOnly", typeof(bool), typeof(NumericTextBox), new UIPropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(NumericTextBox), new FrameworkPropertyMetadata(typeof(TextBox)));
	}

	public NumericTextBox()
	{
		TextAlignment = TextAlignment.Right;
	}

	protected override void OnPreviewTextInput(TextCompositionEventArgs e)
	{
		string text = Text.Remove(SelectionStart, SelectionLength);
		string str = text.Insert(CaretIndex, e.Text);
		e.Handled = !AreAllValidNumericChars(str, TextBoxType);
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
			if (string.IsNullOrEmpty(textBox.Text))
			{
				textBox.Text = (IsInputNonZeroPositiveOnly ? "1" : "0");
			}
			base.OnLostFocus(e);
		}
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		TextBox textBox = e.OriginalSource as TextBox;
		textBox.SelectAll();
		base.OnGotFocus(e);
	}

	protected virtual bool AreAllValidNumericChars(string str, NumericTextBoxType textBoxType)
	{
		if (str.Length == 0)
		{
			return false;
		}
		if ((IsInputPositiveOnly || IsInputNonZeroPositiveOnly) && str[0] == '-')
		{
			return false;
		}
		if (str.Length == 1 && !char.IsNumber(str[0]))
		{
			str += "0";
		}
		double result2;
		if (textBoxType == NumericTextBoxType.Int)
		{
			if (!int.TryParse(str, out var result) || (textBoxType == NumericTextBoxType.Int && IsInputNonZeroPositiveOnly && result <= 0))
			{
				return false;
			}
		}
		else if (!double.TryParse(str, out result2) || (textBoxType == NumericTextBoxType.Int && IsInputNonZeroPositiveOnly && !(result2 > 0.0)))
		{
			return false;
		}
		return true;
	}
}
