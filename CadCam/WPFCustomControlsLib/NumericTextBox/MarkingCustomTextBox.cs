using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.NumericTextBox;

public class MarkingCustomTextBox : TextBox
{
	private const string string_0 = "[^0-9.]";

	private const string string_1 = "^[0-9]*(\\.[0-9]{0,4})?$";

	public static readonly DependencyProperty UnitTypeStringProperty = DependencyProperty.Register("UnitType", typeof(string), typeof(MarkingCustomTextBox), new UIPropertyMetadata("MM"));

	public static readonly DependencyProperty DefaultNullStringProperty = DependencyProperty.Register("NullOrDefaultString", typeof(string), typeof(MarkingCustomTextBox), new UIPropertyMetadata("0"));

	[CompilerGenerated]
	private object object_0;

	public string UnitType
	{
		get
		{
			return (string)GetValue(UnitTypeStringProperty);
		}
		set
		{
			SetValue(UnitTypeStringProperty, value);
		}
	}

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

	protected override void OnPreviewTextInput(TextCompositionEventArgs e)
	{
		string text = Text.Remove(SelectionStart, SelectionLength);
		string input = text.Insert(CaretIndex, e.Text);
		string text2 = Regex.Replace(input, "[^0-9.]", string.Empty);
		if (text2.Length == 1 && !char.IsNumber(text2[0]))
		{
			text2 += "0";
		}
		bool flag = IsDoubleRealNumber(text2);
		if (!Regex.IsMatch(text2, "^[0-9]*(\\.[0-9]{0,4})?$"))
		{
			flag = false;
		}
		e.Handled = !flag;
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

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		TextBox textBox = e.OriginalSource as TextBox;
		textBox.SelectAll();
		OldValue = textBox.Text;
		base.OnGotFocus(e);
	}

	protected virtual bool AreAllValidNumericChars(string string_2)
	{
		if (!string.IsNullOrEmpty(string_2) && IsDoubleRealNumber(string_2))
		{
			return true;
		}
		return false;
	}

	public bool IsDoubleRealNumber(string string_2)
	{
		if (double.TryParse(string_2, out var result) && !double.IsNaN(result))
		{
			return !double.IsInfinity(result);
		}
		return false;
	}
}
