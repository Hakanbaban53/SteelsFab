using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace SteelsCAM.CadCam.WPFCustomControlsLib.NumericTextBox;

public class NumericTextBoxWithLock : NumericTextBox
{
	public static readonly DependencyProperty MinValueProperty = DependencyProperty.Register("MinValue", typeof(double), typeof(NumericTextBoxWithLock), new PropertyMetadata(double.NaN));

	public static readonly DependencyProperty MaxValueProperty = DependencyProperty.Register("MaxValue", typeof(double), typeof(NumericTextBoxWithLock), new PropertyMetadata(double.NaN));

	public static readonly DependencyProperty LockVisibilityProperty = DependencyProperty.Register("LockVisibility", typeof(Visibility), typeof(NumericTextBoxWithLock));

	public static readonly DependencyProperty LockImageProperty = DependencyProperty.Register("LockImage", typeof(ImageSource), typeof(NumericTextBoxWithLock), new PropertyMetadata((object)null));

	public double MinValue
	{
		get
		{
			return (double)GetValue(MinValueProperty);
		}
		set
		{
			SetValue(MinValueProperty, value);
		}
	}

	public double MaxValue
	{
		get
		{
			return (double)GetValue(MaxValueProperty);
		}
		set
		{
			SetValue(MaxValueProperty, value);
		}
	}

	public Visibility LockVisibility
	{
		get
		{
			return (Visibility)GetValue(LockVisibilityProperty);
		}
		set
		{
			SetValue(LockVisibilityProperty, value);
		}
	}

	public ImageSource LockImage
	{
		get
		{
			return (ImageSource)GetValue(LockImageProperty);
		}
		set
		{
			SetValue(LockImageProperty, value);
		}
	}

	protected override void OnPreviewTextInput(TextCompositionEventArgs e)
	{
		string text = Text.Remove(SelectionStart, SelectionLength);
		string str = text.Insert(CaretIndex, e.Text);
		bool flag;
		if (flag = base.AreAllValidNumericChars(str, TextBoxType))
		{
			flag = AreAllValidNumericChars(str, TextBoxType);
		}
		e.Handled = !flag;
	}

	protected override bool AreAllValidNumericChars(string str, NumericTextBoxType textBoxType)
	{
		if (str.Length == 0)
		{
			return false;
		}
		if (!double.IsNaN(MinValue) && !double.IsNaN(MaxValue))
		{
			if (textBoxType == NumericTextBoxType.Int)
			{
				int num = str.ConvertToInt32Safe();
				if ((double)num < MinValue || (double)num > MaxValue)
				{
					return false;
				}
			}
			else
			{
				double double_ = str.ConvertToDoubleSafe();
				if (double_.LessThanInP4(MinValue) || double_.GreaterThanInP4(MaxValue))
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}
}
